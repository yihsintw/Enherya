Imports BeautyBase
Imports BeautyDAL

Imports Infragistics.Win.UltraWinSchedule
Imports System.ComponentModel

Public Class FrmAppointmentSearchEditor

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

    Private _ordHeader As ord010
    Public Property ordHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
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


    Private _ordItem As ord010_item
    Public Property ordItem() As ord010_item
        Get
            Return _ordItem
        End Get
        Set(ByVal value As ord010_item)
            _ordItem = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                appObj.event_name = cbxEventName.Value
                If appObj.event_name = "療程" AndAlso ordItem Is Nothing Then
                    Factory.ShowBalloonTip("[療程]事件必須指定療程項目")
                    Exit Sub
                End If
                If Not appObj.Subject.Contains("事件") Then
                    appObj.Subject = "事件:" & appObj.event_name & vbCrLf & appObj.Subject
                End If
                appObj.event_descr = txtEventDescr.Text
                appObj.emp_id = cbxDoctors.Value
                appObj.Description = txtDescription.Text

                Dim strStartDateTime As String = String.Format("{0} {1}", Convert.ToDateTime(dtpDate.Value).ToShortDateString, cbxStartTime.Value)
                Dim strEndDateTime As String = String.Format("{0} {1}", Convert.ToDateTime(dtpDate.Value).ToShortDateString, cbxEndTime.Value)
                appObj.StartDateTime = Convert.ToDateTime(strStartDateTime)
                appObj.EndDateTime = Convert.ToDateTime(strEndDateTime)

                If Not appObj.Subject.Contains("說明") Then
                    appObj.Subject = appObj.Subject & vbCrLf & "說明:" & appObj.Description
                Else
                    Dim idx As Integer = appObj.Subject.IndexOf("說明:")
                    Dim replString As String = appObj.Subject.Substring(idx)
                    appObj.Subject = Replace(appObj.Subject, replString, "說明:" & appObj.Description)
                End If

                If currentFormMode = BeautyBase.Factory.enuFormMode.Create Then
                    currentFormMode = BeautyBase.Factory.enuFormMode.Insert
                    'appointmentObj.Location = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                    appObj.reg_id = Factory.GetNextNum("REG", appObj.StartDateTime)
                    appObj.CreateDate = DateTime.Now()
                    appObj.CreateId = CurrentUser.instance.LoginInfo.emp_id
                    If ordHeader IsNot Nothing Then
                        appObj.order_num = ordHeader.order_num
                    End If
                    If ordItem IsNot Nothing Then
                        appObj.orditem_pkey = ordItem.pkey
                    End If

                    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                    If rs.IsSuccess Then
                        BeautyBase.Factory.ShowBalloonTip("新增排程完成" _
                                                          & vbCrLf & String.Format("排程事件: {0}", appObj.event_name) _
                                                          & IIf(String.IsNullOrEmpty(appObj.order_num), "", vbCrLf & String.Format("訂單編號: {0}", appObj.order_num)) _
                                                          & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                                                          & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "新增排程失敗")
                    End If

                ElseIf currentFormMode = BeautyBase.Factory.enuFormMode.Edit Then

                    Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)
                    '如果變更的日期與原本不一,就重新取得掛號單
                    If origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> Convert.ToDateTime(appObj.StartDateTime).ToString("yyyy/MM/dd") Then
                        appObj.reg_id = Factory.GetNextNum("REG", appObj.StartDateTime)
                    End If
                    appObj.UpdateId = CurrentUser.instance.LoginInfo.emp_id
                    appObj.UpdateDate = DateTime.Now()

                    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                    If rs.IsSuccess Then
                        currentFormMode = BeautyBase.Factory.enuFormMode.Update

                        BeautyBase.Factory.ShowBalloonTip("更新排程完成" _
                                                              & vbCrLf & String.Format("排程事件: {0}", appObj.event_name) _
                                                              & IIf(String.IsNullOrEmpty(appObj.order_num), "", vbCrLf & String.Format("訂單編號: {0}", appObj.order_num)) _
                                                              & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                                                              & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "更新排程失敗")
                    End If

                End If









                'If currentFormMode = BeautyBase.Factory.FormMode.Create Then
                '    currentFormMode = BeautyBase.Factory.FormMode.Insert
                '    'appointmentObj.Location = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                '    appObj.reg_id = Factory.GetNextNum("REG", appObj.StartDateTime)
                '    appObj.CreateDate = DateTime.Now()
                '    appObj.CreateId = CurrentUser.instance.LoginInfo.emp_id

                '    If ordItem IsNot Nothing Then
                '        appObj.orditem_pkey = ordItem.pkey
                '    End If
                '    If ordHeader IsNot Nothing Then
                '        appObj.order_num = ordHeader.order_num
                '    End If
                '    appObj.event_name = cbxEventName.Value

                '    If appObj.event_name = "療程" AndAlso ordItem Is Nothing Then
                '        Factory.ShowBalloonTip("[療程]事件必須指定療程項目")
                '        Exit Sub
                '    End If

                '    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                '    If rs.IsSuccess Then
                '        BeautyBase.Factory.ShowBalloonTip("新增排程完成" _
                '                                          & vbCrLf & String.Format("排程事件: {0}", appObj.event_name) _
                '                                          & IIf(String.IsNullOrEmpty(appObj.order_num), "", vbCrLf & String.Format("訂單編號: {0}", appObj.order_num)) _
                '                                          & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                '                                          & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                '        Me.DialogResult = Windows.Forms.DialogResult.OK
                '    Else
                '        BeautyBase.Factory.ShowBalloonTip(rs.message, "新增排程失敗")
                '    End If

                'ElseIf currentFormMode = BeautyBase.Factory.FormMode.Edit Then
                '    Dim origApp = BeautyBase.ScheduleFactory.GetAppointmentByPkey(appObj.pkey)
                '    '如果變更的日期與原本不一,就重新取得掛號單
                '    If origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> Convert.ToDateTime(appObj.StartDateTime).ToString("yyyy/MM/dd") Then
                '        appObj.reg_id = Factory.GetNextNum("REG", appObj.StartDateTime)
                '    End If
                '    appObj.UpdateId = CurrentUser.instance.LoginInfo.emp_id
                '    appObj.UpdateDate = DateTime.Now()
                '    appObj.event_name = cbxEventName.Value
                '    If ordItem IsNot Nothing Then
                '        appObj.orditem_pkey = ordItem.pkey
                '    End If
                '    If ordHeader IsNot Nothing Then
                '        appObj.order_num = ordHeader.order_num
                '    End If

                '    If appObj.event_name = "療程" AndAlso ordItem Is Nothing Then
                '        Factory.ShowBalloonTip("[療程]事件必須指定療程項目")
                '        Exit Sub
                '    End If

                '    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                '    If rs.IsSuccess Then
                '        currentFormMode = BeautyBase.Factory.FormMode.Update

                '        BeautyBase.Factory.ShowBalloonTip("更新排程完成" _
                '                                            & vbCrLf & String.Format("排程事件: {0}", appObj.event_name) _
                '                                            & IIf(String.IsNullOrEmpty(appObj.order_num), "", vbCrLf & String.Format("訂單編號: {0}", appObj.order_num)) _
                '                                              & vbCrLf & String.Format("日期: {0}", appObj.StartDateTime.Value.ToString("yyyy/MM/dd")) _
                '                                              & vbCrLf & String.Format("時間:{0}-{1}", appObj.StartDateTime.Value.ToString("HH:mm"), appObj.EndDateTime.Value.ToString("HH:mm")))
                '        Me.DialogResult = Windows.Forms.DialogResult.OK
                '    Else
                '        BeautyBase.Factory.ShowBalloonTip(rs.message, "更新排程失敗")
                '    End If


                'End If


            Case "mnuDelete"
                'If MessageBox.Show("確定刪除此預約排程?", "刪除排程警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                currentFormMode = BeautyBase.Factory.enuFormMode.Delete
                Me.DialogResult = Windows.Forms.DialogResult.OK
                'End If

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
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "新增並關閉"
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = False
            Case BeautyBase.Factory.enuFormMode.Edit
                Me.Text = "修改預約排程"
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "儲存並關閉"
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = True
        End Select
        InitLoad()
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        appObj.RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Sub InitLoad()
        If appObj IsNot Nothing Then
            Dim order_num As String = appObj.order_num
            If Not String.IsNullOrEmpty(order_num) Then
                ordHeader = OrderFactory.GetOrderByOrderNum(order_num)
                Dim heal_detail_no As String = appObj.heal_detail_no
                If Not String.IsNullOrEmpty(heal_detail_no) Then
                    ordItem = OrderFactory.GetOrderItemByHealDetailNo(order_num, heal_detail_no)
                End If
            End If

            lblNewCustType.Text = appObj.NewCustType
            lblOnlineEditorName.Text = appObj.OnlineEditorName

            Select Case appObj.event_name
                Case "新客諮詢"
                    pnlNewCustType.Visible = True
                    Select Case appObj.NewCustType & ""
                        Case "線上新客"
                            pnlOnlineEditorName.Visible = True
                        Case Else
                            pnlOnlineEditorName.Visible = False

                    End Select
                Case Else
                    pnlNewCustType.Visible = False
            End Select
        End If

        cbxDoctors.DisplayMember = "descr"
        cbxDoctors.ValueMember = "code"
        Dim vDoctors = ScheduleFactory.GetDoctors(0)
        Dim lookups As New List(Of LookupString)
        For Each item In vDoctors
            lookups.Add(New LookupString() With {.descr = item.emp_name, .code = item.emp_id})
        Next
        cbxDoctors.DataSource = lookups

        Dim eventList = ScheduleFactory.GetAppointmentEvents
        cbxEventName.DataSource = eventList
        cbxEventName.DisplayMember = "event_name"
        cbxEventName.ValueMember = "event_name"

        cbxStartTime.DataSource = Factory.GetHoursList(15)
        cbxStartTime.DisplayMember = "descr"
        cbxStartTime.ValueMember = "code"
        cbxEndTime.DataSource = Factory.GetHoursList(15)
        cbxEndTime.DisplayMember = "descr"
        cbxEndTime.ValueMember = "code"

        cbxEventName.DataBindings.Add("text", appObj, "event_name", True, DataSourceUpdateMode.OnPropertyChanged, "門診")
        cbxDoctors.Value = appObj.emp_id
        lblCustName.DataBindings.Add("text", appObj, "cust_name")
        txtOrderNo.DataBindings.Add("text", appObj, "order_num")
        txtDescription.DataBindings.Add("text", appObj, "description")
        txtEventDescr.Text = appObj.event_descr
        
        dtpDate.Value = appObj.StartDateTime
        cbxStartTime.Value = appObj.StartDateTime.Value.ToString("HH:mm")
        cbxEndTime.Value = appObj.EndDateTime.Value.ToString("HH:mm")

        'If appObj IsNot Nothing Then
        txtFullName.Text = appObj.detail_name ' String.Format("{0}/{1}/{2}", ordItem.master_name, ordItem.item_name, ordItem.detail_name)
        txtHeal_Detail_No.Text = appObj.heal_detail_no ' ordItem.heal_detail_no
        'End If


        AddHandler CType(appObj, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged

        If cbxEventName.Text = "療程" Then
            pnlOrder.Visible = True
        Else
            pnlOrder.Visible = False
        End If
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
            'appointmentObj.StartDateTime = appObj.StartDateTime
        End If

        If cbxEndTime.SelectedIndex > -1 Then
            Dim strEndTime As String = cbxEndTime.Value
            Integer.TryParse(strEndTime.Split(":")(0), hour)
            Integer.TryParse(strEndTime.Split(":")(1), minute)
            appObj.EndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
            'appointmentObj.EndDateTime = appObj.EndDateTime
        End If
    End Sub

    Private Sub cbxStartTime_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxStartTime.SelectionChangeCommitted
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        If cbxStartTime.SelectedIndex > -1 Then
            Dim strStartTime As String = cbxStartTime.Value
            Integer.TryParse(strStartTime.Split(":")(0), hour)
            Integer.TryParse(strStartTime.Split(":")(1), minute)
            Dim dteStartDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)

            Dim strEndTime As String = cbxEndTime.Value
            Integer.TryParse(strEndTime.Split(":")(0), hour)
            Integer.TryParse(strEndTime.Split(":")(1), minute)
            Dim dteEndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)

            If dteStartDateTime >= dteEndDateTime Then
                cbxEndTime.Value = dteStartDateTime.AddMinutes(15).ToString("HH:mm")
            End If

        End If
    End Sub

    Private Sub cbxStartTime_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxStartTime.ValueChanged
        

    End Sub

    Private Sub cbxEndTime_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxEndTime.SelectionChangeCommitted
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        If cbxEndTime.SelectedIndex > -1 Then
            Dim strStartTime As String = cbxStartTime.Value
            Integer.TryParse(strStartTime.Split(":")(0), hour)
            Integer.TryParse(strStartTime.Split(":")(1), minute)
            Dim dteStartDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)

            Dim strEndTime As String = cbxEndTime.Value
            Integer.TryParse(strEndTime.Split(":")(0), hour)
            Integer.TryParse(strEndTime.Split(":")(1), minute)
            Dim dteEndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)

            If dteStartDateTime >= dteEndDateTime Then
                cbxStartTime.Value = dteEndDateTime.AddMinutes(-15).ToString("HH:mm")
            End If

        End If




        'Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        'Dim hour As Integer, minute As Integer

        'If cbxEndTime.SelectedIndex > -1 Then
        '    Dim strEndTime As String = cbxEndTime.Value
        '    Integer.TryParse(strEndTime.Split(":")(0), hour)
        '    Integer.TryParse(strEndTime.Split(":")(1), minute)
        '    'appObj.EndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
        '    If appObj.EndDateTime < appObj.StartDateTime Then
        '        cbxStartTime.Value = Convert.ToDateTime(appObj.EndDateTime).AddMinutes(-15).ToString("HH:mm")
        '    End If
        'End If
    End Sub

    Private Sub txtDescription_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.ValueChanged
        'appObj.Description = txtDescription.Text
    End Sub

    Private Sub btnOrderItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOrderItem.Click
        Dim frm As New Selectors.frmSelectOrders
        Dim cust_id As String = appObj.cust_id
        If Not String.IsNullOrEmpty(cust_id) Then
            If frm.ShowOrderByCustomer(cust_id) = Windows.Forms.DialogResult.OK Then
                ordHeader = frm.returnOrder
                ordItem = frm.returnOrderItem
                txtOrderNo.Text = ordHeader.order_num
                txtHeal_Detail_No.Text = ordItem.heal_detail_no
                txtFullName.Text = ordItem.detail_full_name

                appObj.order_num = ordHeader.order_num
                appObj.heal_detail_no = ordItem.heal_detail_no
                Dim event_name As String = cbxEventName.Value
                Dim cst As customer = CustFactory.instance.GetCustomer(cust_id)
                appObj.Subject = "事件:" & event_name & IIf(ordHeader IsNot Nothing, vbCrLf & "訂單編號: " & ordHeader.order_num, "") _
                                                       & IIf(ordItem IsNot Nothing, vbCrLf & "療程項目: " & ordItem.heal_detail_no, "") _
                                                       & String.Format(vbCrLf & "姓名:{0}" & vbCrLf & "聯絡電話: {1}" & vbCrLf & "生日: {2}", cst.cust_name, cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday))
            End If
        End If
    End Sub

    Private Sub cbxEventName_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxEventName.SelectionChangeCommitted
        'Dim subject As String = appointmentObj.Subject
        'Dim arr = subject.Split(vbCrLf)
        Dim newSubject As String = ""
        Dim containEvent As Boolean = False
        Dim event_name As String = cbxEventName.Value
       
        Select Case event_name
            Case "療程"
                pnlOrder.Visible = True
            Case Else
                pnlOrder.Visible = False

                appObj.heal_detail_no = Nothing
                appObj.order_num = Nothing
                ordHeader = Nothing
                ordItem = Nothing

                txtOrderNo.Text = String.Empty
                txtHeal_Detail_No.Text = String.Empty
                txtFullName.Text = String.Empty
        End Select

        Dim custInfo As String = ""
        If lblCustName.Tag IsNot Nothing Then
            Dim cst As customer = lblCustName.Tag
            custInfo = String.Format(vbCrLf & "姓名:{0}" & vbCrLf & "聯絡電話: {1}" & vbCrLf & "生日: {2}", cst.cust_name, cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday))
        Else
            custInfo = vbCrLf & "姓名" & lblCustName.Text
        End If

        Dim order_num As String = "", heal_detail_no As String = ""
        If ordHeader IsNot Nothing Then
            order_num = ordHeader.order_num
        End If
        If ordItem IsNot Nothing Then
            heal_detail_no = ordItem.heal_detail_no
        End If
        appObj.Subject = "事件:" & event_name & IIf(Not String.IsNullOrEmpty(order_num), vbCrLf & "訂單編號: " & order_num, "") _
                                                       & IIf(Not String.IsNullOrEmpty(heal_detail_no), vbCrLf & "療程項目: " & heal_detail_no, "") & custInfo
    End Sub

    Private Sub cbxDoctors_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxDoctors.SelectionChanged
        'Dim emp_id As String = cbxDoctors.Value
        'appObj.emp_id = emp_id
    End Sub

    Private Sub txtEventDescr_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEventDescr.ValueChanged
        'Dim strEventDescr As String = txtEventDescr.Text
        'appObj.event_descr = strEventDescr
    End Sub

    Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustSelect.Click
        Dim frm As New Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        Dim cust_name As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                cust_id = frm.returnCustomer.cust_id
                cust_name = frm.returnCustomer.cust_name
                lblCustName.Text = cust_name
                lblCustName.Tag = cust_id
                appObj.cust_id = cust_id
                appObj.cust_name = cust_name
                appObj.Subject = String.Format("{0}({1})", appObj.emp_name, appObj.cust_name)
            End If
        End If
        frm.Dispose()
    End Sub

    Private Sub FrmAppointmentSearchEditor_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class