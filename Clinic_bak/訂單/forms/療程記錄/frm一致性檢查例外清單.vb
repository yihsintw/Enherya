Imports System.ComponentModel

Public Class frm一致性檢查例外清單
    Private Sub frm一致性檢查例外清單_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "儲存變更"
                grdResult.PerformAction(UltraGridAction.ExitEditMode)

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存變更中....")
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Dim healMasters As New List(Of heal_master)
    Dim healItems As New List(Of heal_item)
    Dim healParts As New List(Of heal_part)
    Dim healDetails As New List(Of heal_detail)

    Private Sub frm一致性檢查例外清單_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("資料載入中...")
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Dim exceptNames As List(Of record_exception_name)
    Dim exceptItems As List(Of record_exception_item)
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        exceptNames = OrderFactory.GetRecordExceptionNames
        exceptItems = OrderFactory.GetRecordExceptionItems
        healMasters = Treatment.instance.GetHealMastersAll(False)
        healItems = Treatment.instance.GetHealItems()
        healParts = Treatment.instance.GetHealParts(Nothing)
        healDetails = Treatment.instance.GetHealDetails()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim exNames = exceptNames.ToList()
                        exNames.Insert(0, New record_exception_name With {.except_descr = "全部", .except_name = ""})
                        cbxExceptionName.DataSource = exNames
                        cbxExceptionName.DisplayMember = "except_descr"
                        cbxExceptionName.ValueMember = "except_name"
                        cbxExceptionName.SelectedIndex = 0

                        Dim lstMaster = healMasters.ToList()
                        lstMaster.Insert(0, New heal_master With {.heal_no = "", .full_name = "全部", .description = "全部"})
                        For Each item In lstMaster
                            Dim heal_no As String = item.heal_no
                            Dim cnt = healDetails.Where(Function(p) p.heal_no = heal_no).ToList().Count
                            If Not String.IsNullOrEmpty(heal_no) Then
                                item.description = String.Format("{0}({1})", item.full_name, cnt)
                            End If
                        Next
                        cbxHealMaster.DataSource = lstMaster
                        cbxHealMaster.DisplayMember = "description"
                        cbxHealMaster.ValueMember = "heal_no"
                        cbxHealMaster.SelectedIndex = 0

                        Dim lstItem As New List(Of heal_item)
                        lstItem.Add(New heal_item With {.heal_item_no = "", .description = "全部"})
                        cbxHealItem.DataSource = lstItem
                        cbxHealItem.DisplayMember = "description"
                        cbxHealItem.ValueMember = "heal_item_no"

                        Dim lstPart As New List(Of heal_part)
                        lstPart.Add(New heal_part With {.heal_part_no = "", .full_name = "全部", .description = "全部"})
                        cbxHealPart.DataSource = lstPart
                        cbxHealPart.DisplayMember = "description"
                        cbxHealPart.ValueMember = "heal_part_no"

                        Dim lstDetail As New List(Of heal_detail)
                        lstDetail.Add(New heal_detail With {.heal_detail_no = "", .full_name = "全部", .description = "全部"})
                        cbxHealDetail.DataSource = lstDetail
                        cbxHealDetail.DisplayMember = "description"
                        cbxHealDetail.ValueMember = "heal_detail_no"

                        LoadItems()
                    End Sub)
    End Sub

    Sub LoadItems()
        Dim except_name = cbxExceptionName.Value
        Dim lst = exceptItems.OrderBy(Function(p) p.except_name).ToList()
        If Not String.IsNullOrEmpty(except_name) Then
            lst = lst.Where(Function(p) p.except_name = except_name).ToList()
        End If
        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As record_exception_item = lst(i)
            gr.Tag = lst(i)
            dr.Tag = lst(i)
            dr.SetCellValue("except_descr", dc.except_descr)
            dr.SetCellValue("heal_detail_no", dc.heal_detail_no)
            dr.SetCellValue("item_name", dc.item_name)

            gr.Update()
        Next

        lblTotalCount.Text = String.Format("{0} 筆數", lst.Count)
    End Sub

    Private Sub cbxHealMaster_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealMaster.SelectionChanged
        Dim heal_no As String = cbxHealMaster.Value
        Dim lstItem As New List(Of heal_item)
        lstItem.Add(New heal_item With {.heal_item_no = "", .item_name = "全部", .description = "全部"})
        Dim lstPart As New List(Of heal_part)
        lstPart.Add(New heal_part With {.heal_part_no = "", .item_name = "全部", .description = "全部"})
        Dim lstDetail As New List(Of heal_detail)
        lstDetail.Add(New heal_detail With {.heal_detail_no = "", .detail_name = "全部", .description = "全部"})

        If Not String.IsNullOrEmpty(heal_no) Then
            Dim lst = healItems.Where(Function(p) p.heal_no = heal_no).ToList()
            lstItem.AddRange(lst)
        End If
        For Each item In lstItem
            Dim heal_item_no = item.heal_item_no
            If Not String.IsNullOrEmpty(heal_item_no) Then
                Dim detail_cnt = healDetails.Where(Function(p) p.heal_item_no = heal_item_no).Count
                item.description = String.Format("{0}({1})", item.full_name, detail_cnt)
            End If
        Next
        cbxHealItem.DataSource = lstItem
        cbxHealPart.DataSource = lstPart
        cbxHealDetail.DataSource = lstDetail

        cbxHealItem.SelectedIndex = 0
    End Sub

    Private Sub cbxHealItem_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealItem.SelectionChanged
        Dim heal_item_no As String = cbxHealItem.Value

        Dim lstPart As New List(Of heal_part)
        lstPart.Add(New heal_part With {.heal_part_no = "", .item_name = "全部", .description = "全部"})
        Dim lstDetail As New List(Of heal_detail)
        lstDetail.Add(New heal_detail With {.heal_detail_no = "", .detail_name = "全部", .description = "全部"})

        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim lstD = healDetails.Where(Function(p) p.heal_item_no = heal_item_no).ToList()
            Dim lstP = lstD.Select(Function(p) p.heal_part_no).Distinct()
            Dim lst = healParts.Where(Function(p) lstP.Contains(p.heal_part_no)).ToList()
            lstPart.AddRange(lst)
        End If
        For Each item In lstPart
            Dim heal_part_no As String = item.heal_part_no
            If Not String.IsNullOrEmpty(heal_part_no) Then
                Dim lstD = healDetails.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList()
                Dim cnt = lstD.Count
                item.description = String.Format("{0}({1})", item.full_name, cnt)
            End If
        Next
        cbxHealPart.DataSource = lstPart
        cbxHealDetail.DataSource = lstDetail
        cbxHealPart.SelectedIndex = 0
    End Sub

    Private Sub cbxHealPart_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealPart.SelectionChanged
        Dim heal_item_no As String = cbxHealItem.Value
        Dim heal_part_no As String = cbxHealPart.Value

        Dim lstDetail As New List(Of heal_detail)
        lstDetail.Add(New heal_detail With {.heal_detail_no = "", .detail_name = "全部", .description = "全部"})

        If Not String.IsNullOrEmpty(heal_part_no) Then
            Dim lst = healDetails.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList()
            lstDetail.AddRange(lst)
        End If
        For Each item In lstDetail
            Dim heal_detail_no As String = item.heal_detail_no
            If Not String.IsNullOrEmpty(heal_detail_no) Then
                item.description = item.detail_full_name
            End If
        Next
        cbxHealDetail.DataSource = lstDetail
        cbxHealDetail.SelectedIndex = 0
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim except_name As String = cbxExceptionName.Value
        Dim except_descr As String = cbxExceptionName.Text

        Dim heal_no As String = cbxHealMaster.Value

        Dim heal_item_no As String = cbxHealItem.Value
        Dim heal_part_no As String = cbxHealPart.Value
        Dim heal_detail_no As String = cbxHealDetail.Value
        Dim item_level As Integer = 1
        Dim item_no As String = heal_no
        If String.IsNullOrEmpty(heal_no) Then
            MessageBox.Show("至少指定一項療程代碼", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        If Not String.IsNullOrEmpty(heal_detail_no) Then
            item_level = 4
            item_no = heal_detail_no
        ElseIf Not String.IsNullOrEmpty(heal_part_no) Then
            item_level = 3
            item_no = String.Format("{0}-{1}", heal_item_no, heal_part_no)
        ElseIf Not String.IsNullOrEmpty(heal_item_no) Then
            item_level = 2
            item_no = heal_item_no
        End If
        If Not String.IsNullOrEmpty(except_name) Then
            Dim obj As New record_exception_item
            obj.RecordState = BaseBeauty.enuRecordState.Inserted
            With obj
                .pkey = Guid.NewGuid
                .except_name = except_name
                .except_descr = except_descr
                .heal_detail_no = item_no
                .item_level = item_level
                Dim item_name As String = ""
                Select Case item_level
                    Case 1
                        item_name = healMasters.Where(Function(p) p.heal_no = heal_no).FirstOrDefault.item_name
                    Case 2
                        Dim mst = healMasters.Where(Function(p) p.heal_no = heal_no).FirstOrDefault
                        Dim itm = healItems.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
                        item_name = String.Format("{0}/{1}", mst.item_name, itm.item_name)
                    Case 3
                        Dim mst = healMasters.Where(Function(p) p.heal_no = heal_no).FirstOrDefault
                        Dim itm = healItems.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
                        Dim prt = healParts.Where(Function(p) p.heal_part_no = heal_part_no).FirstOrDefault
                        item_name = String.Format("{0}/{1}/{2}", mst.item_name, itm.item_name, prt.item_name)
                    Case 4
                        Dim mst = healMasters.Where(Function(p) p.heal_no = heal_no).FirstOrDefault
                        Dim itm = healItems.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
                        Dim prt = healParts.Where(Function(p) p.heal_part_no = heal_part_no).FirstOrDefault
                        Dim dtl = healDetails.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                        item_name = String.Format("{0}/{1}/{2}/{3}", mst.item_name, itm.item_name, prt.item_name, dtl.detail_name)
                End Select
                .item_name = item_name
            End With
            exceptItems.Add(obj)
            ChangeSaveChangeStatus(True)
            LoadItems()
        End If
    End Sub

    Dim IsDataDirty As Boolean = False
    Sub ChangeSaveChangeStatus(IsEnabled As Boolean)
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = IsEnabled

        IsDataDirty = IsEnabled
    End Sub

    Private Sub cbxExceptionName_SelectionChanged(sender As Object, e As EventArgs) Handles cbxExceptionName.SelectionChanged
        Dim except_name As String = cbxExceptionName.Value
        If Not String.IsNullOrEmpty(except_name) Then
            btnAdd.Enabled = True
        Else
            btnAdd.Enabled = False
        End If
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        If grdResult.Selected.Rows.Count > 0 Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If grdResult.Selected.Rows.Count > 0 Then
            grdResult.Selected.Rows(0).Delete(False)
        End If
    End Sub

    Private Sub grdResult_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdResult.AfterRowsDeleted
        ChangeSaveChangeStatus(True)
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            If MessageBox.Show("確定移除選定的項目?", "移除警告", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Dim dc As record_exception_item = e.Rows(0).Tag
                dc.RecordState = BaseBeauty.enuRecordState.Deleted
            Else
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub cbxExceptionName_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxExceptionName.SelectionChangeCommitted
        LoadItems()
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = OrderFactory.UpdateRecordExceptionItems(exceptItems)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            ChangeSaveChangeStatus(False)
                            Factory.ShowBalloonTip("儲存變更成功")
                        Else
                            MessageBox.Show(rs.message, "儲存變更失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class