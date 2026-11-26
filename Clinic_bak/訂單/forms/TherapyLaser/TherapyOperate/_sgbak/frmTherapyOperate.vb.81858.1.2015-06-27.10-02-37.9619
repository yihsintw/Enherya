Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frmTherapyOperate
    Private _therapy_status As String
    Public Property therapy_status() As String
        Get
            Return _therapy_status
        End Get
        Set(ByVal value As String)
            _therapy_status = value
        End Set
    End Property

    Private _log_type As String
    Public Property log_type() As String
        Get
            Return _log_type
        End Get
        Set(ByVal value As String)
            _log_type = value
        End Set
    End Property

    Private _operateHeader As BeautyDAL.therapy_operate
    Public Property operateHeader() As BeautyDAL.therapy_operate
        Get
            Return _operateHeader
        End Get
        Set(ByVal value As BeautyDAL.therapy_operate)
            _operateHeader = value
        End Set
    End Property


    Private _operateItems As List(Of therapy_operate_log)
    Public Property operateItems() As List(Of therapy_operate_log)
        Get
            Return _operateItems
        End Get
        Set(ByVal value As List(Of therapy_operate_log))
            _operateItems = value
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

    Private _detailObj As heal_detail
    Public Property detailObj() As heal_detail
        Get
            Return _detailObj
        End Get
        Set(ByVal value As heal_detail)
            _detailObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuProdOrder"
                main.OpenApp("CustTran")
            Case "mnuSave"
                operateHeader.is_closed = cboIsClosed.Value
                operateHeader.closed_date = lblClosedDate.Tag
                operateHeader.closed_emp_id = lblClosedEmpName.Tag
                operateHeader.closed_emp_name = lblClosedEmpName.Text

                Dim rs As ReturnStatus = Treatment.instance.UpdateOperate(operateHeader)
                If rs.IsSuccess Then
                    Dim newObj As therapy_operate_log
                    Dim logs As New List(Of therapy_operate_log)
                    Dim assistants As New List(Of therapy_operate_assistant)

                    For Each item As UltraDataRow In dsOperateLog.Rows
                        newObj = New therapy_operate_log
                        logs.Add(newObj)
                        With newObj
                            .pkey = item.GetCellValue("pkey")
                            .pkey_operate = item.GetCellValue("pkey_operate")
                            .operate_date = item.GetCellValue("operate_date")
                            .operate_item = item.GetCellValue("operate_item")
                            .operate_description = item.GetCellValue("operate_description")
                            If IsNumeric(item.GetCellValue("operate_start_hour")) Then
                                .operate_start_hour = Convert.ToInt32(item.GetCellValue("operate_start_hour"))
                            End If
                            If IsNumeric(item.GetCellValue("operate_start_minute")) Then
                                .operate_start_minute = Convert.ToInt32(item.GetCellValue("operate_start_minute"))
                            End If
                            If IsNumeric(item.GetCellValue("operate_end_hour")) Then
                                .operate_end_hour = Convert.ToInt32(item.GetCellValue("operate_end_hour"))
                            End If
                            If IsNumeric(item.GetCellValue("operate_end_minute")) Then
                                .operate_end_minute = Convert.ToInt32(item.GetCellValue("operate_end_minute"))
                            End If
                            .doctor = item.GetCellValue("doctor")
                            .nurse = item.GetCellValue("nurse")
                        End With

                        For Each asst As UltraDataRow In item.GetChildRows("assistants")
                            Dim newAsst As New therapy_operate_assistant
                            newAsst.pkey = asst.GetCellValue("pkey")
                            newAsst.pkey_log = asst.GetCellValue("pkey_log")
                            newAsst.emp_id = asst.GetCellValue("emp_id")
                            newAsst.emp_name = asst.GetCellValue("emp_name")
                            assistants.Add(newAsst)
                        Next
                    Next
                    rs = Treatment.instance.UpdateOperateItems(pkey, logs)
                    If rs.IsSuccess Then
                        Dim pkey_log As Guid
                        For Each pkey_asst In assistants.Select(Function(p) p.pkey_log).ToList().Distinct()
                            pkey_log = pkey_asst
                            Dim asstlst = assistants.Where(Function(p) p.pkey_log = pkey_log).ToList()
                            Treatment.instance.UpdateOperateAssistants(pkey_log, asstlst)
                        Next

                        Dim newComment As therapy_operate_comment
                        Dim cmts As New List(Of therapy_operate_comment)
                        grdComment.PerformAction(UltraGridAction.ExitEditMode)
                        For Each item As UltraDataRow In dsComments.Rows
                            newComment = New therapy_operate_comment
                            cmts.Add(newComment)
                            With newComment
                                .pkey = item.GetCellValue("pkey")
                                .pkey_operate = item.GetCellValue("pkey_operate")
                                .comment = item.GetCellValue("comment")
                                .create_id = item.GetCellValue("create_id")
                                .create_date = item.GetCellValue("create_date")
                            End With
                        Next
                        rs = Treatment.instance.UpdateOperateComments(pkey, cmts)
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("更新成功")
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            Factory.ShowBalloonTip(rs.message, "更新失敗")
                        End If
                    Else
                        Factory.ShowBalloonTip(rs.message, "更新失敗")
                    End If
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub

    Private Sub frmTherapyLaser_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        RefreshGrid()
    End Sub

    Sub BindControls()
        lblClosedEmpName.Text = operateHeader.closed_emp_name
        lblClosedEmpName.Tag = operateHeader.closed_emp_id
        If operateHeader.closed_date <> Nothing Then
            lblClosedDate.Text = operateHeader.closed_date
            lblClosedDate.Tag = operateHeader.closed_date
        End If
        'cboIsClosed.DataBindings.Add("value", operateHeader, "is_closed", True, DataSourceUpdateMode.OnPropertyChanged, False)
        cboIsClosed.Value = IIf(operateHeader.is_closed = Nothing, False, operateHeader.is_closed)
    End Sub

    Sub LoadInit()
        Select Case log_type
            Case "O"
                Me.Text = String.Format("手術記錄表 - 訂單號碼 [{0}]", order_num)
                lblTitle.Text = "手術記錄表"
            Case "D"
                Me.Text = String.Format("溶脂記錄表 - 訂單號碼 [{0}]", order_num)
                lblTitle.Text = "溶脂記錄表"
        End Select


        operateHeader = Treatment.instance.GetOperateHeader(pkey)

        order_num = operateHeader.order_num
        heal_detail_no = operateHeader.heal_detail_no
        lblOrderNum.Text = operateHeader.order_num

        BindControls

        detailObj = Treatment.instance.GetHealDetail(heal_detail_no)
        lblDetailFullName.Text = detailObj.qualified_full_name
        Dim ordHeader = OrderFactory.GetOrderByOrderNum(order_num)
        lblCustName.Text = ordHeader.cust_name

        operateItems = Treatment.instance.GetOperateItems(pkey)

        Dim qry = Treatment.instance.getCommentsAfterOperate(operateHeader.pkey)
        btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", qry.Count)

        Dim custObj = CustFactory.instance.GetCustomer(ordHeader.cust_id)
        Dim ordItem = OrderFactory.GetOrderItemByItemPkey(pkey)
        btnPhoto.LoadInitData(custObj, ordHeader, ordItem)
    End Sub

    ''' <summary>
    ''' 取得雷射儀器
    ''' </summary>
    ''' <remarks></remarks>
    Sub BindResponse()

    End Sub

    Private _LaserItem As therapy_laser_item
    Public Property laserItem() As therapy_laser_item
        Get
            Return _LaserItem
        End Get
        Set(ByVal value As therapy_laser_item)
            _LaserItem = value
        End Set
    End Property

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If Not AllowEditRecordSheet(therapy_status) Then
            Exit Sub
        End If

        Dim frm As New frmOperateDetail(pkey, heal_detail_no)
        frm.formMode = frmOperateDetail.enuFormMode.create
        frm.detailObj = detailObj
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim createObj As therapy_operate_log = frm.operateLog
            Dim dr = grdResult.Rows.Band.AddNew()
            With dr
                .Tag = createObj
                .Cells("pkey").Value = createObj.pkey
                .Cells("pkey_operate").Value = createObj.pkey_operate
                .Cells("operate_date").Value = createObj.operate_date
                .Cells("operate_item").Value = createObj.operate_item
                .Cells("operate_item_name").Value = createObj.operate_item_name
                .Cells("operate_description").Value = createObj.operate_description
                .Cells("operate_start_hour").Value = createObj.operate_start_hour
                .Cells("operate_start_minute").Value = createObj.operate_start_minute
                .Cells("operate_end_hour").Value = createObj.operate_end_hour
                .Cells("operate_end_minute").Value = createObj.operate_end_minute
                .Cells("doctor").Value = createObj.doctor
                .Cells("nurse").Value = createObj.nurse
                .Cells("doctor_name").Value = createObj.doctor_name
                '.Cells("nurse_name").Value = createObj.nurse_name
                .Cells("nurse_count").Value = frm.GetAssistants.Count
                .Cells("operate_class").Value = createObj.operate_class
                .Update()

                Dim qryAssist = frm.GetAssistants
                dsOperateLog.Rows(dr.Index).GetChildRows("assistants").Clear()
                dsOperateLog.Rows(dr.Index).GetChildRows("assistants").SetCount(qryAssist.Count)
                For j As Integer = 0 To qryAssist.Count - 1
                    Dim drr = dr.ChildBands("assistants").Rows(j)
                    drr.Tag = qryAssist(j)
                    drr.Cells("pkey").Value = qryAssist(j).pkey
                    drr.Cells("pkey_log").Value = qryAssist(j).pkey_log
                    drr.Cells("emp_name").Value = qryAssist(j).emp_name
                    drr.Cells("emp_id").Value = qryAssist(j).emp_id
                    drr.Update()
                Next

            End With
            If operateItems.Where(Function(p) p.pkey = createObj.pkey).FirstOrDefault Is Nothing Then
                operateItems.Add(createObj)
            End If
        End If
    End Sub
    Sub BindingDetail()
        'dtpCreateDate.DataBindings.Clear()
        'txtEnergy.DataBindings.Clear()
        'cbxResponse.DataBindings.Clear()
        'cbxDoctor.DataBindings.Clear()
        'cbxOperator.DataBindings.Clear()
        'txtCommentAdd.DataBindings.Clear()

        'dtpCreateDate.DataBindings.Add("value", laserItem, "create_date")
        'txtEnergy.DataBindings.Add("value", laserItem, "energy")
        'cbxResponse.DataBindings.Add("value", laserItem, "response")
        'cbxDoctor.DataBindings.Add("value", laserItem, "doctor")
        'cbxOperator.DataBindings.Add("value", laserItem, "operator")
        'txtCommentAdd.DataBindings.Add("value", laserItem, "comment")
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Dim frm As New frmOperateDetail(pkey, heal_detail_no)
        frm.formMode = frmOperateDetail.enuFormMode.modify
        frm.operateLog = e.Row.Tag
        frm.detailObj = detailObj
        Dim asstLst As New List(Of therapy_operate_assistant)
        For Each item In e.Row.ChildBands("assistants").Rows
            Dim newObj As New therapy_operate_assistant
            newObj.pkey = item.Cells("pkey").Value
            newObj.pkey_log = item.Cells("pkey_log").Value
            newObj.emp_id = item.Cells("emp_id").Value
            newObj.emp_name = item.Cells("emp_name").Value
            asstLst.Add(newObj)
        Next
        frm.asstLst = asstLst

        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim createObj As therapy_operate_log = frm.operateLog
            Dim dr = e.Row
            With e.Row
                .Tag = createObj
                .Cells("operate_date").Value = createObj.operate_date
                .Cells("operate_item").Value = createObj.operate_item
                .Cells("operate_item_name").Value = createObj.operate_item_name
                .Cells("operate_description").Value = createObj.operate_description
                .Cells("operate_start_hour").Value = createObj.operate_start_hour
                .Cells("operate_start_minute").Value = createObj.operate_start_minute
                .Cells("operate_end_hour").Value = createObj.operate_end_hour
                .Cells("operate_end_minute").Value = createObj.operate_end_minute
                .Cells("doctor").Value = createObj.doctor
                .Cells("nurse").Value = createObj.nurse
                .Cells("doctor_name").Value = createObj.doctor_name
                '.Cells("nurse_name").Value = createObj.nurse_name
                .Cells("operate_class").Value = createObj.operate_class
            End With

            Dim qryAssist = frm.GetAssistants
            e.Row.Cells("nurse_count").Value = qryAssist.Count

            e.Row.Update()

            dsOperateLog.Rows(dr.Index).GetChildRows("assistants").Clear()
            dsOperateLog.Rows(dr.Index).GetChildRows("assistants").SetCount(qryAssist.Count)
            For j As Integer = 0 To qryAssist.Count - 1
                Dim drr = dr.ChildBands("assistants").Rows(j)
                drr.Tag = qryAssist(j)
                drr.Cells("pkey").Value = qryAssist(j).pkey
                drr.Cells("pkey_log").Value = qryAssist(j).pkey_log
                drr.Cells("emp_name").Value = qryAssist(j).emp_name
                drr.Cells("emp_id").Value = qryAssist(j).emp_id
                drr.Update()
            Next
        End If



    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        btnAdd.Enabled = True
        AddSplitter.Collapsed = True
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim rs As ReturnStatus = Treatment.instance.UpdateLaserItem(laserItem)
        'If rs.IsSuccess Then
        '    RefreshGrid()
        '    btnAdd.Enabled = True
        '    AddSplitter.Collapsed = True
        '    Factory.ShowBalloonTip(String.Format("{0}成功", btnUpdate.Text))
        'Else
        '    Factory.ShowBalloonTip(rs.message, String.Format("{0}失敗", btnUpdate.Text))
        'End If
    End Sub

    Sub RefreshGrid()
        Dim comments = Treatment.instance.getComments(pkey)
        dsComments.Rows.SetCount(comments.Count)
        For i As Integer = 0 To comments.Count - 1
            Dim dr = grdComment.Rows(i)
            With dr
                .Tag = comments(i)
                .Cells("pkey").Value = comments(i).pkey
                .Cells("pkey_operate").Value = comments(i).pkey_operate
                .Cells("comment").Value = comments(i).comment
                .Cells("create_id").Value = comments(i).create_id
                .Cells("create_date").Value = comments(i).create_date
                .Cells("create_name").Value = comments(i).create_name
                .Update()
            End With
        Next

        operateItems = Treatment.instance.GetOperateItems(pkey)
        dsOperateLog.Rows.Clear()
        dsOperateLog.Rows.SetCount(operateItems.Count)
        Dim pkey_log As Guid
        For i As Integer = 0 To operateItems.Count - 1
            Dim dr = grdResult.Rows(i)
            With operateItems(i)
                dr.Tag = operateItems(i)
                dr.Cells("pkey").Value = .pkey
                pkey_log = .pkey
                dr.Cells("pkey_operate").Value = .pkey_operate
                dr.Cells("operate_date").Value = .operate_date
                dr.Cells("operate_item").Value = .operate_item
                dr.Cells("operate_item_name").Value = .operate_item_name
                dr.Cells("operate_description").Value = .operate_description
                dr.Cells("operate_start_hour").Value = .operate_start_hour
                dr.Cells("operate_start_minute").Value = .operate_start_minute
                dr.Cells("operate_end_hour").Value = .operate_end_hour
                dr.Cells("operate_end_minute").Value = .operate_end_minute
                dr.Cells("doctor").Value = .doctor
                dr.Cells("doctor_name").Value = .doctor_name
                dr.Cells("nurse").Value = .nurse
                dr.Cells("nurse_name").Value = .nurse_name

                Dim qryAssist = Treatment.instance.GetTherapyOperateAssistants(pkey_log)
                dr.Cells("nurse_count").Value = qryAssist.Count
                dr.Update()
                dsOperateLog.Rows(dr.Index).GetChildRows("assistants").SetCount(qryAssist.Count)
                For j As Integer = 0 To qryAssist.Count - 1
                    Dim drr = dr.ChildBands("assistants").Rows(j)
                    drr.Tag = qryAssist(j)
                    drr.Cells("pkey").Value = qryAssist(j).pkey
                    drr.Cells("pkey_log").Value = qryAssist(j).pkey_log
                    drr.Cells("emp_name").Value = qryAssist(j).emp_name
                    drr.Cells("emp_id").Value = qryAssist(j).emp_id
                    drr.Update()
                Next

            End With
        Next
        lblClasses.Text = String.Format("{0} / ({1}) 堂", operateHeader.classes, operateItems.Count)
    End Sub

    Private Sub AddSplitter_CollapsedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddSplitter.CollapsedChanged
        If AddSplitter.Collapsed = False Then
            If laserItem Is Nothing Then
                btnAdd.PerformClick()
            End If
        Else
            laserItem = Nothing
        End If
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        If MessageBox.Show("你確定移除這筆記錄?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            'Dim pkey As Guid = e.Rows(0).Cells("pkey").Value
            'Dim rs As ReturnStatus = Treatment.instance.DeleteTherapyItem(pkey, Treatment.enuTherapyType.Laser)
            'If rs.IsSuccess Then
            '    operateItems.Remove(operateItems.Where(Function(p) p.pkey = pkey).FirstOrDefault)
            '    RefreshGrid()
            '    Factory.ShowBalloonTip("移除成功")
            'Else
            '    Factory.ShowBalloonTip(rs.message, "移除失敗")
            'End If
            e.Cancel = True
        End If
    End Sub

    Private Sub dtpCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.create_date = dtpCreateDate.Value
        'End If
    End Sub

    Private Sub txtEnergy_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.energy = txtEnergy.Value
        'End If
    End Sub

    Private Sub cbxResponse_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.response = cbxResponse.Value
        'End If
    End Sub

    Private Sub txtCommentAdd_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.comment = txtCommentAdd.Value
        'End If
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If grdResult.ActiveRow IsNot Nothing Then
            grdResult.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdResult_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles grdResult.Paint
        If grdResult.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnAddComment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddComment.Click
        Dim dr As UltraGridRow = grdComment.Rows.Band.AddNew
        dr.Cells("pkey").Value = Guid.NewGuid
        dr.Cells("pkey_operate").Value = operateHeader.pkey
        dr.Cells("create_id").Value = CurrentUser.instance.LoginInfo.emp_id
        dr.Cells("create_name").Value = CurrentUser.instance.LoginInfo.emp_name
        dr.Cells("create_date").Value = DateTime.Now()
        dr.Update()
    End Sub

    Private Sub grdComment_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdComment.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show("確定移除此備註?", "刪除備註警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        End If
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        'btnRemove.Enabled = True
    End Sub

    Private Sub btnCommentAfterOperate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCommentAfterOperate.Click
        Dim frm As New frmCommentAfterOperate
        frm.heal_detail_no = operateHeader.heal_detail_no
        frm.pkey_item = operateHeader.pkey
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", frm.GetCommentCount)
        End If
    End Sub

    Private Sub cboIsClosed_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboIsClosed.SelectionChangeCommitted
        'operateHeader.is_closed = cboIsClosed.Value
        If operateHeader.is_closed Then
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
End Class