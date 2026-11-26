Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports System.ComponentModel

Public Class FrmCreate委託手術訂單B

    Public Property Sheet As OrderTransferSheet

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        SearchOrders()
    End Sub

    Private _goToNextForm As String = Nothing
    Public Property GoToNextForm() As String
        Get
            Return _goToNextForm
        End Get
        Set(ByVal value As String)
            _goToNextForm = value
        End Set
    End Property

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        txtOrderNumA.Text = Sheet.OrderNum
        txtCustNameA.Text = Sheet.CustName
        txtCustNameA.Tag = Sheet.CustId


        txtOrderCeateUserName.Text = CurrentUser.instance.LoginInfo.emp_name
        txtOrderCeateUserName.Tag = CurrentUser.instance.LoginInfo.emp_id
    End Sub

    Sub LoadOrderStatus()

    End Sub

    Dim date_type As String = ""
    Dim dateFrom As Date = Nothing
    Dim dateEnd As Date = Nothing
    Dim pb As New frmLoadingData
    Dim searchOrderNum As String = ""
    Dim searchCustID As String = ""
    Dim searchCustName As String = ""
    Dim searchYr As Integer? = Nothing
    Dim searchMon As Integer? = Nothing
    Dim searchDateFrom As Date? = Nothing
    Dim searchDateEnd As Date? = Nothing
    Dim searchOrderDate As Boolean = False
    Dim OrderNum As String = ""
    Public Sub SearchOrders()
        OrderNum = txtOrderNumA.Text
        If String.IsNullOrEmpty(OrderNum) Then
            MessageBox.Show("需提供訂單號碼", "", MessageBoxButtons.OK)
            txtOrderNumA.Focus()
            Exit Sub
        End If

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        SearchOrders()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim orderno As String = dr.Cells("order_num").Value

        Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        dsAudit.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_items").Rows(i)
                .Tag = crows(i)
                .Cells("heal_detail_no").Value = crows(i).heal_detail_no
                .Cells("master_name").Value = crows(i).master_name
                .Cells("item_name").Value = crows(i).item_name
                .Cells("detail_name").Value = crows(i).detail_name
                .Cells("sale_method").Value = crows(i).sale_method
                .Cells("qty").Value = crows(i).qty
                .Cells("sale_count").Value = crows(i).sale_count
                .Cells("sale_price").Value = crows(i).sale_price
                .Cells("discount").Value = crows(i).discount
                .Cells("additional_items").Value = crows(i).additional_items
                .Update()
            End With
        Next

        dsAudit.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_balance").Rows(i)
                .Tag = crows(i)
                .Cells("pkey").Value = crows(i).pkey
                .Cells("ord_pkey").Value = crows(i).ord_pkey
                .Cells("heal_detail_no").Value = crows(i).heal_detail_no
                .Cells("master_name").Value = crows(i).master_name
                .Cells("item_name").Value = crows(i).item_name
                .Cells("detail_name").Value = crows(i).detail_name
                .Cells("sale_count").Value = crows(i).sale_count

                .Cells("laser_count").Value = crows(i).laser_count
                .Cells("niddle_count").Value = crows(i).niddle_count
                .Cells("nursing_count").Value = crows(i).nursing_count

                .Cells("operate_count").Value = crows(i).operate_count
                .Cells("micro_count").Value = crows(i).micro_count

                .Update()
            End With
        Next

        Dim qryProdItems = BeautyBase.OrderFactory.GetProdOrderItems(orderno)
        dsAudit.Rows(dr.Index).GetChildRows("ord020_items").SetCount(qryProdItems.Count)
        For i As Integer = 0 To qryProdItems.Count - 1
            Dim drC = dr.ChildBands("ord020_items").Rows(i)
            drC.Tag = qryProdItems(i)
            With qryProdItems(i)
                drC.Cells("pkey").Value = .pkey
                drC.Cells("orderP_num").Value = .orderP_num
                drC.Cells("prod_name").Value = .prod_name
                drC.Cells("prod_no").Value = .prod_no
                drC.Cells("prod_spec").Value = .prod_spec
                drC.Cells("prod_unit").Value = .prod_unit
                drC.Cells("qty").Value = .qty
                drC.Cells("unit_price").Value = .unit_price
                'drC.Cells("pkey_claimed").Value = item.pkey_claimed

                drC.Update()
            End With
        Next

        Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        dsAudit.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        For i As Integer = 0 To qryPayments.Count - 1
            With dr.ChildBands("ord010_payment").Rows(i)
                .Tag = qryPayments(i)
                .Cells("pkey").Value = qryPayments(i).pkey
                .Cells("payment_descr").Value = qryPayments(i).payment_descr
                .Cells("payment_type").Value = qryPayments(i).payment_type
                .Cells("order_num").Value = qryPayments(i).order_num
                .Cells("create_name").Value = qryPayments(i).create_name.ToString("yyyy年MM月dd日")
                .Cells("create_date").Value = qryPayments(i).create_date
                .Cells("create_id").Value = qryPayments(i).create_id
                .Cells("amount").Value = qryPayments(i).amount
                .Cells("bank_name").Value = qryPayments(i).bank_name
                .Update()
            End With
        Next
    End Sub

    Private Sub grdResult_AfterRowExpanded(sender As Object, e As RowEventArgs)

    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)

    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)
        Dim gr = e.Row
        Dim ordObj As ord010 = gr.Tag
        Dim order_num As String = ordObj.order_num
        pb.ShowLoadingBar()
        bwUpdate.RunWorkerAsync(gr)

        'LoadChildBands(e.Row)
        'Dim pkey As Guid = e.Row.Cells("pkey").Value
        'Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        'For i As Integer = 0 To crows.Count - 1
        '    e.Row.ChildBands(0).Rows(i).Cells("heal_detail_no").Value = crows(i).heal_detail_no
        '    e.Row.ChildBands(0).Rows(i).Cells("master_name").Value = crows(i).master_name
        '    e.Row.ChildBands(0).Rows(i).Cells("item_name").Value = crows(i).item_name
        '    e.Row.ChildBands(0).Rows(i).Cells("detail_name").Value = crows(i).detail_name
        '    e.Row.ChildBands(0).Rows(i).Cells("sale_method").Value = crows(i).sale_method
        '    e.Row.ChildBands(0).Rows(i).Cells("qty").Value = crows(i).qty
        '    e.Row.ChildBands(0).Rows(i).Cells("sale_count").Value = crows(i).sale_count
        '    e.Row.ChildBands(0).Rows(i).Cells("sale_price").Value = crows(i).sale_price
        '    e.Row.ChildBands(0).Rows(i).Cells("discount").Value = crows(i).discount
        '    e.Row.ChildBands(0).Rows(i).Cells("additional_items").Value = crows(i).additional_items
        'Next

        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        'For i As Integer = 0 To crows.Count - 1
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("pkey").Value = crows(i).pkey
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("ord_pkey").Value = crows(i).ord_pkey
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("heal_detail_no").Value = crows(i).heal_detail_no
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("master_name").Value = crows(i).master_name
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("item_name").Value = crows(i).item_name
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("detail_name").Value = crows(i).detail_name
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("sale_count").Value = crows(i).sale_count

        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("laser_count").Value = crows(i).laser_count
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("niddle_count").Value = crows(i).niddle_count
        '    e.Row.ChildBands("ord010_balance").Rows(i).Cells("nursing_count").Value = crows(i).nursing_count
        'Next

        'Dim orderno As String = e.Row.Cells("order_num").Value
        'Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        'UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        'For i As Integer = 0 To qryPayments.Count - 1
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("pkey").Value = qryPayments(i).pkey
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("payment_descr").Value = qryPayments(i).payment_descr
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("payment_type").Value = qryPayments(i).payment_type
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("order_num").Value = qryPayments(i).order_num
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("create_name").Value = qryPayments(i).create_name
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("create_date").Value = qryPayments(i).create_date
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("create_id").Value = qryPayments(i).create_id
        '    e.Row.ChildBands("ord010_payment").Rows(i).Cells("amount").Value = qryPayments(i).amount
        'Next
    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        If e.Row.Band.ParentBand Is Nothing Then
            Dim frm As New Frm訂單審核明細 ' FrmOrderConfirmSheet
            frm.ordHeader = e.Row.Tag
            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

            End If
        Else
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnStatus"
                    Dim oldValue As Boolean = e.Cell.Row.Cells("is_approved").Value
                    Dim newValue As Boolean = Not oldValue


            End Select
        ElseIf e.Cell.Row.Band.ParentBand IsNot Nothing Then
            Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
            Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
            Dim order_num As String = ""
            If e.Cell.Row.ParentRow IsNot Nothing Then
                order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
            End If

            Select Case e.Cell.Column.Key
                Case "laser_count"
                    Dim frm As New frmTherapyLaser
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("laser")
                Case "niddle_count"
                    Dim frm As New frmTherapyNiddle
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("niddle")
                Case "nursing_count"
                    Dim frm As New frmTherapyNursing
                    frm.pkey = pkey
                    frm.order_num = order_num
                    frm.heal_detail_no = heal_detail_no
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                    Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                    e.Cell.Value = dic("nursing")
            End Select
        End If

    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)
        If e.Row.ParentRow Is Nothing Then
            If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
            Else
                e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
            End If
        End If
    End Sub


    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Dim OrderList As New List(Of ord010)
    Dim OrderSheet As ord010
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        OrderSheet = OrderFactory.GetOrderByOrderNum(OrderNum)
        If OrderSheet IsNot Nothing Then
            Dim orderPkey = OrderSheet.pkey
            OrderItems = OrderFactory.GetOrderItemsByOrderPkey(orderPkey)
            ProdItems = OrderFactory.GetProdOrderItems(OrderNum)
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = True
                                          If OrderSheet Is Nothing Then
                                              UltraToolbarsManager1.Tools("新增委託訂單").SharedProps.Enabled = False
                                              MessageBox.Show("訂單號碼不存在!!")
                                              txtOrderNumA.Focus()
                                              txtOrderNumA.SelectAll()
                                              Exit Sub
                                          End If
                                      End Sub))
    End Sub
    Public Property NewOrderTransferSheet As OrderTransferSheet = Nothing

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Dim orderNumA As String = Sheet.OrderNum
        Dim fromTransfererId As Integer = Sheet.FromTransfererId
        rs = OrderTransferFactory.Instance.CreateTransferOrder(Sheet, OrderBCustId, OrderBCustName, OrderBCreateUserId, OrderBCreateUserName)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()

                                          If e.Error Is Nothing Then
                                              Dim rs As ReturnStatus = e.Result
                                              If rs.IsSuccess Then
                                                  Me.DialogResult = DialogResult.OK
                                              Else
                                                  MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                                              End If

                                          Else
                                              MessageBox.Show(e.Error.Message, "系統錯誤", MessageBoxButtons.OK)
                                          End If

                                      End Sub))
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub chkOrderDate_Click(sender As Object, e As EventArgs)

    End Sub

    Dim OrderBCustId As String = ""
    Dim OrderBCustName As String = ""
    Dim OrderBCreateUserId As String = ""
    Dim OrderBCreateUserName As String = ""

    Private Sub UltraToolbarsManager1_ToolClick_1(sender As Object, e As ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉", "取消"
                DialogResult = DialogResult.Cancel
                Me.Close()
            Case "新增委託訂單"
                If Not ValidateCheckBeforeAdd() Then
                    Exit Sub
                End If
                If MessageBox.Show("確定接受委託單?", "系統提示", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                    If Not bwUpdate.IsBusy Then
                        OrderBCustId = txtCustIdB.Text
                        OrderBCustName = txtCustNameB.Text
                        OrderBCreateUserId = txtOrderCeateUserName.Tag
                        OrderBCreateUserName = txtOrderCeateUserName.Text

                        pb.ShowLoadingBar()
                        bwUpdate.RunWorkerAsync()
                    End If
                End If
        End Select
    End Sub

    Function ValidateCheckBeforeAdd() As Boolean
        Dim retVal As Boolean = True
        Dim controlName As String = ""
        Try
            If txtCustIdB.Tag Is Nothing Then
                Throw New Exception("訂單客戶必須指定")
            ElseIf txtOrderCeateUserName.Tag Is Nothing Then
                Throw New Exception("訂單處理人員必須指定")
            End If
            retVal = True
        Catch ex As Exception
            MessageBox.Show(ex.Message, "警告", MessageBoxButtons.OK)
            Select Case controlName
                Case "txtCustIdB"
                    txtCustIdB.Focus()
            End Select
            retVal = False
        End Try

        Return retVal
    End Function

    Dim TransferStores As New List(Of LookupString)
    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        TransferStores = LookupFactory.GetTransferredStores
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim companyID = SysInfo.CompanyInfo.store_id
                        Dim selItem As LookupString = Nothing
                        If companyID.HasValue Then
                            Select Case companyID.Value
                                Case 1
                                    selItem = TransferStores.FirstOrDefault(Function(p) p.descr.Contains("台北"))
                                Case 2
                                    selItem = TransferStores.FirstOrDefault(Function(p) p.descr.Contains("高雄"))
                                Case 3
                                    selItem = TransferStores.FirstOrDefault(Function(p) p.descr.Contains("台南"))
                            End Select
                        End If
                        If selItem IsNot Nothing Then
                            TransferStores.Remove(selItem)
                        End If

                    End Sub)
    End Sub

    Private Sub FrmAdd委託手術訂單_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Dim hasTreatmentItem As Boolean = False
    Sub LoadHealItems()
        dsHealItems.Rows.Clear()
        Dim lst = OrderItems.Where(Function(p) Not p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        Dim eventlst = OrderItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        Dim eventlst_p = ProdItems.Where(Function(p) p.parent_pkey.HasValue AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(p) p.parent_pkey).ToList()
        dsHealItems.Rows.SetCount(lst.Count)

        hasTreatmentItem = False
    End Sub

    Private Sub FrmAdd委託手術訂單_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        OrderItems = Nothing
        bwInitLoad = Nothing
        bwLoad = Nothing
        bwUpdate = Nothing
    End Sub

    Private Sub grdItems_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Dim dc As ord010_item = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "TransferOut"
                dc.TransferOut = e.Cell.Value
        End Select
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim frm As New Selectors.frmSimpleCustomerList
        If frm.ShowDialog() = DialogResult.OK Then
            txtCustNameB.Value = frm.ReturnRow.cust_name
            txtCustIdB.Text = frm.ReturnRow.cust_id
            txtCustIdB.Tag = frm.ReturnRow
        End If
    End Sub

    Private Sub UltraButton2_Click(sender As Object, e As EventArgs) Handles UltraButton2.Click
        Dim frm As New frmCustProfile
        If frm.ShowDialog() = DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                txtCustNameB.Value = frm.returnCustomer.cust_name
                txtCustIdB.Text = frm.returnCustomer.cust_id
                txtCustIdB.Tag = frm.returnCustomer
            End If
        End If
    End Sub

    Private Sub UltraButton3_Click(sender As Object, e As EventArgs) Handles UltraButton3.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition
        If frm.ShowDialog() = DialogResult.OK Then

            Dim empObj = frm.returnRows(0)
            txtOrderCeateUserName.Text = empObj.emp_name
            txtOrderCeateUserName.Tag = empObj.emp_id
        Else
            txtOrderCeateUserName.Text = String.Empty
            txtOrderCeateUserName.Tag = Nothing
        End If
    End Sub
End Class