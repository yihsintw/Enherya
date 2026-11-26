Imports Infragistics.Win.UltraWinSchedule
Imports BeautyBase
Imports BeautyDAL

Public Class ucDoorTreatment

    Private _event_name As String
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
    End Sub

    Private Sub cbxEvent_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnCreateID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCreateID.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        'frm.positionList = (New String(){"醫師","醫生"}).ToList() 
        If frm.ShowDialog() = DialogResult.OK Then
            'pnlContent.Controls.Clear()
            Dim empObj = frm.returnRows(0)
            txtEmpID.Text = empObj.emp_name
            txtEmpID.Tag = empObj
            If empObj.positionList.Contains("醫師") _
               OrElse empObj.positionList.Contains("醫生") Then
                pnlPractitioner.Visible = True
            Else
                pnlPractitioner.Visible = False
            End If


            Dim uc As ucCalendar = Nothing 
            If pnlContent.Controls.Count > 0 Then
                uc = pnlContent.Controls.Find("ucCalendar", False)(0)
            Else
                uc = New ucCalendar
                AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
                AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
                uc.Name = "ucCalendar"
                uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                uc.ParentControl = me
            End If
            uc.empObj = empObj
            'If txtPractitionerId.Tag IsNot Nothing 
            '    uc.PractitionerObj = txtPractitionerId.Tag 
            'End If
            uc.RefreshForm()

            pnlTimeSlot.Visible = True

            pnlTimeSlot.BringToFront()
            lblTimeSlot.Text = String.Empty
            lblTimeSlot.Tag = Nothing

            pnlPractitioner.BringToFront()
            pnlTimeSlot.BringToFront()
            btnAssignSchedule.BringToFront()
        End If
    End Sub
    Sub OnSelectedTimeSlotSelectionChanged(sender As UltraDayView, ByVal e As ucCalendar.TimeSlotRange)
        If e IsNot Nothing Then
            btnAssignSchedule.Enabled = True
            lblTimeSlot.Text = String.Format("{0} ~ {1}", e.StartDateTime.ToString(), e.EndDateTime.ToString())
            lblTimeSlot.Tag = e
            btnAssignSchedule.Tag = sender
            'Select Case sender.ActiveOwner.Tag 
            '    Case "P"
            '        btnAssignSchedule.Text = String.Format("建立[{0}]排程", "美容師")
            '    Case "D"
            '        btnAssignSchedule.Text = String.Format("建立[{0}]排程", "醫師")
            '    Case Else
            '        btnAssignSchedule.Text = "建立排程"
            'End Select
        Else
            btnAssignSchedule.Enabled = False
        End If
    End Sub

    Sub OnSelectedDateRangeChanged(ByVal e As SelectedDateRanges)
    End Sub

    Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSelect.Click
        Dim frm As New Selectors.frmSimpleCustomerList
        If frm.ShowDialog() = DialogResult.OK Then
            Dim cust As customer = frm.ReturnRow 
            txtCustName.Value = cust.cust_name
            txtCustID.Text = cust.cust_id
            txtCustID.Tag = cust
        End If
    End Sub

    Private Sub txtCustName_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustName.Enter
        txtCustName.SelectAll()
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

    Private Sub btnAssignSchedule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAssignSchedule.Click
        Dim custName As String = txtCustName.Text
        Dim startTime As DateTime, endTime As DateTime
        If String.IsNullOrEmpty(custName) Then
            MessageBox.Show("客戶姓名必須填寫!!", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf lblTimeSlot.Tag Is Nothing Then
            MessageBox.Show("必須指定預約區間!!", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim timeSlotRange As ucCalendar.TimeSlotRange = lblTimeSlot.Tag
        startTime = timeSlotRange.StartDateTime
        endTime = timeSlotRange.EndDateTime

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

            Dim assignedDoctor As Owner = Nothing
            appointmentObj.DataKey = Guid.NewGuid
            appB.pkey = appointmentObj.DataKey
            'appB.DataKey = appointmentObj.DataKey
            Dim calInfo As UltraCalendarInfo = uc.GetCalendarInfo
            
            Dim dv As UltraDayView = btnAssignSchedule.Tag 
            For Each item In uc.GetCalendarInfo.Owners
                If item is dv.ActiveOwner  Then
                    assignedDoctor = item
                    appointmentObj.Owner = assignedDoctor
                    Exit For 
                End If
                
            Next
            appB.emp_id = appointmentObj.Owner.Key
            appB.emp_name = appointmentObj.Owner.Name

            Dim AppEditor As New FrmAppointmentEditor
            'Dim ord_item As ord010_item = Nothing
            'Dim ord_header As ord010 = Nothing
            AppEditor.currentFormMode = Factory.enuFormMode.Create
            AppEditor.currentCalendarInfo = uc.GetCalendarInfo
            AppEditor.appointmentObj = appointmentObj
            AppEditor.assignedDoctor = assignedDoctor
            Dim eventDescr As String = ""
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
            If txtPractitionerId.Tag IsNot Nothing
                Dim empP As empp010 = txtPractitionerId.Tag
                appB.practitioner_id = empP.emp_id
                appB.practitioner_name = empP.emp_name
            End If


            'Dim AppEditor As New FrmAppointmentEditor
            ''AppEditor.ordItem = ord_Item
            ''AppEditor.ordHeader = ord_header
            'AppEditor.currentFormMode = Factory.FormMode.Create
            'AppEditor.currentCalendarInfo = uc.GetCalendarInfo
            'AppEditor.appointmentObj = appointmentObj
            'AppEditor.assignedDoctor = assignedDoctor

            'If String.IsNullOrEmpty(txtCustID.Text) Then
            '    appointmentObj.Subject = "事件:" & event_name & vbCrLf & "姓名: " & txtCustName.Text
            'Else
            '    Dim cst As customer = txtCustID.Tag
            '    appointmentObj.Subject = String.Format("事件:{3}" & vbCrLf & "姓名:{0}" & vbCrLf & "聯絡電話: {1}" & vbCrLf & "生日: {2}", cst.cust_name, cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday), event_name)
            '    AppEditor.currentCustomer = cst
            'End If

            If AppEditor.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim pkey = AppEditor.appObj.pkey
                If uc.AppointmentLst.Where(Function(p) p.pkey = pkey).Count = 0 Then
                    uc.AppointmentLst.Add(AppEditor.appObj)
                End If
            Else
                uc.GetCalendarInfo.Appointments.Remove(AppEditor.appointmentObj)
            End If
        End If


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

    Private Sub txtCustName_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustName.Leave
        Dim strCustName As String = txtCustName.Text
        Dim strCustID As String = ""
        If Not String.IsNullOrEmpty(strCustName) Then
            Dim custObj = CustFactory.instance.GetCustomerByCustName(strCustName)
            If custObj.Count > 0 Then
                strCustID = custObj(0).cust_id
                txtCustID.Value = strCustID
                txtCustID.Tag = custObj(0)
            End If
            Dim empObj As empp010 = Treatment.instance.GetLastTreatEmp(strCustID)
            txtEmpID.Text = empObj.emp_name
            txtEmpID.Tag = empObj
            Dim uc As New ucCalendar
            AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
            AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
            uc.Name = "ucCalendar"
            uc.empObj = empObj
            uc.Dock = DockStyle.Fill
            pnlContent.Controls.Add(uc)
            pnlTimeSlot.Visible = True

            lblTimeSlot.Text = String.Empty
            lblTimeSlot.Tag = Nothing
        End If
    End Sub

    Private Sub btnPractitionerId_Click(sender As Object, e As EventArgs) Handles btnPractitionerId.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        frm.DisplayClearValueButton = True
        AddHandler frm.OnClearValue, Sub(sender1 As Object)
                                         txtPractitionerId.Text = String.Empty
                                         txtPractitionerId.Tag = Nothing
                                     End Sub
        frm.positionList = (New String() {"美容師"}).ToList()
        If frm.ShowDialog() = DialogResult.OK Then
            
            Dim practitionerObj = frm.returnRows(0)

            txtPractitionerId.Text = practitionerObj.emp_name
            txtPractitionerId.Tag = practitionerObj
            'Dim uc As  ucCalendar = Nothing 
            'If pnlContent.Controls.Count > 0 Then
            '    uc = pnlContent.Controls.Find("ucCalendar",False)(0)
            'Else
            '    uc = New ucCalendar
            '    AddHandler uc.OnSelectedDateRangeChange, AddressOf OnSelectedDateRangeChanged
            '    AddHandler uc.OnSelectedTimeSlotSelectionChanged, AddressOf OnSelectedTimeSlotSelectionChanged
            '    uc.Name = "ucCalendar"
            '    uc.PractitionerObj  = practitionerObj
            '    uc.Dock = DockStyle.Fill
            '    uc.ParentControl = me
            '    pnlContent.Controls.Add(uc)
            'End If
            'uc.PractitionerObj = practitionerObj 

            'If txtEmpID.Tag IsNot Nothing 
            '    uc.empObj = txtEmpID.Tag 
            'End If
            'uc.Refresh()

            'pnlTimeSlot.Visible = True
            'pnlTimeSlot.BringToFront()
            'lblTimeSlot.Text = String.Empty
            'lblTimeSlot.Tag = Nothing

            'btnAssignSchedule.BringToFront()
        End If
    End Sub
End Class
