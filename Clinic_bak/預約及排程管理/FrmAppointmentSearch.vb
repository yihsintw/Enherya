Imports Infragistics.Win
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports BeautyBase
Imports System.ComponentModel

Public Class FrmAppointmentSearch
    Private Const app_code As String = "ModApp"
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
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
                If app IsNot Nothing Then
                    If app.SignIn IsNot Nothing AndAlso app.SignIn = True Then
                        Factory.ShowBalloonTip("預約已確認" & vbCrLf & "不可修改")
                        Exit Sub
                    End If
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
                DeleteAppointment()
            Case "mnuAppointment"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                My.Forms.frmAppointment.Show(My.Forms.main)
                Me.Close() ' Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuDailyReport"
                'If Not Emp.Permission("Register", Emp.enuPermissionType.enable_access, True) Then
                '    Exit Sub
                'End If
                'My.Forms.FrmSignInList.Show(My.Forms.main)
                'Me.Close() ' Me.DialogResult = Windows.Forms.DialogResult.OK
                Dim frm As New frmDailyReport
                frm.ShowDialog()
        End Select
    End Sub

    Sub DeleteAppointment()
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            Exit Sub
        End If

        If grdResult.ActiveRow Is Nothing Then
            BeautyBase.Factory.ShowBalloonTip("請先選取要刪除的排程")
            Exit Sub
        End If
        grdResult.ActiveRow.Delete(False)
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
        LoadInit()
    End Sub

    Sub LoadEventNames()
        Dim lst = ScheduleFactory.GetAppointmentEvents()
        lst.Insert(0, New appointment_event With {.event_name = "全部"})
        cbxEventName.DataSource = lst
        cbxEventName.DisplayMember = "event_name"
        cbxEventName.ValueMember = "event_name"
        cbxEventName.Value = "全部"
    End Sub
    Sub LoadInit()
        LookupFactory.LoadSysColors()
        LoadEventNames()
        LoadDateOperator()
        LoadEmpType()
        LoadEmpList()
        LoadCustList()
    End Sub

    Sub LoadDateOperator()
        'Dim lookups As New List(Of BeautyDAL.LookupString)
        'lookups.Add(New LookupString With {.descr = "當天", .code = 0})
        'lookups.Add(New LookupString With {.descr = "之後", .code = 1})
        'lookups.Add(New LookupString With {.descr = "之前", .code = 2})
        dtpDate.Value = Date.Today
        dtpDate2.Value = Date.Today

        'dtpDate.Value = DateTime.Now()
        'dtpDate2.Value = DateTime.Now.AddMonths(1)
    End Sub

    Sub LoadCustList()

    End Sub

    Sub LoadEmpList()

    End Sub
    Sub LoadEmpType()
        Dim lst = BeautyBase.LookupFactory.GetSchedulePositionType
        lst.Insert(0, New BeautyDAL.sec_Position() With {.position_id = 0, .position = "全部"})
        cbxEmpType.DataSource = lst
        cbxEmpType.DisplayMember = "position"
        cbxEmpType.ValueMember = "position_id"

        cbxEmpType.SelectedIndex = 0
    End Sub

    Private Sub btnEmpSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmpSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition
        'Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim lst = frm.returnRows
            If lst.Count >= 0 Then
                Dim em = lst(0)
                txtEmpName.Text = em.emp_name
                txtEmpName.Tag = em
            Else

            End If

        End If
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.frmSelectCustomer
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtCustName.Text = frm.returnCustomer.cust_name
        End If
    End Sub

    Dim pb1 As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim dte As Object = dtpDate.Value
        Dim dte2 As Object = dtpDate2.Value
        'Dim dteOperator As Integer = cbxDateOperator.Value
        Dim pos_id As Integer = cbxEmpType.Value
        Dim emp_name As String = txtEmpName.Text & ""
        Dim em As empp010 = txtEmpName.Tag
        Dim emp_id As String = ""
        If em IsNot Nothing Then
            emp_id = em.emp_id
        End If

        Dim cust_name As String = txtCustName.Text
        Dim event_name As String = cbxEventName.Value
        Dim checkOutDate As Object = dtpCheckOut.Value
        Dim order_num As String = txtOrderNum.Text
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("event_name", event_name)
        'dic.Add("dteOperator", dteOperator)
        dic.Add("dte", dte)
        dic.Add("dte2", dte2)
        dic.Add("pos_id", pos_id)
        dic.Add("emp_name", emp_name)
        dic.Add("emp_id", emp_id)
        dic.Add("cust_name", cust_name)
        dic.Add("checkoutStatus", -1)
        dic.Add("checkoutDate", checkOutDate)
        dic.Add("order_num", order_num)

        If Not bwLoad.IsBusy Then
            pb.ShowProgressBar()
            pb1.ShowLoadingBar()
            bwLoad.RunWorkerAsync(dic)
        End If

        'Dim qry = BeautyBase.ScheduleFactory.SearchAppointments(event_name, dteOperator, dte, pos_id, emp_name, cust_name, -1)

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
            Case "main"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                Dim app As appointmentB = e.Row.Tag
                If app IsNot Nothing AndAlso app.SignIn IsNot Nothing AndAlso app.SignIn = True Then
                    Factory.ShowBalloonTip("預約已確認" & vbCrLf & "不可修改")
                    Exit Sub
                End If

                If app IsNot Nothing AndAlso String.IsNullOrEmpty(app.cust_name & "") Then
                    For Each item In app.Subject.Split(vbCrLf)
                        If item.Contains("姓名:") Then
                            app.cust_name = item.Replace("姓名:", "").Replace(Chr(10), "").Trim()
                            Exit For
                        End If
                    Next
                End If

                Dim frmEditor As New FrmAppointmentSearchEditor
                frmEditor.appObj = app
                frmEditor.currentFormMode = BeautyBase.Factory.enuFormMode.Edit
                If app.orditem_pkey.HasValue Then
                    frmEditor.ordItem = BeautyBase.OrderFactory.GetOrderItemByItemPkey(app.orditem_pkey)
                End If

                If frmEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
                    'BeautyBase.Factory.ShowBalloonTip("更新完成")
                    'Dim idx As Integer = e.Row.Index
                    If frmEditor.currentFormMode = Factory.enuFormMode.Delete Then
                        DeleteAppointment()
                    End If
                    'btnSearch.PerformClick()
                End If
        End Select
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        If e.Cell.Row.Band.Key = "main" Then
            Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
            Dim app As appointmentB = e.Cell.Row.Tag
            Select Case e.Cell.Column.Key
                Case "order_status"
                    If app.order_status_count > 0 Then
                        Dim cust_id As String = app.cust_id
                        Dim custObj As customer = CustFactory.instance.GetCustomer(cust_id)
                        Dim emp_id As String = app.emp_id
                        Dim empObj = Emp.GetEmpByEmpID(emp_id)
                        Dim start_date As Date = app.StartDateTime

                        Dim lst = OrderFactory.GetOrdersForApp(cust_id, emp_id, start_date)
                        Dim frm As New FrmOrderSearch() With {.WindowState = FormWindowState.Maximized}
                        frm.orders = lst
                        frm.txtCustName.Text = custObj.cust_name
                        frm.txtCustName.Tag = custObj
                        frm.txtCreateName.Text = empObj.emp_name
                        frm.txtCreateName.Tag = empObj
                        frm.Show()
                        frm.dtpOrderDate.Value = Nothing
                    End If

                Case "consult_status"
                    If app.consult_status_count > 0 Then
                        Dim cust_id As String = app.cust_id
                        Dim start_date As Date = app.StartDateTime
                        Dim frm As New FrmCustomerConsult With {.popout = True, .cust_id = cust_id}
                        frm.cbxOperate.Value = 1
                        frm.dteDate.Value = start_date
                        frm.Show()
                    End If
                Case Else
                    If e.Cell.Row.Cells("SignIn").Value <> True Then
                        e.Cell.Row.Cells("SignIn").Value = True
                        app.SignIn = e.Cell.Row.Cells("SignIn").Value

                        e.Cell.Row.Cells("SignInDateTime").Value = DateTime.Now()
                        app.SignInDateTime = e.Cell.Row.Cells("SignInDateTime").Value

                        BeautyBase.ScheduleFactory.UpdateAppointment(app)
                        BeautyBase.Factory.ShowBalloonTip(String.Format("註記客戶[{0}]到診確認", app.cust_name))
                    Else
                        e.Cell.Row.Cells("SignIn").Value = False
                        app.SignIn = False

                        e.Cell.Row.Cells("SignInDateTime").Value = DBNull.Value
                        app.SignInDateTime = Nothing
                        BeautyBase.ScheduleFactory.UpdateAppointment(app)
                        BeautyBase.Factory.ShowBalloonTip(String.Format("取消客戶[{0}]到診註記", app.cust_name))
                    End If
            End Select
        End If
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
    End Sub

    Private Sub bwLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim event_name = dic("event_name")
        Dim dte = dic("dte")
        Dim dte2 = dic("dte2")
        Dim pos_id = dic("pos_id")
        Dim emp_name = dic("emp_name")
        Dim emp_id = dic("emp_id")
        Dim cust_name = dic("cust_name")
        Dim checkoutStatus = dic("checkoutStatus")
        Dim checkoutDate As Object = dic("checkoutDate")
        Dim order_num As String = dic("order_num")
        e.Result = BeautyBase.ScheduleFactory.SearchAppointments(event_name, dte, dte2, pos_id, emp_id, emp_name, cust_name, checkoutDate, -1, order_num)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           BacktoMain_Load(e.Result)
                       End Sub)
    End Sub

    Delegate Sub deleBacktoMainLoad(ByVal lst As List(Of appointmentB))

    Sub BacktoMain_Load(ByVal qry As List(Of appointmentB))
        pb1.Hide()
        For Each item In qry
            If item.SignIn Is Nothing Then
                item.SignIn = False
            End If
            If item.CheckOut Is Nothing Then
                item.CheckOut = False
            End If
        Next
        'UltraDataSource1.Band.DataSource = qry
        dsGrid.Rows.Clear()
        dsGrid.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            With grdResult.Rows(i)
                .Tag = qry(i)
                .ExpansionIndicator = ShowExpansionIndicator.CheckOnDisplay
                .Cells("pkey").Value = qry(i).pkey
                .Cells("cust_name").Value = qry(i).cust_name

                If qry(i).StartDateTime.HasValue Then
                    .Cells("StartDateTime").Value = qry(i).StartDateTime
                End If
                If qry(i).EndDateTime.HasValue Then
                    .Cells("EndDateTime").Value = qry(i).EndDateTime
                End If
                .Cells("description").Value = qry(i).Description
                .Cells("emp_name").Value = qry(i).emp_name
                .Cells("emp_id").Value = qry(i).emp_id
                .Cells("CreateDate").Value = qry(i).CreateDate
                .Cells("CreateId").Value = qry(i).CreateId
                .Cells("SignIn").Value = qry(i).SignIn
                If qry(i).SignInDateTime.HasValue Then
                    .Cells("SignInDateTime").Value = qry(i).SignInDateTime.Value.ToString("yyyy/MM/dd tt hh:mm")
                End If
                .Cells("is_new_cust").Value = IIf(qry(i).is_new_cust.HasValue, qry(i).is_new_cust, False)
                .Cells("event_name").Value = qry(i).event_name
                .Cells("order_num").Value = qry(i).order_num
                If Not String.IsNullOrEmpty(qry(i).order_num) Then
                    .Cells("sale_price").Value = qry(i).sale_price
                Else
                    If qry(i).sale_price > 0 Then
                        .Cells("sale_price").Value = qry(i).sale_price
                    End If
                End If


                If qry(i).CheckOutDateTime.HasValue Then
                    .Cells("CheckOutDateTime").Value = qry(i).CheckOutDateTime.Value.ToString("yyyy/MM/dd tt hh:mm")
                End If

                If qry(i).order_status_count > 0 Then
                    .Cells("order_status").Value = My.Resources.circle_black
                    .Cells("order_status").ToolTipText = String.Format("{0} 筆 訂單", qry(i).order_status_count)
                End If
                If qry(i).consult_status_count > 0 Then
                    .Cells("consult_status").Value = My.Resources.circle_black
                    .Cells("consult_status").ToolTipText = String.Format("{0} 筆 懇談記錄", qry(i).consult_status_count)
                End If

                .Appearance.BackColor = GetEventColor(qry(i).event_name)

                dsGrid.Rows(i).GetChildRows("app").Clear()
                dsGrid.Rows(i).GetChildRows("app").SetCount(1)
                dsGrid.Rows(i).GetChildRows("app")(0).SetCellValue("description", qry(i).Description)
                dsGrid.Rows(i).GetChildRows("app")(0).SetCellValue("remarks", qry(i).remarks)

                .Cells("order_status").Appearance.BackColor = Drawing.Color.White
                .Cells("consult_status").Appearance.BackColor = Drawing.Color.White
                .Update()

                If Not (String.IsNullOrEmpty(qry(i).order_num) AndAlso String.IsNullOrEmpty(qry(i).heal_detail_no)) Then
                    dsGrid.Rows(i).GetChildRows("order").Clear()
                    dsGrid.Rows(i).GetChildRows("order").SetCount(1)
                    .ChildBands("order").Rows(0).Cells("order_num").Value = qry(i).order_num
                    .ChildBands("order").Rows(0).Cells("heal_detail_no").Value = qry(i).heal_detail_no
                    .ChildBands("order").Rows(0).Cells("detail_name").Value = qry(i).detail_name

                    .ChildBands("order").Rows(0).Update()
                End If

            End With
        Next
        pb.HideProgressBar()
    End Sub

    Private Sub grdResult_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdResult.InitializeLayout

    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim app As appointmentB = e.Rows(0).Tag
        Dim grow As UltraGridRow = e.Rows(0)
        If app.SignIn IsNot Nothing AndAlso app.SignIn = True Then
            Factory.ShowBalloonTip("預約已確認" & vbCrLf & "無法刪除此排程")
            e.Cancel = True
            Exit Sub
        End If
        If MessageBox.Show(String.Format("你確定要刪除這個排程?" & vbCrLf & "客戶: {0}" & vbCrLf & "排程時間: {1} 到 {2}", grow.GetCellValue("cust_name"), grow.GetCellValue("StartDateTime"), grow.GetCellValue("EndDateTime")), "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            Dim pkey As Guid = grow.GetCellValue("pkey")
            Dim obj As appointmentB = ScheduleFactory.GetAppointmentByPkey(pkey)
            If obj IsNot Nothing AndAlso obj.event_name = "療程" Then
                BeautyBase.ScheduleFactory.UpdateTherapyLog("R", obj)
            End If

            Dim rs As BeautyBase.ReturnStatus = BeautyBase.ScheduleFactory.DeleteAppoint(pkey)
            If rs.IsSuccess Then
                'btnSearch.PerformClick()
                BeautyBase.Factory.ShowBalloonTip("刪除排程完成")
            Else
                BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除排程失敗")
                e.Cancel = True
            End If
        Else
            e.Cancel = True
        End If
    End Sub

    Private Sub dtpDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate.ValueChanged
        If dtpDate2.Value < dtpDate.Value Then
            dtpDate2.Value = dtpDate.Value
        End If
    End Sub

    Private Sub dtpDate2_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate2.ValueChanged
        If dtpDate2.Value < dtpDate.Value Then
            dtpDate.Value = dtpDate2.Value
        End If
    End Sub

    Private Sub UltraLabel7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraDateTimeEditor1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub FrmAppointmentSearch_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

    End Sub

    Private Sub FrmAppointmentSearch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb1 IsNot Nothing Then
            pb1.Hide()
        End If
        bwLoad = Nothing
    End Sub

    Private Sub txtEmpName_TextChanged(sender As Object, e As EventArgs) Handles txtEmpName.TextChanged
        txtEmpName.Tag = Nothing
    End Sub
End Class