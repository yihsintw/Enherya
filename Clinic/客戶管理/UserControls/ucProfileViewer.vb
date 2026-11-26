Imports BeautyBase
Imports BeautyDAL
Imports System.IO
Imports DirectX.Capture

<System.ComponentModel.DefaultBindingProperty("cust_id")> _
Public Class ucProfileViewer
    <System.ComponentModel.Bindable(True)> _
    Private _toc_id As Integer?

    <System.ComponentModel.Bindable(True)> _
    Public Property toc_id() As Integer?
        Get
            Return _toc_id
        End Get
        Set(ByVal value As Integer?)
            _toc_id = value
            'If Not String.IsNullOrEmpty(value) Then
            '    imgObj = ImageController.GetToc(_toc_id)
            '    If imgObj IsNot Nothing Then
            '        imageContent = imgObj.image_content
            '        file_path = String.Format("{0}{1}", imgObj.directory_path, imgObj.file_name)
            '    Else
            '        imageContent = ImageList1.Images("no_picture")
            '        file_path = ""
            '    End If
            'Else
            '    imageContent = ImageList1.Images("no_picture")
            '    file_path = ""
            'End If
        End Set
    End Property


    <System.ComponentModel.Bindable(True)> _
    Private _cust_id As String
    <System.ComponentModel.Bindable(True)> _
    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            If _cust_id <> value Then
                _cust_id = value
                If Not String.IsNullOrEmpty(value) Then
                    imgObj = ImageController.GetProfileTocByCustId(value)
                    If imgObj IsNot Nothing Then
                        toc_id = imgObj.toc_id
                        If imgObj.image_content IsNot Nothing Then
                            imageContent = imgObj.image_content
                        End If
                        If Not imgObj.directory_path.EndsWith("\") Then
                            imgObj.directory_path &= "\"
                        End If
                        file_path = String.Format("{0}{1}", imgObj.directory_path, imgObj.file_name)
                    Else
                        imageContent = ImageList1.Images("no_picture")
                        file_path = ""
                    End If
                Else
                    imageContent = ImageList1.Images("no_picture")
                    file_path = ""
                End If
            End If
        End Set
    End Property

    Private _imgObj As img_toc
    Public Property imgObj() As img_toc
        Get
            Return _imgObj
        End Get
        Set(ByVal value As img_toc)
            _imgObj = value
        End Set
    End Property

    Private _file_path As String
    Public Property file_path() As String
        Get
            Return _file_path
        End Get
        Set(ByVal value As String)
            _file_path = value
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

    'Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim addImg As New AddImage
    '    Dim imgObj As image_repository = ImageFactory.ImportImageWidthDialog
    '    If imgObj IsNot Nothing Then
    '        addImg.ImageObj = imgObj
    '        If addImg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
    '            img_id = addImg.ImageObj.img_id
    '            RaiseEvent OnImageChanged(img_id)
    '        End If
    '    End If
    'End Sub

    Private Sub pbxImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbxImage.Click
        If Not String.IsNullOrEmpty(file_path) Then
            Dim f As New FileInfo(file_path)
            Dim frm As New frmImageViewer(f)
            frm.Show(Me)
        Else
            'btnBrowse.PerformClick()
        End If
    End Sub

    Sub LoadImage()
        If Not String.IsNullOrEmpty(file_path) Then
            Dim f As New FileInfo(file_path)
            Dim frm As New frmImageViewer(f)
            frm.Show(Me)
        Else
            'btnBrowse.PerformClick()
        End If
    End Sub

    Delegate Sub deleImageChanged(ByVal img_id As String)
    Event OnImageChanged As deleImageChanged

    'Public Dispositivos As Filters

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


    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        'My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index)
    End Sub
End Class
