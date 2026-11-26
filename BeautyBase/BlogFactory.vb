Imports BeautyDAL
Imports System.Text
Imports System.Data.Entity
Imports System.Net.Mail
Imports System.IO
Imports System.Net
Imports System.Configuration
Imports System.Data.Entity.Validation

Public Class BlogFactory
    Shared BlogConnStr As String = IIf(Factory.ConnStr.Contains("192.168.10.108"), _
                                       RbdmsConfig.Config.GetItems("BlogConnectionString").Replace("114.34.167.70", "192.168.10.108"), _
                                       RbdmsConfig.Config.GetItems("BlogConnectionString"))

    Shared BlogEntityName As String = IIf(Factory.ConnStr.Contains("192.168.10.108"), _
                                       "BlogEntitiesInt", _
                                       "BlogEntities")

    Shared _instance As BlogFactory
    Public Shared Function instance() As BlogFactory
        If _instance Is Nothing Then
            _instance = New BlogFactory
        End If
        Return _instance
    End Function

    Function GetBlogs(status As Integer, dateFrom As Date?, dateEnd As Date?, Optional Id As Integer? = Nothing) As List(Of BlogEvent)
        Dim retVal As New List(Of BlogEvent)
        Try
            Using db As New BlogEntities(BlogEntityName)
                'Return db.BlogEvents.ToList
                Dim sb As New StringBuilder
                sb.Append("SELECT a.* ")
                sb.Append(" , b.EventTypeName ")
                sb.Append(" , ISNULL((SELECT COUNT(*) FROM BlogReply WHERE BlogEventId = a.Id ), 0) As ReplyCount ")
                sb.Append(" FROM BlogEvent a ")
                sb.Append(" LEFT JOIN EventType b ON b.EventTypeId = a.EventTypeId ")
                sb.Append(" WHERE 1=1 ")
                Select Case status
                    Case 0
                        sb.Append(" AND ISNULL(resolved,0) = 0 AND ISNULL(NeedTrace,0) = 0  ")
                    Case 1
                        sb.Append(" AND ISNULL(resolved,0) = 1  ")
                    Case 2
                        sb.Append(" AND ISNULL(NeedTrace,0) = 1 ")
                End Select
                If Id.HasValue Then
                    sb.Append(" AND Id = " & Id.Value.ToString())
                End If
                
                If status = -1 Then
                    If dateFrom.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date, CreateDate) >= '{0}'  ", dateFrom.Value.ToString("yyyy/MM/dd")))
                    End If

                    If dateEnd.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date, CreateDate) <= '{0}'  ", dateEnd.Value.ToString("yyyy/MM/dd")))
                    End If
                End If


                retVal = Factory.SQLtoLinqCollection(Of BlogEvent)(sb.ToString(), BlogConnStr)
            End Using
        Catch ex As Exception
            If ex.Message.ToLower.Contains("network") Then
                Throw New Exception("網路問題, 暫時無法連線")
            Else
                Throw New Exception(ex.Message)
            End If
            Dim msg As String = ex.Message
        End Try
        Return retVal
    End Function


    Function GetBlogs(status As Integer, Optional Id As Integer? = Nothing) As List(Of BlogEvent)
        Dim retVal As New List(Of BlogEvent)
        Try
            Using db As New BlogEntities(BlogEntityName)
                'Return db.BlogEvents.ToList
                Dim sb As New StringBuilder
                sb.Append("SELECT a.* ")
                sb.Append(" , b.EventTypeName ")
                sb.Append(" , ISNULL((SELECT COUNT(*) FROM BlogReply WHERE BlogEventId = a.Id ), 0) As ReplyCount ")
                sb.Append(" FROM BlogEvent a ")
                sb.Append(" LEFT JOIN EventType b ON b.EventTypeId = a.EventTypeId ")
                sb.Append(" WHERE 1=1 ")
                Select Case status
                    Case 0
                        sb.Append(" AND ISNULL(resolved,0) = 0 AND ISNULL(NeedTrace,0) = 0  ")
                    Case 1
                        sb.Append(" AND ISNULL(resolved,0) = 1  ")
                    Case 2
                        sb.Append(" AND ISNULL(NeedTrace,0) = 1 ")
                End Select
                If Id.HasValue Then
                    sb.Append(" AND Id = " & Id.Value.ToString())
                End If
                retVal = Factory.SQLtoLinqCollection(Of BlogEvent)(sb.ToString(), BlogConnStr)
            End Using
        Catch ex As Exception
            If ex.Message.ToLower.Contains("network") Then
                Throw New Exception("網路問題, 暫時無法連線")
            Else
                Throw New Exception(ex.Message)
            End If
            Dim msg As String = ex.Message
        End Try
        Return retVal
    End Function

    Function GetBlog(EventId As Integer) As BlogEvent
        Dim retVal As BlogEvent = Nothing
        Try
            Using db As New BlogEntities(BlogEntityName)
                'Return db.BlogEvents.ToList
                Dim sb As New StringBuilder
                sb.Append("SELECT a.* ")
                sb.Append(" , b.EventTypeName ")
                sb.Append(" , ISNULL((SELECT COUNT(*) FROM BlogReply WHERE BlogEventId = a.Id ), 0) As ReplyCount ")
                sb.Append(" FROM BlogEvent a ")
                sb.Append(" LEFT JOIN EventType b ON b.EventTypeId = a.EventTypeId ")
                sb.Append(" WHERE 1=1 ")
                sb.Append(" AND Id = " & EventId.ToString())

                Dim lst = Factory.SQLtoLinqCollection(Of BlogEvent)(sb.ToString(), BlogConnStr)
                If lst.Count > 0 Then
                    retVal = lst(0)
                End If
            End Using
        Catch ex As Exception
            If ex.Message.ToLower.Contains("network") Then
                Throw New Exception("網路問題, 暫時無法連線")
            Else
                Throw New Exception(ex.Message)
            End If
            Dim msg As String = ex.Message
        End Try
        Return retVal
    End Function


    Function GetEventTypes() As List(Of EventType)
        Using db As New BlogEntities(BlogEntityName)
            Dim lst = db.EventTypes.ToList()
            Return lst
        End Using
    End Function

    Function InsertNewBlog(blog As BlogEvent, attlist As List(Of Attach)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim ReportUsers As List(Of ReportUser)
            Using db As New BlogEntities(BlogEntityName)
                db.BlogEvents.Add(blog)
                db.SaveChanges()

                Dim currentUserEmail As String = Trim(CurrentUser.instance.LoginInfo.email & "").ToLower
                Dim contactEmail As String = Trim(blog.ContactEmail & "").ToLower

                If currentUserEmail <> contactEmail Then
                    contactEmail = Trim(blog.ContactEmail & "")
                    Emp.UpdateEmpEmail(CurrentUser.instance.LoginInfo.emp_id, contactEmail)
                    CurrentUser.instance.LoginInfo.email = contactEmail
                End If
                ReportUsers = db.ReportUsers.ToList
            End Using
            rs.IsSuccess = True

            If attlist.Count > 0 Then
                For Each item In attlist
                    'Dim FileName As String = String.Format("{0}.{1}", item.attach_num, item.ExtName)
                    'Dim bFile = item.Data
                    'FtpUpload(FileName, bFile)
                    item.EventId = blog.Id
                    item.Data = Nothing
                Next

                rs = UpdateBlogAttach(attlist)
                If Not rs.IsSuccess Then
                    Throw New Exception(rs.message)
                End If
            End If

        Catch ex_val As DbEntityValidationException
            rs.IsSuccess = False
            If ex_val.EntityValidationErrors.Count > 0 Then
                Dim valerr = ex_val.EntityValidationErrors(0).ValidationErrors(0)
                Dim msg As String = ""
                Select Case valerr.PropertyName.ToLower
                    Case "description"
                        msg = String.Format("欄位:問題描述, 錯誤:{0}", valerr.ErrorMessage)
                    Case Else
                        msg = valerr.ErrorMessage
                End Select
                rs.message = msg
            Else
                rs.message = ex_val.Message
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function SendNewBlog(blog As BlogEvent, AttList As List(Of Attach)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BlogEntities(BlogEntityName)
                Dim ReportUsers = db.ReportUsers.ToList

                Dim MailId As Guid = Guid.NewGuid
                Dim NewPost As New email_post
                NewPost.mail_id = MailId

                'From:
                NewPost.mail_from = SysInfo.EmailFromAddress_sys
                NewPost.mail_from_displayname = SysInfo.EmailFromName_sys

                'Subject
                NewPost.subject = String.Format("問題#{0} - 新增回報問題 - {1}", blog.Id, blog.CreateName)
                'To:
                Dim EmailTo As New StringBuilder
                For Each item In ReportUsers
                    If String.IsNullOrEmpty(EmailTo.ToString()) Then
                        EmailTo.Append(String.Format("{0}<{1}>", item.UserName, item.Email))
                        'EmailTo.Append(item.Email)
                    Else
                        EmailTo.Append(String.Format(";{0}<{1}>", item.UserName, item.Email))
                        'EmailTo.Append(String.Format(";{0}", item.Email))
                    End If
                Next
                NewPost.mail_to = EmailTo.ToString()

                NewPost.is_html = True
                NewPost.creation_date = svrDate


                Dim body As New StringBuilder
                body.Append(String.Format("建立人員: {0}", blog.CreateName))
                body.Append(String.Format("<br/>來至分店: {0}", blog.CompanyName))
                body.Append(String.Format("<br/>建立時間: {0}", blog.CreateDate))
                body.Append("<hr/>")
                body.Append(String.Format("<br/>事件類型: {0}", blog.EventTypeName))

                body.Append(String.Format("<table><tr><td nowrap=""nowrap"" valign=""top"" >問題描述:</td><td width=""600"" style=""background-color:#FFCCCC"" border=""1"">{0}</td></tr></table>", blog.Description.Replace(Chr(13), "<br/>")))
                NewPost.message = body.ToString()

                db.email_post.Add(NewPost)

                If AttList.Count > 0 Then
                    Dim FileFolder As String = ""
                    Dim FileName As String = ""
                    FileFolder = RbdmsConfig.Config.GetItems("AttachFolder")
                    For Each item In AttList
                        FileName = String.Format("{0}.{1}", item.attach_num, item.ExtName)
                        Dim NewAttach As New email_attachments
                        NewAttach.pkey = Guid.NewGuid
                        NewAttach.mail_id = MailId
                        NewAttach.file_name = FileName
                        NewAttach.path = FileFolder
                        NewAttach.creation_date = svrDate
                        db.email_attachments.Add(NewAttach)
                    Next
                End If


                db.SaveChanges()
            End Using
            rs.IsSuccess = True
        Catch ex1 As Exception
            rs.IsSuccess = False
            rs.message = ex1.Message
        End Try
        Return rs
    End Function

    Sub FtpUpload(FileName As String, bFile() As Byte)
        '  List all files in a folder
        Dim strFileSize As String = ""
        'Dim aryFi As IO.FileInfo() = di.GetFiles("*.xml")
        'Dim fi As IO.FileInfo
        Dim FtpPath As String = ""
        Dim FtpUser As String = ""
        Dim FtpPass As String = ""
        Try
            If Factory.ConnStr.Contains("192.168.10.108") Then
                FtpPath = "ftp://192.168.10.108/BlogAttach/"
            Else
                Dim serverIP = RbdmsConfig.Config.GetItems("LocalServer").ToString().Replace(",9305", "")
                FtpPath = String.Format("ftp://{0}/BlogAttach/", serverIP)
            End If

            If RbdmsConfig.Config.Exists("FtpUser") Then
                FtpUser = RbdmsConfig.Config.GetItems("FtpUser")
            Else
                Throw New Exception("未設定FTP使用者")
            End If

            If RbdmsConfig.Config.Exists("FtpPass") Then
                FtpPass = RbdmsConfig.Config.GetItems("FtpPass")
            Else
                Throw New Exception("未設定FTP密碼")
            End If
            ' set up request...
            Dim ftpRequest As System.Net.FtpWebRequest = _
                DirectCast(System.Net.WebRequest.Create(FtpPath & FileName), System.Net.FtpWebRequest)
            ftpRequest.Credentials = New System.Net.NetworkCredential(FtpUser, FtpPass)
            ftpRequest.Method = System.Net.WebRequestMethods.Ftp.UploadFile

            ' read in file...
            'Dim bFile() As Byte = System.IO.File.ReadAllBytes(fi.FullName)
            ' upload file
            Dim reqStream As System.IO.Stream = ftpRequest.GetRequestStream()
            reqStream.Write(bFile, 0, bFile.Length)
            reqStream.Close()
            reqStream.Dispose()
            ' move file...
        Catch ex As Exception

        End Try
    End Sub

    Function FtpDownload(FileName As String) As Stream
        Dim strFileSize As String = ""
        Dim FtpPath As String = ""
        Dim FtpUser As String = ""
        Dim FtpPass As String = ""

        If Factory.ConnStr.Contains("192.168.10.108") Then
            FtpPath = "ftp://192.168.10.108/BlogAttach/"
        Else
            Dim serverIP = RbdmsConfig.Config.GetItems("LocalServer").ToString().Replace(",9305", "")
            FtpPath = String.Format("ftp://{0}/BlogAttach/", serverIP)
        End If
        'If RbdmsConfig.Config.Exists("FtpPath") Then
        '    FtpPath = RbdmsConfig.Config.GetItems("FtpPath")
        'Else
        '    'FtpPath = "ftp://114.34.167.70/BlogAttach/"
        '    Throw New Exception("未設定FTP位址")
        'End If

        If RbdmsConfig.Config.Exists("FtpUser") Then
            FtpUser = RbdmsConfig.Config.GetItems("FtpUser")
        Else
            Throw New Exception("未設定FTP使用者")
        End If

        If RbdmsConfig.Config.Exists("FtpPass") Then
            FtpPass = RbdmsConfig.Config.GetItems("FtpPass")
        Else
            Throw New Exception("未設定FTP密碼")
        End If

        Dim ftpRequest As System.Net.FtpWebRequest = _
            DirectCast(System.Net.WebRequest.Create(FtpPath & FileName), System.Net.FtpWebRequest)
        ftpRequest.Credentials = New System.Net.NetworkCredential(FtpUser, FtpPass)
        ftpRequest.Method = System.Net.WebRequestMethods.Ftp.DownloadFile
        ftpRequest.UseBinary = True
        ftpRequest.KeepAlive = False

        Dim FtpResponse As FtpWebResponse = CType(ftpRequest.GetResponse, FtpWebResponse)
        Dim ResponseStream As IO.Stream = FtpResponse.GetResponseStream
        Return ResponseStream
    End Function

    Function SendNewReply(sender As BlogReply, attList As List(Of ReplyAttach)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BlogEntities(BlogEntityName)
                Dim ReportUsers = db.ReportUsers.Select(Function(p) p.Email).Distinct.ToList
                Dim Repliers = db.BlogReplies.Where(Function(p) p.BlogEventId = sender.BlogEventId AndAlso p.ContactEmail <> "").Select(Function(p) p.ContactEmail).Distinct.ToList
                Dim ReporterEmail As String = ""
                Dim Blog = db.BlogEvents.Where(Function(p) p.Id = sender.BlogEventId).FirstOrDefault
                If Blog IsNot Nothing Then
                    ReporterEmail = Blog.ContactEmail
                End If

                Dim MailId As Guid = Guid.NewGuid
                Dim NewPost As New email_post
                db.email_post.Add(NewPost)

                NewPost.mail_id = MailId
                NewPost.is_html = True
                NewPost.creation_date = svrDate

                'From:
                NewPost.mail_from = SysInfo.EmailFromAddress_sys
                NewPost.mail_from_displayname = SysInfo.EmailFromName_sys

                Dim senderemail As String = Trim(sender.ContactEmail & "").ToLower
                'To:
                Dim emails As New List(Of String)
                If Not String.IsNullOrEmpty(ReporterEmail) Then
                    emails.Add(ReporterEmail)
                End If

                For Each item In ReportUsers
                    Dim email As String = Trim(item.ToLower & "")
                    'If email <> senderemail Then
                    If Not emails.Contains(email) Then
                        emails.Add(email)
                    End If
                    'End If

                Next

                For Each item In Repliers
                    Dim email As String = Trim(item.ToLower & "")
                    'If email <> senderemail Then
                    If Not emails.Contains(email) Then
                        emails.Add(email)
                    End If
                    'End If
                Next

                If emails.Count = 0 Then
                    Exit Try
                End If

                NewPost.mail_to = String.Join(";", emails)

                Dim body As New StringBuilder
                body.Append(String.Format("建立人員: {0}", sender.Replier))
                body.Append(String.Format("<br/>建立時間: {0}", sender.ReplyDate))
                body.Append("<hr/>")
                body.Append(String.Format("<br/>回覆來自問題: #{0}", sender.BlogEventId))
                Dim blogObj = BlogFactory.instance.GetBlog(sender.BlogEventId)
                If blogObj IsNot Nothing Then
                    Dim orginalEvent As String = blogObj.Description.Replace(Chr(13), "<br/>")
                    body.Append(String.Format("<table><tr><td nowrap=""nowrap"" valign=""top"">原始問題:</td><td width=""600"" style=""font-color:brown;"">{0}</td></tr></table>", orginalEvent.Replace(Chr(13), "<br/>")))
                End If

                body.Append(String.Format("<table><tr><td nowrap=""nowrap"" valign=""top"">回覆內容:</td><td width=""600"" style=""background-color:#FFCCCC"" border=""1"">{0}</td></tr></table>", sender.Reply.Replace(Chr(13), "<br/>")))

                Dim status As String = ""
                If blogObj IsNot Nothing Then
                    If blogObj.Resolved Then
                        status = "已解決"
                    ElseIf blogObj.NeedTrace Then
                        status = "需後續追蹤"
                    ElseIf blogObj.Handled Then
                        status = "已處理"
                    ElseIf Not blogObj.Handled Then
                        status = "待處理"
                    End If
                End If
                body.Append(String.Format("<hr/>問題處理狀態: <font style=""font-size:15px""><b>{0}</b></font>", status))
                If sender.Handled Then
                    body.Append("<br/></br/><font color=red>P.S. 如果你認為此單號已獲得解決, 在回覆時, 請記得要勾選 [已解決]喔, 謝謝!!</font>")
                End If

                NewPost.message = body.ToString

                NewPost.subject = String.Format("回覆問題#{0} - {1} : 處理狀態 - {2}", sender.BlogEventId, sender.Replier, status)

                If attList.Count > 0 Then
                    Dim FileFolder As String = ""
                    Dim FileName As String = ""
                    FileFolder = RbdmsConfig.Config.GetItems("AttachFolder")
                    For Each item In attList
                        FileName = String.Format("{0}.{1}", item.attach_num, item.ExtName)
                        Dim NewAttach As New email_attachments
                        NewAttach.pkey = Guid.NewGuid
                        NewAttach.mail_id = MailId
                        NewAttach.file_name = FileName
                        NewAttach.path = FileFolder
                        NewAttach.creation_date = svrDate
                        db.email_attachments.Add(NewAttach)
                    Next
                End If

                db.SaveChanges()
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function AddNewReply(sender As BlogReply, attList As List(Of ReplyAttach)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim ServerTime As DateTime = Factory.ServerDateTime
        Try
            Dim ReportUsers As New List(Of String)
            Dim Repliers As New List(Of String)
            Using db As New BlogEntities(BlogEntityName)
                db.BlogReplies.Add(sender)
                ReportUsers = db.ReportUsers.Select(Function(p) p.Email).Distinct.ToList
                Repliers = db.BlogReplies.Where(Function(p) p.ContactEmail <> "").Select(Function(p) p.ContactEmail).Distinct.ToList
                Dim EventId = sender.BlogEventId
                Dim eventobj = db.BlogEvents.Where(Function(p) p.Id = EventId).FirstOrDefault()
                If eventobj IsNot Nothing Then
                    If sender.Handled Then
                        eventobj.Handled = True
                        eventobj.HandledDate = ServerTime
                    End If

                    If sender.Resolved Then
                        eventobj.Resolved = True
                        eventobj.ResolvedDate = ServerTime
                    End If
                    If sender.NeedTrace Then
                        eventobj.NeedTrace = True
                        eventobj.NeedTraceDate = ServerTime
                    End If
                End If

                Dim currentUserEmail As String = Trim(CurrentUser.instance.LoginInfo.email & "").ToLower
                Dim contactEmail As String = Trim(sender.ContactEmail & "").ToLower
                If currentUserEmail <> contactEmail Then
                    contactEmail = Trim(sender.ContactEmail & "")
                    Emp.UpdateEmpEmail(CurrentUser.instance.LoginInfo.emp_id, contactEmail)
                    CurrentUser.instance.LoginInfo.email = contactEmail
                End If

                db.SaveChanges()
                rs.IsSuccess = True
            End Using

            If attList.Count > 0 Then
                For Each item In attList
                    'Dim FileName As String = String.Format("{0}.{1}", item.attach_num, item.ExtName)
                    'Dim bFile = item.Data
                    'FtpUpload(FileName, bFile)
                    item.ReplyId = sender.Id
                    item.Data = Nothing
                Next

                rs = UpdateReplyAttach(attList)
                If Not rs.IsSuccess Then
                    Throw New Exception(rs.message)
                End If
            End If

        Catch ex As DbEntityValidationException
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function GetReplies(EventId As Integer) As List(Of BlogReply)
        Using db As New BlogEntities(BlogEntityName)
            Dim lst = db.BlogReplies.Where(Function(p) p.BlogEventId = EventId).ToList
            Dim idx As Integer = 0
            For Each item In lst.OrderBy(Function(p) p.ReplyDate)
                idx += 1
                item.ItemNo = idx
            Next
            Return lst.OrderBy(Function(p) p.ReplyDate).ToList
        End Using
    End Function

    Function UpdateReplyAttach(lst As List(Of ReplyAttach)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BlogEntities(BlogEntityName)
                For Each item In lst
                    db.ReplyAttaches.Add(item)
                Next

                db.SaveChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As DbEntityValidationException
            rs.IsSuccess = False
            Dim err As String = String.Format("欄位:{0}, 錯誤:{1}", ex.EntityValidationErrors(0).ValidationErrors(0).PropertyName, ex.EntityValidationErrors(0).ValidationErrors(0).ErrorMessage)
            rs.message = err

        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Function UpdateBlogAttach(lst As List(Of Attach)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BlogEntities(BlogEntityName)
                For Each item In lst
                    db.Attaches.Add(item)
                Next

                db.SaveChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As DbEntityValidationException
            rs.IsSuccess = False
            Dim err As String = String.Format("欄位:{0}, 錯誤:{1}", ex.EntityValidationErrors(0).ValidationErrors(0).PropertyName, ex.EntityValidationErrors(0).ValidationErrors(0).ErrorMessage)
            rs.message = err

        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Function LoadReplyAttachWithoutImage(ReplyId As Integer) As List(Of ReplyAttach)
        Dim sb As New StringBuilder
        sb.Append("SELECT Id, ReplyId, FileName, ExtName, attach_num FROM ReplyAttach WHERE ReplyId = {0} ")
        Dim lst = Factory.SQLtoLinqCollection(Of ReplyAttach)(String.Format(sb.ToString(), ReplyId), BlogConnStr)
        Return lst
    End Function

    Function LoadAttachWithoutImage(EventId As Integer) As List(Of Attach)
        Dim sb As New StringBuilder
        sb.Append("SELECT Id, EventId, FileName, ExtName, attach_num FROM Attach WHERE EventId = {0} ")
        Dim lst = Factory.SQLtoLinqCollection(Of Attach)(String.Format(sb.ToString(), EventId), BlogConnStr)
        Return lst
    End Function

    Function LoadReplyAttach(AttId As Integer) As ReplyAttach
        Using db As New BlogEntities(BlogEntityName)
            Dim qry = db.ReplyAttaches.Where(Function(p) p.Id = AttId).FirstOrDefault()
            Return qry
        End Using
    End Function

    Function LoadEventAttach(AttId As Integer) As Attach
        Using db As New BlogEntities(BlogEntityName)
            Dim qry = db.Attaches.Where(Function(p) p.Id = AttId).FirstOrDefault()
            Return qry
        End Using
    End Function

    Function GetNumGen(Optional num_type As String = "att") As Integer
        Using db As New BlogEntities(BlogEntityName)
            Dim retVal As Integer = 10001
            Dim lst = db.sp_num_gen(num_type).Where(Function(p) p.HasValue).ToList
            If lst.Count > 0 Then
                retVal = lst(0)
            End If
            'If curr.HasValue Then
            '    retVal = curr.Value
            'End If
            Return retVal
        End Using
    End Function

    Function DeleteBlog(Id As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BlogEntities(BlogEntityName)
                Dim qry = db.BlogEvents.Where(Function(p) p.Id = Id).FirstOrDefault
                If qry IsNot Nothing Then
                    db.BlogEvents.Remove(qry)
                    db.SaveChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Function DeleteReply(Id As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BlogEntities(BlogEntityName)
                Dim qry = db.BlogReplies.Where(Function(p) p.Id = Id).FirstOrDefault
                If qry IsNot Nothing Then
                    db.BlogReplies.Remove(qry)
                    db.SaveChanges()
                End If
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateBlogResolvedStatus(BlogId As Integer, IsResolved As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BlogEntities(BlogEntityName)
                Dim blog = db.BlogEvents.Where(Function(p) p.Id = BlogId).FirstOrDefault
                If blog IsNot Nothing Then
                    blog.Resolved = IsResolved
                    db.SaveChanges()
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
