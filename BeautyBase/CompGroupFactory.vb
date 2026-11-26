Imports System.Text
Imports BeautyDAL

Public Class CompGroupFactory
    Dim InqConnStr As String
    Dim _db As BeautyDAL.BeautyDCDataContext
    Shared _instance As CompGroupFactory = Nothing
    Public Function ConnStr() As String
        Dim _connStr As String = ""
        Dim StoreLoc As String = ""
        If RbdmsConfig.Config.Exists("StoreLoc") Then
            StoreLoc = RbdmsConfig.Config.GetItems("StoreLoc")
        Else
            StoreLoc = "Conn1A"
        End If
        Select Case StoreLoc.ToLower()
            Case "conn1"
                _connStr = RbdmsConfig.Config.GetItems("Conn1")
            Case "conn0"
                _connStr = RbdmsConfig.Config.GetItems("Conn0")
            Case Else
                _connStr = RbdmsConfig.Config.GetItems("Conn1A")
        End Select

        Return _connStr
    End Function

    Sub InitDB()
        _db = New BeautyDCDataContext(ConnStr)
    End Sub
    Public Shared Function Instance() As CompGroupFactory
        If _instance Is Nothing Then
            _instance = New CompGroupFactory()
        End If
        '_instance.InitDB()
        Return _instance
    End Function

    ''' <summary>
    ''' 載入獎金總表
    ''' </summary>
    ''' <param name="yr"></param>
    ''' <param name="mon"></param>
    ''' <returns></returns>
    Public Function GetGroupPerformances(yr As Integer, mon As Integer) As List(Of CompanyGroupPerformance)
        Dim retVal As List(Of CompanyGroupPerformance)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupPerformances.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupPerformances_ov(vkey As Guid) As List(Of CompanyGroupPerformance_ov)
        Dim retVal As List(Of CompanyGroupPerformance_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupPerformance_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 載入轉介獎金
    ''' </summary>
    ''' <param name="yr"></param>
    ''' <param name="mon"></param>
    ''' <returns></returns>
    Public Function GetGroupReferrals(yr As Integer, mon As Integer) As List(Of CompanyGroupReferral)
        Dim retVal As List(Of CompanyGroupReferral)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupReferrals.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupReferrals_ov(vkey As Guid) As List(Of CompanyGroupReferral_ov)
        Dim retVal As List(Of CompanyGroupReferral_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupReferral_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 載入工獎
    ''' </summary>
    ''' <param name="yr"></param>
    ''' <param name="mon"></param>
    ''' <returns></returns>
    Public Function GetGroupOperations(yr As Integer, mon As Integer) As List(Of CompanyGroupOperation)
        Dim retVal As List(Of CompanyGroupOperation)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupOperations.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupOperations_ov(vkey As Guid) As List(Of CompanyGroupOperation_ov)
        Dim retVal As List(Of CompanyGroupOperation_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupOperation_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupOperationDoctors(yr As Integer, mon As Integer) As List(Of CompanyGroupOperationDoctor)
        Dim retVal As List(Of CompanyGroupOperationDoctor)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupOperationDoctors.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupOperationDoctors_ov(vkey As Guid) As List(Of CompanyGroupOperationDoctor_ov)
        Dim retVal As List(Of CompanyGroupOperationDoctor_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupOperationDoctor_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupDoctorBonusKeeps(yr As Integer, mon As Integer) As List(Of CompanyGroupDoctorBonusKeep)
        Dim retVal As List(Of CompanyGroupDoctorBonusKeep)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupDoctorBonusKeeps.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupDoctorBonusKeeps_ov(vkey As Guid) As List(Of CompanyGroupDoctorBonusKeeps_ov)
        Dim retVal As List(Of CompanyGroupDoctorBonusKeeps_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupDoctorBonusKeeps_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupKeeps(yr As Integer, mon As Integer) As List(Of CompanyGroupKeep)
        Dim retVal As List(Of CompanyGroupKeep)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupKeeps.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupKeeps_ov(vkey As Guid) As List(Of CompanyGroupKeep_ov)
        Dim retVal As List(Of CompanyGroupKeep_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupKeep_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupKeepDescriptions(yr As Integer, mon As Integer) As List(Of CompanyGroupKeepDescription)
        Dim retVal As List(Of CompanyGroupKeepDescription)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupKeepDescriptions.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupKeepDescriptions_ov(vkey As Guid) As List(Of CompanyGroupKeepDescription_ov)
        Dim retVal As List(Of CompanyGroupKeepDescription_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupKeepDescription_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 盟鑫公司
    ''' </summary>
    ''' <param name="yr"></param>
    ''' <param name="mon"></param>
    ''' <returns></returns>
    Public Function GetMengXing(yr As Integer, mon As Integer) As List(Of sp_GetCompanyGroupMengXingResult)
        Dim retVal As List(Of sp_GetCompanyGroupMengXingResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_GetCompanyGroupMengXing(yr, mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetCompanyGroupAll(yr As Integer, mon As Integer) As List(Of sp_GetCompanyGroupAllResult)
        Dim retVal As List(Of sp_GetCompanyGroupAllResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_GetCompanyGroupAll(yr, mon).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetCompanyGroupAll_ov(vkey As Guid) As List(Of CompanyGroupAll_ov)
        Dim retVal As List(Of CompanyGroupAll_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupAll_ovs.Where(Function(f) f.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupAccumulation(yr As Integer, mon As Integer) As List(Of CompanyGroupAccumulation)
        Dim startMonth As Integer = 11

        Dim retVal As New List(Of CompanyGroupAccumulation)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim dteStartMonth As Date
            Dim dteReportMonth As Date
            If mon >= startMonth Then
                dteStartMonth = New Date(yr, startMonth, 1)
                dteReportMonth = New Date(yr, mon, 1)
            Else
                dteStartMonth = New Date(yr - 1, startMonth, 1)
                dteReportMonth = New Date(yr, mon, 1)
            End If

            If startMonth <> mon Then
                retVal = db.CompanyGroupAccumulations.Where(Function(p) New Date(p.ReportYear, p.ReportMonth, 1) >= dteStartMonth AndAlso New Date(p.ReportYear, p.ReportMonth, 1) < dteReportMonth).ToList()
            Else
                '啟起第一個月, 沒有累積補充保費
                retVal = New List(Of CompanyGroupAccumulation)
            End If
        End Using
        Return retVal
    End Function

    Public Function GetGroupAccumulation_ov(vkey As Guid) As List(Of CompanyGroupAccumulation_ov)
        Dim startMonth As Integer = 11

        Dim retVal As New List(Of CompanyGroupAccumulation_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupAccumulation_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    Public Function GetGroupSetting(yr As Integer, mon As Integer) As CompanyGroupSetting
        Dim retVal As CompanyGroupSetting

        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupSettings.FirstOrDefault(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon)
            If retVal Is Nothing Then
                retVal = db.CompanyGroupSettings.ToList().OrderByDescending(Function(p) New Date(p.ReportYear, p.ReportMonth, 1)).FirstOrDefault
            End If
        End Using
        Return retVal
    End Function

    Public Function GetGroupSetting_ov(vkey As Guid) As CompanyGroupSetting_ov
        Dim retVal As CompanyGroupSetting_ov

        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupSetting_ovs.FirstOrDefault(Function(p) p.Vkey = vkey)
        End Using
        Return retVal
    End Function

    Public Function GetGroupSettings() As List(Of CompanyGroupSetting)
        Dim retVal As List(Of CompanyGroupSetting)

        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupSettings.ToList()
        End Using
        retVal = retVal.OrderByDescending(Function(p) New Date(p.ReportYear, p.ReportMonth, 1)).ToList()
        Return retVal
    End Function

    Public Function UpdateGroupSettings(lst As List(Of CompanyGroupSetting)) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted, BaseBeauty.enuRecordState.Modified
                            Dim pkey = item.Pkey
                            Dim qry = db.CompanyGroupSettings.FirstOrDefault(Function(p) p.Pkey = pkey)
                            If qry Is Nothing Then
                                qry = New CompanyGroupSetting
                                qry.Pkey = Guid.NewGuid
                                qry.ReportYear = item.ReportYear
                                qry.ReportMonth = item.ReportMonth
                                db.CompanyGroupSettings.InsertOnSubmit(qry)
                            End If
                            qry.IncomeTaxWithheldRatio = item.IncomeTaxWithheldRatio
                            qry.HealthcareAmendmentRatio = item.HealthcareAmendmentRatio
                            db.SubmitChanges()
                            item.RecordState = BaseBeauty.enuRecordState.None
                    End Select
                Next
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function



    Public Function UpdateGroupDoctorBonusKeeps(sender As List(Of CompanyGroupDoctorBonusKeep), sender1 As List(Of CompanyGroupKeepDescription)) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim isCommitted As Boolean = False
                For Each item In sender
                    If item.Pkey = Guid.Empty Then
                        item.Pkey = Guid.NewGuid()
                    End If
                    Dim pkey As Guid = item.Pkey
                    Dim empID = item.EmpID
                    Dim reportYear = item.ReportYear
                    Dim reportMonth = item.ReportMonth
                    Dim qryOld = db.CompanyGroupDoctorBonusKeeps.FirstOrDefault(Function(p) p.Pkey = pkey)

                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            If qryOld IsNot Nothing Then
                                db.CompanyGroupDoctorBonusKeeps.DeleteOnSubmit(qryOld)
                            End If
                            db.CompanyGroupDoctorBonusKeeps.InsertOnSubmit(item)
                            isCommitted = True
                        Case BaseBeauty.enuRecordState.Modified
                            If qryOld IsNot Nothing Then
                                With qryOld
                                    .OtherAdd = item.OtherAdd
                                    .OtherSubstract = item.OtherSubstract
                                    .PaidClinicFee = item.PaidClinicFee
                                End With
                            Else
                                db.CompanyGroupDoctorBonusKeeps.InsertOnSubmit(item)
                            End If
                            isCommitted = True
                    End Select
                Next
                For Each item In sender1
                    Dim pkey As Guid = item.Pkey
                    Dim qry = db.CompanyGroupKeepDescriptions.FirstOrDefault(Function(p) p.Pkey = pkey)
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            If qry IsNot Nothing Then
                                db.CompanyGroupKeepDescriptions.DeleteOnSubmit(qry)
                            End If
                            db.CompanyGroupKeepDescriptions.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Modified
                            If qry IsNot Nothing Then
                                qry.Amount = item.Amount
                                qry.Description = item.Description
                                qry.CreateDate = item.CreateDate
                                qry.CreateUser = item.CreateUser
                            Else
                                db.CompanyGroupKeepDescriptions.InsertOnSubmit(item)
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            If qry IsNot Nothing Then
                                db.CompanyGroupKeepDescriptions.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()


                For Each item In sender
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next

                Dim delItems = sender1.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
                For Each item In delItems
                    sender1.Remove(item)
                Next
                For Each item In sender1
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next


                retVal.IsSuccess = True
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function UpdateGroupKeeps(sender As List(Of CompanyGroupKeep), sender1 As List(Of CompanyGroupKeepDescription)) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim isCommitted As Boolean = False
                For Each item In sender
                    If item.Pkey = Guid.Empty Then
                        item.Pkey = Guid.NewGuid()
                    End If
                    Dim pkey As Guid = item.Pkey
                    Dim empID = item.EmpID
                    Dim reportYear = item.ReportYear
                    Dim reportMonth = item.ReportMonth
                    Dim compName = item.CompanyName
                    Dim qryOld = db.CompanyGroupKeeps.FirstOrDefault(Function(p) p.Pkey = pkey)

                    'Dim qryOld = db.CompanyGroupKeeps.FirstOrDefault(Function(p) p.ReportYear = reportYear AndAlso _
                    '                                                     p.ReportMonth = reportMonth AndAlso _ 
                    '                                                     p.CompanyName = compName AndAlso p.EmpID = empID)

                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            If qryOld IsNot Nothing Then
                                db.CompanyGroupKeeps.DeleteOnSubmit(qryOld)
                            End If
                            db.CompanyGroupKeeps.InsertOnSubmit(item)
                            isCommitted = True
                        Case BaseBeauty.enuRecordState.Modified
                            If qryOld IsNot Nothing Then
                                With qryOld
                                    .PreTaxAdjust = item.PreTaxAdjust
                                    .PostTaxAdjust = item.PostTaxAdjust
                                End With
                            Else
                                db.CompanyGroupKeeps.InsertOnSubmit(item)
                            End If
                            isCommitted = True
                    End Select
                Next
                For Each item In sender1
                    Dim pkey As Guid = item.Pkey
                    Dim qry = db.CompanyGroupKeepDescriptions.FirstOrDefault(Function(p) p.Pkey = pkey)
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            If qry IsNot Nothing Then
                                db.CompanyGroupKeepDescriptions.DeleteOnSubmit(qry)
                            End If
                            db.CompanyGroupKeepDescriptions.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Modified
                            If qry IsNot Nothing Then
                                qry.Amount = item.Amount
                                qry.Description = item.Description
                                qry.CreateDate = item.CreateDate
                                qry.CreateUser = item.CreateUser
                            Else
                                db.CompanyGroupKeepDescriptions.InsertOnSubmit(item)
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            If qry IsNot Nothing Then
                                db.CompanyGroupKeepDescriptions.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()


                For Each item In sender
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next

                Dim delItems = sender1.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
                For Each item In delItems
                    sender1.Remove(item)
                Next
                For Each item In sender1
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next


                retVal.IsSuccess = True
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function GetGroupEmployees(yr As Integer, mon As Integer) As List(Of CompanyGroupEmployee)
        Dim retVal As List(Of CompanyGroupEmployee)
        Using db As New BeautyDCDataContext(ConnStr)
            If db.CompanyGroupEmployees.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).Any Then
                retVal = db.CompanyGroupEmployees.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Else
                Dim sb As String = "SELECT TOP 1 * from CompanyGroupEmployee ORDER BY ReportYear DESC, ReportMonth DESC"
                Dim emp = db.ExecuteQuery(Of CompanyGroupEmployee)(sb).ToList().FirstOrDefault()
                Dim yr1 = emp.ReportYear
                Dim mon1 = emp.ReportMonth
                retVal = db.CompanyGroupEmployees.Where(Function(p) p.ReportYear = yr1 AndAlso p.ReportMonth = mon1).ToList()
            End If

        End Using
        Return retVal
    End Function

    Public Function GetGroupEmployees_ov(vkey As Guid) As List(Of CompanyGroupEmployee_ov)
        Dim retVal As List(Of CompanyGroupEmployee_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupEmployee_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return retVal
    End Function

    Public Function UpdateGroupReports(yr As Integer, mon As Integer, companyID As Integer, LockReportType As String) As ReturnStatus
        Dim rs As New ReturnStatus() With {.IsSuccess = True}
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim companyName As String = ""
        Select Case companyID
            Case 1
                companyName = "台北"
            Case 2
                companyName = "高雄"
            Case 3
                companyName = "台南"
        End Select

        db.CommandTimeout = 120

        Dim cnn As String = Factory.ConnStr(companyID)
        Dim dbL As New BeautyDCDataContext(cnn)
        dbL.CommandTimeout = 120
        Try
            dbL.Connection.Open()

            Dim locInfo = dbL.CompanySummaryReportLocks.FirstOrDefault(Function(p) p.ReportType = LockReportType AndAlso
                                                             p.ReportYear = yr AndAlso
                                                             p.ReportMonth = mon)

            If locInfo IsNot Nothing Then
                If locInfo.IsLocked Then
                    Select Case companyID
                        Case 1
                        Case 2
                        Case 3

                    End Select
                    Throw New Exception(String.Format("{0}診所 資料己凍結", companyName))
                End If
            End If

            Dim lstPerf = dbL.CompanySummaryPerformances.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newPerf As New List(Of CompanyGroupPerformance)
            For Each item In lstPerf
                Dim ins As New CompanyGroupPerformance()
                newPerf.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .PositionID = item.PositionID
                    .PositionName = item.PositionName
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName
                    .NetPerformance = item.NetPerformance
                    .GroupNetPerformance = item.GroupNetPerformance
                    .PerformanceBonus = item.PerformanceBonus
                    .IncentiveBonus = item.IncentiveBonus
                    .ReferralBonus = item.ReferralBonus
                    .GroupBonus = item.GroupBonus
                    .TotalAmount = item.TotalAmount
                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                    .ServiceBonus = item.ServiceBonus
                End With
            Next
            Dim lstRerf = dbL.CompanySummaryReferrals.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newRerf As New List(Of CompanyGroupReferral)
            For Each item In lstRerf
                Dim ins As New CompanyGroupReferral()
                newRerf.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .IssueDate = item.IssueDate
                    .ReferralID = item.ReferralID
                    .EmpID = item.EmpID
                    .ReferralName = item.ReferralName
                    .CustName = item.CustName
                    .OrderNum = item.OrderNum
                    .SalePrice = item.SalePrice
                    .InitOrder = item.InitOrder
                    .ReferralRate = item.ReferralRate
                    .TotalAmount = item.TotalAmount
                    .MatchCondition = item.MatchCondition
                    .TotalAmount = item.TotalAmount
                    .MatchCondition = item.MatchCondition
                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                End With
            Next
            Dim lstOp = dbL.CompanySummaryOperations.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newOp As New List(Of CompanyGroupOperation)
            For Each item In lstOp
                Dim ins As New CompanyGroupOperation()
                newOp.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .PositionID = item.PositionID
                    .PositionName = item.PositionName
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName
                    .TotalAmount = item.TotalAmount
                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                End With
            Next

            'Operation Detail Doctor
            Dim lstOpDoctor = dbL.CompanyDetailOperationDoctors.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newOpDoctor As New List(Of CompanyGroupOperationDoctor)
            For Each item In lstOpDoctor
                Dim ins As New CompanyGroupOperationDoctor()
                newOpDoctor.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .PositionID = item.PositionID
                    .PositionName = item.PositionName
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName

                    .LastExecuteDate = item.LastExecuteDate
                    .SharedPayment = item.SharedPayment
                    .AdjSharedPayment = item.AdjSharedPayment
                    .RecordId = item.RecordId
                    .OrderNum = item.OrderNum
                    .CustName = item.CustName
                    .CustType = item.CustType
                    .Referral = item.Referral
                    .IsReviewed = item.IsReviewed
                    .Comm = item.Comm
                    .Merged = item.Merged
                    .LogCount = item.LogCount
                    .PercReferral = item.PercReferral

                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                End With
            Next

            'Operation Detail Nurse Assist
            Dim lstOpNurseAssist = dbL.CompanyDetailOperationNurseAssists.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newOpNurseAssist As New List(Of CompanyGroupOperationNurseAssist)
            For Each item In lstOpNurseAssist
                Dim ins As New CompanyGroupOperationNurseAssist()
                newOpNurseAssist.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .PositionID = item.PositionID
                    .PositionName = item.PositionName
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName

                    .ExecuteDate = item.ExecuteDate
                    .CustName = item.CustName
                    .DoctorName = item.DoctorName
                    .OrderNum = item.OrderNum
                    .DetailName = item.DetailName
                    .ServicePeriod = item.ServicePeriod
                    .ServiceHours = item.ServiceHours
                    .ServicePay = item.ServicePay
                    .IsReviewed = item.IsReviewed
                    .PayPerHour = item.PayPerHour
                    .ServiceHoursReviewed = item.ServiceHoursReviewed

                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                End With
            Next

            'Operation Detail Nurse Service
            Dim lstOpNurseService = dbL.CompanyDetailOperationNurseServices.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newOpNurseService As New List(Of CompanyGroupOperationNurseService)
            For Each item In lstOpNurseService
                Dim ins As New CompanyGroupOperationNurseService()
                newOpNurseService.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .PositionID = item.PositionID
                    .PositionName = item.PositionName
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName

                    .ExecuteDate = item.ExecuteDate
                    .ServiceName = item.ServiceName
                    .CustName = item.CustName
                    .OrderNum = item.OrderNum
                    .Unit = item.Unit
                    .UnitPrice = item.UnitPrice
                    .Qty = item.Qty
                    .IsReviewed = item.IsReviewed
                    .Bonus = item.Bonus

                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                End With
            Next

            'Operation Detail Practitioner Service
            Dim lstOpPractitionerService = dbL.CompanyDetailOperationPractitionerServices.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newOpPractitionerService As New List(Of CompanyGroupOperationPractitionerService)
            For Each item In lstOpPractitionerService
                Dim ins As New CompanyGroupOperationPractitionerService()
                newOpPractitionerService.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .PositionID = item.PositionID
                    .PositionName = item.PositionName
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName

                    .ExecuteDate = item.ExecuteDate
                    .ServiceName = item.ServiceName
                    .CustName = item.CustName
                    .OrderNum = item.OrderNum
                    .Unit = item.Unit
                    .UnitPrice = item.UnitPrice
                    .Qty = item.Qty
                    .IsReviewed = item.IsReviewed
                    .Bonus = item.Bonus

                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                End With
            Next


            'CompanySummarySurgery
            Dim lstSurg = dbL.CompanySummarySurgeries.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newSurg As New List(Of CompanyGroupSurgery)
            For Each item In lstSurg
                Dim ins As New CompanyGroupSurgery()
                newSurg.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName
                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                    .Bonus = item.Bonus
                    .ServiceHours = item.ServiceHours
                    .WeighRate = item.WeighRate
                    .BoardMonths = item.BoardMonths
                    .Memo = item.Memo
                End With
            Next

            'CompanySummaryAnesthesia
            Dim lstAnes = dbL.CompanySummaryAnesthesias.Where(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            Dim newAnes As New List(Of CompanyGroupAnesthesia)
            For Each item In lstAnes
                Dim ins As New CompanyGroupAnesthesia()
                newAnes.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = item.ReportYear
                    .ReportMonth = item.ReportMonth
                    .EmpID = item.EmpID
                    .EmpName = item.EmpName
                    .CreateDate = item.CreateDate
                    .CreateUser = item.CreateUser
                    .ExecuteDate = item.ExecuteDate
                    .CustName = item.CustName
                    .OrderNum = item.OrderNum
                    .ItemName = item.ItemName
                    .AnesthesiaFee = item.AnesthesiaFee
                End With
            Next


            Dim oldPerf = db.CompanyGroupPerformances.Where(Function(p) p.CompanyID = companyID AndAlso p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            If oldPerf.Count > 0 Then
                db.CompanyGroupPerformances.DeleteAllOnSubmit(oldPerf)
            End If
            Dim oldRerf = db.CompanyGroupReferrals.Where(Function(p) p.CompanyID = companyID AndAlso p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            If oldRerf.Count > 0 Then
                db.CompanyGroupReferrals.DeleteAllOnSubmit(oldRerf)
            End If
            Dim oldOp = db.CompanyGroupOperations.Where(Function(p) p.CompanyID = companyID AndAlso p.ReportYear = yr AndAlso p.ReportMonth = mon).ToList()
            If oldOp.Count > 0 Then
                db.CompanyGroupOperations.DeleteAllOnSubmit(oldOp)
            End If
            db.CompanyGroupOperationDoctors.DeleteAllOnSubmit(
                db.CompanyGroupOperationDoctors.Where(Function(p) _
                                                          p.CompanyID = companyID AndAlso
                                                          p.ReportYear = yr AndAlso
                                                          p.ReportMonth = mon)
                )
            db.CompanyGroupOperationNurseAssists.DeleteAllOnSubmit(
                db.CompanyGroupOperationNurseAssists.Where(Function(p) _
                                                               p.CompanyID = companyID AndAlso
                                                               p.ReportYear = yr AndAlso
                                                               p.ReportMonth = mon)
                )
            db.CompanyGroupOperationNurseServices.DeleteAllOnSubmit(
                db.CompanyGroupOperationNurseServices.Where(Function(p) _
                                                               p.CompanyID = companyID AndAlso
                                                               p.ReportYear = yr AndAlso
                                                               p.ReportMonth = mon)
                )
            db.CompanyGroupOperationPractitionerServices.DeleteAllOnSubmit(
                db.CompanyGroupOperationPractitionerServices.Where(Function(p) _
                                                               p.CompanyID = companyID AndAlso
                                                               p.ReportYear = yr AndAlso
                                                               p.ReportMonth = mon)
                )

            db.CompanyGroupSurgeries.DeleteAllOnSubmit(
                db.CompanyGroupSurgeries.Where(Function(p) _
                                                               p.CompanyID = companyID AndAlso
                                                               p.ReportYear = yr AndAlso
                                                               p.ReportMonth = mon)
                )
            db.CompanyGroupAnesthesias.DeleteAllOnSubmit(
                db.CompanyGroupAnesthesias.Where(Function(p) _
                                                               p.CompanyID = companyID AndAlso
                                                               p.ReportYear = yr AndAlso
                                                               p.ReportMonth = mon)
                )





            'db.SubmitChanges()
            db.CompanyGroupPerformances.InsertAllOnSubmit(newPerf)
            'db.SubmitChanges()
            db.CompanyGroupReferrals.InsertAllOnSubmit(newRerf)
            'db.SubmitChanges()
            db.CompanyGroupOperations.InsertAllOnSubmit(newOp)
            'db.SubmitChanges()
            db.CompanyGroupOperationDoctors.InsertAllOnSubmit(newOpDoctor)
            'db.SubmitChanges()
            db.CompanyGroupOperationNurseAssists.InsertAllOnSubmit(newOpNurseAssist)
            'db.SubmitChanges()
            db.CompanyGroupOperationNurseServices.InsertAllOnSubmit(newOpNurseService)
            'db.SubmitChanges()
            db.CompanyGroupOperationPractitionerServices.InsertAllOnSubmit(newOpPractitionerService)

            'Surgery
            db.CompanyGroupSurgeries.InsertAllOnSubmit(newSurg)
            'Anesthesia
            db.CompanyGroupAnesthesias.InsertAllOnSubmit(newAnes)

            'Employee
            Dim svrDate = Factory.ServerDateTime
            Dim currentYear = svrDate.Year
            Dim currentMonth = svrDate.Month
            Dim preYear = svrDate.AddMonths(-1).Year
            Dim preMonth = svrDate.AddMonths(-1).Month

            'If (currentYear = yr AndAlso currentMonth = mon) = True OrElse
            '    (preYear = yr AndAlso preMonth = mon) = True Then

            Dim sb As New StringBuilder()
            sb.Append(" SELECT e.* FROM empp010 e ")
            sb.Append(" WHERE account_disabled = 0 ")
            sb.Append(" AND EXISTS(SELECT * FROM sec_EmpInPosition se ")
            sb.Append(" JOIN sec_Position p ON p.position_id = se.position_id ")
            sb.Append(" WHERE p.position = '醫生' AND se.emp_id = e.emp_id) ")
            Dim lstDoctor = Factory.SQLtoLinqCollection(Of empp010)(sb.ToString(), dbL.Connection.ConnectionString)

            sb.Clear()
            sb.Append(" SELECT e.* FROM empp010 e ")
            sb.Append(" WHERE account_disabled = 0 ")
            sb.Append(" AND NOT EXISTS(SELECT * FROM sec_EmpInPosition se ")
            sb.Append(" JOIN sec_Position p ON p.position_id = se.position_id ")
            sb.Append(" WHERE p.position = '醫生' AND se.emp_id = e.emp_id) ")
            Dim lstEmployee = Factory.SQLtoLinqCollection(Of empp010)(sb.ToString(), dbL.Connection.ConnectionString)



            Dim newEmpList As New List(Of CompanyGroupEmployee)
            For Each item In lstDoctor
                Dim ins As New CompanyGroupEmployee()
                newEmpList.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = yr
                    .ReportMonth = mon
                    .EmpID = item.emp_id
                    .EmpName = item.emp_name
                    .Position = "醫師"
                    .CompanyName = item.CompanyName
                    .HealthcarePremium = item.HealthcarePremium
                    If Not item.IncomeFileRatio.HasValue Then
                        item.IncomeFileRatio = 100
                    End If
                    .IncomeFileRatio = item.IncomeFileRatio
                    .IncomeTaxWithheldRatio = item.IncomeTaxWithheldRatio
                    .HealthInsuranceWithheldRatio = item.HealthInsuranceWithheldRatio
                    .Salary = item.salary
                    .IncomeTaxType = item.IncomeTaxType
                    .PremiumType = item.PremiumType
                    .GuaranteeSalary = item.GuaranteeSalary
                    If Not item.BonusRatio.HasValue Then
                        item.BonusRatio = 100
                    End If
                    .BonusRatio = item.BonusRatio
                End With
            Next

            For Each item In lstEmployee
                Dim ins As New CompanyGroupEmployee()
                newEmpList.Add(ins)
                With ins
                    .Pkey = Guid.NewGuid()
                    .CompanyID = companyID
                    .ReportYear = yr
                    .ReportMonth = mon
                    .EmpID = item.emp_id
                    .EmpName = item.emp_name
                    .Position = "員工"
                    .CompanyName = item.CompanyName
                    .HealthcarePremium = item.HealthcarePremium
                    .IncomeFileRatio = item.IncomeFileRatio
                    .IncomeTaxWithheldRatio = item.IncomeTaxWithheldRatio
                    .HealthInsuranceWithheldRatio = item.HealthInsuranceWithheldRatio
                    .Salary = item.salary
                    .IncomeTaxType = item.IncomeTaxType
                    .PremiumType = item.PremiumType
                End With
            Next

            db.CompanyGroupEmployees.DeleteAllOnSubmit(
                    db.CompanyGroupEmployees.Where(Function(p) _
                                                                   p.CompanyID = companyID AndAlso
                                                                   p.ReportYear = yr AndAlso
                                                                   p.ReportMonth = mon)
                    )
            'db.SubmitChanges()
            db.CompanyGroupEmployees.InsertAllOnSubmit(newEmpList)
            db.SubmitChanges()

            'update current year/month
            Dim currYear = svrDate.Year
            Dim currMonth = svrDate.Month
            If Not (yr = currentYear AndAlso mon = currMonth) Then
                db.CompanyGroupEmployees.DeleteAllOnSubmit(
                        db.CompanyGroupEmployees.Where(Function(p) _
                                                                       p.CompanyID = companyID AndAlso
                                                                       p.ReportYear = currYear AndAlso
                                                                       p.ReportMonth = currMonth)
                        )
                'db.SubmitChanges()
                Dim newEmpList1 As New List(Of CompanyGroupEmployee)
                For Each item In newEmpList
                    Dim ins As CompanyGroupEmployee = Factory.CopyClass(Of CompanyGroupEmployee)(item)
                    ins.Pkey = Guid.NewGuid
                    ins.ReportYear = currYear
                    ins.ReportMonth = currMonth
                    newEmpList1.Add(ins)
                Next
                db.CompanyGroupEmployees.InsertAllOnSubmit(newEmpList1)
                db.SubmitChanges()
            End If
            'End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If dbL IsNot Nothing Then
                If dbL.Connection.State = ConnectionState.Open Then
                    dbL.Connection.Close()
                End If
            End If

            If db IsNot Nothing Then
                If db.Connection.State = ConnectionState.Open Then
                    db.Connection.Close()
                End If
            End If
        End Try

        Return rs

    End Function

    Public Function UpdateCompanyGroupAccumulation(accuList As List(Of CompanyGroupAccumulation)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)

                For Each item In accuList
                    Dim sender As CompanyGroupAccumulation = item
                    Dim reportYear = sender.ReportYear
                    Dim reportMonth = sender.ReportMonth
                    Dim companyName = sender.CompanyName
                    Dim empID = sender.EmpID
                    Dim accu = db.CompanyGroupAccumulations.FirstOrDefault(Function(p) p.ReportYear = reportYear AndAlso
                                                                     p.ReportMonth = reportMonth AndAlso
                                                                     p.CompanyName = companyName AndAlso
                                                                     p.EmpID = empID)

                    If accu IsNot Nothing Then
                        With accu
                            .PreBalance = sender.PreBalance
                            .PreTaxAdjust = sender.PreTaxAdjust
                            .Balance = sender.Balance
                            .Salary = sender.Salary
                            .InsuranceAmount = sender.InsuranceAmount
                            .CreateUser = sender.CreateUser
                            .CreateDate = sender.CreateDate
                        End With
                    Else
                        db.CompanyGroupAccumulations.InsertOnSubmit(sender)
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

    Function GetIncomeTaxTable() As List(Of Ent_IncomeTaxTable)
        Dim rs As New List(Of Ent_IncomeTaxTable)

        Dim svrDate = Factory.ServerDateTime
        Dim taxYear As Integer? = Nothing
        Dim taxMonth As Integer? = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lastRow = db.Ent_IncomeTaxTables.OrderByDescending(Function(p) p.UpdateDate).FirstOrDefault
            If lastRow IsNot Nothing Then
                taxYear = lastRow.TaxYear
                taxMonth = lastRow.TaxMonth
            End If

            If taxYear.HasValue Then
                rs = db.Ent_IncomeTaxTables.Where(Function(p) p.TaxYear = taxYear AndAlso p.TaxMonth = taxMonth).ToList()
            End If
        End Using
        Return rs
    End Function

    Function GetIncomeTaxTable(reportYear As Integer, reportMonth As Integer) As List(Of Ent_IncomeTaxTable)
        Dim rs As New List(Of Ent_IncomeTaxTable)

        Dim svrDate = Factory.ServerDateTime
        Dim currentMonth As New Date(reportYear, reportMonth, 1)
        currentMonth = currentMonth.AddMonths(1).AddDays(-1)
        Dim taxYear As Integer? = Nothing, taxMonth As Integer? = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lastRow = db.Ent_IncomeTaxTables.Where(Function(p) p.UpdateDate.Date <= currentMonth).OrderByDescending(Function(p) New Date(p.TaxYear, p.TaxMonth, 1)).FirstOrDefault
            If lastRow IsNot Nothing Then
                taxYear = lastRow.TaxYear
                taxMonth = lastRow.TaxMonth
            Else
                lastRow = db.Ent_IncomeTaxTables.Where(Function(p) p.UpdateDate.Date > currentMonth).OrderBy(Function(p) New Date(p.TaxYear, p.TaxMonth, 1)).FirstOrDefault
                If lastRow IsNot Nothing Then
                    taxYear = lastRow.TaxYear
                    taxMonth = lastRow.TaxMonth
                End If
            End If

            If taxYear.HasValue Then
                rs = db.Ent_IncomeTaxTables.Where(Function(p) p.TaxYear = taxYear AndAlso p.TaxMonth = taxMonth).ToList()
            End If
        End Using
        Return rs
    End Function

    Function GetIncomeTaxTable_ov(vkey As Guid) As List(Of Ent_IncomeTaxTable_ov)
        Dim rs As New List(Of Ent_IncomeTaxTable_ov)
        Using db As New BeautyDCDataContext(ConnStr)
            rs = db.Ent_IncomeTaxTable_ovs.Where(Function(p) p.Vkey = vkey).ToList()
        End Using
        Return rs
    End Function

    Function UpdateIncomeTaxTable(sender As List(Of Ent_IncomeTaxTable)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = Factory.ServerDateTime
            Using db As New BeautyDCDataContext(ConnStr)

                Dim taxYear As Integer = svrDate.Year
                Dim taxMonth As Integer = svrDate.Month
                Dim qry = db.Ent_IncomeTaxTables.Where(Function(p) p.TaxYear = taxYear AndAlso p.TaxMonth = taxMonth)
                If qry.Count > 0 Then
                    db.Ent_IncomeTaxTables.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.Ent_IncomeTaxTables.InsertAllOnSubmit(sender)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Sub DeleteCompanygroupAccumulation(reportYear As Integer, reportMonth As Integer)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.CompanyGroupAccumulations.Where(Function(p) p.ReportYear = reportYear AndAlso p.ReportMonth = reportMonth).ToList
            db.CompanyGroupAccumulations.DeleteAllOnSubmit(qry)
            db.SubmitChanges()
        End Using
    End Sub

    Function GetGroupReportLock(reportType As String, yr As Integer, mon As Integer) As List(Of CompanyGroupReportLock)
        Dim retVal As List(Of CompanyGroupReportLock) = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupReportLocks.Where(Function(p) p.ReportType = reportType AndAlso
                                                          p.ReportYear = yr AndAlso
                                                 p.ReportMonth = mon).ToList()
        End Using


        Return retVal
    End Function

    Function GetClinicReportLocks(reportType As String, yr As Integer, mon As Integer) As List(Of CompanySummaryReportLock)
        Dim retVal As New List(Of CompanySummaryReportLock)
        For i As Integer = 1 To 3
            Dim cnn As String = Factory.ConnStr(i)
            Dim qry As CompanySummaryReportLock
            Using db As New BeautyDCDataContext(cnn)
                qry = db.CompanySummaryReportLocks.FirstOrDefault(Function(p) p.ReportType = reportType AndAlso
                                                              p.ReportYear = yr AndAlso
                                                     p.ReportMonth = mon)
                If qry Is Nothing Then
                    qry = New CompanySummaryReportLock
                    qry.pkey = Guid.NewGuid
                    qry.ReportYear = yr
                    qry.ReportMonth = mon
                    qry.IsLocked = False
                    qry.ReportType = reportType
                End If
                qry.CompanyID = i
                retVal.Add(qry)
            End Using
        Next
        Return retVal
    End Function

    Public Function LoadOptimalVersions() As List(Of CompanyGroupOptimalVersion)
        Dim retVal As New List(Of CompanyGroupOptimalVersion)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanyGroupOptimalVersions.ToList()
        End Using

        Return retVal
    End Function

    Public Function SaveOptimalVersion(sender As CompanyGroupOptimalVersion) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim yr As Integer = sender.ReportYear
        Dim mon As Integer = sender.ReportMonth
        Dim vkey As Guid = Guid.NewGuid
        sender.Vkey = vkey

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.CompanyGroupOptimalVersions.FirstOrDefault(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon)
                If qry Is Nothing Then
                    qry = New CompanyGroupOptimalVersion
                    qry.Pkey = sender.Pkey
                    qry.ReportMonth = sender.ReportMonth
                    qry.ReportYear = sender.ReportYear
                    db.CompanyGroupOptimalVersions.InsertOnSubmit(qry)
                End If
                qry.Vkey = vkey
                qry.UpdateUser = sender.UpdateUser
                qry.UpdateDate = sender.UpdateDate

                db.SubmitChanges()
                db.sp_SaveCompanyGroupOptimalVersion(yr, mon, vkey)
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function DeleteOptimalVersion(sender As CompanyGroupOptimalVersion) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim yr As Integer = sender.ReportYear
        Dim mon As Integer = sender.ReportMonth
        Dim vkey As Guid = sender.Vkey
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.CompanyGroupOptimalVersions.FirstOrDefault(Function(p) p.ReportYear = yr AndAlso p.ReportMonth = mon)
                If qry IsNot Nothing Then
                    db.CompanyGroupOptimalVersions.DeleteOnSubmit(qry)
                    db.SubmitChanges()

                    Dim sb As New StringBuilder()
                    sb.Append(" DECLARE @Vkey UNIQUEIDENTIFIER ")
                    sb.Append(String.Format(" SET @Vkey = '{0}' ", vkey.ToString()))
                    sb.Append(" DELETE From CompanyGroupPerformance_ov Where Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupReferral_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupOperation_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupOperationDoctor_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupDoctorBonusKeeps_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupKeep_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupKeepDescription_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupSetting_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupEmployee_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupAll_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM CompanyGroupAccumulation_ov WHERE Vkey = @Vkey ")
                    sb.Append(" DELETE FROM Ent_IncomeTaxTable_ov WHERE Vkey = @Vkey ")
                    db.ExecuteCommand(sb.ToString())
                    db.SubmitChanges()

                Else
                    Throw New Exception("找不到指定版本")
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function
End Class
