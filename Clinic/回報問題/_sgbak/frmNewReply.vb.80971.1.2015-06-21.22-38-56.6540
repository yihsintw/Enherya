Imports Infragistics.Win.UltraWinListView

Public Class frmNewReply
    Dim pb As New frmLoadingData
    Private _ReplyObj As BlogReply
    Private _BlogEventId As Integer
    Public Property BlogEventId() As Integer
        Get
            Return _BlogEventId
        End Get
        Set(ByVal value As Integer)
            _BlogEventId = value
        End Set
    End Property
    Private _IsResolved As Boolean?
    Public Property IsResoveld() As Boolean?
        Get
            Return _IsResolved
        End Get
        Set(ByVal value As Boolean?)
            _IsResolved = value
        End Set
    End Property
    Private _IsHandled As Boolean?
    Public Property IsHandled() As Boolean?
        Get
            Return _IsHandled
        End Get
        Set(ByVal value As Boolean?)
            _IsHandled = value
        End Set
    End Property

    Private _AttachList As List(Of ReplyAttach)
    Public Property AttachList() As List(Of ReplyAttach)
        Get
            Return _AttachList
        End Get
        Set(ByVal value As List(Of ReplyAttach))
            _AttachList = value
        End Set
    End Property

    Sub New(event_id As Integer)
        InitializeComponent()

        BlogEventId = event_id
    End Sub

    Public Property Repl() As BlogReply
        Get
            Return _ReplyObj
        End Get
        Set(ByVal value As BlogReply)
            _ReplyObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "回覆"
                If String.IsNullOrEmpty(txtReply.Text) Then
                    MessageBox.Show("回覆內容必須填寫", "系統提示", MessageBoxButtons.OK)
                    txtReply.Focus()
                    Exit Sub
                ElseIf String.IsNullOrEmpty(txtEmail.Text) Then
                    MessageBox.Show("電子郵件必須填寫", "系統提示", MessageBoxButtons.OK)
                    txtEmail.Focus()
                    Exit Sub
                End If

                If Not bwAddNew.IsBusy AndAlso Not bwFtpUpload.IsBusy Then
                    Dim dic As New Dictionary(Of String, Object)
                    For Each item In AttachList
                        Dim FileName As String = String.Format("{0}.{1}", item.attach_num, item.ExtName)
                        dic.Add(FileName, item.Data)
                        item.Data = Nothing
                    Next

                    pb.ShowLoadingBar("新增回覆中")
                    bwAddNew.RunWorkerAsync()
                    If dic.Count > 0 Then
                        bwFtpUpload.RunWorkerAsync(dic)
                    End If
                End If
            Case "取消"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub



    Private Sub bwAddNew_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwAddNew.DoWork

        Dim rs = BlogFactory.instance.AddNewReply(Repl, AttachList)
       
        e.Result = rs
    End Sub

    Private Sub frmNewReply_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub

    Private Sub frmNewReply_Load(sender As Object, e As EventArgs) Handles Me.Load
        Repl = New BlogReply
        Repl.Replier = CurrentUser.instance.LoginInfo.emp_name
        Repl.ReplyDate = Factory.ServerDateTime
        Repl.BlogEventId = BlogEventId
        'Repl.Handled = IsHandled
        'Repl.Resolved = IsResoveld
        Repl.ContactEmail = CurrentUser.instance.LoginInfo.email

        txtReply.DataBindings.Add("Text", Repl, "Reply", True, DataSourceUpdateMode.OnPropertyChanged)
        chkHandled.DataBindings.Add("Checked", Repl, "Handled", True, DataSourceUpdateMode.OnPropertyChanged)
        chkResolved.DataBindings.Add("Checked", Repl, "Resolved", True, DataSourceUpdateMode.OnPropertyChanged)
        chkTrace.DataBindings.Add("Checked", Repl, "NeedTrace", True, DataSourceUpdateMode.OnPropertyChanged)

        txtEmail.DataBindings.Add("Text", Repl, "ContactEmail", True, DataSourceUpdateMode.OnPropertyChanged)
        lblReplier.DataBindings.Add("Text", Repl, "Replier", True, DataSourceUpdateMode.OnPropertyChanged)

        If CurrentUser.instance.LoginInfo.emp_id = "liny" Then
            chkHandled.Visible = True
            chkResolved.Visible = True
        Else
            chkHandled.Visible = False
            chkResolved.Visible = True
        End If

        If IsResoveld Then
            chkHandled.Visible = False
            chkResolved.Visible = False
        End If

        If AttachList Is Nothing Then
            AttachList = New List(Of ReplyAttach)
        End If
    End Sub

    Private Sub bwAddNew_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwAddNew.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()

                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              If Not bwAddNew.IsBusy AndAlso Not bwFtpUpload.IsBusy Then
                                                  pb.Hide()
                                                  AddNewBlog_CallBack()
                                              Else
                                                  pb.ShowLoadingBar("稍等一下, 還在上傳圖檔中 ...")
                                              End If
                                          Else
                                              pb.Hide()
                                              MessageBox.Show(rs.message, "新增失敗", MessageBoxButtons.OK)
                                          End If
                                      End Sub))
    End Sub

    Private Sub btnClip_Click(sender As Object, e As EventArgs) Handles btnClip.Click
        Dim img As Image = Factory.PasteImageFromClipboard()
        If img IsNot Nothing Then
            Dim ra As New ReplyAttach
            Dim ms As New System.IO.MemoryStream
            img.Save(ms, Imaging.ImageFormat.Bmp)
            ra.Data = ms.GetBuffer
            ra.ExtName = "bmp"
            ra.FileName = "檢貼簿.bmp"
            ra.ReplyId = Repl.Id
            ra.attach_num = BlogFactory.instance.GetNumGen()
            AttachList.Add(ra)

            Dim itm As New UltraListViewItem
            itm.Appearance.Image = My.Resources.clipboard
            itm.Tag = img
            itm.Value = ra.FileName
            itm.SubItems.Tag = ra.attach_num

            lvAttach.Items.Add(itm)
        Else
            MessageBox.Show("剪貼簿內無圖片資訊" & vbCrLf & vbCrLf & "P.S. 請利用鍵盤上的 [PrtScn] 鍵 抓取銀幕畫面", "系統提示", MessageBoxButtons.OK)
        End If
    End Sub

    

    Private Sub btnFile_Click(sender As Object, e As EventArgs) Handles btnFile.Click
        Dim img As Image = Factory.LoadImageFromFile()
        If img IsNot Nothing Then
            Dim ra As New ReplyAttach
            Dim ms As New System.IO.MemoryStream
            img.Save(ms, Imaging.ImageFormat.Bmp)
            ra.Data = ms.GetBuffer
            Dim f As New System.IO.FileInfo(Factory.OFD.FileName)
            ra.ExtName = "bmp" 'f.Extension
            ra.FileName = f.Name
            ra.ReplyId = Repl.Id
            ra.attach_num = BlogFactory.instance.GetNumGen
            AttachList.Add(ra)

            Dim itm As New UltraListViewItem
            itm.Appearance.Image = My.Resources.img
            itm.Tag = img
            itm.Value = ra.FileName
            itm.SubItems.Tag = ra.attach_num

            lvAttach.Items.Add(itm)
        End If
    End Sub

    

    Private Sub lvAttach_ItemDoubleClick(sender As Object, e As ItemDoubleClickEventArgs) Handles lvAttach.ItemDoubleClick
        If e.Item.Tag IsNot Nothing Then
            Dim img As Image = e.Item.Tag
            Dim frm As New frmViewImage
            frm.data = img
            frm.ShowDialog()
        End If
    End Sub

    Private Sub bwFtpUpload_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwFtpUpload.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim rs As New ReturnStatus
        Try
            For Each item In dic
                Dim FileName As String = item.Key
                Dim Data = item.Value
                BlogFactory.instance.FtpUpload(FileName, Data)
            Next
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwFtpUpload_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwFtpUpload.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              If Not bwAddNew.IsBusy AndAlso Not bwFtpUpload.IsBusy Then
                                                  pb.Hide()
                                                  AddNewBlog_CallBack()
                                              Else
                                                  pb.ShowLoadingBar("稍等一下, 還在上傳資料中...")
                                              End If
                                          Else
                                              pb.Hide()
                                              MessageBox.Show(rs.message, "新增失敗", MessageBoxButtons.OK)
                                          End If
                                      End Sub))
    End Sub

    Sub AddNewBlog_CallBack()
        If Not bwSendEmail.IsBusy Then
            bwSendEmail.RunWorkerAsync()
        End If
        Factory.ShowBalloonTip("新增成功")
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub bwSendEmail_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSendEmail.DoWork
        e.Result = BlogFactory.instance.SendNewReply(Repl, AttachList)
    End Sub

    Private Sub bwSendEmail_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwSendEmail.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()
                                              Factory.ShowBalloonTip("郵件已送出")
                                          End Sub))
        Else
            Factory.ShowBalloonTip("郵件已送出")
        End If
    End Sub

    Private Sub lvAttach_KeyDown(sender As Object, e As KeyEventArgs) Handles lvAttach.KeyDown
        If e.KeyCode = Keys.Delete Then
            If lvAttach.SelectedItems.Count > 0 Then
                For Each item In lvAttach.SelectedItems
                    Dim attach_num = item.SubItems.Tag
                    Dim qry = AttachList.Where(Function(p) p.attach_num = attach_num).FirstOrDefault
                    If qry IsNot Nothing Then
                        AttachList.Remove(qry)
                    End If

                    lvAttach.Items.Remove(item)
                Next
            End If
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
End Class