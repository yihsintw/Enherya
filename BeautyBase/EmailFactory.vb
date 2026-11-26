Public Class EmailFactory

    Shared _instance As EmailFactory
    Shared Function instance() As EmailFactory
        If _instance Is Nothing Then
            _instance = New EmailFactory
        End If
        Return _instance
    End Function

    Public Shared Function SendMail(ByVal msg As System.Net.Mail.MailMessage) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim smtp As New System.Net.Mail.SmtpClient
            smtp.Host = "smtp.gmail.com"
            Dim usrName As String = "enherya.tw@gmail.com"
            Dim psswd As String = "enherya@tw"
            smtp.Credentials = New Net.NetworkCredential(usrName, psswd)
            smtp.Port = 587
            smtp.EnableSsl = True

            msg.IsBodyHtml = True
            smtp.Send(msg)

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
End Class
