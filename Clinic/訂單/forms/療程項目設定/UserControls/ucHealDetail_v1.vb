Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel
Imports System.Linq

Public Class ucHealDetail_v1
    Enum enuFormMode
        Insert
        Modify
        Display
    End Enum

    Private _FormMode As enuFormMode = enuFormMode.Display
    Public Property FormMode() As enuFormMode
        Get
            Return _FormMode
        End Get
        Set(ByVal value As enuFormMode)
            _FormMode = value
        End Set
    End Property

    Private _EventComboList As List(Of heal_event_combo)
    Public Property EventComboList() As List(Of heal_event_combo)
        Get
            Return _EventComboList
        End Get
        Set(ByVal value As List(Of heal_event_combo))
            _EventComboList = value
        End Set
    End Property

    Private _HealMasters As List(Of heal_master)
    Public Property HealMasters() As List(Of heal_master)
        Get
            Return _HealMasters
        End Get
        Set(ByVal value As List(Of heal_master))
            _HealMasters = value
        End Set
    End Property
    Private _HealItems As List(Of heal_item)
    Public Property HealItems() As List(Of heal_item)
        Get
            Return _HealItems
        End Get
        Set(ByVal value As List(Of heal_item))
            _HealItems = value
        End Set
    End Property
    Private _HealDetails As List(Of heal_detail)
    Public Property HealDetails() As List(Of heal_detail)
        Get
            Return _HealDetails
        End Get
        Set(ByVal value As List(Of heal_detail))
            _HealDetails = value
        End Set
    End Property
    Private _HealParts As List(Of heal_part)
    Public Property HealParts() As List(Of heal_part)
        Get
            Return _HealParts
        End Get
        Set(ByVal value As List(Of heal_part))
            _HealParts = value
        End Set
    End Property
    Const app_code As String = "CurePrice"
    Delegate Sub deleSendMessage(ByVal msg As String, ByVal title As String)
    Event OnSendMessage As deleSendMessage
    Delegate Sub deleCompleted(ByVal sender As Object, ByVal healType As String, ByVal executeType As String)
    Event OnExecuteCompleted As deleCompleted

    Private _HealItem As heal_item
    Public Property HealItem() As heal_item
        Get
            Return _HealItem
        End Get
        Set(ByVal value As heal_item)
            _HealItem = value
        End Set
    End Property
    Private _HealPart As heal_part
    Public Property HealPart() As heal_part
        Get
            Return _HealPart
        End Get
        Set(ByVal value As heal_part)
            _HealPart = value
        End Set
    End Property

    Sub SendMessage(ByVal msg As String, ByVal title As String)
        RaiseEvent OnSendMessage(msg, title)
    End Sub

    Private _CurrentFormMode As BeautyBase.Factory.enuFormMode
    Public Property CurrentFormMode() As BeautyBase.Factory.enuFormMode
        Get
            Return _CurrentFormMode
        End Get
        Set(ByVal value As BeautyBase.Factory.enuFormMode)
            _CurrentFormMode = value
        End Set
    End Property

    Dim _HealDetailObject As heal_detail
    Public Property HealDetailObject() As BeautyDAL.heal_detail
        Get
            Return _HealDetailObject
        End Get
        Set(ByVal value As BeautyDAL.heal_detail)
            _HealDetailObject = value
        End Set
    End Property

    Private _HealMasterInst As heal_master
    Public Property HealMasterInst() As heal_master
        Get
            Return _HealMasterInst
        End Get
        Set(ByVal value As heal_master)
            _HealMasterInst = value
        End Set
    End Property

    Sub InitLoad()
        If frm療程項目設定.UnitList Is Nothing Then
            bwLoad.RunWorkerAsync()
        Else
            LoadUnit()
        End If
    End Sub

    Private Sub ucHealItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        BindingControls()
        If HealDetailObject IsNot Nothing Then
            If String.IsNullOrEmpty(HealDetailObject.unit) Then
                HealDetailObject.unit = "次"
            End If
            If String.IsNullOrEmpty(HealDetailObject.use_unit) Then
                HealDetailObject.use_unit = "次"
            End If
        End If

        AddHandler CType(HealDetailObject, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged

        Select Case FormMode
            Case enuFormMode.Insert
                btnUpdate.Text = "新增目前資料"
                chkDelete.Visible = False
                txtHealDetailNo.ReadOnly = False
                txtHealDetailNo.TabStop = True
                txtHealDetailNo.BackColor = Color.FromArgb(255, 214, 255, 214)
                txtHealDetailNo.Focus()
            Case Else
                btnUpdate.Text = "更新目前資料"
                'txtHealItemNo.ReadOnly = True
                'txtHealItemNo.TabStop = False
                'txtHealItemNo.BackColor = Drawing.SystemColors.Window

                txtHealDetailNo.ReadOnly = True
                txtHealDetailNo.TabStop = False
                txtHealDetailNo.BackColor = Drawing.SystemColors.Window

                chkDelete.Visible = True
                txtItemName.Focus()
        End Select

        If HealMasterInst IsNot Nothing Then
            If HealMasterInst.event_combo Then
                pnl活動套組.Visible = True
                'EventComboList = Treatment.instance.GetEventComboList
            Else
                pnl活動套組.Visible = False
            End If
        Else
            pnl活動套組.Visible = False
        End If
        LoadHealEventCombo()
    End Sub

    Sub LoadHealEventCombo()
        If EventComboList Is Nothing Then
            EventComboList = New List(Of heal_event_combo)
        End If
        dsEventCombo.Rows.Clear()
        dsEventCombo.Rows.SetCount(EventComboList.Count)

        Dim item_type As String = ""
        Dim method_desc As String = ""

        For i As Integer = 0 To EventComboList.Count - 1
            Dim gr = grdEventCombo.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim retItem = EventComboList(i)

            gr.Tag = retItem
            dr.Tag = retItem

            With retItem
                Select Case .method_code
                    Case "S"
                        method_desc = "單次"
                    Case "P"
                        method_desc = "療程"
                    Case "CP"
                        method_desc = "組合療程"
                End Select

                Select Case retItem.item_type
                    Case "H"
                        item_type = "療程"

                        dr.SetCellValue("heal_detail_no_rel", .heal_detail_no_rel)
                        dr.SetCellValue("item_type", item_type)
                        dr.SetCellValue("full_name", .full_name)
                        dr.SetCellValue("method_code", method_desc)
                        Dim sale_type As String = LookupFactory.GetSaleType(.sale_type)
                        dr.SetCellValue("sale_type", sale_type)
                        dr.SetCellValue("log_type", .log_type)
                        dr.SetCellValue("qty", .qty)
                        dr.SetCellValue("sale_count", .sale_count)
                        dr.SetCellValue("create_id", .create_id)
                        dr.SetCellValue("create_date", .create_date)
                    Case "P"
                        item_type = "保耗"

                        dr.SetCellValue("heal_detail_no_rel", .prod_no)
                        dr.SetCellValue("item_type", item_type)
                        dr.SetCellValue("full_name", .full_name)
                        dr.SetCellValue("method_code", method_desc)
                        Dim sale_type As String = LookupFactory.GetSaleType(.sale_type)
                        dr.SetCellValue("sale_type", sale_type)
                        dr.SetCellValue("log_type", .log_type)
                        dr.SetCellValue("qty", .qty)
                        dr.SetCellValue("sale_count", .sale_count)
                        dr.SetCellValue("create_id", .create_id)
                        dr.SetCellValue("create_date", .create_date)
                End Select
                If Not .event_price.HasValue Then
                    .event_price = 0
                End If
                dr.SetCellValue("event_price", .event_price)
            End With


            gr.Update()
        Next
    End Sub

    Sub BindingControls()
        txtHealDetailNo.DataBindings.Clear()
        txtItemName.DataBindings.Clear()
        txtQty.DataBindings.Clear()
        txtFee.DataBindings.Clear()
        txtBonus.DataBindings.Clear()
        txtDescription.DataBindings.Clear()
        txtInstruction.DataBindings.Clear()
        txtUnitPrice.DataBindings.Clear()
        txtPackPrice.DataBindings.Clear()
        txtPackQty.DataBindings.Clear()
        txtUseQty.DataBindings.Clear()

        txtBaseUnitPrice.DataBindings.Clear()
        txtBasePackPrice.DataBindings.Clear()
        txtStandardCost.DataBindings.Clear()
        txtVolume.DataBindings.Clear()

        cbxVolumeUnit.DataBindings.Clear()
        chkDelete.DataBindings.Clear()
        cbxSaleUnit.DataBindings.Clear()
        cbxUseUnit.DataBindings.Clear()
        chkRecordLogNotNeeded.DataBindings.Clear()

        lblHealItem.DataBindings.Clear()
        lblHealPart.DataBindings.Clear()


        txtHealDetailNo.DataBindings.Add(New Binding("text", HealDetailObject, "item_no", True, DataSourceUpdateMode.OnPropertyChanged))
        txtItemName.DataBindings.Add(New Binding("text", HealDetailObject, "detail_name", True, DataSourceUpdateMode.OnPropertyChanged))
        txtQty.DataBindings.Add(New Binding("text", HealDetailObject, "qty_str", True, DataSourceUpdateMode.OnPropertyChanged))
        txtFee.DataBindings.Add(New Binding("text", HealDetailObject, "fee_str", True, DataSourceUpdateMode.OnPropertyChanged))
        txtBonus.DataBindings.Add(New Binding("text", HealDetailObject, "bonus_str", True, DataSourceUpdateMode.OnPropertyChanged))
        txtDescription.DataBindings.Add(New Binding("text", HealDetailObject, "description", True, DataSourceUpdateMode.OnPropertyChanged))
        txtInstruction.DataBindings.Add(New Binding("text", HealDetailObject, "instruction", True, DataSourceUpdateMode.OnPropertyChanged))
        txtUnitPrice.DataBindings.Add("text", HealDetailObject, "unit_price", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPackPrice.DataBindings.Add("text", HealDetailObject, "pack_price", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPackQty.DataBindings.Add("text", HealDetailObject, "pack_qty", True, DataSourceUpdateMode.OnPropertyChanged)
        If Not HealDetailObject.use_qty.HasValue Then
            HealDetailObject.use_qty = 1
        End If
        txtUseQty.DataBindings.Add("text", HealDetailObject, "use_qty", True, DataSourceUpdateMode.OnPropertyChanged, 1.0)
        txtBaseUnitPrice.DataBindings.Add("text", HealDetailObject, "base_unit_price", True, DataSourceUpdateMode.OnPropertyChanged)
        txtBasePackPrice.DataBindings.Add("text", HealDetailObject, "base_pack_price", True, DataSourceUpdateMode.OnPropertyChanged)
        txtStandardCost.DataBindings.Add("text", HealDetailObject, "standard_cost", True, DataSourceUpdateMode.OnPropertyChanged)
        txtVolume.DataBindings.Add("text", HealDetailObject, "volume", True, DataSourceUpdateMode.OnPropertyChanged)

        cbxVolumeUnit.DataBindings.Add("value", HealDetailObject, "volume_unit", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxSaleUnit.DataBindings.Add("value", HealDetailObject, "unit", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxUseUnit.DataBindings.Add("value", HealDetailObject, "use_unit", True, DataSourceUpdateMode.OnPropertyChanged)

        lblHealItem.DataBindings.Add("Text", HealItem, "full_name")
        lblHealPart.DataBindings.Add("text", HealPart, "full_name")

        chkDelete.DataBindings.Add("Checked", HealDetailObject, "is_deleted", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkRecordLogNotNeeded.DataBindings.Add("Checked", HealDetailObject, "RecordLogNotNeeded", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkStopUnitLowerThanBasePrice.DataBindings.Add("Checked", HealDetailObject, "StopUnitLessThanBasePrice", False, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        btnUpdate.Enabled = True
        If HealDetailObject.RecordState <> BaseBeauty.enuRecordState.Inserted Then
            HealDetailObject.RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Private Sub txtQty_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQty.TextChanged
        'Dim retVal As Integer
        'If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
        '    HealDetailObject.qty = Nothing
        'Else
        '    If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
        '        HealDetailObject.qty = retVal
        '    End If
        'End If

    End Sub

    Private Sub txtFee_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFee.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.qty = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.qty = retVal
            End If
        End If
    End Sub

    Private Sub txtBonus_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBonus.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.qty = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.qty = retVal
            End If
        End If
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        grdEventCombo.PerformAction(UltraGridAction.ExitEditMode)
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
            Exit Sub
        End If
        If HealDetailObject.volume.HasValue Then
            If HealDetailObject.volume.Value = 0 Then
                HealDetailObject.volume = Nothing
            End If
        End If
        If Not HealDetailObject.RecordLogNotNeeded.HasValue Then
            HealDetailObject.RecordLogNotNeeded = False
        End If
        If Not HealDetailObject.use_qty.HasValue Then
            HealDetailObject.use_qty = 1
        End If
        If String.IsNullOrEmpty(HealDetailObject.unit) Then
            MessageBox.Show("銷售單位不可空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(HealDetailObject.use_unit) Then
            MessageBox.Show("消耗單位不可空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(txtHealDetailNo.Text) Then
            MessageBox.Show("療程方式代碼不可空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf Not Integer.TryParse(txtHealDetailNo.Text, Nothing)
            MessageBox.Show("療程方式代碼必須為數字", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf (txtHealDetailNo.Text & "").Trim().Length <> 2
            MessageBox.Show("療程方式代碼必須為兩碼", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf cbxUseUnit.SelectedIndex = -1 Then
            MessageBox.Show("消耗單位必須指定", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf cbxSaleUnit.Value <> cbxUseUnit.Value AndAlso String.IsNullOrEmpty(txtUseQty.Text) Then
            MessageBox.Show("消耗單位若不同於購買單位, 則消耗數量必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        If CurrentFormMode = Factory.enuFormMode.Insert Then
            HealDetailObject.heal_no = HealMasterInst.heal_no
            HealDetailObject.heal_item_no = HealItem.heal_item_no
            HealDetailObject.heal_part_no = HealPart.heal_part_no
            HealDetailObject.item_no = txtHealDetailNo.Text
            HealDetailObject.heal_detail_no = String.Format("{0}-{1}-{2}", HealDetailObject.heal_item_no, HealPart.heal_part_no, HealDetailObject.item_no)
        End If
        Dim full_name As String = ""
        Dim master_name As String = Trim(HealMasterInst.item_name & "")
        Dim item_name As String = Trim(HealItem.item_name & "")
        Dim part_name As String = Trim(HealPart.item_name & "")
        Dim detail_name As String = Trim(HealDetailObject.detail_name & "")
        full_name = String.Format("{0}/{1}/{2}/{3}", master_name, item_name, part_name, detail_name)
        HealDetailObject.full_name = full_name

        If Not HealDetailObject.unit_price.HasValue Then
            HealDetailObject.unit_price = 0
        End If

        Dim total_price As Integer? = HealDetailObject.unit_price
        If HealMasterInst.event_combo Then
            If grdEventCombo.Rows.Count > 0 Then
                Dim event_price = EventComboList.Where(Function(p) p.record_state <> enuRecordState.Deleted).Sum(Function(p) p.event_price)
                If total_price <> event_price Then
                    If MessageBox.Show("活動套組的項目活動價格加總不等於活動套組的銷售牌價" & "繼續更新?", "系統警告", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then

                        Exit Sub
                    End If

                End If
            End If
        End If

        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("更新資料中..")
            bwUpdate.RunWorkerAsync()
        End If

    End Sub

    Private Sub txtUnitPrice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUnitPrice.TextChanged, txtVolume.TextChanged, txtBaseUnitPrice.TextChanged
        'Dim retVal As Integer
        'If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
        '    HealDetailObject.unit_price = Nothing
        'Else
        '    If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
        '        HealDetailObject.unit_price = retVal
        '    End If
        'End If
    End Sub

    Private Sub txtPackPrice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPackPrice.TextChanged, txtStandardCost.TextChanged, txtBasePackPrice.TextChanged
        'Dim retVal As Integer
        'If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
        '    HealDetailObject.pack_price = Nothing
        'Else
        '    If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
        '        HealDetailObject.pack_price = retVal
        '    End If
        'End If
    End Sub

    Private Sub txtPackQty_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPackQty.TextChanged
        'Dim retVal As Integer
        'If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
        '    HealDetailObject.pack_qty = Nothing
        'Else
        '    If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
        '        HealDetailObject.pack_qty = retVal
        '    End If
        'End If
    End Sub

    Private Sub txtDescription_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.TextChanged
        'If HealDetailObject IsNot Nothing Then
        '    HealDetailObject.description = txtDescription.Text
        'End If
    End Sub

    Private Sub txtInstruction_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInstruction.TextChanged
        'If HealDetailObject IsNot Nothing Then
        '    HealDetailObject.instruction = txtInstruction.Text
        'End If
    End Sub

    Private Sub grdEventCombo_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdEventCombo.AfterRowsDeleted
        btnUpdate.Enabled = True
    End Sub

    Private Sub grdEventCombo_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdEventCombo.BeforeRowsDeleted
        For Each gr In e.Rows
            Dim item As heal_event_combo = gr.Tag
            Dim pkey = item.pkey
            Dim ec = EventComboList.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If ec IsNot Nothing Then
                ec.record_state = enuRecordState.Deleted
            End If
        Next
    End Sub

    Private Sub grdEventCombo_Paint(sender As Object, e As PaintEventArgs) Handles grdEventCombo.Paint
        If grdEventCombo.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim frm As New frmEventCombo
        frm.HealMasters = HealMasters
        frm.HealItems = HealItems
        frm.HealDetails = HealDetails
        frm.HealParts = HealParts

        If frm.ShowDialog = DialogResult.OK Then
            Dim retItem = frm.ReturnItem
            If EventComboList.Where(Function(p) p.record_state <> enuRecordState.Deleted AndAlso p.item_type = "H" AndAlso p.heal_detail_no_rel = retItem.heal_detail_no_rel).Any Then
                MessageBox.Show("此項目已經加入清單", "警告", MessageBoxButtons.OK)
                Exit Sub
            End If
            retItem.pkey = Guid.NewGuid
            retItem.record_state = enuRecordState.Inserted
            retItem.heal_detail_no = HealDetailObject.heal_detail_no
            EventComboList.Add(retItem)

            Dim gr = grdEventCombo.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = retItem
            dr.Tag = retItem

            With retItem
                .event_price = 0
                dr.SetCellValue("heal_detail_no_rel", .heal_detail_no_rel)
                Dim item_type As String = ""
                Select Case .item_type
                    Case "H"
                        item_type = "療程"
                    Case "P"
                        item_type = "保耗"
                End Select
                dr.SetCellValue("item_type", item_type)
                dr.SetCellValue("full_name", .full_name)
                Dim method_desc As String = ""
                Select Case .method_code
                    Case "S"
                        method_desc = "單次"
                    Case "P"
                        method_desc = "療程"
                    Case "CP"
                        method_desc = "組合療程"
                End Select
                dr.SetCellValue("method_code", method_desc)
                Dim sale_type = LookupFactory.GetSaleType(retItem.sale_type)
                dr.SetCellValue("sale_type", sale_type)
                dr.SetCellValue("log_type", .log_type)
                dr.SetCellValue("qty", .qty)
                dr.SetCellValue("sale_count", .sale_count)
                dr.SetCellValue("create_id", .create_id)
                dr.SetCellValue("create_date", .create_date)
            End With
            gr.Update()
            btnUpdate.Enabled = True
        End If
    End Sub

    Private Sub btnAddProd_Click(sender As Object, e As EventArgs) Handles btnAddProd.Click
        Dim frm As New Selectors.frmSelectSaleItems
        frm.sale_type = "B"
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim orderItemObj = frm.orderObj
            orderItemObj.RecordState = BaseBeauty.enuRecordState.Inserted
            orderItemObj.is_deleted = False

            Dim retItem As New heal_event_combo
            retItem.pkey = Guid.NewGuid
            retItem.record_state = enuRecordState.Inserted
            retItem.heal_detail_no = HealDetailObject.heal_detail_no
            With orderItemObj
                retItem.item_type = "P"
                retItem.prod_no = .prod_no
                retItem.prod_name = .prod_name
                retItem.prod_spec = .prod_spec
                retItem.prod_unit = .prod_unit
                retItem.full_name = .full_name
                retItem.sale_type = orderItemObj.sale_type
                retItem.qty = .qty
                retItem.sale_price = 0
                retItem.discount = 0
                retItem.base_price = 0
                retItem.defined_price = 0
                retItem.create_id = CurrentUser.instance.LoginInfo.emp_name
                retItem.create_date = DateTime.Now
                retItem.root_name = .root_name
                retItem.sub_cat_name = .sub_cat_name
            End With

            If EventComboList.Where(Function(p) p.record_state <> enuRecordState.Deleted AndAlso p.item_type = "P" AndAlso p.prod_no = retItem.prod_no).Any Then
                MessageBox.Show("此項目已經加入清單", "警告", MessageBoxButtons.OK)
                Exit Sub
            End If
            EventComboList.Add(retItem)


            Dim gr = grdEventCombo.Rows.Band.AddNew
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = retItem
            dr.Tag = retItem
            With retItem
                dr.SetCellValue("heal_detail_no_rel", .prod_no)
                Dim item_type As String = ""
                Select Case .item_type
                    Case "H"
                        item_type = "療程"
                    Case "P"
                        item_type = "保耗"
                End Select
                dr.SetCellValue("item_type", item_type)
                dr.SetCellValue("full_name", .full_name)
                Dim method_desc As String = ""
                Select Case .method_code
                    Case "S"
                        method_desc = "單次"
                    Case "P"
                        method_desc = "療程"
                    Case "CP"
                        method_desc = "組合療程"
                End Select
                dr.SetCellValue("method_code", method_desc)
                Dim sale_type_name = LookupFactory.GetSaleType(retItem.sale_type)
                dr.SetCellValue("sale_type", sale_type_name)
                dr.SetCellValue("log_type", .log_type)
                dr.SetCellValue("qty", .qty)
                dr.SetCellValue("sale_count", .sale_count)
                dr.SetCellValue("create_id", .create_id)
                dr.SetCellValue("create_date", .create_date)
            End With
            gr.Update()
            btnUpdate.Enabled = True
        End If
        frm.Dispose()
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If grdEventCombo.ActiveRow IsNot Nothing Then
            If MessageBox.Show("確定移除選定的項目嗎?", "警告", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
                Exit Sub
            End If
        End If
        grdEventCombo.ActiveRow.Delete(False)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = Treatment.instance.UpdateHealDetail(HealDetailObject)
        If rs.IsSuccess Then
            rs = Treatment.instance.UpdateEventComboList(EventComboList)
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        Try
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                btnUpdate.Enabled = False
                                Select Case FormMode
                                    Case enuFormMode.Insert
                                        SendMessage("新增完成", "")
                                    Case Else
                                        SendMessage("更新完成", "")
                                End Select

                                HealDetailObject.RecordState = BaseBeauty.enuRecordState.None

                                Dim delItems = EventComboList.Where(Function(p) p.record_state = enuRecordState.Deleted).ToList
                                For Each delitem In delItems
                                    EventComboList.Remove(delitem)
                                Next
                                For Each item In EventComboList
                                    item.record_state = enuRecordState.None
                                Next
                                Select Case FormMode
                                    Case enuFormMode.Insert
                                        RaiseEvent OnExecuteCompleted(HealDetailObject, "detail", "insert")
                                    Case Else
                                        RaiseEvent OnExecuteCompleted(HealDetailObject, "detail", "Update")
                                End Select
                            Else
                                MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                            End If

                        Catch ex As Exception
                            SendMessage(ex.Message, "新增失敗")
                        Finally
                            pb.Hide()
                        End Try
                    End Sub)
    End Sub

    Private Sub grdEventCombo_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdEventCombo.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "event_price"
                Dim obj As heal_event_combo = e.Cell.Row.Tag
                obj.event_price = e.Cell.Value
                obj.record_state = enuRecordState.Modified
                btnUpdate.Enabled = True
            Case "qty"
                Dim obj As heal_event_combo = e.Cell.Row.Tag
                obj.qty = e.Cell.Value
                obj.sale_count = e.Cell.Value
                obj.record_state = enuRecordState.Modified
                btnUpdate.Enabled = True
        End Select

    End Sub

    Private Sub grdEventCombo_KeyDown(sender As Object, e As KeyEventArgs) Handles grdEventCombo.KeyDown
        If grdEventCombo.ActiveCell IsNot Nothing Then
            Select Case grdEventCombo.ActiveCell.Column.Key
                Case "event_price"
                    Select Case e.KeyCode
                        Case Keys.Enter, Keys.Tab
                            btnUpdate.Enabled = True
                    End Select
            End Select
        End If
    End Sub
    'Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub LoadUnit()
        If frm療程項目設定.UnitList Is Nothing Then
            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If
        Else
            cbxSaleUnit.DataSource = frm療程項目設定.UnitList
            cbxSaleUnit.DisplayMember = "unit"
            cbxSaleUnit.ValueMember = "unit"
            cbxSaleUnit.Update()

            cbxUseUnit.DataSource = frm療程項目設定.UnitList
            cbxUseUnit.DisplayMember = "unit"
            cbxUseUnit.ValueMember = "unit"
            cbxUseUnit.Update()
        End If
        

    End Sub

    Private Sub btnUnit_Click(sender As Object, e As EventArgs) Handles btnUnit.Click
        Dim frm As New frmHealUnit
        If frm.ShowDialog = DialogResult.OK Then
            frm療程項目設定.UnitList = frm.UnitObj.Where(Function(p) p.deleted = False).OrderBy(Function(p) p.unit).ToList()
            LoadUnit()
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        frm療程項目設定.UnitList = OrderFactory.GetHealUnit
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadUnit()
                    End Sub)
    End Sub

    Private Sub cbxUseUnit_SelectionChanged(sender As Object, e As EventArgs) Handles cbxUseUnit.SelectionChanged
        Dim use_unit = cbxUseUnit.Value
        Dim unit = cbxSaleUnit.Value
        lblSaleUnit.Text = String.Format("1 {0} = ", unit)
        lblUseUnit.Text = use_unit
        If use_unit <> unit Then
            lblSaleUnit.Visible = True
            txtUseQty.Visible = True
            lblUseUnit.Visible = True
        Else
            lblSaleUnit.Visible = False
            txtUseQty.Visible = False
            lblUseUnit.Visible = False
            txtUseQty.Text = 1
        End If
    End Sub

    Private Sub cbxSaleUnit_SelectionChanged(sender As Object, e As EventArgs) Handles cbxSaleUnit.SelectionChanged
        If cbxUseUnit.SelectedIndex = -1 Then
            lblSaleUnit.Visible = False
            txtUseQty.Visible = False
            lblUseUnit.Visible = False
        Else
            Dim use_unit = cbxUseUnit.Value
            Dim unit = cbxSaleUnit.Value
            lblSaleUnit.Text = String.Format("1 {0} = ", unit)

            If use_unit <> unit Then
                lblSaleUnit.Visible = True
                txtUseQty.Visible = True
                lblUseUnit.Visible = True
                txtUseQty.Text = 1
            Else
                lblSaleUnit.Visible = False
                txtUseQty.Visible = False
                lblUseUnit.Visible = False
                txtUseQty.Text = 1
            End If
        End If
    End Sub

    Private Sub btnUpdate_BindingContextChanged(sender As Object, e As EventArgs) Handles btnUpdate.BindingContextChanged

    End Sub
End Class
