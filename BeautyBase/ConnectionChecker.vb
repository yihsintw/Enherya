Imports BeautyBase
Imports BeautyBase.Factory

Public Class ConnectionChecker
    Sub New()
        'UpdateConnectionStatus()
    End Sub
    Private _ConnAvailable As Boolean = True
    Public Property ConnectionAvailable() As Boolean
        Get
            Return _ConnAvailable
        End Get
        Set(ByVal value As Boolean)
            _ConnAvailable = value
        End Set
    End Property

    Private _connstatus As String
    Public Property ConnectionStatus() As String
        Get
            Return _connstatus
        End Get
        Set(ByVal value As String)
            _connstatus = value
        End Set
    End Property
    Event SendStatus(sender As Object, msg As String)
    Event CheckConnection_Completed(sender As Object, msg As String)

    Sub UpdateConnectionStatus()
        ConnectionStatus = ""
        ConnectionAvailable = True
        RaiseEvent SendStatus(1, "檢查媛緹美連線")
        If Not CheckConnectionAvailable(Factory.ConnStr_Timei) Then
            ConnectionAvailable = False
            ConnectionStatus = "無法連線到媛緹美"
            RaiseEvent SendStatus(1, "無法連線到媛緹美")
            RaiseEvent CheckConnection_Completed(1, "無法連線")
        Else
            RaiseEvent SendStatus(1, "媛緹美連線 OK")
            RaiseEvent CheckConnection_Completed(1, "連線 OK")
        End If
    End Sub

    Shared Function CheckConnectionAvailable(cnstr As String, Optional ConnectionTimeout As Integer = 3) As Boolean
        Dim retVal As Boolean = True
        If Not cnstr.Contains("Connect Timeout") Then
            If Not cnstr.EndsWith(";") Then
                cnstr &= ";"
            End If
            If ConnectionTimeout > 0 Then
                cnstr &= "Connect Timeout=" & ConnectionTimeout.ToString
            End If
        End If
        Dim conn As SqlClient.SqlConnection = Nothing
        Try
            conn = New SqlClient.SqlConnection(cnstr)
            conn.Open()
        Catch ex As Exception
            retVal = False
        Finally
            If conn IsNot Nothing Then
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
                conn.Dispose()
                conn = Nothing
            End If
        End Try
        Return retVal
    End Function
End Class
