Imports BeautyBase
Imports BeautyDAL

Imports Infragistics.Win.UltraWinSchedule
Imports System.ComponentModel

Public Class FrmAppointmentEditor

    Private _appointmentObj As Appointment
    Public Property appointmentObj() As Appointment
        Get
            Return _appointmentObj
        End Get
        Set(ByVal value As Appointment)
            _appointmentObj = value
        End Set
    End Property

    Private _currentCalendarInfo As UltraCalendarInfo
    Public Property currentCalendarInfo() As UltraCalendarInfo
        Get
            Return _currentCalendarInfo
        End Get
        Set(ByVal value As UltraCalendarInfo)
            _currentCalendarInfo = value
        End Set
    End Property

    Private _assignedDoctor As Owner
    Public Property assignedDoctor() As Owner
        Get
            Return _assignedDoctor
        End Get
        Set(ByVal value As Owner)
            _assignedDoctor = value
        End Set
    End Property


    Private _currentCustomer As customer
    Public Property currentCustomer() As customer
        Get
            Return _currentCustomer
        End Get
        Set(ByVal value As customer)
            _currentCustomer = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                If currentFormMode = BeautyBase.Factory.FormMode.Create Then
                    currentFormMode = BeautyBase.Factory.FormMode.Insert
                    appointmentObj.Location = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                    appObj.reg_id = appointmentObj.Location
                    appObj.CreateDate = DateTime.Now()
                    appObj.CreateId = CurrentUser.instance.LoginInfo.emp_id

                    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                    If rs.IsSuccess Then
                        BeautyBase.Factory.ShowBalloonTip("新增排程完成" _
                                                          & vbCrLf & String.Format("掛號單: {0} 號", appObj.reg_id) _
                                                          & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                                                          & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "新增排程失敗")
                    End If

                ElseIf currentFormMode = BeautyBase.Factory.FormMode.Edit Then
                    currentFormMode = BeautyBase.Factory.FormMode.Update
                    Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)
                    '如果變更的日期與原本不一,就重新取得掛號單
                    If origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> appointmentObj.StartDateTime.ToString("yyyy/MM/dd") Then
                        appointmentObj.Location = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                        appObj.reg_id = appointmentObj.Location
                    End If
                    appObj.UpdateId = CurrentUser.instance.LoginInfo.emp_id
                    appObj.UpdateDate = DateTime.Now()

                    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                    If rs.IsSuccess Then
                        BeautyBase.Factory.ShowBalloonTip("更新排程完成" _
                                                              & vbCrLf & String.Format("掛號單: {0} 號", appObj.reg_id) _
                                                              & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                                                              & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "更新排程失敗")
                    End If
                End If

                
            Case "mnuDelete"
                currentFormMode = BeautyBase.Factory.FormMode.Delete
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuClose"
                If appObj.RecordState = BaseBeauty.enuRecordState.Modified Then
                    If MessageBox.Show("確定要放棄變更的資料?", "取消警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                        Exit Sub
                    End If
                End If
                currentFormMode = BeautyBase.Factory.FormMode.Display
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub

    Private _appObj As appointmentB
    Public Property appObj() As appointmentB
        Get
            Return _appObj
        End Get
        Set(ByVal value As appointmentB)
            _appObj = value
        End Set
    End Property

    Private Sub FrmAppointmentEditor_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Select Case currentFormMode
            Case BeautyBase.Factory.FormMode.Create
                Me.Text = "新增預約排程"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Caption = "新增並關閉"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
            Case BeautyBase.Factory.FormMode.Edit
                Me.Text = "修改預約排程"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Caption = "儲存並關閉"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = True
        End Select
        InitLoad()
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        appObj.RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Sub InitLoad()
        appObj = New appointmentB
        appObj.RecordState = BaseBeauty.enuRecordState.None

        appObj.pkey = appointmentObj.DataKey
        appObj.emp_id = appointmentObj.Owner.Key
        appObj.emp_name = appointmentObj.Owner.Name
        appObj.Subject = appointmentObj.Subject
        appObj.cust_name = appointmentObj.Subject
        appObj.reg_id = appointmentObj.Location
        appObj.Location = appointmentObj.Location
        appObj.Description = appointmentObj.Description
        appObj.cust_id = currentCustomer.cust_id
        appObj.cust_name = currentCustomer.cust_name
        appObj.StartDateTime = appointmentObj.StartDateTime
        appObj.EndDateTime = appointmentObj.EndDateTime

        'cbxDoctors.DataSource = currentCalendarInfo.Owners

        cbxDoctors.DisplayMember = "descr"
        cbxDoctors.ValueMember = "code"

        Dim lookups As New List(Of LookupString)
        For Each item In currentCalendarInfo.Owners
            If Not item.IsUnassigned Then
                lookups.Add(New LookupString() With {.descr = item.Name, .code = item.Key})
            End If
        Next
        cbxDoctors.DataSource = lookups

        cbxStartTime.DataSource = Factory.GetHoursList(15)
        cbxStartTime.DisplayMember = "descr"
        cbxStartTime.ValueMember = "code"
        cbxEndTime.DataSource = Factory.GetHoursList(15)
        cbxEndTime.DisplayMember = "descr"
        cbxEndTime.ValueMember = "code"

        cbxDoctors.DataBindings.Add("value", appObj, "emp_id")
        lblCustName.DataBindings.Add("text", appObj, "cust_name")
        txtRegID.DataBindings.Add("text", appObj, "reg_id")
        txtDescription.DataBindings.Add("text", appObj, "description")
        'cbxDoctors.Value = assignedDoctor.Key
        'lblCustName.Text = currentCustomer.cust_name

        'cbxStartTime.Value = "08:00"
        'cbxEndTime.Value = "08:30"
        dtpDate.Value = appObj.StartDateTime
        cbxStartTime.Value = appObj.StartDateTime.Value.ToString("HH:mm")
        cbxEndTime.Value = appObj.EndDateTime.Value.ToString("HH:mm")

        AddHandler CType(appObj, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'MessageBox.Show(cbxStartTime.hour)
    End Sub

    Private Sub UltraSplitter1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraSplitter1.Click

    End Sub

    Private Sub dtpDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate.ValueChanged
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        If cbxStartTime.SelectedIndex > -1 Then
            Dim strStartTime As String = cbxStartTime.Value
            Integer.TryParse(strStartTime.Split(":")(0), hour)
            Integer.TryParse(strStartTime.Split(":")(1), minute)
            appObj.StartDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
            appointmentObj.StartDateTime = appObj.StartDateTime
        End If

        If cbxEndTime.SelectedIndex > -1 Then
            Dim strEndTime As String = cbxEndTime.Value
            Integer.TryParse(strEndTime.Split(":")(0), hour)
            Integer.TryParse(strEndTime.Split(":")(1), minute)
            appObj.EndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
            appointmentObj.EndDateTime = appObj.EndDateTime
        End If
    End Sub

    Private Sub cbxStartTime_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxStartTime.ValueChanged
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        If cbxStartTime.SelectedIndex > -1 Then
            Dim strStartTime As String = cbxStartTime.Value
            Integer.TryParse(strStartTime.Split(":")(0), hour)
            Integer.TryParse(strStartTime.Split(":")(1), minute)
            appObj.StartDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
            appointmentObj.StartDateTime = appObj.StartDateTime
            cbxEndTime.Value = appointmentObj.EndDateTime.ToString("HH:mm")
        End If

        'If cbxEndTime.SelectedIndex > -1 Then
        '    Dim strEndTime As String = cbxEndTime.Value
        '    Integer.TryParse(strEndTime.Split(":")(0), hour)
        '    Integer.TryParse(strEndTime.Split(":")(1), minute)
        '    appObj.EndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)

        '    If appObj.EndDateTime < appointmentObj.StartDateTime Then
        '        cbxEndTime.Value = appointmentObj.StartDateTime.ToString("HH:mm")
        '    End If
        '    appointmentObj.EndDateTime = appObj.EndDateTime
        'End If

        
    End Sub

    Private Sub cbxEndTime_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxEndTime.ValueChanged
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        'If cbxStartTime.SelectedIndex > -1 Then
        '    Dim strStartTime As String = cbxStartTime.Value
        '    Integer.TryParse(strStartTime.Split(":")(0), hour)
        '    Integer.TryParse(strStartTime.Split(":")(1), minute)
        '    appObj.StartDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
        '    appointmentObj.StartDateTime = appObj.StartDateTime
        'End If

        If cbxEndTime.SelectedIndex > -1 Then
            Dim strEndTime As String = cbxEndTime.Value
            Integer.TryParse(strEndTime.Split(":")(0), hour)
            Integer.TryParse(strEndTime.Split(":")(1), minute)
            appObj.EndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
            appointmentObj.EndDateTime = appObj.EndDateTime
            cbxStartTime.Value = appointmentObj.StartDateTime.ToString("HH:mm")
        End If
    End Sub

    Private Sub cbxDoctors_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxDoctors.ValueChanged
        Dim emp_id As String = cbxDoctors.Value
        For Each item In currentCalendarInfo.Owners
            If item.Key = emp_id Then
                appointmentObj.Owner = item
                appointmentObj.OwnerKey = item.Key
            End If
        Next
        appObj.emp_id = emp_id
    End Sub

    Private Sub txtSubject_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRegID.ValueChanged
        appointmentObj.Location = txtRegID.Text
    End Sub

    Private Sub txtDescription_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.ValueChanged
        appointmentObj.Description = txtDescription.Text
        appObj.Description = txtDescription.Text
    End Sub
End Class