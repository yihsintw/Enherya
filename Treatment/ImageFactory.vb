Imports System.IO

Public Class ImageFactory
    Public Shared Sub ImportImageWidthDialog(ByVal path As String)
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Title = "Set Image File"
        OpenFileDialog1.Filter = "Bitmap Files|*.bmp" & "|Gif Files|*.gif|JPEG Files|*.jpg"
        OpenFileDialog1.DefaultExt = "bmp"
        OpenFileDialog1.FilterIndex = 1
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.ShowDialog()
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.Cancel Then
            Exit Sub
        End If
        Dim sFilePath As String
        sFilePath = OpenFileDialog1.FileName
        If sFilePath = "" Then Exit Sub
        If System.IO.File.Exists(sFilePath) = False Then
            Exit Sub
        Else
            'txtImageFile.Text = sFilePath
            'mImageFilePath = sFilePath
            ImportImage(sFilePath)
        End If
    End Sub

    Shared Sub ImportImage(ByVal strFilePath As String)
        Dim fs As FileStream = New FileStream(strFilePath, FileMode.Open)
        Dim img As Byte() = New Byte(fs.Length) {}
        fs.Read(img, 0, fs.Length)
        fs.Close()

        ImportImage(fs)

        Dim mImageFile = Image.FromFile(strFilePath)
        Dim imgHeight As Integer = mImageFile.Height
        Dim imgWidth As Integer = mImageFile.Width
        Dim imgLength As Integer = mImageFile.PropertyItems.Length
        Dim imgType As String = Path.GetExtension(strFilePath)
        mImageFile = Nothing
    End Sub

    Shared Sub ImportImage(ByVal fs As FileStream)
        Dim img As Byte() = New Byte(fs.Length) {}
        fs.Read(img, 0, fs.Length)
        fs.Close()

        Dim mImageFile = Image.FromStream(fs)
        Dim imgHeight As Integer = mImageFile.Height
        Dim imgWidth As Integer = mImageFile.Width
        Dim imgLength As Integer = mImageFile.PropertyItems.Length
        Dim imgType As String = "" 'Path.GetExtension(mImageFile.RawFormat .RawFormat)
        mImageFile = Nothing
    End Sub
End Class
