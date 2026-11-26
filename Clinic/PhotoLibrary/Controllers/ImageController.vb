Imports BeautyDAL
Imports System.IO
Imports System.Text
Imports BeautyBase.Factory

Public Class ImageController
    Shared img_root_dir As String = ""
    Shared _Configs As List(Of img_config)
    Public Const DATE_TAKEN As Integer = &H9003

    Public Shared Property Configs() As List(Of img_config)
        Get
            Return _Configs
        End Get
        Set(ByVal value As List(Of img_config))
            _Configs = value
        End Set
    End Property

    'Shared connstr As String = BeautyBase.Factory.ConnStr
    Shared _instance As ImageController = Nothing
    Public Shared ReadOnly Property instance() As ImageController
        Get
            If Configs Is Nothing Then
                RefreshConfigs()
            End If
            If _instance Is Nothing Then
                _instance = New ImageController
            End If
            Return _instance
        End Get
    End Property

    Shared Sub RefreshConfigs()
        'Dim conn = BeautyBase.Factory.ConnStr
        Using db As New ImageDataClassesDataContext(ConnStr)
            Configs = db.img_configs.ToList
            Dim qry = Configs.Where(Function(p) p.conf_name = "img_root_dir").FirstOrDefault
            If qry IsNot Nothing Then
                img_root_dir = qry.conf_value
            Else
                Dim newConfig As New img_config
                newConfig.conf_name = "img_root_dir"
                newConfig.conf_value = ""
                db.img_configs.InsertOnSubmit(newConfig)
                db.SubmitChanges()
            End If
        End Using
    End Sub
    Public Event SearchFileProgress(total_count As Integer)
    Function SearchUnindexFiles() As List(Of FileInfo)
        Dim DirPath = ImageFactory.instance.UnindexedPath
        search_total_count = 0
        If SearchedFiles Is Nothing Then
            SearchedFiles = New List(Of FileInfo)
        End If
        SearchedFiles.Clear()
        ProcessFileSystemInfosByDir(DirPath)
        Return SearchedFiles
    End Function
    Dim search_total_count As Integer = 0
    Dim SearchedFiles As List(Of FileInfo)

    Sub ProcessFileSystemInfosByDir(dirPath As String)
        Try
            Dim dir = My.Computer.FileSystem.GetDirectoryInfo(dirPath)
            Dim exts() As String = {".bmp", ".png", ".jpg", ".gif"}
            Dim flst = dir.GetFiles.ToList().Where(Function(p) exts.Contains(p.Extension.ToLower())).ToList()
            SearchedFiles.AddRange(flst)
            RaiseEvent SearchFileProgress(SearchedFiles.Count)
            For Each dirInfo In dir.GetDirectories.Select(Function(p) p.FullName).ToList()
                ProcessFileSystemInfosByDir(dirInfo)
            Next
        Catch ex As Exception
            'Silence
            Dim msg As String = ex.Message
        End Try
    End Sub

    Shared Function ConvertImgTocToView(sender As img_toc) As v_img_toc
        Dim retVal As New v_img_toc
        With retVal
            .toc_id = sender.toc_id
            .source_directory_path = sender.source_directory_path
            .source_file_name = sender.source_file_name
            .directory_path = sender.directory_path
            .file_name = sender.file_name
            .file_type = sender.file_type
            .file_size = sender.file_size
            .create_date = sender.create_date
            .is_deleted = sender.is_deleted
            .create_name = sender.create_name
            .doc_name = sender.create_name
            .doc_descr = sender.doc_descr
            .cust_id = sender.cust_id
            .cust_name = sender.cust_name
            .cust_birthday = sender.cust_birthday
            .doctor = sender.doctor
            .doctor_id = sender.doctor_id
            .doctor = sender.doctor
            .period = sender.period
            .photo_time = sender.photo_time
        End With
        Return retVal
    End Function

    Shared Function ConvertViewToImgToc(sender As v_img_toc) As img_toc
        Dim retVal As New img_toc
        With retVal
            .toc_id = sender.toc_id
            .source_directory_path = sender.source_directory_path
            .source_file_name = sender.source_file_name
            .directory_path = sender.directory_path
            .file_name = sender.file_name
            .file_type = sender.file_type
            .file_size = sender.file_size
            .create_date = sender.create_date
            .is_deleted = sender.is_deleted
            .create_name = sender.create_name
            .doc_name = sender.create_name
            .doc_descr = sender.doc_descr
            .cust_id = sender.cust_id
            .cust_name = sender.cust_name
            .cust_birthday = sender.cust_birthday
            .doctor = sender.doctor
            .doctor_id = sender.doctor_id
            .doctor = sender.doctor
            .period = sender.period
            .photo_time = sender.photo_time
        End With
        Return retVal
    End Function

    Public Function IndexPhoto(lst As List(Of v_img_toc), unindex_dbList As List(Of img_unindex_db)) As ReturnStatus
        Dim db As New BeautyDCDataContext(connstr)
        Dim dbImg As New ImageDataClassesDataContext(connstr)

        If PhotoMain.uidx_path.StartsWith("\\") Then
            UNC.UNCAccess.NetUseDelete(PhotoMain.uidx_path)
        End If
        If PhotoMain.idx_path.StartsWith("\\") Then
            UNC.UNCAccess.NetUseDelete(PhotoMain.idx_path)
        End If

        Dim rs As New ReturnStatus
        Dim SrcPath = ImageFactory.instance.UnindexedPath
        Dim DirPath = ImageFactory.instance.IndexedPath

        Try
            Dim index_date As Date = Factory.ServerDateTime
            If Not DirPath.EndsWith("\") Then
                DirPath &= "\"
            End If
            Dim svrDate = Factory.ServerDateTime


            For Each v_item In lst
                Dim src_dir_path As String = v_item.source_directory_path
                If Not src_dir_path.EndsWith("\") Then
                    src_dir_path &= "\"
                End If
                Dim src_path As String = String.Format("{0}{1}", src_dir_path, v_item.source_file_name)

                Dim bol As Boolean = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex)
                Dim bData As Byte()
                Dim br As BinaryReader = New BinaryReader(System.IO.File.OpenRead(src_path))
                bData = br.ReadBytes(br.BaseStream.Length)
                Dim ms As MemoryStream = New MemoryStream(bData, 0, bData.Length)
                ms.Write(bData, 0, bData.Length)
                'ms.Close()
                br.Close()

                Dim cust_id As String = v_item.cust_id
                Dim cust_name As String = v_item.cust_name
                Dim photoPath As String = ""
                Dim cust_dir As String = String.Format("{0}-{1}", cust_id, cust_name)
                If Not String.IsNullOrEmpty(cust_dir) Then
                    photoPath = String.Format("{0}{1}\", DirPath, cust_dir)
                Else
                    photoPath = String.Format("{0}{1}\", DirPath, "OTHERS")
                End If

                bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                If Not My.Computer.FileSystem.DirectoryExists(photoPath) Then
                    My.Computer.FileSystem.CreateDirectory(photoPath)
                End If
                Dim file_name = GetFileName(v_item.file_type, cust_name)
                Dim target_path As String = String.Format("{0}{1}", photoPath, file_name)

                Dim fs As New FileStream(target_path, FileMode.OpenOrCreate)
                ms.WriteTo(fs)
                fs.Close()
                ms.Close()

                bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex)
                My.Computer.FileSystem.DeleteFile(src_path)
                'My.Computer.FileSystem.MoveFile(src_path, target_path)

                Try
                    v_item.directory_path = photoPath
                    v_item.file_name = file_name
                    v_item.create_date = svrDate
                    Dim toc As img_toc = ConvertViewToImgToc(v_item)
                    dbImg.img_tocs.InsertOnSubmit(toc)
                    'Store img_toc
                    dbImg.SubmitChanges()
                    'Store img_prop_val
                    If toc.toc_id > 0 Then
                        Dim toc_id = toc.toc_id

                        Dim propList = dbImg.img_prop_vals.Where(Function(p) p.toc_id = toc_id).ToList
                        dbImg.img_prop_vals.DeleteAllOnSubmit(propList)
                        Dim newProp As img_prop_val = Nothing
                        Dim doc_name As String = toc.doc_name
                        Dim str_val As String = ""

                        Dim date_val As Date? = toc.cust_birthday
                        str_val = toc.cust_name & ""
                        If Not String.IsNullOrEmpty(str_val) Then
                            newProp = New img_prop_val
                            dbImg.img_prop_vals.InsertOnSubmit(newProp)
                            With newProp
                                .toc_id = toc_id
                                .prop_name = "客戶姓名"
                                .str_val = str_val
                            End With
                        End If
                        str_val = toc.cust_id & ""
                        If Not String.IsNullOrEmpty(str_val) Then
                            newProp = New img_prop_val
                            dbImg.img_prop_vals.InsertOnSubmit(newProp)
                            With newProp
                                .toc_id = toc_id
                                .prop_name = "客戶編號"
                                .str_val = str_val
                            End With
                        End If
                        Dim cust_birthday = toc.cust_birthday

                        If date_val.HasValue Then
                            newProp = New img_prop_val
                            dbImg.img_prop_vals.InsertOnSubmit(newProp)
                            With newProp
                                .toc_id = toc_id
                                .prop_name = "客戶生日"
                                .date_val = date_val
                            End With
                        End If

                        newProp = New img_prop_val
                        dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        With newProp
                            .toc_id = toc_id
                            .prop_name = "索引日期"
                            .date_val = index_date
                        End With

                        newProp = New img_prop_val
                        dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        With newProp
                            .toc_id = toc_id
                            .prop_name = "建立日期"
                            .date_val = v_item.photo_time
                        End With

                        dbImg.SubmitChanges()



                        'If Not String.IsNullOrEmpty(item.doc_name) Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "文件名稱"
                        '        .str_val = item.doc_name
                        '    End With
                        'End If
                        'If Not String.IsNullOrEmpty(item.doc_descr) Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "文件說明"
                        '        .str_val = item.doc_descr
                        '    End With
                        'End If

                        'str_val = item.doctor
                        'If Not String.IsNullOrEmpty(str_val) Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "醫生姓名"
                        '        .str_val = str_val
                        '    End With
                        'End If

                        'str_val = item.doctor_id
                        'If Not String.IsNullOrEmpty(str_val) Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "醫生ID"
                        '        .str_val = str_val
                        '    End With
                        'End If

                        'str_val = item.period
                        'If Not String.IsNullOrEmpty(str_val) Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "區間"
                        '        .str_val = str_val
                        '    End With
                        'End If

                        'date_val = item.photo_time
                        'If date_val.HasValue Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "建立日期"
                        '        .date_val = date_val
                        '    End With
                        'End If

                        'str_val = item.heal_detail_no
                        'If Not String.IsNullOrEmpty(str_val) Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "療程項目"
                        '        .str_val = str_val
                        '    End With
                        'End If

                        'date_val = item.index_date
                        'If date_val.HasValue Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "索引日期"
                        '        .date_val = date_val
                        '    End With
                        'End If

                        'Dim bool_val As Boolean? = Nothing
                        'bool_val = item.profile
                        'If bool_val.HasValue Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "簡介照"
                        '        .bit_val = bool_val
                        '    End With
                        'End If
                        'bool_val = item.display
                        'If bool_val.HasValue Then
                        '    newProp = New img_prop_val
                        '    dbImg.img_prop_vals.InsertOnSubmit(newProp)
                        '    With newProp
                        '        .toc_id = toc_id
                        '        .prop_name = "展示"
                        '        .bit_val = bool_val
                        '    End With
                        'End If
                    Else
                        Throw New Exception("未產生TOC ID")


                    End If
                Catch ex As Exception
                    My.Computer.FileSystem.MoveFile(target_path, src_path)
                    Throw ex
                End Try

            Next

            Dim pkeys = unindex_dbList.Select(Function(p) p.pkey).ToList
            Dim qryUnindex = dbImg.img_unindex_dbs.Where(Function(p) pkeys.Contains(p.pkey)).ToList
            If qryUnindex.Count > 0 Then
                dbImg.img_unindex_dbs.DeleteAllOnSubmit(qryUnindex)
                dbImg.SubmitChanges()
            End If
            rs.IsSuccess = True
        Catch ex1 As Exception
            rs.IsSuccess = False
            rs.message = ex1.Message
        End Try
        Return rs
    End Function

    Dim PropNames As List(Of img_prop_name) = Nothing

    Function GetPropName(prop_name As String) As img_prop_name
        If PropNames Is Nothing Then
            Dim db As New ImageDataClassesDataContext(connstr)
            PropNames = db.img_prop_names.Where(Function(p) p.is_deleted = False).ToList
        End If
        Dim retVal = PropNames.Where(Function(p) p.prop_name = prop_name).FirstOrDefault
        Return retVal
    End Function

    Function GetFileName(file_type As String, Optional cust_name As String = "") As String
        Dim svrDate = Factory.ServerDateTime
        Dim retVal As String = ""
        Dim db As New BeautyDCDataContext(connstr)
        Dim NewNum = Factory.GetNextNum("IMG")
        If Not String.IsNullOrEmpty(cust_name) Then
            retVal = String.Format("{0}_{1}_{2}.{3}", cust_name, svrDate.ToString("yyyyMMdd"), NewNum, (file_type & "").ToLower())
        Else
            retVal = String.Format("{0}_{1}.{2}", svrDate.ToString("yyyyMMdd"), NewNum, (file_type & "").ToLower())
        End If

        Return retVal
    End Function

    Function LoadindexedFiles() As List(Of v_img_toc)
        Dim retVal As List(Of v_img_toc)
        Using db As New ImageDataClassesDataContext(connstr)
            retVal = db.v_img_tocs.Where(Function(p) p.is_deleted = False).ToList
            'Dim deleted_tocs As New List(Of Integer)
            'For Each item In retVal
            '    If Not item.directory_path.EndsWith("\") Then
            '        item.directory_path &= "\"
            '    End If
            '    Dim full_path As String = String.Format("{0}{1}", item.directory_path, item.file_name)
            '    If Not My.Computer.FileSystem.FileExists(full_path) Then
            '        item.is_deleted = True
            '        deleted_tocs.Add(item.toc_id)
            '    End If
            'Next
            'Dim deleted_list = db.img_tocs.Where(Function(p) p.is_deleted = False AndAlso deleted_tocs.Contains(p.toc_id)).ToList
            'If deleted_list.Count > 0 Then
            '    For Each itemm In deleted_list
            '        itemm.is_deleted = True
            '    Next
            '    db.SubmitChanges()
            'End If
        End Using
        Return retVal.Where(Function(p) p.is_deleted = False).ToList
    End Function

    Function GetImgTocList(dic As Dictionary(Of String, Object)) As List(Of v_img_toc)
        Dim retVal As New List(Of v_img_toc)
        Dim doc_name As String = ""
        If dic.Keys.Contains("doc_name") Then
            doc_name = dic("doc_name")
        End If
        Dim doc_descr As String = ""
        If dic.Keys.Contains("doc_descr") Then
            doc_descr = dic("doc_descr")
        End If
        Dim cust_id As String = ""
        If dic.Keys.Contains("cust_id") Then
            cust_id = dic("cust_id")
        End If
        Dim doctor_id As String = ""
        If dic.Keys.Contains("doctor_id") Then
            doctor_id = dic("doctor_id")
        End If
        Dim period As String = ""
        If dic.Keys.Contains("period") Then
            period = dic("period")
        End If
        Dim photo_time As Date? = Nothing
        If dic.Keys.Contains("photo_time") Then
            photo_time = dic("photo_time")
        End If
        Dim profile As Boolean? = Nothing
        If dic.Keys.Contains("profile") Then
            profile = dic("profile")
        End If
        Dim index_date As Date? = Nothing
        If dic.Keys.Contains("index_date") Then
            index_date = dic("index_date")
        End If
        Dim heal_detail_no As String = ""
        If dic.Keys.Contains("heal_detail_no") Then
            heal_detail_no = dic("heal_detail_no")
        End If
        Dim display As Boolean? = Nothing
        If dic.Keys.Contains("display") Then
            display = dic("display")
        End If

        Dim pr_agreement As Boolean? = Nothing
        If dic.Keys.Contains("pr_agreement") Then
            pr_agreement = dic("pr_agreement")
        End If
        Dim pr_num As String = ""
        If dic.Keys.Contains("pr_num") Then
            pr_num = dic("pr_num")
        End If
        Dim order_num As String = ""
        If dic.Keys.Contains("order_num") Then
            order_num = dic("order_num")
        End If

        Dim sb As New StringBuilder
        sb.Append(" SELECT toc.* ")
        sb.Append(" FROM v_img_toc toc ")
        sb.Append(" WHERE toc.is_deleted = 0 ")

        'sb.Append(" And toc.toc_id IN ( ")
        'sb.Append(" SELECT distinct toc_id FROM img_prop_val ")
        'sb.Append(" WHERE 1=1 ")

        Dim hasConditions As Boolean = False
        If Not String.IsNullOrEmpty(doc_name) Then
            hasConditions = True
            sb.Append(String.Format(" And toc.doc_name = '%{0}%' ", doc_name))
        End If
        If Not String.IsNullOrEmpty(doc_descr) Then
            hasConditions = True
            sb.Append(String.Format(" AND toc.doc_descr like '%{0}%' ", doc_descr))
        End If
        If Not String.IsNullOrEmpty(cust_id) Then
            hasConditions = True
            sb.Append(String.Format(" AND toc.cust_id = '{0}' ", cust_id))
        End If
        If Not String.IsNullOrEmpty(doctor_id) Then
            hasConditions = True
            sb.Append(String.Format(" AND toc.doctor_id = '{0}' ", doctor_id))
        End If
        If Not String.IsNullOrEmpty(period) Then
            hasConditions = True
            sb.Append(String.Format(" AND toc.period = '{0}' ", period))
        End If
        If photo_time.HasValue Then
            hasConditions = True
            sb.Append(String.Format(" AND toc.photo_time = '{0}' ", photo_time.Value.ToString("yyyy/MM/dd")))
        End If
        If pr_agreement.HasValue AndAlso pr_agreement.Value Then
            hasConditions = True
            sb.Append(" AND toc.portraitright_agreement = 1 ")
        End If
        If Not String.IsNullOrEmpty(pr_num) Then
            hasConditions = True
            sb.Append(String.Format(" AND toc.portraitright_num = '{0}' ", pr_num))
        End If
        If Not String.IsNullOrEmpty(order_num) Then
            hasConditions = True
            sb.Append(String.Format(" AND toc.order_num = '{0}' ", order_num))
        End If

        If Not hasConditions Then
            sb.Clear()
            sb.Append(" SELECT toc.* ")
            sb.Append(" FROM v_img_toc toc ")
            sb.Append(" WHERE toc.is_deleted = 0 ")
        End If

        Dim db As New ImageDataClassesDataContext(connstr)
        retVal = db.ExecuteQuery(Of v_img_toc)(sb.ToString()).ToList
        Return retVal
    End Function

    Public Function UpdateToc(toc As v_img_toc) As ReturnStatus
        Dim db As New BeautyDCDataContext(connstr)
        Dim dbImg As New ImageDataClassesDataContext(connstr)

        Dim rs As New ReturnStatus
        Dim SrcPath = ImageFactory.instance.UnindexedPath
        Dim DirPath = ImageFactory.instance.IndexedPath
        Try
            If Not DirPath.EndsWith("\") Then
                DirPath &= "\"
            End If
            
            Dim cust_id As String = toc.cust_id
            Dim toc_id = toc.toc_id
            Dim propList = dbImg.img_prop_vals.Where(Function(p) p.toc_id = toc_id).ToList
            dbImg.img_prop_vals.DeleteAllOnSubmit(propList)

            Dim newProp As img_prop_val = Nothing
            Dim item = toc
            Dim doc_name As String = toc.doc_name
            If Not String.IsNullOrEmpty(item.doc_name) Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "文件名稱"
                    .str_val = item.doc_name
                End With
            End If
            If Not String.IsNullOrEmpty(item.doc_descr) Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "文件說明"
                    .str_val = item.doc_descr
                End With
            End If
            Dim str_val As String = item.cust_name & ""
            If Not String.IsNullOrEmpty(str_val) Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "客戶編號"
                    .str_val = str_val
                End With
            End If
            str_val = item.cust_id & ""
            If Not String.IsNullOrEmpty(str_val) Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "客戶姓名"
                    .str_val = str_val
                End With
            End If
            Dim cust_birthday = item.cust_birthday

            Dim date_val As Date? = item.cust_birthday
            If date_val.HasValue Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "客戶生日"
                    .date_val = date_val
                End With
            End If

            str_val = item.doctor
            If Not String.IsNullOrEmpty(str_val) Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "醫生姓名"
                    .str_val = str_val
                End With
            End If

            str_val = item.doctor_id
            If Not String.IsNullOrEmpty(str_val) Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "醫生ID"
                    .str_val = str_val
                End With
            End If

            str_val = item.period
            If Not String.IsNullOrEmpty(str_val) Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "區間"
                    .str_val = str_val
                End With
            End If

            date_val = item.photo_time
            If date_val.HasValue Then
                newProp = New img_prop_val
                dbImg.img_prop_vals.InsertOnSubmit(newProp)
                With newProp
                    .toc_id = toc_id
                    .prop_name = "建立日期"
                    .date_val = date_val
                End With
            End If
            dbImg.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function UpdateToc(tocs As List(Of Integer), ChangedData As Dictionary(Of String, Object)) As ReturnStatus
        Dim db As New BeautyDCDataContext(connstr)
        Dim dbImg As New ImageDataClassesDataContext(connstr)

        Dim rs As New ReturnStatus
        Dim SrcPath = ImageFactory.instance.UnindexedPath
        Dim DirPath = ImageFactory.instance.IndexedPath
        Try
            If Not DirPath.EndsWith("\") Then
                DirPath &= "\"
            End If

            Dim prop_names = dbImg.img_prop_names.Where(Function(p) p.is_deleted = False).ToList()
            For Each toc_id As Integer In tocs
                For Each prop In ChangedData
                    Dim prop_name As String = prop.Key
                    Dim prop_val As Object = prop.Value
                    Dim prop_obj = dbImg.img_prop_vals.Where(Function(p) p.toc_id = toc_id AndAlso p.prop_name = prop_name).FirstOrDefault

                    If prop_name = "簡介照" AndAlso prop.Value Then
                        Dim sb As New StringBuilder
                        sb.Append(" DELETE p ")
                        sb.Append(" FROM img_prop_val p ")
                        sb.Append(" WHERE p.toc_id IN ( ")
                        sb.Append(" SELECT toc_id FROM v_img_toc WHERE cust_id = ")
                        sb.Append(" (SELECT top 1 str_val FROM img_prop_val WHERE prop_name = '客戶編號' AND toc_id = {0}) ")
                        sb.Append(" AND toc_id <> {0} AND ISNULL(profile,0) = 1) ")
                        sb.Append(" AND p.prop_name = '簡介照' ")
                        dbImg.ExecuteCommand(sb.ToString(), toc_id)
                    End If

                    If prop_obj IsNot Nothing Then
                        Dim qryPN = prop_names.Where(Function(p) p.prop_name = prop_name).FirstOrDefault
                        If qryPN IsNot Nothing Then
                            If prop_val IsNot Nothing Then
                                Select Case (qryPN.prop_type & "").ToLower()
                                    Case "bit"
                                        prop_obj.bit_val = prop.Value
                                    Case "date"
                                        prop_obj.date_val = prop.Value
                                    Case "int"
                                        prop_obj.int_val = prop.Value
                                    Case "string"
                                        If Not String.IsNullOrEmpty(prop.Value) Then
                                            prop_obj.str_val = prop.Value
                                        Else
                                            prop_obj.str_val = Nothing
                                        End If
                                End Select
                            Else
                                dbImg.img_prop_vals.DeleteOnSubmit(prop_obj)
                            End If
                        End If
                    Else
                        If prop_val IsNot Nothing Then
                            Dim img_val As New img_prop_val
                            img_val.toc_id = toc_id
                            img_val.prop_name = prop_name
                            dbImg.img_prop_vals.InsertOnSubmit(img_val)

                            Dim qryPN = prop_names.Where(Function(p) p.prop_name = prop_name).FirstOrDefault
                            If qryPN IsNot Nothing Then
                                Select Case (qryPN.prop_type & "").ToLower()
                                    Case "bit"
                                        img_val.bit_val = prop.Value
                                    Case "date"
                                        img_val.date_val = prop.Value
                                    Case "int"
                                        img_val.int_val = prop.Value
                                    Case "string"
                                        If Not String.IsNullOrEmpty(prop.Value) Then
                                            img_val.str_val = prop.Value
                                        Else
                                            img_val.str_val = Nothing
                                        End If
                                End Select
                            End If
                        End If
                    End If
                Next
            Next
            dbImg.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
    Function DeleteToc(toc_id As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New ImageDataClassesDataContext(connstr)

                Dim lst = db.img_prop_vals.Where(Function(p) p.toc_id = toc_id).ToList()
                db.img_prop_vals.DeleteAllOnSubmit(lst)
                Dim qry = db.img_tocs.Where(Function(p) p.toc_id = toc_id).FirstOrDefault
                If qry IsNot Nothing Then
                    Dim dir_path As String = qry.directory_path
                    Dim file_name As String = qry.file_name
                    If Not dir_path.EndsWith("\") Then
                        dir_path &= "\"
                    End If
                    Dim file_path As String = String.Format("{0}{1}", dir_path, file_name)

                    Dim TargetDirPath = ImageFactory.instance.UnindexedPath
                    If Not TargetDirPath.EndsWith("\") Then
                        TargetDirPath &= "\"
                    End If
                    Dim new_file_name As String = GetFileName((qry.file_type & "").Replace(".", ""))
                    Dim target_file_path As String = String.Format("{0}{1}", TargetDirPath, new_file_name)

                    Dim bol As Boolean = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                    If Not bol Then
                        Throw New Exception("無法登入己索引路徑")
                    End If
                    If My.Computer.FileSystem.FileExists(file_path) Then
                        rs = CopyFile(file_path, target_file_path, enuMoveDiection.IndexToUnindex)
                        If Not rs.IsSuccess Then
                            Throw New Exception(rs.message)
                        End If
                        rs = ImageController.UpdateUnindexDB(target_file_path)
                        If Not rs.IsSuccess Then
                            Throw New Exception(rs.message)
                        End If
                        bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                        If Not bol Then
                            Throw New Exception("無法登入己索引路徑")
                        End If
                        My.Computer.FileSystem.DeleteFile(file_path)
                    End If
                    rs.tag = file_path
                    db.img_tocs.DeleteOnSubmit(qry)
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

    Enum enuMoveDiection
        UnindexToIndex
        IndexToUnindex
    End Enum
    Public Shared Function MoveFile(src_path As String, target_path As String, moveDirection As enuMoveDiection) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Select Case moveDirection
                Case enuMoveDiection.UnindexToIndex
                    Dim bol As Boolean = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex)
                    Dim bData As Byte()
                    Dim br As BinaryReader = New BinaryReader(System.IO.File.OpenRead(src_path))
                    bData = br.ReadBytes(br.BaseStream.Length)
                    Dim ms As MemoryStream = New MemoryStream(bData, 0, bData.Length)
                    ms.Write(bData, 0, bData.Length)
                    'ms.Close()
                    br.Close()

                    bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                    If My.Computer.FileSystem.FileExists(target_path) Then
                        My.Computer.FileSystem.DeleteFile(target_path)
                    End If
                    Dim fs As New FileStream(target_path, FileMode.OpenOrCreate)
                    ms.WriteTo(fs)
                    fs.Close()
                    ms.Close()

                    bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex)
                    My.Computer.FileSystem.DeleteFile(src_path)

                Case enuMoveDiection.IndexToUnindex
                    Dim bol As Boolean = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                    Dim bData As Byte()
                    Dim br As BinaryReader = New BinaryReader(System.IO.File.OpenRead(src_path))
                    bData = br.ReadBytes(br.BaseStream.Length)
                    Dim ms As MemoryStream = New MemoryStream(bData, 0, bData.Length)
                    ms.Write(bData, 0, bData.Length)
                    'ms.Close()
                    br.Close()

                    bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex)
                    If My.Computer.FileSystem.FileExists(target_path) Then
                        My.Computer.FileSystem.DeleteFile(target_path)
                    End If
                    Dim fs As New FileStream(target_path, FileMode.OpenOrCreate)
                    ms.WriteTo(fs)
                    fs.Close()
                    ms.Close()

                    bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                    My.Computer.FileSystem.DeleteFile(src_path)
            End Select
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function CopyFile(src_path As String, target_path As String, moveDirection As enuMoveDiection) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Select Case moveDirection
                Case enuMoveDiection.UnindexToIndex
                    Dim bol As Boolean = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex)
                    If Not bol Then
                        Throw New Exception("無法登入未索引路徑")
                    End If
                    Dim bData As Byte()
                    Dim br As BinaryReader = New BinaryReader(System.IO.File.OpenRead(src_path))
                    bData = br.ReadBytes(br.BaseStream.Length)
                    Dim ms As MemoryStream = New MemoryStream(bData, 0, bData.Length)
                    ms.Write(bData, 0, bData.Length)
                    'ms.Close()
                    br.Close()

                    bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                    If Not bol Then
                        Throw New Exception("無法登入己索引路徑")
                    End If
                    If My.Computer.FileSystem.FileExists(target_path) Then
                        My.Computer.FileSystem.DeleteFile(target_path)
                    End If
                    Dim fs As New FileStream(target_path, FileMode.OpenOrCreate)
                    ms.WriteTo(fs)
                    fs.Close()
                    ms.Close()
                Case enuMoveDiection.IndexToUnindex
                    Dim bol As Boolean = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
                    If Not bol Then
                        Throw New Exception("無法登入己索引路徑")
                    End If
                    Dim bData As Byte()
                    Dim br As BinaryReader = New BinaryReader(System.IO.File.OpenRead(src_path))
                    bData = br.ReadBytes(br.BaseStream.Length)
                    Dim ms As MemoryStream = New MemoryStream(bData, 0, bData.Length)
                    ms.Write(bData, 0, bData.Length)
                    'ms.Close()
                    br.Close()

                    bol = My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex)
                    If Not bol Then
                        Throw New Exception("無法登入未索引路徑")
                    End If
                    If My.Computer.FileSystem.FileExists(target_path) Then
                        My.Computer.FileSystem.DeleteFile(target_path)
                    End If

                    Dim fs As New FileStream(target_path, FileMode.OpenOrCreate)
                    ms.WriteTo(fs)
                    fs.Close()
                    ms.Close()
            End Select
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function GetImageDateTaken(img As Image) As Date?
        Dim retVal As Date? = Nothing
        If img.PropertyIdList.Contains(ImageController.DATE_TAKEN) Then
            Dim prop_date_taken = img.GetPropertyItem(ImageController.DATE_TAKEN)
            Dim photo_date_taken = Encoding.UTF8.GetString(prop_date_taken.Value, 0, prop_date_taken.Value.Length)
            If Not String.IsNullOrEmpty(photo_date_taken) Then
                Try
                    retVal = Convert.ToDateTime(photo_date_taken.Split(" ")(0).Replace(":", "/") & " " & photo_date_taken.Split(" ")(1))
                Catch ex As Exception
                    'Throw New Exception(ex.Message & vbCrLf & "Source Value:" & photo_date_taken)

                End Try
            End If
        End If
        Return retVal
    End Function

    Public Shared Function GetProfileTocByCustId(cust_id As String) As img_toc
        Dim retVal As img_toc = Nothing
        Try
            Using db As New ImageDataClassesDataContext(connstr)
                Dim qry = db.v_img_tocs.Where(Function(p) p.cust_id = cust_id AndAlso p.profile = True).FirstOrDefault()
                If qry IsNot Nothing Then
                    Dim toc_id = qry.toc_id
                    retVal = GetToc(toc_id)
                End If
            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function
    Public Shared Function GetToc(toc_id As Integer) As img_toc
        Dim retVal As img_toc = Nothing
        Dim img As Image = Nothing
        Using db As New ImageDataClassesDataContext(connstr)
            retVal = db.img_tocs.Where(Function(p) p.toc_id = toc_id).FirstOrDefault
            If Not String.IsNullOrEmpty(retVal.directory_path) AndAlso Not retVal.directory_path.EndsWith("\") Then
                retVal.directory_path = Trim(retVal.directory_path & "") & "\"
            End If
            Dim file_path As String = String.Format("{0}{1}", retVal.directory_path, retVal.file_name)
            If My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index) Then
                Try
                    Using fs As New FileStream(file_path, FileMode.Open, FileAccess.Read)
                        Using obj = Image.FromStream(fs, True, False)
                            img = obj.GetThumbnailImage(320, 240, Nothing, Nothing)
                            obj.Dispose()
                        End Using
                        fs.Close()
                        fs.Dispose()
                    End Using
                Catch ex As Exception
                    Dim err = ex.Message
                End Try
                retVal.image_content = img
            End If
        End Using
        Return retVal
    End Function
    Public Shared Function GetUnindexDB() As List(Of img_unindex_db)
        Dim retVal As New List(Of img_unindex_db)
        Using db As New ImageDataClassesDataContext(connstr)
            retVal = db.img_unindex_dbs.ToList
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateUnindexDB(file_path As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim item As New FileInfo(file_path)
            Dim newFile As New img_unindex_db
            Dim create_date = Factory.ServerDateTime
            Dim create_user = CurrentUser.instance.LoginInfo.emp_name
            With newFile
                .pkey = Guid.NewGuid
                .directory_path = item.DirectoryName
                .file_name = item.Name
                .date_created = item.CreationTime
                .file_type = item.Extension.Replace(".", "").ToLower()
                .file_size = Math.Round(item.Length / 1024, 0)
                .create_user = create_user
                .create_date = create_date
            End With
            Using db As New ImageDataClassesDataContext(connstr)
                Dim qry = db.img_unindex_dbs.Where(Function(p) p.directory_path = newFile.directory_path AndAlso p.file_name = newFile.file_name).FirstOrDefault
                If qry Is Nothing Then
                    db.img_unindex_dbs.InsertOnSubmit(newFile)
                    db.SubmitChanges()
                End If
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try
        Return rs
    End Function

    Public Shared Function UpdateUnindexDB(lst As List(Of img_unindex_db)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New ImageDataClassesDataContext(connstr)
                Dim qry = db.img_unindex_dbs.ToList()
                If qry.Count > 0 Then
                    db.img_unindex_dbs.DeleteAllOnSubmit(qry)
                End If
                db.img_unindex_dbs.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function DeleteMissingFiles(lst As List(Of img_unindex_db)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New ImageDataClassesDataContext(connstr)
                For Each item In lst
                    Dim pkey = item.pkey
                    Dim qry = db.img_unindex_dbs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        db.img_unindex_dbs.DeleteOnSubmit(qry)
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

    'Public Function GetIndexCustomerList() As List(Of IndexedCustomer)
    '    Dim retVal As New List(Of IndexedCustomer)
    '    Using db As New ImageDataClassesDataContext(connstr)
    '        Dim sb As New StringBuilder
    '        sb.Append(" SELECT tt.*, c.birthday FROM ( ")
    '        sb.Append(" SELECT a.str_val as cust_id, b.str_val as cust_name, COUNT(a.toc_id) file_count FROM img_prop_val a ")
    '        sb.Append(" LEFT JOIN img_prop_val b ON b.toc_id = a.toc_id AND b.prop_name = '客戶姓名' ")
    '        sb.Append(" JOIN img_toc t ON t.toc_id = a.toc_id ")
    '        sb.Append(" WHERE a.prop_name = '客戶編號' ")
    '        sb.Append(" AND ISNULL(t.is_deleted,0) = 0 ")
    '        sb.Append(" GROUP BY a.str_val, b.str_val ")
    '        sb.Append(" ) TT ")
    '        sb.Append(" LEFT JOIN customer c ON c.cust_id = tt.cust_id ")

    '        retVal = db.ExecuteQuery(Of IndexedCustomer)(sb.ToString()).ToList()

    '    End Using

    '    Return retVal.OrderBy(Function(p) p.cust_id).ToList()
    'End Function

    Public Function GetIndexedEmpList() As List(Of IndexedEmp)
        Dim retVal As New List(Of IndexedEmp)
        Using db As New ImageDataClassesDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT tt.* FROM (  ")
            sb.Append(" SELECT a.str_val as emp_id, b.str_val as emp_name, COUNT(a.toc_id) file_count FROM img_prop_val a  ")
            sb.Append(" LEFT JOIN img_prop_val b ON b.toc_id = a.toc_id AND b.prop_name = '醫生姓名'  ")
            sb.Append(" JOIN img_toc t ON t.toc_id = a.toc_id  ")
            sb.Append(" WHERE a.prop_name = '醫生ID'  ")
            sb.Append(" AND ISNULL(t.is_deleted,0) = 0  ")
            sb.Append(" GROUP BY a.str_val, b.str_val  ")
            sb.Append(" ) TT ")

            retVal = db.ExecuteQuery(Of IndexedEmp)(sb.ToString()).ToList()

        End Using

        Return retVal.OrderBy(Function(p) p.emp_id).ToList()
    End Function

    'Public Function GetEmpList(Optional AccountDisabled As Boolean? = False) As List(Of empp010)
    '    Dim retVal As New List(Of empp010)
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        If AccountDisabled.HasValue Then
    '            retVal = db.empp010s.Where(Function(p) p.account_disabled = AccountDisabled.Value).ToList
    '        Else
    '            retVal = db.empp010s.ToList
    '        End If
    '        Dim posList = db.sec_Positions.ToList()
    '        Dim qryPos = db.sec_EmpInPositions.ToList()
    '        For Each item In retVal
    '            Dim emp_id = item.emp_id
    '            Dim epList = qryPos.Where(Function(p) p.emp_id = emp_id).Select(Function(p) p.position_id).ToList
    '            Dim arrPos = posList.Where(Function(p) epList.Contains(p.position_id)).Select(Function(p) p.position).ToList()
    '            item.positionList = String.Join(",", arrPos.ToArray)
    '        Next
    '    End Using

    '    Return retVal.OrderBy(Function(p) p.emp_id).ToList()
    'End Function
End Class
