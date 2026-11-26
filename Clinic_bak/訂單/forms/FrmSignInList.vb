Imports Infragistics.Win
Imports BeautyDAL
Imports BeautyBase

Public Class FrmSignInList
    Const app_code As String = "Register"
    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
        pnlBody.Height = Me.Height - 200
        splitterObj.Collapsed = True
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuEdit"
                If grdResult.ActiveRow Is Nothing Then
                    BeautyBase.Factory.ShowBalloonTip("請先選要要修改的排程")
                    Exit Sub
                End If
                Dim app As appointmentB = CType(grdResult.DataSource, List(Of appointmentB))(grdResult.ActiveRow.Index)
                Dim frm As New FrmAppointmentSearchEditor
                frm.appObj = app
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    Dim idx As Integer = grdResult.ActiveRow.Index
                    btnSearch.PerformClick()
                    grdResult.ActiveRow = grdResult.Rows(idx)
                End If
            Case "mnuDelete"
                If grdResult.ActiveRow Is Nothing Then
                    BeautyBase.Factory.ShowBalloonTip("請先選要要刪除的排程")
                    Exit Sub
                End If
                Dim app As appointmentB = CType(grdResult.DataSource, List(Of appointmentB))(grdResult.ActiveRow.Index)
                If MessageBox.Show(String.Format("你確定要刪除這個排程?" & vbCrLf & "客戶: {0}" & vbCrLf & "排程時間: {1} 到 {2}", app.cust_name, app.StartDateTime.Value.ToString(), app.EndDateTime.Value.ToString()), "刪除排程警告", MessageBoxButtons.OKCancel) = MessageBoxButtons.OK Then
                    Dim rs As BeautyBase.ReturnStatus = BeautyBase.ScheduleFactory.DeleteAppoint(app.pkey)
                    If rs.IsSuccess Then
                        btnSearch.PerformClick()
                        BeautyBase.Factory.ShowBalloonTip("刪除排程完成")
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除排程失敗")
                    End If
                End If
            Case "mnuAppointmentSearch"
                If Not Emp.Permission("ModApp", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If
                My.Forms.FrmAppointmentSearch.Show(My.Forms.main)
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
        LoadInit()
    End Sub

    Sub LoadInit()
        dtpDate.Value = DateTime.Today
        LoadDateOperator()
        LoadEmpList()
        LoadCustList()
        LoadCheckOutStatus()
        btnSearch.PerformClick()
    End Sub

    Sub LoadCheckOutStatus()
        Dim qry = BeautyBase.LookupFactory.GetCheckOutStatus
        cbxCheckOut.DataSource = qry
        cbxCheckOut.DisplayMember = "descr"
        cbxCheckOut.ValueMember = "code"
        cbxCheckOut.Value = 0
    End Sub

    Sub LoadDateOperator()
        Dim lookups As New List(Of BeautyDAL.LookupString)
        lookups.Add(New LookupString With {.descr = "當天", .code = 0})
        lookups.Add(New LookupString With {.descr = "之後", .code = 1})
        lookups.Add(New LookupString With {.descr = "之前", .code = 2})

        cbxDateOperator.DataSource = lookups
        cbxDateOperator.DisplayMember = "descr"
        cbxDateOperator.ValueMember = "code"
        cbxDateOperator.SelectedIndex = 0
    End Sub

    Sub LoadCustList()
        cbxCustName.DataSource = BeautyBase.CustFactory.instance.GetCustomers
        cbxCustName.DisplayMember = "cust_name"
        cbxCustName.ValueMember = "cust_id"
    End Sub

    Sub LoadEmpList()
        cbxEmpName.DataSource = BeautyBase.Emp.GetExistingAccounts()
        cbxEmpName.DisplayMember = "emp_name"
        cbxEmpName.ValueMember = "emp_id"

        cbxEmpName.Value = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
    End Sub
    Sub LoadEmpType()

    End Sub

    Private Sub btnEmpSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmpSearch.Click
        Dim frm As New Selectors.frmSelectEmp
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            cbxEmpName.Value = frm.returnEMP.emp_id
        End If
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.frmSelectCustomer
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            cbxCustName.Text = frm.returnCustomer.cust_id
        End If
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim dte As Date = dtpDate.Value
        Dim dte2 As Date '= dtpDate2.Value
        'Dim dteOperator As Integer = cbxDateOperator.Value
        'Dim pos_id As Integer = cbxEmpType.Value
        Dim emp_id As String = cbxEmpName.Value
        Dim emp_name As String = ""
        Dim cust_id As String = cbxCustName.Value
        Dim intCheckOutStatus As Integer
        intCheckOutStatus = cbxCheckOut.Value
        Dim qry = BeautyBase.ScheduleFactory.SearchAppointments("全部", dte, dte2, 0, emp_id, emp_name, cust_id, Nothing, 1)
        For Each item In qry
            If item.SignIn Is Nothing Then
                item.SignIn = False
            End If
            If item.CheckOut Is Nothing Then
                item.CheckOut = False
            End If
            If item.CheckOut Then
                item.CheckOutButton = "已看診"
            Else
                item.CheckOutButton = "尚未處理"
            End If
        Next
        'UltraDataSource1.Band.DataSource = qry
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            grdResult.Rows(i).Tag = qry(i)
            UltraDataSource1.Rows(i).SetCellValue("pkey", qry(i).pkey)
            UltraDataSource1.Rows(i).SetCellValue("reg_id", qry(i).reg_id)
            UltraDataSource1.Rows(i).SetCellValue("cust_id", qry(i).cust_id)
            UltraDataSource1.Rows(i).SetCellValue("cust_name", qry(i).cust_name)
            UltraDataSource1.Rows(i).SetCellValue("emp_id", qry(i).emp_id)
            UltraDataSource1.Rows(i).SetCellValue("emp_name", qry(i).emp_name)
            UltraDataSource1.Rows(i).SetCellValue("Subject", qry(i).Subject)
            UltraDataSource1.Rows(i).SetCellValue("Location", qry(i).Location)
            UltraDataSource1.Rows(i).SetCellValue("Description", qry(i).Description)
            UltraDataSource1.Rows(i).SetCellValue("StartDateTime", qry(i).StartDateTime)
            UltraDataSource1.Rows(i).SetCellValue("EndDateTime", qry(i).EndDateTime)
            UltraDataSource1.Rows(i).SetCellValue("heal_detail_no", qry(i).heal_detail_no)
            UltraDataSource1.Rows(i).SetCellValue("detail_name", qry(i).detail_name)
            UltraDataSource1.Rows(i).SetCellValue("CheckOutButton", qry(i).CheckOutButton)
            UltraDataSource1.Rows(i).SetCellValue("CheckOut", qry(i).CheckOut)
            UltraDataSource1.Rows(i).SetCellValue("CheckOutDateTime", qry(i).CheckOutDateTime)
            UltraDataSource1.Rows(i).SetCellValue("order_num", qry(i).order_num)
            UltraDataSource1.Rows(i).SetCellValue("SignInDateTime", qry(i).SignInDateTime)
            UltraDataSource1.Rows(i).SetCellValue("orditem_pkey", qry(i).orditem_pkey)
            grdResult.Rows(i).Cells("btnViewItem").Value = "檢視"
        Next

    End Sub

    Private Sub grdResult_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.AfterCellUpdate
        'grdResult.UpdateData()
        'Dim app As appointmentB = CType(grdResult.DataSource, List(Of appointmentB))(e.Cell.Row.Index)
        'BeautyBase.ScheduleFactory.UpdateAppointment(app)
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            If e.Cell.Row.Cells("CheckOutButton").Value = "已看診" Then
                e.Cell.Row.Cells("CheckOutButton").ButtonAppearance.BackColor = Color.FromArgb(255, 192, 192, 192)
            Else
                e.Cell.Row.Cells("CheckOutButton").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 225, 225)
            End If
        End If
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub



    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow

        If e.Row.Band.ParentBand Is Nothing Then
            If splitterObj.Collapsed Then
                Dim pkey As Guid = e.Row.Cells("pkey").Value
                Dim app As appointmentB = e.Row.Tag
                If Not String.IsNullOrEmpty(app.cust_id) Then
                    LoadCustInfo(app)
                    splitterObj.Collapsed = Not splitterObj.Collapsed
                    'splitterObj.Collapsed = False
                    splitterObj.Collapsed = False
                End If
                'Else
                '    splitterObj.Collapsed = True
            End If
        End If



        'Dim app As appointmentB = CType(grdResult.DataSource, List(Of appointmentB))(e.Row.Index)
        'Dim frmEditor As New FrmAppointmentSearchEditor
        'frmEditor.appObj = app
        'If frmEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    'BeautyBase.Factory.ShowBalloonTip("更新完成")
        '    Dim idx As Integer = e.Row.Index
        '    btnSearch.PerformClick()
        '    grdResult.ActiveRow = grdResult.Rows(idx)
        'End If
    End Sub

    Private Sub grdResult_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "CheckOutButton"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
                Dim app As appointmentB = e.Cell.Row.Tag
                If Not e.Cell.Row.Cells("CheckOut").Value Then
                    e.Cell.Row.Cells("CheckOut").Value = True
                    'splitterObj.Collapsed = True
                    app.CheckOutDateTime = DateTime.Now()
                    e.Cell.Row.Cells("CheckOutDateTime").Value = app.CheckOutDateTime
                    app.CheckOut = True

                    Dim rs As BeautyBase.ReturnStatus = BeautyBase.ScheduleFactory.UpdateAppointment(app)
                    If rs.IsSuccess Then
                        BeautyBase.Factory.ShowBalloonTip(String.Format("預約排程[客戶::{0}]已看診" & vbCrLf & "處理時間:{1}", app.cust_name, app.CheckOutDateTime))
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "變更狀態失敗")
                    End If
                    'If Not String.IsNullOrEmpty(app.cust_id) Then
                    '    LoadCustInfo(app)
                    '    splitterObj.Collapsed = False
                    'End If
                Else
                    e.Cell.Row.Cells("CheckOut").Value = False
                    app.CheckOutDateTime = Nothing
                    e.Cell.Row.Cells("CheckOutDateTime").Value = DBNull.Value
                    app.CheckOut = False
                    Dim rs As BeautyBase.ReturnStatus = BeautyBase.ScheduleFactory.UpdateAppointment(app)
                    If rs.IsSuccess Then
                        BeautyBase.Factory.ShowBalloonTip(String.Format("預約排程[客戶::{0}]變更為未看診" & vbCrLf & "處理時間:{1}", app.cust_name, app.CheckOutDateTime))
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "變更狀態失敗")
                    End If
                    'If Not String.IsNullOrEmpty(app.cust_id) Then
                    '    LoadCustInfo(app)
                    '    splitterObj.Collapsed = False
                    'End If
                End If
                grdResult.Refresh()

            Case "btnViewItem"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                If e.Cell.Row.Expanded Then
                    e.Cell.Row.Expanded = False
                    e.Cell.SetValue("檢視", True)
                Else
                    e.Cell.Row.Expanded = True
                    e.Cell.SetValue("關閉", True)
                End If
                grdResult.Refresh()

            Case "laser_count"
                If Not Emp.Permission("CureHist", Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
                Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
                Dim order_num As String = ""
                If e.Cell.Row.ParentRow IsNot Nothing Then
                    order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
                End If

                Dim frm As New frmTherapyLaser
                frm.pkey = pkey
                frm.order_num = order_num
                frm.heal_detail_no = heal_detail_no
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                End If
                Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                e.Cell.Value = dic("laser")
            Case "niddle_count"
                If Not Emp.Permission("CureHist", Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub

                End If
                Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
                Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
                Dim order_num As String = ""
                If e.Cell.Row.ParentRow IsNot Nothing Then
                    order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
                End If

                Dim frm As New frmTherapyNiddle
                frm.pkey = pkey
                frm.order_num = order_num
                frm.heal_detail_no = heal_detail_no
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                End If
                Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                e.Cell.Value = dic("niddle")
            Case "nursing_count"
                If Not Emp.Permission("CureHist", Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                Dim pkey As Guid = e.Cell.Row.Cells("pkey").Value
                Dim heal_detail_no As String = e.Cell.Row.Cells("heal_detail_no").Value
                Dim order_num As String = ""
                If e.Cell.Row.ParentRow IsNot Nothing Then
                    order_num = e.Cell.Row.ParentRow.Cells("order_num").Value
                End If

                Dim frm As New frmTherapyNursing
                frm.pkey = pkey
                frm.order_num = order_num
                frm.heal_detail_no = heal_detail_no
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then

                End If
                Dim dic As Dictionary(Of String, Integer) = BeautyBase.Treatment.instance.GetTherapyCount(pkey)
                e.Cell.Value = dic("nursing")
        End Select

    End Sub
    Sub LoadCustInfo(ByVal app As appointmentB)
        Dim strCustID As String = app.cust_id
        Dim ctrls = pnlContent.Controls.Find("ucCustomer", False)
        Dim ctrlCustomer As ucCustomer
        If ctrls.Count > 0 Then
            ctrlCustomer = ctrls(0)
            'RemoveHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
        Else
            ctrlCustomer = New ucCustomer(strCustID)
            pnlContent.Controls.Add(ctrlCustomer)
        End If
        'AddHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
        ctrlCustomer.CurrentFormMode = Factory.enuFormMode.Edit
        pnlContent.ScrollControlIntoView(ctrlCustomer.Controls.Find("ToolCustomer", False)(0))
        ctrlCustomer.LoadCustomer(strCustID)
    End Sub

    Private Sub grdResult_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.Click
        splitterObj.Collapsed = True
    End Sub

    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        If e.Row.Cells("orditem_pkey").Value IsNot DBNull.Value Then
            Dim pkey As Guid = e.Row.Cells("orditem_pkey").Value
            Dim dr = BeautyBase.OrderFactory.GetOrderItemByItemPkey(pkey)
            If dr IsNot Nothing Then
                UltraDataSource1.Rows(e.Row.Index).GetChildRows("ordItem").SetCount(1)
                With UltraDataSource1.Rows(e.Row.Index)
                    .GetChildRows("ordItem")(0).SetCellValue("pkey", dr.pkey)
                    .GetChildRows("ordItem")(0).SetCellValue("heal_detail_no", dr.heal_detail_no)
                    .GetChildRows("ordItem")(0).SetCellValue("detail_name", String.Format("{0}/{1}/{2}", dr.master_name, dr.item_name, dr.detail_name))
                    .GetChildRows("ordItem")(0).SetCellValue("sale_count", dr.sale_count)
                    .GetChildRows("ordItem")(0).SetCellValue("additional_items", dr.additional_items)
                    .GetChildRows("ordItem")(0).SetCellValue("laser_count", dr.laser_count)
                    .GetChildRows("ordItem")(0).SetCellValue("niddle_count", dr.niddle_count)
                    .GetChildRows("ordItem")(0).SetCellValue("nursing_count", dr.nursing_count)
                End With
            End If
        End If
    End Sub
End Class