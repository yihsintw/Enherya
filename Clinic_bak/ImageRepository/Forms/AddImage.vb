Imports BeautyDAL
Imports BeautyBase
Imports System.IO


Public Class AddImage
    Dim _imageObj As image_repository
    Property ImageObj() As image_repository
        Get
            Return _imageObj
        End Get
        Set(ByVal value As image_repository)
            _imageObj = value
        End Set
    End Property

    Private Sub btnBrowser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowser.Click
        ImageObj = ImageFactory.ImportImageWidthDialog()
        LoadImage()
    End Sub

    Sub SetImage(ByVal ir As image_repository)
        imageObj = ir
        LoadImage()
    End Sub
    Sub LoadImage()
        If imageObj IsNot Nothing Then
            pbxContent.Image = Image.FromStream(New MemoryStream(imageObj.image_content.ToArray()))
        Else
            pbxContent.Image = ImageLibrary.Images("no_picture")
        End If
    End Sub

    Private Sub AddImage_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If imageObj IsNot Nothing Then
            pbxContent.Image = Image.FromStream(New MemoryStream(imageObj.image_content.ToArray()))
        End If
    End Sub

    Private Sub btnChoose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChoose.Click
        If imageObj IsNot Nothing Then
            If String.IsNullOrEmpty(imageObj.img_id) Then
                ImageObj.img_id = num_gen.GetNextNum("IMG")
            End If
            ImageFactory.InsertImageToRepository(ImageObj)
            DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class