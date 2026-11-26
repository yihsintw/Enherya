Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource

Public Class frmTherapyLaser

    Private _therapy_status As String
    Public Property therapy_status() As String
        Get
            Return _therapy_status
        End Get
        Set(ByVal value As String)
            _therapy_status = value
        End Set
    End Property

    Private _laserHeader As BeautyDAL.therapy_laser
    Public Property laserHeader() As BeautyDAL.therapy_laser
        Get
            Return _laserHeader
        End Get
        Set(ByVal value As BeautyDAL.therapy_laser)
            _laserHeader = value
        End Set
    End Property


    Private _laserIteas As List(Of therapy_laser_item)
    Public Property laserItems() As List(Of therapy_laser_item)
        Get
            Return _laserIteas
        End Get
        Set(ByVal value As List(Of therapy_laser_item))
            _laserIteas = value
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

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuProdOrder"
                Dim frm As New frmProdOrderDetail
                frm.ShowDialog(Me)
            Case "mnuSave"
                laserHeader.is_closed = cboIsClosed.Value
                laserHeader.closed_date = lblClosedDate.Tag
                laserHeader.closed_emp_id = lblClosedEmpName.Tag
                laserHeader.closed_emp_name = lblClosedEmpName.Text
                If laserHeader.is_closed Then
                    therapy_status = "TC"
                Else
                    therapy_status = "TP"
                End If
                Dim rs As ReturnStatus = Treatment.instance.UpdateLaser(laserHeader)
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

    Private Sub frmTherapyLaser_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwComments = Nothing
        bwLoadHeader = Nothing
        bwLoadHealDetail = Nothing
        bwLoadItems = Nothing
        bwLoadOrder = Nothing
        pb.Hide()
    End Sub

    Private Sub frmTherapyLaser_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        
    End Sub

    Sub InitComment()
        If String.IsNullOrEmpty(txtComment.Text) Then
            If laserHeader IsNot Nothing Then
                Dim heal_detail_no As String = laserHeader.heal_detail_no
                If Not bwLoadHealDetail.IsBusy Then
                    bwLoadHealDetail.RunWorkerAsync(heal_detail_no)
                End If
            End If
        End If
    End Sub

    Sub BindingControls()
        If laserHeader.laser_react.HasValue Then
            rbnYesReact.Checked = laserHeader.laser_react
            rbnNoReact.Checked = Not laserHeader.laser_react
        End If

        If laserHeader.sun_expose.HasValue Then
            rbnYesSun.Checked = laserHeader.sun_expose
            rbnNoSun.Checked = Not laserHeader.sun_expose
        End If

        If laserHeader.skin_level.HasValue Then
            Select Case laserHeader.skin_level
                Case 1
                    rbnSkinLevel1.Checked = True
                Case 2
                    rbnSkinLevel2.Checked = True
                Case 3
                    rbnSkinLevel3.Checked = True
            End Select
        End If

        If laserHeader.other_diseases.HasValue Then
            rbnYesDisease.Checked = laserHeader.other_diseases
            rbnNoDisease.Checked = Not laserHeader.other_diseases
        End If

        If laserHeader.other_therapy.HasValue Then
            rbnYesOtherTherapy.Checked = laserHeader.other_therapy
            rbnNoOtherTherapy.Checked = Not laserHeader.other_therapy
        End If

        txtSkinType.Value = laserHeader.skin_type

        txtCommentReact.Value = laserHeader.comment_react
        txtCommentDisease.Value = laserHeader.comment_disease
        txtCommentOtherTherapy.Value = laserHeader.comment_therapy
        txtComment.Value = laserHeader.comment

        lblClosedEmpName.Text = laserHeader.closed_emp_name
        lblClosedEmpName.Tag = laserHeader.closed_emp_id
        If laserHeader.closed_date <> Nothing Then
            lblClosedDate.Text = laserHeader.closed_date
            lblClosedDate.Tag = laserHeader.closed_date
        End If
        cboIsClosed.Value = IIf(laserHeader.is_closed = Nothing, False, laserHeader.is_closed)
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

        '取得雷射儀器
        'Dim lsrLst = LookupFactory.GetLaserEquipment()
        'cbxResponse.DataSource = lsrLst
        'cbxResponse.DisplayMember = "descr"
        'cbxResponse.ValueMember = "code"
    End Sub
    Sub LoadInit()
        Me.Text = String.Format("光療治療記錄單 - 訂單號碼 [{0}]", order_num)
        AddSplitter.Collapsed = True
        BindEmpCombo()
        If Not bwLoadHeader.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadHeader.RunWorkerAsync()
        End If
        
    End Sub

    ''' <summary>
    ''' 取得雷射儀器
    ''' </summary>
    ''' <remarks></remarks>
    Sub BindResponse()

    End Sub

    Private Sub rbnNoReact_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub rbnYesReact_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnYesReact.CheckedChanged
        If rbnYesReact.Checked Then
            pnlCommentReact.Visible = True
            laserHeader.laser_react = True
        End If
    End Sub

    Private Sub rbnNoReact_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnNoReact.CheckedChanged
        If rbnNoReact.Checked Then
            pnlCommentReact.Visible = False
            laserHeader.laser_react = False
        End If
    End Sub

    Private Sub rbnYesDisease_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnYesDisease.CheckedChanged
        If rbnYesDisease.Checked Then
            pnlCommentDisease.Visible = True
            laserHeader.other_diseases = True
        End If
    End Sub

    Private Sub rbnNoDisease_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnNoDisease.CheckedChanged
        If rbnNoDisease.Checked Then
            pnlCommentDisease.Visible = False
            laserHeader.other_diseases = False
        End If
    End Sub

    Private Sub rbnYesOtherTherapy_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnYesOtherTherapy.CheckedChanged
        If rbnYesOtherTherapy.Checked Then
            pnlOtherTherapy.Visible = True
            laserHeader.other_therapy = True
        End If
    End Sub

    Private Sub rbnNoOtherTherapy_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnNoOtherTherapy.CheckedChanged
        If rbnNoOtherTherapy.Checked Then
            pnlOtherTherapy.Visible = False
            laserHeader.other_therapy = False
        End If
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        laserHeader.comment = txtComment.Value
    End Sub

    Private Sub txtSkinType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSkinType.ValueChanged
        laserHeader.skin_type = txtSkinType.Value
    End Sub

    Private Sub txtCommentOtherTherapy_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentOtherTherapy.ValueChanged
        laserHeader.comment_therapy = txtCommentOtherTherapy.Value
    End Sub

    Private Sub txtCommentDisease_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentDisease.ValueChanged
        laserHeader.comment_disease = txtCommentDisease.Value
    End Sub

    Private Sub txtCommentReact_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentReact.ValueChanged
        laserHeader.comment_react = txtCommentReact.Value
    End Sub

    Private Sub rbnSkinLevel1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnSkinLevel1.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            laserHeader.skin_level = 1
        End If
    End Sub

    Private Sub rbnSkinLevel2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnSkinLevel2.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            laserHeader.skin_level = 2
        End If
    End Sub

    Private Sub rbnSkinLevel3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnSkinLevel3.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            laserHeader.skin_level = 3
        End If
    End Sub

    Private Sub rbnYesSun_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnYesSun.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            laserHeader.sun_expose = True
        End If
    End Sub

    Private Sub rbnNoSun_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnNoSun.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            laserHeader.sun_expose = False
        End If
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
        If laserHeader.classes <= laserItems.Count Then
            Factory.ShowBalloonTip("使用次數已滿" & vbCrLf & "不可再新增療程記錄單")
            Exit Sub
        End If

        If Not AllowEditRecordSheet(therapy_status) Then
            Exit Sub
        End If

        btnUpdate.Text = "加入"
        btnAdd.Enabled = False
        AddSplitter.Collapsed = False
        laserItem = New therapy_laser_item
        laserItem.pkey = Guid.NewGuid
        laserItem.laser_pkey = pkey
        laserItem.heal_detail_no = heal_detail_no
        laserItem.create_date = DateTime.Now
        laserItem.create_id = CurrentUser.instance.LoginInfo.emp_id
        laserItem.doctor = CurrentUser.instance.LoginInfo.emp_id
        laserItem.operator = CurrentUser.instance.LoginInfo.emp_id
        Dim detailObj = BeautyBase.Treatment.instance.GetHealDetail(heal_detail_no)
        BindingDetail()
        dtpCreateDate.SelectAll()
    End Sub
    Sub BindingDetail()
        dtpCreateDate.DataBindings.Clear()
        txtResponse.DataBindings.Clear()
        txtEnergy.DataBindings.Clear()
        cbxDoctor.DataBindings.Clear()
        cbxOperator.DataBindings.Clear()
        txtCommentAdd.DataBindings.Clear()

        dtpCreateDate.DataBindings.Add("value", laserItem, "create_date", True, DataSourceUpdateMode.OnPropertyChanged)
        txtEnergy.DataBindings.Add("value", laserItem, "energy", True, DataSourceUpdateMode.OnPropertyChanged)
        txtResponse.DataBindings.Add("value", laserItem, "response", True, DataSourceUpdateMode.OnPropertyChanged)

        cbxDoctor.DataBindings.Add("value", laserItem, "doctor", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxOperator.DataBindings.Add("value", laserItem, "operator", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCommentAdd.DataBindings.Add("value", laserItem, "comment", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "log_count"
                Dim pkey_log = CType(e.Cell.Row.Tag, therapy_laser_item).pkey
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
                '        Dim itemobj As therapy_laser_item = e.Cell.Row.Tag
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
                '            laserItem = laserItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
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
                Dim gr = e.Cell.Row
                Dim dr As UltraDataRow = gr.ListObject
                CType(dr.Tag, therapy_laser_item).is_complete = is_complete
                Dim rs = Treatment.instance.UpdateLaserItem(CType(dr.Tag, therapy_laser_item))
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

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row IsNot Nothing Then
            If Not CType(e.Row.Tag, therapy_laser_item).is_complete.HasValue Then
                CType(e.Row.Tag, therapy_laser_item).is_complete = False
            End If
            Dim is_completed = CType(e.Row.Tag, therapy_laser_item).is_complete
            If is_completed = False Then
                btnUpdate.Text = "更新"
                btnAdd.Enabled = False
                Dim pkey As Guid = e.Row.Cells("pkey").Value
                laserItem = laserItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If laserItem.app_pkey.HasValue Then
                    dtpCreateDate.Enabled = False
                Else
                    dtpCreateDate.Enabled = True
                End If
                BindingDetail()
                AddSplitter.Collapsed = False
            Else
                MessageBox.Show("狀態已經完成" & vbCrLf & "不可再變更", "系統提示", MessageBoxButtons.OK)
            End If
            
            'dtpCreateDate.SelectAll()
        End If
        
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        btnAdd.Enabled = True
        AddSplitter.Collapsed = True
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
        laserItem.is_complete = True
        If Not bwUpdateItem.IsBusy Then
            pb.ShowLoadingBar("更新中...")
            bwUpdateItem.RunWorkerAsync()
        End If
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub RefreshGrid()
        If Not bwLoadItems.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadItems.RunWorkerAsync()
        End If
        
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
        If grdResult.ActiveRow IsNot Nothing Then
            Dim obj As therapy_laser_item = CType(grdResult.ActiveRow.ListObject, UltraDataRow).Tag
            If obj.app_pkey IsNot Nothing Then
                e.Cancel = True
                MessageBox.Show("該筆記錄由預約系統建立" & vbCrLf & "不可由此移除", "系統提示")
                Exit Sub
            End If
        End If

        If MessageBox.Show("你確定移除這筆記錄?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            Dim pkey As Guid = e.Rows(0).Cells("pkey").Value
            Dim rs As ReturnStatus = Treatment.instance.DeleteTherapyItem(pkey, Treatment.enuTherapyType.Laser)
            If rs.IsSuccess Then
                laserItems.Remove(laserItems.Where(Function(p) p.pkey = pkey).FirstOrDefault)
                RefreshGrid()
                Factory.ShowBalloonTip("移除成功")
            Else
                Factory.ShowBalloonTip(rs.message, "移除失敗")
            End If
        End If
        e.Cancel = True
    End Sub

    Private Sub dtpCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpCreateDate.ValueChanged
        If laserItem IsNot Nothing Then
            laserItem.create_date = dtpCreateDate.Value
        End If
    End Sub

    Private Sub cbxResponse_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtCommentAdd_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentAdd.ValueChanged
        If laserItem IsNot Nothing Then
            laserItem.comment = txtCommentAdd.Value
        End If
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If grdResult.ActiveRow IsNot Nothing Then
            grdResult.ActiveRow.Delete()
        End If
    End Sub

    Private Sub grdResult_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles grdResult.Paint
        If grdResult.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = AddSplitter.Collapsed
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnCommentAfterOperate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCommentAfterOperate.Click
        Dim frm As New frmCommentAfterOperate
        frm.heal_detail_no = laserHeader.heal_detail_no
        frm.pkey_item = laserHeader.pkey
        frm.orderItem = ordItem
        frm.orderObj = ordHeader
        frm.healDetail = healDetail

        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", frm.GetCommentCount)
        End If
    End Sub

    Private Sub cboIsClosed_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboIsClosed.SelectionChangeCommitted
        If cboIsClosed.Value Then
            lblClosedDate.Text = Date.Today.ToString("yyyy/MM/dd")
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

    Sub UpdateClassesStatus()
        lblClasses.Text = String.Format("{0} / ({1}) 堂", laserHeader.classes, laserItems.Where(Function(p) p.is_complete.HasValue AndAlso p.is_complete = True).ToList().Count)
    End Sub

    Private Sub bwLoadItems_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItems.DoWork
        laserItems = Treatment.instance.GetLaserItems(pkey)
    End Sub

    Private Sub bwLoadItems_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItems.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsLogs.Rows.SetCount(laserItems.Count)
                        For i As Integer = 0 To laserItems.Count - 1
                            Dim gr = grdResult.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = laserItems(i)
                            dr.Tag = laserItems(i)

                            dr.SetCellValue("pkey", laserItems(i).pkey)
                            dr.SetCellValue("laser_pkey", laserItems(i).laser_pkey)
                            dr.SetCellValue("heal_detail_no", laserItems(i).heal_detail_no)
                            dr.SetCellValue("response", laserItems(i).response)
                            dr.SetCellValue("response_name", laserItems(i).response_name)
                            dr.SetCellValue("energy", laserItems(i).energy)
                            dr.SetCellValue("comment", laserItems(i).comment)
                            dr.SetCellValue("doctor", laserItems(i).doctor)
                            dr.SetCellValue("operator", laserItems(i).operator)
                            dr.SetCellValue("doctor_name", laserItems(i).doctor_name)
                            dr.SetCellValue("operator_name", laserItems(i).operator_name)
                            dr.SetCellValue("create_id", laserItems(i).create_id)
                            dr.SetCellValue("create_date", laserItems(i).create_date)
                            If Not laserItems(i).is_complete.HasValue Then
                                laserItems(i).is_complete = False
                            End If
                            dr.SetCellValue("is_complete", laserItems(i).is_complete)
                            dr.SetCellValue("log_count", laserItems(i).log_count)
                            gr.Update()
                        Next
                        UpdateClassesStatus()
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
                            Dim dc As therapy_laser_item = gr.Tag
                            If dc.is_complete = True Then
                                If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                                    gr.Cells("btnComplete").Activation = Activation.NoEdit
                                    gr.Cells("log_count").Activation = Activation.NoEdit
                                Else
                                    gr.Cells("btnComplete").Activation = Activation.Disabled
                                    gr.Cells("log_count").Activation = Activation.Disabled
                                End If
                            End If
                        Next
                        pb.Hide()
                    End Sub)
    End Sub

    Dim ordItem As ord010_item
    Dim custObj As customer
    Private Sub bwLoadHeader_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadHeader.DoWork
        laserHeader = Treatment.instance.GetLaserHeader(pkey)
        order_num = laserHeader.order_num
        ordHeader = OrderFactory.GetOrderByOrderNum(order_num)

        ordItem = OrderFactory.GetOrderItemByItemPkey(pkey)
        custObj = CustFactory.instance.GetCustomer(ordHeader.cust_id)
    End Sub

    Private Sub bwLoadHeader_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadHeader.RunWorkerCompleted
        BeginInvoke(Sub()
                        If laserHeader Is Nothing Then
                            laserHeader = Treatment.instance.CreateLaserHeader(pkey)
                            Treatment.instance.UpdateLaser(laserHeader)
                        End If
                        order_num = laserHeader.order_num
                        heal_detail_no = laserHeader.heal_detail_no
                        lblOrderNum.Text = laserHeader.order_num

                        If Not bwComments.IsBusy Then
                            bwComments.RunWorkerAsync()
                        End If


                        lblCustName.Text = ordHeader.cust_name
                        'laserItems = Treatment.instance.GetLaserItems(pkey)
                        If ordItem IsNot Nothing Then
                            lblDetailFullName.Text = ordItem.detail_full_name
                        End If
                        btnPhoto.LoadInitData(custObj, ordHeader, ordItem)

                        BindingControls()
                        RefreshGrid()
                        InitComment()
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwComments_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwComments.DoWork
        e.Result = Treatment.instance.getCommentsAfterOperate(laserHeader.pkey)

    End Sub

    Private Sub bwComments_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwComments.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim qry = e.Result
                        btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", qry.Count)
                    End Sub)
    End Sub
    Dim ordHeader As ord010
    

    Dim healDetail As heal_detail
    Private Sub bwLoadHealDetail_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadHealDetail.DoWork
        heal_detail_no = e.Result
        healdetail = Treatment.instance.GetHealDetail(heal_detail_no)
    End Sub

    Private Sub bwLoadHealDetail_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadHealDetail.RunWorkerCompleted
        BeginInvoke(Sub()
                        If healDetail IsNot Nothing Then
                            txtComment.Text = healDetail.instruction
                        End If
                    End Sub)
    End Sub

    Private Sub bwUpdateItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateItem.DoWork
        e.Result = Treatment.instance.UpdateLaserItem(laserItem)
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
                        pb.Hide()
                    End Sub)
    End Sub
End Class