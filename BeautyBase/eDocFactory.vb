Imports BeautyDAL
Imports System.Text
Imports System.Data.Entity
Imports System.Net.Mail
Imports System.IO
Imports System.Net
Imports System.Configuration
Imports System.Data.Entity.Validation
Imports cogcc
Imports System.Data.Metadata.Edm

Public Class eDocFactory
    Public Property connStr As String = ""
    Public Property db As eDocDataClassesDataContext = Nothing
    Sub New()
        connStr = Factory.ConnStr
        connStr = connStr.Replace("Initial Catalog=clinic", "Initial Catalog=eDoc")
        db = New eDocDataClassesDataContext(connStr)
    End Sub
    Shared _instance As eDocFactory
    Public Shared Function instance() As eDocFactory
        If _instance Is Nothing Then
            _instance = New eDocFactory
        End If
        Return _instance
    End Function

    'Public Function GetMedEduFormList(id As Integer) As List(Of MedEdu_Form)
    '    Dim ret As List(Of MedEdu_Form)
    '    ret = db.MedEdu_Forms.Where(Function(f) f.MedEduId = id).ToList()
    '    Return ret
    'End Function

    Public Function UpdateMedEduList(sender As List(Of MedEdu)) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            For Each item In sender
                Dim id = item.Id
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim heal_detail_no As String = item.heal_detail_no
                        db.MedEdus.InsertOnSubmit(item)
                        db.SubmitChanges()

                        Dim qry = db.TreatDocLinks.Where(Function(p) p.heal_detail_no = heal_detail_no).ToList()

                        Dim medEduForms As New List(Of MedEdu_Form)
                        For Each link In qry
                            Dim frm As New MedEdu_Form
                            Dim pkeyDoc = link.PkeyDoc
                            Dim qryDoc = db.ElecDocs.FirstOrDefault(Function(f) f.PKey = pkeyDoc)
                            With frm
                                .MedEduId = item.Id
                                .PkeyDoc = link.PkeyDoc
                                .IsRead = False
                                .SortItem = link.SortItem
                                .FormNum = link.FormNum
                                .FormName = link.FormName
                                If qryDoc IsNot Nothing Then
                                    '.FormData = qryDoc.Data
                                    Select Case link.FormType
                                        Case "URL"
                                            .UrlAddress = qryDoc.FileName
                                    End Select
                                End If
                                .FormType = link.FormType
                            End With
                            medEduForms.Add(frm)
                        Next
                        db.MedEdu_Forms.InsertAllOnSubmit(medEduForms)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = db.MedEdus.FirstOrDefault(Function(p) p.Id = id)
                        If qry IsNot Nothing Then
                            With qry
                                .CustId = item.CustId
                                .CustName = item.CustName
                                .heal_detail_no = item.heal_detail_no
                                .ItemName = item.ItemName
                                .DocId = item.CustId
                                .DocName = item.DocName
                                .DocId2 = item.DocId2
                                .DocName2 = item.DocName2
                            End With
                        End If

                    Case BaseBeauty.enuRecordState.Deleted
                        db.MedEdu_Forms.DeleteAllOnSubmit(db.MedEdu_Forms.Where(Function(f) f.MedEduId = id).ToList())
                        Dim qry = db.MedEdus.FirstOrDefault(Function(p) p.Id = id)
                        If qry IsNot Nothing Then
                            db.MedEdus.DeleteOnSubmit(qry)
                        End If
                End Select
            Next

            db.SubmitChanges()

            Dim delItems = sender.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
            For Each item In delItems
                sender.Remove(item)
            Next
            For Each item In sender
                item.RecordState = BaseBeauty.enuRecordState.None
            Next
            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try
        Return retVal
    End Function

    Public Function GetProtraitRightProcedureTypeList(Optional onlyEnabled As Boolean = False) As List(Of PortraitRightProcedureType)
        Dim lst = db.PortraitRightProcedureTypes.ToList()
        If onlyEnabled Then
            lst = lst.Where(Function(t) t.IsEnabled = True).ToList()
        End If
        Return lst
    End Function

    Public Function GetMedEduList(dateFrom As Date, dateEnd As Date) As List(Of MedEdu)
        Dim retVal = db.MedEdus.Where(Function(p) p.ExecDate.Value >= dateFrom AndAlso
                                          p.ExecDate.Value <= dateEnd).ToList()

        Return retVal
    End Function

    Public Function GetMedEduFormList(sender As List(Of Integer)) As List(Of MedEdu_Form)
        Dim sb As New StringBuilder()
        Dim Ids As String = String.Join(",", sender.ToArray())
        sb.Append("SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,SortItem,IsRead,ReadTime,FormType FROM MedEdu_Forms ")
        If Ids.Count > 0 Then
            sb.Append(String.Format(" WHERE MedEduId IN ({0})", Ids))
        Else
            sb.Append(" WHERE 1=0 ")
        End If
        Dim retVal = Factory.SQLtoLinqCollection(Of MedEdu_Form)(sb.ToString(), db.Connection.ConnectionString)
        'Dim retVal = db.MedEdu_Forms.Where(Function(p) sender.Contains(p.MedEduId)).ToList()
        Return retVal
    End Function

    Public Function GetMedEduFormList(medEduId As Integer) As List(Of MedEdu_Form)
        Dim retVal = db.MedEdu_Forms.Where(Function(p) p.MedEduId = medEduId).ToList()
        Return retVal
    End Function

    Public Function GetTreatDocLinkList(heal_detail_no As String) As List(Of TreatDocLink)
        Dim retVal As New List(Of TreatDocLink)
        retVal = db.TreatDocLinks.Where(Function(p) p.heal_detail_no = heal_detail_no).ToList()
        Return retVal
    End Function

    Public Function GetTreatDocLinkList() As List(Of TreatDocLink)
        Dim retVal As New List(Of TreatDocLink)
        retVal = db.TreatDocLinks.ToList()
        Return retVal
    End Function

    Public Function FindPortraitRights(orderDateFrom As Date?,
                                       orderDateTo As Date?,
                                       doctorId As String,
                                       orderCreateId As String,
                                       portraitRightType As String,
                                       portraitRightNum As String,
                                       procedureTypeName As String,
                                       healDetailNo As String,
                                       customerId As String,
                                       displayAll As Boolean) As List(Of sp_FindPortraitRightResult)

        Return db.sp_FindPortraitRight(orderDateFrom,
                                       orderDateTo,
                                       doctorId,
                                       orderCreateId,
                                       portraitRightType,
                                       portraitRightNum,
                                       procedureTypeName,
                                       healDetailNo,
                                       customerId,
                                       displayAll).ToList()
    End Function

    Public Function GetFieldNameMappingList() As List(Of AppFormFieldNameMapping)
        Dim retVal As New List(Of AppFormFieldNameMapping)
        retVal = db.AppFormFieldNameMappings.ToList()
        Return retVal
    End Function

    Public Function GetFormDocList() As List(Of FormDoc)
        Dim retVal As New List(Of FormDoc)
        retVal = db.FormDocs.ToList()
        Return retVal
    End Function

    Public Function UpdatePortraitRightProcedureTypes(procedureTypeList As List(Of PortraitRightProcedureType)) As Object
        Dim rs As New ReturnStatus
        Try
            For Each item In procedureTypeList
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.PortraitRightProcedureTypes.FirstOrDefault(Function(p) p.ProcedureTypeName = item.ProcedureTypeName)
                        If qry Is Nothing Then
                            db.PortraitRightProcedureTypes.InsertOnSubmit(item)
                        End If
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = db.PortraitRightProcedureTypes.FirstOrDefault(Function(p) p.PortraitRightProcedureTypeId = item.PortraitRightProcedureTypeId)
                        If qry IsNot Nothing Then
                            qry.ProcedureTypeDescription = item.ProcedureTypeDescription
                            qry.UpdateDate = DateTime.Now
                            qry.UpdateUser = CurrentUser.instance.LoginInfo.emp_name
                            qry.IsEnabled = item.IsEnabled
                        End If
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.PortraitRightProcedureTypes.FirstOrDefault(Function(p) p.PortraitRightProcedureTypeId = item.PortraitRightProcedureTypeId)
                        If qry IsNot Nothing Then
                            db.PortraitRightProcedureTypes.DeleteOnSubmit(qry)
                        End If
                End Select
            Next

            db.SubmitChanges()

            Dim deletedItems = procedureTypeList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
            For Each item In deletedItems
                procedureTypeList.Remove(item)
            Next
            procedureTypeList.ForEach(Function(p) p.RecordState = BaseBeauty.enuRecordState.None)
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function GetElecDocs() As List(Of ElecDoc)
        Dim sql As New StringBuilder
        sql.Append(" SELECT e.PKey,e.FileName,e.FileType,e.FileDescription,e.FileSize,e.DateUpdate,e.UserUpdate,e.FormNum ")

        sql.Append(" , (SELECT COUNT(*) FROM TreatDocLink WHERE PkeyDoc = e.Pkey) As LinkedCount ")
        sql.Append(" FROM dbo.ElecDoc e ")
        Dim retVal = Factory.SQLtoLinqCollection(Of ElecDoc)(sql.ToString(), db.Connection.ConnectionString)
        Return retVal
    End Function

    Public Function GetElecDocFile(intPkey As Integer) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Dim edoc = db.ElecDocs.FirstOrDefault(Function(f) f.PKey = intPkey)
            Dim fileType As String = edoc.FileType
            retVal.Tag = String.Format("{0}_efile_{1}.pdf", edoc.FormNum, Date.Now.ToString("yyyyMMddhhss")) 'edoc.FileName
            Select Case fileType
                Case "URL"
                    retVal.Tag = edoc.FileName
                Case Else
                    Dim s As Stream = Nothing
                    Dim b As Byte() = Nothing
                    If edoc IsNot Nothing Then
                        If edoc.Data Is Nothing Then
                            Throw New Exception("無效的檔案,請再重新上傳檔案")
                        End If
                        b = edoc.Data.ToArray
                        s = New MemoryStream(edoc.Data.ToArray())
                    End If
                    retVal.Tag1 = b
            End Select
            retVal.message = fileType
            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function CreateWebUploadId() As Integer
        Dim webUploadId As Integer
        Dim createUser = CurrentUser.instance.LoginInfo.emp_name
        Dim newWebUpload = New WebUpload() With {
            .IsCompleted = 0,
            .CreateUser = createUser,
            .CreateDate = DateTime.Now}
        db.WebUploads.InsertOnSubmit(newWebUpload)
        db.SubmitChanges()
        webUploadId = newWebUpload.WebUploadId
        Return webUploadId
    End Function

    Public Function GetMedEduFormFile(id As Integer) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Dim edoc = db.MedEdu_Forms.Where(Function(f) f.Id = id).FirstOrDefault
            Dim fileType As String = edoc.FormType

            'Dim s As Stream = Nothing
            'If edoc IsNot Nothing Then
            '    s = New MemoryStream(edoc.FormData.ToArray())
            'End If
            'retVal.Tag = String.Format("{0}.pdf", edoc.FormName)

            'retVal.Tag1 = s

            Select Case fileType
                Case "URL"
                    retVal.Tag = edoc.UrlAddress
                Case Else
                    Dim s As Stream = Nothing
                    If edoc IsNot Nothing Then
                        If edoc.FormData Is Nothing Then
                            Dim pkeyDoc = edoc.PkeyDoc
                            Dim formNum = edoc.FormNum
                            Dim docFile = db.ElecDocs.FirstOrDefault(Function(f) f.PKey = pkeyDoc)
                            If docFile IsNot Nothing Then
                                s = New MemoryStream(docFile.Data.ToArray())
                            Else
                                docFile = db.ElecDocs.FirstOrDefault(Function(f) f.FormNum = formNum)
                                If docFile IsNot Nothing Then
                                    s = New MemoryStream(docFile.Data.ToArray())
                                End If
                            End If
                        Else
                            s = New MemoryStream(edoc.FormData.ToArray())
                        End If

                    End If
                    retVal.Tag = String.Format("{0}.pdf", edoc.FormName)
                    retVal.Tag1 = s
            End Select
            retVal.message = fileType


            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function GetPortraitRightbyId(portraitRightId As Integer) As PortraitRight
        Return db.PortraitRights.FirstOrDefault(Function(pr) pr.PortraitRightId = portraitRightId)
    End Function

    Public Function CheckWebUploadStatus(webUploadId As Integer) As ReturnStatus
        Dim retVal As New ReturnStatus
        Dim sql As String = "SELECT * FROM WebUpload WHERE WebUploadId = {0}"
        Dim wuObj = Factory.SQLtoLinqInstance(Of WebUpload)(String.Format(sql, webUploadId), db.Connection)

        If wuObj IsNot Nothing Then
            If wuObj.IsCompleted Then
                retVal.IsSuccess = True
            Else
                retVal.IsSuccess = False
                retVal.message = "還沒完成上傳檔案"
            End If
        Else
            retVal.IsSuccess = True
            retVal.message = "找不到 WebUploadId"
        End If

        db.Connection.Close()

        Return retVal
    End Function

    Public Function InsertElecDoc(sender As ElecDoc) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try

            db.ElecDocs.InsertOnSubmit(sender)
            db.SubmitChanges()

            Dim pkeyDoc = sender.PKey
            Dim formNum = sender.FormNum & ""
            If Not String.IsNullOrEmpty(formNum) Then
                Dim frm = db.FormDocs.Where(Function(p) p.PkeyDoc = pkeyDoc).FirstOrDefault
                If frm Is Nothing Then
                    frm = New FormDoc
                    With frm
                        .Pkey = Guid.NewGuid
                        db.FormDocs.InsertOnSubmit(frm)
                        .FormNum = formNum
                        .PkeyDoc = pkeyDoc
                        .FormType = sender.FileType
                    End With

                End If
                frm.FormName = sender.FileDescription
            End If
            db.SubmitChanges()

            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function DeleteElecDocs(sender As List(Of ElecDoc)) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Dim pkeys = sender.Select(Function(f) f.PKey).ToList()

            Dim delMedEduItems = db.MedEdu_Forms.Where(Function(p) pkeys.Contains(p.PkeyDoc)).ToList()
            Dim delLinks = db.TreatDocLinks.Where(Function(f) pkeys.Contains(f.PkeyDoc)).ToList()

            Dim delForms = db.FormDocs.Where(Function(f) pkeys.Contains(f.PkeyDoc)).ToList()
            Dim delFiles = db.ElecDocs.Where(Function(f) pkeys.Contains(f.PKey)).ToList()

            db.MedEdu_Forms.DeleteAllOnSubmit(delMedEduItems)
            db.TreatDocLinks.DeleteAllOnSubmit(delLinks)
            db.FormDocs.DeleteAllOnSubmit(delForms)
            db.ElecDocs.DeleteAllOnSubmit(delFiles)
            db.SubmitChanges()

            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function UpdateElecDoc(sender As ElecDoc, Optional pkey As Integer? = Nothing, Optional updateFileData As Boolean = False) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            If Not pkey.HasValue Then
                pkey = sender.PKey
            End If

            Dim qry = db.ElecDocs.FirstOrDefault(Function(p) p.PKey = pkey)
            If qry IsNot Nothing Then
                qry.FileDescription = sender.FileDescription
                qry.FormNum = sender.FormNum
                qry.FileName = sender.FileName
                'qry.Data = sender.Data
                qry.FileSize = sender.FileSize
                qry.FileType = sender.FileType
                qry.UserUpdate = sender.UserUpdate
                If updateFileData Then
                    qry.Data = sender.Data
                End If
                qry.DateUpdate = sender.DateUpdate

                Dim frm = db.FormDocs.FirstOrDefault(Function(p) p.PkeyDoc = pkey)
                If frm IsNot Nothing Then
                    frm.FormNum = sender.FormNum
                    frm.FormName = sender.FileDescription
                Else
                    If Not String.IsNullOrEmpty(sender.FormNum) Then
                        frm = db.FormDocs.FirstOrDefault(Function(p) p.FormNum = sender.FormNum)
                        If frm Is Nothing Then
                            frm = New FormDoc
                            frm.Pkey = Guid.NewGuid
                            db.FormDocs.InsertOnSubmit(frm)
                            frm.FormNum = sender.FormNum
                        End If
                        frm.PkeyDoc = pkey
                        frm.FormName = sender.FileDescription
                        frm.FormType = sender.FileType

                        'Else
                        '    frm = db.FormDocs.FirstOrDefault(Function(p) p.FormNum = "")
                        '    If frm Is Nothing Then
                        '        frm = New FormDoc
                        '        frm.Pkey = Guid.NewGuid
                        '        db.FormDocs.InsertOnSubmit(frm)
                        '    End If
                        '    frm.PkeyDoc = pkey
                        '    frm.FormName = sender.FileDescription
                        '    frm.FormType = sender.FileType

                    End If

                End If
                db.SubmitChanges()
            End If

            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function UpdateElecDocDescr(sender As ElecDoc, Optional pkey As Integer? = Nothing) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            If Not pkey.HasValue Then
                pkey = sender.PKey
            End If

            Dim qry = db.ElecDocs.FirstOrDefault(Function(p) p.PKey = pkey)
            If qry IsNot Nothing Then
                qry.FileDescription = sender.FileDescription
                qry.FormNum = sender.FormNum
                qry.FileName = sender.FileName
                qry.FileSize = sender.FileSize
                qry.FileType = sender.FileType
                qry.UserUpdate = sender.UserUpdate
                qry.DateUpdate = sender.DateUpdate

                Dim frm = db.FormDocs.FirstOrDefault(Function(p) p.PkeyDoc = pkey)
                If frm IsNot Nothing Then
                    frm.FormNum = sender.FormNum
                    frm.FormName = sender.FileDescription
                Else
                    If Not String.IsNullOrEmpty(sender.FormNum) Then
                        frm = db.FormDocs.FirstOrDefault(Function(p) p.FormNum = sender.FormNum)
                        If frm Is Nothing Then
                            frm = New FormDoc
                            frm.Pkey = Guid.NewGuid
                            db.FormDocs.InsertOnSubmit(frm)
                            frm.FormNum = sender.FormNum
                        End If
                        frm.PkeyDoc = pkey
                        frm.FormName = sender.FileDescription
                        frm.FormType = sender.FileType

                    End If

                End If
                db.SubmitChanges()
            End If

            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function UpdateAppFormFieldNameMapping(sender As AppFormFieldNameMapping) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Dim appFieldName = sender.AppFieldName
            Dim qry = db.AppFormFieldNameMappings.FirstOrDefault(Function(p) p.AppFieldName = appFieldName)
            If qry IsNot Nothing Then
                qry.FormFieldName = sender.FormFieldName
                qry.IsDisabled = sender.IsDisabled

                db.SubmitChanges()
            End If

            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function UpdateTreatDocLink(sender As List(Of TreatDocLink)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            For Each item In sender
                Dim pkey As Guid = item.Pkey
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim link = db.TreatDocLinks.FirstOrDefault(Function(f) f.Pkey = pkey)
                        If link IsNot Nothing Then
                            db.TreatDocLinks.DeleteOnSubmit(link)
                        End If
                        db.TreatDocLinks.InsertOnSubmit(item)
                    Case BaseBeauty.enuRecordState.Modified
                        Dim link = db.TreatDocLinks.FirstOrDefault(Function(f) f.Pkey = pkey)
                        If link IsNot Nothing Then
                            link.SortItem = item.SortItem

                        End If
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim link = db.TreatDocLinks.FirstOrDefault(Function(f) f.Pkey = pkey)
                        If link IsNot Nothing Then
                            db.TreatDocLinks.DeleteOnSubmit(link)
                        End If
                End Select
            Next
            db.SubmitChanges()


            Dim delItems = sender.Where(Function(f) f.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
            For Each delItem In delItems
                sender.Remove(delItem)
            Next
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

    Public Function UpdateMedEduForms(sender As List(Of MedEdu_Form)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            For Each item In sender
                Dim id As Integer = item.Id
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.MedEdu_Forms.InsertOnSubmit(item)
                    Case BaseBeauty.enuRecordState.Modified
                        Dim frm = db.MedEdu_Forms.FirstOrDefault(Function(f) f.Id = id)
                        If frm IsNot Nothing Then
                            frm.SortItem = item.SortItem
                        End If
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim frm = db.MedEdu_Forms.FirstOrDefault(Function(f) f.Id = id)
                        If frm IsNot Nothing Then
                            db.MedEdu_Forms.DeleteOnSubmit(frm)
                        End If
                End Select
            Next
            db.SubmitChanges()


            Dim delItems = sender.Where(Function(f) f.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
            For Each delItem In delItems
                sender.Remove(delItem)
            Next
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

    Public Function GetAppFormNameMapping() As List(Of AppFormFieldNameMapping)
        Dim retVal As New List(Of AppFormFieldNameMapping)
        retVal = db.AppFormFieldNameMappings.Where(Function(f) f.IsDisabled = False).ToList()
        Return retVal
    End Function

    Public Function GetAppFormNameValueMapping(Optional custId As String = "", Optional healDetailNo As String = "", Optional docId1 As String = "", Optional docId2 As String = "") As List(Of sp_GetFieldNameMappingResult)
        Dim retVal As New List(Of sp_GetFieldNameMappingResult)
        retVal = db.sp_GetFieldNameMapping(custId, healDetailNo, docId1, docId2).ToList()
        Return retVal
    End Function

    Public Function GetLinkedItemsByPkeyDoc(pkeyDoc As Integer) As List(Of TreatDocLink)
        Dim retVal As New List(Of TreatDocLink)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT t.*, dtl.full_name　FROM edoc.dbo.TreatDocLink t ")
        sb.Append(" Left Join clinic.dbo.heal_detail dtl ON dtl.heal_detail_no = t.heal_detail_no ")
        sb.Append(String.Format(" WHERE t.PkeyDoc = {0} ", pkeyDoc))
        retVal = Factory.SQLtoLinqCollection(Of TreatDocLink)(sb.ToString(), db.Connection.ConnectionString)
        Return retVal
    End Function

    Public Function UpdateTreatDocLinkByPkeyDoc(pkeyDoc As Integer, sender As List(Of TreatDocLink)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim delItems = db.TreatDocLinks.Where(Function(f) f.PkeyDoc = pkeyDoc).ToList()
            db.TreatDocLinks.DeleteAllOnSubmit(delItems)
            db.SubmitChanges()
            For Each item In sender
                db.TreatDocLinks.InsertOnSubmit(item)
            Next
            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Friend Sub LoadOrderPortraitRight(ByRef retval As ord010)
        Dim orderNumber = retval.order_num
        Dim portraitRightOrder = db.PortraitRightOrd010s.Include(Function(x) x.PortraitRight).Include(Function(y) y.PortraitRight.PortraitRightAttachments).FirstOrDefault(Function(f) f.order_num = orderNumber AndAlso Not f.PortraitRight.CancellationDate.HasValue)
        If portraitRightOrder?.PortraitRight IsNot Nothing Then
            With portraitRightOrder.PortraitRight
                retval.HasPortraitRight = True
                retval.PortraitRightNumber = .PortraitRightNumber
                retval.PortraitRightSystemNumber = .PortraitRightSystemNumber
                retval.PortraitRightProcedureType = .ProcedureTypeName
                retval.PortraitRightType = .PortraitRightType

                If .PortraitRightAttachments.Count > 0 Then
                    retval.HasPortraitRightFileUploaded = True
                End If
                retval.PortraitRightAttachments = .PortraitRightAttachments
            End With
        Else
            retval.HasPortraitRight = False
            retval.PortraitRightNumber = String.Empty
            retval.PortraitRightSystemNumber = String.Empty
            retval.PortraitRightType = String.Empty
            retval.PortraitRightProcedureType = String.Empty
            retval.HasPortraitRightFileUploaded = False
            retval.PortraitRightAttachments = New Data.Linq.EntitySet(Of PortraitRightAttachment)
        End If
    End Sub

    ''' <summary>
    ''' 更新肖像權
    ''' </summary>
    ''' <param name="ord">Ord010 instance</param>
    Friend Sub UpdateOrderPortraitRight(ByRef ord As ord010)
        Dim orderNumber = ord.order_num
        Dim userName As String = CurrentUser.instance.LoginInfo.emp_name

        If String.IsNullOrEmpty(ord.PortraitRightNumber) Then
            ord.PortraitRightNumber = ord.order_num
        End If
        ord.PortraitRightProcedureType &= ""


        Dim portraitRightOrder = db.PortraitRightOrd010s.Include(Function(pr) pr.PortraitRight).Include(Function(pr) pr.PortraitRight.PortraitRightAttachments).FirstOrDefault(Function(pr) pr.order_num = orderNumber AndAlso Not pr.PortraitRight.CancellationDate.HasValue)

        ' 肖像權系統編號目前先用訂單編號帶入，之後如果有獨立的肖像權系統編號產生邏輯，再修改這裡的帶入方式
        If ord.HasPortraitRight Then
            ' 如果沒有找到對應的肖像權訂單，則建立一筆新的肖像權訂單資料
            If portraitRightOrder Is Nothing Then
                portraitRightOrder = New PortraitRightOrd010() With {
                    .order_num = orderNumber,
                    .CreateDate = DateTime.Now,
                    .CreateUser = userName
                    }

                db.PortraitRightOrd010s.InsertOnSubmit(portraitRightOrder)

            End If



            If portraitRightOrder.PortraitRight Is Nothing Then
                Dim PortraitRightSystemNumber As String = GetPortraitRightSystemNumber()
                Dim newPortraitRight = New PortraitRight() With {
                .PortraitRightSystemNumber = PortraitRightSystemNumber,
                .CreateUser = userName,
                .CreateDate = DateTime.Now,
                .CustomerId = ord.cust_id,
                .CustomerName = ord.cust_name}

                portraitRightOrder.PortraitRight = newPortraitRight
            Else
                With portraitRightOrder.PortraitRight
                    .UpdateUser = userName
                    .UpdateDate = DateTime.Now
                End With
            End If

            '肖像權編碼值欄位取消, 肖像權編碼值以訂單編號帶入 modified on 2026.11.26 by 瑛偵
            If String.IsNullOrEmpty(portraitRightOrder.PortraitRight?.PortraitRightNumber) Then
                portraitRightOrder.PortraitRight.PortraitRightNumber = orderNumber
            End If
            portraitRightOrder.PortraitRight.ProcedureTypeName &= ""

            With portraitRightOrder.PortraitRight
                .PortraitRightNumber = ord.PortraitRightNumber
                .PortraitRightType = ord.PortraitRightType
                .ProcedureTypeName = ord.PortraitRightProcedureType
                .Status = String.Empty
            End With
            Dim attList = ord.PortraitRightAttachments.ToList()
            portraitRightOrder.PortraitRight.PortraitRightAttachments.Clear()
            For Each att In attList
                portraitRightOrder.PortraitRight.PortraitRightAttachments.Add(att)
            Next

        Else
            ' 如果訂單取消肖像權，但資料庫中仍有該訂單的肖像權資料，則將其狀態更新為"取消"
            If portraitRightOrder?.PortraitRight IsNot Nothing Then
                With portraitRightOrder.PortraitRight
                    .UpdateUser = userName
                    .UpdateDate = DateTime.Now
                    .Status = "取消"
                    .CancellationDate = DateTime.Now
                End With
            End If
        End If
        db.SubmitChanges()
        ord.PortraitRightSystemNumber = portraitRightOrder?.PortraitRight?.PortraitRightSystemNumber
    End Sub

    Private Function GetPortraitRightSystemNumber() As String
        Dim portraitRightSystemNumber As String = String.Empty
        Dim prePortraitRightSystemNumber As String = String.Format("{0}{1}", DateTime.Now.Year - 1911, DateTime.Now.ToString("MMdd"))
        Dim portraitRight = db.PortraitRights.Where(Function(pr) pr.PortraitRightSystemNumber.StartsWith(prePortraitRightSystemNumber)).OrderByDescending(Function(pr) pr.CreateDate).FirstOrDefault()
        If portraitRight Is Nothing Then
            portraitRightSystemNumber = String.Format("{0}01", prePortraitRightSystemNumber)
        Else
            Dim lastNumberStr = portraitRight.PortraitRightSystemNumber.Substring(prePortraitRightSystemNumber.Length)
            If Integer.TryParse(lastNumberStr, Nothing) Then
                Dim lastNumber As Integer = Convert.ToInt32(lastNumberStr)
                portraitRightSystemNumber = String.Format("{0}{1:00}", prePortraitRightSystemNumber, lastNumber + 1)
            Else
                portraitRightSystemNumber = String.Format("{0}01", prePortraitRightSystemNumber)
            End If
        End If

        Return portraitRightSystemNumber
    End Function

    Public Function ValidatePortraitRightOrderNum(orderNum As String, custId As String, custName As String) As ReturnStatus
        Dim rs As New ReturnStatus() With {
            .IsSuccess = True,
            .message = String.Empty
        }

        Dim proObj = db.PortraitRightOrd010s.Include(Function(pro) pro.PortraitRight).FirstOrDefault(Function(pr) pr.order_num = orderNum)
        If proObj Is Nothing OrElse proObj.PortraitRight Is Nothing Then
            rs.IsSuccess = False
            rs.message = $"- 訂單編號 {orderNum} 沒有對應的肖像權合約，請確認訂單是否包含肖像權合約"
        Else
            Dim ord = OrderFactory.GetOrderByOrderNum(orderNum)
            If ord IsNot Nothing Then
                If ord.cust_id <> custId Then
                    rs.IsSuccess = False
                    rs.message = $"- 訂單編號 {orderNum} 的客戶 {ord.cust_name} 與目前檔案索引的客戶 {custName} 不符，請確認訂單資料是否正確"
                End If
            Else
                rs.IsSuccess = False
                rs.message = $"- 訂單編號 {orderNum} 不存在"
            End If
        End If
        Return rs
    End Function

    Public Function UpdatePortraitRightFileDataByOrderNum(orderNum As String, portraitRightNumber As String, tocList As List(Of v_img_toc)) As ReturnStatus
        Dim rs As New ReturnStatus()
        Dim userName As String = CurrentUser.instance.LoginInfo.emp_name
        Try
            Dim attachmentList As New Data.Linq.EntitySet(Of PortraitRightAttachment)

            Dim prObj = db.PortraitRightOrd010s _
                .Include(Function(pr) pr.PortraitRight) _
                .Include(Function(f) f.PortraitRight.PortraitRightAttachments) _
                .FirstOrDefault(Function(pr) pr.order_num = orderNum AndAlso Not pr.PortraitRight.CancellationDate.HasValue)

            If prObj Is Nothing OrElse prObj.PortraitRight Is Nothing Then
                Throw New Exception("訂單編號未包含肖像權合約，無法更新回訂單肖像權資料")
            End If
            With prObj.PortraitRight
                .PortraitRightNumber = portraitRightNumber
                .Status = "照片系統"
                .UpdateDate = DateTime.Now
                .UpdateUser = CurrentUser.instance.LoginInfo.emp_name
                '.PortraitRightAttachments = attachmentList
            End With

            For Each toc In tocList
                Dim att As New PortraitRightAttachment
                Dim directoryPath As String = toc.directory_path
                Dim fileName As String = toc.file_name
                Dim fileExtension As String = toc.file_type
                Dim fullFilePath As String = System.IO.Path.Combine(directoryPath, fileName)
                '取得檔案binary data
                Dim fileData As Byte() = System.IO.File.ReadAllBytes(fullFilePath)


                If prObj.PortraitRight.PortraitRightAttachments.Where(Function(a) a.FileName = fileName).Any Then
                    Continue For
                End If

                att.Data = fileData
                att.FileName = fileName
                att.FileExtension = fileExtension
                att.CreateUser = userName
                att.CreateDate = DateTime.Now

                attachmentList.Add(att)
            Next
            'prObj.PortraitRight.PortraitRightAttachments.Clear()
            prObj.PortraitRight.PortraitRightAttachments.AddRange(attachmentList)
            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try


        Return rs
    End Function

    Public Function GetPortraitRightAttachmentsByOrderNum(orderNum As String) As Data.Linq.EntitySet(Of PortraitRightAttachment)
        Dim prObj = db.PortraitRightOrd010s _
            .Include(Function(pr) pr.PortraitRight) _
            .Include(Function(f) f.PortraitRight.PortraitRightAttachments) _
            .FirstOrDefault(Function(pr) pr.order_num = orderNum AndAlso Not pr.PortraitRight.CancellationDate.HasValue)
        If prObj IsNot Nothing _
            AndAlso prObj.PortraitRight IsNot Nothing Then
            Return prObj.PortraitRight.PortraitRightAttachments
        End If
        Return New Data.Linq.EntitySet(Of PortraitRightAttachment)
    End Function

    Public Function GetPortraitRightAttachmentsByPortraitRightId(portraitRightId As Integer) As Data.Linq.EntitySet(Of PortraitRightAttachment)
        Dim prObj = db.PortraitRightOrd010s _
            .Include(Function(pr) pr.PortraitRight) _
            .Include(Function(f) f.PortraitRight.PortraitRightAttachments) _
            .FirstOrDefault(Function(pr) pr.PortraitRightId = portraitRightId)
        If prObj IsNot Nothing Then
            Return prObj.PortraitRight.PortraitRightAttachments
        End If
        Return New Data.Linq.EntitySet(Of PortraitRightAttachment)
    End Function
End Class
