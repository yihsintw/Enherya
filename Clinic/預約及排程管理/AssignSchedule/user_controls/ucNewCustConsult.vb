Imports Infragistics.Win.UltraWinSchedule
Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinToolTip
Imports System.ComponentModel

Public Class ucNewCustConsult
    Public Property NewCustType As String
    Public Property OnlineEditorName As String
    Public Property ParentControl As frmAssignSteps
    Private _event_name As String

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Public Property event_name() As String
        Get
            Return _event_name
        End Get
        Set(ByVal value As String)
            _event_name = value
        End Set
    End Property


    Private Sub ucDoorTreatment_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        'lblTitle.Text = String.Format("{0}排程", event_name)
        If frmAssignSteps.ConsultItemList IsNot Nothing Then
            Dim lst = frmAssignSteps.ConsultItemList.OrderBy(Function(p) p.SortBy).ToList()
            cboEventDescr.DataSource = lst
            cboEventDescr.DisplayMember = "ItemName"
            cboEventDescr.ValueMember = "ItemName"
            'If lst.Count > 0 Then
            '    cboEventDescr.SelectedIndex = 0
            'End If
        End If
    End Sub

    Private Sub cbxEvent_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Dim selectedEmpObj As empp010
    Private Sub btnCreateID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCreateID.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition
        If frm.ShowDialog() = DialogResult.OK Then
            pnlContent.Controls.Clear()
            selectedEmpObj = frm.returnRows(0)
            txtEmpID.Text = selectedEmpObj.emp_name
            txtEmpID.Tag = selectedEmpObj.emp_id

            If cboEventDescr.SelectedIndex >= 0 Then
                Dim uc As New ucCalendar
                AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
                AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
                uc.Name = "ucCalendar"
                uc.empObj = selectedEmpObj
                uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                pnlTimeSlot.Visible = True

                lblTimeSlot.Text = String.Empty
                lblTimeSlot.Tag = Nothing

                pnlTimeSlot.BringToFront()
                btnAssignSchedule.BringToFront()
            Else
                cboEventDescr.Focus()
            End If
        End If
    End Sub
    Sub OnSelectedTimeSlotSelectionChanged(sender As UltraDayView, ByVal e As ucCalendar.TimeSlotRange)
        If e IsNot Nothing Then
            btnAssignSchedule.Enabled = True
            lblTimeSlot.Text = String.Format("{0} ~ {1}", e.startDateTime.ToString(), e.endDateTime.ToString())
            lblTimeSlot.Tag = e
        Else
            btnAssignSchedule.Enabled = False
        End If
    End Sub

    Sub OnSelectedDateRangeChanged(ByVal e As SelectedDateRanges)
    End Sub

    Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSelect.Click
        Dim frm As New frmCustProfile
        If frm.ShowDialog() = DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                txtCustName.Value = frm.returnCustomer.cust_name
                txtCustID.Text = frm.returnCustomer.cust_id
                txtCustID.Tag = frm.returnCustomer
            End If
        End If
    End Sub

    Private Sub txtCustName_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustName.Enter
        ' txtCustName.SelectAll()
    End Sub

    Private Sub txtCustName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustName.TextChanged
        If String.IsNullOrEmpty(txtCustName.Text) Then
            txtCustID.Text = String.Empty
            txtCustID.Tag = Nothing

            pnlEmpSelect.Visible = False
            pnlTimeSlot.Visible = False
        Else
            pnlEmpSelect.Visible = True
        End If
    End Sub

    Sub UpdateNewCustType()
        NewCustType = ParentControl.cboEventType.Value
        OnlineEditorName = ParentControl.cboOnlineEditor.Value
    End Sub

    Private Sub btnAssignSchedule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAssignSchedule.Click
        Dim custName As String = txtCustName.Text
        Dim startTime As DateTime, endTime As DateTime
        UpdateNewCustType()

        If String.IsNullOrEmpty(custName) Then
            MessageBox.Show("客戶姓名必須填寫!!", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf lblTimeSlot.Tag Is Nothing Then
            MessageBox.Show("必須指定預約區間!!", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(cboEventDescr.Value) Then
            MessageBox.Show("諮詢內容必須提供!!", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim custId = txtCustID.Text
        Dim eventname As String = "新客諮詢"
        Dim futureApp = ScheduleFactory.GetFutureAppointment(custId, eventname)
        If futureApp IsNot Nothing Then
            Dim appSpan = String.Format("{0} - {1}", futureApp.StartDateTime.Value.ToString("yyyy/MM/dd HH:mm"), futureApp.EndDateTime.Value.ToString("HH:mm"))
            Dim msg As String = String.Format("目前客戶已經有[{0}]預約[{1}]" & vbCrLf & "不可新增一個以上的[{0}]預約", eventname, appSpan)
            MessageBox.Show(msg, "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim timeSlotRange As ucCalendar.TimeSlotRange = lblTimeSlot.Tag
        startTime = timeSlotRange.startDateTime
        endTime = timeSlotRange.endDateTime

        If pnlContent.Controls.Count = 0 Then
            Exit Sub
        End If

        Dim uc As ucCalendar = pnlContent.Controls.Find("ucCalendar", False)(0)
        If uc IsNot Nothing Then
            Dim appB As New appointmentB
            Dim appointmentObj As Appointment = uc.GetCalendarInfo().Appointments.Add(startTime, endTime, "")
            appointmentObj.Tag = appB
            appB.StartDateTime = appointmentObj.StartDateTime
            appB.EndDateTime = appointmentObj.EndDateTime
            appB.NewCustType = NewCustType
            appB.OnlineEditorName = OnlineEditorName
            Dim assignedDoctor As Owner = Nothing
            appointmentObj.DataKey = Guid.NewGuid
            appB.pkey = appointmentObj.DataKey
            'appB.DataKey = appointmentObj.DataKey
            For Each item In uc.GetCalendarInfo.Owners
                If item.Key = txtEmpID.Tag Then
                    assignedDoctor = item
                    appointmentObj.Owner = assignedDoctor
                    Exit For
                End If
            Next
            appB.emp_id = appointmentObj.Owner.Key
            appB.emp_name = appointmentObj.Owner.Name
            appB.event_descr = cboEventDescr.Value ' txtEventDescr.Text & ""

            Dim AppEditor As New FrmAppointmentEditor
            'Dim ord_item As ord010_item = Nothing
            'Dim ord_header As ord010 = Nothing
            AppEditor.currentFormMode = Factory.enuFormMode.Create
            AppEditor.currentCalendarInfo = uc.GetCalendarInfo
            AppEditor.appointmentObj = appointmentObj
            AppEditor.assignedDoctor = assignedDoctor
            AppEditor.event_descr = appB.event_descr & ""


            Dim eventDescr As String = ""
            If Not String.IsNullOrEmpty(cboEventDescr.Value) Then
                eventDescr = vbCrLf & "排程項目:" & cboEventDescr.Value
            End If
            'If Not String.IsNullOrEmpty(txtEventDescr.Text) Then
            '    eventDescr = vbCrLf & "排程項目:" & txtEventDescr.Text
            'End If
            If String.IsNullOrEmpty(txtCustID.Text) Then
                appointmentObj.Subject = "事件:" & event_name & eventDescr & vbCrLf & "姓名: " & txtCustName.Text
            Else
                Dim cst As customer = txtCustID.Tag
                appointmentObj.Subject = String.Format("事件:{3}" & vbCrLf & "姓名:{0}" & vbCrLf & "聯絡電話: {1}" & vbCrLf & "生日: {2}", cst.cust_name, cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), event_name & eventDescr)
                AppEditor.currentCustomer = cst
            End If

            appB.Subject = appointmentObj.Subject
            appB.Location = appointmentObj.Location
            appB.Description = appointmentObj.Description
            appB.cust_id = txtCustID.Text
            appB.cust_name = txtCustName.Text
            If AppEditor.currentCustomer Is Nothing Then
                appB.is_new_cust = True
            Else
                If AppEditor.currentCustomer.init_treatment_date.HasValue Then
                    appB.is_new_cust = False
                Else
                    appB.is_new_cust = True
                End If
                appB.cust_birthday = AppEditor.currentCustomer.birthday
                appB.cust_phone_home = AppEditor.currentCustomer.phone_home
                appB.cust_phone_mobile = AppEditor.currentCustomer.phone_mobile
                appB.cust_phone_work = AppEditor.currentCustomer.phone_work
            End If
            appB.CreateId = CurrentUser.instance.LoginInfo.emp_id
            appB.create_name = CurrentUser.instance.LoginInfo.emp_name
            appB.CreateDate = DateTime.Now
            appB.event_name = event_name
            appB.event_descr = cboEventDescr.Value ' txtEventDescr.Text
            If AppEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim pkey = AppEditor.appObj.pkey
                If uc.AppointmentLst.Where(Function(p) p.pkey = pkey).Count = 0 Then
                    uc.AppointmentLst.Add(AppEditor.appObj)
                End If
            Else
                uc.GetCalendarInfo.Appointments.Remove(AppEditor.appointmentObj)
            End If

            'Dim appointmentObj As Appointment = uc.GetCalendarInfo().Appointments.Add(startTime, endTime, "")
            'Dim assignedDoctor As Owner = Nothing
            'appointmentObj.DataKey = Guid.NewGuid
            'For Each item In uc.GetCalendarInfo.Owners
            '    If item.Key = txtEmpID.Tag Then
            '        assignedDoctor = item
            '        appointmentObj.Owner = assignedDoctor
            '        Exit For
            '    End If
            'Next

            'Dim AppEditor As New FrmAppointmentEditor
            ''AppEditor.ordItem = ord_Item
            ''AppEditor.ordHeader = ord_header
            'AppEditor.currentFormMode = Factory.FormMode.Create
            'AppEditor.currentCalendarInfo = uc.GetCalendarInfo
            'AppEditor.appointmentObj = appointmentObj
            'AppEditor.assignedDoctor = assignedDoctor
            'AppEditor.event_descr = txtEventDescr.Text
            'Dim eventDescr As String = ""
            'If Not String.IsNullOrEmpty(txtEventDescr.Text) Then
            '    eventDescr = vbCrLf & "排程項目:" & txtEventDescr.Text
            'End If
            'If String.IsNullOrEmpty(txtCustID.Text) Then
            '    appointmentObj.Subject = "事件:" & event_name & eventDescr & vbCrLf & "姓名: " & txtCustName.Text
            'Else
            '    Dim cst As customer = txtCustID.Tag
            '    appointmentObj.Subject = String.Format("事件:{3}" & vbCrLf & "姓名:{0}" & vbCrLf & "聯絡電話: {1}" & vbCrLf & "生日: {2}", cst.cust_name, cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), event_name & eventDescr)
            '    AppEditor.currentCustomer = cst
            'End If

            'If AppEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
            '    Dim pkey = AppEditor.appObj.pkey
            '    If uc.AppointmentLst.Where(Function(p) p.pkey = pkey).Count = 0 Then
            '        uc.AppointmentLst.Add(AppEditor.appObj)
            '    End If
            'Else
            '    uc.GetCalendarInfo.Appointments.Remove(AppEditor.appointmentObj)
            'End If
        End If


    End Sub

    Private Sub txtCustName_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustName.ValueChanged

    End Sub

    Private Sub UltraLabel1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraLabel1.Click

    End Sub

    Private Sub txtCustNo_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustID.Leave
        Dim cust_id As String = txtCustID.Text
        If Not String.IsNullOrEmpty(cust_id) Then
            Dim qry = CustFactory.instance.GetCustomer(cust_id)
            If qry IsNot Nothing Then
                txtCustName.Text = qry.cust_name
                txtCustID.Tag = qry
            Else
                MessageBox.Show("無效的客戶病歷號碼")
                txtCustID.Focus()
                txtCustID.SelectAll()
            End If
        End If
    End Sub

    Private Sub txtCustID_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustID.ValueChanged

    End Sub

    Private Sub txtCustName_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustName.Click
        Factory.ShowBalloonTip("諮詢排程必須由目前已存在客戶選出", "諮詢提示")
    End Sub

    Private Sub txtCustName_MouseEnter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustName.MouseEnter
        'Dim ti As New UltraToolTipInfo()
        'ti.ToolTipText = "諮詢排程的客戶" & vbCrLf & "必須是現有資料庫內的客戶"
        'ti.ToolTipTitle = "系統提示"
        'ti.ToolTipImage = ToolTipImage.Info
        'UltraToolTipManager1.SetUltraToolTip(txtCustName, ti)
        UltraToolTipManager1.ShowToolTip(txtCustName, False)
    End Sub

    Private Sub btnExistCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExistCustSelect.Click
        Dim frm As New Selectors.frmSimpleCustomerList
        If frm.ShowDialog() = DialogResult.OK Then
            txtCustName.Value = frm.ReturnRow.cust_name
            txtCustID.Text = frm.ReturnRow.cust_id
            txtCustID.Tag = frm.ReturnRow
        End If
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
    End Sub

    Private Sub cboEventDescr_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboEventDescr.SelectionChangeCommitted
        If Not String.IsNullOrEmpty(txtEmpID.Text) Then
            pnlContent.Controls.Clear()

            Dim uc As New ucCalendar
            AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
            AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
            uc.Name = "ucCalendar"
            If selectedEmpObj IsNot Nothing Then
                uc.empObj = selectedEmpObj
            End If
            uc.Dock = DockStyle.Fill
            pnlContent.Controls.Add(uc)
            pnlTimeSlot.Visible = True

            lblTimeSlot.Text = String.Empty
            lblTimeSlot.Tag = Nothing

            pnlTimeSlot.BringToFront()
            btnAssignSchedule.BringToFront()
        End If
    End Sub
End Class
