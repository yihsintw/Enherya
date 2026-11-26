Imports System.IO
Imports BeautyDAL
Imports BeautyBase.Factory
Imports BeautyBase
Imports System.ComponentModel
Imports BeautyBase.ImageFactory
Imports System.Windows.Forms
Imports System.Drawing

Public Class ImageFactory
    'Shared strConn As String = BeautyBase.Factory.ConnStr
    Public Shared Function ImportImageWidthDialog() As image_repository
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Title = "Set Image File"
        OpenFileDialog1.Filter = "Bitmap Files|*.bmp" & "|Gif Files|*.gif|JPEG Files|*.jpg|TIFF Files|*.tif|PNG Files|*.png|ICON Files|*.ico"
        OpenFileDialog1.DefaultExt = "jpg"
        OpenFileDialog1.FilterIndex = 3
        OpenFileDialog1.FileName = ""
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.Cancel Then
            Return Nothing
        End If
        Dim sFilePath As String
        sFilePath = OpenFileDialog1.FileName
        If sFilePath = "" Then Return Nothing
        If System.IO.File.Exists(sFilePath) = False Then
            Return Nothing
        Else
            'txtImageFile.Text = sFilePath
            'mImageFilePath = sFilePath
            Return ImportImage(sFilePath)
        End If
    End Function

    Shared Function ImportImage(ByVal strFilePath As String) As image_repository
        Dim fs As FileStream = New FileStream(strFilePath, FileMode.Open, FileAccess.Read)
        Dim img As Byte() = New Byte(fs.Length) {}
        fs.Read(img, 0, fs.Length)
        fs.Close()
        fs.Dispose()

        Dim s As New MemoryStream(img)

        Dim mImageFile = Image.FromFile(strFilePath)
        Dim imgHeight As Integer = mImageFile.Height
        Dim imgWidth As Integer = mImageFile.Width
        Dim imgLength As Integer = mImageFile.PropertyItems.Length
        Dim imgType As String = Path.GetExtension(strFilePath)

        Dim imgObj As New image_repository
        imgObj.img_id = GetNewImageID()
        imgObj.image_name = Path.GetFileName(strFilePath)
        imgObj.image_type = imgType
        imgObj.image_width = imgWidth
        imgObj.image_height = imgHeight
        imgObj.image_content = img
        imgObj.content_bytes = img
        imgObj.content_image = mImageFile
        imgObj.RecordState = BaseBeauty.enuRecordState.Inserted
        'InsertImageToRepository(imgObj)
        Return imgObj
    End Function

    Shared Function ImportImage(ByVal ss As Stream) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim img As Byte() = New Byte(ss.Length) {}
        Try
            ss.Read(img, 0, ss.Length)
            Dim mImageFile = Image.FromStream(ss)
            Dim imgHeight As Integer = mImageFile.Height
            Dim imgWidth As Integer = mImageFile.Width
            Dim imgLength As Integer = mImageFile.PropertyItems.Length

            Dim imgObj As New image_repository
            'imgObj.image_name = Path.GetFileName(strFilePath)
            'imgObj.image_type = imgType
            imgObj.image_width = imgWidth
            imgObj.image_height = imgHeight
            imgObj.image_content = img
            imgObj.content_bytes = img
            rs = InsertImageToRepository(imgObj)
            Dim img_id As String = ""
            If rs.IsSuccess Then
                img_id = imgObj.img_id
            Else
                rs.message = "圖片無法存入圖庫"
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    ''' <summary>
    ''' 存入圖片到資料庫
    ''' </summary>
    ''' <param name="imgObj"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function InsertImageToRepository(ByRef imgObj As image_repository) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim image_id As String = imgObj.img_id
        Try
            If String.IsNullOrEmpty(image_id) Then
                image_id = num_gen.GetNextNum("IMG")
                imgObj.img_id = image_id
            End If
            'image_id = db.sp_num_gen("IMG").FirstOrDefault.Next_Num
            'imgObj.img_id = image_id
            db.image_repositories.InsertOnSubmit(imgObj)
            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message

        End Try
        Return rs
    End Function

    ''' <summary>
    ''' 更新圖片資訊
    ''' </summary>
    ''' <param name="imgObj"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function UpdateImageToRepository(ByVal imgObj As image_repository) As String
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim image_id As String = imgObj.img_id
        Try
            Dim qry = From img In db.image_repositories Where img.img_id = image_id Select img

            If qry.Count > 0 Then
                With qry.FirstOrDefault
                    .image_name = imgObj.image_name
                    .image_descr = imgObj.image_descr
                End With
            End If
            db.SubmitChanges()
        Catch ex As Exception
            image_id = ""
        End Try

        Return image_id
    End Function

    ''' <summary>
    ''' 從圖庫移除圖片
    ''' </summary>
    ''' <param name="imgObj"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function DeleteImageFromRepository(ByVal imgObj As image_repository) As String
        Dim image_id As String = ""
        If imgObj IsNot Nothing Then
            Dim db As New BeautyDCDataContext(ConnStr)
            image_id = imgObj.img_id
            Try
                Dim qryCustImage = db.customer_images.Where(Function(p) p.img_id = image_id).ToList()
                If qryCustImage.Count > 0 Then
                    db.customer_images.DeleteAllOnSubmit(qryCustImage)
                End If

                Dim qry = From img In db.image_repositories Where img.img_id = image_id Select img
                db.image_repositories.DeleteAllOnSubmit(qry)
                db.SubmitChanges()
            Catch ex As Exception
                image_id = ""
            End Try
        End If

        Return image_id
    End Function

    Shared Function DeleteImageRepository(ByVal img_id As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.image_repositories.Where(Function(p) p.img_id = img_id).FirstOrDefault
                If qry IsNot Nothing Then
                    db.image_repositories.DeleteOnSubmit(qry)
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


    ''' <summary>
    ''' 從資料庫取回圖片
    ''' </summary>
    ''' <param name="image_id"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetImageByID(ByVal image_id As String) As image_repository
        Dim imgObj As New image_repository
        Try
            Dim db As New BeautyDAL.BeautyDCDataContext(ConnStr)
            Dim qry = From img In db.image_repositories Where img.img_id = image_id Select img
            imgObj = qry.FirstOrDefault
            If imgObj IsNot Nothing Then
                imgObj.content_image = Image.FromStream(New MemoryStream(imgObj.image_content.ToArray()))
                imgObj.content_bytes = imgObj.image_content.ToArray()
            End If
        Catch ex As Exception
            imgObj = Nothing
        End Try
        
        Return imgObj
    End Function

    Shared Function GetImage(ByVal s As Stream) As Image
        Dim mImageFile = Image.FromStream(s)
        Dim imgHeight As Integer = mImageFile.Height
        Dim imgWidth As Integer = mImageFile.Width
        Dim imgLength As Integer = mImageFile.PropertyItems.Length
        Dim imgType As String = "" 'Path.GetExtension(mImageFile.RawFormat .RawFormat)
        mImageFile = Nothing
        Return mImageFile
    End Function

    ''' <summary>
    ''' 從圖庫取得圖片
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetImagesFromLibrary(Optional ByVal includeImage As Boolean = True) As List(Of image_repository)
        Dim retlVal As New List(Of image_repository)
        Dim img As image_repository
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.image_repositories.ToList()
            For Each item In qry
                img = New image_repository
                retlVal.Add(img)
                img.img_id = item.img_id
                img.image_name = item.image_name
                img.image_descr = item.image_descr
                img.image_type = item.image_type
                img.image_width = item.image_width
                img.image_height = item.image_height
                If includeImage Then
                    img.image_content = item.image_content
                End If
            Next
        End Using


        Return retlVal
    End Function

    Shared Function GetNewImageID() As String
        Dim db As New BeautyDCDataContext(ConnStr)
        Return Factory.GetNextNum("IMG")
    End Function

    Public Shared Sub Image2Byte(ByRef NewImage As Image, ByRef ByteArr() As Byte, ByVal imgFormat As System.Drawing.Imaging.ImageFormat)
        '
        Dim ImageStream As MemoryStream

        Try
            ReDim ByteArr(0)
            If NewImage IsNot Nothing Then
                ImageStream = New MemoryStream
                NewImage.Save(ImageStream, imgFormat)
                ReDim ByteArr(CInt(ImageStream.Length - 1))
                ImageStream.Position = 0
                ImageStream.Read(ByteArr, 0, CInt(ImageStream.Length))
            End If
        Catch ex As Exception

        End Try

    End Sub

    Public Shared Function DeleteCustomer_Image(ByVal img As customer_image) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.customer_images.Where(Function(p) p.pkey = img.pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    db.customer_images.DeleteOnSubmit(qry)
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

    Public Shared Function UpdateCustomer_Image(ByVal img As customer_image) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.customer_images.Where(Function(p) p.pkey = img.pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.img_id = img.img_id
                    qry.cust_id = img.cust_id
                    qry.time_stamp = img.time_stamp
                    qry.order_num = img.order_num
                    qry.remarks = img.remarks
                    qry.heal_detail_no = img.heal_detail_no
                    qry.pkey_item = img.pkey_item
                    qry.is_model = img.is_model
                Else
                    db.customer_images.InsertOnSubmit(img)
                End If
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function LoadCustomer_Images(ByVal cust_id As String, Optional ByVal order_num As String = "") As List(Of customer_image)
        Dim retVal As List(Of customer_image) = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.customer_images.Where(Function(p) p.cust_id = cust_id _
                                AndAlso (order_num = "" OrElse p.order_num = order_num)).ToList()

            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function


    Public Shared Function LoadCustomer_ImagesByHealDetailNo(ByVal heal_detail_no As String, Optional ByVal demoOnly As Boolean = False) As List(Of customer_image)
        Dim retVal As List(Of customer_image) = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.customer_images.Where(Function(p) p.heal_detail_no = heal_detail_no AndAlso (demoOnly = False OrElse p.is_model = True)).ToList()
                Dim cust_id As String
                For Each item In retVal
                    cust_id = item.cust_id & ""
                    If Not String.IsNullOrEmpty(cust_id & "") Then
                        Dim qry = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                        If qry IsNot Nothing Then
                            item.cust_name = qry.cust_name
                        End If
                    End If
                Next
            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Public Shared Function LoadCustomer_Images(ByVal cust_id As String, ByVal order_num As String, ByVal pkey_item As Guid) As List(Of customer_image)
        Dim retVal As List(Of customer_image) = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.customer_images.Where(Function(p) p.cust_id = cust_id _
                                AndAlso p.order_num = order_num _
                                AndAlso (pkey_item = Nothing OrElse p.pkey_item = pkey_item)).ToList()

            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Public Shared Function LoadCustomer_Images(ByVal cust_id As String, ByVal order_num As String, ByVal heal_detail_no As String, Optional ByVal demoOnly As Boolean = False) As List(Of customer_image)
        Dim retVal As List(Of customer_image) = Nothing
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.customer_images.Where(Function(p) p.cust_id = cust_id _
                                AndAlso p.order_num = order_num _
                                AndAlso p.heal_detail_no = heal_detail_no _
                                AndAlso (demoOnly = False OrElse p.is_model = True)).ToList()

                For Each item In retVal
                    Dim qrycust = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                    If qrycust IsNot Nothing Then
                        item.cust_name = qrycust.cust_name
                    End If
                Next

            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function


    Shared Function ConvertImageToImage_Repository(ByVal img As Image) As image_repository
        Dim imgObj As New BeautyDAL.image_repository
        Try
            imgObj.img_id = GetNewImageID()
            imgObj.image_name = ""
            imgObj.image_descr = ""
            imgObj.image_height = img.Height
            imgObj.image_width = img.Width
            imgObj.image_type = "PNG"
            Dim imgBytes() As Byte = New Byte() {}
            ImageFactory.Image2Byte(img, imgBytes, System.Drawing.Imaging.ImageFormat.Png)
            imgObj.image_content = imgBytes 'imgBytes
            imgObj.content_image = img
        Catch ex As Exception
            imgObj = Nothing
        End Try
        Return imgObj
    End Function

    Shared Function GetPhotoTrackCount(ByVal pkey_item As Guid) As String
        Dim retVal As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.customer_images.Where(Function(p) p.pkey_item = pkey_item).ToList()
            Dim intBeforeOperate As Integer = qry.Where(Function(p) p.time_stamp = "BO").Count
            Dim intAfterOperate As Integer = qry.Where(Function(p) p.time_stamp = "AO").Count
            retVal = String.Format("{0}/{1}", intBeforeOperate, intAfterOperate)
        End Using
        Return retVal
    End Function

    Shared Function GetPhotoTrackCountByOrderNum(ByVal order_num As String) As String
        Dim retVal As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.customer_images.Where(Function(p) p.order_num = order_num).ToList()
            Dim intBeforeOperate As Integer = qry.Where(Function(p) p.time_stamp = "BO").Count
            Dim intAfterOperate As Integer = qry.Where(Function(p) p.time_stamp = "AO").Count
            retVal = String.Format("{0}/{1}", intBeforeOperate, intAfterOperate)
        End Using
        Return retVal
    End Function

    Shared Function GetPhotoTrackCountByCustID(ByVal cust_id As String) As String
        Dim retVal As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.customer_images.Where(Function(p) p.cust_id = cust_id).ToList()
            Dim intBeforeOperate As Integer = qry.Where(Function(p) p.time_stamp = "BO").Count
            Dim intAfterOperate As Integer = qry.Where(Function(p) p.time_stamp = "AO").Count
            retVal = String.Format("{0}/{1}", intBeforeOperate, intAfterOperate)
        End Using
        Return retVal
    End Function

    Shared _instance As ImageFactory = Nothing
    Shared Function instance() As ImageFactory
        If _instance Is Nothing Then
            _instance = New ImageFactory
        End If
        Return _instance
    End Function

    Public Function GetImagePath() As List(Of sys_config)
        Dim retVal As New List(Of sys_config)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sys_configs.Where(Function(p) p.name.Contains("IDX_")).ToList()
            Dim is_added As Boolean = False
            If Not retVal.Where(Function(p) p.name = "IDX_DOMAIN").Any Then
                Dim newVal As New sys_config
                newVal.name = "IDX_DOMAIN"
                newVal.description = "已索引網域"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If Not retVal.Where(Function(p) p.name = "IDX_PATH").Any Then
                Dim newVal As New sys_config
                newVal.name = "IDX_PATH"
                newVal.description = "已索引路徑"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If Not retVal.Where(Function(p) p.name = "IDX_USER").Any Then
                Dim newVal As New sys_config
                newVal.name = "IDX_USER"
                newVal.description = "已索引帳號"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If Not retVal.Where(Function(p) p.name = "IDX_PASS").Any Then
                Dim newVal As New sys_config
                newVal.name = "IDX_PASS"
                newVal.description = "已索引密碼"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If Not retVal.Where(Function(p) p.name = "UIDX_DOMAIN").Any Then
                Dim newVal As New sys_config
                newVal.name = "UIDX_DOMAIN"
                newVal.description = "未索引網域"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If Not retVal.Where(Function(p) p.name = "UIDX_PATH").Any Then
                Dim newVal As New sys_config
                newVal.name = "UIDX_PATH"
                newVal.description = "未索引路徑"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If Not retVal.Where(Function(p) p.name = "UIDX_USER").Any Then
                Dim newVal As New sys_config
                newVal.name = "UIDX_USER"
                newVal.description = "未索引帳號"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If Not retVal.Where(Function(p) p.name = "UIDX_PASS").Any Then
                Dim newVal As New sys_config
                newVal.name = "UIDX_PASS"
                newVal.description = "未索引密碼"
                db.sys_configs.InsertOnSubmit(newVal)
                retVal.Add(newVal)
                is_added = True
            End If
            If is_added Then
                db.SubmitChanges()
            End If
        End Using
        Return retVal
    End Function

    Public Function UpdateImagePath(UnindexedDomain As String, UnindexedPath As String, UnindexedUser As String, UnindexedPass As String, IndexedDomain As String, IndexedPath As String, IndexedUser As String, IndexedPass As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim idx_domain = db.sys_configs.Where(Function(p) p.name = "IDX_DOMAIN").FirstOrDefault
                If idx_domain IsNot Nothing Then
                    idx_domain.strVal = IndexedDomain
                Else
                    Dim newVal As New sys_config
                    newVal.name = "IDX_DOMAIN"
                    newVal.description = "已索引網域"
                    newVal.strVal = IndexedDomain
                    db.sys_configs.InsertOnSubmit(newVal)
                End If

                Dim idx_path = db.sys_configs.Where(Function(p) p.name = "IDX_PATH").FirstOrDefault
                If idx_path IsNot Nothing Then
                    idx_path.strVal = IndexedPath
                Else
                    Dim newVal As New sys_config
                    newVal.name = "IDX_PATH"
                    newVal.description = "已索引路徑"
                    newVal.strVal = IndexedPath
                    db.sys_configs.InsertOnSubmit(newVal)
                End If
                Dim idx_user = db.sys_configs.Where(Function(p) p.name = "IDX_USER").FirstOrDefault
                If idx_user IsNot Nothing Then
                    idx_user.strVal = IndexedUser
                Else
                    Dim newVal As New sys_config
                    newVal.name = "IDX_USER"
                    newVal.description = "已索引帳號"
                    newVal.strVal = IndexedUser
                    db.sys_configs.InsertOnSubmit(newVal)
                End If
                Dim idx_pass = db.sys_configs.Where(Function(p) p.name = "IDX_PASS").FirstOrDefault
                If idx_pass IsNot Nothing Then
                    idx_pass.strVal = IndexedPass
                Else
                    Dim newVal As New sys_config
                    newVal.name = "IDX_PASS"
                    newVal.description = "已索引密碼"
                    newVal.strVal = IndexedPass
                    db.sys_configs.InsertOnSubmit(newVal)
                End If
                Dim uidx_domain = db.sys_configs.Where(Function(p) p.name = "UIDX_DOMAIN").FirstOrDefault
                If uidx_domain IsNot Nothing Then
                    uidx_domain.strVal = UnindexedDomain
                Else
                    Dim newVal As New sys_config
                    newVal.name = "UIDX_DOMAIN"
                    newVal.description = "未索引網域"
                    newVal.strVal = IndexedDomain
                    db.sys_configs.InsertOnSubmit(newVal)
                End If

                Dim uidx_path = db.sys_configs.Where(Function(p) p.name = "UIDX_PATH").FirstOrDefault
                If uidx_path IsNot Nothing Then
                    uidx_path.strVal = UnindexedPath
                Else
                    Dim newVal As New sys_config
                    newVal.name = "UIDX_PATH"
                    newVal.description = "未索引路徑"
                    newVal.strVal = IndexedPath
                    db.sys_configs.InsertOnSubmit(newVal)
                End If
                Dim uidx_user = db.sys_configs.Where(Function(p) p.name = "UIDX_USER").FirstOrDefault
                If uidx_user IsNot Nothing Then
                    uidx_user.strVal = UnindexedUser
                Else
                    Dim newVal As New sys_config
                    newVal.name = "UIDX_USER"
                    newVal.description = "未索引帳號"
                    newVal.strVal = IndexedUser
                    db.sys_configs.InsertOnSubmit(newVal)
                End If
                Dim uidx_pass = db.sys_configs.Where(Function(p) p.name = "UIDX_PASS").FirstOrDefault
                If uidx_pass IsNot Nothing Then
                    uidx_pass.strVal = UnindexedPass
                Else
                    Dim newVal As New sys_config
                    newVal.name = "UIDX_PASS"
                    newVal.description = "未索引密碼"
                    newVal.strVal = IndexedPass
                    db.sys_configs.InsertOnSubmit(newVal)
                End If
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Sub LoadImagePaths()
        Dim lst = GetImagePath()
        Dim idx_domain = lst.Where(Function(p) p.name = "IDX_DOMAIN").FirstOrDefault
        If idx_domain IsNot Nothing Then
            _IndexedDomain = idx_domain.strVal
        Else
            _IndexedDomain = ""
        End If

        Dim idx_path = lst.Where(Function(p) p.name = "IDX_PATH").FirstOrDefault
        If idx_path IsNot Nothing Then
            _IndexedPath = idx_path.strVal
        Else
            _IndexedPass = ""
        End If
        Dim idx_user = lst.Where(Function(p) p.name = "IDX_USER").FirstOrDefault
        If idx_user IsNot Nothing Then
            _IndexedUser = idx_user.strVal
        Else
            _IndexedUser = ""
        End If
        Dim idx_pass = lst.Where(Function(p) p.name = "IDX_PASS").FirstOrDefault
        If idx_pass IsNot Nothing Then
            _IndexedPass = idx_pass.strVal
        Else
            _IndexedPass = ""
        End If

        Dim uidx_domain = lst.Where(Function(p) p.name = "UIDX_DOMAIN").FirstOrDefault
        If uidx_domain IsNot Nothing Then
            _UnindexedDomain = uidx_domain.strVal
        Else
            _UnindexedDomain = ""
        End If
        Dim uidx_path = lst.Where(Function(p) p.name = "UIDX_PATH").FirstOrDefault
        If uidx_path IsNot Nothing Then
            _UnindexedPath = uidx_path.strVal
        Else
            _UnindexedPath = ""
        End If
        Dim uidx_user = lst.Where(Function(p) p.name = "UIDX_USER").FirstOrDefault
        If uidx_user IsNot Nothing Then
            _UnindexedUser = uidx_user.strVal
        Else
            _UnindexedUser = ""
        End If
        Dim uidx_pass = lst.Where(Function(p) p.name = "UIDX_PASS").FirstOrDefault
        If uidx_pass IsNot Nothing Then
            _UnindexedPass = uidx_pass.strVal
        Else
            _UnindexedPass = ""
        End If
    End Sub

    Private _UnindexedDomain As String
    Public Property UnindexedDomain() As String
        Get
            Return _UnindexedDomain
        End Get
        Set(ByVal value As String)
            _UnindexedDomain = value
        End Set
    End Property

    Private _UnindexedPath As String
    Public ReadOnly Property UnindexedPath() As String
        Get
            If String.IsNullOrEmpty(_UnindexedPath) Then
                LoadImagePaths()
            End If
            Return _UnindexedPath
        End Get
    End Property
    Private _UnindexedUser As String
    Public Property UnindexedUser() As String
        Get
            If String.IsNullOrEmpty(_UnindexedUser) Then
                LoadImagePaths()
            End If
            Return _UnindexedUser
        End Get
        Set(ByVal value As String)
            _UnindexedUser = value
        End Set
    End Property
    Private _UnindexedPass As String
    Public Property UnindexedPass() As String
        Get
            If String.IsNullOrEmpty(_UnindexedPass) Then
                LoadImagePaths()
            End If
            Return _UnindexedPass
        End Get
        Set(ByVal value As String)
            _UnindexedPass = value
        End Set
    End Property

    Private _IndexedDomain As String
    Public Property IndexedDomain() As String
        Get
            Return _IndexedDomain
        End Get
        Set(ByVal value As String)
            _IndexedDomain = value
        End Set
    End Property

    Private _IndexedPath As String
    Public ReadOnly Property IndexedPath() As String
        Get
            If String.IsNullOrEmpty(_IndexedPath) Then
                LoadImagePaths()
            End If
            Return _IndexedPath
        End Get
    End Property
    Private _IndexedUser As String
    Public Property IndexedUser() As String
        Get
            If String.IsNullOrEmpty(_IndexedUser) Then
                LoadImagePaths()
            End If
            Return _IndexedUser
        End Get
        Set(ByVal value As String)
            _IndexedUser = value
        End Set
    End Property
    Private _IndexedPass As String
    Public Property IndexedPass() As String
        Get
            If String.IsNullOrEmpty(_IndexedPass) Then
                LoadImagePaths()
            End If
            Return _IndexedPass
        End Get
        Set(ByVal value As String)
            _IndexedPass = value
        End Set
    End Property
End Class
