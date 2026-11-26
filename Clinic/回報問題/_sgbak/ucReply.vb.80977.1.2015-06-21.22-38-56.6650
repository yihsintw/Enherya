Imports Infragistics.Win.UltraWinListView
Imports System.IO

Public Class ucReply
    Enum enuFormMode
        AddNew
        Display
    End Enum
    Private _Reply As BlogReply
    Public Property Repl() As BlogReply
        Get
            Return _Reply
        End Get
        Set(ByVal value As BlogReply)
            _Reply = value
        End Set
    End Property
    Private _ItemNo As String
    Public Property ItemNo() As String
        Get
            Return _ItemNo
        End Get
        Set(ByVal value As String)
            _ItemNo = value
        End Set
    End Property

    Public FormMode As enuFormMode = enuFormMode.Display

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FormMode = enuFormMode.Display
    End Sub
    Sub New(fm As enuFormMode)
        InitializeComponent()
        FormMode = fm
    End Sub


    Private Sub ucReply_Load(sender As Object, e As EventArgs) Handles Me.Load
        Select Case FormMode
            Case enuFormMode.AddNew
                Repl = New BlogReply
                Repl.Replier = CurrentUser.instance.LoginInfo.emp_name
                Repl.ReplyDate = Factory.ServerDateTime
            Case enuFormMode.Display
        End Select

        Dim PermUsers() As String = {"林益新", "鍾榮達"}
        If PermUsers.Contains(CurrentUser.instance.LoginInfo.emp_name) Then
            btnRemove.Visible = True
        Else
            btnRemove.Visible = False
        End If

        LoadData()
    End Sub

    Sub LoadData()

        lblTitle.Text = String.Format("回覆內容 (回覆人員: {0} - 回覆時間: {1})", Repl.Replier, Repl.ReplyDate)
        txtReply.DataBindings.Add("Text", Repl, "Reply", True, DataSourceUpdateMode.OnPropertyChanged)
        lblNo.DataBindings.Add("Text", Repl, "ItemNo", True, DataSourceUpdateMode.OnPropertyChanged)

        If Repl.Resolved Then
            lblStatus.Text = "已解決"
        ElseIf Repl.Handled Then
            lblStatus.Text = "已處理"
        ElseIf Repl.NeedTrace Then
            lblStatus.Text = "後續追蹤"
        Else
            lblStatus.Text = ""
        End If

        Dim attList = BlogFactory.instance.LoadReplyAttachWithoutImage(Repl.Id)
        For Each item In attList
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

    Dim pb As New frmLoadingData
    Private Sub lvAttach_ItemDoubleClick(sender As Object, e As ItemDoubleClickEventArgs) Handles lvAttach.ItemDoubleClick
        Dim att As ReplyAttach = e.Item.Tag
        If Not bwLoadImage.IsBusy Then
            pb.ShowLoadingBar("載入圖片中 ...")
            bwLoadImage.RunWorkerAsync(att)
        End If
    End Sub

    Private Sub bwLoadImage_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadImage.DoWork
        Dim Att As ReplyAttach = e.Argument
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
                                              MessageBox.Show(e.Error.Message, "讀檔錯誤", MessageBoxButtons.OK)
                                          End If


                                      End Sub))
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If MessageBox.Show("確定移除此回覆訊息", "移除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        If Not bwDeleteReply.IsBusy Then
            pb.ShowLoadingBar("刪除回覆中...")
            bwDeleteReply.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwDeleteReply_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDeleteReply.DoWork
        e.Result = BlogFactory.instance.DeleteReply(Repl.Id)
    End Sub

    Public Event OnDeleteCompleted(sender As Object, repl As BlogReply)
    Private Sub bwDeleteReply_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDeleteReply.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              Factory.ShowBalloonTip("移除成功")
                                              RaiseEvent OnDeleteCompleted(Me, Repl)
                                          Else
                                              MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                                          End If
                                      End Sub))
    End Sub
End Class
