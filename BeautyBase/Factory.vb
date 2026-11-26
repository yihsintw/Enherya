Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Drawing
Imports BeautyDAL
Imports System.Text
Imports System.Globalization
Imports System.Net
Imports System.IO
Imports System.Runtime.InteropServices.ComTypes

Public Class Factory

    Public Shared WithEvents IdleTimer As Timer
    Public Shared LastActiveTime As DateTime
    Public Shared IdleTimeoutInterval As Integer = 300
    Public Shared IdleTimeoutEnabled As Boolean
    Public Shared ExcludeAutoLogout As Boolean = False

    Public Shared Sub ResetIdleTime()
        Dim localTime = DateTime.Now
        BeautyBase.Factory.LastActiveTime = localTime
    End Sub

    Shared Function ConvertStreamToByteArry(inputStream As Stream) As Byte()
        Dim fileData As Byte() = New Byte(inputStream.Length - 1) {}
        Using streamReader As New StreamReader(inputStream)
            For i As Integer = 0 To inputStream.Length - 1
                fileData(i) = CByte(inputStream.ReadByte())
            Next
        End Using
        Return fileData
    End Function

    Shared Function GetIdleTimeout() As Integer
        Const cfgCode As String = "IdleTimeoutInterval"

        Using db As New BeautyDCDataContext(ConnStr)
            Dim cfg = db.sys_configs.FirstOrDefault(Function(p) p.name = cfgCode)
            If cfg Is Nothing Then
                cfg = New sys_config
                db.sys_configs.InsertOnSubmit(cfg)
                cfg.name = cfgCode
                cfg.description = "系統登出閒置時間"
                cfg.intVal = 300
                db.SubmitChanges()
            End If
            IdleTimeoutInterval = cfg.intVal
        End Using
        Return IdleTimeoutInterval
    End Function

    Shared Function GetAutoLogoutExceptionList() As List(Of sys_AutoLogoutException)
        Dim retVal As New List(Of sys_AutoLogoutException)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sys_AutoLogoutExceptions.ToList()
        End Using
        Return retVal
    End Function

    Enum enuDataType
        intVal
        strVal
        dateVal
    End Enum
    Shared Function GetSysConfig(configName As String) As sys_config
        Dim retVal As sys_config
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sys_configs.FirstOrDefault(Function(p) p.name = configName)
        End Using
        Return retVal
    End Function

    Shared Sub SetIdleTimeout(timeoutInterval As Integer)
        Const cfgCode As String = "IdleTimeoutInterval"

        IdleTimeoutInterval = timeoutInterval
        Using db As New BeautyDCDataContext(ConnStr)
            Dim cfg = db.sys_configs.FirstOrDefault(Function(p) p.name = cfgCode)
            If cfg Is Nothing Then
                cfg = New sys_config
                db.sys_configs.InsertOnSubmit(cfg)
                cfg.name = cfgCode
                cfg.description = "系統登出閒置時間"
            End If
            cfg.intVal = timeoutInterval
            db.SubmitChanges()
        End Using
    End Sub

    Shared Sub SetIdleTimeoutEnabled(isEnabled As Boolean)
        Const cfgCode As String = "IdleTimeoutEnabled"

        IdleTimeoutEnabled = isEnabled

        Using db As New BeautyDCDataContext(ConnStr)
            Dim cfg = db.sys_configs.FirstOrDefault(Function(p) p.name = cfgCode)
            If cfg Is Nothing Then
                cfg = New sys_config
                db.sys_configs.InsertOnSubmit(cfg)
                cfg.name = cfgCode
                cfg.description = "開啟系統閒置登出"
            End If
            If isEnabled Then
                cfg.intVal = 1
            Else
                cfg.intVal = 0
            End If

            db.SubmitChanges()
        End Using
    End Sub

    Shared Sub LoadIdleTimeoutSettings()
        Using db As New BeautyDCDataContext(ConnStr)
            Dim cfgCode As String = "IdleTimeoutInterval"
            Dim cfg = db.sys_configs.FirstOrDefault(Function(p) p.name = cfgCode)

            If cfg Is Nothing Then
                IdleTimeoutInterval = 300
                SetIdleTimeout(IdleTimeoutInterval)
            Else
                IdleTimeoutInterval = cfg.intVal
            End If

            cfgCode = "IdleTimeoutEnabled"
            cfg = db.sys_configs.FirstOrDefault(Function(p) p.name = cfgCode)
            If cfg Is Nothing Then
                IdleTimeoutEnabled = True
                SetIdleTimeoutEnabled(IdleTimeoutEnabled)
            Else
                If cfg.intVal = 1 Then
                    IdleTimeoutEnabled = True
                Else
                    IdleTimeoutEnabled = False
                End If

            End If

            Dim execList = db.sys_AutoLogoutExceptions.ToList()
            Dim currentComp = Trim(My.Computer.Name & "").ToUpper()
            If execList.Where(Function(p) p.CompName = currentComp).Any Then
                ExcludeAutoLogout = True
            Else
                ExcludeAutoLogout = False
            End If
        End Using
    End Sub


    Shared Function GetParentForm(sender As Control) As Form
        If TypeOf (sender) Is Form Then
            Return sender
        Else
            Return GetParentForm(sender.Parent)
        End If
    End Function

    Shared Function DeviceAccessDeny() As DialogResult
        Dim _device_access_deny As String = "此設備無法登入此功能"
        Return MessageBox.Show(_device_access_deny, "權限警告")
    End Function

    Shared Function AccessDeny() As DialogResult
        Dim _access_deny As String = "你無權登入此功能"
        Return MessageBox.Show(_access_deny, "權限警告")
    End Function
    Shared Function InsertDeny() As DialogResult
        Dim _modify_deny As String = "你無權新增資料"
        Return MessageBox.Show(_modify_deny, "權限警告")
    End Function

    Shared Function ModifyDeny() As DialogResult
        Dim _modify_deny As String = "你無權修改資料"
        Return MessageBox.Show(_modify_deny, "權限警告")
    End Function
    Shared Function DeleteDeny() As DialogResult
        Dim _delete_deny As String = "你無權刪除資料"
        Return MessageBox.Show(_delete_deny, "權限警告")
    End Function
    Shared Function PrintDeny() As DialogResult
        Dim _print_deny As String = "你無權列印資料"
        Return MessageBox.Show(_print_deny, "權限警告")
    End Function
    Shared Function ViewAllDeny() As DialogResult
        Dim _print_deny As String = "你僅允許檢視部份資料"
        Return MessageBox.Show(_print_deny, "權限警告")
    End Function

    Public Shared ReadOnly Property ConnStr() As String
        Get
            ResetIdleTime()

            Dim cnStr As String = ""
            If RbdmsConfig.Config.Exists("AppConn") Then
                cnStr = RbdmsConfig.Config.GetItems("AppConn")
            Else
                cnStr = My.Settings.AppConn
            End If
            If CurrentUser.instance.LoginInfo IsNot Nothing Then
                If CurrentUser.instance.LoginInfo.TemporaryUse Then
                    cnStr = cnStr.Replace("=clinic;", "=clinicB;")
                End If
            End If
            Return cnStr
        End Get
    End Property

    Public Shared ReadOnly Property ConnStr_Fix() As String
        Get
            Dim cnStr As String = ""
            If RbdmsConfig.Config.Exists("AppConn") Then
                cnStr = RbdmsConfig.Config.GetItems("AppConn")
            Else
                cnStr = My.Settings.AppConn
            End If
            Return cnStr
        End Get
    End Property

    Public Shared ReadOnly Property ConnStr(companyId As Integer) As String
        Get
            Dim storeLoc = Trim(RbdmsConfig.Config.GetItems("StoreLoc") & "").ToUpper()

            Dim cnStr = ""
            Dim currentCompanyId = SysInfo.CompanyInfo.store_id
            Select Case storeLoc
                Case "CONN0"
                    Select Case companyId
                        Case 1
                            cnStr = RbdmsConfig.Config.GetItems("Conn1A")
                        Case 2
                            cnStr = RbdmsConfig.Config.GetItems("Conn2A")
                        Case 3
                            cnStr = RbdmsConfig.Config.GetItems("Conn3A")
                        Case 4
                            cnStr = RbdmsConfig.Config.GetItems("Conn4A")
                        Case 101
                            cnStr = RbdmsConfig.Config.GetItems("TimeiConnectionString")
                    End Select
                Case Else
                    If currentCompanyId = companyId Then
                        If RbdmsConfig.Config.Exists("AppConn") Then
                            cnStr = RbdmsConfig.Config.GetItems("AppConn")
                        Else
                            cnStr = My.Settings.AppConn
                        End If
                    Else
                        Select Case storeLoc
                            Case "CONN1A", "CONN2A", "CONN3A"
                                Select Case companyId
                                    Case 1
                                        cnStr = RbdmsConfig.Config.GetItems("Conn1A")
                                    Case 2
                                        cnStr = RbdmsConfig.Config.GetItems("Conn2A")
                                    Case 3
                                        cnStr = RbdmsConfig.Config.GetItems("Conn3A")
                                    Case 4
                                        cnStr = RbdmsConfig.Config.GetItems("Conn4A")
                                    Case 101
                                        cnStr = RbdmsConfig.Config.GetItems("TimeiConnectionString")
                                End Select
                            Case "CONN1"
                                Select Case companyId
                                    Case 1
                                        cnStr = RbdmsConfig.Config.GetItems("Conn1")
                                    Case 2
                                        cnStr = RbdmsConfig.Config.GetItems("Conn2A")
                                    Case 3
                                        cnStr = RbdmsConfig.Config.GetItems("Conn3A")
                                    Case 4
                                        cnStr = RbdmsConfig.Config.GetItems("Conn4A")
                                    Case 101
                                        cnStr = RbdmsConfig.Config.GetItems("TimeiConnectionString")
                                End Select
                            Case "CONN2"
                                Select Case companyId
                                    Case 1
                                        cnStr = RbdmsConfig.Config.GetItems("Conn1A")
                                    Case 2
                                        cnStr = RbdmsConfig.Config.GetItems("Conn2")
                                    Case 3
                                        cnStr = RbdmsConfig.Config.GetItems("Conn3A")
                                    Case 4
                                        cnStr = RbdmsConfig.Config.GetItems("Conn4A")
                                    Case 101
                                        cnStr = RbdmsConfig.Config.GetItems("TimeiConnectionString")
                                End Select
                            Case "CONN3"
                                Select Case companyId
                                    Case 1
                                        cnStr = RbdmsConfig.Config.GetItems("Conn1A")
                                    Case 2
                                        cnStr = RbdmsConfig.Config.GetItems("Conn2A")
                                    Case 3
                                        cnStr = RbdmsConfig.Config.GetItems("Conn3")
                                    Case 4
                                        cnStr = RbdmsConfig.Config.GetItems("Conn4")
                                    Case 101
                                        cnStr = RbdmsConfig.Config.GetItems("TimeiConnectionString_Int")
                                End Select
                        End Select
                    End If
            End Select

            Return cnStr
        End Get
    End Property


    Public Shared ReadOnly Property ConnStr_Timei() As String
        Get
            If ConnStr.Contains("192.168.22.12") Then
                If RbdmsConfig.Config.Exists("TimeiConnectionString_Int") Then
                    Return RbdmsConfig.Config.GetItems("TimeiConnectionString_Int").ToString()
                Else
                    Return My.MySettings.Default.TimeiConnectionString_Int
                End If
            Else
                If RbdmsConfig.Config.Exists("TimeiConnectionString") Then
                    Return RbdmsConfig.Config.GetItems("TimeiConnectionString").ToString()
                Else
                    Return My.MySettings.Default.TimeiConnectionString
                End If
            End If
        End Get
    End Property

