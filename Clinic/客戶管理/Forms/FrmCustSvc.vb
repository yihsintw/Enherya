Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports System.ComponentModel

Public Class FrmCustSvc
    Dim SearchItemType As String = "H"
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "列印"
                Select Case tabCtrl.ActiveTab.Text
                    Case "生日祝賀"
                        If Not Emp.Permission("CUSTBIPRT", Emp.enuPermissionType.enable_access) Then
                            MessageBox.Show("你無此列印的權限", "系統警告", MessageBoxButtons.OK)
                            Exit Sub
                        End If
                        Dim frm As New frm客戶管理列印(frm客戶管理列印.enuReportType.生日祝賀, BirthMonth)

                        frm.Show()
                    Case "新產品推廣"
                        Select Case SearchItemType
                            Case "H"
                                LoadReportTable010()
                            Case "P"
                                LoadReportTable020()
                        End Select

                        Dim frm As New frm客戶管理列印(frm客戶管理列印.enuReportType.新產品推廣)
                        frm.Show()
                    Case "肖像權資訊"
                        Dim printItems As New List(Of customer)
                        For Each item In grdPortrait.Rows
                            printItems.Add(item.Tag)
                        Next
                        ReportFactory.客戶資訊.dt肖像權客戶 = PortraitContractCustomerList
                        ReportFactory.客戶資訊.dt肖像權客戶H = printItems
                        Dim frm As New frm客戶管理列印(frm客戶管理列印.enuReportType.肖像權客戶)
                        frm.Show()
                End Select
            Case "mnuExit"
                Me.Close()
            Case "mnuConsult"
                'If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                '    Exit Sub
                'End If

                'If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                '    Dim frm As New FrmCustomerConsult
                '    frm.cust_id = cust_id
                '    frm.ShowDialog(Me)
                'End If
            Case "mnuModifyOrder"
                If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify) Then
                    Factory.ModifyDeny()
                    Exit Sub
                End If

                If grdTrack.ActiveRow IsNot Nothing AndAlso grdTrack.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord_no As String = grdTrack.ActiveRow.Cells("order_num").Value
                    Dim frm As New frmOrderSheet()
                    AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(ord_no)
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        SearchOrders()
                    End If
                End If
            Case "mnuTreatLog"
                '療程記錄表
                If Not Emp.Permission("CureHist", Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                If grdTrack.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim dr = grdTrack.ActiveRow
                    Dim heal_detail_no As String = dr.Cells("heal_detail_no").Value
                    Dim logType As String = Treatment.instance.GetLogType(heal_detail_no)
                    Select Case logType
                        Case "L"
                            Dim frm As New frmTherapyLaser
                            frm.pkey = dr.Cells("pkey").Value
                            frm.order_num = dr.Cells("order_num").Value
                            frm.heal_detail_no = dr.Cells("heal_detail_no").Value
                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                            End If
                        Case "N"
                            Dim frm As New frmTherapyNiddle
                            frm.pkey = dr.Cells("pkey").Value
                            frm.order_num = dr.Cells("order_num").Value
                            frm.heal_detail_no = dr.Cells("heal_detail_no").Value
                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                            End If
                        Case "M"
                            Dim frm As New frmTherapyMicroNew '(dr.Cells("pkey").Value, dr.Cells("cust_id").Value)
                            frm.pkey = dr.Cells("pkey").Value
                            frm.order_num = dr.Cells("order_num").Value
                            frm.heal_detail_no = dr.Cells("heal_detail_no").Value
                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                            End If
                        Case "O"
                            Dim frm As New frmTherapyOperate
                            frm.pkey = dr.Cells("pkey").Value
                            frm.order_num = dr.Cells("order_num").Value
                            frm.heal_detail_no = dr.Cells("heal_detail_no").Value
                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                            End If
                    End Select

                    'Dim ord_no As String = grdTrack.ActiveRow.Cells("order_num").Value
                    'Dim frm As New frmOrderSheet()
                    'AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                    'frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    'If frm.ShowOrderInfo(ord_no) = Windows.Forms.DialogResult.OK Then
                    '    'SearchOrders()
                    'End If
                End If
            Case "mnuPrint"
                '    If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '        Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                '        Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                '        frm.ShowDialog(My.Forms.main)
                '    End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                    Factory.AccessDeny()
                    Exit Sub
                End If
                Select Case tabCtrl.ActiveTab.Index
                    Case 0
                        If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case 1
                        If grdTrack.ActiveRow IsNot Nothing AndAlso grdTrack.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdTrack.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case 2
                        If grdOrdItem.ActiveRow IsNot Nothing AndAlso grdOrdItem.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdOrdItem.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case 3
                        If grdUnTrans.ActiveRow IsNot Nothing AndAlso grdUnTrans.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdUnTrans.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                End Select

                Select Case tabCtrl.ActiveTab.Key
                    Case "oldcall"
                        If grdOldCustRecall.ActiveRow IsNot Nothing AndAlso grdOldCustRecall.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdOldCustRecall.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case "oldsale"
                        If grdOldCustSale.ActiveRow IsNot Nothing AndAlso grdOldCustSale.ActiveRow.Band.ParentBand Is Nothing Then
                            Dim cust_id As String = grdOldCustSale.ActiveRow.Cells("cust_id").Value

                            Dim frm As New frmCustProfile(cust_id)
                            AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                            frm.Show(My.Forms.main)
                            'Me.Close()
                        End If
                    Case "newsource"
                End Select
        End Select
    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)
        Dim ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("order_num").Value = order_num).FirstOrDefault
        For x As Integer = 0 To dsBasicInfo.Rows.Count - 1
            Dim dr = dsBasicInfo.Rows(x)
            If dr.GetCellValue("pkey") = OrderHeader.pkey Then
                With OrderHeader
                    dr.SetCellValue("pkey", .pkey)
                    dr.SetCellValue("order_num", .order_num)
                    dr.SetCellValue("cust_id", .cust_id)
                    dr.SetCellValue("cust_name", .cust_name)
                    dr.SetCellValue("phone_afterservice", .phone_afterservice)
                    dr.SetCellValue("photoshot_compare", .photoshot_compare)

                    dr.SetCellValue("payable_amount", .payable_amount)
                    dr.SetCellValue("is_paidoff", .is_paidoff)
                    dr.SetCellValue("is_closed", .is_closed)
                    dr.SetCellValue("create_name", .create_name)
                    dr.SetCellValue("create_date", .create_date)
                    Dim intPayment As Integer
                    Dim intBalance As Integer
                    BeautyBase.OrderFactory.GetOrderBalance(.order_num, intPayment, intBalance)
                    dr.SetCellValue("balance", intBalance)
                End With

                dr.GetChildRows(0).SetCount(OrderItems.Count)
                Dim crows = OrderItems
                dr.GetChildRows("ord010_items").SetCount(crows.Count)
                For i As Integer = 0 To crows.Count - 1
                    With dr.GetChildRows("ord010_items")(i)
                        .SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        .SetCellValue("master_name", crows(i).master_name)
                        .SetCellValue("item_name", crows(i).item_name)
                        .SetCellValue("detail_name", crows(i).detail_name)
                        .SetCellValue("sale_method", crows(i).sale_method)
                        .SetCellValue("qty", crows(i).qty)
                        .SetCellValue("sale_count", crows(i).sale_count)
                        .SetCellValue("sale_price", crows(i).sale_price)
                        .SetCellValue("discount", crows(i).discount)
                        .SetCellValue("additional_items", crows(i).additional_items)
                    End With
                Next

                dr.GetChildRows("ord010_balance").SetCount(crows.Count)
                For i As Integer = 0 To crows.Count - 1
                    With dr.GetChildRows("ord010_balance")(i)
                        .SetCellValue("pkey", crows(i).pkey)
                        .SetCellValue("ord_pkey", crows(i).ord_pkey)
                        .SetCellValue("heal_detail_no", crows(i).heal_detail_no)
                        .SetCellValue("master_name", crows(i).master_name)
                        .SetCellValue("item_name", crows(i).item_name)
                        .SetCellValue("detail_name", crows(i).detail_name)
                        .SetCellValue("sale_count", crows(i).sale_count)

                        .SetCellValue("laser_count", crows(i).laser_count)
                        .SetCellValue("niddle_count", crows(i).niddle_count)
                        .SetCellValue("nursing_count", crows(i).nursing_count)
                    End With
                Next

                dr.GetChildRows("ord010_payment").SetCount(orderPayments.Count)
                For i As Integer = 0 To orderPayments.Count - 1
                    With dr.GetChildRows("ord010_payment")(i)
                        .SetCellValue("pkey", orderPayments(i).pkey)
                        .SetCellValue("payment_descr", orderPayments(i).payment_descr)
                        .SetCellValue("payment_type", orderPayments(i).payment_type)
                        .SetCellValue("order_num", orderPayments(i).order_num)
                        .SetCellValue("create_name", orderPayments(i).create_name)
                        .SetCellValue("create_date", orderPayments(i).create_date)
                        .SetCellValue("create_id", orderPayments(i).create_id)
                        .SetCellValue("amount", orderPayments(i).amount)
                    End With
                Next
                Exit For
            End If
        Next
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

    Private Sub FrmCustSrch_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Dim islFile As String = String.Format("Styles\{0}.isl", "IG") 'IG
        'Infragistics.Win.AppStyling.StyleManager.Load(islFile, True)

        LoadInit()
    End Sub

    Sub LoadInit()
        IsDataDirty = False
        cbxBirthdayType.SelectedIndex = 0
        cbxItemType.SelectedIndex = 0
        cbxBirthMonth.Value = DateTime.Today.Month
        'LoadCustCatList()

        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False

        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If

        LoadPortraitContractInfo()

        Dim svcPlan As New ucServicePlan With {.Dock = DockStyle.Fill}
        tabServicePlan.Controls.Clear()
        tabServicePlan.Controls.Add(svcPlan)

    End Sub

    Sub LoadCustCatList()
        'Dim lst = CustFactory.instance.GetCustCategories
        'cbxCustCat.DataSource = lst
        'lst.Insert(0, New customer_category() With {.cust_cat_name = "全部", .cat_code = "ALL"})
        'cbxCustCat.DisplayMember = "cust_cat_name"
        'cbxCustCat.ValueMember = "cat_code"
        'cbxCustCat.SelectedIndex = 0
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New Selectors.frmSelectCustomer
        'If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    cbxCustName.Text = frm.returnCustomer.cust_id
        'End If
    End Sub
    Public Sub SearchOrders(Optional ByVal cust_id As String = "")
        LoadInit()
        'If Not String.IsNullOrEmpty(cust_id) Then
        '    cbxCustName.Value = cust_id
        'Else
        '    cust_id = cbxCustName.Value
        'End If
        'Dim order_no As String = txtOrdNo.Value
        'Dim orderStatus As String = cbxOrderStatus.Value
        'Dim balanceStatus As String = cbxBalanceStatus.Value

        'Dim qry = BeautyBase.OrderFactory.SearchOrders(order_no, cust_id, orderStatus, balanceStatus)
        'UltraDataSource1.Rows.SetCount(qry.Count)
        'For i As Integer = 0 To qry.Count - 1
        '    Dim item = qry(i)
        '    Dim dr = UltraDataSource1.Rows(i)
        '    With item
        '        dr.SetCellValue("pkey", .pkey)
        '        dr.SetCellValue("order_num", .order_num)
        '        dr.SetCellValue("cust_id", .cust_id)
        '        dr.SetCellValue("cust_name", .cust_name)
        '        dr.SetCellValue("phone_afterservice", .phone_afterservice)
        '        dr.SetCellValue("photoshot_compare", .photoshot_compare)

        '        dr.SetCellValue("payable_amount", .payable_amount)
        '        dr.SetCellValue("is_paidoff", .is_paidoff)
        '        dr.SetCellValue("is_closed", .is_closed)
        '        dr.SetCellValue("create_name", .create_name)
        '        dr.SetCellValue("create_date", .create_date)
        '        Dim intBalance As Integer = BeautyBase.OrderFactory.GetOrderBalance(.order_num)
        '        dr.SetCellValue("balance", intBalance)
        '    End With

        '    LoadChildBands(grdResult.Rows(i))
        'Next
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        SearchOrders()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadChildBands(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim crows = BeautyBase.OrderFactory.GetOrderItemsByOrderPkey(pkey)
        dsBasicInfo.Rows(dr.Index).GetChildRows("ord010_items").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_items").Rows(i)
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
            End With
        Next

        dsBasicInfo.Rows(dr.Index).GetChildRows("ord010_balance").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            With dr.ChildBands("ord010_balance").Rows(i)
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
            End With
        Next

        Dim orderno As String = dr.Cells("order_num").Value
        Dim qryPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(orderno)
        dsBasicInfo.Rows(dr.Index).GetChildRows("ord010_payment").SetCount(qryPayments.Count)
        For i As Integer = 0 To qryPayments.Count - 1
            With dr.ChildBands("ord010_payment").Rows(i)
                .Cells("pkey").Value = qryPayments(i).pkey
                .Cells("payment_descr").Value = qryPayments(i).payment_descr
                .Cells("payment_type").Value = qryPayments(i).payment_type
                .Cells("order_num").Value = qryPayments(i).order_num
                .Cells("create_name").Value = qryPayments(i).create_name
                .Cells("create_date").Value = qryPayments(i).create_date
                .Cells("create_id").Value = qryPayments(i).create_id
                .Cells("amount").Value = qryPayments(i).amount
            End With
        Next
    End Sub
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)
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
        'If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        '    'If grdResult.ActiveRow.GetCellValue("is_closed") Then
        '    '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
        '    'Else
        '    '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
        '    'End If
        'Else
        '    UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
        '    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        'End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        'If e.Row.Band.ParentBand Is Nothing Then
        '    If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
        '        Factory.AccessDeny()
        '        Exit Sub
        '    End If

        '    If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
        '        Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

        '        Dim frm As New frmCustProfile(cust_id)
        '        AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
        '        frm.Show(My.Forms.main)
        '        'Me.Close()
        '    End If

        'End If
    End Sub

    Sub OnCustomerUpdateCompleted(ByVal sender As Object, ByVal rs As ReturnStatus)
        Dim cust As customer = sender
        If rs.IsSuccess Then
            If cust IsNot Nothing Then
                'Dim custID As String = cust.cust_id
                'Dim dr = grdResult.Rows.Where(Function(p) p.Cells("cust_id").Value = custID).FirstOrDefault()
                'If dr IsNot Nothing Then
                '    With dr
                '        dr.Tag = cust
                '        .Cells("cust_name").Value = cust.cust_name
                '        .Cells("cust_cat_name").Value = cust.cust_cat_name
                '        .Cells("sex").Value = cust.sex
                '        .Cells("email").Value = cust.email
                '        .Cells("address").Value = cust.address
                '        .Cells("birthday").Value = cust.birthday
                '        .Cells("phone_home").Value = cust.phone_home
                '        .Cells("phone_mobile").Value = cust.phone_mobile
                '        .Cells("phone_work").Value = cust.phone_work
                '    End With
                'End If
            End If
        End If
    End Sub

    Public Sub SwitchTab(ByVal tabIndex As Integer)
        tabCtrl.Tabs(tabIndex - 1).Selected = True

    End Sub

    Dim BirthMonth As Integer
    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton2.Click
        Dim strType As String = cbxBirthdayType.Value
        If strType = "P" Then
            BirthMonth = DateTime.Today.Month
        ElseIf strType = "S" Then
            BirthMonth = cbxBirthMonth.Value
        End If
        If Not bwBasicInfo.IsBusy Then
            pb.ShowLoadingBar()
            bwBasicInfo.RunWorkerAsync(BirthMonth)
        End If
    End Sub

    Private Sub cbxBirthdayType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxBirthdayType.SelectionChangeCommitted
        If cbxBirthdayType.Value = "S" Then
            cbxBirthMonth.Enabled = True
        Else
            cbxBirthMonth.Enabled = False
        End If
    End Sub

    Private Sub btnUntrans_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUntrans.Click
        If Not bwUntrans.IsBusy Then
            pb.ShowLoadingBar()
            bwUntrans.RunWorkerAsync()
        End If

    End Sub

    Private Sub grdResult_DoubleClickRow_1(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If CType(sender, UltraGrid).ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = CType(sender, UltraGrid).ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.ShowDialog()
                'Me.Close()
            End If

        End If
    End Sub

    Private Sub grdUnTrans_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdUnTrans.AfterSelectChange
        If grdUnTrans.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdUnTrans_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdUnTrans.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If CType(sender, UltraGrid).ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = CType(sender, UltraGrid).ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.ShowDialog()
                'Me.Close()
            End If

        End If
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton5.Click
        If txtOrdItem.Tag IsNot Nothing Then
            If txtOrdItem.Tag.GetType() Is GetType(Selectors.frmSelectTreatment) Then
                Dim frm As Selectors.frmSelectTreatment = txtOrdItem.Tag
                Dim pkey_root As Guid = Guid.Empty

                Dim master_no As String = ""
                If frm.master_no IsNot Nothing Then
                    master_no = frm.master_no.heal_no
                End If

                Dim item_no As String = ""
                If frm.item_no IsNot Nothing Then
                    item_no = frm.item_no.heal_item_no
                End If

                Dim part_no As String = ""
                If frm.part_no IsNot Nothing Then
                    part_no = frm.part_no.heal_part_no
                End If

                Dim detail_no As String = ""
                If frm.detail_no IsNot Nothing Then
                    detail_no = frm.detail_no.heal_detail_no
                End If

                If Not bwOrdItemH.IsBusy Then
                    SearchItemType = "H"
                    pb.ShowLoadingBar()
                    bwOrdItemH.RunWorkerAsync(New Object() {pkey_root, master_no, item_no, part_no, detail_no})
                End If

            ElseIf txtOrdItem.Tag.GetType() Is GetType(Selectors.frmSelectProdItems) Then
                Dim prod_no As String = ""
                Dim frm As Selectors.frmSelectProdItems = txtOrdItem.Tag
                If Not frm.prodItem Is Nothing Then
                    prod_no = frm.prodItem.prod_no
                    If Not bwOrdItemP.IsBusy Then
                        SearchItemType = "P"
                        pb.ShowLoadingBar()
                        bwOrdItemP.RunWorkerAsync(prod_no)
                    End If
                End If
            End If
        Else
            MessageBox.Show("請先選取訂購項目", "查詢提示", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub btnSupCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupCategory.Click
        Select Case cbxItemType.Value
            Case "P"
                Dim frm As New Selectors.frmSelectTreatment
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    txtOrdItem.Tag = frm
                    Dim strValue As String = ""

                    If frm.master_no IsNot Nothing Then
                        If String.IsNullOrEmpty(strValue) Then
                            strValue = frm.master_no.item_name
                        Else
                            strValue &= "/" & frm.master_no.item_name
                        End If
                    End If
                    If frm.item_no IsNot Nothing Then
                        If String.IsNullOrEmpty(strValue) Then
                            strValue = frm.item_no.item_name
                        Else
                            strValue &= "/" & frm.item_no.item_name
                        End If
                    End If
                    If frm.part_no IsNot Nothing Then
                        If String.IsNullOrEmpty(strValue) Then
                            strValue = frm.part_no.item_name
                        Else
                            strValue &= "/" & frm.part_no.item_name
                        End If
                    End If
                    If frm.detail_no IsNot Nothing Then
                        If String.IsNullOrEmpty(strValue) Then
                            strValue = frm.detail_no.detail_name
                        Else
                            strValue &= "/" & frm.detail_no.detail_name
                        End If
                    End If
                    txtOrdItem.Text = String.Format(strValue)
                    'Dim pkey_root As Guid = frm.item_root
                    'Dim master_no As String = frm.master_no
                    'Dim item_no As String = frm.item_no
                    'Dim detail_no As String = frm.detail_no
                    'Dim lst = CustFactory.instance.GetCustomersByOrderItem(pkey_root, master_no, item_no, detail_no)
                End If
            Case "B"
                Dim frm As New Selectors.frmSelectProdItems
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    txtOrdItem.Tag = frm
                    Dim strValue As String = ""
                    strValue = String.Format("{0}/{1}", frm.prodItem.prod_sub_cat, frm.prodItem.prod_name)
                    txtOrdItem.Text = strValue
                End If
        End Select
    End Sub

    Private Sub grdOrdItem_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdOrdItem.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If CType(sender, UltraGrid).ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = CType(sender, UltraGrid).ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.ShowDialog()
                'Me.Close()
            End If

        End If
    End Sub

    Private Sub cbxOperateDays_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxOperateDays.SelectionChangeCommitted
        If cbxOperateDays.SelectedIndex > -1 Then
            If cbxOperateDays.Value = 0 Then
                txtOperateDays.Enabled = True
            Else
                txtOperateDays.Enabled = False
                txtOperateDays.Value = cbxOperateDays.Value
            End If
        End If
    End Sub

    Private Sub btnSearch_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsNumeric(txtOperateDays.Value) Then
            Dim days As Integer = txtOperateDays.Value
            If Not bwTrack.IsBusy Then
                pb.ShowLoadingBar()
                bwTrack.RunWorkerAsync(days)
            End If

        Else
            MessageBox.Show("請輸入數字", "查詢提示", MessageBoxButtons.OK)
            txtOperateDays.Focus()
            txtOperateDays.SelectAll()
        End If

    End Sub

    Private Sub grdTrack_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdTrack.DoubleClickRow
        If Not Emp.Permission("CureHist", Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        If grdTrack.ActiveRow.Band.ParentBand Is Nothing Then
            Dim heal_detail_no As String = e.Row.Cells("heal_detail_no").Value
            Dim logType As String = Treatment.instance.GetLogType(heal_detail_no)
            Select Case logType
                Case "L"
                    Dim frm As New frmTherapyLaser
                    frm.pkey = e.Row.Cells("pkey").Value
                    frm.order_num = e.Row.Cells("order_num").Value
                    frm.heal_detail_no = e.Row.Cells("heal_detail_no").Value
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                Case "N"
                    Dim frm As New frmTherapyNiddle
                    frm.pkey = e.Row.Cells("pkey").Value
                    frm.order_num = e.Row.Cells("order_num").Value
                    frm.heal_detail_no = e.Row.Cells("heal_detail_no").Value
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                Case "M"
                    Dim frm As New frmTherapyMicroNew
                    frm.pkey = e.Row.Cells("pkey").Value
                    frm.order_num = e.Row.Cells("order_num").Value
                    frm.heal_detail_no = e.Row.Cells("heal_detail_no").Value

                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
                Case "O"
                    Dim frm As New frmTherapyOperate
                    frm.pkey = e.Row.Cells("pkey").Value
                    frm.order_num = e.Row.Cells("order_num").Value
                    frm.heal_detail_no = e.Row.Cells("heal_detail_no").Value
                    If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                    End If
            End Select

            'Dim ord_no As String = grdTrack.ActiveRow.Cells("order_num").Value
            'Dim frm As New frmOrderSheet()
            'AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

            'frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
            'If frm.ShowOrderInfo(ord_no) = Windows.Forms.DialogResult.OK Then
            '    'SearchOrders()
            'End If
        End If
    End Sub

    Private Sub grdResult_ClickCellButton_1(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton

    End Sub

    Private Sub grdTrack_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdTrack.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "cmt_count"
                Dim frm As New frmCommentAfterOperate
                frm.heal_detail_no = e.Cell.Row.Cells("heal_detail_no").Value
                frm.pkey_item = e.Cell.Row.Cells("pkey").Value
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    e.Cell.Value = frm.GetCommentCount
                End If
        End Select
    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
        If grdResult.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdTrack_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdTrack.AfterSelectChange
        If grdTrack.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub tabCtrl_TabIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabCtrl.TabIndexChanged

    End Sub

    Private Sub grdOrdItem_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOrdItem.AfterSelectChange
        If grdOrdItem.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdUnTrans_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdUnTrans.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "reason_absent"
                Dim custObj = e.Cell.Row.Tag
                Dim frm As New frmCustUntranReason(custObj)
                If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    e.Cell.Value = frm.cust.reason_absent
                    e.Cell.Row.Tag = frm.cust
                End If
            Case "nonorder_cat"
                Dim frm As New Selectors.frmNonOrderCategory
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    Dim catObj = frm.ReturnNonOrderCat

                    Dim cust_id As String = e.Cell.Row.Cells("cust_id").Value
                    Dim custObj = CustFactory.instance.GetCustomer(cust_id)
                    If custObj IsNot Nothing Then
                        custObj.pkey_nonorder_cat = catObj.pkey_nonorder_cat
                        custObj.nonorder_cat = catObj.nonorder_cat
                        Dim rs = CustFactory.instance.UpdateCustomer(custObj)
                        If rs.IsSuccess Then
                            e.Cell.Value = catObj.nonorder_cat
                            e.Cell.Row.Cells("pkey_nonorder_cat").Value = catObj.pkey_nonorder_cat
                        Else
                            Factory.ShowBalloonTip(rs.message)
                        End If
                    End If

                End If
        End Select
    End Sub

    Private Sub tabCtrl_ActiveTabChanged(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinTabControl.ActiveTabChangedEventArgs) Handles tabCtrl.ActiveTabChanged
        UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Enabled = False
        UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
        'mnuTreatLog
        Select Case e.Tab.Index
            Case 1
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Visible = True
                UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Visible = True
            Case Else
                UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuTreatLog").SharedProps.Visible = False
        End Select

        Select Case e.Tab.Key
            Case "oldcall"
                lblOldRecallDesc.Text = String.Format(lblOldRecallDesc.Text, Date.Today.AddMonths(-6).ToString("yyyy/MM/dd"))
                Dim lst As New List(Of customer) '= CustFactory.instance.GetCustomersByUnTransInSixMonth(Nothing)
                dsOldCustRecall.Rows.SetCount(lst.Count)
                For i As Integer = 0 To lst.Count - 1
                    With grdOldCustRecall.Rows(i)
                        .Tag = lst(i)
                        .Cells("cust_id").Value = lst(i).cust_id
                        .Cells("cust_cat_name").Value = lst(i).cust_cat_name
                        .Cells("cust_name").Value = lst(i).cust_name
                        .Cells("sex").Value = lst(i).sex
                        .Cells("phone_home").Value = lst(i).phone_home
                        .Cells("phone_work").Value = lst(i).phone_work
                        .Cells("phone_work").Value = lst(i).phone_work
                        .Cells("email").Value = lst(i).email
                        '.Cells("birthday").Value = lst(i).birthday
                        .Cells("sBirthday").Value = lst(i).sBirthday
                        .Cells("address").Value = lst(i).address
                        .Cells("sBirthday").Value = lst(i).sBirthday
                        .Cells("reason_absent").Value = lst(i).reason_absent
                        .Cells("last_order_num").Value = lst(i).last_order_num
                        .Cells("last_order_date").Value = lst(i).last_order_date

                        .Update()
                    End With
                Next
                lblOldCallCount.Text = String.Format(" (共 {0} 筆 資料)", lst.Count)
                If grdOldCustRecall.Rows.Count > 0 Then
                    UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
                End If
            Case "oldsale"
                txtOldSaleYear.Text = Date.Today.Year
                cboOldSaleMonth.Value = Date.Today.Month
            Case "newsource"
                txtNewSourceYear.Text = Date.Today.Year
                cboNewSourceMonth.Value = Date.Today.Month
        End Select

        '列印
        Select Case tabCtrl.ActiveTab.Text
            Case "生日祝賀", "新產品推廣", "肖像權資訊"
                UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
            Case Else
                UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End Select
    End Sub

    Private Sub lblOldCallCount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblOldCallCount.Click

    End Sub

    Private Sub grdOldCustRecall_AfterRowActivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdOldCustRecall.AfterRowActivate

    End Sub

    Private Sub grdOldCustRecall_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOldCustRecall.AfterSelectChange
        If grdOldCustRecall.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub cboOldSaleSearchType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboOldSaleSearchType.SelectionChangeCommitted
        If cboOldSaleSearchType.Value = "S" Then
            txtOldSaleYear.Enabled = True
            cboOldSaleMonth.Enabled = True
        Else
            txtOldSaleYear.Text = Date.Today.Year
            txtOldSaleYear.Enabled = False
            cboOldSaleMonth.Value = Date.Today.Month
            cboOldSaleMonth.Enabled = False
        End If
    End Sub

    Private Sub tabCtrl_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles tabCtrl.SelectedTabChanged
        Select Case e.Tab.Key
            Case "ServicePlan"
                If tabServicePlan.Controls.Count > 0 Then
                    Dim frm As ucServicePlan = tabServicePlan.Controls(0)
                    If frm.txtEmpName.Tag Is Nothing Then
                        frm.btnEmpSelect_Click(frm.btnEmpSelect, Nothing)
                    End If
                End If
        End Select
    End Sub

    Private Sub UltraButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton3.Click
        Dim yr As Integer = txtOldSaleYear.Text
        Dim mn As Integer
        If cboOldSaleSearchType.Value = "P" Then
            mn = Date.Today.Month
        Else
            mn = cboOldSaleMonth.Value
        End If

        Dim lst = CustFactory.instance.GetOldCustSaleStat(yr, mn)
        Dim custIDlst = (From p In lst Select p.cust_id, p.cust_name).ToList().Distinct()

        Dim actualMonthlyReceiving = OrderFactory.GetOrderMonthActualReceiving(yr, mn)
        lblOrderMonthlyReceiving.Text = String.Format("訂單每月實收金額: {0}", actualMonthlyReceiving.ToString("$#,##0"))
        lblOrderMonthlyReceiving.Tag = actualMonthlyReceiving
        Dim realReceiving As Integer
        Dim strCustID As String
        dsOldCustSale.Rows.Clear()
        dsOldCustSale.Rows.SetCount(custIDlst.Count)
        For i As Integer = 0 To custIDlst.Count - 1
            strCustID = custIDlst(i).cust_id
            realReceiving = lst.Where(Function(p) p.cust_id = strCustID).Select(Function(p) p.payment).ToList().Sum()
            Dim dr = grdOldCustSale.Rows(i)
            dr.Tag = custIDlst(i)
            dr.Cells("cust_name").Value = custIDlst(i).cust_name
            dr.Cells("cust_id").Value = custIDlst(i).cust_id
            dr.Cells("realReceiving").Value = realReceiving
            dr.Cells("realReceivingPerc").Value = Math.Round((realReceiving / actualMonthlyReceiving) * 100, 1)
            dr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
            dr.Update()

            Dim ordItems = lst.Where(Function(p) p.cust_id = strCustID).ToList()
            dsOldCustSale.Rows(i).GetChildRows("ordItems").Clear()
            dsOldCustSale.Rows(i).GetChildRows("ordItems").SetCount(ordItems.Count)
            For j As Integer = 0 To ordItems.Count - 1
                Dim drr = dr.ChildBands("ordItems").Rows(j)
                drr.Tag = ordItems(j)
                drr.Cells("pkey").Value = ordItems(j).pkey
                drr.Cells("order_num").Value = ordItems(j).order_num
                drr.Cells("payment").Value = ordItems(j).payment
                drr.Cells("payable_amount").Value = ordItems(j).payable_amount
                drr.Cells("create_date").Value = ordItems(j).create_date

                drr.Update()
            Next

        Next
        grdOldCustSale.DisplayLayout.Bands("ord010").Columns("realReceiving").SortIndicator = SortIndicator.Descending

        lblOrdCustSaleCount.Text = String.Format(" (共 {0} 筆 資料)", custIDlst.Count)
    End Sub

    Private Sub grdOldCustSale_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOldCustSale.AfterSelectChange
        If grdOldCustSale.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdOldCustSale_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdOldCustSale.DoubleClickRow
        e.Row.Expanded = Not e.Row.Expanded
    End Sub

    Private Sub cboNewSourceSearchType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboNewSourceSearchType.SelectionChangeCommitted
        If cboNewSourceSearchType.Value = "S" Then
            txtNewSourceYear.Enabled = True
            cboNewSourceMonth.Enabled = True
        Else
            txtNewSourceYear.Enabled = False
            cboNewSourceMonth.Enabled = False
            txtNewSourceYear.Text = Date.Today.Year
            cboNewSourceMonth.Value = Date.Today.Month
        End If
    End Sub

    Private Sub UltraButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton4.Click
        Dim yr As Integer = txtNewSourceYear.Text
        Dim mn As Integer
        If cboNewSourceSearchType.Value = "P" Then
            mn = Date.Today.Month
        Else
            mn = cboNewSourceMonth.Value
        End If
        Dim startDate As Date = New Date(yr, mn, 1)
        Dim endDate As Date = startDate.AddMonths(1).AddDays(-1)

        Dim lst = CustFactory.instance.GetMonthlyNewSourceStat(yr, mn)

        Dim sourceFromList = (From p In lst Select p.source_from).ToList().Distinct()

        'dsNewSourceStat.Rows.Clear()
        dsNewSourceStat.Rows.SetCount(sourceFromList.Count)
        Dim strSourceFrom As String
        grdNewSourceFrom.DisplayLayout.Bands("sourcefrom").ResetSortedColumns()
        For i As Integer = 0 To sourceFromList.Count - 1
            strSourceFrom = sourceFromList(i)
            Dim dr = grdNewSourceFrom.Rows(i)
            dr.ChildBands("customer").Band.ResetSortedColumns()

            dr.Cells("source_from").Value = IIf(String.IsNullOrEmpty(Trim(strSourceFrom & "")), "未設定", strSourceFrom)

            Dim cust = lst.Where(Function(p) p.source_from = strSourceFrom).ToList()
            dr.Cells("cust_count").Value = cust.Count
            dr.Update()

            dsNewSourceStat.Rows(i).GetChildRows("customer").Clear()
            dsNewSourceStat.Rows(i).GetChildRows("customer").SetCount(cust.Count)
            For j As Integer = 0 To cust.Count - 1
                Dim drr = dr.ChildBands("customer").Rows(j)
                drr.Cells("cust_id").Value = cust(j).cust_id
                drr.Cells("cust_name").Value = cust(j).cust_name
                drr.Cells("cust_cat_name").Value = cust(j).cust_cat_name
                drr.Cells("phone_mobile").Value = cust(j).phone_mobile
                drr.Cells("phone_work").Value = cust(j).phone_work
                drr.Cells("phone_home").Value = cust(j).phone_home
                drr.Cells("email").Value = cust(j).email
                drr.Cells("sex").Value = IIf(cust(j).sex = "F", "女", IIf(cust(j).sex = "M", "男", ""))
                drr.Cells("create_date").Value = cust(j).create_date
                'Dim monthlyOrderAmount = OrderFactory.monthlyOrderAmountByCustID(cust(j).cust_id, yr, mn)
                'Dim monthlyOrderPayment = OrderFactory.monthlyOrderPaymentByCustID(cust(j).cust_id, yr, mn)
                drr.Cells("order_amount").Value = cust(j).monthlyOrderAmount
                drr.Cells("payment").Value = cust(j).monthlyOrderPayment
                drr.ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                drr.Update()

                dsNewSourceStat.Rows(i).GetChildRows("customer")(j).GetChildRows("ord010").Clear()
                Dim ordList = OrderFactory.GetOrdersByCustID(cust(j).cust_id, startDate, endDate).ToList()
                dsNewSourceStat.Rows(i).GetChildRows("customer")(j).GetChildRows("ord010").SetCount(ordList.Count)
                For k As Integer = 0 To ordList.Count - 1
                    Dim drrr = drr.ChildBands("ord010").Rows(k)
                    drrr.Tag = ordList(k)
                    drrr.Cells("order_num").Value = ordList(k).order_num
                    drrr.Cells("payable_amount").Value = ordList(k).payable_amount
                    drrr.Cells("create_date").Value = ordList(k).create_date
                    drrr.Update()
                Next

            Next
            dr.ChildBands("customer").Band.Columns("order_amount").SortIndicator = SortIndicator.Descending
        Next
        grdNewSourceFrom.DisplayLayout.Bands("sourcefrom").Columns("cust_count").SortIndicator = SortIndicator.Descending
        lblNewSourceCount.Text = String.Format(" (共 {0} 新客人數)", lst.Count)
    End Sub

    Private Sub grdNewSourceFrom_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdNewSourceFrom.DoubleClickRow
        e.Row.Expanded = Not e.Row.Expanded
    End Sub

    Private Sub bwOrdItemH_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwOrdItemH.DoWork
        Dim arr As Object() = e.Argument

        e.Result = OrderFactory.GetOrderItemsByOrd010(arr(0), arr(1), arr(2), arr(3), arr(4))

    End Sub

    Sub LoadReportTable010()
        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("cust_id", GetType(String)))
        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        dt.Columns.Add(New DataColumn("cat_name", GetType(String)))
        dt.Columns.Add(New DataColumn("item_id", GetType(String)))
        dt.Columns.Add(New DataColumn("item_name", GetType(String)))
        dt.Columns.Add(New DataColumn("item_count", GetType(Integer)))
        dt.Columns.Add(New DataColumn("order_count", GetType(Integer)))
        dt.Columns.Add(New DataColumn("sale_price", GetType(Integer)))
        dt.Columns.Add(New DataColumn("item_qty", GetType(Integer)))
        dt.Columns.Add(New DataColumn("birthday", GetType(String)))
        dt.Columns.Add(New DataColumn("phone_cell", GetType(String)))
        dt.Columns.Add(New DataColumn("phone_work", GetType(String)))
        dt.Columns.Add(New DataColumn("phone_home", GetType(String)))
        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        dt.Columns.Add(New DataColumn("order_date", GetType(String)))
        dt.Columns.Add(New DataColumn("create_user", GetType(String)))

        For Each gr In grdOrdItem.Rows
            Dim dc As sp_GetCustOrd010ItemsResult = gr.Tag
            Dim dr = dt.NewRow
            With dr
                dr("cust_id") = dc.cust_id
                dr("cust_name") = dc.cust_name
                dr("cat_name") = dc.cat_name
                dr("item_id") = dc.item_id
                dr("item_name") = dc.item_name
                dr("item_count") = dc.item_count
                dr("order_count") = dc.order_count
                dr("sale_price") = dc.sale_price
                dr("item_qty") = dc.item_qty

                If dc.birthday.HasValue Then
                    dr("birthday") = Factory.GetBirthdayByCulture(dc.birthday)
                End If
                dr("phone_cell") = dc.phone_cell
                dr("phone_work") = dc.phone_work
                dr("phone_home") = dc.phone_home
                dr("order_num") = dc.order_num
                If dc.order_date.HasValue Then
                    dr("order_date") = dc.order_date.Value.ToString("yyyy年MM月dd日")
                End If
                dr("create_user") = dc.create_user

            End With
            dt.Rows.Add(dr)
        Next

        PrintFactory.客戶管理.新產品推廣 = dt
    End Sub

    Sub LoadReportTable020()
        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("cust_id", GetType(String)))
        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        dt.Columns.Add(New DataColumn("cat_name", GetType(String)))
        dt.Columns.Add(New DataColumn("item_id", GetType(String)))
        dt.Columns.Add(New DataColumn("item_name", GetType(String)))
        dt.Columns.Add(New DataColumn("item_count", GetType(Integer)))
        dt.Columns.Add(New DataColumn("order_count", GetType(Integer)))
        dt.Columns.Add(New DataColumn("sale_price", GetType(Integer)))
        dt.Columns.Add(New DataColumn("item_qty", GetType(Integer)))
        dt.Columns.Add(New DataColumn("birthday", GetType(String)))
        dt.Columns.Add(New DataColumn("phone_cell", GetType(String)))
        dt.Columns.Add(New DataColumn("phone_work", GetType(String)))
        dt.Columns.Add(New DataColumn("phone_home", GetType(String)))
        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        dt.Columns.Add(New DataColumn("order_date", GetType(String)))
        dt.Columns.Add(New DataColumn("create_user", GetType(String)))

        For Each gr In grdOrdItem.Rows
            Dim dc As sp_GetCustOrd020ItemsResult = gr.Tag
            Dim dr = dt.NewRow
            With dr

                dr("cust_id") = dc.cust_id
                dr("cust_name") = dc.cust_name
                dr("cat_name") = dc.cat_name
                dr("item_id") = dc.item_id
                dr("item_name") = dc.item_name
                dr("item_count") = dc.item_count
                dr("order_count") = dc.order_count
                dr("sale_price") = dc.sale_price
                dr("item_qty") = dc.item_qty

                If dc.birthday.HasValue Then
                    dr("birthday") = Factory.GetBirthdayByCulture(dc.birthday)
                End If
                dr("phone_cell") = dc.phone_cell
                dr("phone_work") = dc.phone_work
                dr("phone_home") = dc.phone_home
                dr("order_num") = dc.order_num
                If dc.order_date.HasValue Then
                    dr("order_date") = dc.order_date.Value.ToString("yyyy年MM月dd日")
                End If

                dr("create_user") = dc.create_user
            End With
            dt.Rows.Add(dr)
        Next

        PrintFactory.客戶管理.新產品推廣 = dt
    End Sub

    Private Sub bwOrdItemH_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwOrdItemH.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           Dim lst As List(Of sp_GetCustOrd010ItemsResult) = e.Result


                           UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True

                           'LoadReportTable010(lst)
                           dsOrdItem.Rows.Clear()
                           dsOrdItem.Rows.SetCount(lst.Count)
                           lblTotalNewProdCust.Text = String.Format(" (共 {0} 筆 資料)", lst.Count)
                           For i As Integer = 0 To lst.Count - 1
                               Dim gr = grdOrdItem.Rows(i)
                               Dim dr As UltraDataRow = gr.ListObject
                               gr.Tag = lst(i)
                               dr.Tag = lst(i)
                               With dr
                                   .SetCellValue("cust_id", lst(i).cust_id)
                                   .SetCellValue("cust_name", lst(i).cust_name)
                                   .SetCellValue("cat_name", lst(i).cat_name)
                                   .SetCellValue("item_id", lst(i).item_id)
                                   .SetCellValue("item_name", lst(i).item_name)
                                   .SetCellValue("item_count", lst(i).item_count)
                                   .SetCellValue("order_count", lst(i).order_count)
                                   .SetCellValue("sale_price", lst(i).sale_price)
                                   .SetCellValue("item_qty", lst(i).item_qty)

                                   If lst(i).birthday.HasValue Then
                                       .SetCellValue("birthday", Factory.GetBirthdayByCulture(lst(i).birthday))
                                   End If
                                   .SetCellValue("phone_cell", lst(i).phone_cell)
                                   .SetCellValue("phone_work", lst(i).phone_work)
                                   .SetCellValue("phone_home", lst(i).phone_home)
                                   .SetCellValue("order_num", lst(i).order_num)
                                   If lst(i).order_date.HasValue Then
                                       .SetCellValue("order_date", lst(i).order_date.Value.ToString("yyyy年MM月dd日"))
                                   End If
                                   .SetCellValue("create_user", lst(i).create_user)

                                   '.Update()
                               End With
                           Next
                           grdOrdItem.DisplayLayout.SortedBands(0).Columns("item_id").SortIndicator = SortIndicator.Ascending
                           grdOrdItem.Update()
                           pb.Hide()
                       End Sub)
    End Sub

    Private Sub bwOrdItemP_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwOrdItemP.DoWork
        Dim prod_no = e.Argument
        e.Result = OrderFactory.GetOrderItemsByOrd020(prod_no)

        e.Result = OrderFactory.GetOrderItemsByOrd020(prod_no)

    End Sub

    Private Sub bwOrdItemP_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwOrdItemP.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of sp_GetCustOrd020ItemsResult) = e.Result
                        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
                        'LoadReportTable020(lst)

                        dsOrdItem.Rows.Clear()
                        dsOrdItem.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdOrdItem.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = lst(i)
                            dr.Tag = lst(i)
                            With dr
                                .SetCellValue("cust_id", lst(i).cust_id)
                                .SetCellValue("cust_name", lst(i).cust_name)
                                .SetCellValue("cat_name", lst(i).cat_name)
                                .SetCellValue("item_id", lst(i).item_id)
                                .SetCellValue("item_name", lst(i).item_name)
                                .SetCellValue("item_count", lst(i).item_count)
                                .SetCellValue("order_count", lst(i).order_count)
                                .SetCellValue("sale_price", lst(i).sale_price)
                                .SetCellValue("item_qty", lst(i).item_qty)

                                If lst(i).birthday.HasValue Then
                                    .SetCellValue("birthday", lst(i).birthday.Value.ToString("yyyy/MM/dd"))
                                End If
                                .SetCellValue("phone_cell", lst(i).phone_cell)
                                .SetCellValue("phone_work", lst(i).phone_work)
                                .SetCellValue("phone_home", lst(i).phone_home)
                                .SetCellValue("order_num", lst(i).order_num)
                                If lst(i).order_date.HasValue Then
                                    .SetCellValue("order_date", lst(i).order_date.Value.ToString("yyyy年MM月dd日"))
                                End If
                                .SetCellValue("create_user", lst(i).create_user)


                                '.Update()
                            End With
                        Next
                        grdOrdItem.Update()
                        pb.Hide()
                        lblTotalNewProdCust.Text = String.Format(" (共 {0} 筆 資料)", lst.Count)
                    End Sub)
    End Sub

    Private Sub cbxItemType_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxItemType.SelectionChangeCommitted
        txtOrdItem.Tag = Nothing
        txtOrdItem.Text = String.Empty

    End Sub

    Private Sub bwUntrans_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUntrans.DoWork
        e.Result = CustFactory.instance.GetCustomersByUnTrans

    End Sub

    Private Sub bwUntrans_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUntrans.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of customer) = e.Result
                        lblTotalUnTransCust.Text = String.Format(" (共 {0} 筆 資料)", lst.Count)
                        dsUnTrans.Rows.Clear()
                        dsUnTrans.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdUnTrans.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = lst(i)
                            dr.Tag = lst(i)
                            With dr
                                .SetCellValue("cust_id", lst(i).cust_id)
                                .SetCellValue("cust_cat_name", lst(i).cust_cat_name)
                                .SetCellValue("cust_name", lst(i).cust_name)
                                .SetCellValue("sex", lst(i).sex)
                                .SetCellValue("phone_home", lst(i).phone_home)
                                .SetCellValue("phone_work", lst(i).phone_work)
                                .SetCellValue("phone_work", lst(i).phone_work)
                                .SetCellValue("email", lst(i).email)
                                .SetCellValue("sBirthday", lst(i).sBirthday)
                                .SetCellValue("address", lst(i).address)
                                .SetCellValue("sBirthday", lst(i).sBirthday)
                                .SetCellValue("reason_absent", lst(i).reason_absent)
                                .SetCellValue("nonorder_cat", lst(i).nonorder_cat)
                                .SetCellValue("create_name", lst(i).create_name)

                            End With
                        Next
                        grdUnTrans.Update()
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwTrack_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwTrack.DoWork
        Dim days = e.Argument
        e.Result = OrderFactory.GetOrderItemsByTrackingOperateDates(days)
    End Sub

    Private Sub bwTrack_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwTrack.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of sp_track_operate_custResult) = e.Result
                        dsTrack.Rows.Clear()
                        dsTrack.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdTrack.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = lst(i)
                            dr.Tag = lst(i)
                            With dr
                                .SetCellValue("op_type", lst(i).op_type)
                                .SetCellValue("order_num", lst(i).order_num)
                                .SetCellValue("cust_id", lst(i).cust_id)
                                .SetCellValue("cust_name", lst(i).cust_name)
                                .SetCellValue("item_name", lst(i).item_name)
                                .SetCellValue("heal_detail_no", lst(i).heal_detail_no)
                                .SetCellValue("detail_name", lst(i).detail_name)
                                .SetCellValue("operate_date", lst(i).operate_date)
                                gr.Cells("cmt_count").Value = lst(i).cmt_count
                                '.SetCellValue("cmt_count", lst(i).cmt_count)
                                .SetCellValue("pkey", lst(i).pkey)
                            End With
                        Next
                        grdTrack.Update()
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwBasicInfo_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwBasicInfo.DoWork
        Dim birthMonth = e.Argument
        e.Result = CustFactory.instance.GetCustomersByBirthMonth(birthMonth)

    End Sub

    Private Sub bwBasicInfo_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwBasicInfo.RunWorkerCompleted
        BeginInvoke(Sub()
                        PrintFactory.客戶管理.生日祝賀 = e.Result
                        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True

                        Dim lst As List(Of customer) = PrintFactory.客戶管理.生日祝賀
                        lblTotalRecord.Text = String.Format(" (共 {0} 筆 資料)", lst.Count)

                        dsBasicInfo.Rows.Clear()
                        dsBasicInfo.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdResult.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = lst(i)
                            dr.Tag = lst(i)
                            With dr
                                .SetCellValue("cust_id", lst(i).cust_id)
                                .SetCellValue("cust_cat_name", lst(i).cust_cat_name)
                                .SetCellValue("cust_name", lst(i).cust_name)
                                Dim strGender As String = ""
                                Select Case (lst(i).sex & "").Trim().ToUpper
                                    Case "F"
                                        strGender = Factory.LanguageTo("女")
                                    Case "M"
                                        strGender = Factory.LanguageTo("男")
                                    Case Else
                                        strGender = (lst(i).sex & "").Trim().ToUpper
                                End Select
                                lst(i).sex = strGender
                                .SetCellValue("sex", strGender)
                                .SetCellValue("phone_home", lst(i).phone_home)
                                .SetCellValue("phone_mobile", lst(i).phone_mobile)
                                .SetCellValue("phone_work", lst(i).phone_work)
                                .SetCellValue("email", lst(i).email)
                                .SetCellValue("birthday", lst(i).birthday)
                                .SetCellValue("sBirthday", lst(i).sBirthday)
                                .SetCellValue("address", lst(i).address)
                                .SetCellValue("sBirthday", lst(i).sBirthday)
                                .SetCellValue("last_order_num", lst(i).last_order_num)
                                If lst(i).last_order_date.HasValue Then
                                    .SetCellValue("last_order_date", lst(i).last_order_date.Value.ToString("yyyy年MM月dd日"))
                                End If
                            End With
                        Next

                        grdResult.DisplayLayout.SortedBands(0).Columns("sBirthday").SortComparer = New BirthdayComp
                        grdResult.DisplayLayout.SortedBands(0).Columns("sBirthday").SortIndicator = SortIndicator.Ascending
                        grdResult.Update()
                        pb.Hide()

                    End Sub)
    End Sub

    Public Property MasterList As List(Of heal_master)
    Public Property ItemList As List(Of heal_item)
    Public Property DetailList As List(Of heal_detail)
    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        MasterList = Treatment.instance.GetHealMasters
        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        ItemList = Treatment.instance.GetHealItems
        'ItemList.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        DetailList = Treatment.instance.GetHealDetails
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部", .full_name = "全部"})
                        cboMaster.DataSource = MasterList
                        cboMaster.DisplayMember = "full_name"
                        cboMaster.ValueMember = "heal_no"
                        cboMaster.SelectedIndex = 0

                        cboItem.SelectedIndex = 0
                        cboDetail.SelectedIndex = 0
                    End Sub)
    End Sub

    Private Sub cboMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboMaster.SelectionChangeCommitted
        Dim heal_no As String = cboMaster.Value
        If Not String.IsNullOrEmpty(heal_no) Then
            Dim tempItem As New List(Of heal_item)
            tempItem = ItemList.Where(Function(p) p.heal_no = heal_no).ToList
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "full_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempItem As New List(Of heal_item)
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "full_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub cboItem_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboItem.SelectionChangeCommitted
        Dim heal_item_no As String = cboItem.Value
        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no).ToList
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub bwInitLoad_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwInitLoad.ProgressChanged

    End Sub

    Dim MasterNo As String, ItemNo As String, DetailNo As String
    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        LoadPortraitContractInfo(True)
    End Sub

    Sub LoadPortraitContractInfo(Optional showLoadingBar As Boolean = False)
        If Not bwLoadPortrait.IsBusy Then
            IsDataDirty = False
            'MasterNo = cboMaster.Value
            'ItemNo = cboItem.Value
            'DetailNo = cboDetail.Value

            MasterNo = ""
            ItemNo = ""
            DetailNo = ""
            If showLoadingBar Then
                pb.ShowLoadingBar()
            End If

            bwLoadPortrait.RunWorkerAsync()
        End If
    End Sub

    Dim PortraitContractCustomerList As List(Of customer)
    Private Sub bwLoadPortrait_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadPortrait.DoWork
        PortraitContractCustomerList = CustFactory.instance.GetPortraitContractCustomersByHealNo(MasterNo, ItemNo, DetailNo)

    End Sub

    Private Sub bwLoadPortrait_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadPortrait.RunWorkerCompleted
        BeginInvoke(Sub()

                        LoadPortraitContractCustomers()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadPortraitContractCustomers()
        'PortraitContractCustomerList
        Dim custIDs As New List(Of String)
        Dim keyword As String = Trim(txtFilter.Text & "")
        If Not String.IsNullOrEmpty(keyword) Then
            custIDs = PortraitContractCustomerList.Where(Function(p) (p.PortraitOperationName & "").Contains(keyword)).Select(Function(p) p.cust_id).OrderBy(Function(p) p).ToList().Distinct().ToList()
        Else
            custIDs = PortraitContractCustomerList.Select(Function(p) p.cust_id).OrderBy(Function(p) p).ToList().Distinct().ToList()
        End If


        dsPortrait.Rows.Clear()
        dsPortrait.Rows.SetCount(custIDs.Count)
        For i As Integer = 0 To custIDs.Count - 1
            Dim custID = custIDs(i)
            Dim dc As customer = PortraitContractCustomerList.FirstOrDefault(Function(p) p.cust_id = custID)
            Dim gr = grdPortrait.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("cust_name", dc.cust_name)
            dr.SetCellValue("cust_id", dc.cust_id)
            dr.SetCellValue("cust_cat_name", dc.cust_cat_name)
            Select Case dc.sex
                Case "F"
                    dc.sex = "女"
                Case "M"
                    dc.sex = "男"
            End Select
            dr.SetCellValue("sex", dc.sex)
            If dc.birthday.HasValue Then
                dr.SetCellValue("birthday", dc.birthday.Value.ToString("yyyy年MM月dd日"))
            End If

            dr.SetCellValue("phone", dc.phone)
            dr.SetCellValue("account_disabled", dc.account_disabled)
            dr.SetCellValue("PortraitContractDescription", dc.PortraitContractDescription)
            dr.SetCellValue("create_date", dc.create_date.ToString("yyyy年MM月dd日"))

            Dim detailItems = PortraitContractCustomerList.Where(Function(p) p.cust_id = custID).OrderBy(Function(p) p.order_num).ToList()
            Dim orders = detailItems.Select(Function(p) p.order_num).ToList().Distinct()
            dc.order_count = orders.Count
            dr.SetCellValue("order_count", dc.order_count)
            dr.SetCellValue("PortraitOperationName", dc.PortraitOperationName)

            dr.GetChildRows("order").Clear()
            dr.GetChildRows("order").SetCount(detailItems.Count)
            For j As Integer = 0 To detailItems.Count - 1
                Dim grr = gr.ChildBands("order").Rows(j)
                Dim drr As UltraDataRow = grr.ListObject
                Dim dc1 As customer = detailItems(j)
                grr.Tag = dc1
                drr.Tag = dc1
                drr.SetCellValue("order_num", dc1.order_num)
                drr.SetCellValue("item_name", dc1.item_name)

                grr.Update()
            Next
            gr.Update()
        Next
        grdPortrait.Update()

        lblMessage.Text = String.Format("回傳 {0} 人數", custIDs.Count)
        If custIDs.Count > 0 Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
        End If

        For Each item In PortraitContractCustomerList
            Select Case item.sex
                Case "F"
                    item.sex = "女"
                Case "M"
                    item.sex = "男"
            End Select
        Next
        ReportFactory.客戶資訊.dt肖像權客戶 = PortraitContractCustomerList
    End Sub

    Private Sub grdPortrait_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdPortrait.DoubleClickRow
        If e.Row.ParentRow Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub FrmCustSvc_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        bwInitLoad = Nothing
        bwBasicInfo = Nothing
        bwLoadPortrait = Nothing
        bwOrdItemH = Nothing
    End Sub

    Private Sub btnPortraitSave_Click(sender As Object, e As EventArgs) Handles btnPortraitSave.Click
        grdPortrait.PerformAction(UltraGridAction.ExitEditMode)
        If Not bwUpdatePortrait.IsBusy Then
            pb.ShowLoadingBar("儲存變更...")
            bwUpdatePortrait.RunWorkerAsync()
        End If
    End Sub

    Public Property IsDataDirty As Boolean
        Get
            Return btnPortraitSave.Enabled
        End Get
        Set(ByVal value As Boolean)
            btnPortraitSave.Enabled = value
        End Set
    End Property

    Private Sub grdPortrait_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdPortrait.AfterCellUpdate
        Dim dc As customer = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "PortraitOperationName"
                If e.Cell.Value Is DBNull.Value Then
                    dc.PortraitOperationName = Nothing
                Else
                    dc.PortraitOperationName = e.Cell.Value
                End If

        End Select
        dc.RecordState = BaseBeauty.enuRecordState.Modified
        IsDataDirty = True
    End Sub

    Private Sub grdPortrait_KeyUp(sender As Object, e As KeyEventArgs) Handles grdPortrait.KeyUp

    End Sub

    Private Sub bwUpdatePortrait_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdatePortrait.DoWork
        Dim rs = CustFactory.instance.UpdatePortraitOperationName(PortraitContractCustomerList)
        e.Result = rs
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged

    End Sub

    Private Sub bwUpdatePortrait_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdatePortrait.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("儲存變更成功")
                            IsDataDirty = False
                        Else
                            MessageBox.Show(rs.message, "儲存錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdPortrait_KeyDown(sender As Object, e As KeyEventArgs) Handles grdPortrait.KeyDown
        Select Case e.KeyCode
            'Case Keys.Enter
            '    If grdPortrait.ActiveCell IsNot Nothing AndAlso
            '            grdPortrait.ActiveCell.Column.Key = "PortraitOperationName" _
            '            AndAlso grdPortrait.ActiveCell.IsInEditMode Then
            '        grdPortrait.PerformAction(UltraGridAction.ExitEditMode)
            '    End If
            Case Keys.Tab
                If grdPortrait.ActiveCell IsNot Nothing Then
                    Dim actCell = grdPortrait.ActiveCell
                    If actCell.IsInEditMode AndAlso actCell.Column.Key = "PortraitOperationName" Then
                        If actCell.Row.Index = grdPortrait.Rows.Count - 1 Then
                            grdPortrait.PerformAction(UltraGridAction.ExitEditMode)
                        End If
                    End If
                End If

        End Select
    End Sub

    Private Sub txtFilter_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFilter.KeyDown

    End Sub

    Private Sub txtFilter_LostFocus(sender As Object, e As EventArgs) Handles txtFilter.LostFocus
        LoadPortraitContractCustomers()
    End Sub

    Private Sub txtFilter_KeyUp(sender As Object, e As KeyEventArgs) Handles txtFilter.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                LoadPortraitContractCustomers()
        End Select
    End Sub
End Class

Class BirthdayComp
    Implements System.Collections.IComparer

    Public Function Compare1(x As Object, y As Object) As Integer Implements IComparer.Compare
        Dim x1 As customer = CType(y, UltraGridCell).Row.Tag
        Dim y1 As customer = CType(x, UltraGridCell).Row.Tag
        If x1 Is Nothing OrElse y1 Is Nothing Then
            Return 0
        End If
        If x1.birthday.HasValue AndAlso y1.birthday.HasValue Then
            If x1.birthday.Value.Month = y1.birthday.Value.Month Then
                If x1.birthday.Value.Day = y1.birthday.Value.Day Then
                    Return y1.birthday.Value.Year - x1.birthday.Value.Year
                Else
                    Return y1.birthday.Value.Day - x1.birthday.Value.Day
                End If
            Else
                Return y1.birthday.Value.Month - x1.birthday.Value.Month
            End If
        Else
            Return 0
        End If
    End Function
End Class