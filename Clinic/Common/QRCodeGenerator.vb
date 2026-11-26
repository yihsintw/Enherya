Imports System.Drawing
Imports System.Drawing.Imaging
Imports QRCoder

''' <summary>
''' QR Code 產生器類別
''' </summary>
Public Class QRCodeGenerator : Implements IDisposable

    ''' <summary>
    ''' 將 URL 轉換成 QR Code 圖片
    ''' </summary>
    ''' <param name="url">要轉換的 URL</param>
    ''' <param name="pixelPerModule">每個模組的像素大小（預設為 20）</param>
    ''' <returns>QR Code 圖片</returns>
    Public Shared Function GenerateQRCode(url As String, Optional pixelPerModule As Integer = 20) As Bitmap
        If String.IsNullOrWhiteSpace(url) Then
            Throw New ArgumentException("URL 不可為空", NameOf(url))
        End If

        Try
            Using qrGenerator As New QRCoder.QRCodeGenerator()
                Dim qrCodeData As QRCodeData = qrGenerator.CreateQrCode(url, QRCoder.QRCodeGenerator.ECCLevel.Q)
                Using qrCode As New QRCode(qrCodeData)
                    Dim qrCodeImage As Bitmap = qrCode.GetGraphic(pixelPerModule)
                    Return New Bitmap(qrCodeImage)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception($"生成 QR Code 時發生錯誤: {ex.Message}", ex)
        End Try
    End Function

    ''' <summary>
    ''' 將 URL 轉換成 QR Code 並儲存為圖檔
    ''' </summary>
    ''' <param name="url">要轉換的 URL</param>
    ''' <param name="filePath">儲存路徑</param>
    ''' <param name="pixelPerModule">每個模組的像素大小（預設為 20）</param>
    ''' <param name="imageFormat">圖片格式（預設為 PNG）</param>
    Public Shared Sub SaveQRCodeToFile(url As String, filePath As String, Optional pixelPerModule As Integer = 20, Optional imageFormat As ImageFormat = Nothing)
        If imageFormat Is Nothing Then
            imageFormat = ImageFormat.Png
        End If

        If String.IsNullOrWhiteSpace(filePath) Then
            Throw New ArgumentException("檔案路徑不可為空", NameOf(filePath))
        End If

        Try
            Using qrCodeImage As Bitmap = GenerateQRCode(url, pixelPerModule)
                ' 確保目錄存在
                Dim directory As String = IO.Path.GetDirectoryName(filePath)
                If Not String.IsNullOrEmpty(directory) AndAlso Not IO.Directory.Exists(directory) Then
                    IO.Directory.CreateDirectory(directory)
                End If

                ' 儲存圖片
                qrCodeImage.Save(filePath, imageFormat)
            End Using
        Catch ex As Exception
            Throw New Exception($"儲存 QR Code 圖檔時發生錯誤: {ex.Message}", ex)
        End Try
    End Sub

    ''' <summary>
    ''' 驗證 URL 格式是否正確
    ''' </summary>
    ''' <param name="url">要驗證的 URL</param>
    ''' <returns>是否為有效的 URL</returns>
    Public Shared Function IsValidUrl(url As String) As Boolean
        If String.IsNullOrWhiteSpace(url) Then
            Return False
        End If

        Dim uriResult As Uri = Nothing
        Return Uri.TryCreate(url, UriKind.Absolute, uriResult) AndAlso
               (uriResult.Scheme = Uri.UriSchemeHttp OrElse uriResult.Scheme = Uri.UriSchemeHttps)
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        'Throw New NotImplementedException()
    End Sub
End Class