#Region "Encrypt/Decrypt"
    Public Shared Function Decode(ByVal a As Object) As String
        Const default_key_value As String = "COGCC"
        Dim result, Key, src As Object
        Dim dest As String = ""
        Dim srcpos, keylen, keypos, offset, srcasc As Object
        Dim tmpsrcasc As Short

        Key = ""
        result = ""
        keypos = 0
        src = a.ToString().Trim()

        If Len(src) > 0 Then
            keylen = Len(Key)

            If Key = "" Then
                Key = default_key_value

            End If

            offset = CType(("&H" & Mid(src, 1, 2).ToString()).ToString(), Short)
            srcpos = 3

            Do
                srcasc = CType(("&H" & Mid(src, srcpos, 2).ToString()).ToString(), Short)
                If keypos < keylen Then
                    keypos = keypos + 1
                Else
                    keypos = 1
                End If
                tmpsrcasc = srcasc Xor Microsoft.VisualBasic.Strings.AscW(Mid(Key, keypos, 1))
                If tmpsrcasc <= offset Then
                    tmpsrcasc = 255 + tmpsrcasc - offset
                Else
                    tmpsrcasc = tmpsrcasc - offset
                End If

                dest = dest & Microsoft.VisualBasic.ChrW(tmpsrcasc)
                offset = srcasc
                srcpos = srcpos + 2
            Loop Until srcpos >= Len(src)
            Decode = dest
        Else
            Decode = ""
        End If


    End Function

    '-------Encode
    Public Shared Function Encrypt(ByVal a As Object) As String
        Dim result, Key, src As Object
        Dim dest As String
        Dim offset, range, keypos, keylen, srcpos As Object
        Dim srcasc As Short


        Const default_key_value As String = "COGCC"

        Key = ""

        result = ""

        keypos = 0
        src = a
        range = 256

        If Len(src) > 0 Then

            keylen = Len(Key)

            If Key = "" Then
                Key = default_key_value
            End If

            Randomize()

            offset = Int(range * Rnd())
            If offset >= 16 Then
                dest = Hex(offset)
            Else
                dest = "0" & Hex(offset)
            End If
            srcpos = 1

            Do
                srcasc = (AscW(Mid(src, srcpos, 1)) + offset) Mod 255
                If keypos < keylen Then
                    keypos = keypos + 1
                Else
                    keypos = 1
                End If

                srcasc = srcasc Xor AscW(Mid(Key, keypos, 1))

                If srcasc >= 16 Then
                    dest = dest & Hex(srcasc)
                Else
                    dest = dest & "0" & Hex(srcasc)
                End If
                offset = srcasc
                srcpos = srcpos + 1
            Loop Until srcpos > Len(src)
            'Encrypt = dest
            Return dest
        Else
            Return ""
        End If
    End Function
