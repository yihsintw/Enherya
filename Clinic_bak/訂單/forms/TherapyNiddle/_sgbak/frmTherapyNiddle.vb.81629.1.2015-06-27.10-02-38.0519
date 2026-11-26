Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource

Public Class frmTherapyNiddle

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


    Private _niddleHeader As BeautyDAL.therapy_niddle
    Public Property niddleHeader() As BeautyDAL.therapy_niddle
        Get
            Return _niddleHeader
        End Get
        Set(ByVal value As BeautyDAL.therapy_niddle)
            _niddleHeader = value
        End Set
    End Property


    Private _niddleIteas As List(Of therapy_niddle_item)
    Public Property niddleItems() As List(Of therapy_niddle_item)
        Get
            Return _niddleIteas
        End Get
        Set(ByVal value As List(Of therapy_niddle_item))
            _niddleIteas = value
        End Set
    End Property


    Private _niddleItem As therapy_niddle_item
    Public Property niddleItem() As therapy_niddle_item
        Get
            Return _niddleItem
        End Get
        Set(ByVal value As therapy_niddle_item)
            _niddleItem = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmTherapyNiddle_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoadHeader = Nothing
        bwLoadItem = Nothing
        bwLoadComment = Nothing
        pb.Hide()
    End Sub
    Private Sub frmTherapyNiddle_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not bwLoadComment.IsBusy Then
            bwLoadComment.RunWorkerAsync()
        End If
        LoadInit()
        RefreshGrid()
    End Sub

    Sub InitComment()
        If String.IsNullOrEmpty(txtComment.Text) Then
            If niddleHeader IsNot Nothing Then
                If healDetail IsNot Nothing Then
                    txtComment.Text = healDetail.instruction
                End If
            End If
        End If
    End Sub

    Sub LoadInit()
        Me.Text = String.Format("美白針/護理療程記錄單 - 訂單號碼 [{0}]", order_num)
        AddSplitter.Collapsed = True
        If Not bwLoadHeader.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadHeader.RunWorkerAsync()
        End If
        
    End Sub

    Sub BindingControls()
        txtComment.DataBindings.Add("value", niddleHeader, "comment")

        lblClosedEmpName.Text = niddleHeader.closed_emp_name
        lblClosedEmpName.Tag = niddleHeader.closed_emp_id
        If niddleHeader.closed_date <> Nothing Then
            lblClosedDate.Text = niddleHeader.closed_date
            lblClosedDate.Tag = niddleHeader.closed_date
        End If
        'cboIsClosed.DataBindings.Add("value", niddleHeader, "is_closed", True, DataSourceUpdateMode.OnPropertyChanged, False)
        cboIsClosed.Value = IIf(niddleHeader.is_closed = Nothing, False, niddleHeader.is_closed)
    End Sub

    Sub RefreshGrid()
        If Not bwLoadItem.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadItem.RunWorkerAsync()
        End If
        
    End Sub

    Sub UpdateClassesStatus()
        lblClasses.Text = String.Format("{0} / ({1}) 堂", niddleHeader.classes, niddleItems.Where(Function(p) p.is_complete.HasValue AndAlso p.is_complete = True).ToList().Count)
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


        
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuProdOrder"
                Dim frm As New frmProdOrderDetail
                frm.ShowDialog(Me)
            Case "mnuSave"
                niddleHeader.is_closed = cboIsClosed.Value
                niddleHeader.closed_date = lblClosedDate.Tag
                niddleHeader.closed_emp_id = lblClosedEmpName.Tag
                niddleHeader.closed_emp_name = lblClosedEmpName.Text
                If niddleHeader.is_closed Then
                    therapy_status = "TC"
                Else
                    therapy_status = "TP"
                End If
                Dim rs As ReturnStatus = Treatment.instance.UpdateNiddle(niddleHeader)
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

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If niddleHeader.classes <= niddleItems.Count Then
            Factory.ShowBalloonTip("使用次數已滿" & vbCrLf & "不可再新增療程記錄單")
            Exit Sub
        End If
        If Not AllowEditRecordSheet(therapy_status) Then
            Exit Sub
        End If

        btnUpdate.Text = "加入"
        btnAdd.Enabled = False
        btnRemove.Enabled = False
        AddSplitter.Collapsed = False
        niddleItem = New therapy_niddle_item
        niddleItem.pkey = Guid.NewGuid
        niddleItem.niddle_pkey = pkey
        niddleItem.heal_detail_no = heal_detail_no
        niddleItem.create_date = DateTime.Now
        niddleItem.create_id = CurrentUser.instance.LoginInfo.emp_id
        niddleItem.doctor = CurrentUser.instance.LoginInfo.emp_id
        niddleItem.operator = CurrentUser.instance.LoginInfo.emp_id

        BindingDetail()
        dtpCreateDate.SelectAll()
    End Sub

    Sub BindingDetail()
        dtpCreateDate.DataBindings.Clear()
        txtPrescription.DataBindings.Clear()
        txtResponse.DataBindings.Clear()
        cbxDoctor.DataBindings.Clear()
        cbxOperator.DataBindings.Clear()
        txtCommentAdd.DataBindings.Clear()

        dtpCreateDate.DataBindings.Add("value", niddleItem, "create_date", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPrescription.DataBindings.Add("value", niddleItem, "prescription", True, DataSourceUpdateMode.OnPropertyChanged)
        txtResponse.DataBindings.Add("value", niddleItem, "response", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxDoctor.DataBindings.Add("value", niddleItem, "doctor", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxOperator.DataBindings.Add("value", niddleItem, "operator", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCommentAdd.DataBindings.Add("value", niddleItem, "comment", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Function ValidateData() As Boolean
        Dim retVal As Boolean = True
        Dim doctor As String = cbxDoctor.Value
        Dim op As String = cbxOperator.Value
        'If String.IsNullOrEmpty(doctor) Then
        '    Factory.ShowBalloonTip("醫生必須指定")
        '    cbxDoctor.Focus()
        '    retVal = False
        'ElseIf String.IsNullOrEmpty(op) Then
        '    Factory.ShowBalloonTip("醫美師必須指定")
        '    cbxOperator.Focus()
        '    retVal = False
        'End If
        Return retVal
    End Function
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If Not ValidateData() Then
            Exit Sub
        End If
        niddleItem.is_complete = True
        Dim rs As ReturnStatus = Treatment.instance.UpdateNiddleItem(niddleItem)
        If rs.IsSuccess Then
            RefreshGrid()
            btnAdd.Enabled = True
            AddSplitter.Collapsed = True
            Factory.ShowBalloonTip(String.Format("{0}成功", btnUpdate.Text))
        Else
            Factory.ShowBalloonTip(rs.message, String.Format("{0}失敗", btnUpdate.Text))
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
            Dim obj As therapy_niddle_item = CType(grdResult.ActiveRow.ListObject, UltraDataRow).Tag
            If obj.app_pkey IsNot Nothing Then
                e.Cancel = True
                MessageBox.Show("該筆記錄由預約系統建立" & vbCrLf & "不可由此移除", "系統提示")
                Exit Sub
            End If
        End If


        If MessageBox.Show("你確定移除這筆記錄?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            Dim pkey As Guid = e.Rows(0).Cells("pkey").Value
            Dim rs As ReturnStatus = Treatment.instance.DeleteTherapyItem(pkey, Treatment.enuTherapyType.Niddle)
            If rs.IsSuccess Then
                niddleItems.Remove(niddleItems.Where(Function(p) p.pkey = pkey).FirstOrDefault)
                RefreshGrid()
                Factory.ShowBalloonTip("移除成功")
            Else
                Factory.ShowBalloonTip(rs.message, "移除失敗")
            End If
        End If
        e.Cancel = True
    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Dim gr = e.Row
        Dim dc As therapy_niddle_item = gr.Tag
        If dc.is_complete = True Then
            MessageBox.Show("目前記錄狀態已完成" & vbCrLf & "不允許再變更", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        btnUpdate.Text = "更新"
        btnAdd.Enabled = False
        Dim pkey As Guid = e.Row.Cells("pkey").Value
        niddleItem = niddleItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If niddleItem.app_pkey.HasValue Then
            dtpCreateDate.Enabled = False
        Else
            dtpCreateDate.Enabled = True
        End If
        BindingDetail()
        AddSplitter.Collapsed = False
        dtpCreateDate.SelectAll()
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        niddleHeader.comment = txtComment.Value
    End Sub

    Private Sub dtpCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpCreateDate.ValueChanged
        If niddleItem IsNot Nothing Then
            niddleItem.create_date = dtpCreateDate.Value
        End If
    End Sub

    Private Sub txtPrescription_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPrescription.ValueChanged, txtResponse.ValueChanged
        If niddleItem IsNot Nothing Then
            niddleItem.prescription = txtPrescription.Text
        End If
    End Sub

    Private Sub txtCommentAdd_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentAdd.ValueChanged
        If niddleItem IsNot Nothing Then
            niddleItem.comment = txtCommentAdd.Text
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

    Private Sub cbxResponse_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnCommentAfterOperate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCommentAfterOperate.Click
        Dim frm As New frmCommentAfterOperate
        frm.heal_detail_no = niddleHeader.heal_detail_no
        frm.pkey_item = niddleHeader.pkey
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
        Dim dc As therapy_niddle_item = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "log_count"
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

                'If is_complete Then
                '    Dim is_validated As Boolean = True
                '    Try
                '        Dim itemobj As therapy_niddle_item = e.Cell.Row.Tag
                '        Dim ctrl As Control = Nothing
                '        If String.IsNullOrEmpty(itemobj.doctor & "") Then
                '            Factory.ShowBalloonTip("醫師必須指定!!")
                '            ctrl = cbxDoctor
                '            is_validated = False
                '        ElseIf String.IsNullOrEmpty(itemobj.operator & "") Then
                '            Factory.ShowBalloonTip("醫美師必須指定!!")
                '            ctrl = cbxOperator
                '            is_validated = False
                '        End If

                '        If Not is_validated Then
                '            btnUpdate.Text = "更新"
                '            btnAdd.Enabled = False
                '            Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
                '            niddleItem = niddleItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
                '            BindingDetail()
                '            AddSplitter.Collapsed = False
                '            If ctrl IsNot Nothing Then
                '                ctrl.Focus()
                '            End If
                '            Exit Sub
                '        End If
                '    Catch ex As Exception

                '    End Try
                'End If

                e.Cell.Row.Cells("is_complete").Value = is_complete
                Dim dr As UltraDataRow = e.Cell.Row.ListObject
                CType(dr.Tag, therapy_niddle_item).is_complete = is_complete
                Dim rs = Treatment.instance.UpdateNiddleItem(CType(dr.Tag, therapy_niddle_item))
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

    Private Sub bwLoadComment_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadComment.DoWork
        e.Result = Treatment.instance.getCommentsAfterOperate(pkey)
    End Sub

    Private Sub bwLoadComment_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadComment.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim qry = e.Result
                        btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", qry.Count)
                    End Sub)
    End Sub

    Dim ordheader As ord010 = Nothing
    Dim custInfo As customer = Nothing
    Dim healDetail As heal_detail = Nothing
    Private Sub bwLoadHeader_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadHeader.DoWork
        niddleHeader = Treatment.instance.GetNiddleHeader(pkey)
        ordItem = OrderFactory.GetOrderItemByItemPkey(pkey)
        order_num = niddleHeader.order_num
        ordheader = OrderFactory.GetOrderByOrderNum(order_num)
        custInfo = CustFactory.instance.GetCustomer(ordheader.cust_id)

        Dim heal_detail_no As String = niddleHeader.heal_detail_no
        healDetail = Treatment.instance.GetHealDetail(heal_detail_no)
    End Sub

    Private Sub bwLoadHeader_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadHeader.RunWorkerCompleted
        BeginInvoke(Sub()
                        BindEmpCombo()
                        heal_detail_no = niddleHeader.heal_detail_no
                        lblOrderNum.Text = niddleHeader.order_num
                        lblCustName.Text = ordheader.cust_name
                        If ordItem IsNot Nothing Then
                            lblDetailFullName.Text = ordItem.detail_full_name
                        End If
                        btnPhoto.LoadInitData(custInfo, ordheader, ordItem)

                        BindingControls()
                        'RefreshGrid()
                        InitComment()

                        For Each gr In grdResult.Rows
                            Dim dc As therapy_niddle_item = gr.Tag
                            If Not dc.is_complete.HasValue Then
                                dc.is_complete = False
                            End If

                            If dc.is_complete Then
                                If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                                    gr.Cells("btnComplete").Activation = Activation.NoEdit
                                    gr.Cells("log_count").Activation = Activation.NoEdit
                                Else
                                    gr.Cells("btnComplete").Activation = Activation.Disabled
                                    gr.Cells("log_count").Activation = Activation.Disabled
                                End If
                            End If
                        Next

                        UpdateClassesStatus()
                        If Not bwLoadHeader.IsBusy AndAlso Not bwLoadItem.IsBusy Then
                            pb.Hide()
                        End If
                    End Sub)
    End Sub

    Private Sub bwLoadItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItem.DoWork
        niddleItems = Treatment.instance.GetNiddleItems(pkey)
        
    End Sub

    Private Sub bwLoadItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsResult.Rows.SetCount(niddleItems.Count)
                        For i As Integer = 0 To niddleItems.Count - 1
                            Dim gr = grdResult.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = niddleItems(i)
                            dr.Tag = niddleItems(i)
                            dr.SetCellValue("pkey", niddleItems(i).pkey)
                            dr.SetCellValue("niddle_pkey", niddleItems(i).niddle_pkey)
                            dr.SetCellValue("heal_detail_no", niddleItems(i).heal_detail_no)
                            dr.SetCellValue("comment", niddleItems(i).comment)
                            dr.SetCellValue("prescription", niddleItems(i).prescription)
                            dr.SetCellValue("doctor", niddleItems(i).doctor)
                            dr.SetCellValue("operator", niddleItems(i).operator)
                            dr.SetCellValue("doctor_name", niddleItems(i).doctor_name)
                            dr.SetCellValue("operator_name", niddleItems(i).operator_name)
                            dr.SetCellValue("create_id", niddleItems(i).create_id)
                            dr.SetCellValue("create_date", niddleItems(i).create_date)
                            dr.SetCellValue("Response", niddleItems(i).response)
                            dr.SetCellValue("response_name", niddleItems(i).response_name)
                            dr.SetCellValue("is_complete", niddleItems(i).is_complete)
                            dr.SetCellValue("log_count", niddleItems(i).log_count)
                        Next
                        grdResult.Update()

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

                        If Not bwLoadHeader.IsBusy AndAlso Not bwLoadItem.IsBusy Then
                            pb.Hide()
                        End If
                    End Sub)
    End Sub
End Class