Public Class frm重要銷售項目
    Private _HealList As List(Of comm_critical_item_H)
    Public Property HealList() As List(Of comm_critical_item_H)
        Get
            Return _HealList
        End Get
        Set(ByVal value As List(Of comm_critical_item_H))
            _HealList = value
        End Set
    End Property
    Private _ProdList As List(Of comm_critical_item_P)
    Public Property ProdList() As List(Of comm_critical_item_P)
        Get
            Return _ProdList
        End Get
        Set(ByVal value As List(Of comm_critical_item_P))
            _ProdList = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "儲存並關閉"
                grdHealItems.PerformAction(UltraGridAction.ExitEditMode)
                grdProdItems.PerformAction(UltraGridAction.ExitEditMode)

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("更新資料中")
                    bwUpdate.RunWorkerAsync()
                End If
                
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub frm重要銷售項目_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub frm重要銷售項目_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Dim svrDate = Factory.ServerDateTime
        uYearMonth.Year = svrDate.Year
        uYearMonth.Month = svrDate.Month
        UpdateEffectiveDate()

        LoadSaleItems()
        If Not bwLoadItems.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadItems.RunWorkerAsync()
        End If
    End Sub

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
    Private _ItemRoots As List(Of item_root)
    Public Property ItemRoots() As List(Of item_root)
        Get
            Return _ItemRoots
        End Get
        Set(ByVal value As List(Of item_root))
            _ItemRoots = value
        End Set
    End Property
    Private _ProdCategories As List(Of prod_sub_category)
    Public Property ProdCategories() As List(Of prod_sub_category)
        Get
            Return _ProdCategories
        End Get
        Set(ByVal value As List(Of prod_sub_category))
            _ProdCategories = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub LoadItems()
        HealMasters = Treatment.instance.GetHealMasters
        HealItems = Treatment.instance.GetHealItems
        'ItemRoots = SupFactory.GetProdItemRoots().Where(Function(p) p.item_type = "P").ToList
        'ProdCategories = SupFactory.GetProdCats
        HealList = CommFactory.Get重要銷售項目_Heal()
        ProdList = CommFactory.Get重要銷售項目_Prod()
        For Each item In HealList
            item.RecordState = BaseBeauty.enuRecordState.None
        Next
        For Each item In ProdList
            item.RecordState = BaseBeauty.enuRecordState.None
        Next
    End Sub

    Sub LoadSaleItems()
        Dim lst As New List(Of LookupString)
        lst.Add(New LookupString With {.code = 1, .descr = "重要銷售項目一"})
        lst.Add(New LookupString With {.code = 2, .descr = "重要銷售項目二"})
        lst.Add(New LookupString With {.code = 11, .descr = "調整項目-諮詢師"})
        lst.Add(New LookupString With {.code = 12, .descr = "調整項目-醫美師"})

        dsSaleItem.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdSaleItems.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            gr.Cells("sale_item").Value = lst(i).descr
            gr.Update()
        Next
    End Sub

    Private Sub bwLoadItems_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItems.DoWork
        LoadItems()
    End Sub

    Private Sub bwLoadItems_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItems.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadItemsBacktoMain()
                        End Sub)
        Else
            LoadItemsBacktoMain()
        End If
    End Sub

    Sub LoadItemsBacktoMain()
        Dim masterList As New List(Of LookupString)
        For Each item In HealMasters.OrderBy(Function(p) p.heal_no).ToList
            masterList.Add(New LookupString With {.descr = item.item_name, .code = item.heal_no, .Tag = item})
        Next
        cbxMaster.DataSource = masterList
        cbxMaster.DisplayMember = "descr"
        cbxMaster.ValueMember = "code"
        cbxMaster.SelectedIndex = 0

        'Dim rootList As New List(Of LookupString)
        'For Each item In ItemRoots
        '    rootList.Add(New LookupString() With {.descr = item.item_name, .code = item.pkey_root})
        'Next
        'cbxProdRoot.DataSource = rootList
        'cbxProdRoot.DisplayMember = "descr"
        'cbxProdRoot.ValueMember = "code"
        'cbxProdRoot.SelectedIndex = 0
        pb.Hide()
    End Sub

    Private Sub cbxMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxMaster.SelectionChangeCommitted
       
    End Sub

    Private Sub cbxMaster_SelectionChanged(sender As Object, e As EventArgs) Handles cbxMaster.SelectionChanged
        cbxItem.SelectedIndex = -1
        Dim heal_no = cbxMaster.Value
        Dim itemList = HealItems.Where(Function(p) p.heal_no = heal_no).ToList
        Dim lst As New List(Of LookupString)
        For Each item In itemList
            lst.Add(New LookupString() With {.descr = String.Format("{0} {1}", item.item_name, item.heal_item_no), .code = item.heal_item_no, .Tag = item})
        Next
        cbxItem.DataSource = lst
        cbxItem.DisplayMember = "descr"
        cbxItem.ValueMember = "code"
        cbxItem.SelectedIndex = 0
    End Sub

    'Private Sub cbxProdRoot_SelectionChanged(sender As Object, e As EventArgs)
    '    cbxProdCat.SelectedIndex = -1
    '    Dim pkey_root = cbxProdRoot.Value
    '    Dim itemList = ProdCategories.Where(Function(p) p.pkey_root = pkey_root).ToList
    '    Dim lst As New List(Of LookupString)
    '    For Each item In itemList
    '        lst.Add(New LookupString() With {.descr = String.Format("{0}", item.prod_sub_cat), .code = item.pkey_sub_cat})
    '    Next
    '    cbxProdCat.DataSource = lst
    '    cbxProdCat.DisplayMember = "descr"
    '    cbxProdCat.ValueMember = "code"
    '    cbxProdCat.SelectedIndex = 0
    'End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnAddProdItem.Click

        If grdSaleItems.Selected.Rows.Count > 0 Then
            Dim item_no = CType(grdSaleItems.Selected.Rows(0).Tag, LookupString).code

            Dim frm As New Selectors.frmSelectSaleItems(True)
            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                Dim prodObj = frm.ProdObj

                Dim prod_no As String = prodObj.prod_no
                Dim prod_name As String = prodObj.prod_name

                If grdProdItems.Rows.Where(Function(p) CType(p.Tag, comm_critical_item_P).item_no = item_no AndAlso CType(p.Tag, comm_critical_item_P).prod_no = prod_no).Any Then
                    MessageBox.Show(String.Format("欲新增的項目[{0}]已存在清單上", prod_no), "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
                Dim newItem As New comm_critical_item_P
                newItem.RecordState = BaseBeauty.enuRecordState.Inserted
                newItem.pkey = Guid.NewGuid
                newItem.eff_year = EffectiveYear
                newItem.eff_month = EffectiveMonth
                newItem.item_no = item_no
                newItem.prod_no = prod_no
                newItem.prod_name = prod_name
                newItem.perc = 0
                ProdList.Add(newItem)

                Dim gr = grdProdItems.Rows.Band.AddNew()
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = newItem
                dr.Tag = newItem

                dr.SetCellValue("prod_no", newItem.prod_no)
                dr.SetCellValue("prod_name", newItem.prod_name)
                dr.SetCellValue("perc", newItem.perc)
                gr.Update()
                UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
            End If
        End If

        
    End Sub

    Private Sub grdSaleItems_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdSaleItems.AfterRowsDeleted

    End Sub

    Dim EffectiveYear As Integer, EffectiveMonth As Integer
    Sub UpdateEffectiveDate()
        EffectiveYear = uYearMonth.Year
        EffectiveMonth = uYearMonth.Month
    End Sub
    Private Sub grdSaleItems_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdSaleItems.AfterSelectChange
        UpdateEffectiveDate()

        If grdSaleItems.Selected.Rows.Count > 0 Then
            Dim saleitem As String = grdSaleItems.Selected.Rows(0).Cells("sale_item").Value
            lblSaleItem.Text = saleitem
            Dim item_no = CType(grdSaleItems.Selected.Rows(0).Tag, LookupString).code
            Dim HealItems = HealList.Where(Function(p) p.item_no = item_no AndAlso p.eff_year = EffectiveYear AndAlso p.eff_month = EffectiveMonth).OrderBy(Function(p) p.heal_item_no).ToList
            Dim ProdItems = ProdList.Where(Function(p) p.item_no = item_no AndAlso p.eff_year = EffectiveYear AndAlso p.eff_month = EffectiveMonth).OrderBy(Function(p) p.prod_no).ToList
            dsHealItems.Rows.Clear()
            dsHealItems.Rows.SetCount(HealItems.Count)
            For i As Integer = 0 To HealItems.Count - 1
                Dim gr = grdHealItems.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = HealItems(i)
                dr.Tag = HealItems(i)
                dr.SetCellValue("master_name", HealItems(i).master_name)
                dr.SetCellValue("item_name", HealItems(i).item_name)
                dr.SetCellValue("heal_item_no", HealItems(i).heal_item_no)
                dr.SetCellValue("perc", HealItems(i).perc)

                gr.Update()
            Next

            dsProdItems.Rows.Clear()
            dsProdItems.Rows.SetCount(ProdItems.Count)
            For i As Integer = 0 To ProdItems.Count - 1
                Dim gr = grdProdItems.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = ProdItems(i)
                dr.Tag = ProdItems(i)
                dr.SetCellValue("prod_no", ProdItems(i).prod_no)
                dr.SetCellValue("prod_name", ProdItems(i).prod_name)
                dr.SetCellValue("perc", ProdItems(i).perc)

                gr.Update()
            Next

        End If

    End Sub

    Private Sub grdSaleItems_Paint(sender As Object, e As PaintEventArgs) Handles grdSaleItems.Paint
        If grdSaleItems.Selected.Rows.Count > 0 Then
            btnAddHealItem.Enabled = True
            btnAddProdItem.Enabled = True
        Else
            btnAddHealItem.Enabled = False
            btnAddProdItem.Enabled = False
        End If
    End Sub

    Private Sub grdHealItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdHealItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                CType(e.Cell.Row.Tag, comm_critical_item_H).perc = e.Cell.Value
                UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
                If CType(e.Cell.Row.Tag, comm_critical_item_H).RecordState = BaseBeauty.enuRecordState.None Then
                    CType(e.Cell.Row.Tag, comm_critical_item_H).RecordState = BaseBeauty.enuRecordState.Modified
                End If
        End Select
    End Sub

    Private Sub grdHealItems_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdHealItems.AfterRowsDeleted
        UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
    End Sub

    Private Sub grdHealItems_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdHealItems.BeforeRowsDeleted
        Dim msg As String = ""
        If e.Rows.Count = 1 Then
            Dim item As comm_critical_item_H = e.Rows(0).Tag
            msg = String.Format("確定移除此個項目[{0}]?", item.item_name)
        Else
            msg = String.Format("確定移除 {0} 個項目?", e.Rows.Count)
        End If
        If MessageBox.Show(msg, "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
            Exit Sub
        End If

        For Each gr In e.Rows
            Dim item As comm_critical_item_H = gr.Tag
            item.RecordState = BaseBeauty.enuRecordState.Deleted

            'Dim qry = HealList.Where(Function(p) p.heal_item_no = item.heal_item_no AndAlso p.item_no = item.item_no).FirstOrDefault
            'If qry IsNot Nothing Then
            '    qry.RecordState = BaseBeauty.enuRecordState.Deleted
            'End If
        Next
    End Sub

    Private Sub grdHealItems_Paint(sender As Object, e As PaintEventArgs) Handles grdHealItems.Paint
        If grdHealItems.Selected.Rows.Count > 0 Then
            btnRemoveHealItem.Enabled = True
        Else
            btnRemoveHealItem.Enabled = False
        End If
    End Sub

    Private Sub grdProdItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdProdItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "perc"
                CType(e.Cell.Row.Tag, comm_critical_item_P).perc = e.Cell.Value
                UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True

                If CType(e.Cell.Row.Tag, comm_critical_item_P).RecordState = BaseBeauty.enuRecordState.None Then
                    CType(e.Cell.Row.Tag, comm_critical_item_P).RecordState = BaseBeauty.enuRecordState.Modified
                End If
        End Select
    End Sub

    Private Sub grdProdItems_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdProdItems.AfterRowsDeleted
        UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
    End Sub

    Private Sub grdProdItems_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdProdItems.BeforeRowsDeleted
        Dim msg As String = ""
        If e.Rows.Count = 1 Then
            Dim item As comm_critical_item_P = e.Rows(0).Tag
            msg = String.Format("確定移除此個項目[{0}]?", item.prod_name)
        Else
            msg = String.Format("確定移除 {0} 個項目?", e.Rows.Count)
        End If
        If MessageBox.Show(msg, "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
            Exit Sub
        End If

        For Each gr In e.Rows
            Dim item As comm_critical_item_P = gr.Tag
            item.RecordState = BaseBeauty.enuRecordState.Deleted

            'Dim qry = ProdList.Where(Function(p) p.prod_no = item.prod_no AndAlso p.item_no = item.item_no).FirstOrDefault
            'If qry IsNot Nothing Then
            '    qry.RecordState = BaseBeauty.enuRecordState.Deleted
            'End If
        Next
    End Sub

    Private Sub grdProdItems_Paint(sender As Object, e As PaintEventArgs) Handles grdProdItems.Paint
        If grdProdItems.Selected.Rows.Count > 0 Then
            btnRemoveProdItem.Enabled = True
        Else
            btnRemoveProdItem.Enabled = False
        End If
    End Sub

    Private Sub btnAddHealItem_Click(sender As Object, e As EventArgs) Handles btnAddHealItem.Click
        If grdSaleItems.Selected.Rows.Count > 0 Then
            Dim heal_item_no As String = cbxItem.Value
            Dim master_name As String = cbxMaster.Text
            Dim obj As LookupString = cbxItem.SelectedItem.ListObject
            Dim item_name As String = CType(obj.Tag, heal_item).item_name
            Dim item_no = CType(grdSaleItems.Selected.Rows(0).Tag, LookupString).code

            If grdHealItems.Rows.Where(Function(p) CType(p.Tag, comm_critical_item_H).item_no = item_no AndAlso CType(p.Tag, comm_critical_item_H).heal_item_no = heal_item_no).Any Then
                MessageBox.Show(String.Format("欲新增的項目[{0}]已存在清單上", heal_item_no), "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newItem As New comm_critical_item_H
            newItem.RecordState = BaseBeauty.enuRecordState.Inserted
            newItem.pkey = Guid.NewGuid
            newItem.eff_year = EffectiveYear
            newItem.eff_month = EffectiveMonth
            newItem.item_no = item_no
            newItem.master_name = master_name
            newItem.item_name = item_name
            newItem.heal_item_no = heal_item_no
            newItem.perc = 0
            HealList.Add(newItem)

            Dim gr = grdHealItems.Rows.Band.AddNew()
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = newItem
            dr.Tag = newItem

            dr.SetCellValue("heal_item_no", newItem.heal_item_no)
            dr.SetCellValue("master_name", newItem.master_name)
            dr.SetCellValue("item_name", newItem.item_name)
            dr.SetCellValue("perc", newItem.perc)


            gr.Update()
            gr.Cells("Perc").Activated = True
            grdHealItems.PerformAction(UltraGridAction.EnterEditMode)
            gr.Cells("Perc").SelectAll()
            UltraToolbarsManager1.Tools("儲存並關閉").SharedProps.Enabled = True
        End If
    End Sub

    Private Sub btnRemoveHealItem_Click(sender As Object, e As EventArgs) Handles btnRemoveHealItem.Click
        If grdHealItems.Selected.Rows.Count > 0 Then
            grdHealItems.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub btnRemoveProdItem_Click(sender As Object, e As EventArgs) Handles btnRemoveProdItem.Click
        If grdProdItems.Selected.Rows.Count > 0 Then
            grdProdItems.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = CommFactory.Update重要銷售項目(HealList, ProdList)
        
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            UpdateBackToMain(e.Result)
                        End Sub)
        Else
            UpdateBackToMain(e.Result)
        End If
    End Sub

    Sub UpdateBackToMain(rs As ReturnStatus)
        Try
            pb.Hide()
            If rs.IsSuccess Then
                Me.DialogResult = Windows.Forms.DialogResult.OK
                Me.Close()
            Else
                MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
            End If
        Finally
        End Try

    End Sub

    Private Sub grdHealItems_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdHealItems.AfterSelectChange
        Dim selectedCount As Integer = grdHealItems.Selected.Rows.Count
        btnRemoveHealItem.Text = String.Format("移除[{0}]", selectedCount)
    End Sub

    Private Sub uYearMonth_MonthSelectChangeCommitted(sender As Object, e As EventArgs) Handles uYearMonth.MonthSelectChangeCommitted
        grdSaleItems_AfterSelectChange(grdSaleItems, Nothing)
    End Sub

    Private Sub uYearMonth_YearValueChanged(sender As Object, e As EventArgs) Handles uYearMonth.YearValueChanged
        grdSaleItems_AfterSelectChange(grdSaleItems, Nothing)
    End Sub

    Private Sub grdProdItems_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdProdItems.AfterSelectChange
        Dim selectedCount As Integer = grdProdItems.Selected.Rows.Count
        btnRemoveProdItem.Text = String.Format("移除[{0}]", selectedCount)
    End Sub
End Class