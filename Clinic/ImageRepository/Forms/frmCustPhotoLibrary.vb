Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports DirectX.Capture

Public Class frmCustPhotoLibrary
#Region "Properties"
    Private _ordHeader As ord010
    Public Property orderHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
        End Set
    End Property

    Private _detailItem As ord010_item
    Public Property detailItem() As ord010_item
        Get
            Return _detailItem
        End Get
        Set(ByVal value As ord010_item)
            _detailItem = value
        End Set
    End Property

    Private _custObj As customer
    Public Property custObj() As customer
        Get
            Return _custObj
        End Get
        Set(ByVal value As customer)
            _custObj = value
        End Set
    End Property

    Enum enuUseType
        customer
        order
    End Enum


    Private _usertype As enuUseType = enuUseType.order
    Public Property use_type() As enuUseType
        Get
            Return _usertype
        End Get
        Set(ByVal value As enuUseType)
            _usertype = value
        End Set
    End Property

    Enum enuOperateStatus
        BeforeOperate
        AfterOperate
    End Enum


    Private _imagesList As List(Of customer_image)
    Public Property imagesList() As List(Of customer_image)
        Get
            Return _imagesList
        End Get
        Set(ByVal value As List(Of customer_image))
            _imagesList = value
        End Set
    End Property
