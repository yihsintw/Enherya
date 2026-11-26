Imports BeautyBase
Imports BeautyDAL
Public Class frmHelpdesk

    Private Sub frmHelpdesk_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoad = Nothing
        bwDeleteBlog = Nothing
        If pb IsNot Nothing Then
            If Not pb.IsDisposed Then
                pb.Hide()
                pb.Dispose()
                pb = Nothing
            End If
        End If
    End Sub

    Private Sub frmHelpdesk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub InitLoad()
        Dim svrDate As Date = Factory.ServerDateTime
        dteEnd.Value = svrDate
        dteFrom.Value = svrDate.AddMonths(-1)

        cboStatus.Value = -1
        cboStatus_SelectionChangeCommitted(cboStatus, Nothing)

        btnFind.PerformClick()

        Dim UserName As String = CurrentUser.instance.LoginInfo.emp_name
        Dim UsersForDeletePermission() As String = {"林益新", "鍾榮達"}
        If UsersForDeletePermission.Contains(CurrentUser.instance.LoginInfo.emp_name) Then
            UltraToolbarsManager1.Tools("刪除問題").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("刪除問題").SharedProps.Visible = False
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "刪除問題"
                If grdBlogs.ActiveRow IsNot Nothing Then

                    Dim Id As Integer = CType(grdBlogs.ActiveRow.Tag, BlogEvent).Id
                    If MessageBox.Show(String.Format("確定永久刪除　除問題[{0}]?", Id), "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                        Exit Sub
                    End If
                    If Not bwDeleteBlog.IsBusy Then
                        pb.ShowLoadingBar("刪除問題中...")
                        bwDeleteBlog.RunWorkerAsync(Id)
                    End If
                End If
            Case "新增問題"
                Dim frm As New frmEventDetail(frmEventDetail.enuFormMode.AddNewEvent)
                If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    pb.ShowLoadingBar()
                    bwLoad.RunWorkerAsync(New Object() {cboStatus.Value, dteFrom.Value, dteEnd.Value})
                End If
            Case "檢視問題"
                If grdBlogs.ActiveRow IsNot Nothing Then
                    Dim dc As BlogEvent = grdBlogs.ActiveRow.Tag
                    Dim frm As New frmEventDetail(frmEventDetail.enuFormMode.DisplayEvent)
                    frm.EventHeader = dc
                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then

                    End If
                    If Not bwLoad.IsBusy Then
                        pb.ShowLoadingBar()
                        bwLoad.RunWorkerAsync(New Object() {cboStatus.Value, dteFrom.Value, dteEnd.Value})
                    End If
                End If
            Case "關閉"
                Me.Close()

        End Select
    End Sub

    Private Sub grdBlogs_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdBlogs.DoubleClickRow
        If grdBlogs.ActiveRow IsNot Nothing Then
            Dim frm As New frmEventDetail(frmEventDetail.enuFormMode.DisplayEvent)
            frm.EventHeader = e.Row.Tag
            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then

            End If
            If bwLoad IsNot Nothing Then
                If Not bwLoad.IsBusy Then
                    btnFind.PerformClick()
                End If
            End If
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim arr As Object() = e.Argument
        e.Result = BlogFactory.instance.GetBlogs(arr(0), arr(1), arr(2))

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim lst As List(Of BlogEvent) = e.Result
                                          dsBlogs.Rows.SetCount(lst.Count)
                                          For i As Integer = 0 To lst.Count - 1
                                              Dim gr = grdBlogs.Rows(i)
                                              Dim dr As UltraDataRow = gr.ListObject
                                              gr.Tag = lst(i)
                                              dr.Tag = lst(i)
                                              With lst(i)
                                                  gr.Cells("Id").Value = lst(i).Id
                                                  gr.Cells("Description").Value = .Description
                                                  gr.Cells("CompanyName").Value = .CompanyName
                                                  gr.Cells("CreateName").Value = .CreateName
                                                  gr.Cells("ReplyCount").Value = .ReplyCount
                                                  If .Resolved Then
                                                      gr.Cells("IsResolved").Value = My.Resources.Resolved
                                                      If .ResolvedDate.HasValue Then
                                                          gr.Cells("IsResolved").ToolTipText = .ResolvedDate.Value
                                                      End If
                                                  Else
                                                      gr.Cells("IsResolved").Value = Nothing
                                                  End If
                                                  gr.Cells("EventTypeName").Value = .EventTypeName
                                                  If .Handled Then
                                                      gr.Cells("IsHandled").Value = My.Resources.done
                                                      If .HandledDate.HasValue Then
                                                          gr.Cells("IsHandled").ToolTipText = .HandledDate.Value
                                                      End If
                                                  Else
                                                      gr.Cells("IsHandled").Value = Nothing
                                                  End If
                                                  If .NeedTrace Then
                                                      gr.Cells("NeedTrace").Value = My.Resources.track
                                                      If .NeedTraceDate.HasValue Then
                                                          gr.Cells("NeedTrace").ToolTipText = .NeedTraceDate.Value
                                                      End If
                                                  Else
                                                      gr.Cells("NeedTrace").Value = Nothing
                                                  End If



                                                  gr.Cells("CreateDate").Value = .CreateDate.ToString("yyyy/MM/dd HH:mm:ss")
                                              End With
                                              gr.Update()
                                          Next

                                          pb.Hide()
                                      End Sub))
    End Sub

    Private Sub grdBlogs_Paint(sender As Object, e As PaintEventArgs) Handles grdBlogs.Paint
        If grdBlogs.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("刪除問題").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("刪除問題").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        Dim status As Integer = cboStatus.Value

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(New Object() {status, dteFrom.Value, dteEnd.Value})
        End If
    End Sub

    Private Sub bwDeleteBlog_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDeleteBlog.DoWork
        Dim Id As Integer = e.Argument
        e.Result = BlogFactory.instance.DeleteBlog(Id)
    End Sub

    Private Sub bwDeleteBlog_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDeleteBlog.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              Factory.ShowBalloonTip("刪除成功")
                                              btnFind.PerformClick()
                                          Else
                                              MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                                          End If
                                      End Sub))
    End Sub

    Private Sub cboStatus_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboStatus.SelectionChangeCommitted
        Select Case cboStatus.Value
            Case -1
                pnlDateSearch.Visible = True
            Case Else
                pnlDateSearch.Visible = False
        End Select
    End Sub

    Private Sub frmHelpdesk_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class