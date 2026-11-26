Imports Infragistics.Win
Imports BeautyDAL

Public Class FrmAppointmentSearch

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
            Case "mnuAppointment"
                My.Forms.MainMenu.GoToNextForm = "frmAppointment"
                My.Forms.frmAppointment.Show(My.Forms.main)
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
        LoadDateOperator()
        LoadEmpType()
        LoadEmpList()
        LoadCustList()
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
        Dim frm As New frmSelectEmp
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            cbxEmpName.Value = frm.returnEMP.emp_id
        End If
    End Sub

    Private Sub btnCustSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSearch.Click
        Dim frm As New frmSelectCustomer
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            cbxCustName.Text = frm.returnCustomer.cust_id
        End If
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim dte As Date = dtpDate.Value
        Dim dteOperator As Integer = cbxDateOperator.Value
        Dim pos_id As Integer = cbxEmpType.Value
        Dim emp_id As String = cbxEmpName.Value
        Dim cust_id As String = cbxCustName.Value
        Dim qry = BeautyBase.ScheduleFactory.SearchAppointments(dteOperator, dte, pos_id, emp_id, cust_id, Nothing)
        For Each item In qry
            If item.SignIn Is Nothing Then
                item.SignIn = False
            End If
            If item.CheckOut Is Nothing Then
                item.CheckOut = False
            End If
        Next
        'UltraDataSource1.Band.DataSource = qry
        grdResult.DataSource = qry
    End Sub

    Private Sub grdResult_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdResult.AfterCellUpdate
        Dim app As appointmentB = CType(grdResult.DataSource, List(Of appointmentB))(e.Cell.Row.Index)
        If e.Cell.Value Then
            app.SignInDateTime = DateTime.Now
            BeautyBase.Factory.ShowBalloonTip(String.Format("註記客戶[{0}]到診確認", app.cust_name))
        Else
            app.SignInDateTime = Nothing
            BeautyBase.Factory.ShowBalloonTip(String.Format("取消客戶[{0}]到診註記", app.cust_name))
        End If
        BeautyBase.ScheduleFactory.UpdateAppointment(app)
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub grdResult_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Dim app As appointmentB = CType(grdResult.DataSource, List(Of appointmentB))(e.Row.Index)
        Dim frmEditor As New FrmAppointmentSearchEditor
        frmEditor.appObj = app
        If frmEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
            'BeautyBase.Factory.ShowBalloonTip("更新完成")
            Dim idx As Integer = e.Row.Index
            btnSearch.PerformClick()
            grdResult.ActiveRow = grdResult.Rows(idx)
        End If
    End Sub
End Class