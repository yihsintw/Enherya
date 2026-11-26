Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource

Public Class frmTherapyMicroNew

    Private _ordItem As ord010_item
    Public Property ordItem() As ord010_item
        Get
            Return _ordItem
        End Get
        Set(ByVal value As ord010_item)
            _ordItem = value
        End Set
    End Property

    Private _therapy_status As String
    Public Property therapy_status() As String
        Get
            Return _therapy_status
        End Get
        Set(ByVal value As String)
            _therapy_status = value
        End Set
    End Property

    Private _pkey As Guid
    Public Property pkey() As Guid
        Get
            Return _pkey
        End Get
        Set(ByVal value As Guid)
            _pkey = value
        End Set
    End Property

    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property


    Private _microHeader As BeautyDAL.therapy_micro
    Public Property microHeader() As BeautyDAL.therapy_micro
        Get
            Return _microHeader
        End Get
        Set(ByVal value As BeautyDAL.therapy_micro)
            _microHeader = value
        End Set
    End Property


    Private _microIteas As List(Of therapy_micro_item)
    Public Property microItems() As List(Of therapy_micro_item)
        Get
            Return _microIteas
        End Get
        Set(ByVal value As List(Of therapy_micro_item))
            _microIteas = value
        End Set
    End Property


    Private _microItem As therapy_micro_item
    Public Property microItem() As therapy_micro_item
        Get
            Return _microItem
        End Get
        Set(ByVal value As therapy_micro_item)
            _microItem = value
        End Set
    End Property
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmTherapyMicroNew_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoadComment = Nothing
        bwLoadHeader = Nothing
        bwLoadItem = Nothing
        pb.Hide()
    End Sub
    Private Sub frmTherapyNiddle_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        
    End Sub

    Sub InitComment()
        If String.IsNullOrEmpty(txtComment.Text) Then
            If microHeader IsNot Nothing Then
                Dim heal_detail_no As String = microHeader.heal_detail_no
                Dim obj = Treatment.instance.GetHealDetail(heal_detail_no)
                If obj IsNot Nothing Then
                    txtComment.Text = obj.instruction
                End If
            End If
        End If
    End Sub

    Sub LoadInit()
        Me.Text = String.Format("微整型記錄單 - 訂單號碼 [{0}]", order_num)
        AddSplitter.Collapsed = True

        BindEmpCombo()

        If Not bwLoadHeader.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadHeader.RunWorkerAsync()
        End If

        If Not bwLoadComment.IsBusy Then
            bwLoadComment.RunWorkerAsync()
        End If

        RefreshGrid()
    End Sub

    Sub BindingControls()
        txtComment.DataBindings.Add("value", microHeader, "remarks", True, DataSourceUpdateMode.OnPropertyChanged)

        lblClosedEmpName.Text = microHeader.closed_emp_name
        lblClosedEmpName.Tag = microHeader.closed_emp_id
        If microHeader.closed_date <> Nothing Then
            lblClosedDate.Text = microHeader.closed_date
            lblClosedDate.Tag = microHeader.closed_date
        End If
        cboIsClosed.Value = IIf(microHeader.is_closed = Nothing, False, microHeader.is_closed)
    End Sub

    Sub RefreshGrid()
        If Not bwLoadItem.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadItem.RunWorkerAsync()
        End If
        
    End Sub

    Sub BindEmpCombo()
        Dim lst = LookupFactory.GetEmpListByPosName("醫生")
        lst.Insert(0, New LookupString() With {.code = "", .descr = "未指定]"})
        cbxDoctor.DataSource = lst
        cbxDoctor.DisplayMember = "descr"
        cbxDoctor.ValueMember = "code"

        Dim lst2 = LookupFactory.GetEmpListByPosName("醫美師")
        lst2.Insert(0, New LookupString() With {.code = "", .descr = "未指定]"})
        cbxOperator.DataSource = lst2
        cbxOperator.DisplayMember = "descr"
        cbxOperator.ValueMember = "code"

        'Dim lst1 = LookupFactory.GetMicroProc(ordItem)

        txt_tot_vol.Value = 0
        txt_aft_vol.Value = 0

        Dim unitList As New List(Of LookupString)
        unitList.Add(New LookupString() With {.descr = "cc", .code = "cc"})
        unitList.Add(New LookupString() With {.descr = "u", .code = "u"})

        cbxUnit.DataSource = unitList
        cbxUnit.DisplayMember = "descr"
        cbxUnit.ValueMember = "code"
        cbxUnit.Value = "cc"

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuProdOrder"
                Dim frm As New frmProdOrderDetail
                frm.ShowDialog(Me)
            Case "mnuSave"
                microHeader.is_closed = cboIsClosed.Value
                microHeader.closed_date = lblClosedDate.Tag
                microHeader.closed_emp_id = lblClosedEmpName.Tag
                microHeader.closed_emp_name = lblClosedEmpName.Text

                If microHeader.is_closed Then
                    therapy_status = "TC"
                Else
                    therapy_status = "TP"
                End If

                Dim rs As ReturnStatus = Treatment.instance.UpdateMicroHeader(microHeader)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("更新成功")
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub

    '5706
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If microHeader.total_volume.HasValue Then
            If microHeader.total_volume.Value <= usedVol Then
                Factory.ShowBalloonTip("使用劑量已滿" & vbCrLf & "不可再新增療程記錄單")
                Exit Sub
            End If
        Else
            If microHeader.classes <= microItems.Count Then
                Factory.ShowBalloonTip("使用次數已滿" & vbCrLf & "不可再新增療程記錄單")
                Exit Sub
            End If
        End If


        If Not AllowEditRecordSheet(therapy_status) Then
            Exit Sub
        End If

        btnUpdate.Text = "加入"
        btnAdd.Enabled = False
        btnRemove.Enabled = False
        AddSplitter.Collapsed = False
        microItem = New therapy_micro_item
        microItem.pkey = Guid.NewGuid
        microItem.record_state = enuRecordState.Inserted
        microItem.micro_pkey = pkey
        microItem.heal_detail_no = heal_detail_no
        microItem.create_date = DateTime.Now
        microItem.create_id = CurrentUser.instance.LoginInfo.emp_id
        microItem.create_name = CurrentUser.instance.LoginInfo.emp_name
        microItem.doctor = CurrentUser.instance.LoginInfo.emp_id
        microItem.operator = CurrentUser.instance.LoginInfo.emp_id
        microItem.inject_date = Date.Today
        If Not String.IsNullOrEmpty(microHeader.volume_unit) Then
            microItem.unit = microHeader.volume_unit
        End If

        Dim detailObj = BeautyBase.Treatment.instance.GetHealDetail(heal_detail_no)

        BindingDetail()
        dtpInjectDate.SelectAll()
    End Sub

    Sub BindingDetail()
        dtpInjectDate.DataBindings.Clear()
        txtInjectLocation.DataBindings.Clear()
        txt_tot_vol.DataBindings.Clear()
        txt_aft_vol.DataBindings.Clear()
        txtInjectCount.DataBindings.Clear()
        cbxUnit.DataBindings.Clear()
        cbxDoctor.DataBindings.Clear()
        cbxOperator.DataBindings.Clear()
        txtCommentAdd.DataBindings.Clear()
        If Not microItem.inject_count.HasValue Then
            microItem.inject_count = 0
        End If
        dtpInjectDate.DataBindings.Add("value", microItem, "inject_date", True, DataSourceUpdateMode.OnPropertyChanged)
        txtInjectLocation.DataBindings.Add("value", microItem, "inject_loc", True, DataSourceUpdateMode.OnPropertyChanged)
        txtInjectCount.DataBindings.Add("value", microItem, "inject_count", True, DataSourceUpdateMode.OnPropertyChanged)

        txt_tot_vol.DataBindings.Add("value", microItem, "total_vol", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        txt_aft_vol.DataBindings.Add("value", microItem, "after_vol", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        'cbx_ttl_vol.DataBindings.Add("value", microItem, "total_vol", True, DataSourceUpdateMode.OnPropertyChanged)
        'cbx_after_vol.DataBindings.Add("value", microItem, "after_vol", True, DataSourceUpdateMode.OnPropertyChanged)

        cbxUnit.DataBindings.Add("value", microItem, "unit", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxDoctor.DataBindings.Add("value", microItem, "doctor", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxOperator.DataBindings.Add("value", microItem, "operator", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCommentAdd.DataBindings.Add("value", microItem, "comment", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Function ValidateData() As Boolean
        Dim retVal As Boolean = True
        Dim tot_vol As Object = txt_tot_vol.Text
        Dim aft_vol As Object = txt_aft_vol.Text
        Dim vol_unit As String = cbxUnit.Value
        Dim doctor As String = cbxDoctor.Value
        Dim op As String = cbxOperator.Value

        If String.IsNullOrEmpty(tot_vol) OrElse (Not String.IsNullOrEmpty(tot_vol) AndAlso tot_vol = 0) Then
            If microHeader.total_volume.HasValue Then
                Factory.ShowBalloonTip("總劑量必須填寫" & vbCrLf & "且必須大於0")
                txt_tot_vol.Focus()
                retVal = False
            End If
        ElseIf String.IsNullOrEmpty(aft_vol) Then
            Factory.ShowBalloonTip("餘劑量必須填寫")
            txt_aft_vol.Focus()
            retVal = False
        ElseIf String.IsNullOrEmpty(vol_unit) Then
            Factory.ShowBalloonTip("單位必須設定")
            cbxUnit.Focus()
            retVal = False
        End If

        Return retVal
    End Function
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If Not ValidateData() Then
            Exit Sub
        End If
        If microItem.is_complete Is Nothing Then
            microItem.is_complete = False
        End If
        microItem.is_complete = True
        If Not bwUpdateItem.IsBusy Then
            pb.ShowLoadingBar("更新中...")
            bwUpdateItem.RunWorkerAsync()
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        btnAdd.Enabled = True
        AddSplitter.Collapsed = True
        'If grdResult.ActiveRow IsNot Nothing Then
        '    btnRemove.Enabled = True
        'Else
        '    btnRemove.Enabled = False
        'End If
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        If grdResult.ActiveRow IsNot Nothing Then
            Dim obj As therapy_micro_item = e.Rows(0).Tag
            If obj.app_pkey IsNot Nothing Then
                e.Cancel = True
                MessageBox.Show("該筆記錄由預約系統建立" & vbCrLf & "不可由此移除", "系統提示")
                Exit Sub
            End If
        End If

        If MessageBox.Show("你確定移除這筆記錄?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            Dim pkey As Guid = e.Rows(0).Cells("pkey").Value
            Dim rs As ReturnStatus = Treatment.instance.DeleteTherapyMicroItem(pkey)
            If rs.IsSuccess Then
                microItems.Remove(microItems.Where(Function(p) p.pkey = pkey).FirstOrDefault)
                RefreshGrid()
                Factory.ShowBalloonTip("移除成功")
            Else
                Factory.ShowBalloonTip(rs.message, "移除失敗")
            End If
        End If
        e.Cancel = True
    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Dim dc As therapy_micro_item = e.Row.Tag
        If dc.is_complete Then
            MessageBox.Show("目前記錄狀態已完成" & vbCrLf & "不允許再變更", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        btnUpdate.Text = "更新"
        btnAdd.Enabled = False
        Dim pkey As Guid = e.Row.Cells("pkey").Value
        microItem = microItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If String.IsNullOrEmpty(microItem.unit) Then
            If microHeader.total_volume.HasValue Then
                microItem.unit = microHeader.volume_unit
            End If
        End If
        'If microItem.app_pkey.HasValue Then
        '    dtpInjectDate.Enabled = False
        'Else
        '    dtpInjectDate.Enabled = True
        'End If
        BindingDetail()
        AddSplitter.Collapsed = False
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        microHeader.remarks = txtComment.Value
    End Sub

    Private Sub dtpCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpInjectDate.ValueChanged
        If microItem IsNot Nothing Then
            microItem.create_date = dtpInjectDate.Value
        End If
    End Sub

    Private Sub txtCommentAdd_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentAdd.ValueChanged
        If microItem IsNot Nothing Then
            microItem.comment = txtCommentAdd.Text
        End If
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If grdResult.ActiveRow IsNot Nothing Then
            grdResult.ActiveRow.Delete()
        End If
    End Sub

    Private Sub UltraGrid1_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        'If AddSplitter.Collapsed = True Then
        '    btnRemove.Enabled = True
        'Else
        '    btnRemove.Enabled = False
        'End If
    End Sub

    Private Sub UltraGrid1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles grdResult.Paint
        If grdResult.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = AddSplitter.Collapsed
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnCommentAfterOperate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCommentAfterOperate.Click
        Dim frm As New frmCommentAfterOperate
        frm.heal_detail_no = microHeader.heal_detail_no
        frm.pkey_item = microHeader.pkey
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", frm.GetCommentCount)
        End If
    End Sub

    Private Sub cboIsClosed_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboIsClosed.SelectionChangeCommitted
        If cboIsClosed.Value Then
            lblClosedDate.Text = Date.Today
            lblClosedDate.Tag = Date.Today
            lblClosedEmpName.Tag = CurrentUser.instance.LoginInfo.emp_id
            lblClosedEmpName.Text = CurrentUser.instance.LoginInfo.emp_name
        Else
            lblClosedDate.Text = String.Empty
            lblClosedDate.Tag = Nothing
            lblClosedEmpName.Tag = CurrentUser.instance.LoginInfo.emp_id
            lblClosedEmpName.Text = CurrentUser.instance.LoginInfo.emp_name
        End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "log_count"
                Dim dc As therapy_micro_item = e.Cell.Row.Tag
                Dim pkey_log As Guid = dc.pkey
                Dim frm As New frm醫美師操作記錄(pkey_log)
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    e.Cell.Value = frm.GetCheckedItemsCount
                End If
            Case "btnComplete"
                Dim is_complete As Boolean = False
                If e.Cell.Row.Cells("is_complete").Value IsNot DBNull.Value Then
                    is_complete = e.Cell.Row.Cells("is_complete").Value
                End If
                is_complete = Not is_complete

                e.Cell.Row.Cells("is_complete").Value = is_complete
                Dim dr = e.Cell.Row
                CType(dr.Tag, therapy_micro_item).is_complete = is_complete
                Dim rs = Treatment.instance.UpdateMicroItem(CType(dr.Tag, therapy_micro_item))
                If rs.IsSuccess Then
                    If is_complete Then
                        Factory.ShowBalloonTip("狀態變更為[完成]已確認")
                    Else
                        Factory.ShowBalloonTip("狀態變更為[未完成]已確認")
                    End If
                Else
                    Factory.ShowBalloonTip(rs.message, "狀態變更失敗")
                End If
                UpdateClassesStatus()
        End Select
    End Sub

    Public UsedVol As Double = 0
    Sub UpdateClassesStatus()
        If microHeader.total_volume.HasValue Then
            usedVol = microItems.Where(Function(p) p.is_complete.HasValue AndAlso p.is_complete = True AndAlso p.total_vol.HasValue).Select(Function(p) p.total_vol).ToList.Sum()
        Else
            usedVol = microItems.Where(Function(p) p.is_complete.HasValue AndAlso p.is_complete = True).ToList().Count
        End If
        Dim totval As Double = 0
        totval = IIf(microHeader.total_volume.HasValue, microHeader.total_volume, microHeader.classes)
        lblClasses.Text = String.Format("{0} / ({1}) {2}", totval, usedVol, IIf(microHeader.total_volume.HasValue, microHeader.volume_unit, "堂"))
    End Sub

    Private Sub txt_tot_vol_Leave(sender As Object, e As EventArgs) Handles txt_tot_vol.Leave
        Try
            Dim dblTotalVol As Double = 0
            dblTotalVol = IIf(microHeader.total_volume.HasValue, microHeader.total_volume, microHeader.classes)

            Dim curr_tot_vol As Double = txt_tot_vol.Value
            Dim dc As therapy_micro_item = microItem
            Dim restTot = microItems.Where(Function(p) p.pkey <> dc.pkey AndAlso p.total_vol.HasValue).Select(Function(p) p.total_vol).ToList.Sum
            If Double.TryParse(txt_tot_vol.Value, curr_tot_vol) Then
                If restTot + curr_tot_vol > dblTotalVol Then
                    Throw New Exception("指定的劑量已經大於目前購買的數量")
                End If
            Else
                Throw New Exception("不允許非數值")
            End If
            Dim aft_vol = dblTotalVol - (curr_tot_vol + restTot)
            txt_aft_vol.Text = aft_vol
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統警告", MessageBoxButtons.OK)
        End Try
    End Sub

    Private Sub bwLoadComment_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadComment.DoWork
        e.Result = Treatment.instance.getCommentsAfterOperate(pkey)
    End Sub

    Private Sub bwLoadComment_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadComment.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim qry = e.Result
                        btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", qry.Count)
                    End Sub)
    End Sub

    Dim ordHeader As ord010 = Nothing
    Dim custInfo As customer = Nothing
    Private Sub bwLoadHeader_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadHeader.DoWork
        microHeader = Treatment.instance.GetMicroHeader(pkey)
        order_num = microHeader.order_num
        ordHeader = OrderFactory.GetOrderByOrderNum(order_num)
        heal_detail_no = microHeader.heal_detail_no
        ordItem = OrderFactory.GetOrderItemByItemPkey(pkey)
        custInfo = CustFactory.instance.GetCustomer(ordHeader.cust_id)
    End Sub

    Private Sub bwLoadHeader_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadHeader.RunWorkerCompleted
        BeginInvoke(Sub()
                        lblOrderNum.Text = microHeader.order_num
                        If ordItem IsNot Nothing Then
                            lblDetailFullName.Text = ordItem.detail_full_name
                        End If
                        order_num = microHeader.order_num
                        heal_detail_no = microHeader.heal_detail_no
                        lblOrderNum.Text = microHeader.order_num

                        lblCustName.Text = custInfo.cust_name
                        lblCustName.Tag = custInfo
                        btnPhoto.LoadInitData(custInfo, ordHeader, ordItem)

                        BindingControls()
                        InitComment()

                        If Not bwLoadHeader.IsBusy AndAlso Not bwLoadItem.IsBusy Then
                            UpdateClassesStatus()
                            pb.Hide()
                        End If
                    End Sub)
    End Sub

    Private Sub bwLoadItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItem.DoWork
        microItems = Treatment.instance.GetMicroItems(pkey)
        
    End Sub

    Private Sub bwLoadItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        UltraDataSource1.Rows.Clear()
                        UltraDataSource1.Rows.SetCount(microItems.Count)
                        For i As Integer = 0 To microItems.Count - 1
                            Dim gr = grdResult.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            With gr
                                dr.Tag = microItems(i)
                                .Tag = microItems(i)
                                .Cells("pkey").Value = microItems(i).pkey
                                .Cells("micro_pkey").Value = microItems(i).micro_pkey
                                .Cells("heal_detail_no").Value = microItems(i).heal_detail_no
                                .Cells("comment").Value = microItems(i).comment
                                .Cells("doctor").Value = microItems(i).doctor
                                .Cells("doctor_name").Value = microItems(i).doctor_name
                                .Cells("operator").Value = microItems(i).operator
                                .Cells("operator_name").Value = microItems(i).operator_name
                                .Cells("create_id").Value = microItems(i).create_id
                                .Cells("create_name").Value = microItems(i).create_name
                                .Cells("create_date").Value = microItems(i).create_date
                                .Cells("inject_date").Value = microItems(i).inject_date
                                .Cells("inject_loc").Value = microItems(i).inject_loc
                                .Cells("total_vol").Value = microItems(i).total_vol
                                .Cells("after_vol").Value = microItems(i).after_vol
                                .Cells("unit").Value = microItems(i).unit
                                If microItems(i).is_complete Is Nothing Then
                                    microItems(i).is_complete = False
                                End If
                                .Cells("is_complete").Value = microItems(i).is_complete
                                .Cells("log_count").Value = microItems(i).log_count
                                .Cells("inject_count").Value = microItems(i).inject_count
                                .Update()
                            End With
                        Next
                        If grdResult.Rows.Where(Function(p) p.Cells("doctor_name").Text <> "").Any Then
                            grdResult.Rows.Band.Columns("doctor_name").Hidden = False
                        Else
                            grdResult.Rows.Band.Columns("doctor_name").Hidden = True
                        End If

                        If grdResult.Rows.Where(Function(p) p.Cells("operator_name").Text <> "").Any Then
                            grdResult.Rows.Band.Columns("operator_name").Hidden = False
                        Else
                            grdResult.Rows.Band.Columns("operator_name").Hidden = True
                        End If

                        For Each gr In grdResult.Rows
                            Dim dc As therapy_micro_item = gr.Tag
                            If Not dc.is_complete.HasValue Then
                                dc.is_complete = False
                            End If
                            If dc.is_complete Then
                                If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                                    gr.Cells("btnComplete").Activation = Activation.NoEdit
                                Else
                                    gr.Cells("btnComplete").Activation = Activation.Disabled
                                End If

                                gr.Cells("log_count").Activation = Activation.Disabled
                            End If
                        Next

                        If Not bwLoadHeader.IsBusy AndAlso Not bwLoadItem.IsBusy Then
                            UpdateClassesStatus()
                            pb.Hide()
                        End If
                    End Sub)
    End Sub

    Private Sub bwUpdateItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateItem.DoWork
        e.Result = Treatment.instance.UpdateMicroItem(microItem)
    End Sub

    Private Sub bwUpdateItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            RefreshGrid()
                            btnAdd.Enabled = True
                            AddSplitter.Collapsed = True
                            Factory.ShowBalloonTip(String.Format("{0}成功", btnUpdate.Text))
                        Else
                            Factory.ShowBalloonTip(rs.message, String.Format("{0}失敗", btnUpdate.Text))
                        End If
                    End Sub)
    End Sub
End Class