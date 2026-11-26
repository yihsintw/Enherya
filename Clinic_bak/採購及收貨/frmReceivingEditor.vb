Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win.UltraWinDataSource

Public Class frmReceivingEditor
#Region "Properties"
    Enum enuFormMode
        create
        modfiy
        confirmed
        deleted
    End Enum

    Private _formMode As enuFormMode = enuFormMode.create
    Public Property formMode() As enuFormMode
        Get
            Return _formMode
        End Get
        Set(ByVal value As enuFormMode)
            _formMode = value
        End Set
    End Property

    Private _receivingObj As rec010
    Public Property receivingObj() As rec010
        Get
            Return _receivingObj
        End Get
        Set(ByVal value As rec010)
            _receivingObj = value
        End Set
    End Property

    Private _sup_no As String
    Public Property sup_no() As String
        Get
            Return _sup_no
        End Get
        Set(ByVal value As String)
            _sup_no = value
        End Set
    End Property

    Private _sup_name As String
    Public Property sup_name() As String
        Get
            Return _sup_name
        End Get
        Set(ByVal value As String)
            _sup_name = value
        End Set
    End Property
    Private _expiredList As List(Of rec010_item_expired)
    Public Property ExpiredList() As List(Of rec010_item_expired)
        Get
            Return _expiredList
        End Get
        Set(ByVal value As List(Of rec010_item_expired))
            _expiredList = value
        End Set
    End Property

