Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports Infragistics.Win.UltraWinEditors
Imports System.ComponentModel

Public Class Frm訂單分析

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "列印"
                LoadReportDataSource()
                PrintReport()
        End Select
    End Sub

    Sub PrintReport()
        Dim frm As New frm訂單分析列印(frm訂單分析列印.enuReportType.低於底價訂單)
        frm.ReportHeader = String.Format("低於底價訂單-{0} 年 {1} 月", YearBase, MonthBase)
        frm.Show()
    End Sub

    Sub LoadReportDataSource()
        Dim ds As New List(Of v_SalePriceLowerBase)
        For Each gr In grdLowerBaseOrderList.Rows
            ds.Add(gr.Tag)
        Next

        ReportTables.dt低於底價訂單 = ds

    End Sub

    Sub OnOrderUpdateCompleted(ByVal sender As Object, ByVal order_num As String)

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

    Private Sub FrmCustSrch_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    End Sub

    Private Sub FrmCustSrch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoading = Nothing
    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        Dim svrDate = Factory.ServerDateTime
        ucYM.Year = svrDate.Year
        ucYM.Month = svrDate.Month

        'UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False

    End Sub

    Sub LoadCustCatList()
        Dim lst = CustFactory.instance.GetCustCategories
        cbxCustCat.DataSource = lst
        lst.Insert(0, New customer_category() With {.cust_cat_name = "全部", .cat_code = "ALL"})
        cbxCustCat.DisplayMember = "cust_cat_name"
        cbxCustCat.ValueMember = "cat_code"
        cbxCustCat.SelectedIndex = 0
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
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchByCat()
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Dim strCat As String = ""
    Sub SearchByCat()
        If Not bwLoading.IsBusy Then
            SearchType = "客戶類別"
            pb.ShowLoadingBar("客戶類別查詢中...")
            strCat = cbxCustCat.Value
            bwLoading.RunWorkerAsync()
        End If

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Function LoadChildBands(orderNum) As Object()
        Dim ord010Items = OrderFactory.GetOrd010_ItemsByOrderNum(orderNum)
        Dim ord020Items = OrderFactory.GetProdItemsByOrderNum(orderNum)
        Dim retVal As Object() = {ord010Items, ord020Items}
        Return retVal


    End Function
    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdLowerBaseOrderList.BeforeRowExpanded
        Dim gr = e.Row
        Dim dc As v_SalePriceLowerBase = gr.Tag
        Dim dr As UltraDataRow = gr.ListObject

        Dim orderNum = dc.order_num
        pb.ShowLoadingBar("載入明細")
        bwLoadOrderItems.RunWorkerAsync(gr)



    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdLowerBaseOrderList.AfterRowActivate
        If grdLowerBaseOrderList.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
            'If grdResult.ActiveRow.GetCellValue("is_closed") Then
            '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "檢視訂單"
            'Else
            '    UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Caption = "修改訂單"
            'End If
        Else
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuModifyOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuPrint").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdLowerBaseOrderList.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Sub OnCustomerUpdateCompleted(ByVal sender As Object, ByVal rs As ReturnStatus)
        Dim cust As customer = sender
        If rs.IsSuccess Then
            btnFind1.PerformClick()

            'If cust IsNot Nothing Then
            '    Dim custID As String = cust.cust_id
            '    Dim dr = grdResult.Rows.Where(Function(p) p.Cells("cust_id").Value = custID).FirstOrDefault()
            '    If dr IsNot Nothing Then
            '        With dr
            '            dr.Tag = cust
            '            .Cells("cust_name").Value = cust.cust_name
            '            .Cells("cust_cat_name").Value = cust.cust_cat_name
            '            .Cells("sex").Value = cust.sex
            '            .Cells("email").Value = cust.email
            '            .Cells("address").Value = cust.address
            '            .Cells("birthday").Value = cust.birthday
            '            .Cells("phone_home").Value = cust.phone_home
            '            .Cells("phone_mobile").Value = cust.phone_mobile
            '            .Cells("phone_work").Value = cust.phone_work
            '        End With
            '    End If
            'End If
        End If
    End Sub
    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdLowerBaseOrderList.ClickCellButton
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            Select Case e.Cell.Column.Key
                Case "btnStatus"
                    Dim is_closed As Boolean = e.Cell.Row.GetCellValue("is_closed")
                    Dim order_num As String = e.Cell.Row.GetCellValue("order_num")
                    Dim is_paid As Boolean = e.Cell.Row.GetCellValue("is_paidoff")
                    Dim intBalance As Integer = 0
                    Dim msg As String = ""
                    If Not is_closed Then
                        intBalance = IIf(e.Cell.Row.GetCellValue("balance") Is DBNull.Value, 0, e.Cell.Row.GetCellValue("balance"))
                        If Not is_paid Then
                            msg = String.Format("此訂單尚有" & vbCrLf & "未付清餘額 {0}", intBalance.ToString("$#,##0"))
                        End If
                        intBalance = 0
                        For Each item In e.Cell.Row.ChildBands("ord010_balance").Rows
                            If (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count"))) > 0 Then
                                intBalance += (item.GetCellValue("sale_count") - (item.GetCellValue("laser_count") + item.GetCellValue("niddle_count") + item.GetCellValue("nursing_count")))
                            End If
                        Next

                        If intBalance > 0 Then
                            If String.IsNullOrEmpty(msg) Then
                                msg = String.Format("此訂單尚有" & vbCrLf & "剩餘診療次數 {0} 次", intBalance.ToString())
                            Else
                                msg &= vbCrLf & String.Format("剩餘診療次數 {0} 次", intBalance.ToString())
                            End If
                        End If

                        If String.IsNullOrEmpty(msg) Then
                            msg = String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                        Else
                            msg &= vbCrLf & vbCrLf & String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[已結案] ?", order_num)
                        End If
                        If MessageBox.Show(msg, "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                            Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, True)
                            If rs.IsSuccess Then
                                e.Cell.Row.Cells("is_closed").Value = True
                                e.Cell.ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
                            End If
                        End If
                    Else
                        If MessageBox.Show(String.Format("確定將此訂單 [{0}]" & vbCrLf & "變更為[未結案] ?", order_num), "狀態變更警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then

                            Dim rs = BeautyBase.OrderFactory.UpdateOrderStatus(order_num, False)
                            If rs.IsSuccess Then
                                e.Cell.Row.Cells("is_closed").Value = False
                                e.Cell.ButtonAppearance.ForeColor = Color.Black
                            End If
                        End If
                    End If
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

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdLowerBaseOrderList.InitializeRow
        If e.Row.ParentRow Is Nothing Then
            'If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
            '    e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
            'Else
            '    e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
            'End If
        End If
    End Sub

    Public Sub SwitchTab(ByVal tabIndex As Integer)
        tabCtrl.Tabs(tabIndex - 1).Selected = True

    End Sub

    Dim SearchType As String = ""
    Dim strCustNO As String = ""
    Dim strCustName As String = ""
    Dim strBirthday As String = ""
    Dim strPhone As String = ""
    Dim strEmail As String = ""
    Dim strAddress As String = ""
    Dim strYear As String = "", strMonth As String = "", strDay As String = ""

    Dim CreateUsers As New List(Of String)
    Dim YearBase As Integer, MonthBase As Integer

    Sub LoadCreateUsers()
        Dim lst As New List(Of LookupString)
        lst.Add(New LookupString() With {.descr = "全部", .code = ""})

        For Each item In CreateUsers
            lst.Add(New LookupString() With {.descr = item, .code = item})
        Next
        cboCreateUser.DataSource = lst
        cboCreateUser.DisplayMember = "descr"
        cboCreateUser.ValueMember = "code"
        cboCreateUser.SelectedIndex = 0
    End Sub
    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind1.Click
        If Not bwLoadBaseLIst.IsBusy Then
            YearBase = ucYM.Year
            MonthBase = ucYM.Month

            LoadCreateUsers()
            cboCreateUser.Enabled = False


            pb.ShowLoadingBar()
            bwLoadBaseLIst.RunWorkerAsync()
        End If

    End Sub

    Private Sub grdCat_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdCat.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access, True) Then
                Exit Sub
            End If

            If grdCat.ActiveRow.Band.ParentBand Is Nothing Then
                Dim cust_id As String = grdCat.ActiveRow.Cells("cust_id").Value

                Dim frm As New frmCustProfile(cust_id)
                AddHandler frm.OnUpdateCompleted, AddressOf OnCustomerUpdateCompleted
                frm.Show(My.Forms.main)
                'Me.Close()
            End If

        End If
    End Sub

    Private Sub cbxSource_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Dim strSource As String = ""
    Dim strOther As String = ""
    Dim not_order As Boolean
    Private Sub btnSourceSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub


    Private Sub grdSource_DoubleClickRow_1(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)

    End Sub

    Dim ordDateFrom As Date = Nothing
    Dim ordDateEnd As Date = Nothing
    Private Sub btnTranDateFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdTranDate_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)

    End Sub

    Dim startAmount As String = ""
    Dim endAmount As String = ""
    Dim startDate As Date = Nothing
    Dim endDate As Date = Nothing
    Private Sub btnFindBOrdAmount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtAmountStart_Enter(ByVal sender As Object, ByVal e As System.EventArgs)
        CType(sender, UltraTextEditor).SelectAll()
    End Sub

    Private Sub grdOrdAmount_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)

    End Sub

    Private Sub btnSupCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Dim pkey_root As Guid = Guid.Empty
    Dim master_no As String = ""
    Dim item_no As String = ""
    Dim detail_no As String = ""
    Dim prod_no As String = ""
    Private Sub UltraButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdOrdItem_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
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

    Private Sub cbxSearchType_SelectionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbxMissingOrder_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdSource_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "reason_absent"
                Dim custObj = e.Cell.Row.Tag
                Dim frm As New frmCustUntranReason(custObj)
                If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    e.Cell.Value = frm.cust.reason_absent
                    e.Cell.Row.Tag = frm.cust
                End If
        End Select
    End Sub

    Private Sub btnNewCustFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbxFindType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdNewCust_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)


    End Sub

    Private Sub grdNewCust_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)

    End Sub

    Private Sub grdNewCust_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)

    End Sub

    Private Sub bwLoading_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoading.DoWork
        Select Case SearchType
            Case "基本資料"
                e.Result = CustFactory.instance.GetCustomersByCriteria(strCustNO, strCustName, strYear, strMonth, strDay, strPhone, strEmail, strAddress, False, "", False)
            Case "客戶類別"
                e.Result = CustFactory.instance.GetCustomersByCategory(strCat)
            Case "客戶來源"
                e.Result = CustFactory.instance.GetCustomersBySourceFrom(strSource, strOther, not_order)
            Case "訂單交易日期"
                e.Result = CustFactory.instance.GetCustomersByOrderDate(ordDateFrom, ordDateEnd)
            Case "訂單交易金額"
                e.Result = CustFactory.instance.GetCustomersByOrderAmount(startDate, endDate, startAmount, endAmount)
            Case "購買產品-H"
                e.Result = OrderFactory.GetOrderItemsByOrd010(pkey_root, master_no, item_no, part_no, detail_no)
            Case "購買產品-P"
                e.Result = OrderFactory.GetOrderItemsByOrd020(prod_no)
        End Select
    End Sub



    Private Sub FrmCustSrch_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                btnFind1.PerformClick()
        End Select
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        Dim lst = CustFactory.instance.GetCustCategories
        lst.Insert(0, New customer_category() With {.cust_cat_name = "全部", .cat_code = "ALL"})
        e.Result = lst
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of customer_category) = e.Result
                        cbxCustCat.DataSource = lst

                        cbxCustCat.DisplayMember = "cust_cat_name"
                        cbxCustCat.ValueMember = "cat_code"
                        cbxCustCat.SelectedIndex = 0
                    End Sub)
    End Sub

    Dim LowerBaseOrderList As New List(Of v_SalePriceLowerBase)
    Private Sub bwLoadBaseLIst_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadBaseLIst.DoWork
        LowerBaseOrderList = OrderFactory.GetLowerBasePriceOrderList(YearBase, MonthBase)

    End Sub

    Private Sub bwLoadBaseLIst_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadBaseLIst.RunWorkerCompleted
        BeginInvoke(Sub()
                        If chkRedo.Checked Then
                            LowerBaseOrderList = LowerBaseOrderList.Where(Function(p) Not (p.HasRedo.HasValue AndAlso p.HasRedo.Value)).ToList()
                        End If
                        If chkPublicRelation.Checked Then
                            LowerBaseOrderList = LowerBaseOrderList.Where(Function(p) Not (p.HasPublicRelation.HasValue AndAlso p.HasPublicRelation.Value)).ToList()
                        End If
                        If chkPortrait.Checked Then
                            LowerBaseOrderList = LowerBaseOrderList.Where(Function(p) Not (p.HasPortraitContract.HasValue AndAlso p.HasPortraitContract.Value)).ToList()
                        End If

                        CreateUsers = LowerBaseOrderList.Select(Function(p) p.EmpName).Distinct().ToList()
                        LoadCreateUsers()
                        cboCreateUser.SelectedIndex = 0
                        LoadReport()
                        cboCreateUser.Enabled = True
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadReport()

        Dim lst = LowerBaseOrderList.ToList()
        Dim empName = cboCreateUser.Value
        If Not String.IsNullOrEmpty(empName) Then
            lst = lst.Where(Function(p) p.EmpName = empName).ToList()
        End If

        dsLowerBase.Rows.Clear()
        dsLowerBase.Rows.SetCount(lst.Count)

        For i As Integer = 0 To lst.Count - 1
            Dim dc As v_SalePriceLowerBase = lst(i)
            Dim gr = grdLowerBaseOrderList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("order_num", dc.order_num)
            gr.Cells("order_num").Appearance.Cursor = Cursors.Hand
            gr.Cells("order_num").Appearance.FontData.Underline = DefaultableBoolean.True
            dr.SetCellValue("create_date", dc.create_date.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("CustName", dc.CustName)

            dr.SetCellValue("payable_amount", dc.payable_amount)
            dr.SetCellValue("Payment", dc.Payment)
            dr.SetCellValue("EmpName", dc.EmpName)
            dr.SetCellValue("memo", dc.memo)
            dr.SetCellValue("base_price", dc.base_price)

            dr.SetCellValue("REDO", dc.HasRedo)
            dr.SetCellValue("PR", dc.HasPublicRelation)
            dr.SetCellValue("PC", dc.HasPortraitContract)

            Dim salePrice As Integer = dc.payable_amount
            Dim basePrice As Integer = dc.base_price
            Dim basePerc As Integer = 0
            basePerc = txtPerc.Value
            Dim perc As Integer = 0
            If basePrice > 0 Then
                perc = Math.Round(100 * (Convert.ToDouble(salePrice) / basePrice), 0)
            End If

            If perc < basePerc Then
                gr.Appearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                gr.ToolTipText = String.Format("銷售金額/低價 = {0} %", perc)
            Else
                gr.Appearance.BackColor = Color.Transparent
                gr.ToolTipText = String.Format("{0} %", perc)
            End If

            gr.Update()
        Next
    End Sub

    Private Sub grdLowerBaseOrderList_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdLowerBaseOrderList.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "order_num"
                Dim orderNum = e.Cell.Value
                FrmOrderSearch.ShowOrdersByOrderNum(orderNum)
        End Select
    End Sub

    Private Sub Frm訂單分析_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(ucYM)
            End Select
        End If

        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub cboCreateUser_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboCreateUser.SelectionChangeCommitted
        LoadReport()
    End Sub

    Private Sub bwLoadOrderItems_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadOrderItems.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As v_SalePriceLowerBase = gr.Tag
        Dim orderNum As String = dc.order_num
        Dim arr As Object() = LoadChildBands(orderNum)
        Dim retVal As New ReturnStatus
        retVal.Tag = gr
        retVal.Tag1 = arr
        e.Result = retVal
    End Sub

    Private Sub bwLoadOrderItems_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadOrderItems.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Dim gr As UltraGridRow = rs.Tag
                        Dim arr As Object() = rs.Tag1
                        Dim ord010Items As List(Of ord010_item) = arr(0)
                        Dim ord020Items As List(Of ord020_item) = arr(1)


                        Dim dr As UltraDataRow = gr.ListObject
                        dr.GetChildRows("heal").Clear()
                        dr.GetChildRows("prod").Clear()

                        dr.GetChildRows("heal").SetCount(ord010Items.Count)
                        dr.GetChildRows("prod").SetCount(ord020Items.Count)


                        For i As Integer = 0 To ord010Items.Count - 1
                            Dim grr = gr.ChildBands("heal").Rows(i)
                            Dim drr As UltraDataRow = grr.ListObject
                            Dim dcc As ord010_item = ord010Items(i)


                            With drr
                                .SetCellValue("heal_detail_no", dcc.heal_detail_no)
                                .SetCellValue("item_name", dcc.full_name)
                                .SetCellValue("sale_price", dcc.sale_price)
                                .SetCellValue("base_price", dcc.base_price)

                                If dcc.sale_price < dcc.base_price Then
                                    grr.Cells("sale_price").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                                End If

                                .SetCellValue("sale_type", dcc.sale_type_name)
                            End With

                            grr.Update()
                        Next

                        For i As Integer = 0 To ord020Items.Count - 1
                            Dim grr = gr.ChildBands("prod").Rows(i)
                            Dim drr As UltraDataRow = grr.ListObject
                            Dim dcc As ord020_item = ord020Items(i)


                            With drr
                                .SetCellValue("prod_no", dcc.prod_no)
                                .SetCellValue("prod_name", dcc.full_name)
                                .SetCellValue("sale_price", dcc.sale_price)
                                .SetCellValue("base_price", dcc.base_price)

                                If dcc.sale_price < dcc.base_price Then
                                    grr.Cells("sale_price").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                                End If

                                .SetCellValue("sale_type", dcc.sale_type_name)
                            End With
                            grr.Update()
                        Next
                        gr.Update()

                        pb.Hide()
                    End Sub)
    End Sub
End Class