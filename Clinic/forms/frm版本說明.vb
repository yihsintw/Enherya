Public Class frm版本說明

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Dim pb As New frmLoadingData
    Private Sub frm版本說明_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim version As String = ""
        If Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
            version = Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString()
        Else
            version = My.Application.Info.Version.ToString()
        End If
        Me.Text = String.Format(LangTo("版本更新說明 [目前版本 - {0}]"), version)
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private _content As String
    Public Property content() As String
        Get
            Return _content
        End Get
        Set(ByVal value As String)
            _content = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim FilePath As String = ""
        Dim DirPath As String = My.Application.Info.DirectoryPath
        FilePath = String.Format("{0}\forms\{1}", DirPath, "更新說明.txt")
        If My.Computer.FileSystem.FileExists(FilePath) Then
            content = My.Computer.FileSystem.ReadAllText(FilePath)
            e.Result = content
        End If

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          txtContent.Text = LangTo(content)
                                      End Sub))
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class