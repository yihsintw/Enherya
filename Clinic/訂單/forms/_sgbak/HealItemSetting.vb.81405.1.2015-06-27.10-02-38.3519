Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinListView

Public Class HealItemSetting
    Delegate Sub deleSendMessage(ByVal msg As String, ByVal title As String)
    Event OnSendMessage As deleSendMessage

    Const app_code As String = "CurePrice"
    Sub SendMessage(ByVal message As String, ByVal title As String)
        RaiseEvent OnSendMessage(message, title)
    End Sub

    Private Sub HealItemSetting_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.WindowState = FormWindowState.Normal
    End Sub

    Private Sub HealItemSetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadInit()

    End Sub

    Public healMasters As List(Of heal_master)
    Public healItems As List(Of heal_item)
    Public healDetails As List(Of heal_detail)
    Public EventComboList As List(Of heal_event_combo)

    Sub LoadInit()
        '載入療程項目代碼
        healMasters = Treatment.instance.GetHealMastersAll(Nothing)
        For Each item In healMasters
            If item.image_content Is Nothing Then
                item.image_content = ImageList1.Images("no_picture")
            End If
        Next
        bsMaster.DataSource = healMasters

        healItems = Treatment.instance.GetHealItems("", Nothing)

        For Each item In healItems
            If item.image_content Is Nothing Then
                item.image_content = ImageList1.Images("no_picture")
            End If
        Next
        bsItem.DataSource = healItems

        healDetails = Treatment.instance.GetHealDetails("", Nothing)
        For Each item In healDetails
            If item.image_content Is Nothing Then
                item.image_content = ImageList1.Images("no_picture")
            End If
        Next
        bsDetail.DataSource = healDetails

        EventComboList = Treatment.instance.GetEventComboList

        '載入分類
        Dim lvl1List = Treatment.instance.GetItemRootByType("H")
        lbxItemLvl1.DataSource = lvl1List
        lbxItemLvl1.DisplayMember = "DisplayName"
        lbxItemLvl1.ValueMember = "pkey_root"
        If lbxItemLvl1.Items.Count > 0 Then
            lbxItemLvl1.SelectedIndex = 0
        End If
    End Sub

    Private Sub lbxHealItem_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealItem.SelectedIndexChanged
        If lbxHealItem.SelectedIndices.Count > 0 Then
            If lbxHealItem.SelectedValue.GetType Is GetType(String) Then
                Dim heal_item_no As String = lbxHealItem.SelectedValue
                bsDetail.DataSource = healDetails.Where(Function(p) p.heal_item_no = heal_item_no).ToList()
                lbxHealDetail.DataSource = bsDetail
                lbxHealDetail.DisplayMember = "full_name"
                lbxHealDetail.ValueMember = "heal_detail_no"
                lbxHealDetail.SelectedIndex = -1

            End If
        End If
    End Sub

    Private Sub mnuModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub pnlHealItem_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles pnlHealItem.Paint

    End Sub


    Private Sub lbxHealItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealItem.Click
        If lbxHealItem.SelectedIndices.Count > 0 Then
            pnlContent.Controls.Clear()
            Dim ctrl As ucHealItem = Nothing
            pnlContent.Controls.Clear()
            ctrl = New ucHealItem
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealItemObject = lbxHealItem.SelectedItem
            AddHandler ctrl.OnSendMessage, AddressOf SendMessage
            pnlContent.Controls.Add(ctrl)
        End If
    End Sub

    Sub OnChangeLevelCompleted(ByVal sender As heal_master)
        'lbxItemLvl1_SelectedIndexChanged(Nothing, Nothing)
        Dim pkey As Guid
        If lbxItemLvl1.SelectedValue.GetType() Is GetType(item_root) Then
            pkey = CType(lbxItemLvl1.SelectedValue, item_root).pkey_root
        ElseIf lbxItemLvl1.SelectedValue.GetType() Is GetType(Guid) Then
            pkey = lbxItemLvl1.SelectedValue
        End If

        If healMasters IsNot Nothing Then
            bsMaster.DataSource = healMasters.Where(Function(p) p.pkey_root = pkey).ToList()
        End If
    End Sub

    Private Sub lbxHealDetail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealDetail.Click
        If lbxHealDetail.SelectedIndices.Count > 0 Then
            pnlContent.Controls.Clear()
            Dim ctrl As ucHealDetail_ins = Nothing
            pnlContent.Controls.Clear()
            ctrl = New ucHealDetail_ins
            ctrl.FormMode = ucHealDetail_ins.enuFormMode.Modify
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealDetailObject = lbxHealDetail.SelectedItem

            If ucbxHealMaster.SelectedItems.Count > 0 Then
                Dim MasterInst = ucbxHealMaster.SelectedItems(0).Tag
                If MasterInst IsNot Nothing Then
                    ctrl.HealMasterInst = MasterInst
                End If
            End If

            Dim heal_detail_no = ctrl.HealDetailObject.heal_detail_no
            Dim detailEventCombo = EventComboList.Where(Function(p) p.heal_detail_no = heal_detail_no).ToList
            ctrl.EventComboList = detailEventCombo

            ctrl.HealMasters = healMasters
            ctrl.HealItems = healItems
            ctrl.HealDetails = healDetails


            AddHandler ctrl.OnSendMessage, AddressOf SendMessage
            AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
            pnlContent.Controls.Add(ctrl)
            pnlContent.VerticalScroll.Enabled = True
            ctrl.Dock = DockStyle.Top

        End If
    End Sub

    Private Sub btnAddMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddMaster.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
            Exit Sub
        End If

        pnlContent.Controls.Clear()
        Dim newObj As New heal_master
        newObj.image_content = ImageList1.Images("no_picture")
        Dim ctrl As New ucHealMaster
        ctrl.CurrentFormMode = Factory.enuFormMode.Insert
        ctrl.HealMasterObject = newObj
        ctrl.Width = pnlContent.Width
        AddHandler ctrl.OnSendMessage, AddressOf SendMessage
        AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
        pnlContent.Controls.Add(ctrl)
    End Sub

    Sub OnExecuteCompleted(ByVal sender As Object, ByVal healType As String, ByVal executeType As String)

        Select Case healType
            Case "master"
                If executeType = "insert" Then
                    'bsMaster.Add(sender)
                    'bsMaster.MoveLast()
                    healMasters.Add(sender)

                    Dim itm As New UltraListViewItem
                    itm.Tag = sender
                    itm.Key = CType(sender, heal_master).heal_no
                    itm.Value = CType(sender, heal_master).full_name
                    If sender.GetType() Is GetType(heal_master) AndAlso CType(sender, heal_master).is_deleted.HasValue AndAlso CType(sender, heal_master).is_deleted.Value Then
                        itm.Appearance.Image = ImageList1.Images(3)
                    ElseIf sender.GetType() Is GetType(heal_master) AndAlso CType(sender, heal_master).event_combo Then
                        itm.Appearance.Image = ImageList1.Images(2)
                    Else
                        itm.Appearance.Image = ImageList1.Images(1)
                    End If
                    ucbxHealMaster.Items.Add(itm)
                    ucbxHealMaster.MainColumn.Text = String.Format(String.Format("選取:{0}", CType(sender, heal_master).item_name))

                    pnlContent.Controls.Clear()
                    Dim ctrl As New ucHealMaster
                    ctrl.HealMasterObject = sender
                    ctrl.Width = pnlContent.Width
                    ctrl.CurrentFormMode = Factory.enuFormMode.Edit
                    pnlContent.Controls.Add(ctrl)

                ElseIf executeType = "update" Then
                    ' CType(bsMaster.Current, heal_master).item_name = CType(sender, heal_master).item_name
                    Dim qry = healMasters.Where(Function(p) p.heal_no = CType(sender, heal_master).heal_no).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.item_name = CType(sender, heal_master).item_name
                        qry.pkey_root = CType(sender, heal_master).pkey_root
                        qry.log_type = CType(sender, heal_master).log_type

                        'For Each item In UltraListView1.Items
                        '    If item.Key = CType(sender, heal_master).heal_no Then
                        '        item.Value = CType(sender, heal_master).full_name
                        '        Exit For
                        '    End If
                        'Next
                    End If

                    lbxItemLvl1_SelectedIndexChanged(Nothing, Nothing)

                End If
            Case "item"
                If executeType = "insert" Then
                    bsItem.Add(sender)
                    bsItem.MoveLast()
                    healItems.Add(sender)
                    pnlContent.Controls.Clear()
                    Dim ctrl As New ucHealItem
                    ctrl.HealItemObject = sender
                    ctrl.Width = pnlContent.Width
                    ctrl.CurrentFormMode = Factory.enuFormMode.Edit
                    pnlContent.Controls.Add(ctrl)

                ElseIf executeType = "update" Then
                End If
            Case "detail"
                If executeType = "insert" Then
                    bsDetail.Add(sender)
                    bsDetail.MoveLast()
                    healDetails.Add(sender)
                    pnlContent.Controls.Clear()
                    Dim ctrl As New ucHealDetail_ins
                    ctrl.FormMode = ucHealDetail_ins.enuFormMode.Modify
                    ctrl.HealDetailObject = sender
                    ctrl.Width = pnlContent.Width
                    ctrl.CurrentFormMode = Factory.enuFormMode.Edit
                    AddHandler ctrl.OnSendMessage, AddressOf SendMessage
                    pnlContent.Controls.Add(ctrl)
                ElseIf executeType = "update" Then
                End If
                EventComboList = Treatment.instance.GetEventComboList
        End Select
    End Sub

    Private Sub bAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
            Exit Sub
        End If
        If ucbxHealMaster.SelectedItems.Count = 0 Then
            SendMessage("尚未選取療程項目代碼", "新增提示")
            Exit Sub
        End If

        pnlContent.Controls.Clear()
        Dim newObj As New heal_item
        Dim heal_no As String = ucbxHealMaster.SelectedItems(0).Key
        newObj.heal_no = heal_no

        'Dim qry = (From itm In CType(bsItem.DataSource, List(Of heal_item)) Where itm.heal_no = heal_no Select itm.item_no)
        'Dim maxNo As Integer = 0
        'If qry.Count > 0 Then
        '    maxNo = qry.Max
        'End If

        newObj.item_no = Treatment.instance.GetNextHealItemNoByHealNo(heal_no)
        'newObj.item_no = maxNo + 1
        newObj.heal_item_no = String.Format("{0}-{1}", heal_no, newObj.item_no.ToString())
        newObj.image_content = ImageList1.Images("no_picture")
        Dim ctrl As New ucHealItem_ins
        ctrl.CurrentFormMode = Factory.enuFormMode.Insert
        ctrl.HealItemObject = newObj
        ctrl.Width = pnlContent.Width
        AddHandler ctrl.OnSendMessage, AddressOf SendMessage
        AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
        pnlContent.Controls.Add(ctrl)
    End Sub

    Private Sub btnAddDetail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
            Exit Sub
        End If

        If ucbxHealMaster.SelectedItems.Count = 0 OrElse lbxHealItem.SelectedIndices.Count = 0 Then
            SendMessage("尚未選取療程細項代碼", "新增提示")
            Exit Sub
        End If

        'pnlContent.Controls.Clear()
        'Dim newObj As New heal_detail
        'newObj.heal_item_no = lbxHealItem.SelectedValue
        'Dim ctrl As New ucHealDetail_ins
        'ctrl.CurrentFormMode = Factory.FormMode.Insert
        'ctrl.HealDetailObject = newObj
        'ctrl.Width = pnlContent.Width
        'AddHandler ctrl.OnSendMessage, AddressOf SendMessage
        'pnlContent.Controls.Add(ctrl)

        pnlContent.Controls.Clear()
        Dim newObj As New heal_detail
        newObj.RecordState = BaseBeauty.enuRecordState.Inserted
        Dim heal_item_no As String = lbxHealItem.SelectedValue
        newObj.heal_item_no = heal_item_no
        Dim qry = (From itm In CType(bsDetail.DataSource, List(Of heal_detail)) Where itm.heal_item_no = heal_item_no Select itm.item_no)
        Dim maxNo As Integer = 0
        If qry.Count > 0 Then
            maxNo = qry.Max
        End If
        newObj.item_no = maxNo + 1

        newObj.heal_detail_no = String.Format("{0}-{1}", heal_item_no, newObj.item_no.ToString())
        newObj.image_content = ImageList1.Images("no_picture")
        Dim ctrl As New ucHealDetail_ins
        ctrl.FormMode = ucHealDetail_ins.enuFormMode.Insert

        ctrl.CurrentFormMode = Factory.enuFormMode.Insert
        ctrl.HealDetailObject = newObj
        If ucbxHealMaster.SelectedItems.Count > 0 Then
            Dim MasterInst = ucbxHealMaster.SelectedItems(0).Tag
            If MasterInst IsNot Nothing Then
                ctrl.HealMasterInst = MasterInst
            End If
        End If

        ctrl.EventComboList = New List(Of heal_event_combo)
        ctrl.Width = pnlContent.Width

        ctrl.HealMasters = healMasters
        ctrl.HealItems = healItems
        ctrl.HealDetails = healDetails

        AddHandler ctrl.OnSendMessage, AddressOf SendMessage
        AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
        pnlContent.Controls.Add(ctrl)
    End Sub

    Private Sub btnDelMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelMaster.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            Exit Sub
        End If
        If ucbxHealMaster.SelectedItems.Count > 0 Then ' lbxHealMaster.SelectedIndices.Count > 0 Then
            Dim item_no As String = ucbxHealMaster.SelectedItems(0).Key  ' lbxHealMaster.SelectedValue
            If healItems.Where(Function(p) p.heal_no = item_no).Count > 0 Then
                SendMessage("刪除此項目前,必須先移除全部子細項", "刪除提示")
                Exit Sub
            End If
            If MessageBox.Show(String.Format("確定移除此項目代碼 [{0}] ??", item_no), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            Try
                BeautyBase.Treatment.instance.RemoveHealMaster(item_no)
                healMasters.Remove(ucbxHealMaster.SelectedItems(0).Tag)
                'bsMaster.DataSource = From pp In healMasters Select pp
                'bsMaster.RemoveCurrent()
                ucbxHealMaster.Items.Remove(ucbxHealMaster.SelectedItems(0))
                SendMessage("刪除成功", "")
            Catch ex As Exception
                SendMessage(ex.Message, "刪除失敗")
            End Try

        End If
    End Sub

    Private Sub btnDelItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelItem.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            Exit Sub
        End If
        If lbxHealItem.SelectedIndices.Count > 0 Then
            Dim heal_item_no As String = lbxHealItem.SelectedValue
            If healDetails.Where(Function(p) p.heal_item_no = heal_item_no).Count > 0 Then
                SendMessage("刪除此項目前,必須先移除全部子細項", "刪除提示")
                'MessageBox.Show("刪除此項目前,必須先移除全部子細項", "刪除提示")
                Exit Sub
            End If
            If MessageBox.Show(String.Format("確定移除此項目代碼 [{0}] ??", heal_item_no), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            Try
                BeautyBase.Treatment.instance.RemoveHealItem(heal_item_no)
                healItems.Remove(bsItem.Current())
                bsItem.RemoveCurrent()
                SendMessage("刪除成功", "")
            Catch ex As Exception
                SendMessage(ex.Message, "刪除失敗")
            End Try

        End If
    End Sub

    Private Sub btnDelDetail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelDetail.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            Exit Sub
        End If
        If lbxHealDetail.SelectedIndices.Count > 0 Then
            Dim heal_detail_no As String = lbxHealDetail.SelectedValue
            Dim detailobj As heal_detail = lbxHealDetail.SelectedItem
            If MessageBox.Show(String.Format("確定移除此項目代碼 [{0}] ??", heal_detail_no), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            Try
                detailobj.RecordState = BaseBeauty.enuRecordState.Deleted
                BeautyBase.Treatment.instance.UpdateHealDetail(detailobj)
                healDetails.Remove(bsDetail.Current())
                bsDetail.RemoveCurrent()
                SendMessage("刪除成功", "")
            Catch ex As Exception
                SendMessage(ex.Message, "刪除失敗")
            End Try

        End If
    End Sub

    Private Sub 新增ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新增ToolStripMenuItem2.Click
        btnAddMaster.PerformClick()
    End Sub

    Private Sub mnuDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDelete.Click
        btnDelMaster.PerformClick()
    End Sub

    Private Sub 新增ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新增ToolStripMenuItem1.Click
        btnAddItem.PerformClick()
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        btnDelItem.PerformClick()
    End Sub

    Private Sub 新增ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新增ToolStripMenuItem.Click
        btnAddDetail.PerformClick()
    End Sub

    Private Sub ToolStripMenuItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem4.Click
        btnDelDetail.PerformClick()
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub lbxItemLvl1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxItemLvl1.SelectedIndexChanged
        Dim pkey As Guid
        If lbxItemLvl1.SelectedValue.GetType() Is GetType(item_root) Then
            pkey = CType(lbxItemLvl1.SelectedValue, item_root).pkey_root
        ElseIf lbxItemLvl1.SelectedValue.GetType() Is GetType(Guid) Then
            pkey = lbxItemLvl1.SelectedValue
        End If
        If healMasters IsNot Nothing Then
            'bsMaster.DataSource = healMasters.Where(Function(p) p.pkey_root = pkey).ToList()
            'lbxHealMaster.DataSource = bsMaster
            'lbxHealMaster.DisplayMember = "full_name"
            'lbxHealMaster.ValueMember = "heal_no"
            'lbxHealMaster.SelectedIndex = -1

            ucbxHealMaster.Items.Clear()
            For Each item In healMasters.Where(Function(p) p.pkey_root.HasValue AndAlso p.pkey_root = pkey).OrderBy(Function(p) p.heal_no).ToList()
                Dim itm As New UltraListViewItem
                itm.Tag = item
                itm.Key = item.heal_no
                itm.Value = item.full_name
                If item.is_deleted.HasValue AndAlso item.is_deleted.Value Then
                    itm.Appearance.Image = ImageList1.Images(3)
                ElseIf item.event_combo Then
                    itm.Appearance.Image = ImageList1.Images(2)
                Else
                    itm.Appearance.Image = ImageList1.Images(1)
                End If

                ucbxHealMaster.Items.Add(itm)
            Next
            ucbxHealMaster.MainColumn.Text = "選取:"

        End If
        bsItem.DataSource = Nothing
        bsDetail.DataSource = Nothing
    End Sub

    Private Sub lbxHealMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealMaster.Click
        If lbxHealMaster.SelectedIndices.Count > 0 Then
            pnlContent.Controls.Clear()
            Dim ctrl As ucHealMaster = Nothing
            pnlContent.Controls.Clear()
            ctrl = New ucHealMaster
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealMasterObject = lbxHealMaster.SelectedItem
            AddHandler ctrl.OnSendMessage, AddressOf SendMessage
            AddHandler ctrl.OnChangeLevel, AddressOf OnChangeLevelCompleted
            pnlContent.Controls.Add(ctrl)
        End If
    End Sub

    Private Sub lbxHealMaster_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealMaster.SelectedIndexChanged
        If lbxHealMaster.SelectedIndices.Count > 0 Then
            If lbxHealMaster.SelectedItem IsNot Nothing Then
                If lbxHealMaster.SelectedValue.GetType Is GetType(String) Then
                    Dim heal_no As String = lbxHealMaster.SelectedValue
                    bsItem.DataSource = healItems.Where(Function(p) p.heal_no = heal_no).ToList()

                    lbxHealItem.DataSource = bsItem
                    lbxHealItem.DisplayMember = "full_name"
                    lbxHealItem.ValueMember = "heal_item_no"
                    lbxHealItem.SelectedIndex = -1


                    For Each item In lbxHealItem.Items
                        Dim aa = item.GetType().Name

                        ' healItems.Where(Function(p) p.heal_item_no = item.)
                    Next
                    bsDetail.DataSource = Nothing

                    'If bsItem.Count = 0 Then
                    '    bsDetail.DataSource = healDetails.Where(Function(p) p.heal_item_no = "").ToList()
                    'Else
                    '    lbxHealItem_SelectedIndexChanged(Nothing, Nothing)
                    'End If


                    'pnlContent.Controls.Clear()
                    'Dim ctrl As ucHealMaster = Nothing
                    'pnlContent.Controls.Clear()
                    'ctrl = New ucHealMaster
                    'ctrl.Width = pnlContent.Width
                    'ctrl.CurrentFormMode = Factory.FormMode.Edit
                    'ctrl.HealMasterObject = lbxHealMaster.SelectedItem
                    ''AddHandler ctrl.OnSendMessage, AddressOf SendMessage
                    ''AddHandler ctrl.OnChangeLevel, AddressOf OnChangeLevelCompleted
                    'pnlContent.Controls.Add(ctrl)
                End If

            End If
        End If
    End Sub

    Private Sub UltraListView1_ItemSelectionChanged(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinListView.ItemSelectionChangedEventArgs) Handles ucbxHealMaster.ItemSelectionChanged
        If ucbxHealMaster.SelectedItems.Count > 0 Then
            Dim heal_no As String = ucbxHealMaster.SelectedItems(0).Key
            bsItem.DataSource = healItems.Where(Function(p) p.heal_no = heal_no).ToList()

            lbxHealItem.DataSource = bsItem
            lbxHealItem.DisplayMember = "full_name"
            lbxHealItem.ValueMember = "heal_item_no"
            lbxHealItem.SelectedIndex = -1
            bsDetail.DataSource = Nothing

            pnlContent.Controls.Clear()
            Dim ctrl As ucHealMaster = Nothing
            pnlContent.Controls.Clear()
            ctrl = New ucHealMaster
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealMasterObject = ucbxHealMaster.SelectedItems(0).Tag
            AddHandler ctrl.OnSendMessage, AddressOf SendMessage
            AddHandler ctrl.OnChangeLevel, AddressOf OnChangeLevelCompleted
            AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
            pnlContent.Controls.Add(ctrl)
            ucbxHealMaster.MainColumn.Text = String.Format("選取:{0}", CType(ucbxHealMaster.SelectedItems(0).Tag, heal_master).item_name)
        End If
    End Sub

    Private Sub btnAddRootItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnModifyRootItem.Click
        Dim frm As New frmProdRoot
        frm.SelectType = frmProdRoot.enuSelectType.HealItem
        frm.FormMode = frmProdRoot.enuFormMode.ModifyMode
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            lbxItemLvl1.DataSource = frm.CatObj.Where(Function(p) Not p.deleted).ToList()
            lbxItemLvl1.DisplayMember = "DisplayName"
            lbxItemLvl1.ValueMember = "pkey_root"
            If lbxItemLvl1.Items.Count > 0 Then
                lbxItemLvl1.SelectedIndex = 0
            End If
        End If
    End Sub

    Private Sub lbxHealItem_BindingContextChanged(sender As Object, e As EventArgs) Handles lbxHealItem.BindingContextChanged
        For Each item As ListViewItem In lbxHealItem.Items

        Next
    End Sub
End Class

