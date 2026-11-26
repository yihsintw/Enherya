Imports System.Deployment.Application

Public Class frm更新版本

    Private Sub frm更新版本_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pb.ShowProgressBar()
        If Not bwUpdate.IsBusy Then
            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim AD As ApplicationDeployment = ApplicationDeployment.CurrentDeployment
        Dim info As UpdateCheckInfo = Nothing
        Dim rs As New ReturnStatus
        Try
            info = AD.CheckForDetailedUpdate()
            rs.IsSuccess = True
        Catch dde As DeploymentDownloadException
            rs.IsSuccess = False
            rs.message = "The new version of the application cannot be downloaded at this time. " + ControlChars.Lf & ControlChars.Lf & "Please check your network connection, or try again later. Error: " + dde.Message
        Catch ioe As InvalidOperationException
            rs.IsSuccess = False
            rs.message = "This application cannot be updated. It is likely not a ClickOnce application. Error: " & ioe.Message
        End Try
        If rs.IsSuccess Then
            If (info.UpdateAvailable) Then
                Try
                    AD.Update()
                    rs.IsSuccess = True
                Catch ex As DeploymentDownloadException
                    rs.IsSuccess = False
                    rs.message = ex.Message
                End Try
            End If
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()

                                          If e.Error Is Nothing Then
                                              Dim rs As ReturnStatus = e.Result
                                              If rs.IsSuccess Then
                                                  lblstatus.Text = "版本已經更新, 系統將自動重開機"
                                                  Factory.ShowBalloonTip("版本已經更新, 系統將自動重開機")
                                                  Me.DialogResult = Windows.Forms.DialogResult.OK
                                              Else
                                                  Me.DialogResult = Windows.Forms.DialogResult.Cancel
                                                  Me.Close()
                                              End If
                                          End If

                                      End Sub))

    End Sub
End Class