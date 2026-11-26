Imports System.IO
Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win.UltraMessageBox
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.Misc
Imports System.Text
Imports BeautyDAL
Imports UNC
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinToolTip
Imports Infragistics.Win


Public Class ucUnindexedBrowser
    Implements IDisposable

    Dim UncInst As UNC.UNCAccess

    Private _ParentForm As Form

    'Private _uidxPathExist As Boolean = False
    'Public Property uidxPathExist() As Boolean
    '    Get
    '        Return _uidxPathExist
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _uidxPathExist = value
    '    End Set
    'End Property
    'Private _idxPathExist As Boolean = False
    'Public Property idxPathExist() As Boolean
    '    Get
    '        Return _idxPathExist
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _idxPathExist = value
    '    End Set
    'End Property
    Public Property ParentControl() As Form
        Get
            Return _ParentForm
        End Get
        Set(ByVal value As Form)
            _ParentForm = value
        End Set
    End Property
    
    Public pb As BeautyBase.LoadingData = New BeautyBase.LoadingData
    'Implements pb
    Private Sub btnFindUnindex_Click(sender As Object, e As EventArgs) Handles btnFindUnindex.Click
        If My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex) Then
            If Not bwSearchUnindexFiles.IsBusy Then
                Try
                    Dim msg As String = ""
                    msg = "搜尋的時間依照所在路徑及檔案數是差異而定" & vbCrLf & "可能會花些等待時間" & vbCrLf & "確定重新搜尋未索引檔案?"
                    If MessageBox.Show(msg, "系統提示", MessageBoxButtons.YesNo) = DialogResult.No Then
                        Exit Sub
                    End If
                    If Not bwSearchUnindexFiles.IsBusy Then
                        pb.ShowLoadingBar("重新搜尋未索引檔案...")
                        bwSearchUnindexFiles.RunWorkerAsync()
                    End If

                Catch ex As Exception

                End Try

            End If
        Else
            MessageBox.Show("未索引檔案路徑不存在或無法由本機登入", "檔案路徑不存在", MessageBoxButtons.OK)
        End If
    End Sub

    Function ConvertUnindexDbToViewImgToc(sender As img_unindex_db) As v_img_toc
        Dim retVal As New v_img_toc
        With retVal
            .file_name = sender.file_name
            Dim dirName As String = sender.directory_path
            .directory_path = dirName
            .file_size = sender.file_size
            .create_date = sender.create_date
            .file_type = sender.file_type
            .photo_time = sender.date_created
        End With
        Return retVal
    End Function

    Public Event OnSearchFileProgress(cnt As Integer)
    Sub SearchFileProgressCompleted(cnt As Integer) Handles Me.OnSearchFileProgress
        BeginInvoke(Sub()
                        pb.ShowLoadingBar(String.Format("重新搜尋未索引檔案...{0}", cnt))

                        If Not bwSearchUnindexFiles.IsBusy Then
                            pb.Hide()
                        End If
                    End Sub)
    End Sub

    Dim TotalSearchFiles As List(Of FileInfo)

    Sub ProcessFileSystemInfosByDir(dirPath As String)
        Try
            Dim dir = My.Computer.FileSystem.GetDirectoryInfo(dirPath)
            Dim exts() As String = {".bmp", ".png", ".jpg", ".gif"}
            Dim flst = dir.GetFiles.ToList().Where(Function(p) exts.Contains(p.Extension.ToLower())).ToList()
            TotalSearchFiles.AddRange(flst)
            RaiseEvent OnSearchFileProgress(TotalSearchFiles.Count)
            For Each dirInfo In dir.GetDirectories.Select(Function(p) p.FullName).ToList()
                ProcessFileSystemInfosByDir(dirInfo)
            Next
        Catch ex As Exception
            'Silence
            Dim msg As String = ex.Message
        End Try
    End Sub

    Private Sub bwLoadUnindex_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSearchUnindexFiles.DoWork
        Dim rs As New ReturnStatus
        Try
            AddHandler ImageController.instance.SearchFileProgress, Sub(search_count As Integer)
                                                                        If Me.InvokeRequired Then
                                                                            BeginInvoke(Sub()
                                                                                            'pb.ShowLoadingBar(String.Format("重新搜尋未索引檔案...{0}", search_count))

                                                                                            If Not bwSearchUnindexFiles.IsBusy Then
                                                                                                pb.Hide()
                                                                                            End If
                                                                                        End Sub)
                                                                        Else
                                                                            'pb.ShowLoadingBar(String.Format("重新搜尋未索引檔案...{0}", search_count))

                                                                            If Not bwSearchUnindexFiles.IsBusy Then
                                                                                pb.Hide()
                                                                            End If

                                                                        End If

                                                                    End Sub
            If TotalSearchFiles Is Nothing Then
                TotalSearchFiles = New List(Of FileInfo)
            End If
            TotalSearchFiles.Clear()
            Dim DirPath = ImageFactory.instance.UnindexedPath
            ProcessFileSystemInfosByDir(DirPath)
            Dim lst = TotalSearchFiles

            'ImageController.instance.SearchUnindexFiles()
            'Dim exts() As String = {".bmp", ".png", ".jpg", ".gif"}

            Dim create_user As String = CurrentUser.instance.LoginInfo.emp_name
            Dim create_date = Factory.ServerDateTime
            AllUnindexFiles = TotalSearchFiles

            If unindex_db Is Nothing Then
                unindex_db = New List(Of img_unindex_db)
            End If
            unindex_db.Clear()
            Dim completed_count As Integer = 0
            For Each item In AllUnindexFiles
                Try
                    Dim newFile As New img_unindex_db
                    unindex_db.Add(newFile)
                    With newFile
                        .pkey = Guid.NewGuid
                        .directory_path = item.DirectoryName
                        .file_name = item.Name
                        .create_date = item.CreationTime
                        .file_type = item.Extension.Replace(".", "").ToLower()
                        .file_size = Math.Round(item.Length / 1024, 0)
                        .create_user = create_user
                        Dim fs As New FileStream(item.FullName, FileMode.Open, FileAccess.Read)
                        Using img As Image = Image.FromStream(fs)
                            Dim dateTaken = ImageController.GetImageDateTaken(img)
                            If dateTaken.HasValue Then
                                .date_taken = dateTaken.Value
                                .date_created = dateTaken.Value
                            End If
                            img.Dispose()
                        End Using
                        fs.Close()
                    End With
                    completed_count += 1
                    RaiseEvent eventDisplayMessage(String.Format("重新搜尋未索引檔案...{0}", completed_count))
                Catch ex As Exception

                End Try
            Next
            rs = ImageController.UpdateUnindexDB(unindex_db)

            If v_file_list Is Nothing Then
                v_file_list = New List(Of v_img_toc)
            End If
            v_file_list.Clear()
            For Each f In unindex_db
                Dim newToc As v_img_toc = ConvertUnindexDbToViewImgToc(f)
                newToc.Tag = f
                v_file_list.Add(newToc)
            Next

            If rs.IsSuccess Then
                rs.tag = AllUnindexFiles
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Public Event eventDisplayMessage(msg As String)

    Sub OnDisplayMessage(msg As String) Handles Me.eventDisplayMessage
        BeginInvoke(Sub()
                        pb.ShowLoadingBar(msg)
                    End Sub)
    End Sub

    Private Sub bwLoadUnindex_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwSearchUnindexFiles.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        If e.Error Is Nothing Then
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                lblTotalUnindexCount.Text = v_file_list.Count
                                Factory.ShowBalloonTip(String.Format("未索引檔搜尋結果:共 {0} 筆", v_file_list.Count))
                                'btnSearch_Click(btnSearch, Nothing)
                            Else
                                MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                            End If
                        Else
                            MessageBox.Show(e.Error.Message, "系統警告", MessageBoxButtons.OK)
                        End If

                    End Sub)


    End Sub

    Dim AllUnindexFiles As List(Of FileInfo)

    Private Sub lvFileList_MouseLeaveElement(sender As Object, e As UIElementEventArgs) Handles lvFileList.MouseLeaveElement
        If e.Element.GetType() Is GetType(UltraListViewIconicImageAreaUIElement) Then
            'If UltraToolTipManager1.IsToolTipVisible(lvFileList) Then
            '    UltraToolTipManager1.HideToolTip()
            '    UltraToolTipManager1.SetUltraToolTip(lvFileList, Nothing)
            'End If
            ToolTip1.SetToolTip(lvFileList, Nothing)
        End If
    End Sub

    Private Sub lvFileList_ViewChanged(sender As Object, e As EventArgs) Handles lvFileList.ViewChanged
        Select Case lvFileList.View
            Case UltraListViewStyle.Details
                lvFileList.ViewSettingsDetails.ImageList = Me.ImageList1
                lvFileList.ViewSettingsDetails.ImageSize = New Size(16, 16)
                lvFileList.ItemSettings.DefaultImage = ImageList1.Images("user-1.png")
                'ImageList1.Images()
            Case UltraListViewStyle.List
            Case UltraListViewStyle.Icons

            Case UltraListViewStyle.Tiles


            Case UltraListViewStyle.Thumbnails

        End Select
    End Sub

    Private Sub btnImage_Click(sender As Object, e As EventArgs) Handles btnThumbNail.Click
        lvFileList.ViewSettingsIcons.ImageSize = New Drawing.Size(320, 240)
        lvFileList.View = UltraListViewStyle.Icons
        lvFileList.Refresh()
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnDetail.Click
        lvFileList.View = UltraListViewStyle.Details
    End Sub

    Private Sub btnIcon_Click(sender As Object, e As EventArgs) Handles btnIcon.Click
        lvFileList.ViewSettingsIcons.ImageSize = New Drawing.Size(160, 120)
        lvFileList.View = UltraListViewStyle.Icons
        lvFileList.Refresh()
    End Sub

    Private Sub lvFileList_ItemSelectionChanging(sender As Object, e As ItemSelectionChangingEventArgs) Handles lvFileList.ItemSelectionChanging
        If e.SelectedItems.Count > 0 Then
            If e.SelectedItems(0).Disposed Then
                Exit Sub
            End If
            Dim f As FileInfo = e.SelectedItems(0).Tag
            lblSelectedFileName.Text = f.Name
            pbxSelected.Image = e.SelectedItems(0).Appearance.Image
            btnIndex.Enabled = False
            pbxSelected.Tag = e.SelectedItems(0)
            'chkSelected.Checked = (e.SelectedItems(0).CheckState = CheckState.Checked)

            If e.SelectedItems(0).SubItems(0).Tag Is Nothing Then
                Dim toc As New img_toc
                toc.source_file_name = f.Name
                toc.source_directory_path = e.SelectedItems(0).SubItems("DirName").Text
                toc.file_size = Math.Round(f.Length / 1024, 0)
                toc.file_type = (f.Extension & "").ToLower()
                toc.create_date = e.SelectedItems(0).SubItems("CreateTime").Text
                If CurrentUser.instance.LoginInfo IsNot Nothing Then
                    toc.create_name = CurrentUser.instance.LoginInfo.emp_name
                Else
                    toc.create_name = "Admin"
                End If
                toc.photo_time = f.CreationTime
                e.SelectedItems(0).SubItems(0).Tag = toc
                AddHandler toc.PropertyChanged, AddressOf OnPropertyChanged
            End If
            LoadProperties()

        End If
    End Sub

    Sub OnPropertyChanged(sender As Object, e As System.ComponentModel.PropertyChangedEventArgs)
        Select Case e.PropertyName

        End Select
        'chkSelected.Checked = True
    End Sub

    Sub LoadProperties()
        Dim toc As img_toc = CType(pbxSelected.Tag, UltraListViewItem).SubItems(0).Tag
        If toc Is Nothing Then
            toc = New img_toc
            CType(pbxSelected.Tag, UltraListViewItem).SubItems(0).Tag = toc
        End If
    End Sub

    Function GetControls(c As Control) As List(Of Control)
        Dim retVal As New List(Of Control)
        Select Case c.GetType()
            Case GetType(Panel)
                retVal.AddRange(GetChildControls(c.Controls))
            Case Else
                retVal.Add(c)
        End Select
        Return retVal
    End Function

    Function GetChildControls(lst As ControlCollection) As List(Of Control)
        Dim retVal As New List(Of Control)
        For Each c In lst
            Select Case c.GetType()
                Case GetType(Panel)
                    retVal.AddRange(GetChildControls(CType(c, Panel).Controls))
                Case Else
                    retVal.Add(c)
            End Select
        Next
        Return retVal
    End Function

    Private Sub pbxSelected_DoubleClick(sender As Object, e As EventArgs) Handles pbxSelected.DoubleClick
        Dim f As FileInfo = CType(pbxSelected.Tag, UltraListViewItem).Tag
        Dim frm As New frmImageViewer(f)
        frm.Show(Me)
    End Sub

    Private Sub ucUnindexPhotos_Load(sender As Object, e As EventArgs) Handles Me.Load
        UncInst = New UNCAccess

        ParentControl.Text = String.Format("圖片管理系統 - [{0}]", "未索引圖檔瀏覽")
        'btnFindUnindex.PerformClick()
        InitLoad()
    End Sub

    Sub InitLoad()
        cboSortColumn.Value = "TakenTime"
        cboSortType.Value = "asc"

        Dim svrDate = Factory.ServerDateTime

        dtpTakenFrom.Value = svrDate.AddDays(-1)
        dtpTakenEnd.Value = svrDate
        dtpDateFrom.Value = Nothing
        dtpDateEnd.Value = Nothing

        
        pnlCreateDate.Enabled = False

        If Not bwLoadUnindexDB.IsBusy Then
            pb.ShowLoadingBar("載入未索引資料庫")
            bwLoadUnindexDB.RunWorkerAsync()
        End If

    End Sub

    Private Sub pbxSelected_MouseHover(sender As Object, e As EventArgs) Handles pbxSelected.MouseHover
        pbxSelected.Cursor = Cursors.Hand
    End Sub

    Private Sub pbxSelected_MouseLeave(sender As Object, e As EventArgs) Handles pbxSelected.MouseLeave
        pbxSelected.Cursor = Cursors.Default
    End Sub

    Private Sub lvFileList_DoubleClick(sender As Object, e As EventArgs) Handles lvFileList.DoubleClick
        If lvFileList.SelectedItems.Count > 0 Then
            Dim f As FileInfo = lvFileList.SelectedItems(0).Tag
            Dim frm As New frmImageViewer(f)
            frm.Show(Me)
        End If
    End Sub

    Function ShowMessage() As DialogResult

    End Function

    Private Sub lvFileList_KeyDown(sender As Object, e As KeyEventArgs) Handles lvFileList.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If lvFileList.SelectedItems.Count > 0 Then
                    Dim f As FileInfo = lvFileList.SelectedItems(0).Tag
                    Dim frm As New frmImageViewer(f)
                    frm.Show()
                End If
            Case Keys.Delete
                If lvFileList.SelectedItems.Count > 0 Then
                    刪除圖檔ToolStripMenuItem_Click(Nothing, Nothing)
                    'Dim msg As String = ""

                    'If lvFileList.SelectedItems.Count > 1 Then
                    '    msg = String.Format("確定刪除 {0} 個圖檔?" & vbCrLf & vbCrLf & "警告:檔案將永久被刪除", lvFileList.SelectedItems.Count)
                    'Else
                    '    Dim f As FileInfo
                    '    f = lvFileList.SelectedItems(0).Tag
                    '    msg = String.Format("確定刪除此圖檔 [{0}]?", f.Name)
                    'End If
                    'Dim caption As String = "警告: 此圖檔將永久被移除"

                    'Dim mbxInfo As New UltraMessageBoxInfo(MessageBoxStyle.Default, Me, msg, caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, Infragistics.Win.DefaultableBoolean.Default)
                    'If UltraMessageBoxManager1.ShowMessageBox(mbxInfo) = DialogResult.Cancel Then
                    '    Exit Sub
                    'End If

                    'If Not bwDeleteFile.IsBusy Then
                    '    pb.ShowLoadingBar("刪檔案中...")
                    '    bwDeleteFile.RunWorkerAsync(lvFileList.SelectedItems)
                    'End If
                End If
        End Select
    End Sub

    Private Sub bwDeleteFile_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDeleteFile.DoWork
        Dim lst As UltraListViewSelectedItemsCollection = e.Argument
        Dim rs As New ReturnStatus
        Try
            rs.tag = lst
            For Each lvitem In lst
                Dim f As FileInfo = lvitem.Tag

                If My.Computer.FileSystem.FileExists(f.FullName) Then
                    My.Computer.FileSystem.DeleteFile(f.FullName)
                Else
                    Throw New Exception("檔案不存在")
                End If
            Next
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        e.Result = rs
    End Sub

    Private Sub bwDeleteFile_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDeleteFile.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           Dim selectedItems As UltraListViewSelectedItemsCollection = rs.tag
                           Dim mbxInfo As UltraMessageBoxInfo
                           Dim msg As String = ""
                           Dim caption As String = ""
                           If rs.IsSuccess Then
                               caption = "系統提示"
                               If selectedItems.Count = 1 Then
                                   msg = String.Format("圖檔 [{0}]移除成功", CType(selectedItems(0).Tag, FileInfo).Name)
                               Else
                                   msg = String.Format("{0} 個圖檔移除成功", selectedItems.Count)
                               End If

                               Factory.ShowBalloonTip(msg)
                               Dim idx As Integer = selectedItems(0).Index
                               Dim sItem = selectedItems.OrderByDescending(Function(p) p.Index).ToList
                               For Each item In sItem
                                   v_file_list.Remove(item.SubItems(1).Tag)
                                   lvFileList.Items.Remove(item)
                               Next

                               If lvFileList.Items.Count > 0 Then
                                   If lvFileList.Items.Count - 1 >= idx Then
                                       lvFileList.SelectedItems.Add(lvFileList.Items(idx))
                                   Else
                                       lvFileList.SelectedItems.Add(lvFileList.Items(lvFileList.Items.Count - 1))
                                   End If
                               End If
                               lblTotalFiles.Text = lvFileList.Items.Count
                               lblTotalUnindexCount.Text = v_file_list.Count
                           Else
                               caption = "系統錯誤"
                               msg = rs.message
                               mbxInfo = New UltraMessageBoxInfo(MessageBoxStyle.Default, Me, msg, caption, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, Infragistics.Win.DefaultableBoolean.Default)
                               UltraMessageBoxManager1.ShowMessageBox(mbxInfo)
                           End If


                       End Sub)
    End Sub

    Private Sub lvFileList_Paint(sender As Object, e As PaintEventArgs) Handles lvFileList.Paint

        lblTotalFiles.Text = lvFileList.Items.Count

        If lvFileList.CheckedItems.Count > 0 Then
            btnIndex.Enabled = True
        Else
            btnIndex.Enabled = False
        End If
        btnIndex.Text = String.Format("索引圖檔 [{0}]", lvFileList.CheckedItems.Count)

        If lvFileList.SelectedItems.Count = 0 Then
            pbxSelected.Image = Nothing
        End If
    End Sub

    Private Sub btnFindCustomer_Click(sender As Object, e As EventArgs)
        Dim frm As New Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                Dim cust As customer = frm.returnCustomer
                cust_id = cust.cust_id
                Dim cust_name As String = cust.cust_name
                Dim dob = cust.birthday
            End If
        End If
    End Sub

    Private Sub chkSelected_CheckStateChanged(sender As Object, e As EventArgs)
        'If pbxSelected.Tag IsNot Nothing Then
        '    If chkSelected.Checked Then
        '        CType(pbxSelected.Tag, UltraListViewItem).CheckState = CheckState.Checked
        '    Else
        '        CType(pbxSelected.Tag, UltraListViewItem).CheckState = CheckState.Unchecked
        '    End If
        'Else
        '    chkSelected.Checked = False
        'End If

    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub btnIndex_Click(sender As Object, e As EventArgs) Handles btnIndex.Click
        If My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index, True) Then
            If lvFileList.CheckedItems.Count > 0 Then
                If Not bwIndexImages.IsBusy Then
                    Dim frm As New frmIndexCustomer
                    If frm.ShowDialog(Me) = DialogResult.OK Then
                        Dim cust As customer = frm.cust
                        Dim cust_id As String = cust.cust_id
                        pb.ShowLoadingBar("索引圖檔中...")
                        Dim lst As New List(Of img_toc)
                        Dim unindex_dblist As New List(Of img_unindex_db)
                        For Each item As UltraListViewItem In lvFileList.CheckedItems
                            Dim toc As img_toc = item.SubItems(0).Tag
                            lst.Add(toc)
                            unindex_dblist.Add(CType(item.SubItems(1).Tag, v_img_toc).Tag)
                        Next

                        bwIndexImages.RunWorkerAsync(New Object() {cust, lst, unindex_dblist})
                    End If
                End If

            Else
                MessageBox.Show("請先選取要索引的圖檔", "系統提示", MessageBoxButtons.OK)
            End If
        Else
            MessageBox.Show("已索引檔案路徑不存在或無法由本機登入", "檔案路徑不存在", MessageBoxButtons.OK)
        End If

    End Sub

    Private Sub bwIndexImages_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwIndexImages.DoWork
        Dim arr As Object() = e.Argument
        Dim cust As customer = arr(0)
        Dim lst As List(Of img_toc) = arr(1)
        Dim unindex_dbList As List(Of img_unindex_db) = arr(2)
        Dim v_list As New List(Of v_img_toc)
        For Each item In lst
            item.cust_id = cust.cust_id
            item.cust_name = cust.cust_name
            Dim v_item = ImageController.ConvertImgTocToView(item)
            v_item.photo_time = item.photo_time
            v_item.create_date = item.create_date
            v_item.create_name = item.create_name

            v_list.Add(v_item)
        Next
        Dim rs = ImageController.instance.IndexPhoto(v_list, unindex_dbList)
        e.Result = rs
    End Sub

    Private Sub bwIndexImages_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwIndexImages.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            For Each lvitem As UltraListViewItem In lvFileList.CheckedItems.ToList()
                                Dim img_db = CType(lvitem.SubItems(1).Tag, v_img_toc).Tag
                                If img_db IsNot Nothing Then
                                    unindex_db.Remove(img_db)
                                End If
                                lvFileList.Items.Remove(lvitem)
                            Next
                            lblTotalFiles.Text = lvFileList.Items.Count

                            lblTotalUnindexCount.Text = unindex_db.Count
                        Else
                            MessageBox.Show(rs.message, "索引失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
    Dim max_count As Integer = 200
    Dim v_file_list As New List(Of v_img_toc)
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex) Then
                If Not Integer.TryParse(txtMaxCount.Text, max_count) Then
                    max_count = 200
                    txtMaxCount.Text = max_count
                End If

                If v_file_list IsNot Nothing Then
                    pb.ShowLoadingBar("未索引檔案搜尋中 ...")
                    Dim dateFrom As Date? = Nothing
                    Dim dateEnd As Date? = Nothing
                    If rbnCreateDate.Checked Then
                        dateFrom = dtpDateFrom.Value
                        dateEnd = dtpDateEnd.Value
                    ElseIf rbnTakenDate.Checked
                        dateFrom = dtpTakenFrom.Value
                        dateEnd = dtpTakenEnd.Value
                    End If

                    Dim lst = v_file_list
                    If dateFrom.HasValue Then
                        dateFrom = Convert.ToDateTime(dateFrom.Value.ToString("yyyy/MM/dd"))
                        If rbnCreateDate.Checked Then
                            lst = lst.Where(Function(p) p.create_date.HasValue AndAlso p.create_date.Value.Date >= dateFrom).ToList()
                        ElseIf rbnTakenDate.Checked
                            lst = lst.Where(Function(p) p.photo_time.HasValue AndAlso p.photo_time.Value.Date >= dateFrom).ToList()
                        End If
                    End If
                    If dateEnd.HasValue Then
                        dateEnd = Convert.ToDateTime(dateEnd.Value.ToString("yyyy/MM/dd"))
                        If rbnCreateDate.Checked Then
                            lst = lst.Where(Function(p) p.create_date.HasValue AndAlso p.create_date.Value.Date <= dateEnd).ToList
                        ElseIf rbnTakenDate.Checked
                            lst = lst.Where(Function(p) p.photo_time.HasValue AndAlso p.photo_time.Value.Date <= dateEnd).ToList
                        End If
                    End If

                    Dim missingFiles As New List(Of img_unindex_db)
                    Dim deletedViews As New List(Of v_img_toc)
                    For Each item In lst
                        If Not My.Computer.FileSystem.FileExists(item.full_name) Then
                            deletedViews.Add(item)
                            If item.Tag IsNot Nothing Then
                                missingFiles.Add(item.Tag)
                            End If
                        End If
                    Next
                    If missingFiles.Count > 0 Then
                        If Not bwDeleteMissingFiles.IsBusy Then
                            bwDeleteMissingFiles.RunWorkerAsync(missingFiles)
                        End If
                    End If
                    For Each item In deletedViews
                        v_file_list.Remove(item)
                        lst.Remove(item)
                    Next
                    lblTotalUnindexCount.Text = v_file_list.Count

                    'For Each item In lvFileList.Items
                    '    If item.Appearance.Image IsNot Nothing Then
                    '        CType(item.Appearance.Image, Image).Dispose()
                    '    End If
                    'Next
                    lvFileList.Items.Clear()
                    lvFileList.Update()
                    Dim extnames() As String = {"png", "gif", "jpg", "bmp"}
                    Dim fileIndex As Integer = 0
                    Dim MaxLoadingCount As Integer = max_count
                    For Each item In lst
                        'Dim f As FileInfo = New FileInfo(item.full_name)
                        fileIndex += 1

                        Dim ext_name As String = item.file_type
                        If Not extnames.Contains(ext_name) Then
                            Continue For
                        End If
                        Dim sItems As New List(Of UltraListViewSubItem)
                        Dim lvItem = lvFileList.Items.Add(Nothing, item.file_name) ' f.Name)
                        Dim dirName As String = item.directory_path ' f.DirectoryName
                        lvItem.SubItems("DirName").Value = item.directory_path
                        lvItem.SubItems("FileSize").Value = item.file_size ' Math.Round(f.Length / 1024, 0)

                        If item.photo_time.HasValue Then
                            lvItem.SubItems("TakenTime").Value = item.photo_time.Value.ToString("yyyy年MM月dd日 HH:mm:ss")
                        End If
                        If item.create_date.HasValue Then
                            lvItem.SubItems("CreateTime").Value = item.create_date.Value.ToString("yyyy年MM月dd日 HH:mm:ss")
                        End If

                        Dim fs As New FileStream(item.full_name, FileMode.Open, FileAccess.Read)
                        Using img As Image = Image.FromStream(fs)
                            lvItem.Tag = New FileInfo(item.full_name)
                            lvItem.Appearance.Image = img.GetThumbnailImage(200, 150, Nothing, Nothing)
                            img.Dispose()
                        End Using
                        fs.Close()

                        Dim toc As New img_toc
                        toc.source_file_name = item.file_name ' f.Name
                        toc.source_directory_path = item.directory_path ' lvItem.SubItems("DirName").Text
                        toc.file_size = item.file_size 'Math.Round(f.Length / 1024, 0)
                        toc.file_type = item.file_type ' (f.Extension & "").ToLower()
                        toc.create_date = item.create_date ' lvItem.SubItems("CreateTime").Text
                        If CurrentUser.instance.LoginInfo IsNot Nothing Then
                            toc.create_name = CurrentUser.instance.LoginInfo.emp_name
                        Else
                            toc.create_name = "Admin"
                        End If
                        toc.photo_time = item.photo_time
                        lvItem.SubItems(0).Tag = toc
                        lvItem.SubItems(1).Tag = item
                        AddHandler toc.PropertyChanged, AddressOf OnPropertyChanged

                        'lvFileList.Update()
                        pb.ShowLoadingBar(String.Format("未索引檔案搜尋中 ({0})...", lvFileList.Items.Count))
                        If lst.IndexOf(item) + 1 >= MaxLoadingCount Then
                            pb.Hide()
                            MessageBox.Show(String.Format("圖檔搜尋結果共 {0}筆" & vbCrLf & "但系統顯示一次最多限 {1} 筆圖檔", lst.Count, MaxLoadingCount))
                            Exit For
                        End If
                    Next
                    GC.Collect()

                    If rbnCreateDate.Checked Then
                        lvFileList.SubItemColumns("CreateTime").Sorting = Sorting.Descending
                        lvFileList.SubItemColumns("CreateTime").Sorting = Sorting.Ascending
                    ElseIf rbnTakenDate.Checked
                        lvFileList.SubItemColumns("TakenTime").Sorting = Sorting.Descending
                        lvFileList.SubItemColumns("TakenTime").Sorting = Sorting.Ascending
                    End If
                    pb.Hide()
                End If
            Else
                MessageBox.Show("未索引檔案路徑不存在或無法由本機登入", "檔案路徑不存在", MessageBoxButtons.OK)
            End If
        Catch ex As Exception
            pb.Hide()
            MessageBox.Show(ex.Message, "系統錯誤", MessageBoxButtons.OK)
        End Try


    End Sub

    Private Sub 刪除圖檔ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 刪除圖檔ToolStripMenuItem.Click
        If Not Emp.Permission("UnindexPhoto", Emp.enuPermissionType.enable_delete, False) Then
            MessageBox.Show(LangTo("目前使用者無[刪除圖檔]的權限"), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
            Exit Sub
        End If
        If lvFileList.SelectedItems.Count > 0 Then
            Dim msg As String = ""

            If lvFileList.SelectedItems.Count > 1 Then
                msg = String.Format("確定刪除 {0} 個圖檔?" & vbCrLf & vbCrLf & "警告:檔案將永久被刪除", lvFileList.SelectedItems.Count)
            Else
                Dim f As FileInfo
                f = lvFileList.SelectedItems(0).Tag
                msg = String.Format("確定刪除此圖檔 [{0}]?" & vbCrLf & vbCrLf & "警告:檔案將永久被刪除", f.Name)
            End If
            Dim caption As String = "刪除警告"

            'Dim mbxInfo As New UltraMessageBoxInfo(MessageBoxStyle.Default, Me, msg, caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, Infragistics.Win.DefaultableBoolean.Default)
            If MessageBox.Show(msg, caption, MessageBoxButtons.YesNo) = DialogResult.No Then
                Exit Sub
            End If

            If Not bwDeleteFile.IsBusy Then
                pb.ShowLoadingBar("刪檔案中...")
                bwDeleteFile.RunWorkerAsync(lvFileList.SelectedItems)
            End If
        End If
    End Sub

    Private Sub lvFileList_MouseDown(sender As Object, e As MouseEventArgs) Handles lvFileList.MouseDown
        If e.Button = Windows.Forms.MouseButtons.Right Then
            lvFileList.SelectedItems.Clear()
            Dim lv As UltraListView = sender
            If lv IsNot Nothing Then
                Dim itemAtPoint = lv.ItemFromPoint(e.Location)
                If itemAtPoint IsNot Nothing Then
                    Dim controlKeyDown As Boolean = ((Control.ModifierKeys & Keys.Control) = Keys.Control)
                    lvFileList.SelectedItems.Add(itemAtPoint, controlKeyDown = False)
                End If
            End If
        End If
    End Sub

    Private Sub 檢視圖片ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 檢視圖片ToolStripMenuItem.Click
        If lvFileList.SelectedItems.Count > 0 Then
            Dim f As FileInfo = lvFileList.SelectedItems(0).Tag
            Dim frm As New frmImageViewer(f)
            frm.Show(Me)
        End If
    End Sub

    Private _unindex_db As List(Of img_unindex_db)
    Public Property unindex_db() As List(Of img_unindex_db)
        Get
            Return _unindex_db
        End Get
        Set(ByVal value As List(Of img_unindex_db))
            _unindex_db = value
        End Set
    End Property
    Private Sub bwLoadUnindexDB_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadUnindexDB.DoWork
        unindex_db = ImageController.GetUnindexDB()
        If v_file_list Is Nothing Then
            v_file_list = New List(Of v_img_toc)
        End If
        v_file_list.Clear()
        For Each f In unindex_db
            Dim newToc As v_img_toc = ConvertUnindexDbToViewImgToc(f)
            newToc.Tag = f
            v_file_list.Add(newToc)
        Next
    End Sub

    Private Sub bwLoadUnindexDB_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadUnindexDB.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        lblTotalUnindexCount.Text = unindex_db.Count
                    End Sub)
    End Sub

    Private Sub bwDeleteMissingFiles_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteMissingFiles.DoWork
        Dim lst As List(Of img_unindex_db) = e.Argument
        Dim rs = ImageController.instance.DeleteMissingFiles(lst)
        e.Result = rs
    End Sub

    Private Sub bwDeleteMissingFiles_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDeleteMissingFiles.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then

                        End If
                    End Sub)
    End Sub

    Private Sub btnSorting_Click(sender As Object, e As EventArgs) Handles btnSorting.Click
        Dim column_name As String = cboSortColumn.Value
        Dim sort_type As String = cboSortType.Value
        Select Case sort_type
            Case "asc"
                Select Case column_name
                    Case "FileName"
                        lvFileList.MainColumn.Sorting = Sorting.Ascending
                    Case Else
                        lvFileList.SubItemColumns(column_name).Sorting = Sorting.Ascending
                End Select
            Case "desc"
                Select Case column_name
                    Case "FileName"
                        lvFileList.MainColumn.Sorting = Sorting.Descending
                    Case Else
                        lvFileList.SubItemColumns(column_name).Sorting = Sorting.Descending
                End Select
        End Select



    End Sub

    Private Sub lvFileList_ItemSelectionChanged(sender As Object, e As ItemSelectionChangedEventArgs) Handles lvFileList.ItemSelectionChanged
        If e.SelectedItems.Count > 0 Then
            For Each item In lvFileList.CheckedItems.ToList()
                item.CheckState = CheckState.Unchecked
            Next
            For Each item In lvFileList.SelectedItems
                item.CheckState = CheckState.Checked
            Next
        End If
        
    End Sub

    Private Sub chkAll_CheckStateChanged(sender As Object, e As EventArgs) Handles chkAll.CheckStateChanged
        If chkAll.CheckState = CheckState.Checked Then
            For Each item In lvFileList.Items
                lvFileList.SelectedItems.Add(item)
            Next
        Else
            lvFileList.SelectedItems.Clear()
        End If
        lvFileList.Focus()
    End Sub

    Private Sub lvFileList_MouseEnterElement(sender As Object, e As Infragistics.Win.UIElementEventArgs) Handles lvFileList.MouseEnterElement
        Try
            If e.Element.GetType() Is GetType(UltraListViewIconicImageAreaUIElement) Then
                Dim itm As UltraListViewItem = e.Element.GetContext
                Dim dc As FileInfo = itm.Tag
                Dim itoc As img_toc = itm.SubItems(0).Tag
                If dc IsNot Nothing Then
                    Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "檔案資訊", DefaultableBoolean.True)
                    ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                    'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                    ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                    Dim msg As String = String.Format("名稱:{0}" _
                                        & vbCrLf & "目錄路徑:{1}" _
                                        & vbCrLf & "格式:{2}" _
                                        & vbCrLf & "檔案大小:{3} kb" _
                                        & vbCrLf & "建立日期:{4} kb" _
                                        & vbCrLf & "拍攝日期:{5}" _
                                                      , dc.Name _
                                                      , dc.DirectoryName _
                                                      , dc.Extension _
                                                      , Math.Round(dc.Length / 1024, 0) _
                                                      , dc.CreationTime _
                                                      , itoc.photo_time
                                                      )
                    'ToolTipInfo.ToolTipText = msg
                    'UltraToolTipManager1.SetUltraToolTip(lvFileList, ToolTipInfo)
                    'UltraToolTipManager1.ShowToolTip(lvFileList)
                    ToolTip1.SetToolTip(lvFileList, msg)
                End If
            End If
        Catch ex As Exception

        End Try
        
    End Sub

    Private Sub cnsListView_Opening(sender As Object, e As CancelEventArgs) Handles cnsListView.Opening
        If lvFileList.SelectedItems.Count = 0 Then
            e.Cancel = True
        End If
        If Emp.Permission("UnindexPhoto", Emp.enuPermissionType.enable_delete, False) Then
            刪除圖檔ToolStripMenuItem.Enabled = True
        Else
            刪除圖檔ToolStripMenuItem.Enabled = False
        End If
    End Sub

    Private Sub ucUnindexedBrowser_DockChanged(sender As Object, e As EventArgs) Handles Me.DockChanged

    End Sub

    Private Sub Panel17_Paint(sender As Object, e As PaintEventArgs) Handles pnlTakenDate.Paint

    End Sub

    Private Sub rbnTakenDate_CheckedChanged(sender As Object, e As EventArgs) Handles rbnTakenDate.CheckedChanged
        If rbnTakenDate.Checked Then
            Dim svrDate = Factory.ServerDateTime
            pnlTakenDate.Enabled = True
            pnlCreateDate.Enabled = False

            dtpTakenFrom.Value = svrDate.AddDays(-1)
            dtpTakenEnd.Value = svrDate

            dtpDateFrom.Value = Nothing
            dtpDateEnd.Value = Nothing

            cboSortColumn.Value = "TakenTime"
            cboSortType.Value = "asc"
            If lvFileList.SubItemColumns.Exists("TakenTime") Then
                lvFileList.SubItemColumns("TakenTime").Sorting = Sorting.Ascending
            End If
        End If
    End Sub

    Private Sub rbnCreateDate_CheckedChanged(sender As Object, e As EventArgs) Handles rbnCreateDate.CheckedChanged
        If rbnCreateDate.Checked Then
            pnlTakenDate.Enabled = False
            pnlCreateDate.Enabled = True

            Dim svrDate = Factory.ServerDateTime
            dtpDateFrom.Value = svrDate.AddDays(-1)
            dtpDateEnd.Value = svrDate

            dtpTakenFrom.Value = Nothing
            dtpTakenEnd.Value = Nothing

            cboSortColumn.Value = "CreateTime"
            cboSortType.Value = "asc"
            If lvFileList.SubItemColumns.Exists("CreateTime") Then
                lvFileList.SubItemColumns("CreateTime").Sorting = Sorting.Ascending
            End If

        End If
    End Sub

    Private Sub txtMaxCount_MouseUp(sender As Object, e As MouseEventArgs) Handles txtMaxCount.MouseUp
        txtMaxCount.Focus()
        txtMaxCount.SelectAll()
    End Sub
End Class
