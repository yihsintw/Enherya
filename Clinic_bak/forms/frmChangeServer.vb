Imports BeautyBase
Imports BeautyDAL


Public Class frmChangeServer

    Private Sub frmChangeServer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadServers()
    End Sub

    Sub LoadServers()
        Dim serverList As New List(Of LookupString)
        Dim storeloc As String = My.Settings.StoreLoc
        serverList.Add(New LookupString() With {.descr = "本機", .code = My.Settings.Conn0})
        If Trim(storeloc).ToLower = "conn1" Then
            serverList.Add(New LookupString() With {.descr = "台北伺服器", .code = My.Settings.Conn1})
        Else
            serverList.Add(New LookupString() With {.descr = "台北伺服器", .code = My.Settings.Conn1A})
        End If

        If Trim(storeloc).ToLower = "conn2" Then
            serverList.Add(New LookupString() With {.descr = "高雄伺服器", .code = My.Settings.Conn2})
        Else
            serverList.Add(New LookupString() With {.descr = "高雄伺服器", .code = My.Settings.Conn2A})
        End If

        If Trim(storeloc).ToLower = "conn3" Then
            serverList.Add(New LookupString() With {.descr = "台南伺服器", .code = My.Settings.Conn3})
            serverList.Add(New LookupString() With {.descr = "海外伺服器", .code = My.Settings.Conn4})
        Else
            serverList.Add(New LookupString() With {.descr = "台南伺服器", .code = My.Settings.Conn3A})
            serverList.Add(New LookupString() With {.descr = "海外伺服器", .code = My.Settings.Conn4A})
        End If

        cbxServer.DataSource = serverList
        cbxServer.DisplayMember = "descr"
        cbxServer.ValueMember = "code"
        cbxServer.Value = My.Settings.AppConn

        txtAddress.Text = Factory.GetCurrentConnectionServerName()

    End Sub

    
    Private Sub cbxServer_SelectionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxServer.SelectionChanged
        txtAddress.Text = GetServerName(cbxServer.Value)
        
    End Sub

    Function GetServerName(cnstr As String) As String
        Dim serverName As String = ""
        Try
            Using db As New BeautyClassesDataContext(cnstr)
                serverName = db.Connection.DataSource
            End Using
        Catch ex As Exception
            Throw New Exception("無效連線字串" & vbCrLf & "原因: " & ex.Message)
        End Try
        Return serverName
    End Function

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChange.Click
        My.Settings.AppConn = cbxServer.Value
        My.Settings.Save()
        Factory.ShowBalloonTip("資料庫連線變更成功")
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub btnTestConnection_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTestConnection.Click
        Dim cnstr As String = cbxServer.Value
        Dim rs = Factory.TestConnection(cnstr)
        Factory.ShowBalloonTip(rs.message)
    End Sub
End Class