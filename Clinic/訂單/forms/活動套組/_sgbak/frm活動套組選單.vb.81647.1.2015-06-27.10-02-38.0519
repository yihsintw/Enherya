Public Class frm活動套組選單
    Private _parentItem As ord010_item
    Public Property ParentItem() As ord010_item
        Get
            Return _parentItem
        End Get
        Set(ByVal value As ord010_item)
            _parentItem = value
        End Set
    End Property

    Private _intQty As Integer
    Public Property intQty() As Integer
        Get
            Return _intQty
        End Get
        Set(ByVal value As Integer)
            _intQty = value
        End Set
    End Property


    Private _eclist As List(Of heal_event_combo)
    Public Property eventComboList() As List(Of heal_event_combo)
        Get
            Return _eclist
        End Get
        Set(ByVal value As List(Of heal_event_combo))
            _eclist = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "取消"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "新增確認"
                grdEventCombo.PerformAction(UltraGridAction.ExitEditMode)
                eventComboList.Clear()
                For Each gr In grdEventCombo.Rows.Where(Function(p) CType(p, UltraGridRow).Cells("checked").Value).ToList
                    eventComboList.Add(gr.Tag)
                Next
                Me.DialogResult = Windows.Forms.DialogResult.OK
        End Select
    End Sub

    Private Sub frm活動套組選單_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
        is_loaded = True
    End Sub

    Sub InitLoad()
        lblHealDetailNo.Text = ParentItem.heal_detail_no
        lblItemName.Text = ParentItem.full_name
        txtQty.DataBindings.Add("Value", Me, "intQty", True, DataSourceUpdateMode.OnPropertyChanged, 1)
        For Each item In eventComboList
            item.prev_qty = item.qty
            item.prev_sale_count = item.sale_count

            item.qty = item.prev_qty * intQty
            item.sale_count = item.prev_sale_count * intQty
        Next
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
            dr.SetCellValue("checked", True)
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
            End With


            gr.Update()
        Next
    End Sub
    Dim is_loaded As Boolean = False
    Private Sub txtQty_ValueChanged(sender As Object, e As EventArgs) Handles txtQty.ValueChanged
        If is_loaded Then
            intQty = txtQty.Value
            For Each item In eventComboList
                item.qty = item.prev_qty * intQty
                item.sale_count = item.prev_sale_count * intQty
            Next

            LoadHealEventCombo()

        End If


    End Sub
End Class