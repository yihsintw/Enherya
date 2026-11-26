Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frmProdSaleStat
    Enum enuSearchType
        All
        BodyItems
    End Enum

    Enum enuPriceMode
        Member
        Nonmember
        Staff
    End Enum

    Private _searchType As enuSearchType = enuSearchType.All
    Public Property SearchType() As enuSearchType
        Get
            Return _searchType
        End Get
        Set(ByVal value As enuSearchType)
            _searchType = value
        End Set
    End Property

    Private _priceMode As enuPriceMode = enuPriceMode.Member
    Public Property PriceMode() As enuPriceMode
        Get
            Return _priceMode
        End Get
        Set(ByVal value As enuPriceMode)
            _priceMode = value
        End Set
    End Property
    Private _orderobj As ord020_item
    Public Property orderObj() As ord020_item
        Get
            Return _orderobj
        End Get
        Set(ByVal value As ord020_item)
            _orderobj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuConfirm"
                UltraGrid1.UpdateMode = UpdateMode.OnCellChangeOrLostFocus
                Dim intEmptyRealStock As Integer = 0
                For Each dr As UltraGridRow In UltraGrid1.Rows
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
                    For Each item As UltraGridRow In UltraGrid1.Rows
                        invObj = New inv_closed
                        With invObj
                            .pkey = item.GetCellValue("pkey")
                            .pkey_closed_date = pkey
                            .prod_no = item.GetCellValue("prod_no")
                            .prod_name = item.GetCellValue("prod_name")
                            .prod_spec = item.GetCellValue("prod_spec")
                            .prod_unit = item.GetCellValue("prod_unit")
                            .qty_closed = item.GetCellValue("qty_closed")
                            .qty_add = item.GetCellValue("qty_add")
                            .qty_remove = item.GetCellValue("qty_remove")
                            .pkey_cat = item.GetCellValue("pkey_cat")
                            '.bias = item.GetCellValue("real_stock") - item.GetCellValue("in_stock")
                            .bias = item.GetCellValue("bias")
                            .real_stock = item.GetCellValue("real_stock")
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

    Private Sub frmInvAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        txtYear.Value = DateTime.Today.Year
        cbxMonth.Value = DateTime.Today.Month

        Dim qryRootCat = BeautyBase.Treatment.instance.GetItemRoot
        qryRootCat.Insert(0, New item_root With {.item_name = "全部", .pkey_root = Guid.Empty})
        cbxRootCat.DataSource = qryRootCat
        cbxRootCat.DisplayMember = "item_name"
        cbxRootCat.ValueMember = "pkey_root"
        cbxRootCat.SelectedIndex = 0

        '取得分類清單
        Dim qryCat = SupFactory.GetProdSubCategories()

        Dim lookupObj As New List(Of LookupString)
        For Each item In qryCat
            lookupObj.Add(New LookupString() With {.code = item.pkey_sub_cat, .descr = item.prod_sub_cat})
        Next
        lookupObj.Insert(0, New LookupString() With {.descr = "全部", .code = Guid.Empty})
        cbxCat.DataSource = lookupObj
        cbxCat.DisplayMember = "descr"
        cbxCat.ValueMember = "code"

        Dim intYr As Integer = txtYear.Value
        Dim intMn As Integer = cbxMonth.Value
        invObj = InvFactory.GetProdSaleStat(intYr, intMn)

        cbxCat.SelectedIndex = 0
    End Sub

    Private _invObj As List(Of sp_get_prod_sale_statResult)
    Public Property invObj() As List(Of sp_get_prod_sale_statResult)
        Get
            Return _invObj
        End Get
        Set(ByVal value As List(Of sp_get_prod_sale_statResult))
            _invObj = value
        End Set
    End Property

    Sub LoadData()
        Dim prodName As String = txtProdName.Text
        Dim prodNo As String = txtProdNo.Text
        Dim pkey As Guid = cbxCat.Value
        Dim pkey_root As Guid = cbxRootCat.Value
        'Dim intStockLevel As Integer = cbxStockLevel.Value

        Dim qry = invObj.Where(Function(p) (pkey = Guid.Empty OrElse (p.pkey_sub_cat.HasValue AndAlso p.pkey_sub_cat = pkey)) _
                                   AndAlso (String.IsNullOrEmpty(prodName) OrElse (p.prod_name & "").ToLower().Contains((prodName & "").ToLower())) _
                                   AndAlso (String.IsNullOrEmpty(prodNo) OrElse (p.prod_no & "").ToLower().Contains((prodNo & "").ToLower())) _
                                   AndAlso (pkey_root = Guid.Empty OrElse (p.pkey_root.HasValue AndAlso p.pkey_root = pkey_root)) _
                                   ).ToList

        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            UltraDataSource1.Rows(i).Tag = qry(i)
            Dim dr = UltraGrid1.Rows(i)
            With dr
                .Tag = qry(i)
                .Cells("prod_no").Value = qry(i).prod_no
                .Cells("prod_name").Value = qry(i).prod_name
                .Cells("prod_spec").Value = qry(i).prod_spec
                .Cells("prod_unit").Value = qry(i).prod_unit
                .Cells("prod_cat").Value = qry(i).prod_cat
                If qry(i).pkey_cat.HasValue Then
                    .Cells("pkey_cat").Value = qry(i).pkey_cat
                End If
                .Cells("root_cat").Value = qry(i).item_name
                .Cells("sub_cat").Value = qry(i).prod_sub_cat
                .Cells("qty").Value = qry(i).qty
                If Not qry(i).qty_claim.HasValue Then
                    qry(i).qty_claim = 0
                End If
                .Cells("qty_claim").Value = qry(i).qty_claim
                .Expanded = False
                .Update()
            End With

        Next
    End Sub

    Private Sub cbxCat_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCat.ValueChanged
        LoadData()
    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

    Private Sub txtProdName_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProdName.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnFind.PerformClick()
        End If
    End Sub

    Private Sub txtProdSpec_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            btnFind.PerformClick()
        End If
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty_add", "qty_remove", "qty_shared"
                If e.Cell.Value <= 0 Then
                    e.Cell.Activation = Activation.Disabled
                Else
                    e.Cell.Activation = Activation.ActivateOnly
                End If
        End Select

    End Sub

    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.ClickCellButton
        Dim prod_no As String = e.Cell.Row.GetCellValue("prod_no")
        Select Case e.Cell.Column.Key
            Case "qty_add"
                Dim frm As New frmReceivingDetail
                frm.grow = e.Cell.Row
                frm.ShowDialog(Me)
            Case "qty_remove"
                Dim frm As New frmClaimDetail
                frm.grow = e.Cell.Row
                frm.ShowDialog(Me)
            Case "qty_shared"
                Dim frm As New frmSharedDetail
                frm.grow = e.Cell.Row
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    e.Cell.Row.Cells("qty_shared").Value = frm.newQty
                End If
                frm.Dispose()
            Case "btnClaim"
                Dim frm As New frmClaimBox
                frm.PriceMode = PriceMode
                frm.FormMode = frmClaimBox.enuFormMode.StockSearch
                frm.gRow = e.Cell.Row
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    orderObj = frm.orderObj
                    DialogResult = Windows.Forms.DialogResult.OK
                End If
                frm.Dispose()
        End Select
    End Sub

    Private Sub UltraCalcManager1_CalculationsCompleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles UltraCalcManager1.CalculationsCompleted
        For Each item As UltraGridRow In UltraGrid1.Rows
            'If item.GetCellValue("in_stock") <= 0 Then
            '    item.Cells("btnClaim").Activation = Activation.Disabled
            'Else
            '    item.Cells("btnClaim").Activation = Activation.AllowEdit
            'End If

            'If item.GetCellValue("qty_add") <= 0 Then
            '    item.Cells("qty_add").Activation = Activation.Disabled
            'Else
            '    item.Cells("qty_add").Activation = Activation.AllowEdit
            'End If
            'If item.GetCellValue("qty_remove") <= 0 Then
            '    item.Cells("qty_remove").Activation = Activation.Disabled
            'Else
            '    item.Cells("qty_remove").Activation = Activation.AllowEdit
            'End If
            'If item.GetCellValue("qty_shared") <= 0 Then
            '    item.Cells("qty_shared").Activation = Activation.Disabled
            'Else
            '    item.Cells("qty_shared").Activation = Activation.AllowEdit
            'End If
        Next
    End Sub


    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub cbxRootCat_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxRootCat.SelectionChangeCommitted
        LoadData()
    End Sub

    Private Sub txtYear_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYear.Leave
        Dim intYr As Integer = txtYear.Value
        Dim intMn As Integer = cbxMonth.Value
        invObj = InvFactory.GetProdSaleStat(intYr, intMn)
        LoadData()
    End Sub

    Private Sub cbxMonth_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxMonth.SelectionChangeCommitted
        Dim intYr As Integer = txtYear.Value
        Dim intMn As Integer = cbxMonth.Value
        invObj = InvFactory.GetProdSaleStat(intYr, intMn)
        LoadData()
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowExpanded
        Dim intYr As Integer = txtYear.Value
        Dim intMn As Integer = cbxMonth.Value
        Dim prod_no As String = e.Row.Cells("prod_no").Value
        Dim qry = OrderFactory.GetOrderItemsByOrd020(intYr, intMn, prod_no).OrderBy(Function(p) p.order_date).ToList()
        UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord020_items").SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim dr = e.Row.ChildBands("ord020_items").Rows(i)
            dr.Tag = qry(i)
            dr.Cells("pkey").Value = qry(i).pkey
            dr.Cells("order_num").Value = qry(i).orderP_num
            dr.Cells("qty").Value = qry(i).qty
            dr.Cells("unit_price").Value = qry(i).unit_price
            dr.Cells("price_type").Value = qry(i).price_type
            Select Case qry(i).sale_type
                Case "S"
                    dr.Cells("sale_type").Value = "銷售"
                Case "P"
                    dr.Cells("sale_type").Value = "公關"
                Case "F"
                    dr.Cells("sale_type").Value = "贈送"
                Case "E"
                    dr.Cells("sale_type").Value = "自費"
                Case Else
                    dr.Cells("sale_type").Value = ""
            End Select

            dr.Cells("cust_name").Value = qry(i).cust_name
            dr.Cells("order_date").Value = qry(i).order_date
            dr.Update()
        Next

    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles UltraGrid1.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "main"
                e.Row.Expanded = Not e.Row.Expanded
        End Select
    End Sub
End Class