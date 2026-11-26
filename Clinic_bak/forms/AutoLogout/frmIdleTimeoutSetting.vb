Imports System.ComponentModel

Public Class frmIdleTimeoutSetting
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "儲存變更"
                Dim intVal As Integer
                If Not Integer.TryParse(txtInterval.Text, intVal) Then
                    MessageBox.Show("僅可設定整數", "提醒", MessageBoxButtons.OK)
                    Exit Sub
                End If
                Factory.IdleTimeoutInterval = intVal * 60
                Factory.IdleTimeoutEnabled = cboStatus.Value
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar()
                    bwUpdate.RunWorkerAsync()
                End If
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frmIdleTimeoutSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()

    End Sub

    Sub InitialLoad()
        cboStatus.Value = Factory.IdleTimeoutEnabled
        txtInterval.Text = BeautyBase.Factory.IdleTimeoutInterval / 60

        If Not bwInitialLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitialLoad.RunWorkerAsync()
        End If
    End Sub

    Public Property TimeoutInterval As Integer
    Public Property TimeoutEnabled As Boolean


    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Factory.SetIdleTimeout(Factory.IdleTimeoutInterval)
        Factory.SetIdleTimeoutEnabled(Factory.IdleTimeoutEnabled)
        Dim rs = Factory.UpdateAutoLogoutException(ExecList)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           If rs.IsSuccess Then
                               MessageBox.Show("提示:系統必須登出再登入變更設定才能生效", "系統提示", MessageBoxButtons.OK)
                               Me.Close()
                           Else
                               MessageBox.Show(rs.message, "儲存變更失敗", MessageBoxButtons.OK)
                           End If
                       End Sub)
    End Sub

    Private Sub frmIdleTimeoutSetting_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Public Property ExecList As List(Of sys_AutoLogoutException)
    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles grdList.Paint
        Dim currentComp = Trim(My.Computer.Name & "").ToUpper()
        If ExecList Is Nothing Then
            ExecList = New List(Of sys_AutoLogoutException)
        End If
        If ExecList.Where(Function(p) Trim(p.CompName & "").ToUpper() = currentComp).Any Then
            btnAddCurrentComp.Enabled = False
        Else
            btnAddCurrentComp.Enabled = True
        End If
        If grdList.Selected.Rows.Count > 0 Then
            btnRemoveComp.Enabled = True
        Else
            btnRemoveComp.Enabled = False
        End If
    End Sub

    Private Sub bwInitialLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitialLoad.DoWork
        ExecList = Factory.GetAutoLogoutExceptionList()
    End Sub

    Private Sub bwInitialLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitialLoad.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           LoadGrid()
                       End Sub)
    End Sub

    Sub LoadGrid()
        Dim lst = ExecList.OrderBy(Function(p) p.CompName)
        dsList.Rows.Clear()
        dsList.Rows.SetCount(lst.Count)

        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As sys_AutoLogoutException = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("CompName", dc.CompName)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate.ToString("yyyy年MM月dd日"))
            gr.Update()

        Next
    End Sub

    Private Sub btnAddCurrentComp_Click(sender As Object, e As EventArgs) Handles btnAddCurrentComp.Click
        Dim currentComp = Trim(My.Computer.Name & "").ToUpper()
        Dim svrDate = Factory.ServerDateTime
        Dim currentUser = BeautyBase.CurrentUser.instance.LoginInfo.emp_name
        Dim obj As New sys_AutoLogoutException With {
            .CompName = currentComp,
            .CreateUser = currentUser,
            .CreateDate = svrDate}
        ExecList.Add(obj)

        LoadGrid()
        'Dim newGr = grdList.Rows.Band.AddNew()
        'Dim newDr = newGr.ListObject
        'newDr.SetCellValue("CompName", obj.CompName)
        'newDr.SetCellValue("CreateUser", obj.CreateUser)
        'newDr.SetCellValue("CreateDate", obj.CreateDate)
        'newDr.Tag = obj
        'newGr.Tag = obj
        'newGr.Update()
    End Sub

    Private Sub btnRemoveComp_Click(sender As Object, e As EventArgs) Handles btnRemoveComp.Click
        If grdList.Selected.Rows.Count > 0 Then
            grdList.Selected.Rows(0).Delete(False)
        End If
    End Sub

    Private Sub grdList_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdList.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim dc As sys_AutoLogoutException = e.Rows(0).Tag
            Dim compName = dc.CompName
            If MessageBox.Show(String.Format("確定移除電腦名稱[{0}]?", compName), "警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If

            ExecList.Remove(dc)
        End If

    End Sub

    Private Sub btnAddOtherComp_Click(sender As Object, e As EventArgs) Handles btnAddOtherComp.Click
        Dim frm As New frmAddCompName
        frm.ExecList = ExecList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            LoadGrid()
        End If
    End Sub
End Class