#End Region

    Public Function GetPhotoTrackCount() As String
        Dim intBeforeOperateCount As Integer = dsBeforeOperate.Rows.Count
        Dim intAfterOperateCount As Integer = dsAfterOperate.Rows.Count
        Return String.Format("{0}/{1}", intBeforeOperateCount, intAfterOperateCount)
    End Function

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
            Case "mnuRemove"

        End Select
    End Sub

    Private Sub frmOperateLibrary_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblCustName.Text = custObj.cust_name
        Select Case use_type
            Case enuUseType.order
                pnlOrderHeader.Visible = True
                txtOrderNum.Text = orderHeader.order_num
                LoadOrderItems()
                If detailItem IsNot Nothing Then
                    cboDetailName.Value = detailItem.pkey
                End If
                cboDetailName.Enabled = False
            Case enuUseType.customer
                pnlOrderHeader.Visible = False
        End Select
        cboViewType.Value = "ALL"
        cboViewType_SelectionChangeCommitted(Nothing, Nothing)

        'LoadImages()
        ProgressBarStatus(True)
        bwLoadImages.RunWorkerAsync()
    End Sub


    Sub ProgressBarStatus(ByVal isShow As Boolean)
        If isShow Then
            Timer1.Enabled = True
            Timer1.Start()
            pb.Show()
        ElseIf Not isShow Then
            pb.Hide()
            Timer1.Stop()
            Timer1.Enabled = False
        End If
    End Sub

    Sub TimerAutoRun()
        Dim current As Integer = Me.pb.Value
        Dim max As Integer = Me.pb.Maximum
        Dim min As Integer = Me.pb.Minimum
        Dim stepValue As Integer = Me.pb.Step

        If (current = max And stepValue > 0) Or (current = min And stepValue < 0) Then
            Me.pb.Step *= -1
        End If

        Me.pb.PerformStep()
    End Sub
    Sub LoadOrderItems()
        Dim order_num As String = orderHeader.order_num
        Dim orderPkey As Guid = orderHeader.pkey
        Dim lst = OrderFactory.GetOrderItemsByOrderPkey(orderPkey)
        cboDetailName.DataSource = lst
        cboDetailName.DisplayMember = "detail_full_name"

        cboDetailName.ValueMember = "pkey"
    End Sub

    Private Sub cboViewType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboViewType.SelectionChangeCommitted
        Select Case cboViewType.Value
            Case "ALL"
                'pnlAfterOperate.Visible = True
                'pnlBeforeOperate.Visible = True

                tpnlImages.ColumnStyles(0).SizeType = SizeType.Percent
                tpnlImages.ColumnStyles(0).Width = 50
                tpnlImages.ColumnStyles(1).SizeType = SizeType.Percent
                tpnlImages.ColumnStyles(1).Width = 50

            Case "BEFORE"
                tpnlImages.ColumnStyles(0).SizeType = SizeType.Percent
                tpnlImages.ColumnStyles(0).Width = 100
                tpnlImages.ColumnStyles(1).SizeType = SizeType.Percent
                tpnlImages.ColumnStyles(1).Width = 0
            Case "AFTER"
                tpnlImages.ColumnStyles(0).SizeType = SizeType.Percent
                tpnlImages.ColumnStyles(0).Width = 0
                tpnlImages.ColumnStyles(1).SizeType = SizeType.Percent
                tpnlImages.ColumnStyles(1).Width = 100
        End Select

    End Sub

    Private Sub pnlBeforeOperate_DragOver(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles pnlBeforeOperate.DragOver
        Dim fileList = e.Data.GetData("FileDrop", False)
        Dim FileName As String = fileList(0)
        Dim fileObj As New System.IO.FileInfo(FileName)
        Dim exts() As String = {"BMP", "JPG", "GIF", "PNG"}
        Dim ext As String = fileObj.Extension.ToUpper().Replace(".", "")

        If exts.Contains(ext) Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub pnlAfterOperate_DragOver(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles pnlAfterOperate.DragOver
        Dim fileList = e.Data.GetData("FileDrop", False)
        Dim FileName As String = fileList(0)
        Dim fileObj As New System.IO.FileInfo(FileName)
        Dim exts() As String = {"BMP", "JPG", "GIF", "PNG"}
        Dim ext As String = fileObj.Extension.ToUpper().Replace(".", "")
        If exts.Contains(ext) Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub pnlBeforeOperate_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles pnlBeforeOperate.DragDrop
        Dim fileList = e.Data.GetData("FileDrop", False)
        Dim FileName As String = fileList(0)
        AddImageToLibrary(FileName, enuOperateStatus.BeforeOperate)
    End Sub

    Private Sub pnlAfterOperate_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles pnlAfterOperate.DragDrop
        Dim fileList = e.Data.GetData("FileDrop", False)
        Dim FileName As String = fileList(0)
        AddImageToLibrary(FileName, enuOperateStatus.AfterOperate)
    End Sub

    Sub AddImageToLibrary(ByVal fileName As String, ByVal op_status As enuOperateStatus)
        Dim fileObj As New System.IO.FileInfo(fileName)
        Dim exts() As String = {"BMP", "JPG", "GIF", "PNG"}
        Dim ext As String = fileObj.Extension.ToUpper().Replace(".", "")

        If exts.Contains(ext) Then
            Dim imgObj = ImageFactory.ImportImage(fileName)

            Dim cust_img As New customer_image
            cust_img.pkey = Guid.NewGuid
            cust_img.cust_id = custObj.cust_id
            cust_img.cust_name = custObj.cust_name
            cust_img.img_id = imgObj.img_id
            If orderHeader IsNot Nothing Then
                cust_img.order_num = orderHeader.order_num
            End If
            If detailItem IsNot Nothing Then
                cust_img.heal_detail_no = detailItem.heal_detail_no
                cust_img.pkey_item = detailItem.pkey
            End If

            Select Case op_status
                Case enuOperateStatus.BeforeOperate
                    cust_img.time_stamp = "BO"
                Case enuOperateStatus.AfterOperate
                    cust_img.time_stamp = "AO"
            End Select
            ImageFactory.InsertImageToRepository(imgObj)
            Dim rs = ImageFactory.UpdateCustomer_Image(cust_img)
            If rs.IsSuccess Then
                Dim dr As UltraGridRow = Nothing
                Select Case op_status
                    Case enuOperateStatus.BeforeOperate
                        dr = grdBeforeOperate.Rows.Band.AddNew()
                    Case enuOperateStatus.AfterOperate
                        dr = grdAfterOperate.Rows.Band.AddNew()
                End Select

                If dr IsNot Nothing Then
                    dr.Tag = cust_img
                    dr.Cells("img").Value = imgObj.content_image
                    dr.Cells("remarks").Value = imgObj.image_descr
                    dr.Cells("pkey").Value = cust_img.pkey
                    dr.Cells("order_num").Value = cust_img.order_num
                    dr.Cells("cust_id").Value = cust_img.cust_id
                    dr.Cells("time_stamp").Value = cust_img.time_stamp
                    dr.Cells("img_id").Value = cust_img.img_id
                    dr.Cells("is_model").Value = cust_img.is_model

                    dr.Update()
                End If
            Else
                Factory.ShowBalloonTip(rs.message, "新增失敗")
            End If

        Else

        End If
    End Sub

    Private Sub grdBeforeOperate_DoubleClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickCellEventArgs) Handles grdBeforeOperate.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "img"
                Select Case cboViewType.Value
                    Case "ALL"
                        If e.Cell.Tag = 1 Then
                            For Each item In grdBeforeOperate.Rows
                                item.Height = e.Cell.Row.Band.Override.DefaultRowHeight
                            Next
                            e.Cell.Band.Columns("img").Width = 240
                            'e.Cell.Row.Height = e.Cell.Row.Band.Override.DefaultRowHeight
                            e.Cell.Band.Columns("remarks").Width = 350
                            e.Cell.Tag = Nothing
                            grdBeforeOperate.Refresh()
                        Else
                            e.Cell.Band.Columns("img").Width = 240 * 2
                            e.Cell.Row.Height = 2 * e.Cell.Row.Band.Override.DefaultRowHeight
                            e.Cell.Band.Columns("remarks").Width = 120
                            e.Cell.Tag = 1
                        End If
                    Case Else
                        If e.Cell.Tag = 1 Then
                            For Each item In grdBeforeOperate.Rows
                                item.Height = e.Cell.Row.Band.Override.DefaultRowHeight
                            Next
                            e.Cell.Band.Columns("img").Width = 240
                            'e.Cell.Row.Height = e.Cell.Row.Band.Override.DefaultRowHeight
                            e.Cell.Band.Columns("remarks").Width = 350
                            e.Cell.Tag = Nothing
                            grdBeforeOperate.Refresh()
                        Else
                            e.Cell.Band.Columns("img").Width = 240 * 2 * 2
                            e.Cell.Row.Height = 2 * e.Cell.Row.Band.Override.DefaultRowHeight * 2
                            e.Cell.Band.Columns("remarks").Width = 120
                            e.Cell.Tag = 1
                        End If
                End Select
        End Select
    End Sub

    Private Sub grdAfterOperate_DoubleClickCell(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickCellEventArgs) Handles grdAfterOperate.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "img"
                Select Case cboViewType.Value
                    Case "ALL"
                        If e.Cell.Tag = 1 Then
                            For Each item In grdAfterOperate.Rows
                                item.Height = e.Cell.Row.Band.Override.DefaultRowHeight
                            Next
                            e.Cell.Band.Columns("img").Width = 240
                            'e.Cell.Row.Height = e.Cell.Row.Band.Override.DefaultRowHeight
                            e.Cell.Band.Columns("remarks").Width = 350
                            e.Cell.Tag = Nothing
                        Else
                            e.Cell.Band.Columns("img").Width = 240 * 2
                            e.Cell.Row.Height = 2 * e.Cell.Row.Band.Override.DefaultRowHeight
                            e.Cell.Band.Columns("remarks").Width = 120
                            e.Cell.Tag = 1
                        End If
                    Case Else
                        If e.Cell.Tag = 1 Then
                            For Each item In grdAfterOperate.Rows
                                item.Height = e.Cell.Row.Band.Override.DefaultRowHeight
                            Next
                            e.Cell.Band.Columns("img").Width = 240
                            e.Cell.Band.Columns("remarks").Width = 350
                            e.Cell.Tag = Nothing
                        Else
                            e.Cell.Band.Columns("img").Width = 240 * 2 * 2
                            e.Cell.Row.Height = 2 * e.Cell.Row.Band.Override.DefaultRowHeight * 2
                            e.Cell.Band.Columns("remarks").Width = 120
                            e.Cell.Tag = 1
                        End If
                End Select
        End Select
    End Sub

    Private Sub grdBeforeOperate_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdBeforeOperate.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "remarks"
                Dim img = CType(e.Cell.Row.Tag, customer_image)
                img.remarks = e.Cell.Value
                Dim rs = ImageFactory.UpdateCustomer_Image(img)
                If Not rs.IsSuccess Then
                    Factory.ShowBalloonTip(rs.message, "變更失敗")
                End If
            Case "is_model"
                Dim img = CType(e.Cell.Row.Tag, customer_image)
                img.is_model = e.Cell.Value
                Dim rs = ImageFactory.UpdateCustomer_Image(img)
                If Not rs.IsSuccess Then
                    Factory.ShowBalloonTip(rs.message, "變更失敗")
                End If
        End Select
    End Sub

    Private Sub grdAfterOperate_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdAfterOperate.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "remarks"
                Dim img = CType(e.Cell.Row.Tag, customer_image)
                img.remarks = e.Cell.Value
                Dim rs = ImageFactory.UpdateCustomer_Image(img)
                If Not rs.IsSuccess Then
                    Factory.ShowBalloonTip(rs.message, "變更失敗")
                End If
            Case "is_model"
                Dim img = CType(e.Cell.Row.Tag, customer_image)
                img.is_model = e.Cell.Value
                Dim rs = ImageFactory.UpdateCustomer_Image(img)
                If Not rs.IsSuccess Then
                    Factory.ShowBalloonTip(rs.message, "變更失敗")
                End If
        End Select
    End Sub

    Private Sub grdBeforeOperate_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdBeforeOperate.BeforeRowsDeleted, grdAfterOperate.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show("確定移除此照片?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
            Exit Sub
        End If
        Dim rs = ImageFactory.DeleteCustomer_Image(e.Rows(0).Tag)
        If rs.IsSuccess Then
            rs = ImageFactory.DeleteImageRepository(CType(e.Rows(0).Tag, customer_image).img_id)
        Else
            e.Cancel = True
            Factory.ShowBalloonTip(rs.message, "移除失敗")
            Exit Sub
        End If
    End Sub

    Private Sub grdBeforeOperate_ClickCell(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles grdBeforeOperate.ClickCell, grdAfterOperate.ClickCell
        Select Case e.Cell.Column.Key
            Case "img"
                e.Cell.Row.Selected = True
        End Select
    End Sub

    Private Sub btnBeforeOperateBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBeforeOperateBrowse.Click
        Dim addImg As New AddImage
        Dim imgObj As image_repository = ImageFactory.ImportImageWidthDialog
        If imgObj IsNot Nothing Then
            ImageFactory.InsertImageToRepository(imgObj)

            Dim cust_img As New customer_image
            cust_img.pkey = Guid.NewGuid
            If orderHeader IsNot Nothing Then
                cust_img.order_num = orderHeader.order_num
            End If
            cust_img.cust_id = custObj.cust_id
            cust_img.cust_name = custObj.cust_name
            cust_img.img_id = imgObj.img_id
            cust_img.time_stamp = "BO"
            If detailItem IsNot Nothing Then
                cust_img.heal_detail_no = detailItem.heal_detail_no
                cust_img.pkey_item = detailItem.pkey
            End If

            Dim rs = ImageFactory.UpdateCustomer_Image(cust_img)
            If rs.IsSuccess Then
                Dim dr As UltraGridRow = Nothing
                dr = grdBeforeOperate.Rows.Band.AddNew()
                If dr IsNot Nothing Then
                    dr.Tag = cust_img
                    dr.Cells("img").Value = imgObj.content_image
                    dr.Cells("remarks").Value = imgObj.image_descr
                    dr.Cells("pkey").Value = cust_img.pkey
                    dr.Cells("order_num").Value = cust_img.order_num
                    dr.Cells("cust_id").Value = cust_img.cust_id
                    dr.Cells("time_stamp").Value = cust_img.time_stamp
                    dr.Cells("img_id").Value = cust_img.img_id
                    dr.Cells("is_model").Value = cust_img.is_model

                    dr.Update()
                End If
            Else
                Factory.ShowBalloonTip(rs.message, "新增失敗")
            End If

        End If

    End Sub

    Private Sub btnBeforeOperateCAM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBeforeOperateCAM.Click
        Dim imgObj = GetImageRepositoryByCAM()
        If imgObj IsNot Nothing Then
            Dim rs = ImageFactory.InsertImageToRepository(imgObj)
            If rs.IsSuccess Then
                If imgObj IsNot Nothing Then
                    Dim cust_img As New customer_image
                    cust_img.pkey = Guid.NewGuid
                    If orderHeader IsNot Nothing Then
                        cust_img.order_num = orderHeader.order_num
                    End If
                    cust_img.cust_id = custObj.cust_id
                    cust_img.cust_name = custObj.cust_name
                    cust_img.img_id = imgObj.img_id
                    cust_img.time_stamp = "BO"
                    If detailItem IsNot Nothing Then
                        cust_img.heal_detail_no = detailItem.heal_detail_no
                        cust_img.pkey_item = detailItem.pkey
                    End If

                    rs = ImageFactory.UpdateCustomer_Image(cust_img)
                    If rs.IsSuccess Then
                        Dim dr As UltraGridRow = Nothing
                        dr = grdBeforeOperate.Rows.Band.AddNew()
                        If dr IsNot Nothing Then
                            dr.Tag = cust_img
                            dr.Cells("img").Value = imgObj.content_image
                            dr.Cells("remarks").Value = imgObj.image_descr
                            dr.Cells("pkey").Value = cust_img.pkey
                            dr.Cells("order_num").Value = cust_img.order_num
                            dr.Cells("cust_id").Value = cust_img.cust_id
                            dr.Cells("time_stamp").Value = cust_img.time_stamp
                            dr.Cells("img_id").Value = cust_img.img_id
                            dr.Cells("is_model").Value = cust_img.is_model

                            dr.Update()
                        End If
                    Else
                        Factory.ShowBalloonTip(rs.message, "新增失敗")
                    End If
                End If
            Else
                Factory.ShowBalloonTip(rs.message, "新增失敗")
            End If

        End If

    End Sub

    Function GetDeviceName(Optional ByVal deviceName As String = Nothing) As Filter
        Dim frm As New ChooseCam
        Dim cameraObj As Filter = Nothing
        If String.IsNullOrEmpty(deviceName) Then
            If frm.ShowDialog(Me) = DialogResult.OK Then
                deviceName = frm.deviceName
            End If
        End If
        For Each item As Filter In Dispositivos.VideoInputDevices
            If item.Name = deviceName Then
                cameraObj = item
                Exit For
            End If
        Next
        If cameraObj Is Nothing Then
            cameraObj = GetDeviceName()
        End If
        Return cameraObj
    End Function

    Public Function GetImageByCAM() As Image
        Dim retVal As Image = Nothing
        Try
            Dispositivos = New Filters

            Dim cameraObj As Filter = Nothing
            Dim camObj As cam_setting = BeautyBase.Factory.GetCAMSetting(My.Computer.Name)
            If camObj Is Nothing Then
                cameraObj = GetDeviceName()
            Else
                cameraObj = GetDeviceName(camObj.device_name)
            End If

            CaptureInformation.Camera = cameraObj
            CaptureInformation.CaptureInfo = New Capture(CaptureInformation.Camera, Nothing)

            Dim videoObj As New VideoViewer(False)

            CaptureInformation.ConfWindow.txtPathVideo.Text = "C:\windows\Temp\Capture.avi"
            CaptureInformation.PathVideo = CaptureInformation.ConfWindow.txtPathVideo.Text ' "C:\windows\Temp\Capture.avi" 'txtPathVideo.Text
            ConfParamCam()
            PrepareCam(CaptureInformation.PathVideo)
            CaptureInformation.CaptureInfo.CaptureFrame()

            CaptureInformation.Counter = 1
            CaptureInformation.CounterFrames = 1
            If videoObj.ShowDialog(Me) = DialogResult.OK Then
                retVal = videoObj.imgObj.content_image
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統警告")
        End Try
        Return retVal
    End Function

    Public Function GetImageRepositoryByCAM() As image_repository
        Dim retVal As image_repository = Nothing
        Try
            Dispositivos = New Filters

            Dim cameraObj As Filter = Nothing
            Dim camObj As cam_setting = BeautyBase.Factory.GetCAMSetting(My.Computer.Name)
            If camObj Is Nothing Then
                cameraObj = GetDeviceName()
            Else
                cameraObj = GetDeviceName(camObj.device_name)
            End If

            CaptureInformation.Camera = cameraObj
            CaptureInformation.CaptureInfo = New Capture(CaptureInformation.Camera, Nothing)

            Dim videoObj As New VideoViewer(False)

            CaptureInformation.ConfWindow.txtPathVideo.Text = "C:\windows\Temp\Capture.avi"
            CaptureInformation.PathVideo = CaptureInformation.ConfWindow.txtPathVideo.Text ' "C:\Temp\Capture.avi" 'txtPathVideo.Text
            ConfParamCam()
            PrepareCam(CaptureInformation.PathVideo)
            CaptureInformation.CaptureInfo.CaptureFrame()

            CaptureInformation.Counter = 1
            CaptureInformation.CounterFrames = 1

            If videoObj.ShowDialog(Me) = DialogResult.OK Then
                retVal = videoObj.imgObj
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統警告")
        End Try
        Return retVal
    End Function

    Private Sub btnAfterOperateFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAfterOperateFile.Click
        Dim addImg As New AddImage
        Dim imgObj As image_repository = ImageFactory.ImportImageWidthDialog
        If imgObj IsNot Nothing Then
            ImageFactory.InsertImageToRepository(imgObj)

            Dim cust_img As New customer_image
            cust_img.pkey = Guid.NewGuid
            If orderHeader IsNot Nothing Then
                cust_img.order_num = orderHeader.order_num
            End If
            cust_img.cust_id = custObj.cust_id
            cust_img.cust_name = custObj.cust_name
            cust_img.img_id = imgObj.img_id
            cust_img.time_stamp = "AO"
            If detailItem IsNot Nothing Then
                cust_img.heal_detail_no = detailItem.heal_detail_no
                cust_img.pkey_item = detailItem.pkey
            End If

            Dim rs = ImageFactory.UpdateCustomer_Image(cust_img)
            If rs.IsSuccess Then
                Dim dr As UltraGridRow = Nothing
                dr = grdAfterOperate.Rows.Band.AddNew()
                If dr IsNot Nothing Then
                    dr.Tag = cust_img
                    dr.Cells("img").Value = imgObj.content_image
                    dr.Cells("remarks").Value = imgObj.image_descr
                    dr.Cells("pkey").Value = cust_img.pkey
                    dr.Cells("order_num").Value = cust_img.order_num
                    dr.Cells("cust_id").Value = cust_img.cust_id
                    dr.Cells("time_stamp").Value = cust_img.time_stamp
                    dr.Cells("img_id").Value = cust_img.img_id
                    dr.Cells("is_model").Value = cust_img.is_model

                    dr.Update()
                End If
            Else
                Factory.ShowBalloonTip(rs.message, "新增失敗")
            End If

        End If
    End Sub

    Private Sub btnAfterOperateCAM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAfterOperateCAM.Click
        Dim imgObj = GetImageRepositoryByCAM()
        If imgObj IsNot Nothing Then
            Dim rs = ImageFactory.InsertImageToRepository(imgObj)
            If rs.IsSuccess Then
                If imgObj IsNot Nothing Then
                    Dim cust_img As New customer_image
                    cust_img.pkey = Guid.NewGuid
                    If orderHeader IsNot Nothing Then
                        cust_img.order_num = orderHeader.order_num
                    End If
                    cust_img.cust_id = custObj.cust_id
                    cust_img.cust_name = custObj.cust_name
                    cust_img.img_id = imgObj.img_id
                    cust_img.time_stamp = "AO"
                    If detailItem IsNot Nothing Then
                        cust_img.heal_detail_no = detailItem.heal_detail_no
                        cust_img.pkey_item = detailItem.pkey
                    End If

                    rs = ImageFactory.UpdateCustomer_Image(cust_img)
                    If rs.IsSuccess Then
                        Dim dr As UltraGridRow = Nothing
                        dr = grdAfterOperate.Rows.Band.AddNew()
                        If dr IsNot Nothing Then
                            dr.Tag = cust_img
                            dr.Cells("img").Value = imgObj.content_image
                            dr.Cells("remarks").Value = imgObj.image_descr
                            dr.Cells("pkey").Value = cust_img.pkey
                            dr.Cells("order_num").Value = cust_img.order_num
                            dr.Cells("cust_id").Value = cust_img.cust_id
                            dr.Cells("time_stamp").Value = cust_img.time_stamp
                            dr.Cells("img_id").Value = cust_img.img_id
                            dr.Cells("is_model").Value = cust_img.is_model

                            dr.Update()
                        End If
                    Else
                        Factory.ShowBalloonTip(rs.message, "新增失敗")
                    End If
                End If
            Else
                Factory.ShowBalloonTip(rs.message, "新增失敗")
            End If

        End If
    End Sub

    Private Sub grdBeforeOperate_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdBeforeOperate.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnModel"
                e.Cell.Row.Cells("is_model").Value = Not e.Cell.Row.Cells("is_model").Value
        End Select
    End Sub

    Private Sub grdAfterOperate_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdAfterOperate.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnModel"
                e.Cell.Row.Cells("is_model").Value = Not e.Cell.Row.Cells("is_model").Value
        End Select
    End Sub

    Private Sub bwLoadImages_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadImages.DoWork
        LoadImages()
    End Sub

    Private Sub bwLoadImages_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadImages.RunWorkerCompleted
        If Me.InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf BackToMainThread))
        Else
            BackToMainThread()
        End If
    End Sub

    Sub BackToMainThread()
        Dim beforeOperateList = imagesList.Where(Function(p) p.time_stamp = "BO").ToList()
        Dim afterOperateList = imagesList.Where(Function(p) p.time_stamp = "AO").ToList()


        dsBeforeOperate.Rows.SetCount(beforeOperateList.Count)
        For i As Integer = 0 To beforeOperateList.Count - 1
            Dim item = beforeOperateList(i)

            Dim dr = grdBeforeOperate.Rows(i)
            dr.Tag = item
            dr.Cells("img").Value = item.content_image
            dr.Cells("remarks").Value = item.remarks
            dr.Cells("pkey").Value = item.pkey
            dr.Cells("order_num").Value = item.order_num
            dr.Cells("cust_id").Value = item.cust_id
            dr.Cells("time_stamp").Value = item.time_stamp
            dr.Cells("img_id").Value = item.img_id
            dr.Cells("is_model").Value = item.is_model

            dr.Update()


        Next
        dsAfterOperate.Rows.SetCount(afterOperateList.Count)
        For i As Integer = 0 To afterOperateList.Count - 1
            Dim item = afterOperateList(i)
            Dim dr = grdAfterOperate.Rows(i)
            dr.Tag = item
            dr.Cells("img").Value = item.content_image
            dr.Cells("remarks").Value = item.remarks
            dr.Cells("pkey").Value = item.pkey
            dr.Cells("order_num").Value = item.order_num
            dr.Cells("cust_id").Value = item.cust_id
            dr.Cells("time_stamp").Value = item.time_stamp
            dr.Cells("img_id").Value = item.img_id
            dr.Cells("is_model").Value = item.is_model

            dr.Update()
        Next
        ProgressBarStatus(False)
    End Sub

    Sub LoadImages()

        Dim pkey_item As Guid = Nothing
        If detailItem IsNot Nothing Then
            pkey_item = detailItem.pkey
        End If
        imagesList = ImageFactory.LoadCustomer_Images(custObj.cust_id, orderHeader.order_num, pkey_item)
        For Each item In imagesList.ToList()
            Dim imgObj = ImageFactory.GetImageByID(item.img_id)
            If imgObj IsNot Nothing Then
                item.content_image = imgObj.content_image
            Else
                ImageFactory.DeleteCustomer_Image(item)
                imagesList.Remove(item)
            End If
        Next
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        TimerAutoRun()
    End Sub

End Class