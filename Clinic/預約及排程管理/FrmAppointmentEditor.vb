Imports BeautyBase
Imports BeautyDAL

Imports Infragistics.Win.UltraWinSchedule
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinDataSource

Public Class FrmAppointmentEditor

    Private _event_descr As String
    Public Property event_descr() As String
        Get
            Return _event_descr
        End Get
        Set(ByVal value As String)
            _event_descr = value
        End Set
    End Property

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

    Private _ordHeader As ord010
    Public Property ordHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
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

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs)
        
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
        'dtpDate.Value = DateTime.Today
        Select Case currentFormMode
            Case BeautyBase.Factory.enuFormMode.Create
                If appointmentObj.Tag IsNot Nothing Then
                    appObj = appointmentObj.Tag
                Else
                    appObj = New appointmentB
                    appObj.pkey = appointmentObj.DataKey
                    appObj.emp_id = appointmentObj.Owner.Key
                    appObj.emp_name = appointmentObj.Owner.Name
                    appObj.Subject = appointmentObj.Subject
                    appObj.cust_name = appointmentObj.Subject
                    If ordHeader IsNot Nothing Then
                        appObj.order_num = ordHeader.order_num
                    End If
                    If ordItem IsNot Nothing Then
                        appObj.orditem_pkey = ordItem.pkey
                    End If
                    appObj.Location = appointmentObj.Location
                    appObj.Description = appointmentObj.Description
                    Dim arr = appointmentObj.Subject.Split(vbCrLf)

                    If currentCustomer IsNot Nothing Then
                        appObj.cust_id = currentCustomer.cust_id
                        appObj.cust_name = currentCustomer.cust_name
                        appObj.is_new_cust = False
                    Else
                        appObj.is_new_cust = True
                        If arr.Count > 1 Then
                            For Each item In arr
                                If item.Contains("姓名") Then
                                    appObj.cust_name = Trim(item.Split(":")(1) & "")
                                    Exit For
                                End If
                            Next
                        Else
                            appObj.cust_name = appointmentObj.Subject.Replace("姓名:", "")
                        End If

                        appObj.StartDateTime = appointmentObj.StartDateTime
                        appObj.EndDateTime = appointmentObj.EndDateTime
                    End If

                    For Each item In arr
                        If item.Contains("事件") Then
                            appObj.event_name = Trim(item.Split(":")(1) & "")
                            Exit For
                        End If
                    Next
                End If
                appObj.RecordState = BaseBeauty.enuRecordState.Inserted
                appObj.event_descr = event_descr & ""
                Me.Text = "新增預約排程"
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "新增並關閉"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
            Case BeautyBase.Factory.enuFormMode.Edit
                appObj = appointmentObj.Tag
                Me.Text = "修改預約排程"
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "儲存並關閉"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = True
        End Select
        InitLoad()
    End Sub


    Private _operateRooms As List(Of OperateRoom)
    Public Property OperateRooms() As List(Of OperateRoom)
        Get
            Return _operateRooms
        End Get
        Set(ByVal value As List(Of OperateRoom))
            _operateRooms = value
        End Set
    End Property

    'Dim pb As New frmLoadingData
    Sub LoadOpRooms()
        Dim op_date As Date = dtpDate.Value
        'pb.ShowLoadingBar()
        
        Dim lst = ScheduleFactory.GetOperateRoomReservation(op_date)
        Dim facList = ScheduleFactory.GetFacilities.OrderBy(Function(p) p.facility_name).ToList()
        
        dsOp_Rooms.Rows.Clear()
        dsOp_Rooms.Rows.SetCount(facList.Count)

        Dim facility_id As Integer, facility_name As String
        For i As Integer = 0 To facList.Count - 1
            facility_id = facList(i).facility_id
            facility_name = facList(i).facility_name
            Dim dr = dsOp_Rooms.Rows(i)
            dr.SetCellValue("facility_name", facility_name)
            dr.SetCellValue("facility_id", facility_id)

            Dim opList = lst.Where(Function(p) p.facility_id = facility_id).ToList()
            dr.SetCellValue("rec_count", opList.Count)
            dr.GetChildRows("detail").SetCount(opList.Count)
            For j As Integer = 0 To opList.Count - 1
                Dim drr = dr.GetChildRows("detail")(j)
                drr.Tag = opList(j)
                drr.SetCellValue("pkey_app", opList(j).pkey_app)
                drr.SetCellValue("create_name", opList(j).create_name)
                drr.SetCellValue("emp_name", opList(j).emp_name)
                drr.SetCellValue("StartTime", Convert.ToDateTime(opList(j).StartDateTime).ToShortTimeString)
                drr.SetCellValue("EndTime", Convert.ToDateTime(opList(j).EndDateTime).ToShortTimeString)
            Next
        Next
        grdOp.Update()
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        Select Case e.PropertyName
            Case ""



        End Select
        appObj.RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Private EventList As List(Of appointment_event)
    Private EmpList As List(Of empp010)
    Private FacilityList As List(Of facility)
    Sub InitLoad()
        If appObj IsNot Nothing Then
            lblNewCustType.Text = appObj.NewCustType
            lblOnlineEditorName.Text = appObj.OnlineEditorName

            Select Case appObj.event_name
                Case "新客諮詢"
                    pnlNewCustType.Visible = True
                    Select Case appObj.NewCustType
                        Case "線上新客"
                            pnlOnlineEditorName.Visible = True
                        Case Else
                            pnlOnlineEditorName.Visible = False
                    End Select
                Case Else
                    pnlNewCustType.Visible = False
            End Select
        End If
        'InitControls()
        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If



    End Sub

    Private Sub dtpDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate.ValueChanged
        If dtpDate.Value Is Nothing Then
            Exit Sub
        End If
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        If cbxStartTime.SelectedIndex > -1 Then
            Dim strStartTime As String = cbxStartTime.Value
            Integer.TryParse(strStartTime.Split(":")(0), hour)
            Integer.TryParse(strStartTime.Split(":")(1), minute)
            'appObj.StartDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
            'appointmentObj.StartDateTime = appObj.StartDateTime
        End If

        If cbxEndTime.SelectedIndex > -1 Then
            Dim strEndTime As String = cbxEndTime.Value
            Integer.TryParse(strEndTime.Split(":")(0), hour)
            Integer.TryParse(strEndTime.Split(":")(1), minute)
            'appObj.EndDateTime = New DateTime(dte.Year, dte.Month, dte.Day, hour, minute, 0)
            'appointmentObj.EndDateTime = appObj.EndDateTime
        End If

        LoadOpRooms()
    End Sub

    Private Sub cbxEndTime_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxEndTime.SelectionChangeCommitted
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        If cbxStartTime.Value Is Nothing Then
            MessageBox.Show("開始時間必須選取", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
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
    End Sub



    Private Sub txtSubject_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrderNo.ValueChanged
        appointmentObj.Location = txtOrderNo.Text
    End Sub

    Private Sub txtDescription_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.ValueChanged
        'appointmentObj.Description = txtDescription.Text
        'appObj.Description = txtDescription.Text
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
            custInfo = vbCrLf & "姓名:" & lblCustName.Text
        End If

        Dim order_num As String = "", heal_detail_no As String = ""
        If ordHeader IsNot Nothing Then
            order_num = ordHeader.order_num
        End If
        If ordItem IsNot Nothing Then
            heal_detail_no = ordItem.heal_detail_no
        End If
        Dim eventDescr As String = ""
        If Not String.IsNullOrEmpty(txtEventDescr.Text) Then
            eventDescr = vbCrLf & "排程項目:" & txtEventDescr.Text
        End If
        appObj.Subject = String.Format("{0}[指定]", appObj.emp_name) _
        & vbCrLf & "事件:" & event_name & eventDescr _
        & IIf(Not String.IsNullOrEmpty(order_num), vbCrLf & "訂單編號: " & order_num, "") _
                                                       & IIf(Not String.IsNullOrEmpty(heal_detail_no), vbCrLf & "療程項目: " & heal_detail_no, "") & custInfo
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
                appObj.Subject = String.Format("{0}[指定]", appObj.emp_name) & vbCrLf & "事件:" & event_name & IIf(ordHeader IsNot Nothing, vbCrLf & "訂單編號: " & ordHeader.order_num, "") _
                                                       & IIf(ordItem IsNot Nothing, vbCrLf & "療程項目: " & ordItem.heal_detail_no, "") _
                                                       & String.Format(vbCrLf & "姓名:{0}" & vbCrLf & "聯絡電話: {1}" & vbCrLf & "生日: {2}", cst.cust_name, cst.phone_mobile, Factory.ConvertDateToTwnDate(cst.birthday))
            End If
        End If


    End Sub

    Private Sub btnCheckOpAvailable_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCheckOpAvailable.Click
        If cbxOpRoom.Value = 0 Then
            'MessageBox.Show("請先選擇設備", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim facility_id As Integer = cbxOpRoom.Value
        Dim facility_name As String = cbxOpRoom.Text

        Dim dte As Date = dtpDate.Value
        Dim startTime As String = cbxStartTime.Text
        Dim endTime As String = cbxEndTime.Text
        Dim startDateTime As DateTime = Convert.ToDateTime(String.Format("{0} {1}", dte.ToShortDateString, startTime))
        Dim endDateTime As DateTime = Convert.ToDateTime(String.Format("{0} {1}", dte.ToShortDateString, endTime))
        Dim pkey_app As Object = Nothing
        If currentFormMode = Factory.enuFormMode.Edit Then
            pkey_app = appObj.pkey
        End If
        Dim retVal As String = ScheduleFactory.CheckVacantRoom(pkey_app, facility_id, startDateTime, endDateTime)
        If String.IsNullOrEmpty(retVal) Then
            Factory.ShowBalloonTip(String.Format("目前手術室 [{0}] 此時段無人預約", facility_name))
        Else
            MessageBox.Show(retVal, "手術術已被佔用", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub cbxStartTime_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxStartTime.SelectionChangeCommitted
        Dim dte As DateTime = Convert.ToDateTime(dtpDate.Value)
        Dim hour As Integer, minute As Integer
        If cbxEndTime.Value Is Nothing Then
            Exit Sub
        End If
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

                appointmentObj.Subject = String.Format("{0}({1})", appObj.emp_name, appObj.cust_name)
                appObj.Subject = appointmentObj.Subject
            End If
        End If
        frm.Dispose()
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        EventList = ScheduleFactory.GetAppointmentEvents
        EmpList = BeautyBase.Emp.GetAllEmployees()
        FacilityList = ScheduleFactory.GetFacilities.OrderBy(Function(p) p.facility_name).ToList
        FacilityList.Insert(0, New facility With {.facility_name = "不需預約"})
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()
                                              InitLoad_BackToMain()
                                          End Sub))
        Else
            InitLoad_BackToMain()
        End If
    End Sub

    Sub InitLoad_BackToMain()
        cbxEventName.DataSource = EventList
        cbxEventName.DisplayMember = "event_name"
        cbxEventName.ValueMember = "event_name"

        cbxDoctors.DataSource = EmpList
        cbxDoctors.DisplayMember = "emp_name"
        cbxDoctors.ValueMember = "emp_id"

        cbxStartTime.DataSource = Factory.GetHoursList(15)
        cbxStartTime.DisplayMember = "descr"
        cbxStartTime.ValueMember = "code"
        cbxEndTime.DataSource = Factory.GetHoursList(15)
        cbxEndTime.DisplayMember = "descr"
        cbxEndTime.ValueMember = "code"

        cbxOpRoom.DataSource = FacilityList
        cbxOpRoom.DisplayMember = "facility_name"
        cbxOpRoom.ValueMember = "facility_id"

        'If currentFormMode = BeautyBase.Factory.enuFormMode.Edit Then
        '    appObj = appointmentObj.Tag
        'Else
        '    If appointmentObj.Tag IsNot Nothing Then
        '        appObj = appointmentObj.Tag
        '    Else
        '        appObj = New appointmentB
        '        appObj.pkey = appointmentObj.DataKey
        '        appObj.emp_id = appointmentObj.Owner.Key
        '        appObj.emp_name = appointmentObj.Owner.Name
        '        appObj.Subject = appointmentObj.Subject
        '        appObj.cust_name = appointmentObj.Subject
        '        If ordHeader IsNot Nothing Then
        '            appObj.order_num = ordHeader.order_num
        '        End If
        '        If ordItem IsNot Nothing Then
        '            appObj.orditem_pkey = ordItem.pkey
        '        End If
        '        appObj.Location = appointmentObj.Location
        '        appObj.Description = appointmentObj.Description
        '        Dim arr = appointmentObj.Subject.Split(vbCrLf)

        '        If currentCustomer IsNot Nothing Then
        '            appObj.cust_id = currentCustomer.cust_id
        '            appObj.cust_name = currentCustomer.cust_name
        '            appObj.is_new_cust = False
        '        Else
        '            appObj.is_new_cust = True
        '            If arr.Count > 1 Then
        '                For Each item In arr
        '                    If item.Contains("姓名") Then
        '                        appObj.cust_name = Trim(item.Split(":")(1) & "")
        '                        Exit For
        '                    End If
        '                Next
        '            Else
        '                appObj.cust_name = appointmentObj.Subject.Replace("姓名:", "")
        '            End If

        '            appObj.StartDateTime = appointmentObj.StartDateTime
        '            appObj.EndDateTime = appointmentObj.EndDateTime
        '        End If

        '        For Each item In arr
        '            If item.Contains("事件") Then
        '                appObj.event_name = Trim(item.Split(":")(1) & "")
        '                Exit For
        '            End If
        '        Next
        '    End If
        '    appObj.RecordState = BaseBeauty.enuRecordState.Inserted
        '    appObj.event_descr = event_descr & ""
        'End If

        cbxDoctors.Value = appObj.emp_id
        lblCustName.DataBindings.Add("text", appObj, "cust_name")
        If Not String.IsNullOrEmpty(appObj.cust_id) Then
            Dim cst = CustFactory.instance.GetCustomer(appObj.cust_id)
            lblCustName.Tag = cst
        End If

        txtOrderNo.DataBindings.Add("text", appObj, "order_num")
        txtDescription.DataBindings.Add("text", appObj, "description", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxEventName.DataBindings.Add("text", appObj, "event_name", True, DataSourceUpdateMode.OnPropertyChanged, "門診")
        txtEventDescr.DataBindings.Add("text", appObj, "event_descr", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtEventDescr.Text = appObj.event_descr

        cbxStartTime.Value = appObj.StartDateTime.Value.ToString("HH:mm")
        cbxEndTime.Value = appObj.EndDateTime.Value.ToString("HH:mm")

        If ordItem IsNot Nothing Then
            appObj.heal_detail_no = ordItem.heal_detail_no
            txtFullName.Text = ordItem.detail_full_name
            txtHeal_Detail_No.Text = ordItem.heal_detail_no
        End If

        cbxOpRoom.DataBindings.Add("value", appObj, "facility_id", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        dtpDate.DataBindings.Add("value", appObj, "StartDateTime", True, DataSourceUpdateMode.OnPropertyChanged)

        If cbxEventName.Text = "療程" Then
            pnlOrder.Visible = True
        Else
            pnlOrder.Visible = False
        End If

        If Not String.IsNullOrEmpty(appObj.practitioner_id) Then
            txtPractitionerId.Tag = appObj.practitioner_id
            txtPractitionerId.Text = appObj.practitioner_name
        End If

        Select Case appObj.event_name
            Case "新客諮詢", "舊客諮詢"
                lblConsultDescr.Text = "諮詢內容"
                txtEventDescr.ReadOnly = True
            Case Else
        End Select

        AddHandler CType(appObj, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
    End Sub

    Private Sub bwLoadOpRoom_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadOpRoom.DoWork
        Dim op_date As Date = e.Argument
        Dim lst = ScheduleFactory.GetOperateRoomReservation(op_date)
        Dim facList = ScheduleFactory.GetFacilities.OrderBy(Function(p) p.facility_name).ToList()
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("lst", lst)
        dic.Add("facList", facList)
        e.Result = dic
    End Sub

    Private Sub bwLoadOpRoom_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadOpRoom.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadOpRoom_BackToMain(e.Result)
                        End Sub)
        Else
            LoadOpRoom_BackToMain(e.Result)
        End If
    End Sub

    Sub LoadOpRoom_BackToMain(dic As Dictionary(Of String, Object))
        Dim lst As List(Of facility) = dic("lst")
        Dim facList As List(Of facility) = dic("facList")
        dsOp_Rooms.Rows.Clear()
        dsOp_Rooms.Rows.SetCount(facList.Count)

        Dim facility_id As Integer, facility_name As String
        For i As Integer = 0 To facList.Count - 1
            facility_id = facList(i).facility_id
            facility_name = facList(i).facility_name
            Dim dr = dsOp_Rooms.Rows(i)
            dr.SetCellValue("facility_name", facility_name)
            dr.SetCellValue("facility_id", facility_id)

            Dim opList = lst.Where(Function(p) p.facility_id = facility_id).ToList()
            dr.SetCellValue("rec_count", opList.Count)
            dr.GetChildRows("detail").SetCount(opList.Count)
            For j As Integer = 0 To opList.Count - 1
                Dim drr = dr.GetChildRows("detail")(j)
                drr.Tag = opList(j)
                drr.SetCellValue("pkey_app", opList(j).pkey_app)
                drr.SetCellValue("create_name", opList(j).create_name)
                drr.SetCellValue("emp_name", opList(j).emp_name)
                drr.SetCellValue("StartTime", Convert.ToDateTime(opList(j).StartDateTime).ToShortTimeString)
                drr.SetCellValue("EndTime", Convert.ToDateTime(opList(j).EndDateTime).ToShortTimeString)
            Next
        Next
        grdOp.Update()
        'pb.Hide()
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick_1(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                appObj.event_name = cbxEventName.Value
                appObj.event_descr = txtEventDescr.Text

                Dim eventName As String = appObj.event_name
                appointmentObj.Appearance.BackColor = GetEventColor(eventName)

                Dim emp_id As String = cbxDoctors.Value
                Dim emp_name As String = cbxDoctors.Text
                For Each item In currentCalendarInfo.Owners
                    If item.Key = emp_id Then
                        appointmentObj.Owner = item
                        appointmentObj.OwnerKey = item.Key
                    End If
                Next

                For Each item In appointmentObj.Subject.Split(vbCrLf)
                    If item.Contains("[指定]") Then
                        appointmentObj.Subject = appointmentObj.Subject.Replace(item, String.Format("{0}[指定]", emp_name))
                    End If
                Next
                
                appObj.emp_id = emp_id
                appObj.emp_name = emp_name

                If Not String.IsNullOrEmpty(txtPractitionerId.Tag) Then
                    appObj.practitioner_id = txtPractitionerId.Tag
                    appObj.practitioner_name = txtPractitionerId.Text
                Else
                    appObj.practitioner_id = Nothing
                    appObj.practitioner_name = Nothing
                End If
                Dim strStartDateTime As String = String.Format("{0} {1}", Convert.ToDateTime(dtpDate.Value).ToShortDateString, cbxStartTime.Value)
                Dim strEndDateTime As String = String.Format("{0} {1}", Convert.ToDateTime(dtpDate.Value).ToShortDateString, cbxEndTime.Value)
                appointmentObj.StartDateTime = Convert.ToDateTime(strStartDateTime)
                appointmentObj.EndDateTime = Convert.ToDateTime(strEndDateTime)
                appObj.StartDateTime = appointmentObj.StartDateTime
                appObj.EndDateTime = appointmentObj.EndDateTime

                If appObj.facility_id IsNot Nothing Then
                    Dim pkey_app As Object = Nothing
                    If currentFormMode = Factory.enuFormMode.Edit Then
                        Dim dte As Date = dtpDate.Value
                        Dim startTime As String = cbxStartTime.Text
                        Dim endTime As String = cbxEndTime.Text
                        Dim startDateTime As DateTime = Convert.ToDateTime(String.Format("{0} {1}", dte.ToShortDateString, startTime))
                        Dim endDateTime As DateTime = Convert.ToDateTime(String.Format("{0} {1}", dte.ToShortDateString, endTime))
                        pkey_app = appObj.pkey
                        Dim retVal = ScheduleFactory.CheckVacantRoom(pkey_app, appObj.facility_id, startDateTime, endDateTime)
                        If Not String.IsNullOrEmpty(retVal) Then
                            MessageBox.Show(retVal, "設備已被佔用", MessageBoxButtons.OK)
                            Exit Sub
                        End If
                    End If
                End If

                If appObj.event_name = "療程" AndAlso ordItem Is Nothing Then
                    Factory.ShowBalloonTip("[療程]事件必須指定療程項目")
                    Exit Sub
                End If

                If Not String.IsNullOrEmpty( appObj.practitioner_name ) Then
                    If Not appObj.Subject.Contains("美容師") Then
                        appObj.Subject &= vbCrLf &  "美容師:" & appObj.practitioner_name
                    End If
                End If

                appointmentObj.Subject = appObj.Subject

                Dim eventDescr As String = ""
                If Not String.IsNullOrEmpty(txtEventDescr.Text) Then
                    eventDescr = vbCrLf & "排程項目:" & txtEventDescr.Text
                End If

                If Not appointmentObj.Subject.Contains("事件") Then
                    appointmentObj.Subject = "事件:" & appObj.event_name & eventDescr & vbCrLf & appointmentObj.Subject
                    appObj.Subject = appointmentObj.Subject
                End If

                For Each item In appointmentObj.Subject.Split(vbCrLf)
                    If item.Contains("排程項目") Then
                        Dim newItem As String = vbCrLf & "排程項目:" & txtEventDescr.Text & ""
                        appointmentObj.Subject = appointmentObj.Subject.Replace(item, newItem)
                        Exit For
                    End If
                Next
                If Not appointmentObj.Subject.Contains("排程項目") Then
                    For Each item In appointmentObj.Subject.Split(vbCrLf)
                        If item.Contains("事件") Then
                            appointmentObj.Subject = appointmentObj.Subject.Replace(item, item & eventDescr)
                            Exit For
                        End If
                    Next
                End If

                If Not appointmentObj.Subject.Contains("說明") Then
                    appointmentObj.Subject = appointmentObj.Subject & vbCrLf & "說明:" & appObj.Description
                    appObj.Subject = appointmentObj.Subject
                Else
                    Dim idx As Integer = appointmentObj.Subject.IndexOf("說明:")
                    Dim replString As String = appointmentObj.Subject.Substring(idx)
                    appointmentObj.Subject = Replace(appointmentObj.Subject, replString, "說明:" & appObj.Description)
                    appObj.Subject = appointmentObj.Subject
                End If
                appointmentObj.Description = appObj.Description

                If currentFormMode = BeautyBase.Factory.enuFormMode.Create Then
                    currentFormMode = BeautyBase.Factory.enuFormMode.Insert
                    'appointmentObj.Location = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                    appObj.reg_id = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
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
                                                          & eventDescr _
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
                    If origApp.StartDateTime.Value.ToString("yyyy/MM/dd") <> appointmentObj.StartDateTime.ToString("yyyy/MM/dd") Then
                        appObj.reg_id = Factory.GetNextNum("REG", appointmentObj.StartDateTime)
                    End If
                    appObj.UpdateId = CurrentUser.instance.LoginInfo.emp_id
                    appObj.UpdateDate = DateTime.Now()

                    UpdateAppSubject(appObj.Subject, "美容師", appObj.practitioner_name)

                    Dim rs = BeautyBase.ScheduleFactory.UpdateAppointment(appObj)
                    If rs.IsSuccess Then
                        appointmentObj.Subject = appObj.Subject
                        currentFormMode = BeautyBase.Factory.enuFormMode.Update

                        BeautyBase.Factory.ShowBalloonTip("更新排程完成" _
                                                              & vbCrLf & String.Format("排程事件: {0}", appObj.event_name) _
                                                              & eventDescr _
                                                              & IIf(String.IsNullOrEmpty(appObj.order_num), "", vbCrLf & String.Format("訂單編號: {0}", appObj.order_num)) _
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

    Sub UpdateAppSubject(ByRef subject As String, keyName As String, keyValue As String)
        Dim arr = subject.Split(vbCrLf)
        If Not subject.Contains(keyName) Then
            If Not String.IsNullOrEmpty(keyValue) Then
                subject &= String.Format(vbCrLf & "{0}:{1}", keyName, keyValue)
            End If
        Else
            For Each item In arr
                If item.Contains(keyName) Then
                    If String.IsNullOrEmpty(keyValue) Then
                        subject = subject.Replace(item, "")
                    Else
                        Dim newValue As String = ""
                        newValue = String.Format(vbCrLf & "{0}:{1}", keyName, keyValue)
                        subject = subject.Replace(item, newValue)
                    End If
                End If
            Next
        End If

    End Sub

    Private Sub FrmAppointmentEditor_MinimumSizeChanged(sender As Object, e As EventArgs) Handles Me.MinimumSizeChanged

    End Sub

    Private Sub cbxDoctors_SelectionChanged(sender As Object, e As EventArgs) Handles cbxDoctors.SelectionChanged
        Dim emp As empp010 = cbxDoctors.SelectedItem.ListObject
        Dim positionList = emp.positionList
        Dim eventNames As String() = {"療程", "回診"}
        If positionList.Contains("醫生") _
            AndAlso eventNames.Contains(appObj.event_name) Then
            pnlPractitioner.Visible = True
            pnlPractitioner.BringToFront()
            pnlCustomer.BringToFront()
        Else
            pnlPractitioner.Visible = False
            txtPractitionerId.Text = String.Empty
            txtPractitionerId.Tag = Nothing
        End If
    End Sub

    Private Sub btnPractitionerId_Click(sender As Object, e As EventArgs) Handles btnPractitionerId.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        frm.positionList = (New String() {"美容師"}).ToList()
        frm.DisplayClearValueButton = True
        AddHandler frm.OnClearValue, Sub(s As Object)
                                         txtPractitionerId.Text = String.Empty
                                         txtPractitionerId.Tag = Nothing
                                     End Sub
        If frm.ShowDialog() = DialogResult.OK Then

            Dim practitionerObj = frm.returnRows(0)

            txtPractitionerId.Text = practitionerObj.emp_name
            txtPractitionerId.Tag = practitionerObj.emp_id

        End If
    End Sub
End Class