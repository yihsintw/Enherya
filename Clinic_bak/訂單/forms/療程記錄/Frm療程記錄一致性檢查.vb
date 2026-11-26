Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class Frm療程記錄一致性檢查
    Const app_code As String = "CureHist"


    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "一致性檢查"

            Case "mnuLaserTreatRecords"
                'If grdResult.ActiveRow IsNot Nothing Then
                '    Dim cust_id As String = grdResult.ActiveRow.GetCellValue("cust_id")
                '    If Not String.IsNullOrEmpty(cust_id) Then
                '        Dim frm As New frmTherapyLaser(, cust_id)
                '        frm.ShowDialog(Me)
                '    End If
                'End If
            Case "mnuExit"
                Me.Close()
            Case "mnuConsult"
                If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                    Dim frm As New FrmCustomerConsult
                    frm.cust_id = cust_id
                    frm.ShowDialog(Me)
                End If
            Case "mnuOrder"
                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim ord As ord010 = grdResult.ActiveRow.Tag
                    Dim ord_no As String = ord.order_num
                    If ord.is_approved OrElse ord.is_closed Then
                        Dim frm As New frmOrderViewer
                        frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                        frm.ShowOrderInfo(ord_no)
                        frm.ShowDialog(Me)
                    Else
                        If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_modify, True) Then
                            Exit Sub
                        End If

                        Dim frm As New frmOrderSheet()
                        AddHandler frm.OnUpdateCompleted, AddressOf OnOrderUpdateCompleted

                        frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                        frm.ShowOrderInfo(ord_no)
                        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                            SearchOrders()
                        End If
                    End If
                End If
            Case "mnuCustInfo"
                If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                    Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

                    Dim frm As New frmCustProfile(cust_id)
                    frm.Show(My.Forms.MainMenu)
                    Me.Close()
                End If
        End Select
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

    Private Sub Frm療程記錄_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        bwAddCombo = Nothing
        bwLoadingSubItems = Nothing
        bwSearch = Nothing

    End Sub

    Private Sub FrmAppointmentSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        Dim svrdate = Factory.ServerDateTime
        ym_from.Year = svrdate.Year
        ym_from.Month = svrdate.Month
        ym_end.Year = svrdate.Year
        ym_end.Month = svrdate.Month
        Dim emp As empp010 = CurrentUser.instance.LoginInfo.ListObject
        txtUser.Text = emp.emp_name
        txtUser.Tag = emp
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New frm客戶清單 ' Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                cust_id = cust.cust_id

                txtCustName.Text = cust.cust_name
                'txtCustID.Text = cust.cust_id
                txtCustName.Tag = cust
            End If
        End If

    End Sub


    Private _ordList As List(Of sp_record_validationResult)
    Public Property RecList() As List(Of sp_record_validationResult)
        Get
            Return _ordList
        End Get
        Set(ByVal value As List(Of sp_record_validationResult))
            _ordList = value
        End Set
    End Property
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Sub SearchBackToMain()
        Try
            'Dim resultList = RecList.ToList()
            Dim lst = (From r In RecList Select r.record_item_id, r.record_id, r.order_num _
                                        , r.execute_date, r.heal_detail_no, r.detail_name _
                                        , r.create_user, r.cust_name _
                                        , r.total_use_qty, r.qty, r.use_unit).OrderBy(Function(p) p.order_num).Distinct()

            dsRecords.Rows.Clear()
            dsRecords.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim item = lst(i)
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                With item
                    Dim recordItemID = item.record_item_id
                    Dim recordID = item.record_id
                    Dim orderNum = item.order_num
                    Dim executeDate = item.execute_date.Value.ToString("yyyy年MM月dd日")
                    Dim healDetailNo = item.heal_detail_no
                    Dim detailName = item.detail_name
                    Dim createUser = item.create_user
                    Dim custName = item.cust_name


                    gr.Tag = item
                    dr.Tag = item

                    gr.Cells("create_name").Value = createUser
                    gr.Cells("detail_name").Value = detailName
                    gr.Cells("execute_date").Value = executeDate
                    gr.Cells("heal_detail_no").Value = healDetailNo
                    gr.Cells("detail_name").Value = detailName
                    gr.Cells("record_id").Value = recordID
                    gr.Cells("record_item_id").Value = recordItemID
                    gr.Cells("order_num").Value = orderNum
                    gr.Cells("cust_name").Value = custName
                    gr.Cells("create_name").Value = createUser
                    Dim errs = RecList.Where(Function(p) p.record_item_id = recordItemID).OrderBy(Function(p) p.err_desc).ToList
                    gr.Cells("err_num").Value = errs.Count
                    gr.Cells("total_use_qty").Value = .total_use_qty
                    gr.Cells("use_unit").Value = .use_unit
                    If .qty.HasValue Then
                        gr.Cells("qty").Value = .qty
                    Else
                        gr.Cells("qty").Value = 0
                    End If

                    Dim err_descr As String = String.Join("|", errs.Select(Function(p) p.err_desc.Split("|")(0)).ToList().ToArray)
                    gr.Cells("err_desc").Value = err_descr
                    gr.Cells("err_desc").ToolTipText = err_descr.Replace("|", vbCrLf)

                    dr.GetChildRows("err").Clear()
                    dr.GetChildRows("err").SetCount(errs.Count)
                    For j As Integer = 0 To errs.Count - 1
                        Dim dc = errs(j)
                        Dim grr = gr.ChildBands("err").Rows(j)
                        Dim drr As UltraDataRow = grr.ListObject
                        grr.Tag = dc
                        drr.Tag = dc
                        drr.SetCellValue("item_no", j + 1)
                        If dc.err_desc.Contains("|") Then
                            Dim err_desc = dc.err_desc.Split("|")(0)
                            Dim val = dc.err_desc.Split("|")(1)
                            drr.SetCellValue("err_desc", err_desc)
                            grr.ToolTipText = val
                            grr.Cells("err_desc").Tag = val
                        Else
                            drr.SetCellValue("err_desc", dc.err_desc)
                        End If

                        grr.Update()
                    Next
                    gr.Update()
                End With
            Next
            pb.Hide()
        Finally
            'pb.HideProgressBar()

        End Try
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchOrders()
    End Sub

    Dim date_from As Date? = Nothing
    Dim date_end As Date? = Nothing
    Dim user_name As String = ""
    Dim reloadData As Boolean = False
    Public Sub SearchOrders(Optional ByVal cust_id As String = "")
        If Not bwSearch.IsBusy Then
            Dim Yr = ym_from.Year
            Dim Mon = ym_from.Month
            Dim _date_from = New Date(Yr, Mon, 1)
            Yr = ym_end.Year
            Mon = ym_end.Month
            Dim _date_end = New Date(Yr, Mon, 1).AddMonths(1).AddDays(-1)

            date_from = _date_from
            date_end = _date_end

            user_name = ""
            If txtUser.Tag IsNot Nothing Then
                Dim emp As empp010 = txtUser.Tag
                user_name = emp.emp_name
            End If

            pb.ShowLoadingBar(LangTo("驗證中(一致性檢查)..."))
            bwSearch.RunWorkerAsync()
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        'LoadSubItems(e.Row)


    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuOrder").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuOrder").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuCustInfo").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub cbxCustID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If cbxCustID.Text.Length > 0 Then
        '    cbxCustName.SelectedIndex = -1
        'End If
    End Sub

    Private Sub cbxCustName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If cbxCustName.Text.Length > 0 Then
        '    cbxCustID.SelectedIndex = -1
        'End If
    End Sub

    Private Sub cbxCustID_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbxCustName_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtCustID_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not String.IsNullOrEmpty(txtCustID.Text) Then
        '    Dim cust As customer = CustFactory.instance.GetCustomer(txtCustID.Text)
        '    If cust IsNot Nothing Then
        '        txtCustName.Text = cust.cust_name
        '    End If
        'End If
    End Sub

    Private Sub txtCustName_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Not String.IsNullOrEmpty(txtCustName.Text) Then
        '    Dim cust As List(Of customer) = CustFactory.instance.GetCustomerByCustName(txtCustName.Text)
        '    If cust.Count > 0 Then
        '        If cust.Count = 1 Then
        '            txtCustName.Text = cust(0).cust_name
        '        Else
        '            Dim frm As New Selectors.frmSelectCustomer
        '            frm.txtCustName.Text = txtCustName.Text
        '            frm.run_first = True
        '            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '                txtCustName.Text = frm.returnCustomer.cust_name
        '                txtCustID.Text = frm.returnCustomer.cust_id
        '            End If
        '        End If
        '    End If
        'End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton

        Select Case e.Cell.Column.Key
            Case "err_num"
                e.Cell.Row.Expanded = Not e.Cell.Row.Expanded
            Case "record_id"
                Dim record_id As Integer = e.Cell.Value
                Dim record_item_id As Integer = e.Cell.Row.Cells("record_item_id").Value
                Dim frm As New frm療程記錄表(record_id)
                frm.NavigateToRecordItemId = record_item_id

                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                End If
            Case "err_desc"
                Dim record_id As Integer = e.Cell.Row.ParentRow.Cells("record_id").Value
                Dim record_item_id As Integer = e.Cell.Row.ParentRow.Cells("record_item_id").Value
                Dim execute_date As Date = e.Cell.Row.ParentRow.Cells("execute_date").Value
                Dim err_type As String = e.Cell.Tag
                Dim err_desc As String = e.Cell.Value
                If err_type IsNot Nothing Then
                    If err_type.Contains("空白檢查") Then
                        If err_desc.Contains("操作部位數未填寫") Then
                            If Not Emp.Permission("DrOpView", Emp.enuPermissionType.enable_access, False) Then
                                MessageBox.Show("你無權進入[醫師操作記錄檢視]", "系統提示", MessageBoxButtons.OK)
                                Exit Sub
                            End If
                            Dim frm As New frm醫師操作記錄檢視
                            frm.ucYM.Year = execute_date.Year
                            frm.ucYM.Month = execute_date.Month
                            If err_type.Contains(":") Then
                                Dim val = err_type.Split(":")(1)
                                Dim doctor_id = val.Split("=")(0)
                                Dim doctor_name = val.Split("=")(1)
                                frm.preload_emp_id = doctor_id
                                frm.txtDoctorName.Text = doctor_name
                            End If
                            frm.Tag = "DrOpView"
                            frm.WindowState = FormWindowState.Maximized
                            frm.Show()
                            frm.btnSearch.PerformClick()
                        Else
                            Dim frm As New frm療程記錄表(record_id)
                            frm.NavigateToRecordItemId = record_item_id
                            orderItems = Nothing
                            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                            End If
                        End If
                    ElseIf err_type.Contains("設定檢查") Then
                        If Not Emp.Permission("CommConfig", Emp.enuPermissionType.enable_access, False) Then
                            MessageBox.Show("你無權進入設定介面", "系統提示", MessageBoxButtons.OK)
                            Exit Sub
                        End If

                        Dim frm = New frmCommConfig
                        frm.Tag = "CommConfig"
                        frm.WindowState = FormWindowState.Maximized
                        frm.Show()
                    ElseIf err_type.Contains("組合檢查") Then
                        Dim frm As New frm修改療程組合
                        orderItems = Nothing
                        frm.record_id = record_id
                        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        End If
                    End If
                End If
        End Select


    End Sub

    Function CheckTherapryStatus(ByVal dr As UltraGridRow) As Boolean
        If dr.Cells("therapy_status").Value = "TU" Then
            Factory.ShowBalloonTip("療程未預約" & vbCrLf & "不可作修改")
            Return False
        ElseIf dr.Cells("therapy_status").Value = "TA" Then
            Factory.ShowBalloonTip("預約未確認" & vbCrLf & "不可作修改")
            Return False
        End If
        Return True
    End Function

    Public Sub ShowTherapyHistory(ByVal cust_id As String)
        SearchOrders(cust_id)
        Me.Show(My.Forms.main)
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        e.Row.Expanded = Not e.Row.Expanded
    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        'If e.Row.ParentRow Is Nothing Then
        '    If e.Row.GetCellValue("is_closed") IsNot DBNull.Value AndAlso e.Row.GetCellValue("is_closed") Then
        '        e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.FromArgb(255, 128, 128, 128)
        '    Else
        '        e.Row.Cells("btnStatus").ButtonAppearance.ForeColor = Color.Black
        '    End If
        'ElseIf e.Row.ParentRow IsNot Nothing Then
        '    Select Case e.Row.Band.Key
        '        Case "ord010_items"
        '            If e.Row.Cells("heal_detail_no").Value Is DBNull.Value Then
        '                Exit Sub
        '            End If
        '            'Dim heal_detail_no As String = e.Row.Cells("heal_detail_no").Value
        '            'Dim log_type As String = CType(e.Row.Tag, ord010_item).log_type
        '            'Dim laser = e.Row.Cells("laser_count")
        '            'Dim niddle = e.Row.Cells("niddle_count")
        '            'Dim micro = e.Row.Cells("micro_count")
        '            'Dim disfat = e.Row.Cells("disfat_count")
        '            'Dim operate = e.Row.Cells("operate_count")

        '            'laser.Hidden = True
        '            'niddle.Hidden = True
        '            'micro.Hidden = True
        '            'operate.Hidden = True
        '            'disfat.Hidden = True
        '            'Select Case log_type
        '            '    Case "L"
        '            '        laser.Hidden = False
        '            '    Case "N"
        '            '        niddle.Hidden = False
        '            '    Case "M"
        '            '        micro.Hidden = False
        '            '    Case "D", "O"
        '            '        operate.Hidden = False
        '            'End Select

        '    End Select

        'End If
    End Sub

    Private Sub bwLoadingSubItems_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadingSubItems.DoWork

    End Sub

    Sub LoadSubItems(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim order_num As String = dr.Cells("order_num").Value

        orderItems = BeautyBase.OrderFactory.GetOrd010_ItemsByOrderNum(order_num)
        'prodItems = BeautyBase.OrderFactory.GetProdOrderItems(order_num)
        'orderPayments = BeautyBase.OrderFactory.GetPaymentByOrderNum(order_num).OrderByDescending(Function(p) p.create_date).ToList()
    End Sub

    Delegate Sub deleReturnToMain(ByVal dr As UltraGridRow)
    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadingSubItems.RunWorkerCompleted
        Dim dr As UltraGridRow = e.Result
        BeginInvoke(Sub()
                        LoadingSubItemsBackToMain(dr)
                    End Sub)
    End Sub

    Sub LoadingSubItemsBackToMain(ByVal gr As UltraGridRow)
        Try
            Dim dr As UltraDataRow = Nothing
            dr = gr.ListObject
            dr.GetChildRows("ord010_items").Clear()
            Dim lst = orderItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList
            dr.GetChildRows("ord010_items").SetCount(lst.Count)
            Dim heal_detail_no As String = ""
            For i As Integer = 0 To lst.Count - 1
                Dim grr = gr.ChildBands("ord010_items").Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                With grr
                    .Tag = lst(i)
                    drr.Tag = lst(i)

                    .Cells("pkey").Value = lst(i).pkey
                    .Cells("heal_detail_no").Value = lst(i).heal_detail_no
                    .Cells("sale_method").Value = lst(i).sale_type_name
                    heal_detail_no = lst(i).heal_detail_no
                    .Cells("master_name").Value = lst(i).master_name
                    .Cells("item_name").Value = lst(i).item_name
                    .Cells("detail_name").Value = lst(i).full_name
                    '.Cells("sale_method").Value = lst(i).sale_method
                    If Not lst(i).qty.HasValue Then
                        lst(i).qty = 0
                    End If
                    .Cells("qty").Value = lst(i).qty
                    .Cells("unit").Value = lst(i).unit
                    .Cells("use_unit").Value = lst(i).use_unit
                    .Cells("used_qty").Value = String.Format("{0} {1}", lst(i).therapy_used_qty, lst(i).use_unit)

                    .Cells("record").Value = String.Format("{0} 筆", lst(i).record_count)
                    If lst(i).record_id.HasValue Then
                        .Cells("record_id").Value = lst(i).record_id
                        .Cells("EditCombo").Hidden = False
                        .Cells("EditCombo").Value = "變更組合"
                    Else
                        .Cells("EditCombo").Hidden = True
                        .Cells("EditCombo").Value = ""
                    End If
                    If lst(i).update_date.HasValue Then
                        .Cells("update_date").Value = lst(i).update_date.Value.ToString("yyyy年MM月dd日")
                        .Cells("update_date").ToolTipText = lst(i).update_date.Value.ToString("yyyy年MM月dd日HH:mm:ss")
                    End If


                    If lst(i).sale_price.HasValue Then
                        .Cells("sale_price").Value = lst(i).sale_price
                    End If
                    If lst(i).discount.HasValue Then
                        .Cells("discount").Value = lst(i).discount
                    End If

                    .Cells("btnPhoto").Value = lst(i).photo_track

                    .Cells("lblBalance").Value = String.Format("{0} {1}", lst(i).therapy_balance, lst(i).use_unit)

                    .Cells("therapy_status").Value = lst(i).therapy_status
                    .Cells("therapy_status_descr").Value = lst(i).therapy_status
                    .Cells("record_status").Value = lst(i).record_status

                    If Not lst(i).shared_payment.HasValue Then
                        lst(i).shared_payment = 0
                    End If
                    .Cells("shared_payment").Value = lst(i).shared_payment

                    .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                    .Update()
                    If lst(i).ckey.HasValue Then
                        Dim ckey As Guid = lst(i).ckey
                        .Appearance.BackColor = GetCombinedTherapyColor()
                        Dim citemList = orderItems.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = ckey).ToList

                        CType(.ListObject, UltraDataRow).GetChildRows("citems").Clear()
                        CType(.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
                        For j As Integer = 0 To citemList.Count - 1
                            'Dim grr = .ChildBands("citems").Rows(j)
                            Dim cgr = .ChildBands("citems").Rows(j)
                            cgr.Tag = citemList(j)
                            Dim cdr As UltraDataRow = cgr.ListObject
                            cdr.Tag = citemList(j)
                            cgr.Cells("pkey").Value = citemList(j).pkey
                            cgr.Cells("parent_ckey").Value = citemList(j).parent_ckey
                            cgr.Cells("ord_pkey").Value = citemList(j).ord_pkey
                            cgr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                            cgr.Cells("detail_name").Value = citemList(j).detail_full_name
                            cgr.Cells("unit").Value = citemList(j).unit
                            cgr.Cells("record").Value = String.Format("{0} 筆", 0)

                            'cgr.Cells("log_type").Value = Treatment.instance.GetLogTypeDescr(citemList(j).log_type)
                            Dim balance As Double
                            'log_type = citemList(j).log_type

                            cgr.Cells("laser_count").Hidden = True
                            cgr.Cells("niddle_count").Hidden = True
                            cgr.Cells("micro_count").Hidden = True
                            cgr.Cells("operate_count").Hidden = True


                            cgr.Cells("count_balance").Value = balance
                            cgr.Cells("therapy_status").Value = citemList(j).therapy_status_descr

                            cgr.Update()
                        Next
                    Else
                        .Appearance.BackColor = Color.Transparent
                    End If
                End With
            Next

            'LoadProdItemsGrid(gr)
            'LoadPaymentGrid(gr)

            pb.Hide()
        Catch ex As Exception
        Finally
            'pb.HideProgressBar()
        End Try

    End Sub

    Sub LoadProdItemsGrid(gr As UltraGridRow)
        Dim dr As UltraDataRow = gr.ListObject
        dr.GetChildRows("ord020_items").Clear()
        dr.GetChildRows("ord020_items").SetCount(prodItems.Count)
        For i As Integer = 0 To prodItems.Count - 1
            Dim drC = gr.ChildBands("ord020_items").Rows(i)
            drC.Tag = prodItems(i)
            With prodItems(i)
                drC.Cells("pkey").Value = .pkey
                drC.Cells("orderP_num").Value = .orderP_num
                drC.Cells("prod_name").Value = .prod_name
                drC.Cells("prod_no").Value = .prod_no
                drC.Cells("prod_spec").Value = .prod_spec
                drC.Cells("prod_unit").Value = .prod_unit
                drC.Cells("qty").Value = .qty
                drC.Cells("unit_price").Value = .unit_price

                If Not .shared_payment.HasValue Then
                    .shared_payment = 0
                End If
                drC.Cells("shared_payment").Value = .shared_payment

                drC.Update()
            End With
        Next
    End Sub

    Sub LoadPaymentGrid(gr As UltraGridRow)
        Dim dr As UltraDataRow = gr.ListObject

        dr.GetChildRows("payments").Clear()
        dr.GetChildRows("payments").SetCount(orderPayments.Count)
        For i As Integer = 0 To orderPayments.Count - 1
            Dim grC = gr.ChildBands("payments").Rows(i)
            Dim drC As UltraDataRow = grC.ListObject
            grC.Tag = orderPayments(i)
            drC.Tag = orderPayments(i)
            With orderPayments(i)
                grC.Cells("payment_type").Value = .payment_descr
                grC.Cells("payment_date").Value = .create_date.Value.ToString("yyyy年MM月dd日")
                grC.Cells("create_user").Value = .create_name
                grC.Cells("amount").Value = .amount
                grC.Update()
            End With
        Next
    End Sub

    Private Sub bwSearch_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwSearch.DoWork
        RecList = BeautyBase.OrderFactory.Get療程項目一致性檢查(date_from, date_end, user_name)
    End Sub

    Private Sub bwSearch_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwSearch.RunWorkerCompleted
        BeginInvoke(Sub()
                        SearchBackToMain()
                    End Sub)
    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange

    End Sub

    Private Sub grdResult_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdResult.InitializeLayout

    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint

    End Sub


    Private Sub btnAddCombo_Click(sender As Object, e As EventArgs)
        If grdResult.ActiveRow IsNot Nothing Then
            Dim order_num As String = ""
            If grdResult.ActiveRow.Band.Key = "ord010" Then
                Dim dc As ord010 = grdResult.ActiveRow.Tag
                order_num = dc.order_num
            ElseIf grdResult.ActiveRow.Band.Key = "ord010_items" Then
                Dim dc As ord010_item = grdResult.ActiveRow.Tag
                order_num = dc.orderH_num
            End If

            If Not bwAddCombo.IsBusy Then
                pb.ShowLoadingBar()
                bwAddCombo.RunWorkerAsync(order_num)
            End If
        End If
    End Sub

    Private Sub bwAddCombo_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwAddCombo.DoWork
        Dim order_num As String = e.Argument
        orderItems = BeautyBase.OrderFactory.GetOrd010_ItemsByOrderNum(order_num)

    End Sub

    Private Sub bwAddCombo_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwAddCombo.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst = orderItems.Where(Function(p) Not p.record_id.HasValue).ToList()
                        If lst.Count = 0 Then
                            MessageBox.Show(LangTo("目前沒有療程項目可建立組合療程"), LangTo("系統提示"), MessageBoxButtons.OK)
                            Exit Sub
                        End If

                        Dim frm As New frm新增療程組合
                        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                            If grdResult.ActiveRow IsNot Nothing Then
                                If grdResult.ActiveRow.Band.Key = "ord010" Then
                                    grdResult.ActiveRow.Expanded = False
                                    grdResult.ActiveRow.Expanded = True
                                ElseIf grdResult.ActiveRow.Band.Key = "ord010_items" Then
                                    grdResult.ActiveRow.ParentRow.Expanded = False
                                    grdResult.ActiveRow.ParentRow.Expanded = True
                                End If
                            End If
                        End If
                    End Sub)
    End Sub

    Private Sub btnClearCust_Click(sender As Object, e As EventArgs)
        txtCustName.Text = String.Empty
        txtCustName.Tag = Nothing
    End Sub



    Private Sub Frm療程記錄_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdResult.Focused Then
                    If grdResult.ActiveRow IsNot Nothing Then
                        Dim gr = grdResult.ActiveRow
                        Select Case gr.Band.Key
                            Case "ord010"
                                gr.Expanded = Not gr.Expanded
                        End Select
                    End If
                Else
                    btnSearch.PerformClick()

                End If
        End Select
    End Sub



    Private Sub btnReset_Click(sender As Object, e As EventArgs)
        txtCustName.Text = String.Empty
        txtCustName.Tag = Nothing
        txtRecordUser.Text = String.Empty
        txtRecordUser.Tag = Nothing
        cbxRecordStatus.Value = String.Empty
        cbxTherapyStatus.Value = String.Empty
    End Sub

    Private Sub btnRecordUser_Click(sender As Object, e As EventArgs)
        Dim frm As New Selectors.EmployeeSelectWithPosition
        Dim emp_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnRows.Count > 0 Then
                Dim emp = frm.returnRows(0)
                emp_id = emp.emp_id
                txtRecordUser.Text = emp.emp_name
                txtRecordUser.Tag = emp
            End If
        End If
    End Sub



    'Private Sub btnRemoveUser_Click(sender As Object, e As EventArgs) Handles btnRemoveUser.Click
    '    txtUser.Text = String.Empty
    '    txtUser.Tag = Nothing

    '    'If RecList IsNot Nothing Then
    '    '    btnSearch.PerformClick()
    '    'End If
    'End Sub

    Private Sub btnAddUser_Click(sender As Object, e As EventArgs) Handles btnAddUser.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList As New List(Of String)
        frm.positionList = posList
        frm.ExcludeList = New String() {"系統管理員"}.ToList
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnRows IsNot Nothing Then
                Dim empIns = frm.returnRows(0)
                Dim emp_id = empIns.emp_id

                txtUser.Text = empIns.emp_name
                txtUser.Tag = empIns

                If RecList IsNot Nothing Then
                    btnSearch.PerformClick()
                End If
            End If
        End If
    End Sub

    Private Sub btnRemoveUser_Click(sender As Object, e As EventArgs) Handles btnRemoveUser.Click
        txtUser.Text = String.Empty
        txtUser.Tag = Nothing
    End Sub
End Class