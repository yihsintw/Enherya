Imports System.Text
Imports BeautyDAL

Public Class CustInqFactory
    Dim InqConnStr As String
    Dim _db As BeautyDAL.BeautyDCDataContext
    Shared _instance As CustInqFactory = Nothing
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
    Public Shared Function Instance() As CustInqFactory
        If _instance Is Nothing Then
            _instance = New CustInqFactory()
        End If
        '_instance.InitDB()
        Return _instance
    End Function

    Public Function GetCustomerDailyInquery(editorName As String, dateFrom As Date, dateEnd As Date) As List(Of CustomerDailyInquery)
        Dim retVal As List(Of CustomerDailyInquery)
        Using db As New BeautyDCDataContext(ConnStr)
            If editorName <> "全部" Then
                retVal = db.CustomerDailyInqueries.Where(Function(p) p.EditorName = editorName AndAlso
                                                         p.InqueryDate >= dateFrom AndAlso
                                                         p.InqueryDate <= dateEnd).ToList()
            Else
                retVal = db.CustomerDailyInqueries.Where(Function(p) p.InqueryDate >= dateFrom AndAlso
                                                         p.InqueryDate <= dateEnd).ToList()
            End If

        End Using
        Return retVal
    End Function

    Public Function GetCustomerMonthInquery(editorName As String, yr As Integer, mon As Integer) As List(Of CustomerDailyInquery)
        Dim retVal As List(Of CustomerDailyInquery)
        Using db As New BeautyDCDataContext(ConnStr)
            If editorName <> "全部" Then
                retVal = db.CustomerDailyInqueries.Where(Function(p) p.EditorName = editorName AndAlso
                                                         p.InqueryDate.Year = yr AndAlso
                                                         p.InqueryDate.Month = mon).ToList()
            Else
                retVal = db.CustomerDailyInqueries.Where(Function(p) p.InqueryDate.Year = yr AndAlso
                                                         p.InqueryDate.Month = mon).ToList()
            End If

        End Using
        Return retVal
    End Function

    Public Function GetClinicMonthlyDistribution(yr As Integer, mon As Integer, itemName As String, Optional inqueryType As String = "I") As List(Of CustomerDistribution)
        Dim retVal As List(Of CustomerDistribution)
        Dim sb As New StringBuilder
        sb.Append(" SELECT d.*,c.InqueryDate,c.SourceName, c.ItemName ")
        'sb.Append(" , cust.cust_id As CustID, ")
        'sb.Append(" cust.create_date As CreateDate, ")
        'sb.Append(" cust.FromEditorName ")
        sb.Append(" From CustomerDailyInquery c ")
        sb.Append(" Join CustomerDistribution d ON d.InqueryKey = c.InqueryKey ")
        'sb.Append(" LEFT Join customer cust ON cust.cust_name = d.CustName And ISNULL(cust.FromEditor,0) = 1 And cust.FromEditorName = d.EditorName ")
        'sb.Append(" LEFT Join customer cust ON cust.cust_name = d.CustName  ")
        sb.Append(" WHERE 1=1 ")
        Select Case inqueryType
            Case "S"
                sb.Append(String.Format(" And Year(d.ScheduleDate) = {0} ", yr))
                sb.Append(String.Format(" And MONTH(d.ScheduleDate) = {0} ", mon))
            Case Else
                sb.Append(String.Format(" And YEAR(c.InqueryDate) = {0} ", yr))
                sb.Append(String.Format(" And MONTH(c.InqueryDate) = {0} ", mon))
        End Select

        If itemName <> "全部" Then
            sb.Append(String.Format(" And c.ItemName = '{0}' ", itemName))
        End If
        Select Case inqueryType
            Case "S"
                sb.Append(" ORDER BY d.ScheduleDate ")
            Case Else
                sb.Append(" ORDER BY c.InqueryDate ")
        End Select

        retVal = Factory.SQLtoLinqCollection(Of CustomerDistribution)(sb.ToString, ConnStr)
        Dim custNames = retVal.Select(Function(c) c.CustName).Distinct().ToList()
        Dim custList As List(Of customer) = CustFactory.instance.GetCustomerListByCustomerNames(custNames)
        For Each item In retVal
            Dim inqueryName As String = Trim(item.CustName & "").ToUpper()
            Dim cust = custList.FirstOrDefault(Function(c) Trim(c.cust_name & "").ToUpper() = inqueryName)
            If cust IsNot Nothing Then
                item.CustID = cust.cust_id
                item.CreateDate = cust.create_date
                item.FromEditorName = cust.FromEditorName
            End If
        Next


        Return retVal.OrderBy(Function(p) p.InqueryDate).ToList()
    End Function

    Public Function GetCustomerMonthDistributions(editorName As String, yr As Integer, mon As Integer, Optional inqueryType As String = "I") As List(Of CustomerDistribution)
        Dim retVal As New List(Of CustomerDistribution)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT d.*, c.ItemName FROM CustomerDailyInquery c ")
        sb.Append(" JOIN CustomerDistribution d ON d.InqueryKey = c.InqueryKey ")
        Select Case inqueryType
            Case "S"
                sb.Append(String.Format(" WHERE YEAR(d.ScheduleDate) = {0} ", yr))
                sb.Append(String.Format(" And MONTH(d.ScheduleDate) = {0} ", mon))
            Case Else
                sb.Append(String.Format(" WHERE YEAR(c.InqueryDate) = {0} ", yr))
                sb.Append(String.Format(" And MONTH(c.InqueryDate) = {0} ", mon))
        End Select
        If editorName <> "全部" Then
            sb.Append(String.Format(" And c.EditorName = '{0}' ", editorName))
        End If

        Select Case inqueryType
            Case "S"
                sb.Append(" ORDER BY d.ScheduleDate ")
            Case Else
                sb.Append(" ORDER BY c.InqueryDate ")
        End Select

        retVal = Factory.SQLtoLinqCollection(Of CustomerDistribution)(sb.ToString(), ConnStr)

        Return retVal
    End Function

    Public Function GetInquerySourceList() As List(Of CustomerDailyInquerySource)
        Dim retVal As List(Of CustomerDailyInquerySource)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CustomerDailyInquerySources.ToList()
        End Using
        Return retVal.OrderBy(Function(p) p.SortBy).ToList()
    End Function

    Public Function GetInqueryItemList() As List(Of CustomerDailyInqueryItem)
        Dim retVal As List(Of CustomerDailyInqueryItem)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 120
            retVal = db.CustomerDailyInqueryItems.ToListWithNoLock()

        End Using
        Return retVal.OrderBy(Function(p) p.SortBy).ToList()
    End Function

    Public Function UpdateInquery(sender As CustomerDailyInquery) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey = sender.InqueryKey
            Dim totalCustomer = sender.TotalCustomer

            Using db As New BeautyDCDataContext(ConnStr)
                Dim inq = db.CustomerDailyInqueries.FirstOrDefault(Function(p) p.InqueryKey = pkey)
                Dim inqueryKey = sender.InqueryKey
                If inq IsNot Nothing Then
                    inq.TotalCustomer = sender.TotalCustomer
                Else
                    inq = New CustomerDailyInquery()
                    db.CustomerDailyInqueries.InsertOnSubmit(inq)
                    inq.InqueryKey = pkey
                    inq.InqueryDate = sender.InqueryDate
                    inq.SourceName = sender.SourceName
                    inq.ItemName = sender.ItemName
                    inq.EmpID = sender.EmpID
                    inq.EmpName = sender.EmpName
                    inq.EditorName = sender.EditorName
                    inq.TotalCustomer = sender.TotalCustomer
                End If
                inq.UpdateDate = sender.UpdateDate

                'If Not db.CustomerDailyInqueryAreas.Where(Function(f) f.InqueryKey = pkey).Any Then
                '    Dim instArea = New CustomerDailyInqueryArea() With {.InqueryKey = inqueryKey, .CountryName = "台灣", .CityName = "全區", .CustomerNumber = totalCustomer}
                '    db.CustomerDailyInqueryAreas.InsertOnSubmit(instArea)
                'End If
                db.SubmitChanges()

            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function DeleteInquery(empID As String, inqueryDate As Date) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim lst = db.CustomerDailyInqueries.Where(Function(p) p.EmpID = empID AndAlso p.InqueryDate = inqueryDate).ToList
                db.CustomerDailyInqueries.DeleteAllOnSubmit(lst)
                db.SubmitChanges()

                'rs = InitialInquery(empID, inqueryDate)
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function InitialInquery(empID As String, inqueryDate As Date, inqueryList As List(Of CustomerDailyInquery)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.CustomerDailyInqueries.Where(Function(p) p.EmpID = empID AndAlso p.InqueryDate = inqueryDate).ToList()
                db.CustomerDailyInqueries.DeleteAllOnSubmit(qry)
                db.CustomerDailyInqueries.InsertAllOnSubmit(inqueryList)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function InitialInquery(empID As String, inqueryDate As Date) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = Factory.ServerDateTime
            Dim inqueryList As New List(Of CustomerDailyInquery)

            Dim ItemList = GetInqueryItemList()
            Dim SourceList = GetInquerySourceList()
            Dim EmpName As String = ""
            Using db As New BeautyDCDataContext(ConnStr)
                Dim emp = db.empp010s.FirstOrDefault(Function(p) p.emp_id = empID)
                If emp IsNot Nothing Then
                    EmpName = emp.emp_name
                End If

                For i As Integer = 0 To ItemList.Count - 1
                    Dim itemName = ItemList(i).ItemName
                    For Each item In SourceList
                        Dim sourceName = item.SourceName

                        Dim dc As New CustomerDailyInquery With {
                        .EmpID = empID,
                        .EmpName = EmpName,
                        .InqueryKey = Guid.NewGuid,
                        .SourceName = sourceName,
                        .ItemName = itemName,
                        .InqueryDate = inqueryDate,
                        .UpdateDate = svrDate,
                        .TotalCustomer = 0
                        }

                        inqueryList.Add(dc)
                    Next
                Next

                db.CustomerDailyInqueries.InsertAllOnSubmit(inqueryList)
                db.SubmitChanges()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function GetInqueryArea(inqueryKey As Guid) As List(Of CustomerDailyInqueryArea)
        Dim retVal As List(Of CustomerDailyInqueryArea)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CustomerDailyInqueryAreas.Where(Function(p) p.InqueryKey = inqueryKey).ToList()
            'If retVal.Count = 0 Then
            '    Dim dc = db.CustomerDailyInqueries.FirstOrDefault(Function(p) p.InqueryKey = inqueryKey)
            '    If dc IsNot Nothing Then
            '        Dim totalCustomer = dc.TotalCustomer
            '        Dim instArea = New CustomerDailyInqueryArea() With {.InqueryKey = inqueryKey, .CountryName = "台灣", .CityName = "全區", .CustomerNumber = totalCustomer}
            '        db.CustomerDailyInqueryAreas.InsertOnSubmit(instArea)
            '        retVal.Add(instArea)
            '        db.SubmitChanges()
            '    End If

            'End If
        End Using

        For Each item In retVal
            item.RecordState = BaseBeauty.enuRecordState.None
        Next
        Return retVal
    End Function
    Public Function GetDistributionList(inqueryKey As Guid, countryName As String, cityName As String) As List(Of CustomerDistribution)
        Dim retVal As List(Of CustomerDistribution)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT A.*, B.company_name As CompanyName FROM CustomerDistribution A ")
            sb.Append(" LEFT JOIN company_branch B on B.company_id = a.CompanyID ")
            sb.Append(String.Format(" WHERE a.InqueryKey = '{0}' ", inqueryKey.ToString()))
            sb.Append(String.Format(" AND a.CountryName = '{0}' ", countryName))
            sb.Append(String.Format(" AND a.CityName = '{0}' ", cityName))

            retVal = Factory.SQLtoLinqCollection(Of CustomerDistribution)(sb.ToString(), ConnStr)
        End Using
        Return retVal
    End Function

    Public Function GetCompanyBranches() As List(Of company_branch)
        Dim retVal As List(Of company_branch)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim excId As Integer() = {101, 4}
            retVal = db.company_branches.Where(Function(p) Not excId.Contains(p.company_id)).ToList()
        End Using
        Return retVal
    End Function

    Public Function UpdateCustomerDistribution(sender As CustomerDistribution) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim distKey = sender.DistKey
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.CustomerDistributions.FirstOrDefault(Function(p) p.DistKey = distKey)
                        If qry IsNot Nothing Then
                            db.CustomerDistributions.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                        db.CustomerDistributions.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.CustomerDistributions.FirstOrDefault(Function(p) p.DistKey = distKey)
                        If qry IsNot Nothing Then
                            db.CustomerDistributions.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                End Select

            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Function GetCustomerDistributions(dateFrom As Date?, dateEnd As Date?) As List(Of v_CustomerDistribution)
        Dim retVal As New List(Of v_CustomerDistribution)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim companyID = SysInfo.CompanyInfo.store_id
                If dateFrom.HasValue Then
                    retVal = db.v_CustomerDistributions.Where(Function(f) f.CompanyID = companyID AndAlso f.InqueryDate >= dateFrom AndAlso f.InqueryDate <= dateEnd).ToList()
                Else
                    retVal = db.v_CustomerDistributions.Where(Function(f) f.CompanyID = companyID AndAlso f.InqueryDate <= dateEnd).ToList()
                End If


                For Each item In retVal
                    Dim custName = item.CustName
                    Dim inqueryDate = item.InqueryDate
                    Dim apt = ScheduleFactory.GetAppointmentByCustName(custName, inqueryDate)
                    If apt IsNot Nothing Then
                        item.CustID = apt.cust_id
                        item.HasApt = True
                        item.Checkout = apt.CheckOut
                        item.CheckoutDatetime = apt.CheckOutDateTime
                        item.AppoitmentStartDateTime = apt.StartDateTime
                        item.Assignee = apt.emp_name
                    End If
                Next
            End Using
        Catch ex As Exception

        End Try
        Return retVal.OrderBy(Function(f) f.InqueryDate).ToList()
    End Function

    Public Function UpdateComment(distKey As Guid, comment As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.CustomerDistributions.FirstOrDefault(Function(c) c.DistKey = distKey)
                If qry IsNot Nothing Then
                    qry.Comment = comment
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

    Public Function GetSourceCountries() As List(Of CustomerDailyInquerySourceCountry)
        Dim retVal As New List(Of CustomerDailyInquerySourceCountry)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CustomerDailyInquerySourceCountries.ToList()
        End Using
        Return retVal
    End Function

    Public Function GetSourceCities() As List(Of CustomerDailyInquerySourceCity)
        Dim retVal As New List(Of CustomerDailyInquerySourceCity)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CustomerDailyInquerySourceCities.ToList()
        End Using
        Return retVal
    End Function

    Public Function UpdateCustomerDailyInqueryArea(dc As CustomerDailyInqueryArea) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim inqueryKey = dc.InqueryKey
                Dim countryName = dc.CountryName
                Dim cityName = dc.CityName
                Dim qry = db.CustomerDailyInqueryAreas.FirstOrDefault(Function(p) p.InqueryKey = inqueryKey AndAlso p.CountryName = countryName AndAlso p.CityName = cityName)
                Select Case dc.RecordState
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry1 = db.CustomerDistributions.Where(Function(p) p.InqueryKey = inqueryKey AndAlso p.CountryName = countryName AndAlso p.CityName = cityName).ToList
                        If qry1.Count > 0 Then
                            db.CustomerDistributions.DeleteAllOnSubmit(qry1)
                            db.SubmitChanges()
                        End If
                        If qry IsNot Nothing Then
                            db.CustomerDailyInqueryAreas.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Inserted
                        If qry IsNot Nothing Then
                            db.CustomerDailyInqueryAreas.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                        db.CustomerDailyInqueryAreas.InsertOnSubmit(dc)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Modified
                        If qry IsNot Nothing Then
                            'qry.CountryName = dc.CountryName
                            'qry.CityName = dc.CityName
                            qry.CustomerNumber = dc.CustomerNumber
                            db.SubmitChanges()
                        End If
                End Select
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function UpdateSource(sender As CustomerDailyInquerySource) As ReturnStatus
        Dim rs As New ReturnStatus

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim sourceName = sender.SourceName
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.CustomerDailyInquerySources.FirstOrDefault(Function(p) p.SourceName = sourceName)
                        If qry IsNot Nothing Then
                            Throw New Exception("項目己經存在")
                        End If
                        db.CustomerDailyInquerySources.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.CustomerDailyInquerySources.FirstOrDefault(Function(p) p.SourceName = sourceName)
                        If qry IsNot Nothing Then
                            db.CustomerDailyInquerySources.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = db.CustomerDailyInquerySources.FirstOrDefault(Function(p) p.SourceName = sourceName)
                        If qry IsNot Nothing Then
                            qry.SortBy = sender.SortBy
                            db.SubmitChanges()
                        Else
                            Throw New Exception("項目不存在")
                        End If
                End Select
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function UpdateItem(sender As CustomerDailyInqueryItem) As ReturnStatus
        Dim rs As New ReturnStatus

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim itemName = sender.ItemName
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.CustomerDailyInqueryItems.FirstOrDefault(Function(p) p.ItemName = itemName)
                        If qry IsNot Nothing Then
                            Throw New Exception("項目己經存在")
                        End If
                        db.CustomerDailyInqueryItems.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.CustomerDailyInqueryItems.FirstOrDefault(Function(p) p.ItemName = itemName)
                        If qry IsNot Nothing Then
                            db.CustomerDailyInqueryItems.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = db.CustomerDailyInqueryItems.FirstOrDefault(Function(p) p.ItemName = itemName)
                        If qry IsNot Nothing Then
                            qry.SortBy = sender.SortBy
                            db.SubmitChanges()
                        Else
                            Throw New Exception("項目不存在")
                        End If
                End Select
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function UpdateCountry(sender As CustomerDailyInquerySourceCountry) As ReturnStatus
        Dim rs As New ReturnStatus

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim countryName = sender.CountryName
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.CustomerDailyInquerySourceCountries.FirstOrDefault(Function(p) p.CountryName = countryName)
                        If qry IsNot Nothing Then
                            Throw New Exception("國家己經存在")
                        End If
                        db.CustomerDailyInquerySourceCountries.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.CustomerDailyInquerySourceCountries.FirstOrDefault(Function(p) p.CountryName = countryName)
                        If qry IsNot Nothing Then
                            db.CustomerDailyInquerySourceCountries.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Modified

                End Select
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function UpdateCity(sender As CustomerDailyInquerySourceCity) As ReturnStatus
        Dim rs As New ReturnStatus

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim countryName = sender.CountryName
                Dim cityName = sender.CityName

                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.CustomerDailyInquerySourceCities.FirstOrDefault(Function(p) p.CountryName = countryName AndAlso p.CityName = cityName)
                        If qry IsNot Nothing Then
                            Throw New Exception("城市地區己經存在")
                        End If
                        db.CustomerDailyInquerySourceCities.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.CustomerDailyInquerySourceCities.FirstOrDefault(Function(p) p.CountryName = countryName AndAlso p.CityName = cityName)
                        If qry IsNot Nothing Then
                            db.CustomerDailyInquerySourceCities.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Modified

                End Select
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function DeleteCities(senders As List(Of CustomerDailyInquerySourceCity)) As ReturnStatus
        Dim rs As New ReturnStatus

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each dc In senders
                    Dim countryName = dc.CountryName
                    Dim cityName = dc.CityName

                    Dim qry = db.CustomerDailyInquerySourceCities.FirstOrDefault(Function(p) p.CountryName = countryName AndAlso p.CityName = cityName)
                    If qry IsNot Nothing Then
                        db.CustomerDailyInquerySourceCities.DeleteOnSubmit(qry)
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

    Public Function UpdateInqueryCustName(distKey As Guid, custName As String) As ReturnStatus
        Dim rs As New ReturnStatus

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim dist = db.CustomerDistributions.FirstOrDefault(Function(p) p.DistKey = distKey)
                If dist IsNot Nothing Then
                    dist.CustName = custName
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

    Public Function GetClinicMonthlyDistributionStat(yr As Integer, mon As Integer, companyID As Integer) As List(Of CustomerDistributeStat)
        Dim retVal As New List(Of CustomerDistributeStat)

        Dim editorNames As New List(Of String)
        Dim itemNames As New List(Of String)

        Dim sb As New StringBuilder
        sb.Append(" SELECT d.*, c.ItemName FROM CustomerDistribution d ")
        sb.Append(" JOIN CustomerDailyInquery c ON c.InqueryKey = d.InqueryKey ")
        sb.Append(String.Format(" WHERE YEAR(c.InqueryDate) = {0} ", yr))
        sb.Append(String.Format(" AND MONTH(c.InqueryDate) = {0} ", mon))


        Dim inqList As List(Of CustomerDailyInquery)
        Dim distList As List(Of CustomerDistribution)
        Using db As New BeautyDCDataContext(ConnStr)
            inqList = db.CustomerDailyInqueries.Where(Function(p) p.InqueryDate.Year = yr AndAlso p.InqueryDate.Month = mon).ToList()
            distList = Factory.SQLtoLinqCollection(Of CustomerDistribution)(sb.ToString, ConnStr).ToList
        End Using

        Select Case companyID
            Case 0
            Case Else
                distList = distList.Where(Function(p) p.CompanyID = companyID).ToList()
        End Select

        Dim companyIDs = distList.Select(Function(p) p.CompanyID).Distinct().ToList()
        For Each compID In companyIDs
            Dim lst = distList.Where(Function(p) p.CompanyID = compID)
            Dim custNames = lst.Select(Function(p) p.CustName).Distinct().ToList()
            Dim cnStr = Factory.ConnStr(compID)
            Dim custList As List(Of customer)

            Using db As New BeautyDCDataContext(cnStr)
                Try
                    db.Connection.Open()
                Catch ex As Exception
                    Dim compName As String = ""
                    Select Case compID
                        Case 1
                            compName = "台北診所"
                        Case 2
                            compName = "高雄診所"
                        Case 3
                            compName = "台南診所"
                    End Select
                    Throw New Exception(String.Format("{0} 無法連線", compName))
                Finally
                    If db.Connection.State = ConnectionState.Open Then
                        db.Connection.Close()
                    End If
                End Try
                custList = db.customers.Where(Function(c) custNames.Contains(c.cust_name)).ToList()

                For Each item In lst
                    Dim inqueryName As String = Trim(item.CustName & "").ToUpper()
                    Dim cust = custList.FirstOrDefault(Function(c) Trim(c.cust_name & "").ToUpper() = inqueryName)
                    Dim scheduleDate = item.ScheduleDate
                    If cust IsNot Nothing Then
                        Dim custID = cust.cust_id
                        item.CustID = cust.cust_id
                        item.CreateDate = cust.create_date
                        item.FromEditorName = cust.FromEditorName
                        If Not String.IsNullOrEmpty(cust.FromEditorName) AndAlso item.EditorName = cust.FromEditorName Then
                            '到店
                            item.IsRegistered = True
                            '成交-只有當月或更晚的訂單日期>預約日期才列為成交
                            Dim orders = db.ord010s.Where(Function(p) p.cust_id = custID _
                                                              AndAlso p.create_date.Year = scheduleDate.Year _
                                                              AndAlso p.create_date.Month >= scheduleDate.Month).ToList()
                            If orders.Count > 0 Then
                                item.isSuccess = True
                                item.SaleAmount = orders.Sum(Function(o) o.payable_amount).Value
                            End If
                        End If
                    End If
                Next


            End Using

        Next



        editorNames = inqList.Select(Function(p) p.EditorName).Distinct().ToList()
        itemNames = inqList.Select(Function(p) p.ItemName).Distinct().ToList()

        '依小編
        For Each editorName As String In editorNames.OrderBy(Function(p) p).ToList()
            Dim ins As New CustomerDistributeStat
            ins.StatType = "1"
            ins.ItemName = editorName
            Dim inqueryList = inqList.Where(Function(p) p.EditorName = editorName).ToList()
            ins.InqueryNumber = inqueryList.Sum(Function(p) p.TotalCustomer)
            '配客
            Dim distEditorList = distList.Where(Function(p) p.EditorName = editorName).ToList()
            ins.DistributeNumber = distEditorList.Count()
            If ins.InqueryNumber > 0 Then
                ins.DistributePerc = Math.Round(ins.DistributeNumber / ins.InqueryNumber, 3)
            Else
                ins.DistributePerc = 0
            End If
            '到店
            Dim registeredList = distEditorList.Where(Function(p) p.IsRegistered).ToList()
            ins.RegisterNumber = registeredList.Count
            If ins.DistributeNumber > 0 Then
                ins.RegisterPerc = Math.Round(ins.RegisterNumber / ins.DistributeNumber, 3)
            End If
            '成交
            Dim successList = registeredList.Where(Function(p) p.isSuccess).ToList()
            ins.SuccessNumber = successList.Count
            If ins.RegisterNumber > 0 Then
                ins.SuccessPerc = Math.Round(ins.SuccessNumber / ins.RegisterNumber, 3)
            End If
            '成交銷售金額
            Dim saleAmount = successList.Sum(Function(p) p.SaleAmount)
            ins.SaleAmount = saleAmount

            retVal.Add(ins)
        Next

        '依項目
        For Each itemName In itemNames.OrderBy(Function(p) p).ToList()
            Dim ins As New CustomerDistributeStat
            ins.StatType = "2"
            ins.ItemName = itemName
            Dim inqueryList = inqList.Where(Function(p) p.ItemName = itemName).ToList()
            ins.InqueryNumber = inqueryList.Sum(Function(p) p.TotalCustomer)
            Dim distItemList = distList.Where(Function(p) p.ItemName = itemName).ToList()
            ins.DistributeNumber = distItemList.Count()

            If ins.InqueryNumber > 0 Then
                ins.DistributePerc = Math.Round(ins.DistributeNumber / ins.InqueryNumber, 3)
            Else
                ins.DistributePerc = 0
            End If
            '到店
            Dim registeredList = distItemList.Where(Function(p) p.IsRegistered).ToList()
            ins.RegisterNumber = registeredList.Count
            If ins.DistributeNumber > 0 Then
                ins.RegisterPerc = Math.Round(ins.RegisterNumber / ins.DistributeNumber, 3)
            End If
            '成交
            Dim successList = registeredList.Where(Function(p) p.isSuccess).ToList()
            ins.SuccessNumber = successList.Count
            If ins.RegisterNumber > 0 Then
                ins.SuccessPerc = Math.Round(ins.SuccessNumber / ins.RegisterNumber, 3)
            End If
            '成交銷售金額
            Dim saleAmount = successList.Sum(Function(p) p.SaleAmount)
            ins.SaleAmount = saleAmount
            retVal.Add(ins)
        Next

        Return retVal
    End Function

    Public Function Get到店客戶統計(dateFrom As Date,
                              dateEnd As Date,
                              createID As String,
                              editorName As String,
                              orderStatus As String,
                              Optional inqueryNames As List(Of String) = Nothing) As List(Of sp_GetCustomerDistributionCustomerDateRangeInputResult)

        Dim retVal As New List(Of sp_GetCustomerDistributionCustomerDateRangeInputResult)
        Dim lst = CustFactory.instance.GetCustomerDistributionCustomer(dateFrom, dateEnd, createID, editorName, orderStatus)
        Dim customerInputList As New List(Of CustomerDistributionCustomerInput)
        Dim tokenID As Guid = Guid.NewGuid
        Dim companyID = SysInfo.CompanyInfo.store_id

        For Each item In lst
            Dim ins As New CustomerDistributionCustomerInput
            ins.Pkey = Guid.NewGuid
            ins.TokenID = tokenID
            ins.CompanyID = companyID
            ins.CustID = item.CustID
            ins.CustName = item.CustName
            ins.CustomerCreateID = item.CustomerCreateID
            ins.CustomerCreateUser = item.CustomerCreateUser
            ins.CustomerCreateDate = item.CustomerCreateDate

            ins.OrderCreateID = item.OrderCreateID
            ins.OrderCreateUser = item.OrderCreateUser
            ins.OrderDate = item.OrderDate

            ins.OrderNum = item.OrderNum
            ins.SalePrice = item.SalePrice
            ins.Payment = item.Payment
            ins.EditorName = item.EditorName
            ins.Birthday = item.Birthday
            ins.Phone = item.Phone
            customerInputList.Add(ins)
        Next

        Using db As New BeautyDCDataContext(ConnStr)
            db.CustomerDistributionCustomerInputs.InsertAllOnSubmit(customerInputList)
            db.SubmitChanges()

            retVal = db.sp_GetCustomerDistributionCustomerDateRangeInput(tokenID, companyID, dateFrom, dateEnd).ToList()



            Dim checkList = retVal.Where(Function(p) p.CheckLocal.Value).ToList()
            If checkList.Count > 0 Then
                Dim localCustomerList As New List(Of CustomerDistributionCustomerInput)
                tokenID = Guid.NewGuid
                For Each item In checkList
                    Dim custName = item.CustName
                    editorName = item.EditorName
                    Dim ins As New CustomerDistributionCustomerInput
                    ins.Pkey = Guid.NewGuid
                    ins.TokenID = tokenID
                    ins.CustName = item.CustName
                    ins.CustID = item.CustID
                    ins.EditorName = item.EditorName
                    ins.CustomerCreateDate = item.RegisterDate
                    ins.CompanyID = companyID

                    localCustomerList.Add(ins)
                Next
                If localCustomerList.Count > 0 Then
                    Dim returnList = CustFactory.instance.ProcessLocalCustomerDistributionCustomerInput(tokenID, localCustomerList)
                    If Not String.IsNullOrEmpty(createID) Then
                        returnList = returnList.Where(Function(p) p.OrderCreateID = createID).ToList()
                    End If
                    If Not String.IsNullOrEmpty(editorName) Then
                        returnList = returnList.Where(Function(p) p.EditorName = editorName).ToList()
                    End If
                    If Not String.IsNullOrEmpty(orderStatus) Then
                        Select Case orderStatus
                            Case "Y"
                                returnList = returnList.Where(Function(p) Not String.IsNullOrEmpty(p.OrderNum)).ToList()
                            Case "N"
                                returnList = returnList.Where(Function(p) String.IsNullOrEmpty(p.OrderNum)).ToList()
                        End Select
                    End If
                    For Each item In returnList
                        Dim custName = item.CustName
                        editorName = item.EditorName
                        Dim cust = retVal.FirstOrDefault(Function(p) p.EditorName = editorName AndAlso p.CustName = custName)
                        If cust IsNot Nothing Then
                            cust.Confirmed = 1
                            cust.OrderNum = item.OrderNum
                            cust.SalePrice = item.SalePrice
                            cust.Payment = item.Payment
                            cust.CreateUser = item.OrderCreateUser
                            If String.IsNullOrEmpty(cust.CustID) AndAlso
                                    Not String.IsNullOrEmpty(item.CustID) Then
                                cust.CustID = item.CustID
                            End If
                            cust.Birthday = item.Birthday
                            cust.Phone = item.Phone
                        End If

                    Next
                End If
            End If

        End Using

        If inqueryNames IsNot Nothing Then
            retVal = retVal.Where(Function(p) inqueryNames.Contains(p.InqueryName)).ToList()
        End If

        Return retVal.Where(Function(p) p.Confirmed.HasValue AndAlso p.Confirmed.Value).ToList()
    End Function

    Public Function GetMonthlyDistributionSaleStat(dateType As String, yr As Integer, mon As Integer) As List(Of sp_GetCustomerDistributionSaleStatResult)
        Dim retVal As New List(Of sp_GetCustomerDistributionSaleStatResult)
        Dim companyID As Integer = SysInfo.CompanyInfo.store_id.Value
        Dim svrDate = Factory.ServerDateTime
        Dim sb As New StringBuilder
        Select Case dateType
            Case "O"
                Dim db As New BeautyDCDataContext(ConnStr)
                Dim localConn = Factory.ConnStr
                sb.Append(" SELECT o.*, ")
                sb.Append(" c.cust_id, c.cust_name, c.FromEditorName, c.create_date AS CustCreateDate, ")
                sb.Append(" e.emp_name as create_name, ")
                sb.Append(" (SELECT SUM(amount) FROM ord010_payment WHERE order_num = o.order_num) as payment ")
                sb.Append(" FROM ord010 o ")
                sb.Append(" JOIN customer c ON c.cust_id = o.cust_id ")
                sb.Append(" LEFT JOIN empp010 e ON e.emp_id = o.create_id ")
                sb.Append(" WHERE ISNULL(FromEditor,0) = 1 ")
                sb.Append(String.Format(" AND YEAR(o.create_date) = {0} ", yr))
                sb.Append(String.Format(" AND MONTH(o.create_date) = {0} ", mon))

                Dim ordList = Factory.SQLtoLinqCollection(Of ord010)(sb.ToString(), localConn)
                Dim searchKey As Guid = Guid.NewGuid
                Dim custOrdList As New List(Of CustomerDistributionOrderInput)
                For Each item In ordList
                    Dim ins As New CustomerDistributionOrderInput
                    With ins
                        .Pkey = Guid.NewGuid
                        .SearchKey = searchKey
                        .OrderNum = item.order_num
                        .OrderDate = item.create_date
                        .SalePrice = item.payable_amount
                        .Payment = item.payment
                        .CustID = item.cust_id
                        .CustName = item.cust_name
                        .EditorName = item.FromEditorName
                        .CreateID = item.create_id
                        .CreateName = item.create_name
                        .SearchDate = svrDate
                        .CompanyID = companyID
                        .CustCreateDate = item.CustCreateDate
                    End With

                    custOrdList.Add(ins)
                Next
                db.CustomerDistributionOrderInputs.InsertAllOnSubmit(custOrdList)
                db.SubmitChanges()

                retVal = db.sp_GetCustomerDistributionSaleStat(searchKey, dateType).ToList()

            Case Else
                sb.Append(" SELECT d.*,c.InqueryDate,c.SourceName, c.ItemName ")
                sb.Append(" From CustomerDailyInquery c ")
                sb.Append(" Join CustomerDistribution d ON d.InqueryKey = c.InqueryKey ")

                sb.Append(" WHERE 1=1 ")
                Select Case dateType
                    Case "I"
                        sb.Append(String.Format(" And Year(c.InqueryDate) = {0} ", yr))
                        sb.Append(String.Format(" And MONTH(c.InqueryDate) = {0} ", mon))
                    Case "S"
                        sb.Append(String.Format(" And Year(d.ScheduleDate) = {0} ", yr))
                        sb.Append(String.Format(" And MONTH(d.ScheduleDate) = {0} ", mon))
                    Case "O"

                End Select

                sb.Append(String.Format(" AND d.CompanyID = {0} ", companyID))
                sb.Append(" ORDER BY d.ScheduleDate ")

                Dim distList = Factory.SQLtoLinqCollection(Of CustomerDistribution)(sb.ToString, ConnStr)

                Dim searchKey As Guid = Guid.NewGuid()
                Dim inputList As New List(Of CustomerDistributionDataInput)
                For Each item In distList
                    Dim inst As New CustomerDistributionDataInput
                    inst.Pkey = Guid.NewGuid
                    inst.SearchKey = searchKey
                    inst.ScheduleDate = item.ScheduleDate
                    inst.CustName = item.CustName
                    inst.EditorName = item.EditorName
                    inst.ItemName = item.ItemName
                    inst.InputDate = svrDate
                    inst.InqueryDate = item.InqueryDate
                    inputList.Add(inst)
                Next

                Dim localConn = Factory.ConnStr
                Dim db As New BeautyDCDataContext(localConn)
                db.CustomerDistributionDataInputs.InsertAllOnSubmit(inputList)
                db.SubmitChanges()

                retVal = db.sp_GetCustomerDistributionSaleStat(searchKey, dateType).ToList()
        End Select
        Select Case dateType
            Case "O"
                retVal = retVal.OrderBy(Function(p) p.OrderDate).ToList()
            Case "I"
                retVal = retVal.OrderBy(Function(p) p.InqueryDate).ToList()
            Case Else
                retVal = retVal.OrderBy(Function(p) p.ScheduleDate).ToList()
        End Select
        Return retVal
    End Function

#Region "獎金發放"
    Public Function GetEnterpriseCompanyList() As List(Of EntCompany)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.EntCompanies.OrderBy(Function(p) p.SortBy).ToList()
        End Using
    End Function

    Public Function GetIncomeTaxTypeList() As List(Of Ent_IncomeTaxType)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.Ent_IncomeTaxTypes.OrderBy(Function(p) p.IncomeTaxType).ToList()
        End Using
    End Function

    Public Function GetPremiumTypeList() As List(Of Ent_PremiumType)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.Ent_PremiumTypes.OrderBy(Function(p) p.PremiumType).ToList()
        End Using
    End Function

    Public Function GetCompanyGroupSettings() As List(Of CompanyGroupSetting)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.CompanyGroupSettings.ToList()
        End Using
    End Function

    Public Function UpdateEnterpriseCompanyList(sender As List(Of EntCompany)) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    Dim pkey = item.CompanyPkey
                    Dim qry = db.EntCompanies.FirstOrDefault(Function(p) p.CompanyPkey = pkey)

                    Select Case item.record_state
                        Case enuRecordState.Inserted
                            If qry IsNot Nothing Then
                                db.EntCompanies.DeleteOnSubmit(qry)
                                db.SubmitChanges()
                            End If
                            db.EntCompanies.InsertOnSubmit(item)
                        Case enuRecordState.Modified
                            If qry IsNot Nothing Then
                                qry.CompanyShortName = item.CompanyShortName
                                qry.InvoiceNum = item.InvoiceNum
                                qry.SortBy = item.SortBy
                            Else
                                db.EntCompanies.InsertOnSubmit(item)
                            End If
                        Case enuRecordState.Deleted
                            If qry IsNot Nothing Then
                                db.EntCompanies.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()

                Dim remCompanies = sender.Where(Function(p) p.record_state = enuRecordState.Deleted).ToList()
                For Each item In remCompanies
                    sender.Remove(item)
                Next
                For Each item In sender
                    item.record_state = enuRecordState.None
                Next
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try
        Return retVal
    End Function

#End Region

End Class
