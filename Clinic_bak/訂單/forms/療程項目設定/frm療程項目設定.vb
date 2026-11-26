Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinListView
Imports System.ComponentModel

Public Class frm療程項目設定
    Delegate Sub deleSendMessage(ByVal msg As String, ByVal title As String)
    Event OnSendMessage As deleSendMessage

    Public Shared UnitList As List(Of heal_unit)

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

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Public healMasters As List(Of heal_master)
    Public healItems As List(Of heal_item)
    Public healDetails As List(Of heal_detail)
    Public EventComboList As List(Of heal_event_combo)
    Public healParts As List(Of heal_part)

    Sub LoadInit()
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
        '載入療程項目代碼
        'healMasters = Treatment.instance.GetHealMastersAll(Nothing)
        'For Each item In healMasters
        '    If item.image_content Is Nothing Then
        '        item.image_content = ImageList1.Images("no_picture")
        '    End If
        'Next
        'bsMaster.DataSource = healMasters

        'healItems = Treatment.instance.GetHealItems("", Nothing)

        'For Each item In healItems
        '    If item.image_content Is Nothing Then
        '        item.image_content = ImageList1.Images("no_picture")
        '    End If
        'Next
        'bsItem.DataSource = healItems

        'healDetails = Treatment.instance.GetHealDetails("", Nothing)
        'For Each item In healDetails
        '    If item.image_content Is Nothing Then
        '        item.image_content = ImageList1.Images("no_picture")
        '    End If
        'Next
        'bsDetail.DataSource = healDetails

        'EventComboList = Treatment.instance.GetEventComboList

        ''載入分類
        'Dim lvl1List = Treatment.instance.GetItemRootByType("H")
        'lbxItemLvl1.DataSource = lvl1List
        'lbxItemLvl1.DisplayMember = "DisplayName"
        'lbxItemLvl1.ValueMember = "pkey_root"
        'If lbxItemLvl1.Items.Count > 0 Then
        '    lbxItemLvl1.SelectedIndex = 0
        'End If
    End Sub

    Private Sub lbxHealItem_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealItem.SelectedIndexChanged
        If lbxHealItem.SelectedIndices.Count > 0 Then
            If lbxHealItem.SelectedValue.GetType Is GetType(String) Then
                Dim heal_item_no As String = lbxHealItem.SelectedValue

                lbxHealPart.DataSource = healParts
                lbxHealPart.DisplayMember = "full_name"
                lbxHealPart.ValueMember = "heal_part_no"
                lbxHealPart_SelectedIndexChanged(lbxHealPart, Nothing)
                'bsDetail.DataSource = healDetails.Where(Function(p) p.heal_item_no = heal_item_no).ToList()
                'lbxHealDetail.DataSource = bsDetail
                'lbxHealDetail.DisplayMember = "detail_full_name"
                'lbxHealDetail.ValueMember = "heal_detail_no"
                'lbxHealDetail.SelectedIndex = -1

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
            Dim ctrl As ucHealItem_v1 = Nothing
            pnlContent.Controls.Clear()
            ctrl = New ucHealItem_v1
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealMasterObject = lbxHealMaster.SelectedItem
            ctrl.HealItemObject = lbxHealItem.SelectedItem
            AddHandler ctrl.OnSendMessage, AddressOf SendMessage
            AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
            pnlContent.Controls.Add(ctrl)
        End If
    End Sub

    Sub OnChangeLevelCompleted(ByVal sender As heal_master)
        'lbxItemLvl1_SelectedIndexChanged(Nothing, Nothing)
        'Dim pkey As Guid
        'If lbxItemLvl1.SelectedValue.GetType() Is GetType(item_root) Then
        '    pkey = CType(lbxItemLvl1.SelectedValue, item_root).pkey_root
        'ElseIf lbxItemLvl1.SelectedValue.GetType() Is GetType(Guid) Then
        '    pkey = lbxItemLvl1.SelectedValue
        'End If

        'If healMasters IsNot Nothing Then
        '    bsMaster.DataSource = healMasters.Where(Function(p) p.pkey_root = pkey).ToList()
        'End If
    End Sub

    Private Sub lbxHealDetail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealDetail.Click
        If lbxHealDetail.SelectedIndices.Count > 0 Then
            pnlContent.Controls.Clear()
            Dim ctrl As ucHealDetail_v1 = Nothing
            Dim HealItem As heal_item = lbxHealItem.SelectedItem
            Dim HealPart As heal_part = lbxHealPart.SelectedItem

            pnlContent.Controls.Clear()
            ctrl = New ucHealDetail_v1
            ctrl.FormMode = ucHealDetail_v1.enuFormMode.Modify
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealDetailObject = lbxHealDetail.SelectedItem
            ctrl.HealItem = HealItem
            ctrl.HealPart = HealPart

            If lbxHealMaster.SelectedItems.Count > 0 Then
                Dim MasterInst As heal_master = lbxHealMaster.SelectedItems(0)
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
            ctrl.HealParts = healParts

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
        Dim ctrl As New ucHealMaster_v1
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
                    lbxHealMaster.DataSource = Nothing
                    lbxHealMaster.DataSource = healMasters.OrderBy(Function(p) p.heal_no).ToList
                    lbxHealMaster.DisplayMember = "full_name"
                    lbxHealMaster.ValueMember = "heal_no"
                    lbxHealMaster.SelectedItem = sender

                    pnlContent.Controls.Clear()
                    Dim ctrl As New ucHealMaster_v1
                    ctrl.HealMasterObject = sender
                    ctrl.Width = pnlContent.Width
                    ctrl.CurrentFormMode = Factory.enuFormMode.Edit
                    AddHandler ctrl.OnSendMessage, AddressOf SendMessage
                    AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
                    pnlContent.Controls.Add(ctrl)

                ElseIf executeType = "update" Then
                    ' CType(bsMaster.Current, heal_master).item_name = CType(sender, heal_master).item_name
                    'Dim qry = healMasters.Where(Function(p) p.heal_no = CType(sender, heal_master).heal_no).FirstOrDefault
                    'If qry IsNot Nothing Then
                    '    qry.item_name = CType(sender, heal_master).item_name
                    '    qry.pkey_root = CType(sender, heal_master).pkey_root
                    '    qry.log_type = CType(sender, heal_master).log_type
                    'End If
                    lbxHealMaster.SelectedItem = sender
                    Dim lst = CType(lbxHealMaster.DataSource, List(Of heal_master)).ToList()
                    lbxHealMaster.DataSource = lst
                    lbxHealMaster.SelectedItem = sender
                    lbxItemLvl1_SelectedIndexChanged(Nothing, Nothing)

                End If
            Case "item"
                If executeType = "insert" Then
                    Dim heal_no As String = CType(sender, heal_item).heal_no
                    healItems.Add(sender)
                    lbxHealItem.DataSource = Nothing
                    Dim lst = healItems.Where(Function(p) p.heal_no = heal_no).OrderBy(Function(p) p.heal_item_no).ToList
                    lbxHealItem.DataSource = lst
                    lbxHealItem.DisplayMember = "full_name"
                    lbxHealItem.ValueMember = "heal_item_no"
                    lbxHealItem.SelectedItem = sender

                    pnlContent.Controls.Clear()
                    Dim ctrl As New ucHealItem_v1
                    ctrl.HealItemObject = sender
                    ctrl.Width = pnlContent.Width
                    ctrl.CurrentFormMode = Factory.enuFormMode.Edit
                    ctrl.HealMasterObject = lbxHealMaster.SelectedItem
                    'ctrl.HealItemObject = lbxHealItem.SelectedItem

                    pnlContent.Controls.Add(ctrl)

                ElseIf executeType = "update" Then
                    lbxHealItem.SelectedItem = sender
                    'CType(lbxHealItem.SelectedItem, heal_item).item_name = CType(sender, heal_item).item_name
                    Dim lst = CType(lbxHealItem.DataSource, List(Of heal_item)).ToList()
                    lbxHealItem.DataSource = lst
                    lbxHealItem.SelectedItem = sender
                End If
            Case "part"
                If executeType = "insert" Then
                    Dim heal_part_no As String = CType(sender, heal_part).heal_part_no
                    healParts.Add(sender)
                    lbxHealPart.DataSource = Nothing
                    lbxHealPart.DisplayMember = "full_name"
                    lbxHealPart.ValueMember = "heal_part_no"

                    lbxHealPart.DataSource = healParts.OrderBy(Function(p) p.heal_part_no).ToList()
                    lbxHealItem.SelectedItem = sender

                    pnlContent.Controls.Clear()
                    Dim ctrl As New ucHealPart
                    ctrl.HealMasterObject = lbxHealMaster.SelectedItem
                    ctrl.HealItemObject = lbxHealItem.SelectedItem
                    ctrl.HealPartObject = sender
                    ctrl.Width = pnlContent.Width
                    ctrl.CurrentFormMode = Factory.enuFormMode.Edit

                    pnlContent.Controls.Add(ctrl)

                ElseIf executeType = "update" Then
                    lbxHealPart.SelectedItem = sender
                    Dim lst = CType(lbxHealPart.DataSource, List(Of heal_part)).ToList()
                    lbxHealPart.DataSource = lst
                    lbxHealPart.SelectedItem = sender
                End If
            Case "detail"
                If executeType = "insert" Then
                    bsDetail.Add(sender)
                    bsDetail.MoveLast()
                    healDetails.Add(sender)
                    pnlContent.Controls.Clear()
                    Dim ctrl As New ucHealDetail_v1
                    Dim HealMaster As heal_master = lbxHealMaster.SelectedItem
                    Dim HealItem As heal_item = lbxHealItem.SelectedItem
                    Dim HealPart As heal_part = lbxHealPart.SelectedItem

                    ctrl.HealMasterInst = HealMaster
                    ctrl.HealItem = HealItem
                    ctrl.HealPart = HealPart

                    ctrl.FormMode = ucHealDetail_v1.enuFormMode.Modify
                    ctrl.HealDetailObject = sender
                    ctrl.Width = pnlContent.Width
                    ctrl.CurrentFormMode = Factory.enuFormMode.Edit
                    AddHandler ctrl.OnSendMessage, AddressOf SendMessage
                    AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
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
        If lbxHealMaster.SelectedItems.Count = 0 Then
            SendMessage("尚未選取療程類別代碼", "新增提示")
            Exit Sub
        End If

        pnlContent.Controls.Clear()
        Dim newObj As New heal_item
        Dim heal_no As String = lbxHealMaster.SelectedValue
        Dim healMaster As heal_master = lbxHealMaster.SelectedItem
        newObj.heal_no = heal_no


        newObj.item_no = "" 'Treatment.instance.GetNextHealItemNoByHealNo(heal_no)
        newObj.heal_item_no = "" 'String.Format("{0}-{1}", heal_no, newObj.item_no.ToString())
        newObj.image_content = ImageList1.Images("no_picture")
        Dim ctrl As New ucHealItem_ins
        ctrl.HealMasterObject = healMaster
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

        If lbxHealMaster.SelectedItem Is Nothing Then
            SendMessage("尚未選取療程類別", "新增提示")
            Exit Sub
        ElseIf lbxHealItem.SelectedItem Is Nothing Then
            SendMessage("尚未選取療程項目", "新增提示")
            Exit Sub
        ElseIf lbxHealPart.SelectedItem Is Nothing Then
            SendMessage("尚未選取療程部位", "新增提示")
            Exit Sub
        End If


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
        newObj.item_no = "" ' maxNo + 1

        newObj.heal_detail_no = "" 'String.Format("{0}-{1}", heal_item_no, newObj.item_no.ToString())
        newObj.image_content = ImageList1.Images("no_picture")
        Dim ctrl As New ucHealDetail_v1

        Dim HealMaster As heal_master = lbxHealMaster.SelectedItem
        Dim HealItem As heal_item = lbxHealItem.SelectedItem
        Dim HealPart As heal_part = lbxHealPart.SelectedItem
        ctrl.HealMasterInst = HealMaster
        ctrl.HealItem = HealItem
        ctrl.HealPart = HealPart
        ctrl.FormMode = ucHealDetail_v1.enuFormMode.Insert

        ctrl.CurrentFormMode = Factory.enuFormMode.Insert
        ctrl.HealDetailObject = newObj
        If lbxHealMaster.SelectedItems.Count > 0 Then
            Dim MasterInst = lbxHealMaster.SelectedItem
            If MasterInst IsNot Nothing Then
                ctrl.HealMasterInst = MasterInst
            End If
        End If

        ctrl.EventComboList = New List(Of heal_event_combo)
        ctrl.Width = pnlContent.Width

        ctrl.HealItem = lbxHealItem.SelectedItem
        ctrl.HealPart = lbxHealPart.SelectedItem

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
        If lbxHealMaster.SelectedItems.Count > 0 Then ' lbxHealMaster.SelectedIndices.Count > 0 Then
            Dim item_no As String = lbxHealMaster.SelectedItems(0).Key  ' lbxHealMaster.SelectedValue
            If healItems.Where(Function(p) p.heal_no = item_no).Count > 0 Then
                SendMessage("刪除此項目前,必須先移除全部子細項", "刪除提示")
                Exit Sub
            End If
            If MessageBox.Show(String.Format("確定移除此項目代碼 [{0}] ??", item_no), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            Try
                BeautyBase.Treatment.instance.RemoveHealMaster(item_no)
                healMasters.Remove(lbxHealMaster.SelectedItems(0).Tag)
                'bsMaster.DataSource = From pp In healMasters Select pp
                'bsMaster.RemoveCurrent()
                'lbxHealMaster.Items.Remove(lbxHealMaster.SelectedItems(0))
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

    Private Sub lbxItemLvl1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim selectedValue As String = ""
        'If lbxItemLvl1.SelectedIndex > -1 Then
        '    lbxItemLvl1.Refresh()
        '    If lbxItemLvl1.SelectedValue.GetType() Is GetType(String) Then
        '        selectedValue = lbxItemLvl1.SelectedValue
        '    Else
        '        Dim mst As heal_master = lbxItemLvl1.SelectedValue
        '        selectedValue = mst.heal_no
        '    End If

        '    Dim itemList = healItems.Where(Function(p) p.heal_no = selectedValue).OrderBy(Function(p) p.heal_item_no).ToList
        '    lbxHealItem.DataSource = itemList
        '    lbxHealItem.DisplayMember = "full_name"
        '    lbxHealItem.ValueMember = "heal_item_no"
        'End If

    End Sub

    Private Sub lbxHealMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealMaster.Click
        If lbxHealMaster.SelectedIndices.Count > 0 Then
            pnlContent.Controls.Clear()
            Dim ctrl As ucHealMaster_v1 = Nothing
            pnlContent.Controls.Clear()
            ctrl = New ucHealMaster_v1
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealMasterObject = lbxHealMaster.SelectedItem
            AddHandler ctrl.OnSendMessage, AddressOf SendMessage
            AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted

            pnlContent.Controls.Add(ctrl)
        End If
    End Sub

    Private Sub lbxHealMaster_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxHealMaster.SelectedIndexChanged
        Dim selectedValue As String = ""
        If lbxHealMaster.SelectedIndex > -1 Then
            lbxHealMaster.Refresh()
            If lbxHealMaster.SelectedValue.GetType() Is GetType(String) Then
                selectedValue = lbxHealMaster.SelectedValue
            Else
                Dim mst As heal_master = lbxHealMaster.SelectedValue
                selectedValue = mst.heal_no
            End If

            Dim itemList = healItems.Where(Function(p) p.heal_no = selectedValue).OrderBy(Function(p) p.heal_item_no).ToList
            lbxHealItem.DataSource = itemList
            lbxHealItem.DisplayMember = "full_name"
            lbxHealItem.ValueMember = "heal_item_no"
        End If
    End Sub

    Private Sub UltraListView1_ItemSelectionChanged(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinListView.ItemSelectionChangedEventArgs)
        'If ucbxHealMaster.SelectedItems.Count > 0 Then
        '    Dim heal_no As String = ucbxHealMaster.SelectedItems(0).Key
        '    bsItem.DataSource = healItems.Where(Function(p) p.heal_no = heal_no).ToList()

        '    lbxHealItem.DataSource = bsItem
        '    lbxHealItem.DisplayMember = "full_name"
        '    lbxHealItem.ValueMember = "heal_item_no"
        '    lbxHealItem.SelectedIndex = -1
        '    bsDetail.DataSource = Nothing

        '    pnlContent.Controls.Clear()
        '    Dim ctrl As ucHealMaster_v1 = Nothing
        '    pnlContent.Controls.Clear()
        '    ctrl = New ucHealMaster_v1
        '    ctrl.Width = pnlContent.Width
        '    ctrl.CurrentFormMode = Factory.enuFormMode.Edit
        '    ctrl.HealMasterObject = ucbxHealMaster.SelectedItems(0).Tag
        '    AddHandler ctrl.OnSendMessage, AddressOf SendMessage
        '    AddHandler ctrl.OnChangeLevel, AddressOf OnChangeLevelCompleted
        '    AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
        '    pnlContent.Controls.Add(ctrl)
        '    ucbxHealMaster.MainColumn.Text = String.Format("選取:{0}", CType(ucbxHealMaster.SelectedItems(0).Tag, heal_master).item_name)
        'End If
    End Sub

    Private Sub btnAddRootItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim frm As New frmProdRoot
        'frm.SelectType = frmProdRoot.enuSelectType.HealItem
        'frm.FormMode = frmProdRoot.enuFormMode.ModifyMode
        'If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
        '    lbxItemLvl1.DataSource = frm.CatObj.Where(Function(p) Not p.deleted).ToList()
        '    lbxItemLvl1.DisplayMember = "DisplayName"
        '    lbxItemLvl1.ValueMember = "pkey_root"
        '    If lbxItemLvl1.Items.Count > 0 Then
        '        lbxItemLvl1.SelectedIndex = 0
        '    End If
        'End If
    End Sub

    Private Sub lbxHealItem_BindingContextChanged(sender As Object, e As EventArgs) Handles lbxHealItem.BindingContextChanged
        For Each item As ListViewItem In lbxHealItem.Items

        Next
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        healMasters = Treatment.instance.GetNewHealMastersAll().OrderBy(Function(p) p.heal_no).ToList
        For Each item In healMasters
            If item.image_content Is Nothing Then
                item.image_content = ImageList1.Images("no_picture")
            End If
        Next
        'bsMaster.DataSource = healMasters

        healItems = Treatment.instance.GetNewHealItems()

        For Each item In healItems
            If item.image_content Is Nothing Then
                item.image_content = ImageList1.Images("no_picture")
            End If
        Next
        'bsItem.DataSource = healItems
        healParts = Treatment.instance.GetHealParts(Nothing)

        healDetails = Treatment.instance.GetHealDetails("", Nothing)
        For Each item In healDetails
            If item.image_content Is Nothing Then
                item.image_content = ImageList1.Images("no_picture")
            End If
        Next
        'bsDetail.DataSource = healDetails

        EventComboList = Treatment.instance.GetEventComboList

        UnitList = OrderFactory.GetHealUnit()
        ''載入分類
        'Dim lvl1List = Treatment.instance.GetItemRootByType("H")
        'lbxItemLvl1.DataSource = lvl1List
        'lbxItemLvl1.DisplayMember = "DisplayName"
        'lbxItemLvl1.ValueMember = "pkey_root"
        'If lbxItemLvl1.Items.Count > 0 Then
        '    lbxItemLvl1.SelectedIndex = 0
        'End If
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        lbxHealMaster.DataSource = healMasters
                        lbxHealMaster.DisplayMember = "full_name"
                        lbxHealMaster.ValueMember = "heal_no"
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub lbxHealPart_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lbxHealPart.SelectedIndexChanged
        If lbxHealPart.SelectedIndices.Count > 0 Then
            If lbxHealItem.SelectedItems.Count > 0 AndAlso lbxHealItem.SelectedValue.GetType() Is GetType(String) _
                AndAlso lbxHealPart.SelectedValue.GetType Is GetType(String) Then
                Dim heal_item_no As String = lbxHealItem.SelectedValue
                Dim heal_part_no As String = lbxHealPart.SelectedValue

                bsDetail.DataSource = healDetails.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList()
                lbxHealDetail.DataSource = bsDetail
                lbxHealDetail.DisplayMember = "detail_full_name"
                lbxHealDetail.ValueMember = "heal_detail_no"
                lbxHealDetail.SelectedIndex = -1

            End If
        End If
    End Sub

    Private Sub lbxHealPart_Click(sender As Object, e As EventArgs) Handles lbxHealPart.Click
        If lbxHealPart.SelectedIndices.Count > 0 Then
            pnlContent.Controls.Clear()
            Dim ctrl As ucHealPart = Nothing
            pnlContent.Controls.Clear()
            ctrl = New ucHealPart
            ctrl.Width = pnlContent.Width
            ctrl.CurrentFormMode = Factory.enuFormMode.Edit
            ctrl.HealMasterObject = lbxHealMaster.SelectedItem
            ctrl.HealItemObject = lbxHealItem.SelectedItem
            ctrl.HealPartObject = lbxHealPart.SelectedItem
            AddHandler ctrl.OnSendMessage, AddressOf SendMessage
            AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
            pnlContent.Controls.Add(ctrl)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
            Exit Sub
        End If
        If lbxHealMaster.SelectedItems.Count = 0 Then
            SendMessage("尚未選取療程類別", "新增提示")
            Exit Sub
        ElseIf lbxHealItem.SelectedItems.Count = 0 Then
            SendMessage("尚未選取療程項目", "新增提示")
            Exit Sub

        End If

        pnlContent.Controls.Clear()
        Dim newObj As New heal_part
        newObj.RecordState = BaseBeauty.enuRecordState.Inserted
        Dim heal_no As String = lbxHealMaster.SelectedValue
        Dim healMaster As heal_master = lbxHealMaster.SelectedItem
        'newObj.heal_item_no = "" 'String.Format("{0}-{1}", heal_no, newObj.item_no.ToString())

        Dim ctrl As New ucHealPart
        ctrl.HealMasterObject = healMaster
        ctrl.HealItemObject = lbxHealItem.SelectedItem
        ctrl.HealPartObject = newObj
        ctrl.CurrentFormMode = Factory.enuFormMode.Insert

        ctrl.Width = pnlContent.Width
        AddHandler ctrl.OnSendMessage, AddressOf SendMessage
        AddHandler ctrl.OnExecuteCompleted, AddressOf OnExecuteCompleted
        pnlContent.Controls.Add(ctrl)
    End Sub

End Class

