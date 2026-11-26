Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO

''' <summary>
''' QR Code 產生器表單
''' </summary>
Public Class frmQRCodeViewer
    Public Property BasePath As String = "http://192.168.1.113"
    Public Property WebPath As String = String.Empty
    Public Property Param As String = String.Empty

    Public Property WebUploadId As Integer

    Private currentQRCodeImage As Bitmap = Nothing

    Private pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmQRCodeGenerator_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' 初始化圖片格式下拉選單
        cboImageFormat.Items.Clear()
        cboImageFormat.Items.Add("PNG")
        cboImageFormat.Items.Add("JPG")
        cboImageFormat.Items.Add("BMP")
        cboImageFormat.Items.Add("GIF")
        cboImageFormat.SelectedIndex = 0

        ' 初始化像素大小
        nudPixelSize.Value = 20
        nudPixelSize.Minimum = 5
        nudPixelSize.Maximum = 50

        ' 設定預設說明
        lblStatus.Text = "請輸入 URL"
        lblStatus.ForeColor = Color.Gray

        AddHandler tm.Tick, AddressOf Timer_Tick

        'txtUrl.DataBindings.Add("Text", Me, "WebPath", False, DataSourceUpdateMode.OnPropertyChanged)
        pb.ShowLoadingBar()
        bwInitLoad.RunWorkerAsync()
    End Sub

    ''' <summary>
    ''' 生成 QR Code
    ''' </summary>
    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        GenerateQrCode()
    End Sub

    Sub GenerateQrCode()
        Try
            Dim url As String = txtUrl.Text.Trim()

            ' 驗證 URL
            If String.IsNullOrWhiteSpace(url) Then
                MessageBox.Show("請輸入 URL", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtUrl.Focus()
                Return
            End If

            If Not QRCodeGenerator.IsValidUrl(url) Then
                Dim result = MessageBox.Show("輸入的 URL 格式可能不正確，是否繼續生成？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.No Then
                    Return
                End If
            End If

            ' 清除舊圖片
            If currentQRCodeImage IsNot Nothing Then
                currentQRCodeImage.Dispose()
                currentQRCodeImage = Nothing
            End If

            ' 生成 QR Code
            Cursor = Cursors.WaitCursor
            lblStatus.Text = "正在生成 QR Code..."
            lblStatus.ForeColor = Color.Blue
            Application.DoEvents()

            Dim pixelSize As Integer = CInt(nudPixelSize.Value)
            currentQRCodeImage = QRCodeGenerator.GenerateQRCode(url, pixelSize)

            ' 顯示圖片
            picQRCode.Image = currentQRCodeImage
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom

            ' 啟用儲存按鈕
            btnSave.Enabled = True
            btnCopy.Enabled = True

            lblStatus.Text = "QR Code 生成成功"
            lblStatus.ForeColor = Color.Green

        Catch ex As Exception
            MessageBox.Show($"生成 QR Code 時發生錯誤:{vbCrLf}{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblStatus.Text = "生成失敗"
            lblStatus.ForeColor = Color.Red
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>
    ''' 儲存 QR Code 圖檔
    ''' </summary>
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If currentQRCodeImage Is Nothing Then
            MessageBox.Show("請先生成 QR Code", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using saveDialog As New SaveFileDialog()
                ' 設定預設檔名
                Dim defaultFileName As String = "QRCode_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")

                ' 根據選擇的格式設定對話框
                Select Case cboImageFormat.SelectedItem.ToString().ToUpper()
                    Case "PNG"
                        saveDialog.Filter = "PNG 圖片|*.png"
                        saveDialog.DefaultExt = "png"
                        defaultFileName &= ".png"
                    Case "JPG"
                        saveDialog.Filter = "JPG 圖片|*.jpg"
                        saveDialog.DefaultExt = "jpg"
                        defaultFileName &= ".jpg"
                    Case "BMP"
                        saveDialog.Filter = "BMP 圖片|*.bmp"
                        saveDialog.DefaultExt = "bmp"
                        defaultFileName &= ".bmp"
                    Case "GIF"
                        saveDialog.Filter = "GIF 圖片|*.gif"
                        saveDialog.DefaultExt = "gif"
                        defaultFileName &= ".gif"
                End Select

                saveDialog.FileName = defaultFileName
                saveDialog.Title = "儲存 QR Code"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    Cursor = Cursors.WaitCursor
                    lblStatus.Text = "正在儲存圖檔..."
                    lblStatus.ForeColor = Color.Blue
                    Application.DoEvents()

                    ' 取得圖片格式
                    Dim format As ImageFormat = ImageFormat.Png
                    Select Case cboImageFormat.SelectedItem.ToString().ToUpper()
                        Case "PNG"
                            format = ImageFormat.Png
                        Case "JPG"
                            format = ImageFormat.Jpeg
                        Case "BMP"
                            format = ImageFormat.Bmp
                        Case "GIF"
                            format = ImageFormat.Gif
                    End Select

                    ' 儲存圖片
                    currentQRCodeImage.Save(saveDialog.FileName, format)

                    lblStatus.Text = $"圖檔已儲存至: {saveDialog.FileName}"
                    lblStatus.ForeColor = Color.Green

                    MessageBox.Show("QR Code 圖檔儲存成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show($"儲存圖檔時發生錯誤:{vbCrLf}{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblStatus.Text = "儲存失敗"
            lblStatus.ForeColor = Color.Red
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>
    ''' 複製 QR Code 到剪貼簿
    ''' </summary>
    Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
        If currentQRCodeImage Is Nothing Then
            MessageBox.Show("請先生成 QR Code", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Clipboard.SetImage(currentQRCodeImage)
            lblStatus.Text = "QR Code 已複製到剪貼簿"
            lblStatus.ForeColor = Color.Green
            MessageBox.Show("QR Code 已複製到剪貼簿！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"複製到剪貼簿時發生錯誤:{vbCrLf}{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' 清除畫面
    ''' </summary>
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtUrl.Clear()
        picQRCode.Image = Nothing
        If currentQRCodeImage IsNot Nothing Then
            currentQRCodeImage.Dispose()
            currentQRCodeImage = Nothing
        End If
        btnSave.Enabled = False
        btnCopy.Enabled = False
        lblStatus.Text = "請輸入 URL"
        lblStatus.ForeColor = Color.Gray
        txtUrl.Focus()
    End Sub

    ''' <summary>
    ''' 關閉表單
    ''' </summary>
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ''' <summary>
    ''' 表單關閉時清理資源
    ''' </summary>
    Private Sub frmQRCodeGenerator_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If currentQRCodeImage IsNot Nothing Then
            currentQRCodeImage.Dispose()
            currentQRCodeImage = Nothing
        End If
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        BasePath &= IIf(Not BasePath.EndsWith("/"), "/", "")
        WebUploadId = eDocFactory.instance.CreateWebUploadId()
        WebPath = $"{BasePath}WebUpload/{WebUploadId}/Orders/{Param}"
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        'txtUrl.DataBindings.Add("Text", Me, "WebPath", False)
                        txtUrl.Text = WebPath
                        Me.Text = $"請使用手機掃描上傳檔案(Id:{WebUploadId})"
                        pb.Hide()

                        GenerateQrCode()

                        tm.Enabled = True
                        tm.Start()

                    End Sub)
    End Sub

    Dim tm As New Timer() With {.Interval = 1000}
    Sub Timer_Tick()
        If Not bwCheckFileUploadStatus.IsBusy Then
            bwCheckFileUploadStatus.RunWorkerAsync()
        End If

    End Sub

    Private Sub bwCheckFileUploadStatus_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwCheckFileUploadStatus.DoWork
        Dim rs = eDocFactory.instance.CheckWebUploadStatus(WebUploadId)
        e.Result = rs
    End Sub

    Private Sub bwCheckFileUploadStatus_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwCheckFileUploadStatus.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            tm.Stop()
                            tm.Enabled = False
                            Me.Close()
                        End If

                    End Sub)
    End Sub

    ''' <summary>
    ''' 表單關閉時清理資源
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub frmQRCodeViewer_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        'If bwCheckFileUploadStatus.IsBusy Then
        '    bwCheckFileUploadStatus.CancelAsync()
        'End If
        'If bwInitLoad.IsBusy Then
        '    bwInitLoad.CancelAsync()
        'End If
        tm.Stop()
        tm.Enabled = False
        tm = Nothing
        bwCheckFileUploadStatus.Dispose()
        bwInitLoad.Dispose()
        bwCheckFileUploadStatus = Nothing
        bwInitLoad = Nothing

    End Sub
End Class
