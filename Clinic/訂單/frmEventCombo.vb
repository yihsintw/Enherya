Public Class frmEventCombo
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
    Private _ReturnItem As heal_event_combo
    Public Property ReturnItem() As heal_event_combo
        Get
            Return _ReturnItem
        End Get
        Set(ByVal value As heal_event_combo)
            _ReturnItem = value
        End Set
    End Property
    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "新增"
                If cbxHealDetailNo.SelectedItem Is Nothing Then
                    MessageBox.Show("必須選取一個療程方式", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
                Dim newInst As New heal_event_combo
                newInst.pkey = Guid.NewGuid
                newInst.heal_detail_no_rel = cbxHealDetailNo.Value
                Dim heal_no As String = cbxHealNo.Value
                Dim heal_item_no As String = cbxHealItemNo.Value
                Dim heal_part_no As String = cbxHealPart.Value
                Dim heal_detail_no As String = cbxHealDetailNo.Value

                Dim mst = HealMasters.Where(Function(p) p.heal_no = heal_no).FirstOrDefault
                Dim itm = HealItems.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
                Dim part = HealParts.Where(Function(p) p.heal_part_no = heal_part_no).FirstOrDefault
                Dim dtl = HealDetails.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                Dim master_name As String = "", item_name As String = "", detail_name As String = "", part_name As String = ""
                If mst IsNot Nothing Then
                    newInst.master_name = mst.item_name
                    newInst.log_type = mst.log_type
                    master_name = (mst.item_name & "").Trim()
                End If
                If itm IsNot Nothing Then
                    newInst.item_name = itm.item_name
                    item_name = (itm.item_name & "").Trim()
                End If
                If part IsNot Nothing Then
                    part_name = (part.item_name & "").Trim()
                    newInst.part_name = part_name
                End If
                If dtl IsNot Nothing Then
                    newInst.heal_detail_no = heal_detail_no
                    newInst.detail_name = dtl.detail_name
                    detail_name = (dtl.detail_name & "").Trim()
                End If
                newInst.full_name = String.Format("{0}/{1}/{2}/{3}", master_name, item_name, part_name, detail_name)
                newInst.item_type = "H"
                newInst.sale_price = 0
                newInst.defined_price = 0
                newInst.discount = 0
                newInst.sale_type = cbxSaleType.Value
                newInst.method_code = cbxMethod.Value
                Dim intUnitcount As Integer = txtUnitCount.Text
                Dim intQty As Integer = txtQty.Text
                newInst.qty = intQty
                txtSaleCount.Text = intUnitcount * intQty
                newInst.sale_count = txtSaleCount.Text
                ReturnItem = newInst
                Me.DialogResult = Windows.Forms.DialogResult.OK
        End Select
    End Sub

    Private Sub frmEventCombo_Load(sender As Object, e As EventArgs) Handles Me.Load
        If HealMasters IsNot Nothing Then
            '需顯示活動套組項
            Dim lst = HealMasters.Where(Function(p) Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList() ' p.event_combo = False).ToList
            cbxHealNo.DataSource = lst
            cbxHealNo.DisplayMember = "full_name"
            cbxHealNo.ValueMember = "heal_no"
            cbxHealNo.SelectedIndex = 0
        End If

        'If HealParts IsNot Nothing Then
        '    Dim lst = HealParts.Where(Function(p) HealDetails.Where(Function(pp) pp.heal_part_no = p.heal_part_no).Any).ToList
        '    cbxHealPart.DataSource = lst
        '    cbxHealPart.DisplayMember = "full_name"
        '    cbxHealPart.ValueMember = "heal_part_no"
        'End If
        Dim lookuplst = BeautyBase.LookupFactory.GetSale_Methods
        If lookuplst Is Nothing Then
            lookuplst = New Object
        End If
        cbxMethod.DataSource = lookuplst
        cbxMethod.DisplayMember = "method_description"
        cbxMethod.ValueMember = "method_code"
        cbxMethod.Value = "S"

        Dim SaleTypes = LookupFactory.GetSaleTypes
        Dim typeList = SaleTypes.Where(Function(p) p.sale_type <> "B").ToList()
        cbxSaleType.DataSource = typeList
        cbxSaleType.DisplayMember = "type_name"
        cbxSaleType.ValueMember = "sale_type"
        cbxSaleType.Value = "S"
    End Sub

    Private Sub cbxHealNo_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealNo.SelectionChanged
        If cbxHealNo.SelectedIndex > -1 Then
            Dim heal_no = cbxHealNo.Value
            Dim lst = HealItems.Where(Function(p) p.heal_no = heal_no AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList
            cbxHealItemNo.SelectedIndex = -1
            cbxHealItemNo.DataSource = lst
            cbxHealItemNo.DisplayMember = "full_name"
            cbxHealItemNo.ValueMember = "heal_item_no"
            cbxHealDetailNo.DataSource = Nothing

            cbxHealItemNo.SelectedIndex = 0
        End If
    End Sub

    Private Sub cbxHealItemNo_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealItemNo.SelectionChanged
        If cbxHealItemNo.SelectedIndex > -1 Then
            Dim heal_item_no = cbxHealItemNo.Value
            Dim lst = HealDetails.Where(Function(p) p.heal_item_no = heal_item_no).ToList
            Dim partList = HealParts.Where(Function(p) lst.Where(Function(pp) pp.heal_part_no = p.heal_part_no).Any).ToList
            cbxHealPart.DataSource = partList
            cbxHealPart.DisplayMember = "full_name"
            cbxHealPart.ValueMember = "heal_part_no"
            If partList.Count > 0 Then
                cbxHealPart.SelectedIndex = 0
                If partList.Count = 1 Then
                    cbxHealPart_SelectionChanged(cbxHealPart, Nothing)
                End If
            End If
        End If
    End Sub

    Private Sub cbxMethod_SelectionChanged(sender As Object, e As EventArgs) Handles cbxMethod.SelectionChanged
        If cbxHealDetailNo.SelectedIndex < 0 Then
            MessageBox.Show("請先選取[部位]", "提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim heal_detail_no As String = cbxHealDetailNo.Value
        Dim dtl = HealDetails.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
        Dim method_code = cbxMethod.Value
        Dim intCount As Integer = 0
        Select Case method_code
            Case "S"
                intCount = 1
            Case "P"
                If Not dtl.pack_qty.HasValue Then
                    dtl.pack_qty = 1
                End If
                intCount = dtl.pack_qty
        End Select
        txtUnitCount.Text = intCount

        Dim intQty As Integer = txtQty.Text
        Dim SaleCount As Integer = intQty * intCount
        txtSaleCount.Text = SaleCount
    End Sub

    Private Sub txtUnitCount_LostFocus(sender As Object, e As EventArgs) Handles txtUnitCount.LostFocus
        Dim intQty As Integer = txtQty.Text
        Dim intCount As Integer = txtUnitCount.Text
        Dim intSaleCount As Integer = intQty * intCount
        txtSaleCount.Text = intSaleCount
    End Sub

    Private Sub txtQty_LostFocus(sender As Object, e As EventArgs) Handles txtQty.LostFocus
        Dim intQty As Integer = txtQty.Text
        Dim intCount As Integer = txtUnitCount.Text
        Dim intSaleCount As Integer = intQty * intCount
        txtSaleCount.Text = intSaleCount
    End Sub

    Private Sub cbxHealPart_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealPart.SelectionChanged
        If cbxHealPart.SelectedIndex > -1 Then
            Dim heal_item_no As String = cbxHealItemNo.Value
            Dim heal_part_no As String = cbxHealPart.Value
            Dim lst = HealDetails.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList
            cbxHealDetailNo.SelectedIndex = -1
            cbxHealDetailNo.DataSource = lst
            cbxHealDetailNo.DisplayMember = "detail_full_name"
            cbxHealDetailNo.ValueMember = "heal_detail_no"
            cbxHealDetailNo.SelectedIndex = 0
        End If
    End Sub

    Private Sub frmEventCombo_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class