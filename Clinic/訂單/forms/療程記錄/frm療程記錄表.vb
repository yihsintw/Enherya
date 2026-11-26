Public Class frm療程記錄表
#Region "Properties"
    Enum enuFormMode
        記錄療程
        審核記錄
    End Enum

    Public Property clickedItem As ord010_item = Nothing
    Public Shared VolumeUnits As List(Of sys_volume_unit) = Nothing

    Private _FormMode As enuFormMode = enuFormMode.記錄療程
    Public Property FormMode() As enuFormMode
        Get
            Return _FormMode
        End Get
        Set(ByVal value As enuFormMode)
            _FormMode = value
        End Set
    End Property

    Private _record_id As Integer?
    Public Property record_id() As Integer?
        Get
            Return _record_id
        End Get
        Set(ByVal value As Integer?)
            _record_id = value
        End Set
    End Property

    Private _rec As record
    Public Property rec() As record
        Get
            Return _rec
        End Get
        Set(ByVal value As record)
            _rec = value
        End Set
    End Property

    Private _rec_items As List(Of record_item)
    Public Property rec_items() As List(Of record_item)
        Get
            Return _rec_items
        End Get
        Set(ByVal value As List(Of record_item))
            _rec_items = value
        End Set
    End Property

    Private _item_id As Guid?
    Public Property item_id() As Guid?
        Get
            Return _item_id
        End Get
        Set(ByVal value As Guid?)
            _item_id = value
        End Set
    End Property

    Public Property CommAnesthCostList As List(Of comm_AnesthCost)
#End Region

#Region "Constructors"
    Sub New()
        InitializeComponent()

    End Sub
    Sub New(itemId As Guid)
        Me.New
        item_id = itemId
    End Sub

    Sub New(recordId As Integer)
        Me.New
        record_id = recordId
    End Sub
