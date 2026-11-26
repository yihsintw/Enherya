Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinListView
Imports System.IO

Public Class frmEventDetail
    Enum enuFormMode
        AddNewEvent
        DisplayEvent
    End Enum

    Private _FormMode As enuFormMode
    Public Property FormMode() As enuFormMode
        Get
            Return _FormMode
        End Get
        Set(ByVal value As enuFormMode)
            _FormMode = value
        End Set
    End Property

    Private _ReplyListt As List(Of BlogReply)
    Public Property ReplyList() As List(Of BlogReply)
        Get
            Return _ReplyListt
        End Get
        Set(ByVal value As List(Of BlogReply))
            _ReplyListt = value
        End Set
    End Property

    Sub New(FrmMode As enuFormMode)
        InitializeComponent()
        Me.FormMode = FrmMode
    End Sub

    Private _EventInstance As BlogEvent
    Public Property EventHeader As BlogEvent
        Get
            Return _EventInstance
        End Get
        Set(ByVal value As BlogEvent)
            _EventInstance = value
        End Set
    End Property


    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "新增事件"
                If String.IsNullOrEmpty(txtDescription.Text) Then
                    MessageBox.Show("問題描述必須填寫")
                    txtDescription.Focus()
                    Exit Sub
                ElseIf String.IsNullOrEmpty(txtEmail.Text) Then
                    MessageBox.Show("連線電子郵件必須填寫")
                    txtEmail.Focus()
                    Exit Sub
                End If
                If Not bwAddNewBlog.IsBusy AndAlso Not bwFtpUpload.IsBusy Then
                    Dim dic As New Dictionary(Of String, Object)
                    For Each item In AttachList
                        Dim FileName As String = String.Format("{0}.{1}", item.attach_num, item.ExtName)
                        dic.Add(FileName, item.Data)
                        item.Data = Nothing
                    Next

                    EventHeader.EventTypeName = cboEventType.Text
                    pb.ShowLoadingBar("新增事件中")
                    bwAddNewBlog.RunWorkerAsync()
                    If dic.Count > 0 Then
                        bwFtpUpload.RunWorkerAsync(dic)
                    End If
                End If
        End Select
    End Sub

    Private Sub frmEventDetail_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoadImage = Nothing
        bwAddNewBlog = Nothing
        bwUpdateResolved = Nothing
        bwFtpUpload = Nothing
        bwInitLoad = Nothing
        bwLoadReplies = Nothing

        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub


    Private Sub frmEventDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Select Case FormMode
            Case enuFormMode.AddNewEvent
                UltraToolbarsManager1.Tools("新增事件").SharedProps.Visible = True
                Me.Text = "新增事件"
                EventHeader = New BlogEvent
                EventHeader.CreateName = CurrentUser.instance.LoginInfo.emp_name
                EventHeader.CompanyName = SysInfo.CompanyInfo.store_name
                EventHeader.CompanyId = SysInfo.CompanyInfo.store_id
                EventHeader.CreateDate = Factory.ServerDateTime
                EventHeader.ContactEmail = CurrentUser.instance.LoginInfo.email

                pnlBmpButton.Enabled = True
                txtDescription.ReadOnly = False
                txtDescription.TabStop = True
                pnlReply.Enabled = False
                cboEventType.ReadOnly = False
                txtEmail.ReadOnly = False
                txtEmail.TabStop = True
            Case enuFormMode.DisplayEvent
                UltraToolbarsManager1.Tools("新增事件").SharedProps.Visible = False
                Dim status As String = ""
                status = EventHeader.Status
                Dim strTitle As String = String.Format("事件 [{0}], 建立人員: {1}, 建立時間: {2}, 狀態: {3}", EventHeader.Id.ToString(), EventHeader.CreateName, EventHeader.CreateDate, status)

                Me.Text = strTitle

                pnlBmpButton.Enabled = False
                txtDescription.ReadOnly = True
                txtDescription.TabStop = False

                pnlReply.Enabled = True
                cboEventType.ReadOnly = True

                txtEmail.ReadOnly = True
                txtEmail.TabStop = False
        End Select
        InitLoad()
        BindingData()
    End Sub

    Dim pb As New frmLoadingData
    Sub InitLoad()
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("載入初始值")
            bwInitLoad.RunWorkerAsync()
        End If

    End Sub

    Sub BindingData()
        lblCreateName.DataBindings.Add("Text", EventHeader, "CreateName", True, DataSourceUpdateMode.OnPropertyChanged)
        lblCreateDate.DataBindings.Add("Text", EventHeader, "CreateDate", True, DataSourceUpdateMode.OnPropertyChanged)
        lblStoreName.DataBindings.Add("Text", EventHeader, "CompanyName", True, DataSourceUpdateMode.OnPropertyChanged)
        lblStatus.DataBindings.Add("Text", EventHeader, "Status", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDescription.DataBindings.Add("Text", EventHeader, "Description", True, DataSourceUpdateMode.OnPropertyChanged)
        cboEventType.DataBindings.Add("Value", EventHeader, "EventTypeId", True, DataSourceUpdateMode.OnPropertyChanged)
        txtEmail.DataBindings.Add("Text", EventHeader, "ContactEmail", True, DataSourceUpdateMode.OnPropertyChanged)
        chkIsResolved.DataBindings.Add("Checked", EventHeader, "Resolved", True, DataSourceUpdateMode.OnPropertyChanged)

    End Sub

    Private Sub UltraLabel4_Click(sender As Object, e As EventArgs) Handles UltraLabel4.Click

    End Sub

    Private Sub pnlReply_Paint(sender As Object, e As PaintEventArgs) Handles pnlReply.Paint

    End Sub

    Private Sub btnAddReply_Click(sender As Object, e As EventArgs) Handles btnAddReply.Click
        Dim frmNewReply As New frmNewReply(EventHeader.Id)
        frmNewReply.IsHandled = EventHeader.Handled
        frmNewReply.IsResoveld = EventHeader.Resolved

        If frmNewReply.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim repl = frmNewReply.Repl
            If ReplyList Is Nothing Then
                ReplyList = New List(Of BlogReply)
            End If

            Dim MaxItemNo As Integer = 0
            If ReplyList.Count > 0 Then
                MaxItemNo = ReplyList.Select(Function(p) p.ItemNo).ToList.Max
            End If
            repl.ItemNo = MaxItemNo + 1
            ReplyList.Add(repl)

            Dim rep As New ucReply(ucReply.enuFormMode.Display)
            AddHandler rep.OnDeleteCompleted, AddressOf OnReplyDeleted

            rep.Repl = frmNewReply.Repl
            pnlReplyHolder.Controls.Add(rep)
            rep.Dock = DockStyle.Top
            'rep.BringToFront()

            If repl.Handled Then
                EventHeader.Handled = True
            End If
            If repl.Resolved Then
                EventHeader.Resolved = True
            End If

            If EventHeader.Resolved Then
                EventHeader.Status = "已解決"
            ElseIf EventHeader.NeedTrace Then
                EventHeader.Status = "需後續追蹤"
            ElseIf EventHeader.Handled Then
                EventHeader.Status = "已處理"
            
            End If
            lblStatus.Text = EventHeader.Status
            lblReplyCount.Text = ReplyList.Count
        End If

    End Sub

    Sub OnReplyDeleted(sender As ucReply, repl As BlogReply)
        pnlReplyHolder.Controls.Remove(sender)
        ReplyList.Remove(repl)
    End Sub

    Private Sub pnlReplyHolder_PaintClient(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        e.Result = BlogFactory.instance.GetEventTypes()
        If FormMode = enuFormMode.DisplayEvent Then
            AttachList = BlogFactory.instance.LoadAttachWithoutImage(EventHeader.Id)
        End If
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()

                                             Load_CallBack(e.Result)
                                          End Sub))

        Else
            Load_CallBack(e.Result)
        End If

    End Sub

    Sub Load_CallBack(lst As List(Of EventType))
        pb.Hide()
        cboEventType.DataSource = lst
        cboEventType.DisplayMember = "EventTypeName"
        cboEventType.ValueMember = "EventTypeId"
        cboEventType.Value = "B"

        If AttachList Is Nothing Then
            AttachList = New List(Of Attach)
        End If
        LoadAttachList()

        If Not bwLoadReplies.IsBusy Then
            pb.ShowLoadingBar("載入回覆文章...")
            bwLoadReplies.RunWorkerAsync()
        End If
    End Sub

    Sub LoadAttachList()
        For Each item In AttachList
            Dim itm As New UltraListViewItem
            If item.FileName.Contains("檢貼簿") Then
                itm.Appearance.Image = My.Resources.clipboard
            Else
                itm.Appearance.Image = My.Resources.img
            End If

            itm.Tag = item
            itm.Value = item.FileName
            lvAttach.Items.Add(itm)
        Next
    End Sub

    Private Sub bwAddNewBlog_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwAddNewBlog.DoWork
        e.Result = BlogFactory.instance.InsertNewBlog(EventHeader, AttachList)

    End Sub

    Private Sub bwAddNewBlog_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwAddNewBlog.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              If Not bwAddNewBlog.IsBusy AndAlso Not bwFtpUpload.IsBusy Then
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

    Private Sub bwLoadReplies_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadReplies.DoWork
        ReplyList = BlogFactory.instance.GetReplies(EventHeader.Id)
    End Sub

    Private Sub bwLoadReplies_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadReplies.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()

                                          pb.Hide()

                                          For Each item In ReplyList
                                              Dim uc As New ucReply(ucReply.enuFormMode.Display)
                                              AddHandler uc.OnDeleteCompleted, AddressOf OnReplyDeleted

                                              uc.Repl = item
                                              pnlReplyHolder.Controls.Add(uc)
                                              uc.Dock = DockStyle.Top
                                              uc.BringToFront()

                                          Next

                                          lblReplyCount.Text = ReplyList.Count
                                      End Sub))
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private _attachList As List(Of Attach)
    Public Property AttachList() As List(Of Attach)
        Get
            Return _attachList
        End Get
        Set(ByVal value As List(Of Attach))
            _attachList = value
        End Set
    End Property

    Private Sub btnClip_Click(sender As Object, e As EventArgs) Handles btnClip.Click
        Dim img As Image = Factory.PasteImageFromClipboard()
        If img IsNot Nothing Then
            Dim att As New Attach
            Dim ms As New System.IO.MemoryStream
            img.Save(ms, Imaging.ImageFormat.Bmp)
            att.Data = ms.GetBuffer
            att.ExtName = "bmp"
            att.FileName = "檢貼簿.bmp"
            att.EventId = EventHeader.Id
            att.attach_num = BlogFactory.instance.GetNumGen
            AttachList.Add(att)

            Dim itm As New UltraListViewItem
            itm.Appearance.Image = My.Resources.clipboard
            itm.Tag = img
            itm.Value = att.FileName
            itm.SubItems.Tag = att.attach_num
            lvAttach.Items.Add(itm)
        Else
            MessageBox.Show("剪貼簿內無圖片資訊" & vbCrLf & vbCrLf & "P.S. 請利用鍵盤上的 [PrtScn] 鍵 抓取銀幕畫面", "系統提示", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub btnFile_Click(sender As Object, e As EventArgs) Handles btnFile.Click
        Dim img As Image = Factory.LoadImageFromFile()
        If img IsNot Nothing Then
            Dim att As New Attach
            Dim ms As New System.IO.MemoryStream
            img.Save(ms, Imaging.ImageFormat.Bmp)
            att.Data = ms.GetBuffer
            Dim f As New System.IO.FileInfo(Factory.OFD.FileName)
            att.ExtName = "bmp" 'f.Extension
            att.FileName = f.Name
            att.EventId = EventHeader.Id
            att.attach_num = BlogFactory.instance.GetNumGen
            AttachList.Add(att)

            Dim itm As New UltraListViewItem
            itm.Appearance.Image = My.Resources.img
            itm.Tag = img
            itm.Value = att.FileName
            itm.SubItems.Tag = att.attach_num
            lvAttach.Items.Add(itm)
        End If
    End Sub

    Private Sub lvAttach_ItemDoubleClick(sender As Object, e As ItemDoubleClickEventArgs) Handles lvAttach.ItemDoubleClick
        If TypeOf (e.Item.Tag) Is Image Then
            Dim frm As New frmViewImage
            frm.data = e.Item.Tag
            frm.ShowDialog()
        Else
            Dim att As Attach = e.Item.Tag
            If Not bwLoadImage.IsBusy Then
                pb.ShowLoadingBar("載入圖片中 ...")
                bwLoadImage.RunWorkerAsync(att)
            End If
        End If
        
    End Sub

    Private Sub bwLoadImage_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadImage.DoWork
        Dim Att As Attach = e.Argument
        Dim FileName As String = String.Format("{0}.{1}", Att.attach_num, Att.ExtName)
        Dim s As Stream = BlogFactory.instance.FtpDownload(FileName)
        Dim img As Image = Image.FromStream(s)
        e.Result = img
    End Sub

    Private Sub bwLoadImage_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadImage.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          If e.Error Is Nothing Then
                                              Dim img As Image = e.Result
                                              If img IsNot Nothing Then
                                                  Dim frm As New frmViewImage
                                                  frm.data = img
                                                  frm.ShowDialog()
                                              End If
                                          Else
                                              MessageBox.Show(e.Error.Message, "系統錯誤", MessageBoxButtons.OK)
                                          End If



                                      End Sub))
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
                                              If Not bwAddNewBlog.IsBusy AndAlso Not bwFtpUpload.IsBusy Then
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
        e.Result = BlogFactory.instance.SendNewBlog(EventHeader, AttachList)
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
                Select Case FormMode
                    Case enuFormMode.AddNewEvent
                        For Each item In lvAttach.SelectedItems
                            Dim attach_num = item.SubItems.Tag
                            Dim qry = AttachList.Where(Function(p) p.attach_num = attach_num).FirstOrDefault
                            If qry IsNot Nothing Then
                                AttachList.Remove(qry)
                            End If

                            lvAttach.Items.Remove(item)
                        Next
                End Select
                
            End If
        End If
    End Sub

    Private Sub chkIsResolved_CheckedChanged(sender As Object, e As EventArgs) Handles chkIsResolved.CheckedChanged

    End Sub

    Private Sub chkIsResolved_CheckedValueChanged(sender As Object, e As EventArgs) Handles chkIsResolved.CheckedValueChanged
        If Not bwUpdateResolved.IsBusy Then
            pb.ShowLoadingBar("標示中 ..")
            bwUpdateResolved.RunWorkerAsync()
        End If
        
    End Sub

    Private Sub bwUpdateResolved_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateResolved.DoWork
        e.Result = BlogFactory.instance.UpdateBlogResolvedStatus(EventHeader.Id, EventHeader.Resolved)
    End Sub

    Private Sub bwUpdateResolved_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateResolved.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Try
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                Select Case EventHeader.Resolved
                                    Case True
                                        Factory.ShowBalloonTip("標示為已解決")
                                    Case False
                                        Factory.ShowBalloonTip("標示為未解決")
                                End Select

                            Else
                                MessageBox.Show(rs.message, "變更錯誤")
                            End If
                        Catch ex As Exception

                        End Try
                    End Sub)
    End Sub

    Private Sub frmEventDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class