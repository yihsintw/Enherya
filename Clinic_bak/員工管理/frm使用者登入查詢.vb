Public Class frm使用者登入查詢

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub frm使用者登入查詢_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub frm使用者登入查詢_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim currentDate = Factory.ServerDateTime
        dteDateEnd.Value = currentDate
        dteDateFrom.Value = currentDate

        btnLoad.PerformClick()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(New Object() {dteDateFrom.Value, dteDateEnd.Value})
        End If
    End Sub
    Public Property logList As List(Of sys_log_login)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim arr() As Object = e.Argument
        Dim dteFrom As Date? = arr(0)
        Dim dteEnd As Date? = arr(1)
        logList = Factory.GetLoginLogs(dteFrom, dteEnd)

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadBackToMain()
                        End Sub)
        Else
            LoadBackToMain()
        End If
    End Sub

    Sub LoadGrid()
        Dim lst As New List(Of sys_log_login)
        Dim inOfficeHour As Integer = 9
        Dim outOfficeHour As Integer = 21
        If chkNonworkTime.Checked Then
            Dim loginBefore9OrAfter21 = logList.Where(Function(p) (p.LoginTime.HasValue AndAlso
                                               (Convert.ToInt32(p.LoginTime.Value.ToString("HH")) < inOfficeHour _
                                               OrElse Convert.ToInt32(p.LoginTime.Value.ToString("HH")) >= outOfficeHour)) OrElse
                                               (p.LogoutTime.HasValue AndAlso
                                               (Convert.ToInt32(p.LogoutTime.Value.ToString("HH")) < inOfficeHour _
                                               OrElse Convert.ToInt32(p.LogoutTime.Value.ToString("HH")) >= outOfficeHour))
                                               ).ToList()

            lst.AddRange(loginBefore9OrAfter21)
        Else
            lst = logList
        End If
        dsLog.Rows.Clear()
        dsLog.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("LoginTime", lst(i).LoginTime)
            dr.SetCellValue("LogoutTime", lst(i).LogoutTime)
            If lst(i).LoginTime.HasValue AndAlso lst(i).LogoutTime.HasValue Then
                Dim totalPeriod = lst(i).LogoutTime.Value.Subtract(lst(i).LoginTime.Value).TotalMinutes

                gr.Cells("period").Value = Math.Round(totalPeriod, 1)
            End If
            dr.SetCellValue("UserId", lst(i).UserID)
            dr.SetCellValue("UserName", lst(i).UserName)
            dr.SetCellValue("AppVersion", lst(i).AppVersion)
            dr.SetCellValue("ComputerName", lst(i).ComputerName)
            dr.SetCellValue("IPAddress", lst(i).IPAdress)
            If lst(i).AppVersion <> SysInfo.ApplicationVersion Then
                gr.Cells("AppVersion").Appearance.ForeColor = Color.Brown
                gr.Cells("AppVersion").Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True
            End If
            gr.Update()
        Next
    End Sub
    Sub LoadBackToMain()
        LoadGrid()
        pb.Hide()
    End Sub



    Private Sub chkNonworkTime_CheckStateChanged(sender As Object, e As EventArgs) Handles chkNonworkTime.CheckStateChanged
        LoadGrid()
    End Sub
End Class