#End Region

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "Review"
                Dim action = UltraToolbarsManager1.Tools(e.Tool.Key).Tag
                Dim reviewed As Boolean = False
                Select Case action
                    Case "CONFIRM"
                        reviewed = True
                    Case "CANCEL"
                        reviewed = False
                End Select
                If Not bwUpdateReview.IsBusy Then
                    pb.ShowLoadingBar(LangTo("更新審核狀態中"))
                    bwUpdateReview.RunWorkerAsync(reviewed)
                End If
            Case "ViewItem"
                sprCombo.Collapsed = Not sprCombo.Collapsed
            Case "關閉"
                Me.Close()
            Case "新增記錄"
                If lblUseBalance.Tag IsNot Nothing Then
                    Dim balance As Double = lblUseBalance.Tag
                    If balance <= 0 Then
                        MessageBox.Show("剩餘可消耗數量為 0, 不可再新增記錄單", "系統提示", MessageBoxButtons.OK)
                        Exit Sub
                    End If
                End If




                pnlContent.Controls.Clear()

                Dim uc As New uc療程記錄單(rec, Nothing, CommAnesthCostList)
                uc.OrderItems = OrderItems
                uc.RecItems = rec_items
                uc.Dock = DockStyle.Top
                AddHandler uc.OnAddNewItem_Completed, Sub(retItem As record_item)
                                                          rec_items.Add(retItem)
                                                          rec.update_user = retItem.update_user
                                                          rec.update_date = retItem.update_date

                                                          Dim gr = grdItems.Rows.Band.AddNew
                                                          Dim dr As UltraDataRow = gr.ListObject
                                                          gr.Tag = retItem
                                                          dr.Tag = retItem
                                                          dr.SetCellValue("record_item_id", retItem.record_item_id)
                                                          dr.SetCellValue("create_user", retItem.create_user)
                                                          dr.SetCellValue("create_date", retItem.create_time.Value.ToString("yyyy年MM月dd日"))
                                                          dr.SetCellValue("update_user", retItem.update_user)
                                                          If retItem.update_date.HasValue Then
                                                              dr.SetCellValue("update_date", retItem.update_date.Value.ToString("yyyy年MM月dd日"))
                                                          End If

                                                          dr.SetCellValue("qty", retItem.qty)
                                                          dr.SetCellValue("is_reviewed", retItem.is_reviewed)
                                                          dr.SetCellValue("review_user", retItem.review_user)
                                                          If retItem.review_date.HasValue Then
                                                              dr.SetCellValue("review_user", retItem.review_date.Value.ToString("yyyy年MM月dd日"))
                                                          End If

                                                          If retItem.execute_date.HasValue Then
                                                              dr.SetCellValue("execute_date", retItem.execute_date.Value.ToString("yyyy年MM月dd日"))
                                                          End If
                                                          dr.SetCellValue("execute_time", retItem.execute_time)
                                                          dr.SetCellValue("time_period", retItem.time_period)
                                                          dr.SetCellValue("total_hours", retItem.total_hours)
                                                          dr.SetCellValue("total_minutes", retItem.total_minutes)

                                                          If retItem.is_reviewed Then
                                                              gr.Cells("btnAction").Value = "耳消審核"
                                                              gr.Cells("btnAction").Tag = "cancel"
                                                          Else
                                                              gr.Cells("btnAction").Value = "審核確認"
                                                              gr.Cells("btnAction").Tag = "review"
                                                          End If
                                                          gr.Update()
                                                          If Not (grdItems.Selected.Rows.Count > 0 AndAlso grdItems.Selected.Rows(0).Index = gr.Index) Then
                                                              grdItems.Rows(gr.Index).Selected = True
                                                          End If

                                                          RefreshHeader()
                                                      End Sub

                AddHandler uc.OnModifyItem_Completed, Sub(retItem As record_item)
                                                          Dim record_item_id = retItem.record_item_id
                                                          Dim gr = grdItems.Rows.Where(Function(p) p.Cells("record_item_id").Value = record_item_id).FirstOrDefault
                                                          Dim dr As UltraDataRow = gr.ListObject
                                                          Dim dc As record_item = gr.Tag
                                                          dr.SetCellValue("create_user", retItem.create_user)
                                                          dr.SetCellValue("create_date", retItem.create_time)
                                                          dr.SetCellValue("update_user", retItem.update_user)
                                                          dr.SetCellValue("update_date", retItem.update_date)
                                                          dr.SetCellValue("qty", retItem.qty)

                                                          If retItem.execute_date.HasValue Then
                                                              dr.SetCellValue("execute_date", retItem.execute_date.Value.ToString("yyyy年MM月dd日"))
                                                          End If
                                                          dr.SetCellValue("execute_time", retItem.execute_time)
                                                          dr.SetCellValue("time_period", retItem.time_period)
                                                          dr.SetCellValue("total_hours", retItem.total_hours)
                                                          dr.SetCellValue("total_minutes", retItem.total_minutes)


                                                          dc.create_user = retItem.create_user
                                                          dc.create_time = retItem.create_time
                                                          dc.update_user = retItem.update_user
                                                          dc.update_date = retItem.update_date
                                                          dc.qty = retItem.qty

                                                          dc.execute_date = retItem.execute_date
                                                          dc.execute_time = retItem.execute_time
                                                          dc.time_period = retItem.time_period
                                                          dc.total_hours = retItem.total_hours
                                                          dc.total_minutes = retItem.total_minutes

                                                          gr.Update()
                                                      End Sub
                pnlContent.Controls.Add(uc)
            Case "刪除記錄"
                If grdItems.Selected.Rows.Count > 0 Then
                    Dim gr = grdItems.Selected.Rows(0)
                    Dim dc As record_item = gr.Tag

                    gr.Delete(False)
                End If

        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frm療程記錄表_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pnlContent.HasChildren Then
            Dim frm As uc療程記錄單 = pnlContent.Controls(0)
            If frm.IsDataDirty Then
                If MessageBox.Show("資料己被修改" & vbCrLf & "確定不儲存直接離開?", "系統警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    e.Cancel = True
                    Exit Sub
                End If
            End If
            frm.bwInitLoad = Nothing
            frm.bwUpdate = Nothing
        End If
        pb.Hide()
        bwInitLoad = Nothing
        bwNewItem = Nothing
        bwRefreshHeader = Nothing
        bwUpdateReview = Nothing
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub
    Private Sub frm療程記錄表_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Select Case FormMode
        '    Case enuFormMode.審核記錄
        '        UltraToolbarsManager1.Tools("Review").SharedProps.Visible = True
        '    Case enuFormMode.記錄療程
        '        UltraToolbarsManager1.Tools("Review").SharedProps.Visible = False
        'End Select

        If Emp.Permission("RecReview", Emp.enuPermissionType.enable_access, False) Then
            grdItems.DisplayLayout.Bands(0).Columns("btnAction").Hidden = False
        Else
            grdItems.DisplayLayout.Bands(0).Columns("btnAction").Hidden = True
        End If

        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("資料初始化...")
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadCombo()
        If OrderItems IsNot Nothing AndAlso record_id.HasValue Then
            Dim lst = OrderItems.Where(Function(p) p.record_id.HasValue AndAlso p.record_id.Value = record_id.Value).ToList()
            dsComboItems.Rows.Clear()
            dsComboItems.Rows.SetCount(lst.Count)
            'grdComboItems.Text = String.Format("療程內容 [{0}筆]", lst.Count)
            grdComboItems.Text = ""
            For i As Integer = 0 To lst.Count - 1
                Dim gr = grdComboItems.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = lst(i)
                dr.Tag = lst(i)
                dr.SetCellValue("heal_detail_no", lst(i).heal_detail_no)
                dr.SetCellValue("detail_name", lst(i).full_name)
                dr.SetCellValue("qty", lst(i).qty)
                dr.SetCellValue("unit", lst(i).unit)
                dr.SetCellValue("use_unit", lst(i).use_unit)
                dr.SetCellValue("use_qty", lst(i).use_qty)
                dr.SetCellValue("total_use_qty", lst(i).total_use_qty)
                dr.SetCellValue("available_use_qty", lst(i).available_use_qty)

                gr.Update()
            Next
        ElseIf OrderItems IsNot Nothing AndAlso item_id.HasValue Then
            Dim lst = OrderItems.Where(Function(p) p.pkey = item_id).ToList
            dsComboItems.Rows.Clear()
            dsComboItems.Rows.SetCount(lst.Count)
            grdComboItems.Text = String.Format("療程內容 [{0}筆]", lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim gr = grdComboItems.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = lst(i)
                dr.Tag = lst(i)
                dr.SetCellValue("heal_detail_no", lst(i).heal_detail_no)
                dr.SetCellValue("detail_name", lst(i).detail_full_name)
                dr.SetCellValue("qty", lst(i).qty)
                dr.SetCellValue("unit", lst(i).unit)
                dr.SetCellValue("use_unit", lst(i).use_unit)
                dr.SetCellValue("use_qty", lst(i).use_qty)
                dr.SetCellValue("total_use_qty", lst(i).total_use_qty)

                gr.Update()
            Next

        End If

        If sprCombo.Collapsed Then
            UltraToolbarsManager1.Tools("ViewItem").SharedProps.Caption = "檢視療程內容"
        Else
            UltraToolbarsManager1.Tools("ViewItem").SharedProps.Caption = "隱藏療程內容"
        End If
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        Dim order_num As String = ""
        If Not item_id.HasValue Then
            If OrderItems IsNot Nothing AndAlso OrderItems.Count > 0 Then

                If record_id.HasValue AndAlso OrderItems(0).record_id.HasValue Then
                    If OrderItems(0).record_id <> record_id Then
                        OrderItems = OrderFactory.Load療程記錄訂單項目(record_id)
                    End If
                End If
                If OrderItems.Count > 0 Then
                    item_id = OrderItems(0).pkey
                End If
            Else
                If record_id.HasValue Then
                    OrderItems = OrderFactory.Load療程記錄訂單項目(record_id)
                    If OrderItems.Count > 0 Then
                        item_id = OrderItems(0).pkey
                    End If
                End If
            End If
        End If
        rec = OrderFactory.Load療程記錄表(record_id, clickedItem)
        'rec = OrderFactory.Load療程記錄表(record_id, item_id)
        order_num = rec.order_num

        If Not record_id.HasValue Then
            record_id = rec.record_id
        End If
        rec_items = OrderFactory.Load療程記錄項目(record_id)
        VolumeUnits = OrderFactory.GetVolumeUnit

        If record_id.HasValue Then
            If OrderItems IsNot Nothing _
            AndAlso Not OrderItems.Where(Function(p) p.record_id.HasValue AndAlso p.record_id = record_id).Any Then
                If item_id.HasValue Then
                    Dim mItem = OrderItems.Where(Function(p) p.pkey = item_id).FirstOrDefault
                    If mItem IsNot Nothing Then
                        mItem.record_id = record_id
                    End If
                End If
            End If
        End If
        OrderHeader = OrderFactory.GetOrderByOrderNum(order_num)
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadCombo()

                        lblOrderNum.Text = rec.order_num
                        lblUseUnit.Text = rec.use_unit

                        Dim lst = OrderItems.Where(Function(p) p.record_id.HasValue AndAlso p.record_id.Value = record_id.Value).ToList()
                        Dim shared_payment = lst.Sum(Function(p) p.shared_payment)
                        Dim sale_type As String = ""
                        Dim sale_types = lst.Select(Function(p) p.sale_type).Distinct()
                        If sale_types.Count > 0 Then
                            If sale_types.Count = 1 Then
                                sale_type = sale_types(0)
                            Else
                                If sale_types.Where(Function(p) p = "S").Any Then
                                    sale_type = "S"
                                Else
                                    sale_type = "F"
                                End If
                            End If
                        End If

                        Dim sale_price = lst.Sum(Function(p) p.event_sale_price)
                        Dim qty_avail As Decimal
                        Dim total_use_qty = rec.total_use_qty
                        If sale_price > 0 Then
                            qty_avail = (CType(total_use_qty, Decimal) * CType(shared_payment, Decimal)) / sale_price
                            qty_avail = Math.Round(qty_avail, 1)
                        Else
                            If sale_types.Contains(sale_type) Then
                                qty_avail = CType(total_use_qty, Decimal)
                            Else
                                qty_avail = 0
                            End If
                        End If

                        lblTotalUseQty.Text = String.Format(" {0} {1}", rec.total_use_qty, rec.use_unit)
                        lblAvailableUseQty.Text = String.Format(" {0} {1}", rec.available_use_qty, rec.use_unit)
                        lblUsedQty.Text = String.Format(" {0} {1}", rec.used_qty, rec.use_unit)
                        qty_avail = rec.available_use_qty

                        Dim balance = qty_avail - rec.used_qty
                        lblUseBalance.Text = String.Format(" {0} {1}", balance, rec.use_unit)
                        lblUseBalance.Tag = balance
                        UpdateStatus()
                        LoadRecordItems()

                        If grdItems.Rows.Count > 0 Then
                            If NavigateToRecordItemId.HasValue Then
                                Dim selItem = grdItems.Rows.Where(Function(p) p.Cells("record_item_id").Value = NavigateToRecordItemId.Value).FirstOrDefault
                                For Each item In grdItems.Rows
                                    If item Is selItem Then
                                        item.Selected = True
                                        Exit For
                                    End If
                                Next
                                grdItems.ActiveRow = selItem
                            Else
                                grdItems.Rows(0).Selected = True
                            End If
                        End If

                        UpdateReviewStatus()

                        If OrderHeader.is_closed.HasValue _
                        AndAlso OrderHeader.is_closed.Value Then
                            UltraToolbarsManager1.Tools("新增記錄").SharedProps.Enabled = False
                            UltraToolbarsManager1.Tools("刪除記錄").SharedProps.Enabled = False
                            Me.Text = String.Format("{0} [訂單己結案]", Me.Text)
                        End If

                    End Sub)
    End Sub

    Public NavigateToRecordItemId As Integer? = Nothing

    Sub UpdateReviewStatus()
        'lblIsReviewed.Text = is_reviewed
        If rec IsNot Nothing Then
            If Not rec.is_reviewed Then
                UltraToolbarsManager1.Tools("Review").SharedProps.Caption = "審核確認"
                UltraToolbarsManager1.Tools("Review").Tag = "CONFIRM"
            Else
                UltraToolbarsManager1.Tools("Review").SharedProps.Caption = "變更為待審核"
                UltraToolbarsManager1.Tools("Review").Tag = "CANCEL"
            End If
        End If
    End Sub

    Public ReadOnly Property is_reviewed() As String
        Get
            If rec IsNot Nothing Then
                If rec.is_reviewed Then
                    Return "已審核"
                Else
                    Return "未審核"
                End If
            Else
                Return "未審核"
            End If
        End Get
    End Property


    Sub RefreshHeader(Optional updateData As Boolean = True)
        Dim total_used_qty = grdItems.Rows.Where(Function(p) CType(p.Tag, record_item).qty.HasValue).Sum(Function(p) CType(p.Tag, record_item).qty.Value)
        rec.used_qty = total_used_qty
        Dim total_use_qty = rec.total_use_qty
        Dim available_use_qty = rec.available_use_qty
        Dim balance = Convert.ToDecimal(available_use_qty - total_used_qty)
        lblUseUnit.Text = rec.use_unit
        lblTotalUseQty.Text = String.Format(" {0} {1}", rec.total_use_qty, rec.use_unit)
        lblUsedQty.Text = String.Format(" {0} {1}", rec.used_qty, rec.use_unit)
        lblUseBalance.Text = String.Format(" {0} {1}", balance, rec.use_unit)
        lblUseBalance.Tag = balance

        UpdateStatus()
    End Sub

    Sub LoadRecordItems()
        dsRecordItems.Rows.Clear()
        dsRecordItems.Rows.SetCount(rec_items.Count)
        grdItems.Text = String.Format("療程記錄清單 [{0}筆]", rec_items.Count)
        For i As Integer = 0 To rec_items.Count - 1
            Dim gr = grdItems.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = rec_items(i)
            dr.Tag = rec_items(i)

            With rec_items(i)
                dr.SetCellValue("record_item_id", .record_item_id)
                dr.SetCellValue("create_user", .create_user)
                If .create_time.HasValue Then
                    dr.SetCellValue("create_date", .create_time.Value.ToString("yyyy年MM月dd日"))
                End If
                dr.SetCellValue("update_user", .update_user)
                If .update_date.HasValue Then
                    dr.SetCellValue("update_date", .update_date.Value.ToString("yyyy年MM月dd日"))
                End If

                If Not .qty.HasValue Then
                    .qty = 0
                End If
                dr.SetCellValue("qty", .qty.Value)

                If .execute_date.HasValue Then
                    dr.SetCellValue("execute_date", .execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                dr.SetCellValue("execute_time", .execute_time)
                dr.SetCellValue("time_period", .time_period)
                dr.SetCellValue("total_hours", .total_hours)
                dr.SetCellValue("total_minutes", .total_minutes)
                dr.SetCellValue("is_reviewed", .is_reviewed)
                Dim action
                If .is_reviewed Then
                    action = "變更為待審核"
                    gr.Cells("btnAction").Tag = "cancel"
                Else
                    action = "審核確認"
                    gr.Cells("btnAction").Tag = "review"
                End If

                dr.SetCellValue("review_user", .review_user)
                If .review_date.HasValue Then
                    dr.SetCellValue("review_date", .review_date.Value.ToString("yyyy年MM月dd日"))
                End If


                gr.Cells("btnAction").Value = action
            End With
            gr.Update()

            If OrderHeader IsNot Nothing AndAlso OrderHeader.is_closed.HasValue AndAlso OrderHeader.is_closed.Value Then
                gr.Cells("btnAction").Activation = Activation.Disabled
            End If
        Next

    End Sub

    Private Sub grdItems_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdItems.AfterRowsDeleted
        RefreshHeader()
    End Sub

    Private Sub grdItems_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdItems.AfterSelectChange
        If grdItems.Selected.Rows.Count > 0 Then
            Dim gr = grdItems.Selected.Rows(0)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As record_item = gr.Tag
            Dim record_item_id = dc.record_item_id
            Dim uc As New uc療程記錄單(rec, record_item_id, CommAnesthCostList)
            uc.RecItems = rec_items
            uc.Dock = DockStyle.Top
            uc.OrderItems = OrderItems

            AddHandler uc.OnModifyItem_Completed, Sub(retItem As record_item)
                                                      dr.SetCellValue("create_user", retItem.create_user)
                                                      dr.SetCellValue("create_date", retItem.create_time)
                                                      dr.SetCellValue("update_user", retItem.update_user)
                                                      dr.SetCellValue("update_date", retItem.update_date)
                                                      dr.SetCellValue("qty", retItem.qty)

                                                      If retItem.execute_date.HasValue Then
                                                          dr.SetCellValue("execute_date", retItem.execute_date.Value.ToString("yyyy年MM月dd日"))
                                                      End If
                                                      dr.SetCellValue("execute_time", retItem.execute_time)
                                                      dr.SetCellValue("time_period", retItem.time_period)
                                                      dr.SetCellValue("total_hours", retItem.total_hours)
                                                      dr.SetCellValue("total_minutes", retItem.total_minutes)


                                                      dc.create_user = retItem.create_user
                                                      dc.create_time = retItem.create_time
                                                      dc.update_user = retItem.update_user
                                                      dc.update_date = retItem.update_date
                                                      dc.qty = retItem.qty

                                                      dc.execute_date = retItem.execute_date
                                                      dc.execute_time = retItem.execute_time
                                                      dc.time_period = retItem.time_period
                                                      dc.total_hours = retItem.total_hours
                                                      dc.total_minutes = retItem.total_minutes

                                                      gr.Update()

                                                      RefreshHeader(True)
                                                  End Sub
            pnlContent.Controls.Clear()
            pnlContent.Controls.Add(uc)
        Else
            pnlContent.Controls.Clear()
        End If

    End Sub

    Private Sub grdItems_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdItems.BeforeRowsDeleted
        Dim dc As record_item = e.Rows(0).Tag
        If MessageBox.Show(LangTo(String.Format("你確定要刪除此記錄單[{0}]?", dc.record_item_id)), LangTo("刪除警告"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            Dim rs = OrderFactory.Delete療程記記單(dc.record_item_id)
            If rs.IsSuccess Then
                rec_items.Remove(dc)
                rec.update_user = CurrentUser.instance.LoginInfo.emp_name
                rec.update_date = DateTime.Now
                UpdateStatus()
            Else
                MessageBox.Show(LangTo(rs.message), LangTo("刪除失敗"), MessageBoxButtons.OK)
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub grdItems_ClickCell(sender As Object, e As ClickCellEventArgs) Handles grdItems.ClickCell

    End Sub

    Private Sub grdItems_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdItems.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnAction"
                Dim action As String = e.Cell.Tag
                Dim pbMessage As String = ""
                Select Case action
                    Case "review"
                        pbMessage = "審核確認中..."
                    Case "cancel"
                        pbMessage = "變更為待審核..."
                End Select

                If Not bwUpdateReview.IsBusy Then
                    pb.ShowLoadingBar(pbMessage)
                    bwUpdateReview.RunWorkerAsync(e.Cell.Row)
                End If
        End Select
    End Sub

    Private Sub grdItems_Paint(sender As Object, e As PaintEventArgs) Handles grdItems.Paint
        If OrderHeader IsNot Nothing AndAlso OrderHeader.is_closed.HasValue AndAlso OrderHeader.is_closed.Value Then
            UltraToolbarsManager1.Tools("刪除記錄").SharedProps.Enabled = False
        Else
            If grdItems.Selected.Rows.Count > 0 Then
                UltraToolbarsManager1.Tools("刪除記錄").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("刪除記錄").SharedProps.Enabled = False
            End If
        End If
        UpdateStatus()
    End Sub

    Sub UpdateStatus()
        If record_id.HasValue Then
            lblRecordID.Text = String.Format("[{0}]", record_id.Value)
        End If
        If rec_items IsNot Nothing Then
            lblItemCount.Text = String.Format("{0} 筆記錄", rec_items.Count)
        End If
        If rec IsNot Nothing Then
            lblUpdateUser.Text = String.Format("{0}", rec.update_user)
            If rec.update_date.HasValue Then
                lblUpdateDate.Text = String.Format("{0}", rec.update_date.Value.ToString("yyyy年MM月dd日"))
            End If
        End If
    End Sub


    Private Sub bwNewItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwNewItem.DoWork
        'e.Result = OrderFactory.New療程記記單(record_id)
    End Sub

    Private Sub bwNewItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwNewItem.RunWorkerCompleted
        BeginInvoke(Sub()

                    End Sub)
    End Sub

    Private Sub UltraSplitter2_Click(sender As Object, e As EventArgs) Handles sprCombo.Click

    End Sub

    Private Sub UltraSplitter2_CollapsedChanged(sender As Object, e As EventArgs) Handles sprCombo.CollapsedChanged
        If sprCombo.Collapsed Then
            UltraToolbarsManager1.Tools("ViewItem").SharedProps.Caption = "檢視療程項目"
        Else
            UltraToolbarsManager1.Tools("ViewItem").SharedProps.Caption = "隱藏療程項目"
        End If

    End Sub

    Private Sub frm療程記錄表_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            'Case Keys.Escape
            '    Me.DialogResult = Windows.Forms.DialogResult.OK
            '    Me.Close()
        End Select
    End Sub

    Private Sub bwRefreshHeader_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwRefreshHeader.DoWork
        rec = OrderFactory.Load療程記錄表(record_id)
    End Sub

    Private Sub bwRefreshHeader_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwRefreshHeader.RunWorkerCompleted
        BeginInvoke(Sub()
                        lblUseUnit.Text = rec.use_unit
                        lblTotalUseQty.Text = String.Format(" {0} {1}", rec.total_use_qty, rec.use_unit)
                        lblUsedQty.Text = String.Format(" {0} {1}", rec.used_qty, rec.use_unit)
                        lblAvailableUseQty.Text = String.Format(" {0} {1}", rec.available_use_qty, rec.use_unit)
                        Dim balance = rec.available_use_qty - rec.used_qty
                        lblUseBalance.Text = String.Format(" {0} {1}", balance, rec.use_unit)
                        UpdateStatus()
                    End Sub)
    End Sub

    Private Sub bwUpdateReview_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateReview.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As record_item = gr.Tag
        Dim action As String = gr.Cells("btnAction").Tag
        Dim record_item_id = dc.record_item_id
        Dim rs = Treatment.instance.UpdateRecordReviewStatus(record_item_id, action)
        'Dim reviewed As Boolean = e.Argument
        'Dim rs = Treatment.instance.UpdateRecordReviewStatus(record_id, reviewed)
        rs.Tag = gr

        e.Result = rs
    End Sub

    Private Sub bwUpdateReview_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateReview.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Dim gr As UltraGridRow = rs.Tag
                            Dim dc As record_item = gr.Tag
                            Dim action As String = gr.Cells("btnAction").Tag
                            Select Case action
                                Case "review"
                                    dc.is_reviewed = True
                                    dc.review_user = CurrentUser.instance.LoginInfo.emp_name
                                    dc.review_date = DateTime.Now
                                    gr.Cells("btnAction").Value = "變更為待審核"
                                    gr.Cells("btnAction").Tag = "cancel"
                                Case "cancel"
                                    dc.is_reviewed = False
                                    dc.review_user = Nothing
                                    dc.review_date = Nothing
                                    gr.Cells("btnAction").Value = "審核確認"
                                    gr.Cells("btnAction").Tag = "review"
                            End Select
                            gr.Cells("is_reviewed").Value = dc.is_reviewed
                            gr.Cells("review_user").Value = dc.review_user
                            If dc.review_date.HasValue Then
                                gr.Cells("review_date").Value = dc.review_date
                            Else
                                gr.Cells("review_date").Value = DBNull.Value
                            End If

                            Factory.ShowBalloonTip(LangTo("審核狀態變更成功"))
                            'rec.is_reviewed = rs.Tag

                            UpdateReviewStatus()
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("變更錯誤"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Private Sub frm療程記錄表_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = Windows.Forms.DialogResult.OK
                Me.Close()
        End Select
    End Sub
End Class