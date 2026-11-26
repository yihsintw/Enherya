Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frmOrdClaimOperation
    Const app_code As String = "InvClaim"

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                OrderInfo = Nothing
                Me.Close()
        End Select
    End Sub

    Private Sub frmOrdClaimOperation_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        bwClaim = Nothing
        bwLoad = Nothing
        bwLoadInvOrdClaim = Nothing
    End Sub

    Private Sub frmInvAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        '取得分類清單
        Dim qryCat = SupFactory.GetProdRootCategory

        Dim lookupObj As New List(Of LookupString)
        For Each item In qryCat
            lookupObj.Add(New LookupString() With {.code = item.pkey_root, .descr = item.item_name})
        Next
        lookupObj.Insert(0, New LookupString() With {.descr = "全部", .code = Guid.Empty})
        txtClaimUser.Text = CurrentUser.instance.LoginInfo.emp_name
        txtClaimUser.Tag = CurrentUser.instance.LoginInfo.emp_id

        If Not String.IsNullOrEmpty(txtOrderNum.Text) Then
            btnFind.PerformClick()
        End If
    End Sub


    Private _invObj As List(Of sp_get_inv_retrievingResult)
    Public Property invObj() As List(Of sp_get_inv_retrievingResult)
        Get
            Return _invObj
        End Get
        Set(ByVal value As List(Of sp_get_inv_retrievingResult))
            _invObj = value
        End Set
    End Property

    Sub LoadData()
        Dim OrderNum As String = txtOrderNum.Text
        If String.IsNullOrEmpty(OrderNum) Then
            MessageBox.Show("訂單編號必須輸入", "系統提示", MessageBoxButtons.OK)
            txtOrderNum.Focus()
            Exit Sub
        End If
        ProdSelected = Nothing
        btnAddQty.Enabled = False
        OrderInfo.LoadOrderInfo(OrderNum)
    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "qty_add", "qty_remove", "qty_shared"
                If e.Cell.Value <= 0 Then
                    e.Cell.Activation = Activation.Disabled
                Else
                    e.Cell.Activation = Activation.ActivateOnly
                End If
        End Select

    End Sub

    Private Sub UltraCalcManager1_CalculationsCompleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles UltraCalcManager1.CalculationsCompleted
        'For Each item As UltraGridRow In UltraGrid1.Rows
        '    If item.GetCellValue("in_stock") <= 0 Then
        '        item.Cells("btnClaim").Activation = Activation.Disabled
        '    Else
        '        item.Cells("btnClaim").Activation = Activation.AllowEdit
        '    End If
        '    If item.GetCellValue("qty_add") <= 0 Then
        '        item.Cells("qty_add").Activation = Activation.Disabled
        '    Else
        '        item.Cells("qty_add").Activation = Activation.AllowEdit
        '    End If
        '    If item.GetCellValue("qty_remove") <= 0 Then
        '        item.Cells("qty_remove").Activation = Activation.Disabled
        '    Else
        '        item.Cells("qty_remove").Activation = Activation.AllowEdit
        '    End If
        '    If item.GetCellValue("qty_shared") <= 0 Then
        '        item.Cells("qty_shared").Activation = Activation.Disabled
        '    Else
        '        item.Cells("qty_shared").Activation = Activation.AllowEdit
        '    End If
        'Next
    End Sub


    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        invObj = InvFactory.GetInvRetrieving
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadDataBackToMain()
                    End Sub)
    End Sub

    Sub LoadDataBackToMain()

    End Sub

    Sub ClearProdInfo()
        txtProdNo.Text = String.Empty
        txtProdName.Text = String.Empty
        txtProdSpec.Text = String.Empty
        txtProdUnit.Text = String.Empty
        txtSalePrice.Text = String.Empty
        txtSharedPayment.Text = String.Empty
        txtQtyStock.Text = String.Empty
        txtQty.Text = String.Empty
        txtQtyAcceptable.Text = String.Empty
        txtQtyClaimed.Text = String.Empty
        txtQtyBlance.Text = String.Empty
        txtClaimUser.Text = CurrentUser.instance.LoginInfo.emp_name
        txtQtyClaim.Text = 1
    End Sub
    Private Sub OrderInfo_LoadOrderInfoCompleted(sender As Object, rs As ReturnStatus) Handles OrderInfo.LoadOrderInfoCompleted
        If rs.IsSuccess = False Then
            ClearProdInfo()
            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If
        txtOrderNum.Text = OrderInfo.OrderNum
        If OrderInfo.grdProdList.Rows.Count = 0 Then
            btnAddQty.Text = "無貨可領"
            btnAddQty.Enabled = False
        End If
    End Sub

    Private Sub txtOrderNum_KeyDown(sender As Object, e As KeyEventArgs) Handles txtOrderNum.KeyDown
        If e.KeyCode = Keys.Enter Then
            LoadData()
        End If
    End Sub

    Private Sub OrderInfo_OnGridProdItems_AfterSelectChange(sender As Object, SelectedRow As UltraGridRow) Handles OrderInfo.OnGridProdItems_AfterSelectChange
        btnAddQty.Enabled = False
        If SelectedRow IsNot Nothing Then
            Dim gr = SelectedRow
            Dim prodItem As ord020_item = gr.Tag
            ProdSelected = prodItem

            If prodItem.qty_stock > 0 Then
                If prodItem.qty_balance > 0 Then
                    btnAddQty.Text = "領貨"
                    btnAddQty.Enabled = True
                Else
                    btnAddQty.Text = "無貨可領"
                    btnAddQty.Enabled = False
                    'Factory.ShowBalloonTip(String.Format("[{0}] 剩餘可領數量必須大於 0", prodItem.prod_name))
                End If
            Else
                btnAddQty.Text = "無貨可領"
                btnAddQty.Enabled = False
                Factory.ShowBalloonTip(String.Format("目前無 [{0}] 庫存數量", prodItem.prod_name))
            End If

            If orderHeader.is_closed = True Then
                btnAddQty.Enabled = False
                btnAddQty.Text = "訂單已結案"
                Factory.ShowBalloonTip("訂單已結案" & vbCrLf & "不允許再領貨")
            End If

            'prodItem = OrderInfo.GetSelectedProdItem
            With prodItem
                txtProdNo.Text = prodItem.prod_no
                txtProdName.Text = .prod_name
                txtProdSpec.Text = .prod_spec
                txtProdUnit.Text = .prod_unit
                If Not .sale_price.HasValue Then
                    .sale_price = 0
                End If
                txtSalePrice.Text = .sale_price
                If Not .shared_payment.HasValue Then
                    .shared_payment = 0
                End If
                txtSharedPayment.Text = .shared_payment
                txtQtyStock.Text = .qty_stock
                If Not .qty.HasValue Then
                    .qty = 0
                End If
                txtQty.Text = .qty
                txtQtyAcceptable.Text = .qty_acceptable
                txtQtyClaimed.Text = .qty_claimed
                txtQtyBlance.Text = .qty_balance
                txtClaimUser.Text = CurrentUser.instance.LoginInfo.emp_name
                txtQtyClaim.Text = 1
                If .qty_stock >= .qty_balance Then
                    txtQtyClaim.Text = .qty_balance
                Else
                    txtQtyClaim.Text = .qty_stock
                End If
            End With

            Dim order_num = prodItem.orderP_num
            Dim pkey_orditem = prodItem.pkey
            Dim prod_no = prodItem.prod_no
            LoadInvOrdClaimList(order_num, pkey_orditem, prod_no)
        End If

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        OrderInfo.DisplayType = ucOrderInfo.enuDisplayType.ClaimDisplay
    End Sub

    Public Sub New(order_num As String)
        Me.New()
        Me.txtOrderNum.Text = order_num
    End Sub

    Private _ProdSelected As ord020_item
    Public Property ProdSelected() As ord020_item
        Get
            Return _ProdSelected
        End Get
        Set(ByVal value As ord020_item)
            _ProdSelected = value
        End Set
    End Property

    Private Sub grdInvList_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdInvList.AfterRowsDeleted
        OrderInfo.ReloadGridItems()
    End Sub

    Private Sub grdInvList_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdInvList.BeforeRowsDeleted
        Dim OrderClaim As Inv010 = e.Rows(0).Tag
        Dim pkey = OrderClaim.pkey
        Dim prod_no = OrderClaim.prod_no
        If MessageBox.Show(String.Format("確定刪除此筆領貨記錄 [{0}]?", prod_no), "領貨記錄刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
            Exit Sub
        End If

        Dim rs = InvFactory.DeleteInv010ForOrderClaimItem(pkey)
        If rs.IsSuccess Then
            InvFactory.ReturnExpiredItem(OrderClaim.prod_no, OrderClaim.qty, "訂單領貨移除:" & OrderClaim.order_num)
            Factory.ShowBalloonTip("刪除領記錄成功")
        Else
            Factory.ShowBalloonTip(rs.message, "刪除領記錄失敗")
            e.Cancel = True
        End If
    End Sub

    Private Sub grdInvList_Paint(sender As Object, e As PaintEventArgs) Handles grdInvList.Paint
        If grdInvList.ActiveRow IsNot Nothing Then
            btnRemoveQty.Enabled = True
        Else
            btnRemoveQty.Enabled = False
        End If
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnAddQty_Click(sender As Object, e As EventArgs) Handles btnAddQty.Click
        Dim intQtyClaim As Integer
        If Not Integer.TryParse(txtQtyClaim.Text, intQtyClaim) Then
            MessageBox.Show("必須是數值", "系統提示", MessageBoxButtons.OK)
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If
        If intQtyClaim <= 0 Then
            MessageBox.Show("領貨數量必須大於 0", "系統提示", MessageBoxButtons.OK)
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If

        Dim intBalance As Integer = ProdSelected.qty_balance
        If intQtyClaim > intBalance Then
            MessageBox.Show(String.Format("領貨數量 [{0}] 不得超過剩餘可領收量 [{1}]", intQtyClaim, intBalance), "系統提示", MessageBoxButtons.OK)
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If
        
        With ProdSelected
            If Not bwClaim.IsBusy Then
                Dim ClaimItem As New inv_orderclaim
                ClaimItem.order_num = orderHeader.order_num
                ClaimItem.cust_name = orderHeader.cust_name
                ClaimItem.pkey_orditem = .pkey
                ClaimItem.prod_no = .prod_no
                ClaimItem.prod_name = .prod_name
                ClaimItem.prod_spec = .prod_spec
                ClaimItem.prod_unit = .prod_unit
                ClaimItem.qty_sale = .qty
                ClaimItem.qty_claim = intQtyClaim
                ClaimItem.create_name = orderHeader.create_name
                ClaimItem.create_date = DateTime.Now
                ClaimItem.claim_id = txtClaimUser.Tag
                ClaimItem.claim_name = txtClaimUser.Text

                pb.ShowLoadingBar("領貨處理中...")
                bwClaim.RunWorkerAsync(ClaimItem)
            End If
        End With
        
    End Sub
    
    Sub LoadInvOrdClaimList(order_num As String, pkey_OrdItem As Guid, prod_no As String)
        If bwLoadInvOrdClaim IsNot Nothing Then
            If InvokeRequired Then
                BeginInvoke(Sub()

                                If Not bwLoadInvOrdClaim.IsBusy Then
                                    Dim dic As New Dictionary(Of String, Object)
                                    dic.Add("order_num", order_num)
                                    dic.Add("pkey_orditem", pkey_OrdItem)
                                    dic.Add("prod_no", prod_no)
                                    bwLoadInvOrdClaim.RunWorkerAsync(dic)
                                End If

                            End Sub)
            Else
                If Not bwLoadInvOrdClaim.IsBusy Then
                    Dim dic As New Dictionary(Of String, Object)
                    dic.Add("order_num", order_num)
                    dic.Add("pkey_orditem", pkey_OrdItem)
                    dic.Add("prod_no", prod_no)
                    bwLoadInvOrdClaim.RunWorkerAsync(dic)
                End If

            End If

        End If
    End Sub

    Private Sub bwLoadInvOrdClaim_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadInvOrdClaim.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim order_num = dic("order_num")
        Dim pkey_orditem As Guid = dic("pkey_orditem")
        Dim prod_no = dic("prod_no")
        e.Result = InvFactory.GetInvOrdClaimItems(order_num, pkey_orditem, prod_no)
    End Sub

    Private Sub bwLoadInvOrdClaim_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadInvOrdClaim.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadOrdClaimBackToMain(e.Result)
                    End Sub)
    End Sub

    Sub LoadOrdClaimBackToMain(lst As List(Of Inv010))
        dsInvList.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr As UltraGridRow = grdInvList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)
            gr.Cells("ClaimNo").Value = lst(i).claim_no
            gr.Cells("Claimuser").Value = lst(i).create_name
            gr.Cells("ClaimDate").Value = lst(i).create_date.ToString("yyyy/MM/dd HH:mm:ss")
            gr.Cells("CalimQty").Value = lst(i).qty

            gr.Update()
        Next
    End Sub

    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim emp = frm.returnEMP
            txtClaimUser.Text = emp.emp_name
            txtClaimUser.Tag = emp.emp_id
        End If
    End Sub

    Private Sub btnRemoveQty_Click(sender As Object, e As EventArgs) Handles btnRemoveQty.Click
        If grdInvList.ActiveRow IsNot Nothing Then
            Dim dc As Inv010 = grdInvList.ActiveRow.Tag
            If dc.create_date.ToString("yyyyMM") <> DateTime.Today.ToString("yyyyMM") Then
                
                ShowMessageBox("非當月的領貨不允許刪除", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If
            grdInvList.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub bwClaim_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwClaim.DoWork
        Dim ClaimItem = e.Argument
        e.Result = InvFactory.AddInvOrderClaim(ClaimItem, "訂單領貨:" & ClaimItem.order_num)
        
    End Sub

    Private Sub bwClaim_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwClaim.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            OrderInfo.ReloadGridItems()
                            'LoadInvOrdClaimList(ClaimItem.pkey_orditem)
                            Factory.ShowBalloonTip("領貨新增成功")
                        Else
                            Factory.ShowBalloonTip(rs.message, "領貨新增錯誤")
                        End If
                    End Sub)
    End Sub
End Class