#End Region


    Private Sub btnChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChange.Click
        Dim frm As New frmSupplierSearch()
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            sup_no = frm.sup_no
            sup_name = frm.sup_name
            receivingObj.sup_name = sup_name
            receivingObj.sup_no = sup_no

            'lblSupName.Text = sup_name
            'lblSupName.Tag = sup_no
            Dim qry = SupFactory.GetPOSbySupNo(sup_no)
            dsPos.Rows.SetCount(qry.Count)
            For i As Integer = 0 To qry.Count - 1
                Dim gr = gridPos.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = qry(i)
                dr.Tag = qry(i)
                With dsPos.Rows(i)
                    .SetCellValue("pos_no", qry(i).pos_no)
                    .SetCellValue("item_count", qry(i).item_count)


                    Dim qry1 = SupFactory.GetPOS_Rec_Items(qry(i).pos_no)
                    .GetChildRows("pos010_items").SetCount(qry1.Count)
                    For j As Integer = 0 To qry1.Count - 1
                        .GetChildRows("pos010_items")(j).Tag = qry1(j)
                        With .GetChildRows("pos010_items")(j)
                            .SetCellValue("pkey", qry1(j).pkey)
                            .SetCellValue("pos_no", qry1(j).pos_no)
                            .SetCellValue("prod_no", qry1(j).prod_no)
                            .SetCellValue("prod_name", qry1(j).prod_name)
                            .SetCellValue("prod_spec", qry1(j).prod_spec)
                            .SetCellValue("prod_unit", qry1(j).prod_unit)
                            .SetCellValue("qty", qry1(j).qty)
                            .SetCellValue("rec_qty", qry1(j).rec_qty)
                            .SetCellValue("rec_rest", qry1(j).qty - qry1(j).rec_qty)
                        End With
                    Next
                End With
            Next
        End If
    End Sub

    Private Sub UltraGrid1_DragOver(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles lvRecPos.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).ParentRow Is Nothing Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If

        'Dim uieOver As UIElement = UltraGrid1.DisplayLayout.UIElement.ElementFromPoint(UltraGrid1.PointToClient(New Point(e.X, e.Y)))
        ''get the row that is the drop zone/or where the dragged row is to be dropped 
        'Dim ugrOver As UltraGridRow = TryCast(uieOver.GetContext(GetType(UltraGridRow), True), UltraGridRow)
        'If ugrOver IsNot Nothing Then
        '    e.Effect = DragDropEffects.Copy
        'Else
        '    e.Effect = DragDropEffects.None
        'End If

        'Dim grid As UltraGrid = TryCast(sender, UltraGrid)
        'Dim pointInGridCoords As Point = grid.PointToClient(New Point(e.X, e.Y))

        'If pointInGridCoords.Y < 20 Then
        '    'Scroll up
        '    Me.UltraGrid1.ActiveRowScrollRegion.Scroll(RowScrollAction.LineUp)
        'ElseIf pointInGridCoords.Y > grid.Height - 20 Then
        '    'Scroll down
        '    Me.UltraGrid1.ActiveRowScrollRegion.Scroll(RowScrollAction.LineDown)
        'End If

    End Sub

    Private Sub gridPos_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles gridPos.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "pos010"
                Dim gr = e.Row
                Dim dr As UltraDataRow = gr.ListObject
                Dim dc As pos010 = e.Row.Tag
                Dim pos_no = dc.pos_no
                Dim qryPos = SupFactory.GetPOS_Rec_Items(pos_no)
                dr.GetChildRows("pos010_items").Clear()
                dr.GetChildRows("pos010_items").SetCount(qryPos.Count)
                For j As Integer = 0 To qryPos.Count - 1
                    Dim grr = gr.ChildBands("pos010_items").Rows(j)
                    Dim drr As UltraDataRow = grr.ListObject

                    grr.Tag = qryPos(j)
                    drr.Tag = qryPos(j)
                    With drr
                        .SetCellValue("pkey", qryPos(j).pkey)
                        .SetCellValue("pos_no", qryPos(j).pos_no)
                        .SetCellValue("prod_no", qryPos(j).prod_no)
                        .SetCellValue("prod_name", qryPos(j).prod_name)
                        .SetCellValue("prod_spec", qryPos(j).prod_spec)
                        .SetCellValue("prod_unit", qryPos(j).prod_unit)
                        .SetCellValue("qty", qryPos(j).qty)
                        .SetCellValue("rec_qty", qryPos(j).rec_qty)
                        .SetCellValue("rec_rest", qryPos(j).qty - qryPos(j).rec_qty)
                    End With
                Next
        End Select
        
    End Sub

    Private Sub gridPos_SelectionDrag(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles gridPos.SelectionDrag
        gridPos.DoDragDrop(gridPos.Selected.Rows, DragDropEffects.Copy)
    End Sub


    Private Sub UltraGrid1_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles lvRecPos.DragDrop
        'Dim dropIndex As Integer

        ''Get the position on the grid where the dragged row(s) are to be dropped. 
        ''get the grid coordinates of the row (the drop zone) 
        'Dim uieOver As UIElement = UltraGrid1.DisplayLayout.UIElement.ElementFromPoint(UltraGrid1.PointToClient(New Point(e.X, e.Y)))

        ''get the row that is the drop zone/or where the dragged row is to be dropped 
        'Dim ugrOver As UltraGridRow = TryCast(uieOver.GetContext(GetType(UltraGridRow), True), UltraGridRow)

        'If ugrOver IsNot Nothing Then
        'dropIndex = ugrOver.Index    'index/position of drop zone in grid 

        'get the dragged row(s)which are to be dragged to another position in the grid 
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        'get the count of selected rows and drop each starting at the dropIndex 

        For Each aRow As UltraGridRow In SelRows
            'move the selected row(s) to the drop zone 
            'UltraGrid1.Rows.Move(aRow, dropIndex)
            'Dim dr = dsPos.Rows.Add()
            'dr.SetCellValue("pos_no", aRow.Text)

            AddPosToList(aRow.GetCellValue("pos_no"))
        Next
        'End If

    End Sub

    Private Sub gridPos_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles gridPos.DoubleClickRow
        If e.Row.ParentRow Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub gridPos_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles gridPos.ClickCell
        If e.Cell.Row.ParentRow Is Nothing Then
            btnAdd.Enabled = True
        Else
            btnAdd.Enabled = False
        End If
    End Sub

    Private Sub UltraListView2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub lvRecPos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvRecPos.Click
        If lvRecPos.SelectedItems.Count > 0 Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub lvRecPos_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles lvRecPos.KeyDown
        If e.KeyCode = Keys.Delete Then
            btnRemove.PerformClick()
        End If
    End Sub

    Private Sub lvRecPos_ItemActivated(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinListView.ItemActivatedEventArgs) Handles lvRecPos.ItemActivated

    End Sub

    Private Sub lvRecPos_ItemSelectionChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinListView.ItemSelectionChangedEventArgs) Handles lvRecPos.ItemSelectionChanged
        If e.SelectedItems.Count > 0 Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If lvRecPos.SelectedItems.Count > 0 Then
            Dim pos_no As String = lvRecPos.SelectedItems(0).Text
            If MessageBox.Show(String.Format("確定從清單中移除此採購單 [{0}]?", pos_no), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                For i As Integer = dsRecItems.Rows.Count - 1 To 0 Step -1
                    If dsRecItems.Rows(i).GetCellValue("pos_no") = pos_no Then
                        dsRecItems.Rows.Remove(dsRecItems.Rows(i))
                    End If
                Next
                lvRecPos.Items.Remove(lvRecPos.SelectedItems(0))
            End If
        End If

    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If gridPos.Selected.Rows.Count > 0 Then
            Dim pos_no As String = gridPos.Selected.Rows(0).GetCellValue("pos_no")
            AddPosToList(pos_no)
        End If
    End Sub

    Sub AddPosToList(ByVal pos_no As String)
        Dim itm As UltraListViewItem
        For Each item In lvRecPos.Items
            If item.Text = pos_no Then
                Factory.ShowBalloonTip(String.Format("採購單 [{0}] 已存在於清單中", pos_no))
                Exit Sub
            End If
        Next

        itm = New UltraListViewItem
        itm.Key = pos_no
        itm.Value = pos_no
        itm.Appearance.Image = My.Resources.TaskDialog

        Dim itemsHasValue As Boolean = False
        Dim dr As UltraDataRow
        For Each item As UltraDataRow In dsPos.Rows
            If item.GetCellValue("pos_no") = pos_no Then
                For i As Integer = 0 To item.GetChildRows("pos010_items").Count - 1
                    With item.GetChildRows("pos010_items")(i)
                        If .GetCellValue("rec_rest") > 0 Then
                            Dim gr = grdRecItems.Rows.Band.AddNew
                            dr = gr.ListObject
                            Dim newRecItem As New rec010_item
                            newRecItem.pkey = Guid.NewGuid
                            gr.Tag = newRecItem

                            dr.Tag = item.GetChildRows("pos010_items")(i).Tag
                            dr.SetCellValue("pkey", Guid.NewGuid)
                            dr.SetCellValue("rec_no", receivingObj.rec_no)
                            dr.SetCellValue("pos_no", .GetCellValue("pos_no"))
                            dr.SetCellValue("pkey_pos010_items", .GetCellValue("pkey"))
                            dr.SetCellValue("prod_no", .GetCellValue("prod_no"))
                            dr.SetCellValue("prod_name", .GetCellValue("prod_name"))
                            dr.SetCellValue("prod_spec", .GetCellValue("prod_spec"))
                            dr.SetCellValue("prod_unit", .GetCellValue("prod_unit"))
                            dr.SetCellValue("qty", .GetCellValue("rec_rest"))
                            dr.SetCellValue("expired_count", 0)

                            newRecItem.rec_no = receivingObj.rec_no
                            newRecItem.pos_no = .GetCellValue("pos_no")
                            newRecItem.pkey_pos010_items = .GetCellValue("pkey")
                            newRecItem.prod_no = .GetCellValue("prod_no")
                            newRecItem.prod_name = .GetCellValue("prod_name")
                            If .GetCellValue("prod_spec") IsNot DBNull.Value Then
                                newRecItem.prod_spec = .GetCellValue("prod_spec")
                            End If
                            If .GetCellValue("prod_unit") IsNot DBNull.Value Then
                                newRecItem.prod_unit = .GetCellValue("prod_unit")
                            End If
                            newRecItem.qty = .GetCellValue("rec_rest")

                            itemsHasValue = True
                        End If
                    End With
                Next
                
            End If
        Next
        If itemsHasValue Then
            lvRecPos.Items.Add(itm)
        Else
            Factory.ShowBalloonTip("無收貨明細可新增", "新增提示")
        End If
    End Sub

    Private Sub frmReceivingEditor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub
    Private UpdateStatus As enuFormMode

    Sub LoadInit()
        Select Case formMode
            Case enuFormMode.create
                Me.Text = "新增收貨單"
                receivingObj = New rec010
                receivingObj.rec_no = Factory.GetNextNum("REC")
                rec_no = receivingObj.rec_no
                receivingObj.receiver_id = CurrentUser.instance.LoginInfo.emp_id
                receivingObj.receiver_name = CurrentUser.instance.LoginInfo.emp_name
                receivingObj.rec_date = DateTime.Now
                receivingObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                receivingObj.create_name = CurrentUser.instance.LoginInfo.emp_name
                receivingObj.create_date = DateTime.Now
                receivingObj.is_closed = False

                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                ExpiredList = New List(Of rec010_item_expired)
            Case enuFormMode.modfiy
                Me.Text = "修改收貨單"
                LoadData()
            Case enuFormMode.confirmed
                Me.Text = "收貨單(已結案)"
                UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = False
                LoadData()
                lvRecPos.AllowDrop = False
                grdRecItems.AllowDrop = False
                btnAdd.Enabled = False
                btnRemove.Enabled = False
                grdRecItems.Enabled = False
                lvRecPos.Enabled = False
        End Select
        BindControls()
    End Sub

    Private _rec_no As String
    Public Property rec_no() As String
        Get
            Return _rec_no
        End Get
        Set(ByVal value As String)
            _rec_no = value
        End Set
    End Property

    Sub LoadData()
        If Not bwLoad.IsBusy Then
            If receivingObj IsNot Nothing Then
                rec_no = receivingObj.rec_no
                sup_no = receivingObj.sup_no
                sup_name = receivingObj.sup_name

                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If

            
        End If
        
    End Sub

    Sub BindControls()
        lblReceivingNo.DataBindings.Add("text", receivingObj, "rec_no")
        txtReceiverName.DataBindings.Add("text", receivingObj, "receiver_name")
        txtReceiverName.DataBindings.Add("Tag", receivingObj, "receiver_id")
        dteReceiveDate.DataBindings.Add("value", receivingObj, "rec_date")
        lblSupName.DataBindings.Add("text", receivingObj, "sup_name")
        lblSupName.DataBindings.Add("Tag", receivingObj, "sup_no")
        txtComment.DataBindings.Add("text", receivingObj, "comment")
    End Sub

    Private Sub grdRecItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdRecItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty"
                Dim dc As rec010_item = e.Cell.Row.Tag
                dc.qty = e.Cell.Value
                'If Not Integer.TryParse(e.Cell.Text, Nothing) Then
                '    MessageBox.Show("收貨數量不允許輸入 非數值[字串/數字全形]資料", "警告", MessageBoxButtons.OK)
                '    e.Cell.CancelUpdate()
                'End If
        End Select
    End Sub

    Private Sub UltraGrid1_DragOver_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdRecItems.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).ParentRow IsNot Nothing Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub UltraGrid1_DragDrop_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdRecItems.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        Dim pos_no As String = ""
        Dim itm As UltraListViewItem

        For Each aRow As UltraGridRow In SelRows
            If aRow.GetCellValue("rec_rest") = 0 Then
                Continue For
            End If
            pos_no = aRow.GetCellValue("pos_no")

            For Each item As UltraDataRow In dsRecItems.Rows
                If item.GetCellValue("pkey_pos010_items") = aRow.GetCellValue("pkey") Then
                    Factory.ShowBalloonTip(String.Format("此項目 [{0}] 已存在於清單中", item.GetCellValue("prod_name")))
                    Exit Sub
                End If
            Next

            Dim existsPOS As Boolean = False
            For Each item In lvRecPos.Items
                If item.Text = pos_no Then
                    existsPOS = True
                End If
            Next
            If Not existsPOS Then
                itm = New UltraListViewItem
                itm.Tag = aRow.Tag
                itm.Key = pos_no
                itm.Value = pos_no
                itm.Appearance.Image = My.Resources.TaskDialog
                lvRecPos.Items.Add(itm)
            End If

            Dim gr = grdRecItems.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            Dim newRecItem As New rec010_item
            newRecItem.pkey = Guid.NewGuid
            With aRow
                gr.Tag = newRecItem
                dr.Tag = aRow.Tag
                dr.SetCellValue("pkey", Guid.NewGuid)
                dr.SetCellValue("rec_no", receivingObj.rec_no)
                dr.SetCellValue("pos_no", .GetCellValue("pos_no"))
                dr.SetCellValue("pkey_pos010_items", .GetCellValue("pkey"))
                dr.SetCellValue("prod_no", .GetCellValue("prod_no"))
                dr.SetCellValue("prod_name", .GetCellValue("prod_name"))
                dr.SetCellValue("prod_spec", .GetCellValue("prod_spec"))
                dr.SetCellValue("prod_unit", .GetCellValue("prod_unit"))
                dr.SetCellValue("qty", .GetCellValue("rec_rest"))
                dr.SetCellValue("expired_count", 0)

                newRecItem.rec_no = receivingObj.rec_no
                newRecItem.pos_no = .GetCellValue("pos_no")
                newRecItem.pkey_pos010_items = .GetCellValue("pkey")
                newRecItem.prod_no = .GetCellValue("prod_no")
                newRecItem.prod_name = .GetCellValue("prod_name")
                If .GetCellValue("prod_spec") IsNot DBNull.Value Then
                    newRecItem.prod_spec = .GetCellValue("prod_spec")
                End If
                If .GetCellValue("prod_unit") IsNot DBNull.Value Then
                    newRecItem.prod_unit = .GetCellValue("prod_unit")
                End If
                newRecItem.qty = .GetCellValue("rec_rest")
            End With
        Next
    End Sub

    Function ValidateExpiredDate() As Boolean
        grdRecItems.PerformAction(UltraGridAction.ExitEditMode)
        Dim retVal = True
        For Each gr In grdRecItems.Rows
            Dim dc As rec010_item = gr.Tag
            Dim pkey As Guid = dc.pkey
            Dim intQty = dc.qty
            Dim ExpiredQty = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted _
                                                   AndAlso p.pkey_rec_item = pkey).ToList().Sum(Function(p) p.qty)

            If intQty <> ExpiredQty Then
                MessageBox.Show("尚有收貨數量未設定有效期" & vbCrLf & "所有數量都必須設定有效期", "警告", MessageBoxButtons.OK)
                retVal = False
                Exit For
            End If
        Next
        Return retVal
    End Function

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        'Dim rs As New ReturnStatus
        grdRecItems.Tag = False
        grdRecItems.PerformAction(UltraGridAction.ExitEditMode)
        If grdRecItems.Tag = True Then
            Exit Sub
        End If
        Select Case e.Tool.Key
            Case "mnuClose"
                If IsDataDirty Then
                    If MessageBox.Show("資料已更更, 但尚未儲存" & vbCrLf & "確定放業已變更資料?", "警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                        Exit Sub
                    End If
                End If
                Me.Close()
            Case "mnuSave"
                If Not ValidateExpiredDate() Then
                    Exit Sub
                End If
                Dim recItem As rec010_item
                RecItems = New List(Of rec010_item)
                For Each item As UltraGridRow In grdRecItems.Rows
                    Dim dc As rec010_item = item.Tag
                    recItem = New rec010_item
                    With recItem
                        .pkey = dc.pkey
                        .rec_no = receivingObj.rec_no ' dc.rec_no
                        .pos_no = dc.pos_no
                        .pkey_pos010_items = dc.pkey_pos010_items
                        .prod_no = dc.prod_no
                        .prod_name = dc.prod_name
                        .prod_spec = dc.prod_spec
                        .prod_unit = dc.prod_unit
                        .qty = dc.qty
                    End With
                    RecItems.Add(recItem)
                Next

                UpdateStatus = enuFormMode.modfiy
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("收貨資料儲存中...")
                    bwUpdate.RunWorkerAsync(UpdateStatus)
                End If
            Case "mnuDelete"
                Dim rec_no As String = receivingObj.rec_no
                If MessageBox.Show(String.Format("確定刪除此筆收貨單 [{0}] ??", rec_no), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    Dim rs As ReturnStatus = SupFactory.DeleteRec(rec_no)
                    If rs.IsSuccess Then
                        formMode = enuFormMode.deleted
                        Factory.ShowBalloonTip(String.Format("收貨單 [{0}] 已刪除", rec_no))
                        DialogResult = Windows.Forms.DialogResult.OK
                        Me.Close()
                    Else
                        Factory.ShowBalloonTip(String.Format("收貨單 [{0}] 刪除失敗" & vbCrLf & "原因: " & rs.message, rec_no), "刪除失敗")
                    End If
                End If
            Case "mnuConfirm"

                If Not ValidateExpiredDate() Then
                    Exit Sub
                End If
                grdRecItems.PerformAction(UltraGridAction.ExitEditMode)
                RecItems = New List(Of rec010_item)
                Dim recItem As rec010_item
                RecItems = New List(Of rec010_item)
                For Each item As UltraGridRow In grdRecItems.Rows
                    Dim dc As rec010_item = item.Tag
                    recItem = New rec010_item
                    With recItem
                        .pkey = dc.pkey
                        .rec_no = receivingObj.rec_no ' dc.rec_no
                        .pos_no = dc.pos_no
                        .pkey_pos010_items = dc.pkey_pos010_items
                        .prod_no = dc.prod_no
                        .prod_name = dc.prod_name
                        .prod_spec = dc.prod_spec
                        .prod_unit = dc.prod_unit
                        .qty = dc.qty
                    End With
                    RecItems.Add(recItem)
                Next

                If Not bwUpdate.IsBusy Then
                    UpdateStatus = enuFormMode.confirmed
                    pb.ShowLoadingBar("收貨確認中...")
                    bwUpdate.RunWorkerAsync(UpdateStatus)
                End If
        End Select
    End Sub

    Dim pb As New frmLoadingData
    Private _recitems As List(Of rec010_item)
    Public Property RecItems() As List(Of rec010_item)
        Get
            Return _recitems
        End Get
        Set(ByVal value As List(Of rec010_item))
            _recitems = value
        End Set
    End Property

    Function UpdateRec(ByVal status As enuFormMode) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            If dsRecItems.Rows.Count = 0 Then
                Throw New Exception("收貨明細不可空白")
            End If
            Select Case status
                Case enuFormMode.confirmed
                    receivingObj.is_closed = True
            End Select

            rs = SupFactory.UpdateRec010(receivingObj)
            If Not rs.IsSuccess Then
                Throw New Exception(rs.message)
            End If

            rs = SupFactory.UpdateRecItems(receivingObj.rec_no, RecItems)
            If Not rs.IsSuccess Then
                Throw New Exception(rs.message)
            End If
            rs = SupFactory.UpdateExpiredList(ExpiredList)
            If Not rs.IsSuccess Then
                Throw New Exception(rs.message)
            End If

            '判斷採購單是否結案
            Dim pos_no As String = ""
            Dim rec_no As String = ""
            For Each item As UltraListViewItem In lvRecPos.Items
                pos_no = item.Text
                rs = SupFactory.UpdatePOS_Status(pos_no, SupFactory.MatchRecPosItems(pos_no))
                If Not rs.IsSuccess Then
                    Throw New Exception(rs.message)
                End If
            Next

            Select Case status
                Case enuFormMode.confirmed
                    '將收貨項目加入inv010
                    SupFactory.AddRecItemsToInv010(RecItems, ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList)
            End Select
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdRecItems.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            Dim prod_name As String = e.Rows(0).GetCellValue("prod_name")
            If MessageBox.Show(String.Format("確定從清單中移除此項目 [{0}]", prod_name), "移除警告", MessageBoxButtons.OKCancel) <> Windows.Forms.DialogResult.OK Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdRecItems.AfterSelectChange
        'If UltraGrid1.Selected.Rows.Count > 0 Then
        '    btnRemove.Enabled = True
        'Else
        '    btnRemove.Enabled = False
        'End If
    End Sub

    Private Sub lvRecPos_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvRecPos.Leave
        btnRemove.Enabled = False
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        If receivingObj IsNot Nothing Then
            receivingObj.comment = txtComment.Text
        End If
    End Sub

    Private Sub btnChangeReceiver_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChangeReceiver.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            receivingObj.receiver_name = frm.returnEMP.emp_name
            receivingObj.receiver_id = frm.returnEMP.emp_id
            frm.Dispose()
        End If
    End Sub

    Private Sub dteReceiveDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dteReceiveDate.ValueChanged
        If receivingObj IsNot Nothing Then
            receivingObj.rec_date = dteReceiveDate.Value
        End If
    End Sub

    Private Sub UltraGrid1_AfterRowsDeleted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdRecItems.AfterRowsDeleted
        Dim existPosNo As Boolean = False
        For i As Integer = lvRecPos.Items.Count - 1 To 0 Step -1
            existPosNo = False
            For Each item As UltraDataRow In dsRecItems.Rows
                If item.GetCellValue("pos_no") = lvRecPos.Items(i).Text Then
                    existPosNo = True
                End If
            Next
            If Not existPosNo Then
                lvRecPos.Items.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim status As enuFormMode = e.Argument
        e.Result = UpdateRec(status)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              Dim NeedNotified As Boolean = SupFactory.instance.確認是否回報多點系統(RecItems)
                                              If receivingObj.is_closed = True AndAlso NeedNotified Then
                                                  Dim frmReport As New frm收貨完成回覆系統
                                                  frmReport.RecItems = RecItems
                                                  frmReport.ShowDialog(Me)
                                              End If
                                              Select Case UpdateStatus
                                                  Case enuFormMode.confirmed
                                                      Factory.ShowBalloonTip("收貨確認完成")
                                                  Case Else
                                                      Factory.ShowBalloonTip("收貨資料修改完成")
                                              End Select

                                              DialogResult = Windows.Forms.DialogResult.OK
                                              Me.Close()
                                          Else
                                              Select Case UpdateStatus
                                                  Case enuFormMode.confirmed
                                                      MessageBox.Show(rs.message, "確認收貨失敗", MessageBoxButtons.OK)
                                                  Case Else
                                                      MessageBox.Show(rs.message, "修改收貨單失敗", MessageBoxButtons.OK)
                                              End Select
                                          End If
                                      End Sub))
    End Sub

    Private Sub grdRecItems_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdRecItems.BeforeCellUpdate
        'Select Case e.Cell.Column.Key
        '    Case "qty"
        '        If Not Integer.TryParse(e.Cell.Text, Nothing) Then
        '            e.Cancel = True
        '            MessageBox.Show("收貨數量不允許輸入 非數值[字串/數字全形]資料", "警告", MessageBoxButtons.OK)
        '        End If
        'End Select

    End Sub

    Private Sub grdRecItems_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles grdRecItems.Validating

    End Sub

    Private Sub grdRecItems_BeforeExitEditMode(sender As Object, e As UltraWinGrid.BeforeExitEditModeEventArgs) Handles grdRecItems.BeforeExitEditMode
        If grdRecItems.ActiveCell IsNot Nothing Then
            Select Case grdRecItems.ActiveCell.Column.Key
                Case "qty"
                    Dim val = grdRecItems.ActiveCell.Text
                    If Not Integer.TryParse(grdRecItems.ActiveCell.Text, Nothing) Then
                        MessageBox.Show(String.Format("收貨數量不允許輸入 非數值[字串/數字全形]資料 [{0}]", val), "驗證錯誤", MessageBoxButtons.OK)
                        grdRecItems.Tag = True
                        e.Cancel = True
                        grdRecItems.ActiveCell.SelectAll()
                    End If
            End Select
        End If
    End Sub

    Private _posList As List(Of pos010)
    Public Property PosList() As List(Of pos010)
        Get
            Return _posList
        End Get
        Set(ByVal value As List(Of pos010))
            _posList = value
        End Set
    End Property
    Private _recitemList As List(Of rec010_item)
    Public Property RecItemList() As List(Of rec010_item)
        Get
            Return _recitemList
        End Get
        Set(ByVal value As List(Of rec010_item))
            _recitemList = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        PosList = SupFactory.GetPOSbySupNo(sup_no)
        RecItemList = SupFactory.GetRec_ItemsByRecNo(rec_no)
        ExpiredList = SupFactory.GetExpiredList(rec_no)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()

                           dsPos.Rows.Clear()
                           dsPos.Rows.SetCount(PosList.Count)
                           Dim pos_no As String = ""
                           For i As Integer = 0 To PosList.Count - 1
                               pos_no = PosList(i).pos_no

                               Dim gr = gridPos.Rows(i)
                               Dim dr As UltraDataRow = gr.ListObject
                               gr.Tag = PosList(i)
                               dr.Tag = PosList(i)
                               With dr
                                   .SetCellValue("pos_no", PosList(i).pos_no)
                                   .SetCellValue("item_count", PosList(i).item_count)


                               End With
                               gr.Update()
                           Next

                           Dim itm As UltraListViewItem
                           dsRecItems.Rows.Clear()
                           dsRecItems.Rows.SetCount(RecItemList.Count)
                           For i As Integer = 0 To RecItemList.Count - 1
                               Dim gr = grdRecItems.Rows(i)
                               Dim dr As UltraDataRow = gr.ListObject
                               Dim pkey As Guid = RecItemList(i).pkey
                               gr.Tag = RecItemList(i)
                               dr.Tag = RecItemList(i)
                               pos_no = RecItemList(i).pos_no

                               Dim existsPOS As Boolean = False
                               For Each item In lvRecPos.Items
                                   If item.Text = pos_no Then
                                       existsPOS = True
                                   End If
                               Next
                               If Not existsPOS Then
                                   itm = New UltraListViewItem
                                   itm.Tag = RecItemList(i)
                                   itm.Key = pos_no
                                   itm.Value = pos_no
                                   itm.Appearance.Image = My.Resources.TaskDialog
                                   lvRecPos.Items.Add(itm)
                               End If

                               'Dim dr = dsRecItems.Rows.Add
                               With RecItemList(i)
                                   dr.SetCellValue("pkey", .pkey)
                                   dr.SetCellValue("rec_no", .rec_no)
                                   dr.SetCellValue("pos_no", .pos_no)
                                   dr.SetCellValue("pkey_pos010_items", .pkey_pos010_items)
                                   dr.SetCellValue("prod_no", .prod_no)
                                   dr.SetCellValue("prod_name", .prod_name)
                                   dr.SetCellValue("prod_spec", .prod_spec)
                                   dr.SetCellValue("prod_unit", .prod_unit)
                                   dr.SetCellValue("qty", .qty)

                                   Dim expired_list = ExpiredList.Where(Function(p) p.pkey_rec_item = pkey).ToList()
                                   Dim expired_count = expired_list.Count
                                   dr.SetCellValue("expired_count", expired_count)
                               End With
                               gr.Update()
                           Next
                       End Sub)
    End Sub

    Dim IsDataDirty As Boolean = False
    Private Sub grdRecItems_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdRecItems.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "expired_count"
                grdRecItems.PerformAction(UltraGridAction.ExitEditMode)
                Dim dc As rec010_item = e.Cell.Row.Tag
                If dc.qty <= 0 Then
                    MessageBox.Show("尚未填入收貨數量", "提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
                Dim frm As New frm收貨到期日
                frm.rec_item = dc
                Dim pkey As Guid = dc.pkey
                'Dim expired_list = ExpiredList.Where(Function(p) p.pkey_rec_item = pkey).ToList
                frm.ExpiredList = ExpiredList
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    Dim expired_list = frm.ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.pkey_rec_item = dc.pkey).ToList
                    Dim expired_count = expired_list.Count
                    e.Cell.Value = expired_count

                    LoadRecItem(e.Cell.Row)
                    IsDataDirty = True
                End If
        End Select
    End Sub

    Sub LoadRecItem(gr As UltraGridRow)
        Dim dr As UltraDataRow = gr.ListObject
        Dim dc As rec010_item = gr.Tag
        Dim pkey = dc.pkey
        Dim expired_list = ExpiredList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.pkey_rec_item = pkey).ToList()
        Dim expired_count = expired_list.Count
        dr.GetChildRows("expired").Clear()
        dr.GetChildRows("expired").SetCount(expired_count)
        For j As Integer = 0 To expired_count - 1
            Dim grr = gr.ChildBands("expired").Rows(j)
            Dim drr As UltraDataRow = grr.ListObject
            drr.SetCellValue("yr", expired_list(j).yr)
            drr.SetCellValue("mon", expired_list(j).mon)
            drr.SetCellValue("qty", expired_list(j).qty)
            grr.Update()
        Next
    End Sub

    Private Sub grdRecItems_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdRecItems.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "rec_items"
                LoadRecItem(e.Row)
        End Select
    End Sub

    Private Sub grdRecItems_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdRecItems.DoubleClickCell
        Select Case e.Cell.Row.Band.Key
            Case "rec_items"
                e.Cell.Row.Expanded = Not e.Cell.Row.Expanded
        End Select
    End Sub
End Class