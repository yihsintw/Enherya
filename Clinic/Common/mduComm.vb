Imports BeautyBase.Factory
Imports BeautyDAL
Imports BeautyBase
Imports System.Net.Mime.MediaTypeNames
Imports System.Text
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinSchedule
Imports System.Globalization
Imports System.Resources
'Imports Microsoft.Office.Interop

Module mduComm
    Enum enuMenuType
        Type1
        Type2
    End Enum

    Private _menuType As enuMenuType = enuMenuType.Type1
    Public Property MenuType() As enuMenuType
        Get
            Return _menuType
        End Get
        Set(ByVal value As enuMenuType)
            _menuType = value
        End Set
    End Property



    Sub NavigateToForm(ByVal frm As Windows.Forms.Form)

        For Each item In My.Forms.main.MdiChildren
            If item.GetType() Is GetType(main) Then
                Continue For
            End If
            item.Close()
        Next
        If frm.IsDisposed AndAlso TypeOf (frm) Is Root Then
            frm = New Root()
        End If
        frm.MdiParent = My.Forms.main
        frm.Show()
    End Sub

    Sub ClearInstances()

        Dim frmList As New List(Of Form)
        For Each item In My.Application.OpenForms()
            If TypeOf (item) Is main _
                OrElse TypeOf (item) Is login Then
                Continue For
            End If
            frmList.Add(item)
        Next

        For Each item In frmList
            item.Hide()
            item.Close()
            item.Dispose()
            item = Nothing
        Next

        CurrentUser.instance.LogOut()
        CurrentCustomer.instance.ClearCustomerInfo()
    End Sub

    Private _orderHeader As ord010
    Public Property OrderHeader() As ord010
        Get
            Return _orderHeader
        End Get
        Set(ByVal value As ord010)
            _orderHeader = value
        End Set
    End Property

    Private _orderItems As List(Of ord010_item)
    Public Property OrderItems() As List(Of ord010_item)
        Get
            Return _orderItems
        End Get
        Set(ByVal value As List(Of ord010_item))
            _orderItems = value
        End Set
    End Property

    Private _prodItems As List(Of ord020_item)
    Public Property ProdItems() As List(Of ord020_item)
        Get
            Return _prodItems
        End Get
        Set(ByVal value As List(Of ord020_item))
            _prodItems = value
        End Set
    End Property

    Private _orderPayments As List(Of ord010_payment)
    Public Property orderPayments() As List(Of ord010_payment)
        Get
            Return _orderPayments
        End Get
        Set(ByVal value As List(Of ord010_payment))
            _orderPayments = value
        End Set
    End Property

    Public Sub KillWordAppProc()
        Dim procs() As Process = System.Diagnostics.Process.GetProcessesByName("WINWORD")
        For Each item In procs
            Try
                item.Kill()
            Catch ex As Exception

            End Try
        Next
    End Sub

    Enum enuWordName
        doctor_contract
        employee_bonus
    End Enum

    'Sub PrintWord(ByVal wordName As enuWordName)
    '    'Dim poApp As Word.Application = New Word.Application
    '    'Dim poDoc As Word.Document

    '    'poApp.DisplayAlerts = Word.WdAlertLevel.wdAlertsNone

    '    Dim filePath As String = ""
    '    Dim strContent As String = ""
    '    Try
    '        Select Case wordName
    '            Case enuWordName.doctor_contract
    '                filePath = My.Application.Info.DirectoryPath & "\Reports\DOC\doctor_contract.doc"
    '            Case enuWordName.employee_bonus
    '                filePath = My.Application.Info.DirectoryPath & "\Reports\DOC\employee_bonus.doc"
    '        End Select
    '        poDoc = poApp.Documents.Open(filePath)
    '        Select Case wordName
    '            Case enuWordName.doctor_contract
    '                'poDoc.Bookmarks("Content").Range.Text = strContent
    '            Case enuWordName.employee_bonus
    '                'poDoc.Bookmarks("Content").Range.Text = strContent
    '        End Select

    '        poDoc.PrintOut()
    '        poDoc.Close(Word.WdSaveOptions.wdDoNotSaveChanges)
    '    Catch ex As Exception
    '        Throw New Exception(ex.StackTrace)
    '    End Try
    'End Sub


    Function AllowEditRecordSheet(ByVal therapy_status As String, Optional ByVal notifier As Boolean = True) As Boolean

        Dim retVal As Boolean = True
        'Dim therapyStatus() As String = {"療程未預約", "療程已預約"}
        'If therapyStatus.Contains(therapy_status) Then
        '    If notifier Then
        '        Factory.ShowBalloonTip("療程必須先預約並且由經理事先確認" & vbCrLf & "方可進行記錄單維護")
        '    Else
        '        MessageBox.Show("療程必須先預約並且由經理事先確認" & vbCrLf & "方可進行記錄單維護")
        '    End If
        '    retVal = False
        'End If
        Return retVal
    End Function

    Function GetEventColor(ByVal eventName As String) As Color
        Dim retVal As Color = Nothing
        If LookupFactory.sys_ColorList Is Nothing Then
            LookupFactory.LoadSysColors()
        End If

        If LookupFactory.sys_ColorList.Count > 0 Then
            Dim qry = LookupFactory.sys_ColorList.Where(Function(p) p.function_name = "event_name" AndAlso p.item_name = eventName).FirstOrDefault()
            If qry IsNot Nothing Then
                With qry
                    retVal = Color.FromArgb(.A, .R, .G, .B)
                End With
            End If
        End If
        Return retVal
    End Function

    Function GetAppointmentToolTip(ByVal app As appointmentB) As String
        Dim sb As New StringBuilder
        Try
            If app Is Nothing Then
                Return ""
            End If
            If Trim(app.cust_id & "").ToUpper() = "HOLIDAY" Then
                sb.Append(String.Format("預約時間: {0} ~ {1}", Convert.ToDateTime(app.StartDateTime).ToString("HH:mm"), Convert.ToDateTime(app.EndDateTime).ToString("HH:mm")))
                sb.Append(vbCrLf & "事件: 休假排程")
                sb.Append(vbCrLf & String.Format("休假人員: {0}", app.emp_name))
                Dim empObj = Emp.GetEmpByEmpID(app.emp_id)
                If empObj IsNot Nothing Then
                    Dim strPhone As String = ""
                    If Not String.IsNullOrEmpty(empObj.phone_mobile) Then
                        strPhone = empObj.phone_mobile
                    End If
                    If Not String.IsNullOrEmpty(empObj.phone_home) Then
                        If String.IsNullOrEmpty(strPhone) Then
                            strPhone = empObj.phone_home
                        Else
                            strPhone &= "/" & empObj.phone_home
                        End If
                    End If
                    sb.Append(vbCrLf & String.Format("聯絡電話: {0}", strPhone))
                End If
                sb.Append(vbCrLf & String.Format("建立人員: {0}", app.create_name))
                sb.Append(vbCrLf & String.Format("建立時間: {0}", app.CreateDate.ToString("yyyy/MM/dd hh:mm tt")))
            Else
                sb.Append(String.Format("預約時間: {0} ~ {1}", Convert.ToDateTime(app.StartDateTime).ToString("HH:mm"), Convert.ToDateTime(app.EndDateTime).ToString("HH:mm")))
                sb.Append(vbCrLf & String.Format("排程事件: {0}", app.event_name))
                sb.Append(vbCrLf & String.Format("執行人員: {0}", app.emp_name))
                If Not String.IsNullOrEmpty(app.practitioner_name) Then
                    sb.Append(vbCrLf & String.Format("美容師: {0}", app.practitioner_name))
                End If
                sb.Append(vbCrLf & String.Format("客戶姓名: {0}", app.cust_name))
                Dim strPhone As String = ""
                If Not String.IsNullOrEmpty(app.cust_phone_mobile) Then
                    strPhone = app.cust_phone_mobile
                End If
                If Not String.IsNullOrEmpty(app.cust_phone_work) Then
                    If String.IsNullOrEmpty(strPhone) Then
                        strPhone = app.cust_phone_work
                    Else
                        strPhone &= "/" & app.cust_phone_work
                    End If
                End If
                If Not String.IsNullOrEmpty(app.cust_phone_home) Then
                    If String.IsNullOrEmpty(strPhone) Then
                        strPhone = app.cust_phone_home
                    Else
                        strPhone &= "/" & app.cust_phone_home
                    End If
                End If
                sb.Append(vbCrLf & String.Format("聯絡電話: {0}", strPhone))
                Dim cust_birthday As Object = app.cust_birthday
                If cust_birthday IsNot Nothing Then
                    Dim dte As Date = Convert.ToDateTime(cust_birthday)
                    sb.Append(vbCrLf & String.Format("客戶生日: {0} 年 {1} 月 {2} 日", IIf(dte.Year - 1911 <= 0, IIf(dte.Year - 1911 = 0, "元", "前元"), dte.Year - 1911), dte.Month, dte.Day))
                Else
                    sb.Append(vbCrLf & "客戶生日:")
                End If
                sb.Append(vbCrLf & String.Format("處理人員: {0}", app.create_name))
                sb.Append(vbCrLf & String.Format("處理時間: {0}", app.CreateDate.ToString("yyyy/MM/dd hh:mm tt")))

                Select Case app.event_name
                    Case "回診"
                        Dim ords As List(Of ord010) = OrderFactory.GetLatestOrdersByCustID(app.cust_id)
                        For Each item In ords
                            If Not String.IsNullOrEmpty(item.order_num & "") Then
                                sb.Append(vbCrLf & "訂單號碼:" & item.order_num & "")
                            End If
                            If item.doctors IsNot Nothing Then
                                Dim drs As String = ""
                                drs = String.Join("/", item.doctors.Select(Function(p) p.emp_name).ToArray)
                                If Not String.IsNullOrEmpty(drs) Then
                                    sb.Append(" [醫生:" & drs & "]")
                                End If
                            End If
                        Next
                    Case Else
                        If Not String.IsNullOrEmpty(app.order_num & "") Then
                            sb.Append(vbCrLf & "訂單號碼:" & app.order_num & "")
                        End If
                        If Not String.IsNullOrEmpty(app.heal_detail_no & "") Then
                            sb.Append(vbCrLf & String.Format("療程代碼: {0} ({1})", app.heal_detail_no, app.detail_name))
                        End If
                End Select

                If app.SignIn IsNot Nothing AndAlso app.SignIn = True Then
                    sb.Append(vbCrLf & String.Format("確認狀態: 已確認 ({0})", Convert.ToDateTime(app.SignInDateTime).ToShortDateString))
                Else
                    sb.Append(vbCrLf & "確認狀態: 未確認")
                End If

                sb.Append(vbCrLf & String.Format("設備是否被佔用: {0}", IIf(app.facility_id.HasValue, "是", "否")))

                If app.CheckOutDateTime.HasValue Then
                    sb.Append(vbCrLf & String.Format("到店時間: {0}", app.CheckOutDateTime.Value.ToString("yyyy/MM/dd hh:mm tt")))
                Else
                    sb.Append(vbCrLf & "到店時間: 未確認")
                End If

            End If
        Catch ex As Exception
            sb.Append(vbCrLf & ex.Message)
        End Try
        Return sb.ToString()
    End Function

    Function GetMoreActivitiesDetail(ByVal uDay As UltraWinSchedule.Day, ByVal AppointmentLst As List(Of appointmentB)) As String
        Dim str As String = ""
        Dim idx As Integer = 0
        Dim pkey As Guid
        For Each app In uDay.Appointments
            pkey = app.DataKey
            idx += 1
            Dim appBindObj As appointmentB = AppointmentLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If Not String.IsNullOrEmpty(str) Then
                str &= vbCrLf & vbCrLf
            End If
            str &= String.Format("{0}. [{1}-{2}] 預約類型: {3}", idx.ToString().PadLeft(2, "0"), app.StartDateTime.ToString("tt hh:mm"), app.EndDateTime.ToString("tt hh:mm"), appBindObj.event_name)
            str &= vbCrLf & String.Format("指定人員: {0}/客戶姓名: {1}/處理人員: {2}", appBindObj.emp_name, appBindObj.cust_name, appBindObj.create_name)
        Next
        Return str
    End Function
    Public Function GetCombinedTherapyColor() As Color
        Return Color.FromArgb(255, 255, 192, 192)
    End Function

    Sub AppointmentWorkingSetting(ByRef calendarInfo As UltraCalendarInfo)
        Dim svrDate = Factory.ServerDateTime
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Monday).WorkDayStartTime = svrDate.AddHours(8.0F)
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Monday).WorkDayEndTime = svrDate.AddHours(8.0F).AddHours(14)

        calendarInfo.DaysOfWeek(DayOfWeekEnum.Tuesday).WorkDayStartTime = svrDate.AddHours(8.0F)
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Tuesday).WorkDayEndTime = svrDate.AddHours(8.0F).AddHours(14)

        calendarInfo.DaysOfWeek(DayOfWeekEnum.Wednesday).WorkDayStartTime = svrDate.AddHours(8.0F)
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Wednesday).WorkDayEndTime = svrDate.AddHours(8.0F).AddHours(14)

        calendarInfo.DaysOfWeek(DayOfWeekEnum.Thursday).WorkDayStartTime = svrDate.AddHours(8.0F)
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Thursday).WorkDayEndTime = svrDate.AddHours(8.0F).AddHours(14)

        calendarInfo.DaysOfWeek(DayOfWeekEnum.Friday).WorkDayStartTime = svrDate.AddHours(8.0F)
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Friday).WorkDayEndTime = svrDate.AddHours(8.0F).AddHours(14)

        calendarInfo.DaysOfWeek(DayOfWeekEnum.Saturday).WorkDayStartTime = svrDate.AddHours(8.0F)
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Saturday).WorkDayEndTime = svrDate.AddHours(8.0F).AddHours(14)
        '星期六為工作日
        calendarInfo.DaysOfWeek(DayOfWeekEnum.Saturday).IsWorkDay = True

        '工作顯示時間
        '工作時段12小時
        'calendarInfo.LogicalDayDuration = New TimeSpan(12, 0, 0)
        ''從早上八點開始顯示
        'calendarInfo.LogicalDayOffset = New TimeSpan(8, 0, 0)

    End Sub

    Public RM As ResourceManager = New System.Resources.ResourceManager("Clinic13.Language", Reflection.Assembly.GetExecutingAssembly)

    Public Function LangTo(sender As String, zhType As enuLocalized) As String
        Dim retVal As String = sender
        Select Case zhType
            Case Factory.enuLocalized.zh_TW
                retVal = StrConv(sender, VbStrConv.TraditionalChinese, 1028)
            Case Factory.enuLocalized.zh_CN
                retVal = StrConv(sender, VbStrConv.SimplifiedChinese, 2052)
        End Select
        Return retVal
    End Function
    Public Function LangTo(sender As String) As String
        Dim retVal As String = sender
        If CI IsNot Nothing Then
            Select Case CI.Name.ToLower
                Case "zh-tw"
                    retVal = StrConv(sender, VbStrConv.TraditionalChinese, 1028)
                Case "zh-cn"
                    retVal = StrConv(sender, VbStrConv.SimplifiedChinese, 2052)
            End Select
        End If

        Return retVal
    End Function

    Public Function ShowMessageBox(msg As String, caption As String, Optional button As MessageBoxButtons = MessageBoxButtons.OK) As DialogResult
        msg = LangTo(msg)
        caption = LangTo(caption)
        Return MessageBox.Show(msg, caption, button)
    End Function

    Public Function LangReportName(RptFileName As String) As String
        Dim retVal As String = ""
        Select Case My.Settings.Language.ToLower
            Case "zh-cn"
                retVal = String.Format("{0}_{1}.rdlc", RptFileName, "zh-CN")
            Case Else
                retVal = String.Format("{0}.rdlc", RptFileName)
        End Select
        Return retVal
    End Function

    Public Function OpenOrder(sender As Object, orderNum As String, openMode As enuFormMode) As DialogResult
        Select Case openMode
            Case enuFormMode.Display
                Dim frm As New frmOrderViewer(Factory.enuFormMode.Display)
                frm.ShowOrderInfo(orderNum)
                Return frm.ShowDialog(sender)
            Case enuFormMode.Edit
                OrderHeader = Nothing
                OrderItems = Nothing
                ProdItems = Nothing
                orderPayments = Nothing

                Dim frmO = New frmOrderSheet(orderNum, Factory.enuFormMode.Edit)
                AddHandler frmO.OnUpdateCompleted, Sub(frm As Form, order_num As String)
                                                       frm.DialogResult = DialogResult.OK
                                                       frm.Close()
                                                   End Sub
                Return frmO.ShowDialog(sender)
        End Select


    End Function
    Function ViewCustomer(sender As Object, customerId As String, Optional formMode As BeautyBase.Factory.enuFormMode = Factory.enuFormMode.Display) As DialogResult
        Dim frm As New frmCustProfile(customerId)
        Return frm.ShowDialog(sender)
    End Function
End Module