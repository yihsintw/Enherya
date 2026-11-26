Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports Infragistics.Win.UltraWinDataSource

Public Class FrmAppointmentConfirm
    Private Const app_code As String = "ModApp"
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuViewOrder"
                If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.Key = "order_header" Then
                    Dim order_num As String = grdResult.ActiveRow.Cells("order_num").Value
                    Dim frm As New frmOrderViewer
                    frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                    frm.ShowOrderInfo(order_num)
                    frm.ShowDialog(Me)
                End If
            Case "mnuExit"
                Me.Close()
            Case "mnuEdit"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow Is Nothing Then
                    BeautyBase.Factory.ShowBalloonTip("請先選要要修改的排程")
                    Exit Sub
                End If
                Dim app As appointmentB = grdResult.ActiveRow.Tag
                If app.SignIn.HasValue AndAlso app.SignIn = True Then
                    Factory.ShowBalloonTip("預約已確認" & vbCrLf & "無法作修改!" & vbCrLf & "如果修改排程" & vbCrLf & "請先取消排程預約確認")
                    Exit Sub
                End If

                Dim frm As New FrmAppointmentSearchEditor
                frm.appObj = app
                frm.currentFormMode = Factory.enuFormMode.Edit
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    Dim idx As Integer = grdResult.ActiveRow.Index
                    btnSearch.PerformClick()
                    grdResult.ActiveRow = grdResult.Rows(idx)
                End If
            Case "mnuDelete"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
                    Exit Sub
                End If

                If grdResult.ActiveRow Is Nothing Then
                    BeautyBase.Factory.ShowBalloonTip("請先選要要刪除的排程")
                    Exit Sub
                End If
                Dim app As appointmentB = CType(grdResult.ActiveRow.Tag, appointmentB)
                Dim grow As UltraGridRow = grdResult.ActiveRow
                If app.SignIn.HasValue AndAlso app.SignIn = True Then
                    Factory.ShowBalloonTip("排程已確認" & vbCrLf & "如要刪除此排程" & vbCrLf & "請先取消排程預約確認!")
                    Exit Sub
                End If
                If MessageBox.Show(String.Format("你確定要刪除這個排程?" & vbCrLf & "客戶: {0}" & vbCrLf & "排程時間: {1} 到 {2}", grow.GetCellValue("cust_name"), grow.GetCellValue("StartDateTime"), grow.GetCellValue("EndDateTime")), "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    Dim pkey As Guid = grow.GetCellValue("pkey")
                    Dim rs As BeautyBase.ReturnStatus = BeautyBase.ScheduleFactory.DeleteAppoint(pkey)
                    If rs.IsSuccess Then
                        btnSearch.PerformClick()
                        BeautyBase.Factory.ShowBalloonTip("刪除排程完成")
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除排程失敗")
                    End If
                End If
            Case "mnuAppointment"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                My.Forms.frmAppointment.Show(My.Forms.main)
                Me.Close() ' Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuSignIn"
                If Not Emp.Permission("Register", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If
                My.Forms.FrmSignInList.Show(My.Forms.main)
                Me.Close() ' Me.DialogResult = Windows.Forms.DialogResult.OK
        End Select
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
        dtpDate.Value = Date.Today
        dtpDate2.Value = Date.Today
        cbxCheckOut.Value = "A"
        LoadInit()
    End Sub

    Sub LoadEventNames()
        Dim lookuplist As New List(Of LookupString)
        Dim lst = ScheduleFactory.GetAppointmentEvents()
        For Each item In lst
            lookuplist.Add(New LookupString() With {.descr = item.event_name, .code = item.event_name})
        Next
        lookuplist.Insert(0, New LookupString() With {.descr = "全部", .code = ""})
        'cbxEventName.DataSource = lookuplist
        'cbxEventName.DisplayMember = "descr"
        'cbxEventName.ValueMember = "code"
        'cbxEventName.Value = "療程"
    End Sub
    Sub LoadInit()
        cbxStatus.Value = "U"
        LoadEventNames()
    End Sub

    Private Sub btnEmpSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmpSearch.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtEmpName.Text = frm.returnEMP.emp_name
        End If
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.frmSelectCustomer
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtCustName.Text = frm.returnCustomer.cust_name
        End If
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim emp_name As String = txtEmpName.Text
        Dim cust_name As String = txtCustName.Text
        Dim event_name As String = "療程"
        Dim status As String = cbxStatus.Value
        Dim order_num As String = txtOrderNum.Text
        Dim dte As Object = dtpDate.Value
        Dim dte2 As Object = dtpDate2.Value
        Dim checkOut As String = cbxCheckOut.Value

        Dim dic As New Dictionary(Of String, Object)
        dic.Add("event_name", event_name)
        dic.Add("emp_name", emp_name)
        dic.Add("cust_name", cust_name)
        dic.Add("status", status)
        dic.Add("order_num", order_num)
        dic.Add("dte", dte)
        dic.Add("dte2", dte2)
        dic.Add("checkout", checkOut)

        If Not bwLoad.IsBusy Then
            pb.ShowProgressBar()
            bwLoad.RunWorkerAsync(dic)
        End If
    End Sub

    Private Sub grdResult_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.AfterCellUpdate

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub grdResult_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "main", "order_header"
                e.Row.Expanded = Not e.Row.Expanded

                'If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                '    Exit Sub
                'End If

                'Dim app As appointmentB = e.Row.Tag
                'If app IsNot Nothing AndAlso String.IsNullOrEmpty(app.cust_name & "") Then
                '    For Each item In app.Subject.Split(vbCrLf)
                '        If item.Contains("姓名:") Then
                '            app.cust_name = item.Replace("姓名:", "").Replace(Chr(10), "").Trim()
                '            Exit For
                '        End If
                '    Next
                'End If

                'Dim frmEditor As New FrmAppointmentSearchEditor
                'frmEditor.appObj = app
                'frmEditor.currentFormMode = BeautyBase.Factory.FormMode.Edit
                'If app.orditem_pkey.HasValue Then
                '    frmEditor.ordItem = BeautyBase.OrderFactory.GetOrderItemByItemPkey(app.orditem_pkey)
                'End If

                'If frmEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
                '    'BeautyBase.Factory.ShowBalloonTip("更新完成")
                '    'Dim idx As Integer = e.Row.Index
                '    If frmEditor.currentFormMode = Factory.FormMode.Delete Then
                '        Dim rs = ScheduleFactory.DeleteAppoint(app.pkey)
                '        If Not rs.IsSuccess Then
                '            Factory.ShowBalloonTip(rs.message, "刪除預約排程失敗")
                '            Exit Sub
                '        End If
                '    End If
                '    btnSearch.PerformClick()
                'End If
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


    Private Sub grdResult_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        Dim pkey As Guid
        Dim order_num As String
        If e.Cell.Row.Band.Key = "main" Then
            Select Case e.Cell.Column.Key
                Case "btnConfirm"
                    pkey = e.Cell.Row.Cells("pkey").Value
                    Dim app As appointmentB = e.Cell.Row.Tag

                    If e.Cell.Row.Cells("SignIn").Value <> True Then
                        Dim event_name As String = e.Cell.Row.Cells("event_name").Value
                        If event_name = "療程" Then
                            order_num = app.order_num
                            Dim intPayment As Integer, intBalance As Integer
                            If Not String.IsNullOrEmpty(order_num) Then
                                OrderFactory.GetOrderBalance(order_num, intPayment, intBalance)
                                If intBalance > 0 Then
                                    Factory.ShowBalloonTip(String.Format("訂單餘款({0})尚未付清" & vbCrLf & "請先確認付清款項" & vbCrLf & "再確認此排程", intBalance.ToString("$#,##0")))
                                    Exit Sub
                                End If
                            End If
                        End If
                        e.Cell.Row.Cells("SignIn").Value = True
                        app.SignIn = e.Cell.Row.Cells("SignIn").Value

                        Dim dteSignInDateTime As DateTime = DateTime.Now()
                        e.Cell.Row.Cells("SignInDateTime").Value = dteSignInDateTime
                        app.SignInDateTime = dteSignInDateTime

                        '更新預約SignIn時間(確認預約)
                        BeautyBase.ScheduleFactory.UpdateAppointment(app)

                        If app.event_name = "療程" Then
                            BeautyBase.ScheduleFactory.UpdateTherapyStatus(app)
                        End If

                        BeautyBase.Factory.ShowBalloonTip("預約已被確認")
                    Else
                        e.Cell.Row.Cells("SignIn").Value = False
                        app.SignIn = False

                        e.Cell.Row.Cells("SignInDateTime").Value = DBNull.Value
                        app.SignInDateTime = Nothing

                        '更新預約SignIn時間(取消確認預約)
                        BeautyBase.ScheduleFactory.UpdateAppointment(app)

                        If app.event_name = "療程" Then
                            BeautyBase.ScheduleFactory.UpdateTherapyStatus(app)
                        End If
                        BeautyBase.Factory.ShowBalloonTip("預約確認已被取消")
                    End If

            End Select
        End If

        Try
            Dim statuses() As String = {"TU", "TA"}
            Select Case e.Cell.Band.Key
                Case "order_item", "app_item"
                    pkey = e.Cell.Row.Cells("pkey").Value
                    Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value

                    Dim therapy_status As String = e.Cell.Row.Cells("therapy_status").Value & ""

                    order_num = e.Cell.Row.Cells("order_num").Value
                    Select Case e.Cell.Column.Key
                        Case "laser_count"
                            If Not CheckTherapryStatus(e.Cell.Row) Then
                                Exit Sub
                            End If
                            Dim frm As New frmTherapyLaser
                            frm.pkey = pkey
                            frm.order_num = order_num
                            frm.heal_detail_no = heal_detail_no
                            frm.therapy_status = therapy_status
                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                                If frm.laserHeader.is_closed Then
                                    e.Cell.Row.Cells("therapy_status").Value = "TC"
                                    e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                Else
                                    If frm.laserItems.Count > 0 Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TP"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                    Else
                                        e.Cell.Row.Cells("therapy_status").Value = "AC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                    End If
                                End If
                            End If
                            'Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)

                            e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                            e.Cell.Row.Cells("is_closed").Value = frm.laserHeader.is_closed
                        Case "niddle_count"
                            If Not CheckTherapryStatus(e.Cell.Row) Then
                                Exit Sub
                            End If

                            Dim frm As New frmTherapyNiddle
                            frm.pkey = pkey
                            frm.order_num = order_num
                            frm.heal_detail_no = heal_detail_no
                            frm.therapy_status = therapy_status
                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                If frm.niddleHeader.is_closed Then
                                    e.Cell.Row.Cells("therapy_status").Value = "TC"
                                    e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                Else
                                    If frm.niddleItems.Count > 0 Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TP"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                    Else
                                        e.Cell.Row.Cells("therapy_status").Value = "AC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                    End If
                                End If
                            End If
                            e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                            e.Cell.Row.Cells("is_closed").Value = frm.niddleHeader.is_closed

                        Case "micro_count"
                            If Not CheckTherapryStatus(e.Cell.Row) Then
                                Exit Sub
                            End If

                            Dim cust_id = e.Cell.Row.ParentRow.Cells("cust_id").Value
                            Dim frm As frmTherapyMicroNew
                            frm = New frmTherapyMicroNew
                            frm.pkey = pkey
                            frm.order_num = order_num
                            frm.heal_detail_no = heal_detail_no
                            frm.therapy_status = therapy_status
                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                If frm.microHeader.is_closed Then
                                    e.Cell.Row.Cells("therapy_status").Value = "TC"
                                    e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                Else
                                    If frm.microItems.Count > 0 Then
                                        e.Cell.Row.Cells("therapy_status").Value = "TP"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                    Else
                                        e.Cell.Row.Cells("therapy_status").Value = "AC"
                                        e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("AC")
                                    End If
                                End If
                            End If
                            e.Cell.Value = frm.grdResult.Rows.Where(Function(p) p.Cells("is_complete").Value IsNot DBNull.Value AndAlso p.Cells("is_complete").Value = True).ToList.Count
                            e.Cell.Row.Cells("is_closed").Value = frm.microHeader.is_closed
                        Case "operate_count", "disfat_count"
                            If Not CheckTherapryStatus(e.Cell.Row) Then
                                Exit Sub
                            End If

                            Dim cust_id = e.Cell.Row.ParentRow.Cells("cust_id").Value
                            Dim frm As frmTherapyDisfat
                            If Not String.IsNullOrEmpty(cust_id) Then
                                frm = New frmTherapyDisfat(pkey, cust_id)
                            Else
                                frm = New frmTherapyDisfat
                            End If
                            frm.pkey = pkey
                            frm.order_num = order_num
                            frm.heal_detail_no = heal_detail_no
                            frm.log_type = e.Cell.Tag
                            frm.therapy_status = therapy_status

                            If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                                Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                                Dim cnt As Integer = 0
                                Select Case e.Cell.Column.Key
                                    Case "operate_count"
                                        e.Cell.Value = dic("disfat")
                                        cnt = dic("disfat")
                                    Case "disfat_count"
                                        e.Cell.Value = dic("operate")
                                        cnt = dic("operate")
                                End Select
                                e.Cell.Row.Cells("is_closed").Value = IIf(cnt > 0, True, False)

                                OrderFactory.GetTherapyStatus(e.Cell.Row.Tag)

                                If cnt > 0 Then
                                    e.Cell.Row.Cells("therapy_status").Value = "TC"
                                    e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TC")
                                Else
                                    e.Cell.Row.Cells("therapy_status").Value = "TP"
                                    e.Cell.Row.Cells("therapy_status_descr").Value = OrderFactory.GetTherapyStatusDescription("TP")
                                End If
                            End If
                        Case "btnPhoto"
                            Dim frm As New frmCustPhotoLibrary
                            Dim ordHeader = CType(e.Cell.Row.ParentRow.Tag, ord010)
                            Dim ordItem = CType(e.Cell.Row.Tag, ord010_item)
                            Dim cust_id As String = ordHeader.cust_id
                            Dim custInfo = CustFactory.instance.GetCustomer(cust_id)
                            frm.custObj = custInfo
                            frm.orderHeader = ordHeader
                            frm.detailItem = ordItem
                            If frm.ShowDialog() = DialogResult.OK Then
                                e.Cell.Value = String.Format("[{0}]", frm.GetPhotoTrackCount)
                            End If
                            frm.Dispose()
                    End Select

            End Select
            If e.Cell.Row.ParentRow IsNot Nothing Then
                order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub grdResult_InitializeRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles grdResult.InitializeRow
        If e.Row.Band.Key = "main" Then
            If e.Row.Cells("SignIn").Value IsNot DBNull.Value AndAlso e.Row.Cells("SignIn").Value Then
                e.Row.Cells("SignInButton").ButtonAppearance.BackColor = Color.FromArgb(255, 192, 192, 192)
                e.Row.Cells("SignInButton").ButtonAppearance.ForeColor = Color.Brown
            Else
                e.Row.Cells("SignInButton").ButtonAppearance.BackColor = Color.FromArgb(225, 255, 160, 160)
                e.Row.Cells("SignInButton").ButtonAppearance.ForeColor = Color.Black
            End If
        End If

        Select Case e.Row.Band.Key
            Case "order_item", "app_item"
                'If e.Row.Cells("heal_detail_no").Value Is DBNull.Value Then
                '    Exit Sub
                'End If
                'Dim heal_detail_no As String = e.Row.Cells("heal_detail_no").Value
                If e.Row.Cells("log_type").Value Is DBNull.Value Then
                    Exit Sub
                End If
                Dim log_type As String = e.Row.Cells("log_type").Value
                Dim laser = e.Row.Cells("laser_count")
                Dim niddle = e.Row.Cells("niddle_count")
                Dim micro = e.Row.Cells("micro_count")
                'Dim disfat = e.Row.Cells("disfat_count")
                Dim operate = e.Row.Cells("operate_count")

                laser.Hidden = True
                niddle.Hidden = True
                micro.Hidden = True
                operate.Hidden = True
                'disfat.Hidden = True
                Select Case log_type
                    Case "L"
                        laser.Hidden = False
                    Case "N"
                        niddle.Hidden = False
                    Case "M"
                        micro.Hidden = False
                    Case "D", "O"
                        operate.Hidden = False
                End Select
        End Select
    End Sub

    Private Sub bwLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim event_name = dic("event_name")
        Dim emp_name = dic("emp_name")
        Dim cust_name = dic("cust_name")
        Dim status = dic("status")
        Dim order_num = dic("order_num")
        Dim dte = dic("dte")
        Dim dte2 = dic("dte2")
        Dim checkOut As String = dic("checkout")

        e.Result = BeautyBase.ScheduleFactory.SearchAppointmentsWithDates(event_name, emp_name, cust_name, status, order_num, dte, dte2, checkOut)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Invoke(New deleBacktoMainLoad(AddressOf BacktoMain_Load), e.Result)
    End Sub

    Delegate Sub deleBacktoMainLoad(ByVal lst As List(Of appointmentB))

    Sub BacktoMain_Load(ByVal qry As List(Of appointmentB))
        For Each item In qry
            If item.SignIn Is Nothing Then
                item.SignIn = False
            End If
        Next
        dsGrid.Rows.Clear()
        dsGrid.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            With grdResult.Rows(i)
                .Tag = qry(i)
                .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                .Cells("pkey").Value = qry(i).pkey
                .Cells("cust_name").Value = qry(i).cust_name
                If qry(i).StartDateTime.HasValue Then
                    .Cells("app_date").Value = qry(i).StartDateTime.Value.ToString("yyyy/MM/dd")
                    .Cells("StartDateTime").Value = qry(i).StartDateTime.Value.ToString("tt hh:mm")
                End If
                If qry(i).EndDateTime.HasValue Then
                    .Cells("EndDateTime").Value = qry(i).EndDateTime.Value.ToString("tt hh:mm")
                End If
                .Cells("description").Value = qry(i).Description
                .Cells("emp_name").Value = qry(i).emp_name
                .Cells("emp_id").Value = qry(i).emp_id
                .Cells("CreateDate").Value = qry(i).CreateDate.ToString("yyyy/MM/dd tt hh:mm:ss")
                .Cells("CreateId").Value = qry(i).CreateId
                .Cells("SignIn").Value = qry(i).SignIn
                If qry(i).SignInDateTime.HasValue Then
                    .Cells("SignInDateTime").Value = qry(i).SignInDateTime.Value.ToString("yyyy/MM/dd tt hh:mm:ss")
                End If
                .Cells("is_new_cust").Value = IIf(qry(i).is_new_cust.HasValue, qry(i).is_new_cust, False)

                .Cells("event_name").Value = qry(i).event_name
                If qry(i).CheckOutDateTime.HasValue Then
                    .Cells("CheckOutDateTime").Value = qry(i).CheckOutDateTime.Value.ToString("yyyy/MM/dd tt hh:mm")
                End If
                dsGrid.Rows(i).GetChildRows("app").Clear()
                dsGrid.Rows(i).GetChildRows("app").SetCount(1)
                dsGrid.Rows(i).GetChildRows("app")(0).SetCellValue("description", qry(i).Description)
                dsGrid.Rows(i).GetChildRows("app")(0).SetCellValue("remarks", qry(i).remarks)
                .Update()

                Dim ordList As New List(Of ord010)
                Dim order_num As String = qry(i).order_num
                Dim heal_detail_no As String = ""
                If Not (String.IsNullOrEmpty(order_num) AndAlso String.IsNullOrEmpty(qry(i).heal_detail_no)) Then
                    dsGrid.Rows(i).GetChildRows("app_item").Clear()
                    If qry(i).orditem_pkey <> Guid.Empty Then
                        Dim pkey_orditem = qry(i).orditem_pkey
                        Dim itemObj = OrderFactory.GetOrderItemByItemPkey(pkey_orditem)
                        If itemObj IsNot Nothing Then
                            Dim log_type As String = itemObj.log_type
                            dsGrid.Rows(i).GetChildRows("app_item").Clear()
                            dsGrid.Rows(i).GetChildRows("app_item").SetCount(1)
                            'dsGrid.Rows(i).GetChildRows("app_item")(0).SetCellValue("log_type", log_type)
                            Dim dr = .ChildBands("app_item").Rows(0)
                            With dr
                                .Tag = itemObj
                                .Cells("pkey").Value = itemObj.pkey
                                .Cells("order_num").Value = itemObj.order_num
                                .Cells("heal_detail_no").Value = itemObj.heal_detail_no
                                .Cells("detail_name").Value = itemObj.detail_full_name
                                .Cells("sale_count").Value = itemObj.sale_count

                                heal_detail_no = itemObj.heal_detail_no
                                .Cells("detail_name").Value = itemObj.detail_full_name
                                .Cells("sale_method").Value = itemObj.sale_method
                                .Cells("laser_count").Value = itemObj.laser_count
                                .Cells("niddle_count").Value = itemObj.niddle_count
                                .Cells("micro_count").Value = itemObj.micro_count

                                .Cells("log_type").Value = log_type
                                Select Case log_type
                                    Case "O"
                                        .Cells("operate_count").Value = itemObj.operate_count
                                        .Cells("operate_count").Tag = "O"
                                    Case "D"
                                        .Cells("operate_count").Value = itemObj.disfat_count
                                        .Cells("operate_count").Tag = "D"
                                End Select
                                .Cells("log_type").Value = itemObj.log_type

                                .Cells("therapy_status").Value = itemObj.therapy_status
                                .Cells("therapy_status_descr").Value = itemObj.therapy_status_descr
                                .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                                .Update()
                            End With

                            .ChildBands("app_item").Rows(0).Update()
                        End If
                    End If
                End If

                Select Case qry(i).event_name
                    Case "回診"
                        Dim cust_id As String = qry(i).cust_id
                        For Each ord In OrderFactory.GetLatestOrdersByCustID(cust_id)
                            ordList.Add(ord)
                        Next
                    Case Else
                        Dim ordObj = OrderFactory.GetOrderByOrderNum(order_num)
                        If ordObj IsNot Nothing Then
                            ordList.Add(ordObj)
                        End If
                End Select

                dsGrid.Rows(i).GetChildRows("order_header").Clear()
                dsGrid.Rows(i).GetChildRows("order_header").SetCount(ordList.Count)
                For j As Integer = 0 To ordList.Count - 1
                    order_num = ordList(j).order_num

                    .ChildBands("order_header").Rows(j).Cells("pkey").Value = ordList(j).pkey
                    .ChildBands("order_header").Rows(j).Cells("create_date").Value = ordList(j).create_date
                    .ChildBands("order_header").Rows(j).Cells("order_num").Value = order_num
                    .ChildBands("order_header").Rows(j).Cells("cust_name").Value = ordList(j).cust_name
                    .ChildBands("order_header").Rows(j).Cells("sale_price").Value = ordList(j).payable_amount

                    Dim intPayment As Integer = 0, intBalance As Integer = 0
                    OrderFactory.GetOrderBalance(order_num, intPayment, intBalance)
                    .ChildBands("order_header").Rows(j).Cells("real_receiving").Value = intPayment
                    .ChildBands("order_header").Rows(j).Cells("create_name").Value = ordList(j).create_name
                    .ChildBands("order_header").Rows(j).Update()
                Next

            End With
        Next

        pb.HideProgressBar()
    End Sub

    Private Sub grdResult_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdResult.InitializeLayout

    End Sub

    Private Sub grdResult_BeforeRowRegionRemoved(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowRegionRemovedEventArgs) Handles grdResult.BeforeRowRegionRemoved

    End Sub

    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "order_header"
                Dim dsr As UltraDataRow = e.Row.ListObject
                Dim order_pkey As Guid = dsr.GetCellValue("pkey")
                Dim order_num As String = dsr.GetCellValue("order_num")
                '取得療程項目
                Dim itemList = OrderFactory.GetOrderItemsByOrderPkey(order_pkey)
                Dim lst = itemList.Where(Function(p) Not p.parent_ckey.HasValue).ToList()

                Dim paymentList = OrderFactory.GetPaymentByOrderNum(order_num)
                dsr.GetChildRows("order_item").SetCount(lst.Count)
                Dim heal_detail_no As String = ""
                For i As Integer = 0 To lst.Count - 1
                    Dim idxI As Integer = i
                    'e.Row.ChildBands("order_item").Rows(i).Cells("log_type").Value = itemList(i).log_type
                    'dsr.GetChildRows("order_item")(i).SetCellValue("log_type", itemList(i).log_type)

                    Dim dr = e.Row.ChildBands("order_item").Rows(i)
                    With dr
                        .Tag = lst(i)
                        dr.Cells("pkey").Value = lst(i).pkey
                        dr.Cells("heal_detail_no").Value = lst(i).heal_detail_no
                        dr.Cells("order_num").Value = lst(i).order_num
                        dr.Cells("detail_name").Value = lst(i).detail_full_name
                        dr.Cells("sale_count").Value = lst(i).sale_count
                        dr.Cells("sale_price").Value = lst(i).sale_price
                        dr.Cells("discount").Value = lst(i).discount

                        heal_detail_no = lst(i).heal_detail_no
                        .Cells("detail_name").Value = lst(i).detail_full_name
                        .Cells("sale_method").Value = lst(i).sale_method
                        .Cells("laser_count").Value = lst(i).laser_count
                        .Cells("niddle_count").Value = lst(i).niddle_count
                        .Cells("micro_count").Value = lst(i).micro_count

                        Dim log_type As String = lst(i).log_type
                        Select Case log_type
                            Case "O"
                                .Cells("operate_count").Value = lst(i).operate_count
                                .Cells("operate_count").Tag = "O"
                            Case "D"
                                .Cells("operate_count").Value = lst(i).disfat_count
                                .Cells("operate_count").Tag = "D"
                        End Select
                        .Cells("log_type").Value = lst(i).log_type

                        .Cells("therapy_status").Value = lst(i).therapy_status
                        .Cells("therapy_status_descr").Value = lst(i).therapy_status_descr
                        .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay

                        If lst(i).ckey.HasValue Then
                            .Cells("ckey").Value = lst(i).ckey
                            .Appearance.BackColor = GetCombinedTherapyColor()
                        Else
                            .Appearance.BackColor = Drawing.Color.Transparent
                        End If

                        .Update()
                    End With

                    If lst(i).ckey.HasValue Then
                        Dim citemList = itemList.Where(Function(p) p.parent_ckey.HasValue AndAlso p.parent_ckey = lst(idxI).ckey).ToList()
                        CType(dr.ListObject, UltraDataRow).GetChildRows("citems").SetCount(citemList.Count)
                        For j As Integer = 0 To citemList.Count - 1
                            Dim drr = dr.ChildBands("citems").Rows(j)
                            drr.Tag = citemList(j)
                            drr.Cells("pkey").Value = citemList(j).pkey
                            drr.Cells("parent_ckey").Value = citemList(j).parent_ckey
                            drr.Cells("ord_pkey").Value = citemList(j).ord_pkey
                            drr.Cells("method_code").Value = citemList(j).method_code
                            drr.Cells("sale_method").Value = citemList(j).sale_method
                            drr.Cells("heal_detail_no").Value = citemList(j).heal_detail_no
                            drr.Cells("qty").Value = citemList(j).qty
                            drr.Cells("sale_count").Value = citemList(j).sale_count
                            drr.Cells("detail_name").Value = citemList(j).detail_full_name
                            drr.Cells("original_sale_price").Value = citemList(j).original_sale_price
                            drr.Cells("original_discount").Value = citemList(j).original_discount
                            'drr.Cells("total_price").Value = citemList(j).original_sale_price - citemList(j).original_discount
                            drr.Update()
                        Next
                    End If
                Next

                '取得付款明細
                dsr.GetChildRows("order_payment").SetCount(paymentList.Count)
                For i As Integer = 0 To paymentList.Count - 1
                    Dim dr = e.Row.ChildBands("order_payment").Rows(i)
                    dr.Cells("pkey").Value = paymentList(i).pkey
                    dr.Cells("payment_type").Value = paymentList(i).payment_type
                    dr.Cells("payment_descr").Value = paymentList(i).payment_descr
                    dr.Cells("amount").Value = paymentList(i).amount
                    dr.Cells("create_id").Value = paymentList(i).create_id
                    dr.Cells("create_name").Value = paymentList(i).create_name
                    dr.Cells("create_date").Value = paymentList(i).create_date
                    dr.Update()
                Next
        End Select
        e.Row.Update()

    End Sub

    Private Sub grdResult_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
        If grdResult.ActiveRow IsNot Nothing Then
            If grdResult.ActiveRow.Band.Key = "order_header" Then
                UltraToolbarsManager1.Tools("mnuViewOrder").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("mnuViewOrder").SharedProps.Enabled = False
            End If
        End If
    End Sub
End Class