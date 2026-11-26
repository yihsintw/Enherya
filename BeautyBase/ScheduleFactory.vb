Imports BeautyBase.Factory
Imports BeautyDAL
Imports System.Text

Public Class ScheduleFactory
    Shared Function GetDoctors(ByVal pos_id As Integer) As List(Of v_Doctor)
        Dim retVal As List(Of v_Doctor)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.v_Doctors.Where(Function(p) pos_id = 0 OrElse p.position_id = pos_id).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetAppointments(ByVal dte As Date) As List(Of appointmentB)
        Dim retval As List(Of appointmentB)
        Dim cust_id As String = "", emp_id As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder

            sb.Append(" SELECT COALESCE(cust.cust_name, app.cust_name) AS cust_name ")
            sb.Append(" ,app.pkey,app.emp_id,Subject,StartDateTime,EndDateTime,Location,app.Description,AllDayEvent,ReminderEnabled,ReminderInterval,ReminderUnits,RecurrenceId,Recurrence,OriginalStartDateTime,DataKey,AllProperties,app.cust_id,reg_id,SignIn,CheckOut,CreateId,CreateDate,UpdateId,UpdateDate,SignInDateTime,CheckOutDateTime,order_num,orditem_pkey,remarks,is_new_cust,event_name,event_descr,op_room, facility_id ")
            sb.Append(" , app.practitioner_id, app.practitioner_name ")
            sb.Append(" , app.NewCustType, app.OnlineEditorName ")
            sb.Append(" , ISNULL(emp.emp_name,'') AS emp_name ")
            sb.Append(" , ISNULL(itm.heal_detail_no, '') heal_detail_no ")
            sb.Append(" , ISNULL(mst.item_name,'') + '/' + ISNULL(hitm.item_name,'') + '/' + ISNULL(dtl.detail_name ,'') AS detail_name ")
            sb.Append(" , ISNULL(emp1.emp_name,'') AS create_name ")
            sb.Append(" , cust.birthday AS cust_birthday ")
            sb.Append(" , cust.phone_mobile AS cust_phone_mobile ")
            sb.Append(" , cust.phone_work AS cust_phone_work ")
            sb.Append(" , cust.phone_home AS cust_phone_home ")
            sb.Append(" FROM appointments app ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = app.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = app.emp_id ")
            sb.Append(" LEFT JOIN empp010 emp1 ON emp1.emp_id = app.CreateID ")
            sb.Append(" LEFT JOIN ord010_items itm ON itm.pkey = app.orditem_pkey  ")
            sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
            sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = hitm.heal_no  ")
            sb.Append(String.Format(" WHERE CONVERT(date, app.StartDateTime) = '{0}' ", dte.ToShortDateString()))

            Dim da As New Data.SqlClient.SqlDataAdapter(sb.ToString(), db.Connection.ConnectionString)
            Dim dt As New DataTable
            da.Fill(dt)
            retval = New List(Of appointmentB)
            For Each item As DataRow In dt.Rows
                Dim obj As New appointmentB
                retval.Add(obj)
                For Each col As DataColumn In dt.Columns
                    Dim pi = obj.GetType().GetProperty(col.ColumnName)
                    If Not item.IsNull(col.ColumnName) Then
                        pi.SetValue(obj, item(col.ColumnName), Nothing)
                    End If
                Next
            Next
        End Using
        Return retval
    End Function

    Function DTtoLINQ(Of T1)(ByVal dt As DataTable) As List(Of T1)
        Dim retVal = New List(Of T1)
        For Each item As DataRow In dt.Rows
            Dim obj As T1 = Activator.CreateInstance(Of T1)()
            retVal.Add(obj)
            For Each col As DataColumn In dt.Columns
                Dim pi = obj.GetType().GetProperty(col.ColumnName)
                If Not item.IsNull(col.ColumnName) Then
                    pi.SetValue(obj, item(col.ColumnName), Nothing)
                End If
            Next
        Next
        Return retVal
    End Function

    Shared Function GetAppointments(Optional ByVal d As Integer = 60) As List(Of appointmentB)
        Dim retval As List(Of appointmentB)
        Dim cust_id As String = "", emp_id As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder

            sb.Append(" SELECT COALESCE(cust.cust_name, app.cust_name) AS cust_name ")
            sb.Append(" ,app.pkey,app.emp_id,Subject,StartDateTime,EndDateTime,Location,app.Description,AllDayEvent,ReminderEnabled,ReminderInterval,ReminderUnits,RecurrenceId,Recurrence,OriginalStartDateTime,DataKey,AllProperties,app.cust_id,reg_id,SignIn,CheckOut,CreateId,CreateDate,UpdateId,UpdateDate,SignInDateTime,CheckOutDateTime,order_num,orditem_pkey,remarks,is_new_cust,event_name,event_descr,op_room ")
            sb.Append(" , ISNULL(emp.emp_name,'') AS emp_name ")
            sb.Append(" , ISNULL(itm.heal_detail_no, '') heal_detail_no ")
            sb.Append(" , ISNULL(mst.item_name,'') + '/' + ISNULL(hitm.item_name,'') + '/' + ISNULL(dtl.detail_name ,'') AS detail_name ")
            sb.Append(" , ISNULL(emp1.emp_name,'') AS create_name ")
            sb.Append(" , cust.birthday AS cust_birthday ")
            sb.Append(" , cust.phone_mobile AS cust_phone_mobile ")
            sb.Append(" , cust.phone_work AS cust_phone_work ")
            sb.Append(" , cust.phone_home AS cust_phone_home ")
            sb.Append(" , app.facility_id ")
            sb.Append(" , app.practitioner_id, app.practitioner_name ")
            sb.Append(" , app.NewCustType, app.OnlineEditorName ")
            sb.Append(" FROM appointments app ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = app.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = app.emp_id ")
            sb.Append(" LEFT JOIN empp010 emp1 ON emp1.emp_id = app.CreateID ")
            sb.Append(" LEFT JOIN ord010_items itm ON itm.pkey = app.orditem_pkey  ")
            sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
            sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = hitm.heal_no  ")
            sb.Append(String.Format(" WHERE app.startDateTime > DATEADD(d,{0},GetDate()) ", -d))

            Dim da As New Data.SqlClient.SqlDataAdapter(sb.ToString(), db.Connection.ConnectionString)
            Dim dt As New DataTable
            da.Fill(dt)
            retval = New List(Of appointmentB)
            For Each item As DataRow In dt.Rows
                Dim obj As New appointmentB
                retval.Add(obj)
                For Each col As DataColumn In dt.Columns
                    Dim pi = obj.GetType().GetProperty(col.ColumnName)
                    If Not item.IsNull(col.ColumnName) Then
                        pi.SetValue(obj, item(col.ColumnName), Nothing)
                    End If
                Next
            Next
        End Using
        Return retval
    End Function

    Shared Function GetAppointments(ByVal emp_id As String) As List(Of appointmentB)
        Dim retval As List(Of appointmentB)
        Dim cust_id As String = ""
        'Dim orditem_pkey As Guid
        Using db As New BeautyDCDataContext(ConnStr)
            '取得三個月前之後的資料
            Dim sb As New StringBuilder

            sb.Append(" SELECT COALESCE(cust.cust_name, app.cust_name) AS cust_name ")
            sb.Append(" ,app.pkey,app.emp_id,Subject,StartDateTime,EndDateTime,Location,app.Description,AllDayEvent,ReminderEnabled,ReminderInterval,ReminderUnits,RecurrenceId,Recurrence,OriginalStartDateTime,DataKey,AllProperties,app.cust_id,reg_id,SignIn,CheckOut,CreateId,CreateDate,UpdateId,UpdateDate,SignInDateTime,CheckOutDateTime,order_num,orditem_pkey,remarks,is_new_cust,event_name,event_descr,op_room ")
            sb.Append(" , ISNULL(emp.emp_name,'') AS emp_name ")
            sb.Append(" , ISNULL(itm.heal_detail_no, '') heal_detail_no ")
            sb.Append(" , ISNULL(mst.item_name,'') + '/' + ISNULL(hitm.item_name,'') + '/' + ISNULL(dtl.detail_name ,'') AS detail_name ")
            sb.Append(" , ISNULL(emp1.emp_name,'') AS create_name ")
            sb.Append(" , cust.birthday AS cust_birthday ")
            sb.Append(" , cust.phone_mobile AS cust_phone_mobile ")
            sb.Append(" , cust.phone_work AS cust_phone_work ")
            sb.Append(" , cust.phone_home AS cust_phone_home ")
            sb.Append(" , app.facility_id ")
            sb.Append(" , app.practitioner_id, app.practitioner_name ")
            sb.Append(" , app.NewCustType, app.OnlineEditorName ")
            sb.Append(" FROM appointments app ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = app.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = app.emp_id ")
            sb.Append(" LEFT JOIN empp010 emp1 ON emp1.emp_id = app.CreateID ")
            sb.Append(" LEFT JOIN ord010_items itm ON itm.pkey = app.orditem_pkey  ")
            sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
            sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = hitm.heal_no  ")
            sb.Append(" WHERE app.startDateTime > DATEADD(m,-3,GetDate()) ")
            sb.Append(String.Format(" AND app.emp_id = '{0}'", emp_id))

            'retval = db.ExecuteQuery(Of appointmentB)(sb.ToString(), emp_id).ToList()

            Dim da As New Data.SqlClient.SqlDataAdapter(sb.ToString(), db.Connection.ConnectionString)
            Dim dt As New DataTable
            da.Fill(dt)
            retval = New List(Of appointmentB)
            For Each item As DataRow In dt.Rows
                Dim obj As New appointmentB
                retval.Add(obj)
                For Each col As DataColumn In dt.Columns
                    Dim pi = obj.GetType().GetProperty(col.ColumnName)
                    If Not item.IsNull(col.ColumnName) Then
                        pi.SetValue(obj, item(col.ColumnName), Nothing)
                    End If
                Next
            Next

        End Using
        Return retval
    End Function

    Public Shared Function GetAppointmentByCustName(custName As String, inqueryDate As Date) As appointmentB
        Dim retVal As appointmentB = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            sb.Append("SELECT a.*, e.emp_name ")
            sb.Append(" FROM appointments a")
            sb.Append(" LEFT JOIN empp010 e ON e.emp_id = a.emp_id")
            sb.Append(String.Format(" WHERE a.cust_name = '{0}' AND a.event_name = '新客諮詢' ", custName))
            sb.Append(String.Format(" AND convert(date, a.StartDateTime) >= '{0}' ", inqueryDate.ToString("yyyy/MM/dd")))
            Dim lst = SQLtoLinqCollection(Of appointmentB)(sb.ToString())
            If lst.Count > 0 Then
                retVal = lst(0)
            Else
                Dim cust = db.customers.FirstOrDefault(Function(f) f.cust_name = custName)
                If cust IsNot Nothing Then
                    Dim custId = cust.cust_id
                    sb.Clear()
                    sb.Append("SELECT a.*, e.emp_name ")
                    sb.Append(" FROM appointments a")
                    sb.Append(" LEFT JOIN empp010 e ON e.emp_id = a.emp_id")
                    sb.Append(String.Format(" WHERE a.cust_id = '{0}' AND a.event_name = '新客諮詢' ", custId))
                    sb.Append(String.Format(" AND convert(date, a.StartDateTime) >= '{0}' ", inqueryDate.ToString("yyyy/MM/dd")))

                    lst = SQLtoLinqCollection(Of appointmentB)(sb.ToString())
                    If lst.Count > 0 Then
                        retVal = lst(0)
                    End If
                End If

            End If
            'retVal = db.appointmentBs.FirstOrDefault(Function(f) f.cust_name = custName AndAlso f.event_name = "新客諮詢")
        End Using
        Return retVal
    End Function
    Shared Function GetAppointmentByPkey(ByVal pkey As Guid) As appointmentB
        Dim cust_id As String = "", emp_id As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            '取得三個月前之後的資料
            Dim retval = db.appointmentBs.Where(Function(p) p.pkey = pkey).ToList()
            If retval.Count = 0 Then
                Return Nothing
            Else
                Dim orditem_pkey As Guid
                For Each item In retval
                    If item.orditem_pkey IsNot Nothing Then
                        orditem_pkey = item.orditem_pkey
                    End If
                    cust_id = item.cust_id
                    emp_id = item.emp_id

                    Dim qryCust = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                    If qryCust IsNot Nothing Then
                        item.cust_name = qryCust.cust_name
                    End If

                    If cust_id = "HOLIDAY" Then
                        item.cust_name = "休假"
                    End If

                    Dim qryEmp = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                    If qryEmp IsNot Nothing Then
                        item.emp_name = qryEmp.emp_name
                    End If


                    If orditem_pkey <> Guid.Empty Then
                        Dim itemObj = OrderFactory.GetOrderItemByItemPkey(orditem_pkey)
                        If itemObj IsNot Nothing Then
                            item.heal_detail_no = itemObj.heal_detail_no
                            item.detail_name = itemObj.detail_full_name
                        End If
                    End If
                Next
                Return retval(0)
            End If

        End Using
    End Function

    Shared Function UpdateAppointmentRemark(ByVal app As appointmentB) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim appObj = db.appointmentBs.Where(Function(p) p.pkey = app.pkey).FirstOrDefault
                If appObj IsNot Nothing Then
                    appObj.remarks = app.remarks
                    db.SubmitChanges()
                End If
                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function UpdateAppointment(ByVal app As appointmentB) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Dim appObj = db.appointmentBs.Where(Function(p) p.pkey = app.pkey).FirstOrDefault
            Try
                If Not app.ReminderEnabled.HasValue Then
                    app.ReminderEnabled = False
                End If
                If Not app.AllDayEvent.HasValue Then
                    app.AllDayEvent = False
                End If
                If app.OriginalStartDateTime Is Nothing Then
                    app.OriginalStartDateTime = app.StartDateTime
                End If
                If app.SignIn Is Nothing Then
                    app.SignIn = False
                End If
                If app.CheckOut Is Nothing Then
                    app.CheckOut = False
                End If
                If appObj Is Nothing Then
                    db.appointmentBs.InsertOnSubmit(app)
                Else
                    With appObj
                        .emp_id = app.emp_id
                        .Location = app.Location
                        .Subject = app.Subject
                        .Description = app.Description
                        .StartDateTime = app.StartDateTime
                        .EndDateTime = app.EndDateTime
                        .cust_id = app.cust_id
                        .cust_name = app.cust_name
                        .emp_name = app.emp_name
                        .reg_id = app.reg_id
                        .UpdateId = app.UpdateId
                        .UpdateDate = app.UpdateDate
                        .SignIn = app.SignIn
                        .CheckOut = app.CheckOut
                        .CheckOutDateTime = app.CheckOutDateTime
                        .SignInDateTime = app.SignInDateTime
                        .event_name = app.event_name
                        .order_num = app.order_num
                        .event_descr = app.event_descr
                        If app.orditem_pkey.HasValue Then
                            .orditem_pkey = app.orditem_pkey
                        End If

                        .op_room = app.op_room
                        .facility_id = app.facility_id
                        .practitioner_id = app.practitioner_id
                        .practitioner_name = app.practitioner_name
                        .NewCustType = app.NewCustType
                        .OnlineEditorName = app.OnlineEditorName
                    End With
                End If

                If Not String.IsNullOrEmpty(app.order_num) AndAlso app.orditem_pkey <> Guid.Empty Then
                    Dim orditem_pkey As Guid = app.orditem_pkey
                    Dim itmObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                    If itmObj IsNot Nothing Then
                        itmObj.therapy_status = "TA"
                    End If
                End If

                db.SubmitChanges()
                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function UpdateTherapyLog(ByVal action As String, ByVal app As appointmentB) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim app_pkey As Guid = app.pkey
                Dim orditem_pkey As Guid = app.orditem_pkey
                Dim logType As String = ""
                Dim operate_date As Object = Nothing
                Dim order_num As String = ""
                Select Case action
                    Case "A"
                        operate_date = app.StartDateTime
                End Select
                
                If orditem_pkey <> Guid.Empty Then
                    Dim ordHeader As ord010
                    Dim orditem = OrderFactory.GetOrderItemByItemPkey(orditem_pkey)
                    If orditem IsNot Nothing Then
                        order_num = orditem.order_num
                        ordHeader = OrderFactory.GetOrderByOrderNum(order_num)
                        logType = orditem.log_type & ""
                        Select Case logType
                            Case "L"
                                If operate_date IsNot Nothing Then
                                    Dim qryHeader = db.therapy_lasers.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qryHeader Is Nothing Then
                                        Dim headerObj As New therapy_laser
                                        headerObj.pkey = orditem_pkey
                                        headerObj.create_date = svrDate
                                        headerObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                        'headerObj.therapy_class = orditem.sale_count
                                        headerObj.order_num = orditem.order_num
                                        headerObj.heal_detail_no = orditem.heal_detail_no
                                        headerObj.cust_name = ordHeader.cust_name
                                        headerObj.create_id = ordHeader.cust_id
                                        headerObj.classes = orditem.sale_count
                                        Treatment.instance.UpdateLaser(headerObj)
                                    End If
                                    Dim qry = db.therapy_laser_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_laser_item
                                        newObj.pkey = Guid.NewGuid
                                        newObj.laser_pkey = orditem_pkey
                                        newObj.create_date = operate_date
                                        newObj.create_id = app.CreateId
                                        newObj.app_pkey = app.pkey
                                        db.therapy_laser_items.InsertOnSubmit(newObj)
                                    Else
                                        qry.create_date = operate_date
                                        qry.create_id = app.CreateId
                                    End If
                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        ordItemObj.therapy_status = "TA"
                                    End If
                                Else
                                    Dim qry = db.therapy_laser_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        db.therapy_laser_items.DeleteOnSubmit(qry)
                                    End If

                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        If ordItemObj.is_closed Then
                                            ordItemObj.therapy_status = "TC"
                                        Else
                                            If db.therapy_laser_items.Where(Function(p) p.laser_pkey = orditem_pkey).ToList().Count > 0 Then
                                                ordItemObj.therapy_status = "TP"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If

                                    End If
                                End If
                                db.SubmitChanges()
                            Case "N"
                                If operate_date IsNot Nothing Then
                                    Dim qryHeader = db.therapy_niddles.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qryHeader Is Nothing Then
                                        Dim headerObj As New therapy_niddle
                                        headerObj.pkey = orditem_pkey
                                        headerObj.create_date = svrDate
                                        headerObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                        'headerObj.therapy_class = orditem.sale_count
                                        headerObj.order_num = orditem.order_num
                                        headerObj.heal_detail_no = orditem.heal_detail_no
                                        headerObj.cust_name = ordHeader.cust_name
                                        headerObj.create_id = ordHeader.cust_id
                                        headerObj.classes = orditem.sale_count
                                        Treatment.instance.UpdateNiddle(headerObj)
                                    End If
                                    Dim qry = db.therapy_niddle_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_niddle_item
                                        newObj.pkey = Guid.NewGuid
                                        newObj.niddle_pkey = orditem_pkey
                                        newObj.create_date = operate_date
                                        newObj.create_id = app.CreateId
                                        newObj.app_pkey = app.pkey
                                        db.therapy_niddle_items.InsertOnSubmit(newObj)
                                    Else
                                        qry.create_date = operate_date
                                        qry.create_id = app.CreateId
                                    End If
                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        ordItemObj.therapy_status = "TA"
                                    End If
                                Else
                                    Dim qry = db.therapy_niddle_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        db.therapy_niddle_items.DeleteOnSubmit(qry)
                                    End If

                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        If ordItemObj.is_closed Then
                                            ordItemObj.therapy_status = "TC"
                                        Else
                                            If db.therapy_niddle_items.Where(Function(p) p.niddle_pkey = orditem_pkey).ToList().Count > 0 Then
                                                ordItemObj.therapy_status = "TP"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If

                                    End If
                                End If
                                db.SubmitChanges()
                            Case "M"
                                If operate_date IsNot Nothing Then
                                    Dim qryHeader = db.therapy_micros.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qryHeader Is Nothing Then
                                        Dim headerObj As New therapy_micro
                                        headerObj.pkey = orditem_pkey
                                        headerObj.create_date = svrDate
                                        headerObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                        'headerObj.therapy_class = orditem.sale_count
                                        headerObj.order_num = orditem.order_num
                                        headerObj.heal_detail_no = orditem.heal_detail_no
                                        headerObj.cust_name = ordHeader.cust_name
                                        headerObj.create_id = ordHeader.cust_id
                                        headerObj.classes = orditem.sale_count
                                        Treatment.instance.UpdateMicroHeader(headerObj)
                                    End If


                                    Dim qry = db.therapy_micro_items.Where(Function(p) p.micro_pkey = orditem_pkey AndAlso p.app_pkey = app_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_micro_item
                                        newObj.pkey = Guid.NewGuid
                                        newObj.micro_pkey = orditem_pkey
                                        newObj.create_date = svrDate
                                        newObj.create_id = app.CreateId
                                        newObj.inject_date = operate_date
                                        newObj.app_pkey = app_pkey
                                        db.therapy_micro_items.InsertOnSubmit(newObj)
                                    Else
                                        qry.create_date = operate_date
                                        qry.create_id = app.CreateId
                                    End If
                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        ordItemObj.therapy_status = "TA"
                                    End If


                                    If orditem.ckey.HasValue Then
                                        Dim ckey As Guid = orditem.ckey
                                        Dim qryCitems = db.ord010_items.Where(Function(p) p.parent_ckey = ckey).ToList()
                                        For Each item In qryCitems
                                            Dim pkey_citems = item.pkey
                                            qryHeader = db.therapy_micros.Where(Function(p) p.pkey = pkey_citems).FirstOrDefault
                                            If qryHeader Is Nothing Then
                                                Dim headerObj As New therapy_micro
                                                headerObj.pkey = pkey_citems
                                                headerObj.create_date = svrDate
                                                headerObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                                headerObj.order_num = orditem.order_num
                                                headerObj.heal_detail_no = item.heal_detail_no
                                                headerObj.cust_name = ordHeader.cust_name
                                                headerObj.create_id = ordHeader.cust_id
                                                headerObj.classes = item.sale_count
                                                Treatment.instance.UpdateMicroHeader(headerObj)
                                            End If

                                            qry = db.therapy_micro_items.Where(Function(p) p.micro_pkey = pkey_citems AndAlso p.app_pkey = app_pkey).FirstOrDefault
                                            If qry Is Nothing Then
                                                Dim newObj = New therapy_micro_item
                                                newObj.pkey = Guid.NewGuid
                                                newObj.micro_pkey = pkey_citems
                                                newObj.create_date = svrDate
                                                newObj.create_id = app.CreateId
                                                newObj.inject_date = operate_date
                                                newObj.app_pkey = app_pkey
                                                db.therapy_micro_items.InsertOnSubmit(newObj)
                                            Else
                                                qry.create_date = operate_date
                                                qry.create_id = app.CreateId
                                            End If
                                            ordItemObj = db.ord010_items.Where(Function(p) p.pkey = pkey_citems).FirstOrDefault
                                            If ordItemObj IsNot Nothing Then
                                                ordItemObj.therapy_status = "TA"
                                            End If
                                        Next
                                    End If
                                Else
                                    Dim qry = db.therapy_micro_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        db.therapy_micro_items.DeleteOnSubmit(qry)
                                    End If

                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        If ordItemObj.is_closed Then
                                            ordItemObj.therapy_status = "TC"
                                        Else
                                            If db.therapy_micro_items.Where(Function(p) p.micro_pkey = orditem_pkey).ToList().Count > 0 Then
                                                ordItemObj.therapy_status = "TP"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If

                                    End If

                                    If orditem.ckey.HasValue Then
                                        Dim ckey As Guid = orditem.ckey
                                        Dim qryCItems = db.ord010_items.Where(Function(p) p.parent_ckey = ckey).ToList
                                        For Each item In qryCItems
                                            If item.is_closed Then
                                                item.therapy_status = "TC"
                                            Else
                                                If db.therapy_micro_items.Where(Function(p) p.micro_pkey = item.pkey).ToList().Count > 0 Then
                                                    item.therapy_status = "TP"
                                                Else
                                                    item.therapy_status = "TU"
                                                End If
                                            End If
                                        Next
                                    End If
                                End If
                                db.SubmitChanges()
                            Case "D", "O"
                                If operate_date IsNot Nothing Then
                                    Dim qry = db.therapy_disfats.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_disfat
                                        newObj.pkey = orditem_pkey
                                        newObj.operate_date = operate_date
                                        newObj.create_date = operate_date
                                        newObj.create_id = app.CreateId
                                        newObj.app_pkey = app.pkey
                                        db.therapy_disfats.InsertOnSubmit(newObj)
                                    Else
                                        qry.app_pkey = app.pkey
                                        qry.operate_date = operate_date
                                    End If
                                    Dim itemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If itemObj IsNot Nothing Then
                                        itemObj.therapy_status = "TA"
                                    End If
                                Else
                                    Dim qry = db.therapy_disfats.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        qry.app_pkey = Nothing

                                        Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                        If ordItemObj IsNot Nothing Then
                                            If ordItemObj.is_closed Then
                                                ordItemObj.therapy_status = "TC"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If
                                    End If
                                End If
                                db.SubmitChanges()
                        End Select

                    End If
                End If


                Dim is_confirmed As Boolean = app.SignIn
                Dim event_name As String = app.event_name
                Dim pkey_orditem As Guid = app.orditem_pkey
                Dim confirmed_date As Date
                If app.SignInDateTime.HasValue Then
                    confirmed_date = app.SignInDateTime
                End If

                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function UpdateTherapyStatus(ByVal app As appointmentB) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim orditem_pkey As Guid = app.orditem_pkey
                If orditem_pkey <> Guid.Empty Then
                    Dim orditem = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                    If orditem IsNot Nothing Then
                        If app.SignIn.HasValue AndAlso app.SignIn = True Then
                            orditem.therapy_status = "AC"
                        Else
                            orditem.therapy_status = "TA"
                        End If
                        db.SubmitChanges()
                    End If

                    If orditem.ckey.HasValue Then
                        Dim ckey = orditem.ckey
                        Dim itemList = db.ord010_items.Where(Function(p) p.parent_ckey = ckey).ToList
                        If itemList.Count > 0 Then
                            For Each item In itemList
                                If app.SignIn.HasValue AndAlso app.SignIn = True Then
                                    item.therapy_status = "AC"
                                Else
                                    item.therapy_status = "TA"
                                End If
                            Next
                            db.SubmitChanges()
                        End If
                    End If
                End If
                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function UpdateTherapyLog(ByVal app As appointmentB) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim app_pkey As Guid = app.pkey
                Dim orditem_pkey As Guid = app.orditem_pkey
                Dim logType As String = ""
                Dim operate_date As Object = Nothing
                Dim order_num As String = ""
                If app.SignIn.HasValue AndAlso app.SignIn = True Then
                    operate_date = app.StartDateTime
                End If
                If orditem_pkey <> Guid.Empty Then
                    Dim ordHeader As ord010
                    Dim orditem = OrderFactory.GetOrderItemByItemPkey(orditem_pkey)
                    If orditem IsNot Nothing Then
                        order_num = orditem.order_num
                        ordHeader = OrderFactory.GetOrderByOrderNum(order_num)
                        logType = orditem.log_type & ""
                        Select Case logType
                            Case "L"
                                If operate_date IsNot Nothing Then
                                    Dim qryHeader = db.therapy_lasers.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qryHeader Is Nothing Then
                                        Dim headerObj As New therapy_laser
                                        headerObj.pkey = orditem_pkey
                                        headerObj.create_date = svrDate
                                        headerObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                        'headerObj.therapy_class = orditem.sale_count
                                        headerObj.order_num = orditem.order_num
                                        headerObj.heal_detail_no = orditem.heal_detail_no
                                        headerObj.cust_name = ordHeader.cust_name
                                        headerObj.create_id = ordHeader.cust_id
                                        headerObj.classes = orditem.sale_count
                                        Treatment.instance.UpdateLaser(headerObj)
                                    End If
                                    Dim qry = db.therapy_laser_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_laser_item
                                        newObj.pkey = Guid.NewGuid
                                        newObj.laser_pkey = orditem_pkey
                                        newObj.create_date = operate_date
                                        newObj.create_id = app.CreateId
                                        newObj.app_pkey = app.pkey
                                        db.therapy_laser_items.InsertOnSubmit(newObj)
                                    Else
                                        qry.create_date = operate_date
                                        qry.create_id = app.CreateId
                                    End If
                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        ordItemObj.therapy_status = "AC"
                                    End If
                                Else
                                    Dim qry = db.therapy_laser_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        db.therapy_laser_items.DeleteOnSubmit(qry)
                                    End If

                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        If ordItemObj.is_closed Then
                                            ordItemObj.therapy_status = "TC"
                                        Else
                                            If db.therapy_laser_items.Where(Function(p) p.laser_pkey = orditem_pkey).ToList().Count > 0 Then
                                                ordItemObj.therapy_status = "TP"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If
                                        
                                    End If
                                End If
                                db.SubmitChanges()
                            Case "N"
                                If operate_date IsNot Nothing Then
                                    Dim qryHeader = db.therapy_niddles.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qryHeader Is Nothing Then
                                        Dim headerObj As New therapy_niddle
                                        headerObj.pkey = orditem_pkey
                                        headerObj.create_date = svrDate
                                        headerObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                        'headerObj.therapy_class = orditem.sale_count
                                        headerObj.order_num = orditem.order_num
                                        headerObj.heal_detail_no = orditem.heal_detail_no
                                        headerObj.cust_name = ordHeader.cust_name
                                        headerObj.create_id = ordHeader.cust_id
                                        headerObj.classes = orditem.sale_count
                                        Treatment.instance.UpdateNiddle(headerObj)
                                    End If
                                    Dim qry = db.therapy_niddle_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_niddle_item
                                        newObj.pkey = Guid.NewGuid
                                        newObj.niddle_pkey = orditem_pkey
                                        newObj.create_date = operate_date
                                        newObj.create_id = app.CreateId
                                        newObj.app_pkey = app.pkey
                                        db.therapy_niddle_items.InsertOnSubmit(newObj)
                                    Else
                                        qry.create_date = operate_date
                                        qry.create_id = app.CreateId
                                    End If
                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        ordItemObj.therapy_status = "AC"
                                    End If
                                Else
                                    Dim qry = db.therapy_niddle_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        db.therapy_niddle_items.DeleteOnSubmit(qry)
                                    End If

                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        If ordItemObj.is_closed Then
                                            ordItemObj.therapy_status = "TC"
                                        Else
                                            If db.therapy_niddle_items.Where(Function(p) p.niddle_pkey = orditem_pkey).ToList().Count > 0 Then
                                                ordItemObj.therapy_status = "TP"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If

                                    End If
                                End If
                                db.SubmitChanges()
                            Case "M"
                                If operate_date IsNot Nothing Then
                                    Dim qryHeader = db.therapy_micros.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qryHeader Is Nothing Then
                                        Dim headerObj As New therapy_micro
                                        headerObj.pkey = orditem_pkey
                                        headerObj.create_date = svrDate
                                        headerObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                        'headerObj.therapy_class = orditem.sale_count
                                        headerObj.order_num = orditem.order_num
                                        headerObj.heal_detail_no = orditem.heal_detail_no
                                        headerObj.cust_name = ordHeader.cust_name
                                        headerObj.create_id = ordHeader.cust_id
                                        headerObj.classes = orditem.sale_count
                                        Treatment.instance.UpdateMicroHeader(headerObj)
                                    End If
                                    Dim qry = db.therapy_micro_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_micro_item
                                        newObj.pkey = Guid.NewGuid
                                        newObj.micro_pkey = orditem_pkey
                                        newObj.create_date = svrDate
                                        newObj.create_id = app.CreateId
                                        newObj.inject_date = operate_date
                                        newObj.app_pkey = app.pkey
                                        db.therapy_micro_items.InsertOnSubmit(newObj)
                                    Else
                                        qry.create_date = operate_date
                                        qry.create_id = app.CreateId
                                    End If
                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        ordItemObj.therapy_status = "AC"
                                    End If
                                Else
                                    Dim qry = db.therapy_micro_items.Where(Function(p) p.app_pkey = app_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        db.therapy_micro_items.DeleteOnSubmit(qry)
                                    End If

                                    Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If ordItemObj IsNot Nothing Then
                                        If ordItemObj.is_closed Then
                                            ordItemObj.therapy_status = "TC"
                                        Else
                                            If db.therapy_micro_items.Where(Function(p) p.micro_pkey = orditem_pkey).ToList().Count > 0 Then
                                                ordItemObj.therapy_status = "TP"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If

                                    End If
                                End If
                                db.SubmitChanges()
                            Case "D", "O"
                                If operate_date IsNot Nothing Then
                                    Dim qry = db.therapy_disfats.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qry Is Nothing Then
                                        Dim newObj = New therapy_disfat
                                        newObj.pkey = orditem_pkey
                                        newObj.operate_date = operate_date
                                        newObj.create_date = operate_date
                                        newObj.create_id = app.CreateId
                                        newObj.app_pkey = app.pkey
                                        db.therapy_disfats.InsertOnSubmit(newObj)
                                    Else
                                        qry.app_pkey = app.pkey
                                        qry.operate_date = operate_date
                                    End If
                                    Dim itemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If itemObj IsNot Nothing Then
                                        itemObj.therapy_status = "AC"
                                    End If
                                Else
                                    Dim qry = db.therapy_disfats.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        qry.app_pkey = Nothing

                                        Dim ordItemObj = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                                        If ordItemObj IsNot Nothing Then
                                            If ordItemObj.is_closed Then
                                                ordItemObj.therapy_status = "TC"
                                            Else
                                                ordItemObj.therapy_status = "TU"
                                            End If
                                        End If
                                    End If
                                End If
                                db.SubmitChanges()
                        End Select

                    End If
                End If


                Dim is_confirmed As Boolean = app.SignIn
                Dim event_name As String = app.event_name
                Dim pkey_orditem As Guid = app.orditem_pkey
                Dim confirmed_date As Date
                If app.SignInDateTime.HasValue Then
                    confirmed_date = app.SignInDateTime
                End If

                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function DeleteAppoint(ByVal pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim app = db.appointmentBs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If app IsNot Nothing Then
                    db.appointmentBs.DeleteOnSubmit(app)

                    If Not String.IsNullOrEmpty(app.order_num) AndAlso app.orditem_pkey <> Guid.Empty Then
                        Dim orditem_pkey As Guid = app.orditem_pkey
                        Dim itmObj As ord010_item
                        itmObj = OrderFactory.GetOrderItemByItemPkey(orditem_pkey)
                        If itmObj IsNot Nothing Then
                            Dim intCount As Integer = 0
                            Select Case itmObj.log_type
                                Case "L"
                                    intCount = db.therapy_laser_items.Where(Function(p) p.laser_pkey = orditem_pkey).ToList.Count
                                Case "N"
                                    intCount = db.therapy_niddle_items.Where(Function(p) p.niddle_pkey = orditem_pkey).ToList.Count
                                Case "M"
                                    intCount = db.therapy_micro_items.Where(Function(p) p.micro_pkey = orditem_pkey).ToList.Count
                                Case "D", "O"
                                    intCount = db.therapy_disfats.Where(Function(p) p.pkey = orditem_pkey).ToList.Count
                            End Select
                            If intCount > 0 Then
                                itmObj.therapy_status = "TP"
                            Else
                                itmObj.therapy_status = "TU"
                            End If
                        End If
                    End If
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Shared Function SearchAppointments(ByVal event_name As String, ByVal dte As Object, ByVal dte2 As Object, ByVal empType As Integer, emp_id As String, ByVal emp_name As String, ByVal cust_name As String, ByVal checkoutDate As Object, Optional ByVal SignInStatus As Integer = -1, Optional order_num As String = "") As List(Of appointmentB)
        Dim retVal As List(Of appointmentB)
        'Dim bolCheckOutStatus As Boolean = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            'If checkoutStatus > -1 Then
            '    bolCheckOutStatus = IIf(checkoutStatus = 1, True, False)
            'End If
            If String.IsNullOrEmpty(cust_name) Then
                cust_name = ""
            End If

            Dim sb As New StringBuilder
            sb.Append(" DECLARE @event_name varchar(20), @dte date, @dte2 date, @checkoutstatus int, @empType int, @SignInStatus int ")
            sb.Append(String.Format(" SET @event_name = '{0}';SET @emptype = '{1}' ", event_name, empType))
            If dte IsNot Nothing Then
                sb.Append(String.Format(" SET @dte = '{0}' ", Convert.ToDateTime(dte).ToString("yyyy/MM/dd")))
            End If
            If dte2 IsNot Nothing Then
                sb.Append(String.Format(" SET @dte2 = '{0}' ", Convert.ToDateTime(dte2).ToString("yyyy/MM/dd")))
            End If
            'sb.Append(String.Format(" SET @checkoutstatus ='{0}' ", checkoutStatus))
            sb.Append(String.Format(" SET @SignInStatus = '{0}'", SignInStatus))

            sb.Append(" SELECT app.pkey,app.emp_id,Subject,StartDateTime,EndDateTime,Location,app.Description,AllDayEvent,ReminderEnabled,ReminderInterval,ReminderUnits,RecurrenceId,Recurrence,OriginalStartDateTime,DataKey,AllProperties,app.cust_id,reg_id,SignIn,CheckOut,app.CreateId,app.CreateDate,app.UpdateId,app.UpdateDate,SignInDateTime,CheckOutDateTime,app.order_num,app.orditem_pkey,is_new_cust,remarks,app.event_name,app.event_descr,op_room ")
            sb.Append(" , COALESCE(cust.cust_name,app.cust_name) AS cust_name ")
            sb.Append(" , emp.emp_name ")
            sb.Append(" , itm.heal_detail_no  ")
            sb.Append(" , CASE WHEN  itm.ckey IS NOT NULL THEN itm.combined_name  ")
            sb.Append(" ELSE ISNULL(mst.item_name,'') + '/' + ISNULL(hitm.item_name,'') + '/' + ISNULL(dtl.detail_name,'') END AS detail_name ")
            sb.Append(" , ord.payable_amount as sale_price ")

            sb.Append(" , ISNULL(( ")
            sb.Append(" Select Count(*) FROM ord010 ord1 ")
            sb.Append(" WHERE ord1.create_id = app.emp_id ")
            sb.Append(" AND ord1.cust_id = app.cust_id ")
            sb.Append(" And ord1.create_date >= StartDateTime ")
            sb.Append(" ),0) As order_status_count ")

            sb.Append(" , ISNULL(( ")
            sb.Append(" Select Count(*) FROM customer_consult cc ")
            sb.Append(" WHERE cc.cust_id = app.cust_id ")
            sb.Append(" And cc.create_date >= StartDateTime ")
            sb.Append(" ),0) As consult_status_count ")
            sb.Append(" , app.facility_id ")
            sb.Append(" , app.practitioner_id, app.practitioner_name ")
            sb.Append(" , app.NewCustType, app.OnlineEditorName ")
            sb.Append(" FROM appointments app ")
            sb.Append(" LEFT JOIN ord010 ord On ord.order_num = app.order_num ")
            sb.Append(" LEFT JOIN customer cust On cust.cust_id = app.cust_id  ")
            sb.Append(" LEFT JOIN empp010 emp On emp.emp_id = app.emp_id ")
            sb.Append(" LEFT JOIN ord010_items itm On itm.pkey = app.orditem_pkey  ")
            sb.Append(" LEFT JOIN heal_detail dtl On dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_item hitm On hitm.heal_item_no = dtl.heal_item_no  ")
            sb.Append(" LEFT JOIN heal_master mst On mst.heal_no = hitm.heal_no  ")
            sb.Append(" WHERE 1=1 ")
            If Not String.IsNullOrEmpty(order_num) Then
                sb.Append(" And ord.order_num Like '%" & order_num & "%'")
            Else
                If Not String.IsNullOrEmpty(event_name) AndAlso event_name <> "全部" Then
                    sb.Append(" AND app.event_name = @event_name ")
                End If
                cust_name = (cust_name & "").ToUpper()
                If Not String.IsNullOrEmpty(cust_name) Then
                    sb.Append(" AND ISNULL(cust.cust_name,'') like '%" & cust_name & "%' ")
                ElseIf Not String.IsNullOrEmpty(checkoutDate) Then
                    sb.Append(" AND CONVERT(date, checkoutDateTime) = '" & Convert.ToDateTime(checkoutDate).ToString("yyyy/MM/dd") & "' ")
                Else
                    If dte IsNot Nothing AndAlso dte2 IsNot Nothing Then
                        sb.Append(" AND @dte <= CONVERT(date,app.StartDateTime) AND @dte2 >= CONVERT(date, app.StartDateTime) ")
                    ElseIf dte IsNot Nothing AndAlso dte2 Is Nothing Then
                        sb.Append(" AND @dte <= CONVERT(date,app.StartDateTime)  ")
                    ElseIf dte Is Nothing AndAlso dte2 IsNot Nothing Then
                        sb.Append(" AND @dte2 >= CONVERT(date, app.StartDateTime) ")
                    End If
                    If empType > 0 Then
                        sb.Append(" AND EXISTS(SELECT * FROM sec_EmpInPosition WHERE emp_id = app.emp_id AND position_id = @empType) ")
                    End If
                    If SignInStatus > -1 Then
                        sb.Append(" AND ISNULL(app.SignIn,0) = @SignInStatus ")
                    End If
                    sb.Append(" AND ISNULL(app.cust_id,'') <> 'HOLIDAY' ")

                    emp_name = (emp_name & "").ToUpper()
                    emp_id = (emp_id & "").ToUpper()
                    If Not String.IsNullOrEmpty(emp_id) Then
                        sb.Append(String.Format(" AND ISNULL(emp.emp_id,'') = '{0}' ", emp_id))
                    Else
                        If Not String.IsNullOrEmpty(emp_name) Then
                            sb.Append(" AND ISNULL(emp.emp_name,'') like '%" & emp_name & "%' ")
                        End If
                    End If
                End If
            End If
            retVal = SQLtoLinqCollection(Of appointmentB)(sb.ToString())
        End Using
        Return retVal.OrderBy(Function(p) p.StartDateTime).ToList()
    End Function

    Shared Function SearchAppointmentsWithDates(ByVal event_name As String _
                                       , ByVal emp_name As String _
                                       , ByVal cust_name As String _
                                       , ByVal Status As String _
                                       , ByVal order_num As String _
                                       , ByVal dte As String _
                                       , ByVal dte2 As String _
                                       , ByVal checkOut As String _
                                       ) As List(Of appointmentB)
        Dim retVal As List(Of appointmentB)
        Dim bolCheckOutStatus As Boolean = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT app.*, COALESCE(cust.cust_name,app.cust_name) AS cust_name, emp.emp_name ")
            sb.Append(" FROM appointments app ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = app.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = app.emp_id ")
            sb.Append(" WHERE 1=1 ")
            order_num = order_num & ""
            If Not String.IsNullOrEmpty(order_num) Then
                sb.Append(String.Format(" AND app.order_num like '%{0}%' ", order_num))
            ElseIf Not String.IsNullOrEmpty(cust_name) Then
                sb.Append(String.Format(" AND cust.cust_name like '%{0}%' ", cust_name))
            Else
                If Not String.IsNullOrEmpty(event_name) Then
                    sb.Append(String.Format(" AND app.event_name = '{0}' ", event_name))
                End If
                If Not String.IsNullOrEmpty(emp_name) Then
                    sb.Append(String.Format(" AND EXISTS(SELECT * FROM empp010 WHERE emp_id = app.emp_id AND CONVERT(varchar,emp_name) like '%{0}%' ) ", emp_name))
                End If

                Select Case Status
                    Case "C"
                        sb.Append(" AND ISNULL(app.SignIn,0) = 1  ")
                    Case "U"
                        sb.Append(" AND ISNULL(app.SignIn,0) = 0  ")
                End Select
                If Not String.IsNullOrEmpty(dte) AndAlso Not String.IsNullOrEmpty(dte2) Then
                    sb.Append(String.Format(" AND CONVERT(date, app.StartDateTime) BETWEEN '{0}' AND '{1}' ", dte, dte2))
                ElseIf Not String.IsNullOrEmpty(dte) AndAlso String.IsNullOrEmpty(dte2) Then
                    sb.Append(String.Format(" AND '{0}' <= CONVERT(date, app.StartDateTime)  ", dte))
                ElseIf String.IsNullOrEmpty(dte) AndAlso Not String.IsNullOrEmpty(dte2) Then
                    sb.Append(String.Format(" AND '{0}' >= CONVERT(date, app.StartDateTime)  ", dte2))
                End If
                Select Case checkOut
                    Case "Y"
                        sb.Append(" AND ISNULL(app.checkOut,0) = 1 ")
                    Case "N"
                        sb.Append(" AND ISNULL(app.checkOut,0) = 0 ")
                End Select
            End If


            retVal = SQLtoLinqCollection(Of appointmentB)(sb.ToString())

            Dim cust_id As String
            For Each item In retVal
                cust_id = item.cust_id
                If item.orditem_pkey IsNot Nothing Then
                    Dim ordItem = OrderFactory.GetOrderItemByItemPkey(item.orditem_pkey)
                    If ordItem IsNot Nothing Then
                        item.heal_detail_no = ordItem.heal_detail_no
                        item.detail_name = String.Format("{0}/{1}/{2}", ordItem.master_name, ordItem.item_name, ordItem.detail_name)
                    End If
                End If
            Next
            'emp_name = (emp_name & "").ToUpper()
            'cust_name = (cust_name & "").ToUpper()
            'retVal = lst.Where(Function(p) (String.IsNullOrEmpty(emp_name) OrElse (p.emp_name & "").ToUpper().Contains(emp_name)) _
            '                       ).ToList()

        End Using
        Return retVal.OrderBy(Function(p) p.StartDateTime).ToList()
    End Function

    Shared Function GetBBS(Optional ByVal startDate As Date = Nothing, Optional ByVal endDate As Date = Nothing) As List(Of appointment_bb)
        Dim retVal As List(Of appointment_bb)
        Using db As New BeautyDCDataContext(ConnStr)
            'retVal = db.appointment_bbs.Where(Function(p) _
            '                                      (startDate <> Nothing AndAlso endDate <> Nothing _
            '                                      AndAlso p.create_date >= startDate AndAlso p.create_date < endDate.AddDays(1)) _
            '                                      OrElse (startDate = Nothing AndAlso p.create_date < endDate.AddDays(1)) _
            '                                      OrElse (endDate = Nothing AndAlso p.create_date >= startDate) _
            '                                      ).OrderByDescending(Function(p) p.create_date).ToList()

            retVal = db.appointment_bbs.OrderByDescending(Function(p) p.create_date).ToList()
            Dim strCreateID As String
            For Each item In retVal
                strCreateID = item.create_id
                If Not String.IsNullOrEmpty(strCreateID) Then
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = strCreateID).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetBBS(ByVal pkey_app As Guid, Optional ByVal startDate As Date = Nothing, Optional ByVal endDate As Date = Nothing) As List(Of appointment_bb)
        Dim retVal As List(Of appointment_bb)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.appointment_bbs.Where(Function(p) p.pkey_app = pkey_app _
                                                  AndAlso (startDate <> Nothing AndAlso endDate <> Nothing _
                                                  AndAlso p.create_date >= startDate AndAlso p.create_date < endDate.AddDays(1)) _
                                                  OrElse (startDate = Nothing AndAlso p.create_date < endDate.AddDays(1)) _
                                                  OrElse (endDate = Nothing AndAlso p.create_date >= startDate) _
                                                  ).OrderByDescending(Function(p) p.create_date).ToList()

            Dim strCreateID As String
            For Each item In retVal
                strCreateID = item.create_id
                If Not String.IsNullOrEmpty(strCreateID) Then
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = strCreateID).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
            Next
        End Using
        Return retVal
    End Function

    Shared Function ShowBBS(ByVal pkey_app As Guid, ByVal dte As Date) As List(Of appointment_bb)
        Dim retVal As List(Of appointment_bb)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.appointment_bbs.Where(Function(p) p.pkey_app = pkey_app _
                                                  AndAlso ( _
                                                  (p.start_date.HasValue AndAlso p.end_date.HasValue AndAlso dte >= p.start_date AndAlso dte <= p.end_date) _
                                                  OrElse (Not p.start_date.HasValue AndAlso Not p.end_date.HasValue) _
                                                  OrElse (p.start_date.HasValue AndAlso dte >= p.start_date) _
                                                  OrElse (p.end_date.HasValue AndAlso dte <= p.end_date) _
                                                  ) _
                                                  ).OrderByDescending(Function(p) p.create_date).ToList()

            Dim strCreateID As String
            For Each item In retVal
                strCreateID = item.create_id
                If Not String.IsNullOrEmpty(strCreateID) Then
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = strCreateID).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
            Next
        End Using
        Return retVal
    End Function

    Shared Function ShowBBS(ByVal dte As Date) As List(Of appointment_bb)
        Dim retVal As List(Of appointment_bb)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.appointment_bbs.Where(Function(p) ( _
                                                  (p.start_date.HasValue AndAlso p.end_date.HasValue AndAlso dte >= p.start_date AndAlso dte <= p.end_date) _
                                                  OrElse (Not p.start_date.HasValue AndAlso Not p.end_date.HasValue) _
                                                  OrElse (p.start_date.HasValue AndAlso dte >= p.start_date) _
                                                  OrElse (p.end_date.HasValue AndAlso dte <= p.end_date) _
                                                  ) _
                                                  ).OrderByDescending(Function(p) p.create_date).ToList()

            Dim strCreateID As String
            For Each item In retVal
                strCreateID = item.create_id
                If Not String.IsNullOrEmpty(strCreateID) Then
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = strCreateID).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
            Next
        End Using
        Return retVal
    End Function

    Shared Function UpdateBbs(ByVal sender As appointment_bb,optional cnStr As string="") As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim locConnStr As String = ""
            locConnStr = ConnStr 
            If Not String.IsNullOrEmpty(cnStr)
                locConnStr = cnStr 
            End If

            Using db As New BeautyDCDataContext(locConnStr)
                Select Case sender.record_state
                    Case enuRecordState.Inserted
                        db.appointment_bbs.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case enuRecordState.Modified
                        Dim pkey As Guid = sender.pkey
                        Dim qry = db.appointment_bbs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            qry.comment = sender.comment
                            qry.create_date = sender.create_date
                            qry.create_id = sender.create_id
                            qry.SentFrom = sender.SentFrom
                            qry.SentToTaipei = sender.SentToTaipei
                            qry.SentToKaohsiung = sender.SentToKaohsiung
                            qry.SentToTainan = sender.SentToTainan

                            db.SubmitChanges()
                        End If
                    Case enuRecordState.Deleted
                        Dim pkey As Guid = sender.pkey
                        Dim qry = db.appointment_bbs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.appointment_bbs.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                End Select
            End Using

            
            rs.IsSuccess = True
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try
        Return rs
    End Function

    Public Shared Function GetAppointmentNewCustEventTypes() As List(Of AppointmentNewCustEventType)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.AppointmentNewCustEventTypes.OrderBy(Function(p) p.EventType).ToList()
        End Using
    End Function

    Public Shared Function GetAppointmentOnlineEditors() As List(Of AppointmentOnlineEditor)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.AppointmentOnlineEditors.OrderBy(Function(p) p.EditorName).ToList()
        End Using
    End Function

    Public Shared Function GetAppointmentEvents() As List(Of appointment_event)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.appointment_events.OrderBy(Function(p) p.item_num).ToList()
        End Using
    End Function

    Public Shared Function GetOperateRoomReservation(ByVal dte As Date) As List(Of facility)
        dte = CType(CType(dte, Date).ToShortDateString, Date)
        Dim retVal As New List(Of facility)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sql As String = "SELECT * FROM appointments WHERE facility_id IS NOT NULL AND convert(date,StartDateTime) = {0}"
            Dim qry = db.ExecuteQuery(Of appointmentB)(sql, dte).ToList()

            Dim op As facility
            Dim create_id As String
            Dim emp_id As String
            For Each item In qry.OrderBy(Function(p) p.StartDateTime).ToList()
                create_id = item.CreateId
                emp_id = item.emp_id
                op = New facility

                op.pkey_app = item.pkey
                op.facility_id = item.facility_id
                Dim facObj = db.facilities.Where(Function(p) p.facility_id = op.facility_id).FirstOrDefault
                If facObj IsNot Nothing Then
                    op.facility_name = facObj.facility_name
                End If
                op.StartDateTime = item.StartDateTime
                op.EndDateTime = item.EndDateTime
                op.create_id = create_id
                op.emp_id = emp_id

                If Not String.IsNullOrEmpty(create_id) Then
                    Dim empObj = db.empp010s.Where(Function(p) p.emp_id = create_id).FirstOrDefault()
                    If empObj IsNot Nothing Then
                        op.create_name = empObj.emp_name
                    End If
                End If

                If Not String.IsNullOrEmpty(emp_id) Then
                    Dim empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault()
                    If empObj IsNot Nothing Then
                        op.emp_name = empObj.emp_name
                    End If
                End If
                retVal.Add(op)
            Next
        End Using
        Return retVal
    End Function

    Shared Function CheckVacantRoom(ByVal pkey_app As Object, ByVal facility_id As Integer, ByVal startDateTime As String, ByVal endDateTime As String) As String
        Dim retVal As String = ""
        Dim create_id As String = "", create_name As String = ""
        Dim facility_name As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim facObj = db.facilities.Where(Function(p) p.facility_id = facility_id).FirstOrDefault
            If facObj IsNot Nothing Then
                facility_name = facObj.facility_name
            End If
            Dim lst = db.sp_CheckVacantOperateRoom(pkey_app, facility_id, startDateTime, endDateTime).ToList()
            If lst.Count > 0 Then
                Dim emp_name As String = ""
                Dim emp_id As String = ""
                For Each item In lst
                    emp_id = item.emp_id
                    create_id = item.CreateId

                    If Not String.IsNullOrEmpty(emp_id) Then
                        Dim empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault()
                        If empObj IsNot Nothing Then
                            emp_name = empObj.emp_name
                        End If
                    End If

                    If Not String.IsNullOrEmpty(create_id) Then
                        Dim empObj = db.empp010s.Where(Function(p) p.emp_id = create_id).FirstOrDefault()
                        If empObj IsNot Nothing Then
                            create_name = empObj.emp_name
                        End If
                    End If

                    If String.IsNullOrEmpty(retVal) Then
                        retVal = String.Format("設備[{0}] 時段 {1}~{2} 已被 {3} 預約", facility_name, Convert.ToDateTime(item.StartDateTime).ToString("hh:mm tt"), Convert.ToDateTime(item.EndDateTime).ToString("hh:mm tt"), create_name)
                    Else
                        retVal &= vbCrLf & String.Format("設備[{0}] 時段 {1}~{2} 已被 {3} 預約", facility_name, Convert.ToDateTime(item.StartDateTime).ToString("hh:mm tt"), Convert.ToDateTime(item.EndDateTime).ToString("hh:mm tt"), create_name)
                    End If
                Next
            End If
        End Using
        Return retVal
    End Function

    Shared Function GetEventColors() As List(Of sys_color)
        Dim retval As List(Of sys_color)
        Using db As New BeautyDCDataContext(ConnStr)
            retval = db.sys_colors.Where(Function(p) p.function_name = "event_name").ToList()
            For Each item In retval
                item.event_color = System.Drawing.Color.FromArgb(item.A, item.R, item.G, item.B)
            Next
        End Using
        Return retval
    End Function

    Shared Function UpdateEventColors(ByVal lst As List(Of sys_color)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Dim qry = db.sys_colors.Where(Function(p) p.function_name = item.function_name AndAlso p.item_name = item.item_name).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.A = item.A
                        qry.R = item.R
                        qry.G = item.G
                        qry.B = item.B
                    Else
                        Dim newObj = New sys_color
                        newObj.function_name = item.function_name
                        newObj.item_name = item.item_name
                        newObj.A = item.A
                        newObj.R = item.R
                        newObj.G = item.G
                        newObj.B = item.B
                        db.sys_colors.InsertOnSubmit(newObj)
                    End If
                Next
                db.SubmitChanges()
                rs.IsSuccess = True
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function GetFacilities() As List(Of facility)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.facilities.ToList()
        End Using
    End Function


    Shared Function UpdateFacilities(ByVal lst As List(Of facility)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try

            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.facilities.Where(Function(p) p.facility_id = item.facility_id).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.facilities.DeleteOnSubmit(qry)
                                db.SubmitChanges()
                            End If
                        Case Else
                            Dim qry = db.facilities.Where(Function(p) p.facility_id = item.facility_id).FirstOrDefault
                            If qry IsNot Nothing Then
                                qry.facility_name = item.facility_name
                                qry.description = item.description
                            Else
                                db.facilities.InsertOnSubmit(item)
                            End If
                            db.SubmitChanges()
                    End Select
                Next
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function IsEmployeeInHoliday(ByVal emp_id As String, ByVal startDateTime As DateTime, ByVal endDateTime As DateTime) As Boolean
        Dim retVal As Boolean = False
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" DECLARE @emp_id varchar(30), @startTime datetime, @endTime datetime ")
            sb.Append(" SET @emp_id = {0} ")
            sb.Append(" SET @startTime = {1} ")
            sb.Append(" SET @endTime = {2} ")
            sb.Append(" SELECT * FROM appointments ")
            sb.Append(" WHERE cust_id = 'HOLIDAY' ")
            sb.Append(" AND emp_id = @emp_id ")
            sb.Append(" AND ((@starttime >= StartDateTime AND @startTime < EndDateTime) ")
            sb.Append(" OR (@endTime > StartDateTime AND @endTime <= EndDateTime)  ")
            sb.Append(" OR (@startTime <= StartDateTime AND @endTime >= EndDateTime)) ")

            Dim qry = db.ExecuteQuery(Of appointmentB)(sb.ToString(), emp_id, startDateTime, endDateTime).ToList()
            If qry.Count > 0 Then
                retVal = True
            Else
                retVal = False
            End If
        End Using

        Return retVal
    End Function

    Shared Function UpdateCheckStatus(ByVal app As appointmentB) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim sb As New StringBuilder
                sb.Append(" UPDATE appointments ")
                sb.Append(" SET CheckOut ={1} ")
                If app.CheckOutDateTime.HasValue Then
                    sb.Append(" , CheckOutDateTime = {2} ")

                Else
                    sb.Append(" , CheckOutDateTime = null")
                End If
                sb.Append(" WHERE pkey= {0} ")

                If app.CheckOutDateTime.HasValue Then
                    db.ExecuteCommand(sb.ToString(), app.pkey, app.CheckOut, app.CheckOutDateTime.Value)
                Else
                    db.ExecuteCommand(sb.ToString(), app.pkey, app.CheckOut)
                End If

            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function GetFutureAppointment(custId As String, eventName As String) As appointmentB
        Dim retVal As appointmentB = Nothing
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.appointmentBs.Where(Function(p) p.event_name = eventName AndAlso p.cust_id = custId AndAlso p.StartDateTime >= svrDate).OrderBy(Function(p) p.StartDateTime).FirstOrDefault
        End Using
        Return retVal
    End Function

    Public Shared Function GetOnlineEditors() As List(Of AppointmentOnlineEditor)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.AppointmentOnlineEditors.ToList()
        End Using
    End Function

    Public Shared Function UpdateOnlineEditors(ByRef lst As List(Of AppointmentOnlineEditor)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.record_state
                        Case enuRecordState.Inserted
                            db.AppointmentOnlineEditors.InsertOnSubmit(item)
                        Case enuRecordState.Deleted
                            Dim qry = db.AppointmentOnlineEditors.FirstOrDefault(Function(p) p.Pkey = item.Pkey)
                            If qry IsNot Nothing Then
                                db.AppointmentOnlineEditors.DeleteOnSubmit(qry)
                            End If
                        Case enuRecordState.Modified
                            Dim qry = db.AppointmentOnlineEditors.FirstOrDefault(Function(p) p.Pkey = item.Pkey)
                            If qry IsNot Nothing Then
                                qry.EditorName = item.EditorName
                                qry.IsDeleted = item.IsDeleted
                                qry.EmpId = item.EmpId
                                qry.EmpName = item.EmpName
                            Else
                                db.AppointmentOnlineEditors.InsertOnSubmit(item)
                            End If
                    End Select
                Next
                db.SubmitChanges()

                Dim delItems = lst.Where(Function(p) p.record_state = enuRecordState.Deleted).ToList
                For i As Integer = delItems.Count - 1 To 0 Step -1
                    lst.Remove(lst(i))
                Next

                For Each item In lst
                    item.record_state = enuRecordState.None
                Next
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
End Class
