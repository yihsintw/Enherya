Imports BeautyBase
Imports BeautyDAL

Imports Infragistics.Win.UltraWinSchedule
Imports System.ComponentModel

Public Class FrmDutyOffEditor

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

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                If currentFormMode = BeautyBase.Factory.enuFormMode.Create Then
                    currentFormMode = BeautyBase.Factory.enuFormMode.Insert
                    'appointmentObj.Location = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                    appObj.reg_id = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                    appObj.CreateDate = DateTime.Now()
                    appObj.CreateId = CurrentUser.instance.LoginInfo.emp_id
                    appObj.order_num = txtLocation.Text
                    appObj.cust_id = "HOLIDAY"
                    appObj.SignIn = True
                    appObj.CheckOut = True
                    appointmentObj.Location = txtLocation.Text

                    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                    If rs.IsSuccess Then
                        BeautyBase.Factory.ShowBalloonTip("新增休假排程完成" _
                                                          & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                                                          & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "新增休假排程失敗")
                    End If

                ElseIf currentFormMode = BeautyBase.Factory.enuFormMode.Edit Then
                    currentFormMode = BeautyBase.Factory.enuFormMode.Update
                    Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)
                    '如果變更的日期與原本不一,就重新取得掛號單
                    If origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> appointmentObj.StartDateTime.ToString("yyyy/MM/dd") Then
                        appObj.reg_id = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                    End If
                    appObj.UpdateId = CurrentUser.instance.LoginInfo.emp_id
                    appObj.UpdateDate = DateTime.Now()
                    appObj.SignIn = True
                    appObj.CheckOut = True

                    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                    If rs.IsSuccess Then
                        BeautyBase.Factory.ShowBalloonTip("更新休假排程完成" _
                                                              & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                                                              & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "更新排程失敗")
                    End If
                End If


            Case "mnuDelete"
                currentFormMode = BeautyBase.Factory.enuFormMode.Delete
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuClose"
                If appObj.RecordState = BaseBeauty.enuRecordState.Modified Then
                    If MessageBox.Show("確定要放棄變更的資料?", "取消警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                        Exit Sub
                    End If
                End If
                currentFormMode = BeautyBase.Factory.enuFormMode.Display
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
            Case BeautyBase.Factory.enuFormMode.Create
                Me.Text = "新增預約排程"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Caption = "新增並關閉"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
            Case BeautyBase.Factory.enuFormMode.Edit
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
        appObj.order_num = appointmentObj.Location
        appObj.Location = appointmentObj.Location
        appObj.cust_id = "HOLIDAY"
        appObj.Description = appointmentObj.Description
        appObj.StartDateTime = appointmentObj.StartDateTime
        appObj.EndDateTime = appointmentObj.EndDateTime

        cbxStartTime.DataSource = Factory.GetHoursList(15)
        cbxStartTime.DisplayMember = "descr"
        cbxStartTime.ValueMember = "code"
        cbxEndTime.DataSource = Factory.GetHoursList(15)
        cbxEndTime.DisplayMember = "descr"
        cbxEndTime.ValueMember = "code"

        lblEmpName.DataBindings.Add("text", appObj, "emp_name")
        txtDescription.DataBindings.Add("text", appObj, "description")
        txtLocation.DataBindings.Add("text", appObj, "order_num")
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

    Private Sub txtDescription_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.ValueChanged
        appointmentObj.Description = txtDescription.Text
        appObj.Description = txtDescription.Text
    End Sub

    Private Sub txtLocation_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLocation.ValueChanged
        appObj.order_num = txtLocation.Value
        appointmentObj.Location = txtLocation.Value
    End Sub
End Class