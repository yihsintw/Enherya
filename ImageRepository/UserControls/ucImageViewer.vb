Imports BeautyBase
Imports ImageRepository
Imports BeautyDAL
Imports System.IO
Imports DirectX.Capture

<System.ComponentModel.DefaultBindingProperty("img_id")> _
Public Class ucImageViewer
    <System.ComponentModel.Bindable(True)> _
    Private _img_id As String = ""

    <System.ComponentModel.Bindable(True)> _
    Public Property img_id() As String
        Get
            Return _img_id
        End Get
        Set(ByVal value As String)
            _img_id = value
            If Not String.IsNullOrEmpty(value) Then
                Dim imgObj As image_repository = ImageFactory.GetImageByID(value)
                If imgObj IsNot Nothing Then
                    imageContent = imgObj.content_image
                Else
                    imageContent = ImageList1.Images("no_picture")
                End If
            Else
                imageContent = ImageList1.Images("no_picture")
            End If
        End Set
    End Property

    Public Property imageContent() As Image
        Get
            Return pbxImage.Image
        End Get
        Set(ByVal value As Image)
            pbxImage.Image = value
        End Set
    End Property

    Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowse.Click
        Dim addImg As New ImageRepository.AddImage
        Dim imgObj As image_repository = ImageFactory.ImportImageWidthDialog
        If imgObj IsNot Nothing Then
            addImg.ImageObj = imgObj
            If addImg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                img_id = addImg.ImageObj.img_id
                RaiseEvent OnImageChanged(img_id)
            End If
        End If
    End Sub

    Private Sub pbxImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbxImage.Click
        If Not String.IsNullOrEmpty(img_id) Then
            Dim frmAddImg As New ImageRepository.AddImage
            frmAddImg.ImageObj = ImageFactory.GetImageByID(img_id)
            If frmAddImg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                img_id = frmAddImg.ImageObj.img_id
                RaiseEvent OnImageChanged(img_id)
            End If
        Else
            btnBrowse.PerformClick()
        End If
    End Sub

    Delegate Sub deleImageChanged(ByVal img_id As String)
    Event OnImageChanged As deleImageChanged

    'Public Dispositivos As Filters

    Function GetDeviceName(Optional ByVal deviceName As String = Nothing) As Filter
        Dim frm As New CapDevice.ChooseCam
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

    Private Sub btnCAM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCAM.Click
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

            Dim videoObj As New VideoViewer

            CaptureInformation.ConfWindow.txtPathVideo.Text = "C:\Temp\Capture.avi"
            CaptureInformation.PathVideo = CaptureInformation.ConfWindow.txtPathVideo.Text ' "C:\Temp\Capture.avi" 'txtPathVideo.Text
            ConfParamCam()
            PrepareCam(CaptureInformation.PathVideo)
            CaptureInformation.CaptureInfo.CaptureFrame()

            CaptureInformation.Counter = 1
            CaptureInformation.CounterFrames = 1


            If videoObj.ShowDialog(Me) = DialogResult.OK Then
                pbxImage.Image = videoObj.pcbImage
                _img_id = videoObj.img_id
                RaiseEvent OnImageChanged(img_id)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "系統警告")
        End Try

    End Sub

    'Global variables definition


End Class
