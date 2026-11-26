Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports DirectX.Capture

Public Class ucCustPhotoViewer

    Private _imagesList As List(Of customer_image)
    Public Property imagesList() As List(Of customer_image)
        Get
            Return _imagesList
        End Get
        Set(ByVal value As List(Of customer_image))
            _imagesList = value
        End Set
    End Property

    Private _cust_id As String
    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            _cust_id = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property

    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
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

    'Private _ordHeader As ord010
    'Public Property ordHeader() As ord010
    '    Get
    '        Return _ordHeader
    '    End Get
    '    Set(ByVal value As ord010)
    '        _ordHeader = value
    '    End Set
    'End Property

    Private _detailItem As heal_detail
    Public Property detailItem() As heal_detail
        Get
            Return _detailItem
        End Get
        Set(ByVal value As heal_detail)
            _detailItem = value
        End Set
    End Property

    Private _ordItem As ord010_item
    Public Property ordItem() As ord010_item
        Get
            Return _ordItem
        End Get
        Set(ByVal value As ord010_item)
            _ordItem = value
        End Set
    End Property


    Public Sub LoadCustomerPhoto(ByVal strCustID As String, ByVal strOrderNum As String, ByVal strHealDetailNo As String)
        cust_id = strCustID
        order_num = strOrderNum
        heal_detail_no = strHealDetailNo
        custObj = CustFactory.instance.GetCustomer(cust_id)
        orderHeader = OrderFactory.GetOrderByOrderNum(order_num)
        detailItem = Treatment.instance.GetHealDetail(heal_detail_no)
        ordItem = OrderFactory.GetOrderItemByHealDetailNo(order_num, heal_detail_no)
        lblCustName.Text = custObj.cust_name
        lblOrderNum.Text = orderHeader.order_num
        lblItemName.Text = detailItem.qualified_full_name

        ProgressBarStatus(True)
        bwLoadImages.RunWorkerAsync()
    End Sub

    Sub LoadImages()
        imagesList = ImageFactory.LoadCustomer_Images(cust_id, order_num, heal_detail_no)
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

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        TimerAutoRun()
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

    Private Sub grdBeforeOperate_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdBeforeOperate.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnModel"
                e.Cell.Row.Cells("is_model").Value = Not e.Cell.Row.Cells("is_model").Value
        End Select
    End Sub

    Private Sub grdBeforeOperate_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles grdBeforeOperate.ClickCell
        Select Case e.Cell.Column.Key
            Case "img"
                e.Cell.Row.Selected = True
        End Select
    End Sub

    Private Sub grdBeforeOperate_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdBeforeOperate.BeforeRowsDeleted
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

    Private Sub grdAfterOperate_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdAfterOperate.AfterCellUpdate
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

    Private Sub grdAfterOperate_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdAfterOperate.BeforeRowsDeleted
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

    Private Sub grdAfterOperate_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles grdAfterOperate.ClickCell
        Select Case e.Cell.Column.Key
            Case "img"
                e.Cell.Row.Selected = True
        End Select
    End Sub

    Private Sub grdAfterOperate_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdAfterOperate.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnModel"
                e.Cell.Row.Cells("is_model").Value = Not e.Cell.Row.Cells("is_model").Value
        End Select
    End Sub

    Private Sub grdAfterOperate_DoubleClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickCellEventArgs) Handles grdAfterOperate.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "img"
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
        End Select
    End Sub

    Private Sub grdBeforeOperate_DoubleClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickCellEventArgs) Handles grdBeforeOperate.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "img"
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
                cust_img.pkey_item = ordItem.pkey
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
                cust_img.pkey_item = ordItem.pkey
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
                        cust_img.pkey_item = ordItem.pkey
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
                        cust_img.pkey_item = ordItem.pkey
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
End Class
