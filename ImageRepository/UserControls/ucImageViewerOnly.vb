Imports BeautyBase
Imports ImageRepository
Imports BeautyDAL
Imports System.IO

<System.ComponentModel.DefaultBindingProperty("img_id")> _
Public Class ucImageViewerOnly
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
                    Image = imgObj.content_image
                    Tag = imgObj
                Else
                    Image = ImageList1.Images("no_picture")
                    Tag = Nothing
                End If
            Else
                Image = ImageList1.Images("no_picture")
            End If
        End Set
    End Property

    Public Overloads Property Tag() As Object
        Get
            Return pbxImage.Tag
        End Get
        Set(ByVal value As Object)
            pbxImage.Tag = value
        End Set
    End Property

    Public Property Image() As Image
        Get
            Return pbxImage.Image
        End Get
        Set(ByVal value As Image)
            pbxImage.Image = value
        End Set
    End Property

    Delegate Sub deleImageChanged(ByVal img_id As String)
    Event OnImageChanged As deleImageChanged

    Private Sub UltraPictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbxImage.Click
        If Tag IsNot Nothing Then
            Dim frmViewImg As New ImageRepository.ViewImage
            frmViewImg.ImageObj = Tag
            frmViewImg.ShowDialog()
        End If
    End Sub
End Class
