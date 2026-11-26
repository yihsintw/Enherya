Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL

Public Class frm手術確認單建立
    Public Property IsDataDirty As Boolean = False
    Public Property doctorList() As New List(Of record_item_doctor)
    Public Property nurseList() As New List(Of record_item_nurse)

    Public Property app_code As String = ""
    Public existItems As List(Of String) = Nothing
    Private _positionList As List(Of String)
    Private _ProdRecords As List(Of prod_record)
    Public Property ProdRecords() As List(Of prod_record)
        Get
            Return _ProdRecords
        End Get
        Set(ByVal value As List(Of prod_record))
            _ProdRecords = value
        End Set
    End Property

    Private _returnRows As List(Of prod_record)
    Public Property returnRows() As List(Of prod_record)
        Get
            Return _returnRows
        End Get
        Set(ByVal value As List(Of prod_record))
            _returnRows = value
        End Set
    End Property

    Private _ReceiveItems As List(Of record_item_prod)
    Public Property ReceiveItems() As List(Of record_item_prod)
        Get
            Return _ReceiveItems
        End Get
        Set(ByVal value As List(Of record_item_prod))
            _ReceiveItems = value
        End Set
    End Property

    Private Sub EmployeeSelectWithPosition_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub InitLoad()
        dtpSurgicalDate.Value = DateTime.Now
        txtOrderNum.Focus()
        lblApplicant.Text = $"{CurrentUser.instance.LoginInfo.emp_name}"


        'If Not bwLoad.IsBusy Then
        '    pb.ShowLoadingBar()
        '    bwLoad.RunWorkerAsync()
        'End If

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "qty"
                Dim dc As prod_record = e.Cell.Row.Tag
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.qty = e.Cell.Value
                Else
                    dc.qty = Nothing
                End If
        End Select
    End Sub



    Private Sub grdEmpList_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        'If grdResult.ActiveRow IsNot Nothing Then
        '    returnRows = New List(Of practitioner_service)
        '    returnRows.Add(grdResult.ActiveRow.Tag)
        '    DialogResult = Windows.Forms.DialogResult.OK
        'End If
    End Sub

    Dim empList As List(Of empp010)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        ProdRecords = Treatment.instance.GetProdRecords(record_item_id)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim lst = ProdRecords
                        If ReceiveItems IsNot Nothing Then
                            For Each item In lst
                                Dim prod_name As String = item.prod_name
                                Dim prod_spec As String = item.prod_spec
                                Dim prod_unit As String = item.prod_unit

                                Dim qry = ReceiveItems.Where(Function(p) p.prod_name = prod_name AndAlso
                                                                 p.prod_spec = prod_spec AndAlso
                                                                 p.prod_unit = prod_unit).FirstOrDefault
                                If qry IsNot Nothing Then
                                    item.qty = qry.qty
                                End If
                            Next
                        End If
                        'dsProdRecord.Rows.Clear()
                        'dsProdRecord.Rows.SetCount(lst.Count)
                        'For i As Integer = 0 To lst.Count - 1
                        '    Dim gr = grdResult.Rows(i)
                        '    Dim dr As UltraDataRow = gr.ListObject
                        '    Dim em = lst(i)
                        '    gr.Tag = em
                        '    dr.Tag = em

                        '    gr.Cells("prod_name").Value = em.prod_name
                        '    gr.Cells("prod_unit").Value = em.prod_unit
                        '    gr.Cells("prod_spec").Value = em.prod_spec
                        '    gr.Cells("prod_no").Value = em.prod_no
                        '    If em.qty.HasValue Then
                        '        gr.Cells("qty").Value = em.qty
                        '    End If
                        '    gr.Update()
                        'Next
                        'grdResult.DisplayLayout.Bands(0).Columns("prod_name").SortIndicator = SortIndicator.Ascending
                        'grdResult.Update()

                        If lst.Count = 0 Then
                            MessageBox.Show("搜尋不到可用資訊", "系統提示", MessageBoxButtons.OK)
                            Me.Close()
                        End If
                    End Sub)
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "確認選取項目"
                'grdResult.PerformAction(UltraGridAction.ExitEditMode)

                returnRows = New List(Of prod_record)
                For Each item In ProdRecords
                    If item.qty.HasValue AndAlso item.qty.Value > 0 Then
                        returnRows.Add(item)
                    End If
                Next
                Me.DialogResult = Windows.Forms.DialogResult.OK
                Me.Close()
            Case "關閉"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs)
        'Dim selectedItems = grdResult.Rows.Where(Function(p) p.Cells("is_checked").Value = True).ToList()
        'If selectedItems.Count > 0 Then
        '    UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = True
        'Else
        '    UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = False
        'End If
    End Sub
    Private _record_item_id As Integer
    Public Property record_item_id() As Integer
        Get
            Return _record_item_id
        End Get
        Set(ByVal value As Integer)
            _record_item_id = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()


    End Sub
    Public Property OrderNum As String
    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        FindOrder()

    End Sub

    Public Property SurgicalDate As Date
    Sub FindOrder()
        OrderNum = txtOrderNum.Text

        If String.IsNullOrEmpty(OrderNum) Then
            MessageBox.Show("訂單號碼必須填寫", "系統提示", MessageBoxButtons.OK)
            txtOrderNum.Focus()
            Exit Sub
        End If

        If Not bwLoadOrder.IsBusy Then
            pb.ShowLoadingBar()
            dsDoctor.Rows.Clear()
            dsNurse.Rows.Clear()
            dsRecords.Rows.Clear()
            btnGenOpConfirm.Enabled = False


            bwLoadOrder.RunWorkerAsync()
        End If
    End Sub
    Public Property OrderList As List(Of ord010)
    Public Property OrderItem As ord010
    Private Sub bwLoadOrder_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadOrder.DoWork
        Dim rs As New ReturnStatus
        'OrderItem = OrderFactory.GetOrderByOrderNum(OrderNum)

        OrderList = BeautyBase.OrderFactory.SearchTreatmentRecord(OrderNum _
                                                                , "" _
                                                                , "" _
                                                                , "" _
                                                                , Nothing _
                                                                , Nothing)

        rs.IsSuccess = True
        If OrderList.Count = 0 Then
            rs.IsSuccess = False
            rs.message = $"查無此訂單號碼 [{OrderNum}]" ' 
        ElseIf OrderList.Count > 1 Then
            rs.IsSuccess = False
            rs.message = $"找到超過一筆以上的訂單號碼 [{OrderNum}]" ' String.Format("找到超過一筆以上的訂單號碼 [{0}]", OrderNum)
        End If

        e.Result = rs
    End Sub

    Private Sub bwLoadOrder_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadOrder.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Try
                            doctorList.Clear()
                            nurseList.Clear()


                            If Not rs.IsSuccess Then
                                pb.Hide()
                                Throw New Exception(rs.message)
                            End If
                            OrderItem = OrderList.FirstOrDefault()

                            LoadOrderContext()
                            LoadOrderList()
                            pb.Hide()
                            txtOrderNum.Text = String.Empty
                            txtOrderNum.Focus()

                            pnlExecuteStaff.Enabled = True
                        Catch ex As Exception
                            pnlExecuteStaff.Enabled = False

                            MessageBox.Show(ex.Message, "錯誤警告", MessageBoxButtons.OK)
                            txtOrderNum.Text = String.Empty
                            txtOrderNum.Focus()
                        End Try



                    End Sub)
    End Sub

    Sub LoadOrderContext()

        lblCustName.Text = OrderItem.cust_name
        lblEmpName.Text = OrderItem.create_name
        lblOrderDate.Text = OrderItem.create_date.ToString("yyyy年MM月dd日")
    End Sub

    Sub LoadOrderList()
        Try
            Dim lst = OrderList

            dsRecords.Rows.Clear()
            dsRecords.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim item = lst(i)
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                With item
                    gr.Tag = item
                    dr.Tag = item

                    gr.Cells("pkey").Value = .pkey
                    gr.Cells("order_num").Value = .order_num
                    gr.Cells("cust_id").Value = .cust_id
                    gr.Cells("cust_name").Value = .cust_name
                    gr.Cells("phone_afterservice").Value = .phone_afterservice
                    gr.Cells("photoshot_compare").Value = .photoshot_compare
                    gr.Cells("item_count").Value = .item_count

                    gr.Cells("sale_price").Value = .payable_amount
                    gr.Cells("payment").Value = .payment
                    gr.Cells("balance").Value = .balance

                    'gr.Cells("is_paidoff").Value = .is_paidoff
                    gr.Cells("create_name").Value = .create_name
                    gr.Cells("create_date").Value = .create_date.ToString("yyyy/MM/dd")
                    gr.Cells("pay_date").Value = .date_range

                    gr.Cells("therapy_status").Value = .therapy_status

                    gr.Cells("record_status").Value = .record_status
                    gr.Cells("shared_payment").Value = .shared_payment

                    gr.Update()

                End With
            Next
            pb.Hide()
            grdResult.DisplayLayout.Bands(0).Columns("create_date").SortIndicator = SortIndicator.Ascending
            If grdResult.Rows.Count >= 1 Then
                grdResult.Focus()
                grdResult.Rows(0).Activated = True
                If grdResult.Rows.Count = 1 Then
                    grdResult.ActiveRow.Expanded = True
                End If
            End If
            'Catch ex As Exception
        Finally
            'pb.HideProgressBar()

        End Try



    End Sub



    Private Sub frm手術確認單建立_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                FindOrder()
        End Select
    End Sub

    Private Sub frm手術確認單建立_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "ord010", "ord010_items"
                If Not e.Row.Expanded Then
                    grdResult.Rows.CollapseAll(True)
                End If
                e.Row.Expanded = Not e.Row.Expanded
        End Select
    End Sub

    Private Sub grdResult_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        'LoadSubItems(e.Row)
        Select Case e.Row.Band.Key
            Case "ord010"
                If Not bwLoadingSubItems.IsBusy Then
                    pb.ShowLoadingBar("載入訂單明細項目中")
                    'pb.ShowProgressBar()
                    bwLoadingSubItems.RunWorkerAsync(e.Row)
                Else
                    e.Cancel = True
                End If
        End Select
    End Sub

    Public Property OrderItems As List(Of ord010_item)
    Private Sub bwLoadingSubItems_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadingSubItems.DoWork
        LoadSubItems(e.Argument)
        e.Result = e.Argument
    End Sub

    Sub LoadSubItems(ByVal dr As UltraGridRow)
        Dim pkey As Guid = dr.Cells("pkey").Value
        Dim order_num As String = dr.Cells("order_num").Value

        OrderItems = BeautyBase.OrderFactory.Get療程記錄項目(order_num)
    End Sub

    Private Sub bwLoadingSubItems_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadingSubItems.RunWorkerCompleted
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
            Dim lst = OrderItems.Where(Function(p) Not p.parent_ckey.HasValue).ToList
            dr.GetChildRows("ord010_items").SetCount(lst.Count)
            Dim heal_detail_no As String = ""
            For i As Integer = 0 To lst.Count - 1
                Dim grr = gr.ChildBands("ord010_items").Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                With grr
                    .Cells("chk_select").Value = False

                    .Tag = lst(i)
                    drr.Tag = lst(i)

                    .Cells("pkey").Value = lst(i).pkey
                    .Cells("heal_detail_no").Value = lst(i).heal_detail_no
                    Dim sale_method As String = lst(i).sale_type_name
                    If lst(i).parent_pkey.HasValue Then
                        sale_method = String.Format("子項-{0}", sale_method)
                    End If
                    .Cells("sale_method").Value = sale_method

                    heal_detail_no = lst(i).heal_detail_no
                    .Cells("master_name").Value = lst(i).master_name
                    .Cells("item_name").Value = lst(i).item_name
                    .Cells("detail_name").Value = lst(i).full_name
                    '.Cells("sale_method").Value = lst(i).sale_method
                    .Cells("unit").Value = lst(i).unit
                    If lst(i).sale_price.HasValue Then
                        .Cells("sale_price").Value = lst(i).sale_price
                    End If
                    If lst(i).discount.HasValue Then
                        .Cells("discount").Value = lst(i).discount
                    End If
                    .Cells("shared_payment").Value = lst(i).shared_payment
                    If lst(i).line_item.HasValue Then
                        .Cells("line_item").Value = lst(i).line_item
                    End If
                    If lst(i).parent_line_item.HasValue Then
                        .Cells("parent_line_item").Value = lst(i).parent_line_item
                        .Cells("parent_line_item").Appearance.BackColor = Color.FromArgb(255, 255, 224, 224)
                    End If

                    Select Case sale_method
                        Case "活動套組"
                            .Cells("record_status").Hidden = True
                            .Cells("EditCombo").Hidden = True
                            .Appearance.BackColor = Color.FromArgb(255, 224, 255, 224)

                            .Cells("chk_select").Hidden = True
                        Case Else
                            .Cells("total_use_qty").Value = String.Format("{0} {1}", lst(i).total_use_qty, lst(i).use_unit)
                            .Cells("available_use_qty").Value = String.Format("{0} {1}", lst(i).available_use_qty, lst(i).use_unit)

                            Dim opNos As String() = {"01", "02"}
                            If opNos.Contains(lst(i).heal_no) Then
                                .Cells("chk_select").Hidden = False

                                If lst(i).available_use_qty > 0 Then
                                    .Cells("chk_select").Activation = Activation.AllowEdit
                                    .Cells("available_use_qty").Appearance.BackColor = Drawing.Color.Transparent
                                Else
                                    .Cells("chk_select").Activation = Activation.Disabled
                                    .Cells("available_use_qty").Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 192, 192)
                                End If
                            Else
                                .Cells("chk_select").Hidden = True
                            End If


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

                            .Cells("lblBalance").Value = String.Format("{0} {1}", lst(i).therapy_balance, lst(i).use_unit)

                            .Cells("therapy_status").Value = lst(i).therapy_status
                            .Cells("therapy_status_descr").Value = lst(i).therapy_status
                            .Cells("record_status").Value = lst(i).record_status

                            If Not lst(i).shared_payment.HasValue Then
                                lst(i).shared_payment = 0
                            End If

                            .Appearance.BackColor = Color.Transparent

                            If lst(i).parent_pkey.HasValue Then
                                Dim parent_pkey = lst(i).parent_pkey.Value
                                Dim parent_item = OrderItems.Where(Function(p) p.pkey = parent_pkey).FirstOrDefault
                                If parent_item IsNot Nothing Then
                                    Dim sale_price = parent_item.sale_price
                                    Dim shared_payment = parent_item.shared_payment
                                    If sale_price <> shared_payment Then
                                        '.Cells("EditCombo").Activation = Activation.Disabled
                                        .Cells("EditCombo").ButtonAppearance.BackColor = Color.FromArgb(255, 204, 204, 204)
                                        .Cells("EditCombo").ToolTipText = "收款分配尚未收足額(應收金額<>收款分配)"

                                        '.Cells("record_status").Activation = Activation.Disabled
                                        .Cells("record_status").ButtonAppearance.BackColor = Color.FromArgb(255, 204, 204, 204)
                                        .Cells("record_status").ToolTipText = "收款分配尚未收足額(應收金額<>收款分配)"
                                    End If
                                End If
                            End If
                    End Select

                    .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                    .Update()
                End With
            Next

            'LoadProdItemsGrid(gr)
            'LoadPaymentGrid(gr)


        Catch ex As Exception
        Finally
            pb.Hide()
            'pb.HideProgressBar()
        End Try

    End Sub

    Private Sub btnAddDoctor_Click(sender As Object, e As EventArgs) Handles btnAddDoctor.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList As New List(Of String)
        posList.Add("醫生")
        frm.positionList = posList
        frm.existItems = doctorList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Select(Function(p) p.doctor_id).ToList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            Dim emp_id = emp.emp_id
            Dim emp_name = emp.emp_name
            If doctorList.Where(Function(p) p.doctor_id = emp_id AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).Any Then
                MessageBox.Show(LangTo(String.Format("[{0}]已經存在", emp_name)), LangTo("重覆提示"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newInst As New record_item_doctor
            newInst = New record_item_doctor
            newInst.doctor_item_id = Guid.NewGuid
            newInst.doctor_id = emp_id
            newInst.doctor_name = emp.emp_name
            newInst.create_time = DateTime.Now
            newInst.create_user = CurrentUser.instance.LoginInfo.emp_name
            newInst.RecordState = BaseBeauty.enuRecordState.Inserted
            doctorList.Add(newInst)

            LoadDoctorGrid()

            IsDataDirty = True

            'UpdateButtonStatus()
        End If
    End Sub

    Private Sub btnRemoveDoctor_Click(sender As Object, e As EventArgs) Handles btnRemoveDoctor.Click
        If grdDoctor.Selected.Rows.Count > 0 Then
            grdDoctor.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub btnAddNurse_Click(sender As Object, e As EventArgs) Handles btnAddNurse.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.MultipleSelect)
        Dim posList As New List(Of String)
        posList.Add("護士")
        frm.positionList = posList
        frm.existItems = nurseList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Select(Function(p) p.nurser_id).ToList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emps = frm.returnRows
            For Each emp In emps
                Dim emp_id = emp.emp_id
                Dim emp_name = emp.emp_name
                If nurseList.Where(Function(p) p.nurser_id = emp_id AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).Any Then
                    Continue For
                End If
                Dim newInst As New record_item_nurse
                newInst.nurse_item_id = Guid.NewGuid

                newInst.nurser_id = emp_id
                newInst.nurse_name = emp.emp_name
                newInst.create_time = DateTime.Now
                newInst.create_user = CurrentUser.instance.LoginInfo.emp_name
                newInst.RecordState = BaseBeauty.enuRecordState.Inserted
                nurseList.Add(newInst)
            Next

            LoadNurseGrid()
            IsDataDirty = True

            'UpdateButtonStatus()
        End If
    End Sub

    Private Sub btnRemoveNurse_Click(sender As Object, e As EventArgs) Handles btnRemoveNurse.Click
        Dim grd As UltraGrid = grdNurse
        If grd.Selected.Rows.Count > 0 Then
            grd.DeleteSelectedRows(False)
        End If
    End Sub


    Sub LoadDoctorGrid()
        dsDoctor.Rows.Clear()
        Dim lst = doctorList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsDoctor.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdDoctor.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("doctor_name", lst(i).doctor_name)
            gr.Update()
        Next
    End Sub

    Sub LoadNurseGrid()
        dsNurse.Rows.Clear()
        Dim lst = nurseList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsNurse.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdNurse.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("emp_name", lst(i).nurse_name)
            gr.Update()
        Next
    End Sub

    Private Sub grdDoctor_Paint(sender As Object, e As PaintEventArgs) Handles grdDoctor.Paint
        If doctorList.Count > 0 Then
            btnRemoveDoctor.Enabled = True
        Else
            btnRemoveDoctor.Enabled = False
        End If
    End Sub

    Private Sub grdNurse_Paint(sender As Object, e As PaintEventArgs) Handles grdNurse.Paint
        If nurseList.Count > 0 Then
            btnRemoveNurse.Enabled = True
        Else
            btnRemoveNurse.Enabled = False
        End If
    End Sub

    Private Sub grdDoctor_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdDoctor.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            For Each gr In e.Rows
                doctorList.Remove(gr.Tag)
            Next
        End If
    End Sub

    Private Sub grdNurse_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdNurse.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            For Each gr In e.Rows
                nurseList.Remove(gr.Tag)
            Next
        End If
    End Sub

    Private Sub grdResult_Paint_1(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        Dim selectedItemsCount As Integer = GetSelectedItems.Count
        If selectedItemsCount > 0 Then
            pnlExecuteStaff.Enabled = True
            btnGenOpConfirm.Enabled = True
            btnGenOpConfirm.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 153, 153)
        Else
            pnlExecuteStaff.Enabled = False
            btnGenOpConfirm.Enabled = False
            btnGenOpConfirm.Appearance.BackColor = Drawing.Color.LightGray '.FromArgb(255, 255, 153, 153)
        End If

        btnGenOpConfirm.Text = $"產生手術確認單 (已選取 {selectedItemsCount} 手術項目)"
    End Sub

    Function GetSelectedItems() As List(Of UltraGridRow)
        Dim selectedRows As New List(Of UltraGridRow)
        For Each gr In grdResult.Rows

            For Each grr In gr.ChildBands("ord010_items").Rows
                If grr.Cells("chk_select").Value Then
                    selectedRows.Add(grr)
                End If
            Next
        Next
        Return selectedRows
    End Function

    Private Sub grdResult_CellChange(sender As Object, e As CellEventArgs) Handles grdResult.CellChange
        Select Case e.Cell.Column.Key
            Case "chk_select"
                e.Cell.Row.Update()
                grdResult.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub



    Private Sub bwGenOpConfirmSheet_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwGenOpConfirmSheet.DoWork
        'Dim selectedItems As List(Of ord010_item) = e.Argument
        'Dim rs As ReturnStatus = ReportFactory.instance.產生手術確認單(OrderItem, selectedItems, doctorList, nurseList)

        'e.Result = rs
    End Sub

    Private Sub bwGenOpConfirmSheet_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwGenOpConfirmSheet.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("手術確認單已產生")
                        Else
                            MessageBox.Show(rs.message, "錯誤訊息", MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub

    Private Sub btnGenOpConfirm_Click(sender As Object, e As EventArgs) Handles btnGenOpConfirm.Click

        Dim lst = GetSelectedItems()
        Dim selectedOrd010Items As New List(Of ord010_item)
        For Each gr In lst
            selectedOrd010Items.Add(gr.Tag)
        Next

        SurgicalDate = dtpSurgicalDate.Value

        Dim rpt As New SurgicalVerificationViewer()
        OrderItem.update_date = SurgicalDate
        OrderItem.update_id = CurrentUser.instance.LoginInfo.emp_name

        rpt.LocOrder = OrderItem
        rpt.LocOrderItems = selectedOrd010Items
        rpt.SurgicalDate = SurgicalDate
        rpt.DoctorList = IIf(doctorList Is Nothing, New List(Of record_item_doctor), doctorList)
        rpt.NurseList = IIf(nurseList Is Nothing, New List(Of record_item_nurse), nurseList)

        rpt.Show()

        'If Not bwGenOpConfirmSheet.IsBusy Then
        '    pb.ShowLoadingBar("產生手術確認單... ")

        '    bwGenOpConfirmSheet.RunWorkerAsync(selectedOrd010Items)
        'End If
    End Sub
End Class