#End Region
    Enum enuFormMode
        Create
        Display
        Edit
        Update
        Insert
        Delete
    End Enum

    Shared Function GetNextNum(ByVal NumType As String, Optional ByVal reg_date As Object = Nothing) As String
        Dim db As New BeautyDAL.BeautyDCDataContext(ConnStr)
        Dim retval = String.Empty
        Try
            db.sp_num_gen(NumType, reg_date, retval)
        Catch ex As Exception

        End Try
        Return retval
    End Function

    Public Shared Sub ShowBalloonTip(ByVal msg As String, Optional ByVal strBalloonTipTitle As String = "元和雅管理系統")
        msg = msg & ""
        Dim nwin As New cogcc.NotifyWindow(strBalloonTipTitle, vbCrLf & msg)
        If msg.Replace(vbCrLf, "^").Split(New Char() {"^"}).Length > 3 Then
            nwin.SetDimensions(300, 150)
        Else
            nwin.SetDimensions(300, 100)
        End If

        nwin.StringFormat = New StringFormat() With {.LineAlignment = StringAlignment.Near}
        nwin.TitleFont = New Font("", 10, FontStyle.Bold)
        nwin.Font = New Font("", 9)
        nwin.Notify()
    End Sub

    ''' <summary>
    ''' 複製LINQ物件
    ''' </summary>
    ''' <typeparam name="T"></typeparam>
    ''' <param name="sourceObject"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function CloneProperties(Of T As New)(DataColumns As DataColumnCollection, ByVal sourceObject As Object) As T
        Dim targetObject As New T
        Dim targetPI As Reflection.PropertyInfo
        For Each item As DataColumn In DataColumns
            Dim colName As String = item.ColumnName
            Try
                Dim pi = sourceObject.GetType.GetProperty(colName)
                targetPI = targetObject.GetType.GetProperty(colName)
                If Not IsNothing(targetPI) AndAlso pi.GetValue(sourceObject, Nothing) IsNot Nothing Then
                    targetPI.SetValue(targetObject, pi.GetValue(sourceObject, Nothing), Nothing)
                End If
            Catch ex As Exception

            End Try
        Next
        Return targetObject
    End Function

    Public Shared Sub CopyClass(sourceObject As Object, ByRef targetObject As Object)
        Dim targetPI As Reflection.PropertyInfo
        Dim sourceProps = From pi In sourceObject.GetType.GetProperties Where pi.CanRead AndAlso pi.CanWrite AndAlso Not pi.GetType.IsNested Select pi
        For Each pi In sourceObject.GetType.GetProperties.Where(Function(p) p.CanRead AndAlso p.CanWrite)
            Try
                If pi.GetValue(sourceObject, Nothing) IsNot Nothing AndAlso Not (pi.GetValue(sourceObject, Nothing).GetType() Is GetType(String) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Integer) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Int16) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Int32) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Int64) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(DateTime) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Date) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Boolean) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Guid) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Double) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Decimal) _
                    OrElse pi.GetValue(sourceObject, Nothing).GetType() Is GetType(Single)) Then
                    Continue For
                End If

                targetPI = targetObject.GetType.GetProperty(pi.Name)
                If Not IsNothing(targetPI) AndAlso pi.GetValue(sourceObject, Nothing) IsNot Nothing Then
                    targetPI.SetValue(targetObject, pi.GetValue(sourceObject, Nothing), Nothing)
                End If
            Catch ex As Exception

            End Try
        Next
    End Sub
    Public Shared Function CopyClass(Of T As New)(sourceObject As Object) As T
        Dim targetObject As New T
        CopyClass(sourceObject, targetObject)
        Return targetObject
    End Function

    Public Shared Sub UpdateProperties(DataColumns As DataColumnCollection, ByVal sourceObject As Object, ByRef targetObject As Object)
        Dim targetPI As Reflection.PropertyInfo
        For Each item As DataColumn In DataColumns
            Dim colName As String = item.ColumnName
            Try
                Dim pi = sourceObject.GetType.GetProperty(colName)
                targetPI = targetObject.GetType.GetProperty(colName)
                If Not IsNothing(targetPI) AndAlso pi.GetValue(sourceObject, Nothing) IsNot Nothing Then
                    targetPI.SetValue(targetObject, pi.GetValue(sourceObject, Nothing), Nothing)
                End If
            Catch ex As Exception

            End Try
        Next
    End Sub

    Shared Function TrimToString(ByVal obj As Object) As String
        Return Trim(obj & "")
    End Function

    Shared Sub SetControlsMode(ByVal frmMode As enuFormMode, ByVal ctrlObj As Control)
        Select Case frmMode
            Case BeautyBase.Factory.enuFormMode.Display
                For Each ctrl As Control In ctrlObj.Controls
                    If ctrl.Controls.Count > 0 Then
                        SetControlsMode(frmMode, ctrl)
                    Else
                        If Not ctrl.GetType Is GetType(Label) Then
                            If ctrl.GetType Is GetType(TextBox) Then
                                CType(ctrl, TextBox).ReadOnly = True
                            ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                                CType(ctrl, MaskedTextBox).ReadOnly = True
                            ElseIf ctrl.GetType Is GetType(ComboBox) Then
                                CType(ctrl, ComboBox).Enabled = False
                            ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                                CType(ctrl, DateTimePicker).Enabled = False
                            ElseIf ctrl.GetType Is GetType(Button) Then
                                CType(ctrl, Button).Enabled = False
                            ElseIf ctrl.GetType Is GetType(PictureBox) Then
                                CType(ctrl, PictureBox).Enabled = False
                            End If
                        End If
                    End If

                Next
            Case BeautyBase.Factory.enuFormMode.Edit
                For Each ctrl As Control In ctrlObj.Controls
                    If ctrl.Controls.Count > 0 Then
                        SetControlsMode(frmMode, ctrl)
                    Else
                        If Not ctrl.GetType Is GetType(Label) Then
                            If ctrl.GetType Is GetType(TextBox) Then
                                If CType(ctrl, TextBox).Name = "txtEmpID" Then
                                    CType(ctrl, TextBox).ReadOnly = True
                                Else
                                    CType(ctrl, TextBox).ReadOnly = False
                                End If

                            ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                                CType(ctrl, MaskedTextBox).ReadOnly = False
                            ElseIf ctrl.GetType Is GetType(ComboBox) Then
                                CType(ctrl, ComboBox).Enabled = True
                            ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                                CType(ctrl, DateTimePicker).Enabled = True
                            ElseIf ctrl.GetType Is GetType(Button) Then
                                CType(ctrl, Button).Enabled = True
                            ElseIf ctrl.GetType Is GetType(PictureBox) Then
                                CType(ctrl, PictureBox).Enabled = True
                            End If
                        End If
                    End If
                Next
            Case BeautyBase.Factory.enuFormMode.Insert
                For Each ctrl As Control In ctrlObj.Controls
                    If ctrl.Controls.Count > 0 Then
                        SetControlsMode(frmMode, ctrl)
                    Else
                        If Not ctrl.GetType Is GetType(Label) Then
                            If ctrl.GetType Is GetType(TextBox) Then
                                CType(ctrl, TextBox).ReadOnly = False
                            ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                                CType(ctrl, MaskedTextBox).ReadOnly = False
                            ElseIf ctrl.GetType Is GetType(ComboBox) Then
                                CType(ctrl, ComboBox).Enabled = True
                            ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                                CType(ctrl, DateTimePicker).Enabled = True
                            ElseIf ctrl.GetType Is GetType(Button) Then
                                CType(ctrl, Button).Enabled = True
                            ElseIf ctrl.GetType Is GetType(PictureBox) Then
                                CType(ctrl, PictureBox).Enabled = True
                            End If
                        End If
                    End If
                Next
        End Select
    End Sub

    Enum enuControlAction
        reset
        read
        write
    End Enum
    Shared Sub SetControlsModeByAction(ByVal action As enuControlAction, ByVal ctrlObj As Control, Optional ByVal skipKeyCtrl As Control = Nothing)
        Dim isEnabled As Boolean = False
        Dim svrDate = ServerDateTime()

        Select Case action
            Case enuControlAction.reset
                For Each ctrl As Control In ctrlObj.Controls
                    If ctrl.Controls.Count > 0 Then
                        SetControlsModeByAction(action, ctrl)
                    Else
                        If Not ctrl.GetType Is GetType(Label) Then
                            If ctrl.GetType Is GetType(TextBox) Then
                                CType(ctrl, TextBox).Text = String.Empty
                            ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                                CType(ctrl, MaskedTextBox).Text = String.Empty
                            ElseIf ctrl.GetType() Is GetType(Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit) Then
                                CType(ctrl, Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit).Text = String.Empty
                            ElseIf ctrl.GetType Is GetType(ComboBox) Then
                                CType(ctrl, ComboBox).SelectedIndex = -1
                            ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                                CType(ctrl, DateTimePicker).Value = svrDate
                            ElseIf ctrl.GetType Is GetType(Button) Then
                                'CType(ctrl, Button).Enabled = False
                            ElseIf ctrl.GetType Is GetType(PictureBox) Then
                                CType(ctrl, PictureBox).Image = Nothing
                            ElseIf ctrl.GetType Is GetType(CheckBox) Then
                                CType(ctrl, CheckBox).Checked = False
                            ElseIf ctrl.GetType Is GetType(RadioButton) Then
                                CType(ctrl, RadioButton).Checked = False
                            End If
                        End If
                    End If
                Next
            Case enuControlAction.read
                isEnabled = False
                For Each ctrl As Control In ctrlObj.Controls
                    If skipKeyCtrl IsNot Nothing AndAlso ctrl Is skipKeyCtrl Then
                        Continue For
                    End If
                    If ctrl.Controls.Count > 0 Then
                        SetControlsModeByAction(action, ctrl)
                    Else
                        If Not ctrl.GetType Is GetType(Label) Then
                            If ctrl.GetType Is GetType(TextBox) Then
                                CType(ctrl, TextBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                                CType(ctrl, MaskedTextBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit) Then
                                CType(ctrl, Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(ComboBox) Then
                                CType(ctrl, ComboBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                                CType(ctrl, DateTimePicker).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(Button) Then
                                CType(ctrl, Button).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(PictureBox) Then
                                CType(ctrl, PictureBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(CheckBox) Then
                                CType(ctrl, CheckBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(RadioButton) Then
                                CType(ctrl, RadioButton).Enabled = isEnabled
                            End If
                        End If
                    End If
                Next
            Case enuControlAction.write
                isEnabled = True
                For Each ctrl As Control In ctrlObj.Controls
                    If skipKeyCtrl IsNot Nothing AndAlso ctrl Is skipKeyCtrl Then
                        Continue For
                    End If

                    If ctrl.Controls.Count > 0 Then
                        SetControlsModeByAction(action, ctrl)
                    Else
                        If Not ctrl.GetType Is GetType(Label) Then
                            If ctrl.GetType Is GetType(TextBox) Then
                                CType(ctrl, TextBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                                CType(ctrl, MaskedTextBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit) Then
                                CType(ctrl, Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(ComboBox) Then
                                CType(ctrl, ComboBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                                CType(ctrl, DateTimePicker).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(Button) Then
                                CType(ctrl, Button).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(PictureBox) Then
                                CType(ctrl, PictureBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(CheckBox) Then
                                CType(ctrl, CheckBox).Enabled = isEnabled
                            ElseIf ctrl.GetType Is GetType(RadioButton) Then
                                CType(ctrl, RadioButton).Enabled = isEnabled
                            End If
                        End If
                    End If
                Next
        End Select
    End Sub

    Shared Function GetHoursList(Optional ByVal spanInterval As Integer = 30) As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Dim codeformat As String = ""
        Dim descrformat As String = ""
        'Dim spanMinute As Integer = 30
        Dim strMinute As String = ""
        Dim strHour As String = ""
        For i As Integer = 0 To 23
            For j As Integer = 0 To 60 / spanInterval - 1
                codeformat = String.Format("{0}:{1}", i.ToString().PadLeft(2, "0"), (j * spanInterval).ToString().PadLeft(2, "0"))
                strHour = i.ToString().PadLeft(2, "0")
                strMinute = (j * spanInterval).ToString().PadLeft(2, "0")
                codeformat = String.Format("{0}:{1}", strHour, strMinute)
                If i > 11 Then
                    If i = 12 Then
                        descrformat = String.Format("{0} {1}", "12:" & strMinute, "PM")
                    Else
                        descrformat = String.Format("{0} {1}", (i - 12).ToString().PadLeft(2, "0") & ":" & strMinute, "PM")
                    End If
                Else
                    If i = 0 Then
                        descrformat = String.Format("{0}:{1} {2}", "12", strMinute, "AM")
                    Else
                        descrformat = String.Format("{0}:{1} {2}", strHour, strMinute, "AM")
                    End If
                End If
                'lookupObj = New LookupUI() With {.descr = descrformat, .code = codeformat}
                'times.Add(lookupObj)
                retVal.Add(New LookupString() With {.descr = descrformat, .code = codeformat})
            Next
        Next
        Return retVal
    End Function

    Shared Function UpdateCAMSetting(ByVal cam As cam_setting) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.cam_settings.Where(Function(p) p.computer_name = cam.computer_name).FirstOrDefault
                If obj Is Nothing Then
                    db.cam_settings.InsertOnSubmit(cam)
                Else
                    obj.device_name = cam.device_name
                End If
                db.SubmitChanges()
                rs.IsSuccess = True
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function GetCAMSetting(ByVal computername As String) As cam_setting
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.cam_settings.Where(Function(p) p.computer_name = computername).FirstOrDefault
        End Using
    End Function

    Shared Function GetCompany() As List(Of company)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.companies.ToList()
        End Using
    End Function

    Shared Function GetZipCodeInfo(ByVal zip_code As String) As List(Of sys_zipcode)
        Dim retVal As List(Of sys_zipcode)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sys_zipcodes.Where(Function(p) p.zip_code.Substring(0, zip_code.Length) = zip_code).ToList
        End Using
        Return retVal
    End Function
    Shared Function GetZipCodeArea(Optional ByVal zipcode As String = "") As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = (From zc In db.sys_zipcodes Where String.IsNullOrEmpty(zipcode) OrElse zc.zip_code.Substring(0, zipcode.Length) = zipcode Order By zc.zip_code.Substring(0, 1) Select descr = zc.area, code = zc.zip_code.Substring(0, 1)).Distinct.ToList
            For Each item In (From zc In qry Order By zc.code Select zc)
                retVal.Add(New LookupString With {.code = item.descr, .descr = item.descr})
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetZipCodeSection(Optional ByVal strArea As String = "") As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = (From zc In db.sys_zipcodes Where String.IsNullOrEmpty(strArea) OrElse zc.area = strArea Order By zc.zip_code.Substring(0, 3) Select zc.section, zCode = zc.zip_code.Substring(0, 3)).Distinct.ToList()
            For Each item In qry
                retVal.Add(New LookupString With {.code = item.zCode, .descr = item.section})
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetZipCodeStreet(ByVal strArea As String, ByVal strSection As String) As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = (From zc In db.sys_zipcodes Where zc.area = strArea AndAlso zc.section = strSection Order By zc.zip_code Ascending Select street = String.Format("{0}-{1}", zc.street, zc.zip_code), zc.zip_code).Distinct
            For Each item In qry
                retVal.Add(New LookupString With {.code = item.zip_code, .descr = item.street})
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetCompanyProfile() As company
        Dim retVal As company = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.companies.Where(Function(p) p.store_id.HasValue).FirstOrDefault
                If retVal Is Nothing Then
                    retVal = New company
                    retVal.pkey = Guid.NewGuid
                    retVal.company_name = "請填入公司基本資料"
                    retVal.address = "用於顯示於報表表頭"
                    retVal.phone_work = ""
                    retVal.phone_fax = ""
                    'UpdateCompanyProfile(retVal)
                End If
            End Using
        Catch ex As Exception
            If retVal Is Nothing Then
                retVal = New company
                retVal.pkey = Guid.NewGuid
                retVal.company_name = "請填入公司基本資料"
                retVal.address = "用於顯示於報表表頭"
                retVal.phone_work = ""
                retVal.phone_fax = ""
                UpdateCompanyProfile(retVal)
            End If
        End Try

        Return retVal
    End Function

    Shared Function UpdateCompanyProfile(ByVal compObj As company) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid = compObj.pkey
                Dim obj = db.companies.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If obj Is Nothing Then
                    obj = New company
                    obj.pkey = compObj.pkey
                    obj.store_id = compObj.store_id
                    db.companies.InsertOnSubmit(obj)
                End If
                obj.company_name = compObj.company_name
                obj.address = compObj.address
                obj.phone_work = compObj.phone_work
                obj.phone_fax = compObj.phone_fax
                obj.store_name = compObj.store_name
                obj.branch_name = compObj.branch_name
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
            rs.Tag = Factory.CopyClass(Of company)(compObj)
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Sub UpdateConfig(ByVal serverName As String)
        Try
            Dim xDoc As New System.Xml.XmlDocument
            Dim nsmanager As System.Xml.XmlNamespaceManager
            Dim xNode As System.Xml.XmlNode

            'Open config file
            xDoc.Load("Clinic13.exe.config")
            nsmanager = New System.Xml.XmlNamespaceManager(xDoc.NameTable)
            nsmanager.AddNamespace("ns", "")


            For Each xNode In xDoc.SelectNodes("//configuration/connectionStrings/add[@name='Clinic13.My.MySettings.clinicConnectionString']", nsmanager)
                xNode.Attributes("connectionString").InnerText = String.Format("{0};Initial Catalog=clinic;Persist Security Info=True;User ID=clinic_user;Password=clinic$user", serverName)
            Next

            xDoc.Save("Clinic13.exe.config")
            My.MySettings.Default.Reset()

            My.Settings.Save()
        Catch ex As Exception
            'RbdmsBase.ExceptionHandler.HandleExceptionControl(ex)
        End Try
    End Sub

    Public Shared Function GetConfigName() As String
        Dim retName As String = ""
        Try
            'Open config file
            Dim xDoc As New System.Xml.XmlDocument
            Dim nsmanager As System.Xml.XmlNamespaceManager
            Dim xNode As System.Xml.XmlNode

            xDoc.Load("RbdmsWin.exe.config")
            nsmanager = New System.Xml.XmlNamespaceManager(xDoc.NameTable)
            nsmanager.AddNamespace("ns", "")

            For Each xNode In xDoc.SelectNodes("//configuration/connectionStrings", nsmanager)
                retName = xNode.Attributes("configSource").InnerText
                Dim pos As Int32 = retName.LastIndexOf("_")
                If pos > 0 Then retName = retName.Substring(0, pos)
                pos = retName.LastIndexOf("\")
                If pos > 0 Then retName = retName.Substring(pos + 1)
            Next

        Catch ex As Exception
            'RbdmsBase.ExceptionHandler.HandleExceptionControl(ex)
        End Try
        Return retName
    End Function

    Public Shared Function TestConnection(ByVal userID As String, ByVal password As String, ByVal integratedSecurity As Boolean, ByVal serverName As String, ByVal databaseName As String) As ReturnStatus
        Dim ret As Boolean = True
        Dim stat As New ReturnStatus
        'Me.lblValidating.Visible = True
        'Me.lblValidating.Refresh()
        Try
            Dim sb As System.Data.SqlClient.SqlConnectionStringBuilder
            'Dim sb As New SqlClient.SqlConnectionStringBuilder
            sb = New SqlClient.SqlConnectionStringBuilder
            If integratedSecurity Then
                sb.IntegratedSecurity = True
                sb.PersistSecurityInfo = False
            Else
                sb.IntegratedSecurity = False
                sb.UserID = userID
                sb.Password = password
                sb.PersistSecurityInfo = True
            End If
            sb.InitialCatalog = databaseName
            sb.DataSource = serverName

            Dim conn As New SqlClient.SqlConnection(sb.ConnectionString)

            conn.Open()
            conn.Close()

            stat.message = "資料庫連線測試成功."
            stat.IsSuccess = True
        Catch ex As Exception
            stat.IsSuccess = False
            stat.message = "無法連線至資料庫" & vbCrLf & "原因:" & ex.ToString
        Finally
            'Me.lblValidating.Visible = False
            'Me.lblValidating.Refresh()
        End Try

        Return stat
    End Function

    Public Shared Function TestConnection(cnstr As String) As ReturnStatus
        Dim ret As Boolean = True
        Dim stat As New ReturnStatus
        Try
            Using conn As New SqlClient.SqlConnection(cnstr)
                conn.Open()
                conn.Close()
                stat.message = "資料庫連線測試成功."
                stat.IsSuccess = True
            End Using
        Catch ex As Exception
            stat.IsSuccess = False
            stat.message = "無法連線至資料庫" & vbCrLf & "原因:" & ex.ToString
        Finally

        End Try

        Return stat
    End Function

    Shared Function GetCurrentConnectionServerName(Optional ByVal onlyServerName As Boolean = False) As String
        Dim serverName As String = ""
        Dim arr = ConnStr.Split(";")
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                serverName = db.Connection.DataSource
            End Using
        Catch ex As Exception
            Throw New Exception("無效連線字串" & vbCrLf & "原因: " & ex.Message)
        End Try
        Return serverName

    End Function

    Shared Function GetCurrentApplicationName() As String
        Dim appName As String = "mypc"
        Dim arr = ConnStr.Split(";")
        For Each item In arr
            If item.Split("=")(0) = "application name" Then
                appName = item.Split("=")(1)
                Exit For
            End If
        Next
        Return appName
    End Function

    Public Shared Function GetPositions(Optional ByVal lst As List(Of String) = Nothing) As List(Of sec_Position)
        Dim retVal As List(Of sec_Position)
        Using db As New BeautyDCDataContext(ConnStr)
            If lst Is Nothing Then
                lst = New List(Of String)
            End If
            retVal = db.sec_Positions.Where(Function(p) lst.Count = 0 OrElse lst.Contains(p.position)).ToList
            For Each item In retVal
                item.is_deleted = False
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function UpdatePosition(ByVal posList As List(Of sec_Position)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim intPosition As Integer
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In posList
                    If item.is_deleted = True Then
                        If item.position_id > 0 Then
                            intPosition = item.position_id
                            Dim qryEP = db.sec_EmpInPositions.Where(Function(p) p.position_id = intPosition)
                            If qryEP.Count > 0 Then
                                db.sec_EmpInPositions.DeleteAllOnSubmit(qryEP)
                                db.SubmitChanges()
                            End If


                            Dim qry = db.sec_Positions.Where(Function(p) p.position_id = intPosition).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.sec_Positions.DeleteOnSubmit(qry)
                                db.SubmitChanges()
                            End If
                        End If
                    Else
                        If item.position_id <= 0 Then
                            db.sec_Positions.InsertOnSubmit(item)
                        Else
                            intPosition = item.position_id
                            Dim qry = db.sec_Positions.Where(Function(p) p.position_id = intPosition).FirstOrDefault
                            If qry IsNot Nothing Then
                                qry.position = item.position
                            End If
                        End If
                        db.SubmitChanges()
                    End If
                Next
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function ConvertDateToTwnDate(ByVal dte As Object) As String
        Dim retVal As String = ""
        If dte <> Nothing AndAlso dte.GetType() Is GetType(Date) Then
            If Convert.ToDateTime(dte).Year = 1911 Then
                retVal = Convert.ToDateTime(dte).ToString("元旦/MM/dd")
            Else
                retVal = Convert.ToDateTime(dte).AddYears(-1911).ToString("yy/MM/dd")
            End If
        End If
        Return retVal
    End Function

    Public Shared Function GetBanksInfo() As List(Of sys_bank)
        Dim retVal As List(Of sys_bank) = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.sys_banks.ToList()
                For Each item In retVal
                    item.RecordState = BaseBeauty.enuRecordState.None
                    item.display_name = String.Format("{0} [{1}]", item.bank_name, item.route_num)
                Next
            End Using
        Catch ex As Exception

        End Try
        Return retVal.OrderBy(Function(p) p.route_num).ToList()
    End Function

    Public Shared Function UpdateBankInfo(ByRef lst As List(Of sys_bank)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid
                For Each item In lst
                    pkey = item.pkey
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            db.sys_banks.InsertOnSubmit(item)
                        'db.SubmitChanges()
                        'item.RecordState = BaseBeauty.enuRecordState.None
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = db.sys_banks.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                With qry
                                    .bank_name = item.bank_name
                                    .route_num = item.route_num
                                    .bank_account = item.bank_account
                                    .account_name = item.account_name
                                End With
                                ' db.SubmitChanges()
                                ' item.RecordState = BaseBeauty.enuRecordState.None
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.sys_banks.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.sys_banks.DeleteOnSubmit(qry)
                                'db.SubmitChanges()
                            End If
                    End Select
                Next
                db.SubmitChanges()

                Dim delItems = lst.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
                For Each item In delItems
                    lst.Remove(item)
                Next
                For Each item In lst
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function DataTabletoLINQ(Of T1)(ByVal dt As DataTable) As List(Of T1)
        Dim retVal = New List(Of T1)
        For Each item As DataRow In dt.Rows
            Dim obj As T1 = Activator.CreateInstance(Of T1)()
            retVal.Add(obj)
            For Each col As DataColumn In dt.Columns
                Try
                    If (col.ColumnName & "").Substring(0, 1) = "!" Then
                        Continue For
                    End If
                    Dim pi = obj.GetType().GetProperty(col.ColumnName)
                    If Not item.IsNull(col.ColumnName) Then
                        pi.SetValue(obj, item(col.ColumnName), Nothing)
                    End If
                Catch ex As Exception
                    Trace.WriteLine("DataTableToLINQ:Err:" & ex.Message)
                End Try
            Next
        Next

        Return retVal
    End Function

    Public Shared Function DataReadertoLINQ(Of T1)(ByVal sr As SqlClient.SqlDataReader) As List(Of T1)
        Dim retVal = New List(Of T1)
        While sr.Read
            Dim obj As T1 = Activator.CreateInstance(Of T1)()
            retVal.Add(obj)
            Try
                For i As Integer = 0 To sr.FieldCount - 1
                    'sr.GetName(i)
                    If (sr.GetName(i) & "").Substring(0, 1) = "!" Then
                        Continue For
                    End If
                    Dim pi = obj.GetType().GetProperty(sr.GetName(i))
                    pi.SetValue(obj, sr(i), Nothing)
                    'If Not sr(i).IsDBNull Then

                    'End If
                Next
            Catch ex As Exception
                Trace.WriteLine("DataTableToLINQ:Err:" & ex.Message)
            End Try

        End While
        Return retVal
    End Function

    'Public Shared Function SQLtoLinqCollection(Of T1)(ByVal sql As String) As List(Of T1)
    '    Dim conn As New SqlClient.SqlConnection(Factory.ConnStr)
    '    Dim da As New SqlClient.SqlDataAdapter(sql, conn)
    '    da.SelectCommand.CommandTimeout = 180
    '    Dim dt As New DataTable
    '    da.Fill(dt)
    '    Dim retVal = DataTabletoLINQ(Of T1)(dt)
    '    Return retVal
    'End Function

    Public Shared Function SQLtoLinqCollection(Of T1)(ByVal sql As String, Optional cnstr As String = "", Optional cmdTimeout As Integer = 30) As List(Of T1)
        Dim conn As SqlClient.SqlConnection = Nothing
        If Not String.IsNullOrEmpty(cnstr) Then
            conn = New SqlClient.SqlConnection(cnstr)
        Else
            conn = New SqlClient.SqlConnection(Factory.ConnStr)
        End If

        Dim cmd As New SqlClient.SqlCommand(sql, conn)
        cmd.CommandTimeout = cmdTimeout
        Dim retVal As List(Of T1) = Nothing
        Try
            retVal = New List(Of T1)
            conn.Open()
            Dim rdr = cmd.ExecuteReader()
            While rdr.Read
                Dim obj As T1 = Activator.CreateInstance(Of T1)()
                retVal.Add(obj)

                For i As Integer = 0 To rdr.FieldCount - 1
                    Try
                        If (rdr.GetName(i) & "").Substring(0, 1) = "!" Then
                            Continue For
                        End If

                        Dim pi = obj.GetType().GetProperty(rdr.GetName(i))
                        If pi IsNot Nothing Then
                            If rdr(i).GetType() Is GetType(Guid) Then
                                If rdr(i) <> Guid.Empty Then
                                    pi.SetValue(obj, rdr(i), Nothing)
                                End If
                            Else
                                If Not rdr.IsDBNull(i) Then
                                    If pi.PropertyType.FullName.ToLower.Contains("system.char") Then
                                        pi.SetValue(obj, Convert.ToChar(rdr(i)), Nothing)
                                    Else
                                        pi.SetValue(obj, rdr(i), Nothing)
                                    End If
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        Trace.WriteLine("DataTableToLINQ:Err:" & ex.Message)
                    End Try
                Next

            End While
            If Not rdr.IsClosed Then
                rdr.Close()
            End If
            rdr = Nothing
        Catch ex As Exception
            Throw New Exception("SQL Script執行錯誤:" & ex.Message)
        Finally
            If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            conn.Dispose()
            conn = Nothing
        End Try
        Return retVal
    End Function

    Public Shared Function SQLtoLinqCollection(Of T1)(ByVal sql As String, conn As SqlClient.SqlConnection, Optional tran As SqlClient.SqlTransaction = Nothing) As List(Of T1)
        Dim cmd As SqlClient.SqlCommand = conn.CreateCommand()
        cmd.CommandText = sql
        cmd.Connection = conn
        If tran IsNot Nothing Then
            cmd.Transaction = tran
        End If
        Dim retVal As List(Of T1) = Nothing
        Try
            retVal = New List(Of T1)
            If conn.State <> ConnectionState.Open Then
                conn.Open()
            End If

            Dim rdr = cmd.ExecuteReader()
            While rdr.Read
                Dim obj As T1 = Activator.CreateInstance(Of T1)()
                retVal.Add(obj)

                For i As Integer = 0 To rdr.FieldCount - 1
                    Try
                        If (rdr.GetName(i) & "").Substring(0, 1) = "!" Then
                            Continue For
                        End If

                        Dim pi = obj.GetType().GetProperty(rdr.GetName(i))
                        If pi IsNot Nothing Then
                            If rdr(i).GetType() Is GetType(Guid) Then
                                If rdr(i) <> Guid.Empty Then
                                    pi.SetValue(obj, rdr(i), Nothing)
                                End If
                            Else
                                If Not rdr.IsDBNull(i) Then
                                    If pi.PropertyType.FullName.ToLower.Contains("system.char") Then
                                        pi.SetValue(obj, Convert.ToChar(rdr(i)), Nothing)
                                    Else
                                        pi.SetValue(obj, rdr(i), Nothing)
                                    End If
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        Trace.WriteLine("DataTableToLINQ:Err:" & ex.Message)
                    End Try
                Next

            End While
            If Not rdr.IsClosed Then
                rdr.Close()
            End If
            rdr = Nothing
        Catch ex As Exception
            Throw New Exception("SQL Script執行錯誤:" & ex.Message)
        Finally
            If tran Is Nothing Then
                If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
                conn.Dispose()
                conn = Nothing
            End If
        End Try
        Return retVal
    End Function

    Public Shared Function SQLtoLinqInstance(Of T1)(ByVal sql As String) As T1
        Dim retVal = SQLtoLinqCollection(Of T1)(sql)
        If retVal.Count > 0 Then
            Return retVal(0)
        Else
            Return Nothing
        End If
    End Function

    Public Shared Function SQLtoLinqInstance(Of T1)(ByVal sql As String, conn As SqlClient.SqlConnection) As T1
        Dim retVal = SQLtoLinqCollection(Of T1)(sql, conn.ConnectionString)
        If retVal.Count > 0 Then
            Return retVal(0)
        Else
            Return Nothing
        End If
    End Function

    Private Shared BasePriceConfigs As List(Of base_price_config)

    Public Shared Function GetBasePriceConfigs() As List(Of base_price_config)
        If BasePriceConfigs Is Nothing Then
            Using db As New BeautyDCDataContext(ConnStr)
                BasePriceConfigs = db.base_price_configs.ToList
            End Using
        End If
        Return BasePriceConfigs
    End Function

    Public Shared Function ServerDateTime() As DateTime
        Dim retVal As DateTime = DateTime.Now
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim strSQL As String = "SELECT GetDate()"
                Dim lst = db.ExecuteQuery(Of DateTime)(strSQL).ToList
                If lst.Count > 0 Then
                    retVal = lst(0)
                Else
                    retVal = DateTime.Now
                End If
            End Using
        Catch ex As Exception
            retVal = DateTime.Now
        End Try
        Return retVal
    End Function

    Shared Function GetDataColumns(connStr As String, DataClass As String, Optional SkipColumns() As String = Nothing) As DataColumnCollection
        Dim strSQL As String = String.Format("SELECT * FROM {0}(nolock) WHERE 1=0", DataClass)
        Dim dt As New DataTable
        Dim da As New SqlClient.SqlDataAdapter(strSQL, connStr)
        da.Fill(dt)
        If SkipColumns IsNot Nothing Then
            For Each colName In SkipColumns
                If dt.Columns.IndexOf(colName) > -1 Then
                    dt.Columns.Remove(colName)
                End If
            Next
        End If


        Return dt.Columns
    End Function

    Public Shared Function PasteImageFromClipboard() As Image
        If Clipboard.GetDataObject.GetDataPresent(DataFormats.Bitmap) Then
            Return Clipboard.GetDataObject.GetData(DataFormats.Bitmap)
        Else
            Return Nothing
        End If
    End Function

    Public Shared OFD As New System.Windows.Forms.OpenFileDialog
    Public Shared Function LoadImageFromFile() As Image
        Dim img As Image = Nothing
        OFD.Filter = "Images | *.bmp;*.tif;*.jpg;*.gif"
        OFD.ShowDialog()
        If Not String.IsNullOrEmpty(OFD.FileName) Then
            img = Image.FromFile(OFD.FileName)
        End If
        Return img
    End Function

    Shared Function LogLogin(usr As empp010) As Guid
        Dim retVal As Guid = Guid.NewGuid
        Dim ServerTime = ServerDateTime()
        Using db As New BeautyDCDataContext(ConnStr)
            Dim newLog As New sys_log_login
            newLog.pkey = retVal
            newLog.UserID = usr.emp_id
            newLog.UserName = usr.emp_name & ""
            newLog.LoginTime = ServerTime
            newLog.AppVersion = SysInfo.ApplicationVersion
            Dim strHostName As String = System.Net.Dns.GetHostName()
            newLog.ComputerName = strHostName
            Dim IpAddress As String = ""
            Dim adrs = Dns.GetHostAddresses(strHostName).Where(Function(p) p.ToString().Contains(".") AndAlso Not p.ToString().Contains(":")).Select(Function(p) p.ToString()).ToList()
            If adrs.Count > 0 Then
                If adrs.Count > 2 Then
                    IpAddress = String.Join("|", adrs.Take(2).ToArray())
                Else
                    IpAddress = String.Join("|", adrs.ToArray())
                End If
            End If
            newLog.IPAdress = IpAddress

            db.sys_log_logins.InsertOnSubmit(newLog)
            db.SubmitChanges()
        End Using
        Return retVal
    End Function

    Shared Sub LogLogout(tokenid As Guid)
        Dim ServerTime = ServerDateTime()
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.sys_log_logins.Where(Function(p) p.pkey = tokenid).FirstOrDefault
            If qry IsNot Nothing Then
                qry.LogoutTime = ServerTime
                db.SubmitChanges()
            End If
        End Using
    End Sub

    Shared Function GetLoginLogs(dteFrom As Date?, dteEnd As Date?) As List(Of sys_log_login)
        Dim retVal As New List(Of sys_log_login)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append("SELECT * FROM sys_log_login ")
            sb.Append(" WHERE 1=1 ")
            If dteFrom.HasValue Then
                sb.Append(String.Format(" AND CONVERT(date,LoginTime) >= '{0}' ", dteFrom.Value.ToString("yyyy/MM/dd")))
            End If
            If dteEnd.HasValue Then
                sb.Append(String.Format(" AND CONVERT(date,LoginTime) <= '{0}' ", dteEnd.Value.ToString("yyyy/MM/dd")))
            End If

            retVal = SQLtoLinqCollection(Of sys_log_login)(sb.ToString())
        End Using
        Return retVal.OrderByDescending(Function(p) p.LoginTime).ToList
    End Function

    Shared Function GetApplicationAccessLogs(dteFrom As Date?,
                                             dteEnd As Date?,
                                             action As String,
                                             userName As String,
                                             applicationName As String) As List(Of ApplicationAccessLog)
        Dim retVal As New List(Of ApplicationAccessLog)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append("SELECT * FROM ApplicationAccessLog ")
            sb.Append(" WHERE 1=1 ")
            If dteFrom.HasValue Then
                sb.Append(String.Format(" AND CONVERT(date,AccessDateTime) >= '{0}' ", dteFrom.Value.ToString("yyyy/MM/dd")))
            End If
            If dteEnd.HasValue Then
                sb.Append(String.Format(" AND CONVERT(date,AccessDateTime) <= '{0}' ", dteEnd.Value.ToString("yyyy/MM/dd")))
            End If
            If Not String.IsNullOrEmpty(action) Then
                Select Case action
                    Case "使用", "ACCESS"
                        sb.Append(" AND PermissionType IN ('使用','ACCESS') ")
                    Case "檢視", "VIEW"
                        sb.Append(" AND PermissionType IN ('檢視','VIEW') ")
                    Case "匯出", "EXPORT"
                        sb.Append(" AND PermissionType IN ('匯出','EXPORT') ")
                    Case Else
                        sb.Append(String.Format(" AND PermissionType='{0}' ", action))
                End Select

            End If
            If Not String.IsNullOrEmpty(userName) Then
                sb.Append(String.Format(" AND EmpName LIKE '%{0}%' ", userName))
            End If
            If Not String.IsNullOrEmpty(applicationName) Then
                sb.Append(String.Format(" AND AppName LIKE '%{0}%' ", applicationName))
            End If

            retVal = SQLtoLinqCollection(Of ApplicationAccessLog)(sb.ToString())
        End Using
        Return retVal.OrderByDescending(Function(p) p.AccessDateTime).ToList
    End Function
    Shared Function Get收款分配援衝日() As Integer
        Dim retVal As Integer = 5
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.sys_configs.Where(Function(p) p.name = "SPB").FirstOrDefault
            If qry IsNot Nothing AndAlso qry.intVal.HasValue Then
                retVal = qry.intVal
            Else
                Dim NewObj As New sys_config
                NewObj.name = "SPB"
                NewObj.description = "用來判斷第N天後不可刪除上個月歷史記錄"
                NewObj.intVal = 5
                db.sys_configs.InsertOnSubmit(NewObj)
                db.SubmitChanges()
            End If
        End Using
        Return retVal
    End Function

    Public Shared CI As CultureInfo 'New Globalization.CultureInfo(RbdmsConfig.Config.GetItems("Language"))
    Enum enuLocalized
        zh_CN
        zh_TW
    End Enum

    Public Shared Function LanguageTo(sender As String) As String
        If CI Is Nothing Then
            CI = System.Threading.Thread.CurrentThread.CurrentCulture ' New Globalization.CultureInfo("zh-TW")
        End If
        Dim retVal As String = sender
        Select Case CI.Name.ToLower
            Case "zh-tw"
                retVal = StrConv(sender, VbStrConv.TraditionalChinese, 1028)
            Case "zh-cn"
                retVal = StrConv(sender, VbStrConv.SimplifiedChinese, 2052)
        End Select
        Return retVal
    End Function

    Public Shared Function LanguageTo(sender As String, zhType As enuLocalized) As String
        Dim retVal As String = sender
        Select Case zhType
            Case enuLocalized.zh_TW
                retVal = StrConv(sender, VbStrConv.TraditionalChinese, 1028)
            Case enuLocalized.zh_CN
                retVal = StrConv(sender, VbStrConv.SimplifiedChinese, 2052)
        End Select
        Return retVal
    End Function

    Public Shared Function GetBirthdayByCulture(bdate As Date?) As String
        Dim retVal As String = ""
        If bdate.HasValue Then
            Dim syear As String = (bdate.Value.Year - 1911).ToString()
            Dim sMonth As String = bdate.Value.Month.ToString().PadLeft(2, "0")
            Dim sDay As String = bdate.Value.Day.ToString().PadLeft(2, "0")
            Select Case CI.Name.ToLower
                Case "zh-tw"
                    retVal = String.Format("民國{0}年{1}月{2}日", syear, sMonth, sDay)
                Case Else
                    retVal = bdate.Value.ToString("yyyy年MM月dd日")
            End Select
        End If
        Return retVal
    End Function

    Public Shared Function GetApplicationInformation(appCode As String) As sec_app
        Dim retVal As sec_app
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sec_apps.FirstOrDefault(Function(a) a.app_code = appCode)
        End Using
        Return retVal
    End Function


    Public Shared Sub LogApplicationAccess(appCode As String, accessStatus As String, Optional permType As String = "使用")
        Dim empId As String = CurrentUser.instance.LoginInfo.emp_id
        Dim empName As String = CurrentUser.instance.LoginInfo.emp_name
        Dim accessDateTime As DateTime = Factory.ServerDateTime
        Dim machineName As String = System.Net.Dns.GetHostName()
        Dim machineIp As String = ""
        Dim adrs = Dns.GetHostAddresses(machineName).Where(Function(p) p.ToString().Contains(".") AndAlso Not p.ToString().Contains(":")).Select(Function(p) p.ToString()).ToList()
        If adrs.Count > 0 Then
            If adrs.Count > 2 Then
                machineIp = String.Join("|", adrs.Take(2).ToArray())
            Else
                machineIp = String.Join("|", adrs.ToArray())
            End If
        End If

        Dim bwAppAccessLog As New BackgroundWorker
        AddHandler bwAppAccessLog.DoWork, Sub(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs)
                                              Dim appInfo = Factory.GetApplicationInformation(appCode)
                                              Dim appName As String = ""
                                              If appInfo IsNot Nothing Then
                                                  appName = appInfo.app_name
                                              End If

                                              Dim appAccess As New ApplicationAccessLog With {
                                              .AppCode = appCode,
                                              .AppName = appName,
                                              .EmpId = empId,
                                              .EmpName = empName,
                                              .AccessStatus = accessStatus,
                                              .AccessDateTime = accessDateTime,
                                              .MachineName = machineName,
                                              .MachineIp = machineIp,
                                              .PermissionType = permType
                                              }
                                              Using db As New BeautyDCDataContext(ConnStr)
                                                  db.ApplicationAccessLogs.InsertOnSubmit(appAccess)
                                                  db.SubmitChanges()
                                              End Using
                                          End Sub

        AddHandler bwAppAccessLog.RunWorkerCompleted, Sub(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs)

                                                      End Sub

        bwAppAccessLog.RunWorkerAsync()
    End Sub

    Public Shared Sub LogReportAccess(reportName As String, Optional action As String = "檢視", Optional status As String = "SUCCESS", Optional comment As String = "")
        Dim empId As String = CurrentUser.instance.LoginInfo.emp_id
        Dim empName As String = CurrentUser.instance.LoginInfo.emp_name
        Dim accessDateTime As DateTime = Factory.ServerDateTime
        Dim machineName As String = System.Net.Dns.GetHostName()
        Dim machineIp As String = ""
        Dim adrs = Dns.GetHostAddresses(machineName).Where(Function(p) p.ToString().Contains(".") AndAlso Not p.ToString().Contains(":")).Select(Function(p) p.ToString()).ToList()
        If adrs.Count > 0 Then
            If adrs.Count > 2 Then
                machineIp = String.Join("|", adrs.Take(2).ToArray())
            Else
                machineIp = String.Join("|", adrs.ToArray())
            End If
        End If

        Dim bwAppAccessLog As New BackgroundWorker
        AddHandler bwAppAccessLog.DoWork, Sub(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs)
                                              Dim appAccess As New ApplicationAccessLog With {
                                                      .AppCode = "REPORT",
                                                      .AppName = reportName,
                                                      .EmpId = empId,
                                                      .EmpName = empName,
                                                      .AccessStatus = status,
                                                      .Comment = comment,
                                                      .AccessDateTime = accessDateTime,
                                                      .MachineName = machineName,
                                                      .MachineIp = machineIp,
                                                      .PermissionType = action
                                                      }
                                              Using db As New BeautyDCDataContext(ConnStr)
                                                  db.ApplicationAccessLogs.InsertOnSubmit(appAccess)
                                                  db.SubmitChanges()
                                              End Using
                                          End Sub

        AddHandler bwAppAccessLog.RunWorkerCompleted, Sub(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs)

                                                      End Sub

        bwAppAccessLog.RunWorkerAsync()
    End Sub


    Public Shared Sub LogPhotoAccess(photoName As String, Optional status As String = "成功")
        Dim empId As String = CurrentUser.instance.LoginInfo.emp_id
        Dim empName As String = CurrentUser.instance.LoginInfo.emp_name
        Dim accessDateTime As DateTime = Factory.ServerDateTime
        Dim machineName As String = System.Net.Dns.GetHostName()
        Dim machineIp As String = ""
        Dim adrs = Dns.GetHostAddresses(machineName).Where(Function(p) p.ToString().Contains(".") AndAlso Not p.ToString().Contains(":")).Select(Function(p) p.ToString()).ToList()
        If adrs.Count > 0 Then
            If adrs.Count > 2 Then
                machineIp = String.Join("|", adrs.Take(2).ToArray())
            Else
                machineIp = String.Join("|", adrs.ToArray())
            End If
        End If

        Dim bwAppAccessLog As New BackgroundWorker
        AddHandler bwAppAccessLog.DoWork, Sub(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs)
                                              Dim appAccess As New ApplicationAccessLog With {
                                                      .AppCode = "PHOTO",
                                                      .AppName = "照片糸統",
                                                      .EmpId = empId,
                                                      .EmpName = empName,
                                                      .AccessStatus = status,
                                                      .AccessDateTime = accessDateTime,
                                                      .MachineName = machineName,
                                                      .MachineIp = machineIp,
                                                      .PermissionType = "匯出",
                                                      .Comment = photoName
                                                      }
                                              Using db As New BeautyDCDataContext(ConnStr)
                                                  db.ApplicationAccessLogs.InsertOnSubmit(appAccess)
                                                  db.SubmitChanges()
                                              End Using
                                          End Sub

        AddHandler bwAppAccessLog.RunWorkerCompleted, Sub(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs)

                                                      End Sub

        bwAppAccessLog.RunWorkerAsync()
    End Sub

    Public Shared Function RestoreDatabaseToAnother() As ReturnStatus
        Dim rs As New ReturnStatus() With {.IsSuccess = True}
        Try
            Using db As New BeautyDCDataContext(ConnStr_Fix)
                db.CommandTimeout = 360
                db.sp_BackupDatabase()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateAutoLogoutException(lst As List(Of sys_AutoLogoutException)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.sys_AutoLogoutExceptions.ToList()
                If qry.Count > 0 Then
                    db.sys_AutoLogoutExceptions.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.sys_AutoLogoutExceptions.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Sub OpenFileFromStream(s As MemoryStream)
        Dim tempPath As String = Path.GetTempPath()

        Dim outTempFilePath As String = String.Format("{0}{1}.pdf", tempPath, DateTime.Now.Ticks.ToString())
        Using outFileStream As New FileStream(outTempFilePath, FileMode.Create, System.IO.FileAccess.Write)
            s.Position = 0
            s.CopyTo(outFileStream)
        End Using

        Process.Start(outTempFilePath)
    End Sub

    Public Shared Sub OpenFile(filePath As String)
#If NETCORE Then
        Dim proc As New System.Diagnostics.Process()
        proc.StartInfo = (New System.Diagnostics.ProcessStartInfo(filePath))
        proc.StartInfo.UseShellExecute = True

        proc.Start()
#Else
        Process.Start(filePath)
#End If
    End Sub

    Public Shared Function HasFullPermission() As Boolean
        Dim retVal As Boolean = False
        If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            retVal = True
        End If
        Return retVal
    End Function

    Public Shared Sub SetUcYearMonthPermission(ucYM As BaseUserControl, Optional withFullView As Boolean? = Nothing)
        If withFullView.HasValue Then
            If withFullView.Value Then
                ucYM.SetPermissionType(BaseUserControl.enuPermissionType.Full)
            Else
                ucYM.SetPermissionType(BaseUserControl.enuPermissionType.Limited)
            End If
        Else
            If HasFullPermission() Then
                ucYM.OpenFullPermission = Not ucYM.OpenFullPermission
                If ucYM.OpenFullPermission Then
                    ucYM.SetPermissionType(BaseUserControl.enuPermissionType.Full)
                Else
                    ucYM.SetPermissionType(BaseUserControl.enuPermissionType.Limited)
                End If
            End If
        End If
    End Sub

    Public Shared Sub ViewFile(fileName As String, data As Byte())
        Dim tempPath As String = Path.GetTempPath()
        Dim filePath As String = String.Format("{0}{1}", tempPath, fileName)

        Dim bytes As Byte() = data
        Dim ms = New MemoryStream(bytes)
        Using fs As New System.IO.FileStream(filePath, FileMode.OpenOrCreate)
            ms.WriteTo(fs)
            fs.Close()
            ms.Close()
        End Using

        Factory.OpenFile(filePath)
    End Sub

End Class
