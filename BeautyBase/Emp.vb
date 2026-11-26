Imports BeautyBase.Factory
Imports BeautyDAL
Imports System.Text

Public Class Emp
    ''' <summary>
    ''' 取得現有帳號
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetExistingAccounts() As List(Of empp010)
        Dim retVal As List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = From emp In db.empp010s Select emp
            retVal = qry.ToList()
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 取得職位清單
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetAllPositions(Optional ByVal lst As List(Of String) = Nothing) As List(Of sec_Position)
        Dim retVal As List(Of sec_Position)
        Using db As New BeautyDCDataContext(ConnStr)
            If lst Is Nothing Then
                lst = New List(Of String)
            End If
            Dim qry = From p In db.sec_Positions Where lst.Count = 0 OrElse lst.Contains(p.position) Select p
            retVal = qry.ToList
        End Using
        Return retVal
    End Function

    Shared Function GetPositionsByEmpID(ByVal emp_id As String) As List(Of sec_Position)
        Dim retVal As New List(Of sec_Position)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = From ep In db.sec_EmpInPositions _
                      Join p In db.sec_Positions On p.position_id Equals ep.position_id _
                      Where ep.emp_id = emp_id _
                      Select p

            retVal = qry.ToList
        End Using
        Return retVal
    End Function

    Shared Function GetEmpByEmpName(ByVal emp_name As String) As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.empp010s.Where(Function(p) p.emp_name.Contains(emp_name)).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetAvailableEmp() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.empp010s.Where(Function(p) p.account_disabled = False).ToList()
            For Each item In lst
                retVal.Add(New LookupString() With {.code = item.emp_id, .descr = String.Format("{0}[{1}]", item.emp_name, item.emp_id), .Tag = item})
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetAllEmployees() As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.empp010s.Where(Function(p) p.account_disabled = False).ToList()

            Dim EmpPos = db.sec_EmpInPositions.Select(Function(p) New String() {p.emp_id, p.sec_Position.position}).ToList
            Dim emp_id As String = ""
            For Each item In retVal
                emp_id = item.emp_id
                Dim poslist = EmpPos.Where(Function(p) p(0) = emp_id).Select(Function(p) p(1)).ToList
                item.positionList = String.Join("/", poslist).Replace("醫美師", "美容師").Replace("護士", "護理師")
                item.AccountFullName = String.Format("{0} [{1}]", item.emp_name, item.positionList)
                item.Visible = True
            Next
        End Using
        Return retVal.OrderBy(Function(p) p.positionList).ToList()
    End Function

    Shared Function GetEmployeesBySalePerfPosition() As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT emp.* FROM empp010 emp ")
            sb.Append(" WHERE ISNULL(Emp.account_disabled, 0) = 0 ")
            sb.Append(" AND EXISTS (SELECT * FROM sec_EmpInPosition ep ")
            sb.Append(" JOIN sec_Position p ON p.position_id = ep.position_id ")
            sb.Append(" WHERE ep.emp_id = emp.emp_id AND p.position_id IN (2,3,4)) ")
            retVal = db.ExecuteQuery(Of empp010)(sb.ToString()).ToList()

            Dim EmpPos = db.sec_EmpInPositions.Select(Function(p) New String() {p.emp_id, p.sec_Position.position}).ToList
            Dim emp_id As String = ""
            For Each item In retVal
                emp_id = item.emp_id
                Dim poslist = EmpPos.Where(Function(p) p(0) = emp_id).Select(Function(p) p(1)).ToList
                item.positionList = String.Join("/", poslist)
                item.AccountFullName = String.Format("{0} [{1}]", item.emp_name, item.positionList)
                item.Visible = True
            Next
        End Using
        Return retVal.OrderBy(Function(p) p.positionList).ToList()
    End Function

    Shared Function GetEmpByEmpID(ByVal emp_id As String) As empp010
        Dim retVal As New empp010
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
        End Using
        Return retVal
    End Function

    Shared Function GetJoinedPositionsByEmpID(emp_id As String) As List(Of String)
        Dim retVal As New List(Of String)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sec_EmpInPositions.Where(Function(p) p.emp_id = emp_id).Select(Function(p) p.sec_Position.position).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetEmpsByPosID(ByVal pos_id As Integer, Optional includeDisabledAccount As Boolean = False) As List(Of empp010)
        Dim retVal As List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            If includeDisabledAccount Then
                retVal = (From emp In db.empp010s
                          Join ep In db.sec_EmpInPositions On ep.emp_id Equals emp.emp_id
                          Join pos In db.sec_Positions On pos.position_id Equals ep.position_id
                          Where pos.position_id = pos_id
                          Select emp).ToList()
            Else
                retVal = (From emp In db.empp010s
                          Join ep In db.sec_EmpInPositions On ep.emp_id Equals emp.emp_id
                          Join pos In db.sec_Positions On pos.position_id Equals ep.position_id
                          Where emp.account_disabled = False AndAlso pos.position_id = pos_id
                          Select emp).ToList()
            End If


            For Each item In retVal
                Dim arr = item.sec_EmpInPositions.Select(Function(p) p.sec_Position.position).ToList()
                item.positionList = String.Join("/", arr)
            Next

            Return retVal
        End Using
        Return retVal
    End Function

    Shared Function GetEmpsByPosIDs(ByVal positions As List(Of String), Optional includeDisabledUsers As Boolean = False) As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Dim posList = positions.ToList()
        If posList.Where(Function(p) p = "美容師").Any _
            AndAlso Not posList.Where(Function(p) p = "醫美師").Any Then
            posList.Add("醫美師")
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            Dim availList = db.sec_Positions.Where(Function(p) posList.Contains(p.position)).ToList()
            Dim pos_id As Integer
            For Each pos In availList
                pos_id = pos.position_id
                Dim empList = GetEmpsByPosID(pos_id, includeDisabledUsers)
                For Each emp In empList
                    emp.Tag = pos
                    retVal.Add(emp)
                Next
            Next

            Return retVal.OrderBy(Function(p) p.emp_id).ToList()
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 取得職權清單
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetAllPriorities() As List(Of sec_PriorityLevel)
        Dim retVal As List(Of sec_PriorityLevel)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ExecuteQuery(Of sec_PriorityLevel)("select * from dbo.sec_PriorityLevel").ToList
        End Using
        Return retVal
    End Function

    Shared Function DeleteEmpByEmpID(ByVal empid As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            db.empp010s.DeleteAllOnSubmit(db.empp010s.Where(Function(e) e.emp_id = empid))
            db.SubmitChanges()
            rs.IsSuccess = True
            rs.status = ReturnStatus.enuStatus.Success
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
            rs.status = ReturnStatus.enuStatus.Fail
        End Try
        Return rs
    End Function

    Shared Function GetEmpByCriteria(ByVal strEmpID As String, ByVal strEmpName As String, ByVal intPOS As Integer, Optional ByVal posList As List(Of String) = Nothing) As List(Of empp010)
        Dim lst As New List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            If posList Is Nothing Then
                posList = New List(Of String)
            End If
            Dim idList = db.sec_Positions.Where(Function(p) posList.Contains(p.position)).Select(Function(p) p.position_id).ToList()

            strEmpID = Factory.TrimToString(strEmpID)
            strEmpName = Factory.TrimToString(strEmpName)

            lst = db.empp010s.Where(Function(p) p.account_disabled = False _
                                        AndAlso (String.IsNullOrEmpty(strEmpID) OrElse p.emp_id = strEmpID) _
                                        AndAlso (String.IsNullOrEmpty(strEmpName) OrElse p.emp_name.Contains(strEmpName)) _
                                        AndAlso (intPOS = 0 OrElse p.sec_EmpInPositions.Where(Function(p1) p1.position_id = intPOS).Count > 0) _
                                        AndAlso (posList.Count = 0 OrElse p.sec_EmpInPositions.Where(Function(p1) idList.Contains(p1.position_id)).Count > 0) _
                                                                                 ).ToList

            Dim empPos = db.sec_EmpInPositions.Select(Function(p) New String() {p.emp_id, p.sec_Position.position}).ToList
            For Each item In lst
                Dim poslst = empPos.Where(Function(p) p(0) = item.emp_id).Select(Function(p) p(1)).ToList
                item.positionList = String.Join("/", poslst)
            Next

        End Using
        Return lst
    End Function

    Shared Function GetApp() As List(Of sec_app)
        Dim retVal As List(Of sec_app) = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = (From app In db.sec_apps Where app.disabled = False Order By app.app_group, app.subItem Select app).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Shared Function GetDevicesInApp() As List(Of sec_devices_app)
        Dim retVal As List(Of sec_devices_app) = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = (From app In db.sec_devices_apps Order By app.AppCode, app.DeviceName Select app).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Shared Function GetPositionsInApp() As List(Of sec_positions_app)
        Dim retVal As List(Of sec_positions_app)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sec_positions_apps.ToList()
            For Each item In retVal
                item.position = item.sec_Position.position
                item.is_deleted = False

                item.enable_access = IIf(item.enable_access Is Nothing, False, item.enable_access)
                item.enable_insert = IIf(item.enable_insert Is Nothing, False, item.enable_insert)
                item.enable_modify = IIf(item.enable_modify Is Nothing, False, item.enable_modify)
                item.enable_delete = IIf(item.enable_delete Is Nothing, False, item.enable_delete)
                item.enable_print = IIf(Not item.enable_print.HasValue, False, item.enable_print)
                item.enable_viewall = IIf(Not item.enable_viewall.HasValue, False, item.enable_viewall)
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetEmpsInApp() As List(Of sec_users_app)
        Dim retVal As List(Of sec_users_app)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sec_users_apps.Where(Function(p) p.empp010 IsNot Nothing).ToList()
            For Each item In retVal
                If item.empp010 IsNot Nothing Then
                    item.emp_name = String.Format("{0}[{1}]", item.empp010.emp_name, item.empp010.emp_id)
                    item.is_deleted = False
                Else
                    item.is_deleted = True
                    item.emp_name = "帳號不存在"
                End If

            Next
        End Using
        Return retVal
    End Function

    Shared Function UpdateAppDeviceLimited(ByVal lst As List(Of sec_app)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim appCode As String
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim positionList = db.sec_positions_apps.ToList
                For Each item In lst
                    appCode = item.app_code
                    If item.RecordState = BaseBeauty.enuRecordState.Modified Then
                        Dim qry = db.sec_apps.FirstOrDefault(Function(p) p.app_code = appCode)
                        If qry IsNot Nothing Then
                            qry.DeviceLimited = item.DeviceLimited
                        End If
                    End If
                Next
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateDevicesInApp(ByVal lst As List(Of sec_devices_app)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim pkey As Guid
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim deviceList = db.sec_devices_apps.ToList()
                db.sec_devices_apps.DeleteAllOnSubmit(deviceList)
                db.sec_devices_apps.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
    Shared Function UpdatePositionsInApp(ByVal lst As List(Of sec_positions_app)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim pkey As Guid
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim positionList = db.sec_positions_apps.ToList
                For Each item In lst
                    pkey = item.pkey
                    If item.is_deleted Then
                        Dim qry = positionList.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.sec_positions_apps.DeleteOnSubmit(qry)
                        End If
                    Else
                        Dim qry = positionList.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry Is Nothing Then
                            db.sec_positions_apps.InsertOnSubmit(item)
                        Else
                            qry.enable_access = item.enable_access
                            qry.enable_delete = item.enable_delete
                            qry.enable_modify = item.enable_modify
                            qry.enable_insert = item.enable_insert
                            qry.enable_print = item.enable_print
                            qry.enable_viewall = item.enable_viewall
                            qry.is_deleted = item.is_deleted
                        End If
                    End If
                Next
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateUsersInApp(ByVal lst As List(Of sec_users_app)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim pkey As Guid
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim PermList = db.sec_users_apps.ToList
                For Each item In lst
                    pkey = item.pkey
                    If item.is_deleted Then
                        Dim qry = PermList.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.sec_users_apps.DeleteOnSubmit(qry)
                        End If
                    Else
                        Dim qry = PermList.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry Is Nothing Then
                            db.sec_users_apps.InsertOnSubmit(item)
                        Else
                            qry.enable_access = item.enable_access
                            qry.enable_delete = item.enable_delete
                            qry.enable_modify = item.enable_modify
                            qry.enable_insert = item.enable_insert
                            qry.enable_print = item.enable_print
                            qry.enable_viewall = item.enable_viewall
                            qry.is_deleted = item.is_deleted
                        End If
                    End If
                Next
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Enum enuPermissionType
        enable_access
        enable_insert
        enable_modify
        enable_delete
        enable_print
        enable_viewall
    End Enum
    Shared Function Permission(ByVal appCode As String, ByVal permType As enuPermissionType,
                               Optional ByVal showmsg As Boolean = False,
                               Optional impersonateUser As String = Nothing,
                               Optional skipAdminRight As Boolean = False) As Boolean
        Dim retVal As Boolean = False

        If CurrentUser.instance.LoginInfo IsNot Nothing Then
            Dim perm As PermissionInfo = Nothing
            If Not String.IsNullOrEmpty(impersonateUser) Then
                perm = New CurrentUser(impersonateUser).LoginInfo.ValidatePermission(appCode, skipAdminRight)
            Else
                perm = CurrentUser.instance.LoginInfo.ValidatePermission(appCode, skipAdminRight)
            End If

            Select Case permType
                Case enuPermissionType.enable_access
                    retVal = perm.enable_access
                    If Not retVal AndAlso showmsg Then
                        If Not perm.EligibleDevice Then
                            Factory.DeviceAccessDeny()
                        Else
                            Factory.AccessDeny()
                        End If
                    End If
                Case enuPermissionType.enable_insert
                    retVal = perm.enable_insert
                    If Not retVal AndAlso showmsg Then
                        Factory.InsertDeny()
                    End If
                Case enuPermissionType.enable_modify
                    retVal = perm.enable_modify
                    If Not retVal AndAlso showmsg Then
                        Factory.ModifyDeny()
                    End If
                Case enuPermissionType.enable_delete
                    retVal = perm.enable_delete
                    If Not retVal AndAlso showmsg Then
                        Factory.DeleteDeny()
                    End If
                Case enuPermissionType.enable_print
                    retVal = perm.enable_print
                    If Not retVal AndAlso showmsg Then
                        Factory.PrintDeny()
                    End If
                Case enuPermissionType.enable_viewall
                    retVal = perm.enable_viewall
                    If Not retVal AndAlso showmsg Then
                        Factory.ViewAllDeny()
                    End If
            End Select
        End If

        Dim accessStatus As String = ""
        If retVal Then
            accessStatus = "ALLOWED"
        Else
            accessStatus = "DENIED"
        End If
        'LogApplicationAccess(appCode,accessStatus, permType.ToString.ToUpper().Replace("ENABLE_",""))

        Return retVal
    End Function

    Shared Function GetDuplicateEmpCodes(ByVal emp_id As String, ByVal emp_code As String) As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.empp010s.Where(Function(p) p.emp_id <> emp_id AndAlso p.emp_code = emp_code).ToList
        End Using
        Return retVal
    End Function

    Shared Function UpdateEmpEmail(emp_id As String, email As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.email = email
                    db.SubmitChanges()
                    CurrentUser.instance.LoginInfo.email = email
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Shared Function UpdateEnterpriseEmployee(sender As List(Of empp010)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = Factory.ServerDateTime
            Dim reportYear = svrDate.Year
            Dim reportMonth = svrDate.Month

            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.empp010s.Where(Function(p) p.account_disabled = False).ToList()
                Dim hasUpdate As Boolean = False
                For Each item In sender
                    Dim empID = item.emp_id
                    Dim companyName = item.CompanyName
                    Dim salary = item.salary
                    Dim healthcarePremium = item.HealthcarePremium
                    Dim guaranteeSalary = item.GuaranteeSalary

                    Dim incomeFileRatio = item.IncomeFileRatio
                    Dim incomeTaxWithheldRatio = item.IncomeTaxWithheldRatio
                    Dim healthInsuranceWithheldRatio = item.HealthInsuranceWithheldRatio
                    Dim incomeTaxType As String = item.IncomeTaxType
                    Dim premiumType As String = item.PremiumType
                    Dim bonusRatio = item.BonusRatio

                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Modified
                            hasUpdate = True
                            Dim em = qry.FirstOrDefault(Function(p) p.emp_id = empID)
                            em.CompanyName = companyName
                            em.salary = salary
                            em.HealthcarePremium = healthcarePremium
                            em.GuaranteeSalary = guaranteeSalary

                            em.IncomeFileRatio = incomeFileRatio
                            em.IncomeTaxWithheldRatio = incomeTaxWithheldRatio
                            em.HealthInsuranceWithheldRatio = healthInsuranceWithheldRatio
                            em.BonusRatio = bonusRatio
                            em.IncomeTaxType = incomeTaxType
                            em.PremiumType = premiumType
                    End Select
                Next
                If hasUpdate Then
                    db.SubmitChanges()
                End If

                Dim summaryEmployee As New List(Of CompanySummaryEmployee)
                For Each item In sender
                    item.RecordState = BaseBeauty.enuRecordState.None

                    summaryEmployee.Add(New CompanySummaryEmployee() With {
                    .Pkey = Guid.NewGuid,
                    .ReportYear = reportYear,
                    .ReportMonth = reportMonth,
                    .emp_id = item.emp_id,
                    .emp_name = item.emp_name,
                    .salary = item.salary,
                    .CompanyName = item.CompanyName,
                    .HealthcarePremium = item.HealthcarePremium,
                    .IncomeFileRatio = item.IncomeFileRatio,
                    .IncomeTaxWithheldRatio = item.IncomeTaxWithheldRatio,
                    .HealthInsuranceWithheldRatio = item.HealthInsuranceWithheldRatio,
                    .IncomeTaxType = item.IncomeTaxType,
                    .PremiumType = item.PremiumType,
                    .GuaranteeSalary = item.GuaranteeSalary,
                    .BonusRatio = item.BonusRatio,
                   .CreateDate = svrDate,
                   .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                    })
                Next

                Dim qrySummEmp = db.CompanySummaryEmployees.Where(Function(p) p.ReportYear = reportYear AndAlso
                                                     p.ReportMonth = reportMonth)
                db.CompanySummaryEmployees.DeleteAllOnSubmit(qrySummEmp)
                db.CompanySummaryEmployees.InsertAllOnSubmit(summaryEmployee)

                db.SubmitChanges()
            End Using

            For Each item In sender
                item.RecordState = BaseBeauty.enuRecordState.None
            Next


            rs.IsSuccess = True

        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Shared Function GetCompanySummaryEmployee(reportYear As Integer, reportMonth As Integer) As List(Of sp_GetCompanySummaryEmployeeResult)
        Dim retVal As List(Of sp_GetCompanySummaryEmployeeResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_GetCompanySummaryEmployee(reportYear, reportMonth).ToList()
        End Using
        Return retVal
    End Function

    Shared Function AddEmp(sender As empp010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.empp010s.Where(Function(p) p.emp_id = sender.emp_id).FirstOrDefault
                If qry IsNot Nothing Then
                    db.empp010s.DeleteOnSubmit(qry)
                End If
                'sender.password = Encrypt(sender.password)
                db.empp010s.InsertOnSubmit(sender)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message

        End Try
        Return rs
    End Function

    Shared Function UpdateEmpInPositions(emp_id As String, lst As List(Of sec_EmpInPosition)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.sec_EmpInPositions.Where(Function(p) p.emp_id = emp_id).ToList
                If qry.Count > 0 Then
                    db.sec_EmpInPositions.DeleteAllOnSubmit(qry)
                End If
                db.sec_EmpInPositions.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateEmpInstance(sender As empp010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.empp010s.Where(Function(p) p.emp_id = sender.emp_id).FirstOrDefault
                If qry IsNot Nothing Then
                    'db.empp010s.DeleteOnSubmit(qry)
                    With qry
                        .emp_name = sender.emp_name
                        .password = sender.password
                        .priority_id = sender.priority_id
                        .email = sender.email
                        .areacode_mobile = sender.areacode_mobile
                        .phone_mobile = sender.phone_mobile
                        .areacode_home = sender.areacode_home
                        .phone_home = sender.phone_home
                        .zip_code_current = sender.zip_code_current
                        .address_current = sender.address_current
                        .zip_code_permanent = sender.zip_code_permanent
                        .address_permanent = sender.address_permanent
                        .birthday = sender.birthday
                        .contact_emergent = sender.contact_emergent
                        .areacode_contact = sender.areacode_contact
                        .phone_contact_emergent = sender.phone_contact_emergent
                        .memo = sender.memo
                        .img_id = sender.img_id

                        .update_id = sender.update_id
                        .update_date = sender.update_date
                        .emp_code = sender.emp_code
                        .boss_id = sender.boss_id
                        .salary = sender.salary
                        .account_disabled = sender.account_disabled
                        .exclude_group_performance = sender.exclude_group_performance
                        .TemporaryUse = sender.TemporaryUse
                    End With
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

    Public Shared Function GetPermissionAllowFullYear() As List(Of String)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sec_users_apps.Where(Function(p) p.app_code = "FULLYEAR" AndAlso p.enable_access = True).Select(Function(p) p.emp_id).ToList()
            Return retVal
        End Using
    End Function

    'Public Shared Function GetIndexedEmpList() As List(Of IndexedEmp)
    '    Dim retVal As New List(Of IndexedEmp)
    '    Using db As New ImageDataClassesDataContext(ConnStr)
    '        Dim sb As New StringBuilder
    '        sb.Append(" SELECT tt.* FROM (  ")
    '        sb.Append(" SELECT a.str_val as emp_id, b.str_val as emp_name, COUNT(a.toc_id) file_count FROM img_prop_val a  ")
    '        sb.Append(" LEFT JOIN img_prop_val b ON b.toc_id = a.toc_id AND b.prop_name = '醫生姓名'  ")
    '        sb.Append(" JOIN img_toc t ON t.toc_id = a.toc_id  ")
    '        sb.Append(" WHERE a.prop_name = '醫生ID'  ")
    '        sb.Append(" AND ISNULL(t.is_deleted,0) = 0  ")
    '        sb.Append(" GROUP BY a.str_val, b.str_val  ")
    '        sb.Append(" ) TT ")

    '        retVal = db.ExecuteQuery(Of IndexedEmp)(sb.ToString()).ToList()

    '    End Using

    '    Return retVal.OrderBy(Function(p) p.emp_id).ToList()
    'End Function

    Public Shared Function GetEmpList(Optional AccountDisabled As Boolean? = False) As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            If AccountDisabled.HasValue Then
                retVal = db.empp010s.Where(Function(p) p.account_disabled = AccountDisabled.Value).ToList
            Else
                retVal = db.empp010s.ToList
            End If
            Dim posList = db.sec_Positions.ToList()
            Dim qryPos = db.sec_EmpInPositions.ToList()
            For Each item In retVal
                Dim emp_id = item.emp_id
                Dim epList = qryPos.Where(Function(p) p.emp_id = emp_id).Select(Function(p) p.position_id).ToList
                Dim arrPos = posList.Where(Function(p) epList.Contains(p.position_id)).Select(Function(p) p.position).ToList()
                item.positionList = String.Join(",", arrPos.ToArray)

                If Not item.IncomeFileRatio.HasValue Then
                    item.IncomeFileRatio = 100
                End If
                If Not item.BonusRatio.HasValue Then
                    item.BonusRatio = 100
                End If
            Next
        End Using

        Return retVal.OrderBy(Function(p) p.emp_id).ToList()
    End Function

    Public Shared Function GetEmpByPosition(positionName As String) As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Dim sb As New StringBuilder
        sb.Append(" SELECT e.* FROM empp010 e ")
        sb.Append(" WHERE EXISTS(select p.* from sec_EmpInPosition ep ")
        sb.Append("         Join sec_Position p ON p.position_id = ep.position_id ")
        sb.Append(String.Format(" WHERE ep.emp_id = e.emp_id AND p.position = '{0}') ", positionName))

        retVal = Factory.SQLtoLinqCollection(Of empp010)(sb.ToString())
        Return retVal
    End Function

End Class
