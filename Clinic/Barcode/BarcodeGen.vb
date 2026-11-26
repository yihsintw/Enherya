Imports System.ComponentModel
Imports Aspose.BarCode.Generation

Public Class BarcodeGen
    Dim pb As frmLoadingData = My.Forms.frmLoadingData()
    Dim bmpCode39 As Bitmap
    Dim bmpPdf417 As Bitmap
    Dim bmpQR As Bitmap
    Dim codeText As String = ""

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Try
            codeText = txtCodeText.Text & ""

            If String.IsNullOrEmpty(codeText) Then
                pb.Hide()
                MessageBox.Show("條碼文字不可空白")

                Exit Sub
            End If

            If Not bw.IsBusy Then
                bw.RunWorkerAsync()
                pb.ShowLoadingBar("產生條碼中...")

            End If



        Catch ex As Exception
        Finally

        End Try



    End Sub

    Private Sub BarcodeGen_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub BarcodeGen_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                UltraButton1.PerformClick()
        End Select
    End Sub

    Private Sub bw_DoWork(sender As Object, e As DoWorkEventArgs) Handles bw.DoWork
        Using gen As New BarcodeGenerator(EncodeTypes.Code39Standard)
            gen.CodeText = txtCodeText.Text & ""
            gen.BarcodeType = EncodeTypes.Code39Standard
            bmpCode39 = gen.GenerateBarCodeImage()

            gen.BarcodeType = EncodeTypes.Pdf417
            bmpPdf417 = gen.GenerateBarCodeImage()

            gen.BarcodeType = EncodeTypes.QR
            bmpQR = gen.GenerateBarCodeImage()
        End Using


    End Sub


    Private Sub bw_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bw.RunWorkerCompleted
        BeginInvoke(Sub()
                        pbxCode39.Image = bmpCode39
                        pbxCode39.SizeMode = PictureBoxSizeMode.StretchImage
                        pbxPdf417.Image = bmpPdf417
                        pbxQR.Image = bmpQR

                        pb.Hide()

                        txtCodeText.SelectAll()
                    End Sub)
    End Sub

    Private Sub txtCodeText_Enter(sender As Object, e As EventArgs) Handles txtCodeText.Enter
        'txtCodeText.SelectAll()
    End Sub

    Private Sub BarcodeGen_Load(sender As Object, e As EventArgs) Handles Me.Load
        UltraButton1.PerformClick()
    End Sub
End Class

