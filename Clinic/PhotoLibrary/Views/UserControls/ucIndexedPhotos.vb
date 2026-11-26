Imports System.IO
Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win.UltraMessageBox
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinToolTip
Imports Infragistics.Win

Public Class ucIndexedPhotos
    Implements IDisposable

    Private _ParentForm As Form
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
    Private Sub btnFindUnindex_Click(sender As Object, e As EventArgs)
        If Not bwLoadIndexed.IsBusy Then
            Try
                pb.ShowLoadingBar("未索引檔案搜尋中...")
                bwLoadIndexed.RunWorkerAsync()
            Catch ex As Exception

            End Try

        End If
    End Sub

    Private Sub bwLoadUnindex_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadIndexed.DoWork
        Dim rs As New ReturnStatus
        Try
            rs.Tag = ImageController.instance.LoadindexedFiles()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwLoadUnindex_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadIndexed.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            If e.Error Is Nothing Then
                                LoadIndexedBackToMain(e.Result)
                            Else
                                MessageBox.Show(e.Error.Message, "系統警告", MessageBoxButtons.OK)
                            End If

                        End Sub)
        Else
            If e.Error Is Nothing Then
                LoadIndexedBackToMain(e.Result)
            Else
                MessageBox.Show(e.Error.Message, "系統警告", MessageBoxButtons.OK)
            End If
        End If
    End Sub

    Private _IndexedFiles As List(Of v_img_toc)
    Public Property IndexedFiles() As List(Of v_img_toc)
        Get
            Return _IndexedFiles
        End Get
        Set(ByVal value As List(Of v_img_toc))
            _IndexedFiles = value
        End Set
    End Property
    Sub LoadIndexedBackToMain(rs As ReturnStatus)
        If rs.IsSuccess Then
            IndexedFiles = rs.Tag

            pnlFileProperty.Enabled = True
            btnFindIndexed.Enabled = True
            btnIndexed.Text = String.Format("已索引圖檔 [{0}]", IndexedFiles.Count)
            'LoadListViewItems(lst)
            pb.Hide()
        Else
            pb.Hide()
            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
        End If
    End Sub

    Sub LoadListViewItems(lst As List(Of v_img_toc))
        'For Each item In lvFileList.Items
        '    If item.Appearance.Image IsNot Nothing Then
        '        CType(item.Appearance.Image, Image).Dispose()
        '    End If
        'Next
        lvFileList.Items.Clear()

        lvFileList.Update()
        Dim extnames() As String = {"png", "gif", "jpg", "bmp"}
        Dim fileIndex As Integer = 0
        Dim total_count As Integer = lst.Count
        Dim intIndex As Integer = 0
        Dim MaxLoadingCount As Integer = 200
        If Not Integer.TryParse(txtMaxLoadingCount.Text, MaxLoadingCount) Then
            MaxLoadingCount = 200
            txtMaxLoadingCount.Text = MaxLoadingCount
        End If

        Dim loadingItems = lst.ToList()
        If loadingItems.Count > MaxLoadingCount Then
            MessageBox.Show(String.Format("目前設定最多載入 {0} 筆", MaxLoadingCount))

            loadingItems = loadingItems.Take(MaxLoadingCount).ToList()
        End If

        For Each item In loadingItems
            'Try
            intIndex += 1
            Dim current_index As Integer = lst.IndexOf(item) + 1
            pb.ShowLoadingBar(String.Format("載入圖檔[{0}/{1}]中...", current_index, total_count))
            If Not (item.directory_path & "").EndsWith("\") Then
                item.directory_path &= "\"
            End If
            Dim filePath As String = String.Format("{0}{1}", item.directory_path, item.file_name)
            Dim ext_name As String = (item.file_type & "").ToLower().Replace(".", "")
            Dim f As New FileInfo(filePath)
            If f.Exists() Then
                If Not extnames.Contains(ext_name) Then
                    Continue For
                End If
                Dim sItems As New List(Of UltraListViewSubItem)
                Dim lvItem = lvFileList.Items.Add(Nothing, item.cust_name)
                Dim dirName As String = f.DirectoryName
                lvItem.SubItems("doc_name").Value = item.doc_name
                lvItem.SubItems("doc_descr").Value = item.doc_descr

                'lvItem.SubItems("cust_name").Value = item.cust_name
                If item.cust_birthday.HasValue Then
                    lvItem.SubItems("cust_birthday").Value = item.cust_birthday.Value.ToString("yyyy年MM月dd日")
                End If

                lvItem.SubItems("doctor").Value = item.doctor
                lvItem.SubItems("period").Value = item.period
                If item.photo_time.HasValue Then
                    lvItem.SubItems("photo_time").Value = item.photo_time.Value.ToString("yyyy年MM月dd日")
                End If
                If item.index_date.HasValue Then
                    lvItem.SubItems("index_date").Value = item.index_date.Value.ToString("yyyy年MM月dd日")
                End If
                Dim heal_name As String = item.heal_name
                lvItem.SubItems("heal_name").Value = item.heal_name

                If item.profile Then
                    lvItem.SubItems("profile").Value = "已指定"
                End If

                If item.display Then
                    lvItem.SubItems("display").Value = "有"
                End If

                If item.portraitright_agreement Then
                    lvItem.SubItems("portraitright_agreement").Value = "有"
                End If
                lvItem.SubItems("portraitright_num").Value = item.portraitright_num
                lvItem.SubItems("order_num").Value = item.order_num

                lvItem.Tag = f
                lvItem.SubItems(0).Tag = item
                Try
                    Using fs As New FileStream(f.FullName, FileMode.Open, FileAccess.Read)
                        Using img = Image.FromStream(fs, True, False)
                            lvItem.Appearance.Image = img.GetThumbnailImage(200, 150, Nothing, Nothing)
                            'img.Dispose()
                        End Using
                        fs.Close()
                        fs.Dispose()
                    End Using
                Catch ex As Exception
                    'silence
                End Try


                lblTotalFiles.Text = lvFileList.Items.Count

                'If intIndex < total_count AndAlso intIndex >= MaxLoadingCount Then
                '    MessageBox.Show(String.Format("目前設定最多載入 {0} 筆", MaxLoadingCount))
                '    Exit For
                'End If
            End If
            'Catch ex As Exception
            '    Throw New Exception(ex.StackTrace)
            'End Try

        Next
        GC.Collect()
    End Sub

    Private Sub lvFileList_ViewChanged(sender As Object, e As EventArgs) Handles lvFileList.ViewChanged
        Select Case lvFileList.View
            Case UltraListViewStyle.Details
                lvFileList.ViewSettingsDetails.ImageList = Me.ImageList1
                lvFileList.ViewSettingsDetails.ImageSize = New Size(16, 16)
                lvFileList.ItemSettings.DefaultImage = ImageList1.Images("user-1.png") ' Image.FromFile("user-1.png")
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
            Dim f As FileInfo = e.SelectedItems(0).Tag
            If f IsNot Nothing Then
                lblSelectedFileName.Text = f.Name
                pbxSelected.Image = e.SelectedItems(0).Appearance.Image
                pbxSelected.Tag = e.SelectedItems(0)
            End If
        End If
    End Sub

    Sub CleanProperties()
        Dim ctrls = GetControls(pnlFileProperty)
        For Each item In ctrls
            Select Case item.GetType()
                Case GetType(UltraTextEditor)
                    CType(item, UltraTextEditor).Text = String.Empty
                Case GetType(UltraDateTimeEditor)
                    CType(item, UltraDateTimeEditor).Value = Nothing
            End Select
        Next
    End Sub

    Sub LoadProperties()
        txtName.DataBindings.Clear()
        txtDescription.DataBindings.Clear()
        txtCustID.DataBindings.Clear()
        txtCustName.DataBindings.Clear()
        txtDoctor.DataBindings.Clear()
        cboPeriod.DataBindings.Clear()
        dtpPhotoTime.DataBindings.Clear()


        Dim toc As img_toc = CType(pbxSelected.Tag, UltraListViewItem).SubItems(0).Tag
        If toc Is Nothing Then
            toc = New img_toc
            CType(pbxSelected.Tag, UltraListViewItem).SubItems(0).Tag = toc
        End If
        txtName.DataBindings.Add("text", toc, "doc_name", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDescription.DataBindings.Add("text", toc, "doc_descr", True, DataSourceUpdateMode.OnPropertyChanged)

        txtCustID.DataBindings.Add("text", toc, "cust_id", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCustName.DataBindings.Add("text", toc, "cust_name", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDoctor.DataBindings.Add("text", toc, "doctor", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDoctor.DataBindings.Add("tag", toc, "doctor_id", True, DataSourceUpdateMode.OnPropertyChanged)
        cboPeriod.DataBindings.Add("value", toc, "period", True, DataSourceUpdateMode.OnPropertyChanged)
        dtpPhotoTime.DataBindings.Add("value", toc, "photo_time", True, DataSourceUpdateMode.OnPropertyChanged)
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

    Sub InitLoad()
        dtpPhotoTime.Value = Nothing
        dtpIndexDate.Value = Nothing
        chk1x.Checked = True
        btnIndexed.PerformClick()


        If Emp.Permission("IndexExport", Emp.enuPermissionType.enable_access) Then
            btnExport.Visible = True
        Else
            btnExport.Visible = False
        End If

        'btnExport.Visible = False

    End Sub

    Private Sub ucUnindexPhotos_Load(sender As Object, e As EventArgs) Handles Me.Load
        ParentControl.Text = String.Format("圖片管理系統 - [{0}]", "已索引圖檔維護")
        InitLoad()
    End Sub

    Private Sub pbxSelected_MouseHover(sender As Object, e As EventArgs) Handles pbxSelected.MouseHover
        pbxSelected.Cursor = Cursors.Hand
    End Sub

    Private Sub pbxSelected_MouseLeave(sender As Object, e As EventArgs) Handles pbxSelected.MouseLeave
        pbxSelected.Cursor = Cursors.Default
    End Sub

    Enum enuPictionPosition
        LeftPanel
        MiddlePanel
        RightPanel
        TopLeftPanel
        TopRightPanel
        DownLeftPanel
        DownRightPanel
    End Enum

    Private _NextPicturePosition As enuPictionPosition = enuPictionPosition.LeftPanel
    Public Property NextPicturePosition() As enuPictionPosition
        Get
            Return _NextPicturePosition
        End Get
        Set(ByVal value As enuPictionPosition)
            _NextPicturePosition = value
        End Set
    End Property

    Private _PicturePositionx3 As enuPictionPosition = enuPictionPosition.LeftPanel
    Public Property NextPosition() As enuPictionPosition
        Get
            Return _NextPicturePosition
        End Get
        Set(ByVal value As enuPictionPosition)
            _NextPicturePosition = value
        End Set
    End Property

    Private Sub lvFileList_DoubleClick(sender As Object, e As EventArgs) Handles lvFileList.DoubleClick
        If lvFileList.SelectedItems.Count > 0 Then
            Dim v_toc As v_img_toc = lvFileList.SelectedItems(0).SubItems(0).Tag
            Dim filePath As String = v_toc.full_name

            If chk1x.Checked Then
                AddImageToTableLayout(filePath, 0, 0)
            ElseIf chk2x.Checked Then
                If tblContent.GetControlFromPosition(0, 0) Is Nothing Then
                    AddImageToTableLayout(filePath, 0, 0)
                ElseIf tblContent.GetControlFromPosition(1, 0) Is Nothing Then
                    AddImageToTableLayout(filePath, 1, 0)
                Else
                    Select Case NextPosition
                        Case enuPictionPosition.LeftPanel
                            AddImageToTableLayout(filePath, 0, 0)
                            NextPosition = enuPictionPosition.RightPanel
                        Case Else
                            AddImageToTableLayout(filePath, 1, 0)
                            NextPosition = enuPictionPosition.LeftPanel
                    End Select
                End If
            ElseIf chk3x.Checked Then
                If tblContent.GetControlFromPosition(0, 0) Is Nothing Then
                    AddImageToTableLayout(filePath, 0, 0)
                ElseIf tblContent.GetControlFromPosition(1, 0) Is Nothing Then
                    AddImageToTableLayout(filePath, 1, 0)
                ElseIf tblContent.GetControlFromPosition(2, 0) Is Nothing Then
                    AddImageToTableLayout(filePath, 2, 0)
                Else
                    Select Case NextPosition
                        Case enuPictionPosition.LeftPanel
                            AddImageToTableLayout(filePath, 0, 0)
                            NextPosition = enuPictionPosition.MiddlePanel
                        Case enuPictionPosition.MiddlePanel
                            AddImageToTableLayout(filePath, 1, 0)
                            NextPosition = enuPictionPosition.RightPanel
                        Case enuPictionPosition.RightPanel
                            AddImageToTableLayout(filePath, 2, 0)
                            NextPosition = enuPictionPosition.LeftPanel
                        Case Else
                            AddImageToTableLayout(filePath, 0, 0)
                            NextPosition = enuPictionPosition.MiddlePanel
                    End Select
                End If
            ElseIf chk4x.Checked Then
                If tblContent.GetControlFromPosition(0, 0) Is Nothing Then
                    AddImageToTableLayout(filePath, 0, 0)
                ElseIf tblContent.GetControlFromPosition(1, 0) Is Nothing Then
                    AddImageToTableLayout(filePath, 1, 0)
                ElseIf tblContent.GetControlFromPosition(0, 1) Is Nothing Then
                    AddImageToTableLayout(filePath, 0, 1)
                ElseIf tblContent.GetControlFromPosition(1, 1) Is Nothing Then
                    AddImageToTableLayout(filePath, 1, 1)
                Else
                    Select Case NextPosition
                        Case enuPictionPosition.TopLeftPanel
                            AddImageToTableLayout(filePath, 0, 0)
                            NextPosition = enuPictionPosition.TopRightPanel
                        Case enuPictionPosition.TopRightPanel
                            AddImageToTableLayout(filePath, 1, 0)
                            NextPosition = enuPictionPosition.DownLeftPanel
                        Case enuPictionPosition.DownLeftPanel
                            AddImageToTableLayout(filePath, 0, 1)
                            NextPosition = enuPictionPosition.DownRightPanel
                        Case enuPictionPosition.DownRightPanel
                            AddImageToTableLayout(filePath, 1, 1)
                            NextPosition = enuPictionPosition.TopLeftPanel
                        Case Else
                            AddImageToTableLayout(filePath, 0, 0)
                            NextPosition = enuPictionPosition.TopRightPanel
                    End Select
                End If
            End If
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
                If Not My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex) Then
                    Exit Sub
                End If

                If lvFileList.SelectedItems.Count > 0 Then
                    刪除圖檔ToolStripMenuItem_Click(cnsListView, Nothing)
                    'Dim msg As String = ""

                    'If lvFileList.SelectedItems.Count > 1 Then
                    '    msg = String.Format("確定刪除 {0} 個圖檔?", lvFileList.SelectedItems.Count)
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
                    '    bwDeleteFile.RunWorkerAsync(lvFileList.SelectedItems(0))
                    'End If
                End If
        End Select
    End Sub

    Private Sub bwDeleteFile_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDeleteFile.DoWork
        Dim lst As UltraListViewSelectedItemsCollection = e.Argument
        Dim rs As New ReturnStatus
        Try
            rs.Tag = lst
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
                           Dim selectedItems As UltraListViewSelectedItemsCollection = rs.Tag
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
                                   lvFileList.Items.Remove(item)
                               Next

                               If lvFileList.Items.Count > 0 Then
                                   If lvFileList.Items.Count - 1 >= idx Then
                                       lvFileList.SelectedItems.Add(lvFileList.Items(idx))
                                   Else
                                       lvFileList.SelectedItems.Add(lvFileList.Items(lvFileList.Items.Count - 1))
                                   End If
                               End If
                           Else
                               caption = "系統錯誤"
                               msg = rs.message
                               mbxInfo = New UltraMessageBoxInfo(MessageBoxStyle.Default, Me, msg, caption, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, Infragistics.Win.DefaultableBoolean.Default)
                               UltraMessageBoxManager1.ShowMessageBox(mbxInfo)
                           End If


                       End Sub)
    End Sub

    Private Sub lvFileList_Paint(sender As Object, e As PaintEventArgs) Handles lvFileList.Paint
        If lvFileList.CheckedItems.Count > 0 Then
            btnMultiEdit.Text = String.Format("屬性修改[{0}]", lvFileList.CheckedItems.Count)
            btnMultiEdit.Enabled = True
            btnExport.Enabled = True
            btnListFullScreen.Enabled = True
        Else
            btnMultiEdit.Text = "屬性修改"
            btnMultiEdit.Enabled = False
            btnExport.Enabled = False
            btnListFullScreen.Enabled = False
        End If
        If lvFileList.CheckedItems.Count > 4 Then
            btnListFullScreen.Text = 4
        Else
            btnListFullScreen.Text = lvFileList.CheckedItems.Count
        End If

        If lvFileList.SelectedItems.Count = 0 Then
            pbxSelected.Image = Nothing
        End If
    End Sub

    Private Sub btnFindCustomer_Click(sender As Object, e As EventArgs) Handles btnFindCustomer.Click
        Dim frm As New frm已索引客戶清單
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust As IndexedCustomer = frm.ReturnItem
                cust_id = cust.cust_id
                Dim cust_name As String = cust.cust_name
                txtCustID.Text = cust_id
                txtCustName.Text = cust_name


                'btnFindIndexed.PerformClick()
            End If
        Else
            txtCustID.Text = String.Empty
            txtCustName.Text = String.Empty
        End If

    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim frm As New frm已索引醫師清單
        Dim lst = ImageController.instance.GetIndexedEmpList()
        If lst.Count = 0 Then
            MessageBox.Show("無可搜尋聯結至醫師的已索引檔案", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        frm.EmpList = lst
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.ReturnItem
            txtDoctor.Text = emp.emp_name
            txtDoctor.Tag = emp.emp_id
        Else
            txtDoctor.Text = String.Empty
            txtDoctor.Tag = String.Empty
        End If
        'btnFindIndexed.PerformClick()
    End Sub

    Private Sub btnIndex_Click(sender As Object, e As EventArgs) Handles btnIndexed.Click
        If Not bwLoadIndexed.IsBusy Then
            Try
                pb.ShowLoadingBar("讀取索引檔案...")
                bwLoadIndexed.RunWorkerAsync()
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub btnFindUnindex_Click_1(sender As Object, e As EventArgs) Handles btnFindIndexed.Click
        If My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index) Then
            If Not bwSearchIndexed.IsBusy Then
                Dim doc_name As String = (txtName.Text & "").Trim()
                Dim doc_descr As String = txtDescription.Text
                Dim cust_id As String = (txtCustID.Text & "").Trim().ToUpper()
                Dim cust_name As String = (txtCustName.Text & "").Trim()
                Dim doctor_id As String = Trim(txtDoctor.Tag & "")
                Dim doctor_name As String = Trim(txtDoctor.Text & "")
                Dim period As String = Trim(cboPeriod.Value & "")
                Dim photo_time As Date? = dtpPhotoTime.Value
                Dim heal_detail_no As String = txtHealDetailNo.Tag
                Dim profile As Boolean? = chkProfile.Checked
                Dim display As Boolean? = chkDisplay.Checked
                Dim indexDate As Date? = dtpIndexDate.Value
                Dim birthday_month As Integer? = Nothing

                Dim pr_agreement As Boolean? = chkPR_Agreement.Checked
                Dim pr_num As String = Trim(txtPR_Num.Text & "")
                Dim order_num As String = Trim(txtOrderNum.Text & "")

                Dim intVal As Integer
                If Not String.IsNullOrEmpty(txtBirthdayMonth.Text) Then
                    If Integer.TryParse(txtBirthdayMonth.Text, intVal) Then
                        birthday_month = intVal
                    End If
                End If
                Dim birthday_day As Integer? = Nothing
                If Not String.IsNullOrEmpty(txtBirthdayDay.Text) Then
                    If Integer.TryParse(txtBirthdayDay.Text, intVal) Then
                        birthday_day = intVal
                    End If
                End If

                If String.IsNullOrEmpty(doc_name) _
                    AndAlso String.IsNullOrEmpty(doc_descr) _
                    AndAlso String.IsNullOrEmpty(cust_id) _
                    AndAlso String.IsNullOrEmpty(cust_name) _
                    AndAlso String.IsNullOrEmpty(doctor_id) _
                    AndAlso String.IsNullOrEmpty(doctor_name) _
                    AndAlso String.IsNullOrEmpty(period) _
                    AndAlso Not photo_time.HasValue _
                    AndAlso String.IsNullOrEmpty(heal_detail_no) _
                    AndAlso profile.Value = False _
                    AndAlso display.Value = False _
                    AndAlso Not indexDate.HasValue _
                    AndAlso Not birthday_month.HasValue _
                    AndAlso Not birthday_day.HasValue _
                    AndAlso pr_agreement.Value = False _
                    AndAlso String.IsNullOrEmpty(pr_num) _
                    AndAlso String.IsNullOrEmpty(order_num) Then

                    MessageBox.Show("至少要設定一個搜尋條件", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
                pb.ShowLoadingBar("搜尋條件中...")

                Dim dic As New Dictionary(Of String, Object)

                dic.Add("doc_name", doc_name)
                dic.Add("doc_descr", doc_descr)
                dic.Add("cust_id", cust_id)
                dic.Add("cust_name", cust_name)
                dic.Add("doctor_id", doctor_id)
                dic.Add("doctor_name", doctor_name)
                dic.Add("period", period)
                dic.Add("photo_time", photo_time)

                dic.Add("heal_detail_no", heal_detail_no)
                dic.Add("profile", profile)
                dic.Add("display", display)
                dic.Add("index_date", indexDate)
                dic.Add("birthday_month", birthday_month)
                dic.Add("birthday_day", birthday_day)

                dic.Add("pr_agreement", pr_agreement)
                dic.Add("pr_num", pr_num)
                dic.Add("order_num", order_num)

                bwSearchIndexed.RunWorkerAsync(dic)
            End If
        Else
            MessageBox.Show("已索引檔案路徑不存在或無法由本機登入", "檔案路徑不存在", MessageBoxButtons.OK)
        End If

    End Sub

    Private Sub bwSearchIndexed_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSearchIndexed.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim doc_name As String = Trim(dic("doc_name") & "").ToUpper()
        Dim doc_descr As String = Trim(dic("doc_descr") & "").ToUpper()
        Dim cust_id As String = Trim(dic("cust_id") & "").ToUpper()
        Dim cust_name As String = Trim(dic("cust_name") & "").ToUpper()
        Dim doctor_id As String = Trim(dic("doctor_id") & "")
        Dim doctor_name As String = Trim(dic("doctor_name") & "").ToUpper()
        Dim period As String = Trim(dic("period") & "").ToUpper()
        Dim photo_time As Date? = dic("photo_time")

        Dim heal_detail_no As String = Trim(dic("heal_detail_no") & "").ToUpper()
        Dim profile As Boolean? = dic("profile")
        Dim display As Boolean? = dic("display")
        Dim index_date As Date? = dic("index_date")

        Dim birthday_month As Integer? = dic("birthday_month")
        Dim birthday_day As Integer? = dic("birthday_day")

        Dim pr_agreement As Boolean? = dic("pr_agreement")
        Dim pr_num As String = dic("pr_num")
        Dim order_num As String = dic("order_num")

        Dim rs As New ReturnStatus
        Try
            If IndexedFiles Is Nothing Then
                Dim params = New Dictionary(Of String, Object)
                IndexedFiles = ImageController.instance.GetImgTocList(params)
            End If

            Dim lst As List(Of v_img_toc) = IndexedFiles
            'doc_name
            If Not String.IsNullOrEmpty(doc_name) Then
                If doc_name <> "%" Then
                    lst = lst.Where(Function(p) Trim(p.doc_name & "").ToUpper().Contains(doc_name)).ToList
                End If

            End If
            'doc_descr
            If Not String.IsNullOrEmpty(doc_descr) Then
                If doc_descr <> "%" Then
                    lst = lst.Where(Function(p) Trim(p.doc_descr & "").ToUpper().Contains(doc_descr)).ToList
                End If
            End If
            'cust_id
            If Not String.IsNullOrEmpty(cust_id) Then
                lst = lst.Where(Function(p) (p.cust_id & "").ToUpper().Contains(cust_id)).ToList
            End If
            'cust_name
            If Not String.IsNullOrEmpty(cust_name) Then
                lst = lst.Where(Function(p) (p.cust_name & "").ToUpper().Contains(cust_name)).ToList
            End If
            'doctor_id
            If Not String.IsNullOrEmpty(doctor_id) Then
                lst = lst.Where(Function(p) (p.doctor_id & "").ToUpper().Contains(doctor_id)).ToList
            End If
            'doctor_name
            If Not String.IsNullOrEmpty(doctor_name) Then
                lst = lst.Where(Function(p) (p.doctor & "").ToUpper().Contains(doctor_name)).ToList
            End If
            'period
            If Not String.IsNullOrEmpty(period) Then
                lst = lst.Where(Function(p) (p.period & "").ToUpper() = period).ToList
            End If
            'photo_time
            If photo_time.HasValue Then
                lst = lst.Where(Function(p) p.photo_time.HasValue AndAlso p.photo_time.Value.Date = photo_time.Value).ToList
            End If
            'heal_detail_no
            If Not String.IsNullOrEmpty(heal_detail_no) Then
                lst = lst.Where(Function(p) Trim(p.heal_detail_no & "").ToUpper() = heal_detail_no).ToList
            End If
            'index_date
            'If index_date.HasValue Then
            '    lst = lst.Where(Function(p) p.index_date.HasValue AndAlso p.index_date.Value = index_date.Value).ToList
            'End If
            'profile
            If profile.HasValue AndAlso profile.Value Then
                lst = lst.Where(Function(p) p.profile = profile).ToList
            End If
            'display
            If display.HasValue AndAlso display.Value Then
                lst = lst.Where(Function(p) p.display = display).ToList
            End If
            'index_date
            If index_date.HasValue Then
                lst = lst.Where(Function(p) p.index_date.HasValue AndAlso p.index_date.Value.Date = index_date.Value).ToList
            End If

            If birthday_month.HasValue Then
                lst = lst.Where(Function(p) p.cust_birthday.HasValue AndAlso p.cust_birthday.Value.Month = birthday_month.Value).ToList
            End If
            If birthday_day.HasValue Then
                lst = lst.Where(Function(p) p.cust_birthday.HasValue AndAlso p.cust_birthday.Value.Day = birthday_day.Value).ToList
            End If

            'pr_agreement
            If pr_agreement.HasValue AndAlso pr_agreement.Value Then
                lst = lst.Where(Function(p) p.portraitright_agreement = pr_agreement.Value).ToList
            End If
            'pr_num
            If Not String.IsNullOrEmpty(pr_num) Then
                lst = lst.Where(Function(p) (p.portraitright_num & "").ToUpper().Contains((pr_num & "").ToUpper())).ToList
            End If
            'order_num
            If Not String.IsNullOrEmpty(order_num) Then
                lst = lst.Where(Function(p) (p.order_num & "").ToUpper().Contains((order_num & "").ToUpper())).ToList
            End If

            rs.Tag = lst.OrderByDescending(Function(idx) idx.index_date).ToList()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwSearchIndexed_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwSearchIndexed.RunWorkerCompleted
        Me.BeginInvoke(Sub()

                           If e.Error Is Nothing Then
                               Try
                                   Dim rs As ReturnStatus = e.Result
                                   Dim lst As List(Of v_img_toc) = rs.Tag
                                   LoadListViewItems(lst)
                                   pb.Hide()
                               Catch ex As Exception
                                   pb.Hide()
                                   MessageBox.Show(ex.Message, "系統警告", MessageBoxButtons.OK)
                               End Try
                           Else
                               MessageBox.Show(e.Error.Message, "系統錯誤", MessageBoxButtons.OK)
                               pb.Hide()
                           End If
                       End Sub)
    End Sub



    Private Sub dtpPhotoTime_ValueChanged(sender As Object, e As EventArgs) Handles dtpPhotoTime.ValueChanged
        'btnFindIndexed.PerformClick()
    End Sub

    Dim lastMouseDown As Point? = Nothing
    Dim dragItem As UltraListViewItem = Nothing
    Dim dropItem As UltraListViewItem = Nothing

    Private Sub lvFileList_MouseDown(sender As Object, e As MouseEventArgs) Handles lvFileList.MouseDown
        If e.Button = Windows.Forms.MouseButtons.Right Then
            lvFileList.SelectedItems.Clear()
            Dim lv As UltraListView = sender
            If lv IsNot Nothing Then
                Dim itemAtPoint = lv.ItemFromPoint(e.Location)
                If itemAtPoint IsNot Nothing Then
                    Dim controlKeyDown As Boolean = ((Control.ModifierKeys & Keys.Control) = Keys.Control)
                    lvFileList.SelectedItems.Add(itemAtPoint, controlKeyDown = False)
                    'lvFileList.DoDragDrop(lvFileList.SelectedItems, DragDropEffects.Move)
                End If
            End If
        Else
            If e.Button = MouseButtons.Left Then
                lastMouseDown = e.Location
            Else
                lastMouseDown = Nothing
            End If
        End If
    End Sub

    Private Sub 編輯ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 編輯ToolStripMenuItem.Click
        If lvFileList.SelectedItems.Count > 0 Then
            lvFileList.SelectedItems(0).CheckState = CheckState.Checked
            Dim frm As New frmMultiImagePropertyEditor
            frm.lvFileList = lvFileList
            If frm.ShowDialog(Me) = DialogResult.OK Then

            End If

            'Dim selectedItem As UltraListViewItem = lvFileList.SelectedItems(0)
            'Dim frm As New frmImgPropertyEditor
            'frm.lvImg = lvFileList
            'frm.selectedListViewItem = selectedItem
            'frm.Show(Me)
        End If
    End Sub

    Private Sub 檢視圖片ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 檢視圖片ToolStripMenuItem.Click
        If lvFileList.SelectedItems.Count > 0 Then
            Dim f As FileInfo = lvFileList.SelectedItems(0).Tag
            Dim frm As New frmImageViewer(f)
            frm.Show(Me)
        End If
    End Sub

    Private Sub cnsListView_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cnsListView.Opening
        If lvFileList.SelectedItems.Count = 0 Then
            e.Cancel = True
        End If
        If My.Forms.PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Unindex) Then
            刪除圖檔ToolStripMenuItem.Enabled = True

            If Emp.Permission("IndexPhoto", Emp.enuPermissionType.enable_delete, False) Then
                刪除圖檔ToolStripMenuItem.Enabled = True
            Else
                刪除圖檔ToolStripMenuItem.Enabled = False
            End If
        Else
            刪除圖檔ToolStripMenuItem.Enabled = False
        End If
    End Sub

    Private Sub 刪除圖檔ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 刪除圖檔ToolStripMenuItem.Click
        If Not Emp.Permission("IndexPhoto", Emp.enuPermissionType.enable_delete, False) Then
            MessageBox.Show(LangTo("目前使用者無[刪除索引]的權限"), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
            Exit Sub
        End If

        If lvFileList.SelectedItems.Count > 0 Then
            Dim msg As String = "確定刪除此索引?" & vbCrLf & vbCrLf & "P.S. 引索移除後, 之前所有屬性將被刪除" & vbCrLf & "檔案將被移回[未索引]目錄"
            If MessageBox.Show(msg, "刪除警告", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                Dim selectedItem As UltraListViewItem = lvFileList.SelectedItems(0)
                Dim toc As v_img_toc = selectedItem.SubItems(0).Tag
                Dim lst As List(Of v_img_toc) = lvFileList.SelectedItems.Select(Function(p) CType(p.SubItems(0).Tag, v_img_toc)).ToList()
                If Not bwDeleteImage.IsBusy Then
                    pb.ShowLoadingBar("刪除圖檔中...")
                    bwDeleteImage.RunWorkerAsync(lst)
                End If
            End If
        End If
    End Sub

    Private Sub bwDeleteImage_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDeleteImage.DoWork
        Dim tocs As List(Of v_img_toc) = e.Argument
        Dim rs As New ReturnStatus
        rs.IsSuccess = True
        For Each toc In tocs
            rs = ImageController.instance.DeleteToc(toc.toc_id)
            If Not rs.IsSuccess Then
                Exit For
            End If
        Next
        e.Result = rs
    End Sub

    Private Sub bwDeleteImage_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDeleteImage.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            If lvFileList.SelectedItems.Count > 0 Then
                                For Each item In lvFileList.SelectedItems.ToList()
                                    Dim v_img As v_img_toc = item.SubItems(0).Tag
                                    If v_img IsNot Nothing Then
                                        IndexedFiles.Remove(v_img)
                                    End If
                                    lvFileList.Items.Remove(item)
                                Next
                                lvFileList.SelectedItems.Clear()
                                If lvFileList.Items.Count > 0 Then
                                    lvFileList.SelectedItems.Add(lvFileList.Items(0))
                                End If
                            End If
                            lblTotalFiles.Text = lvFileList.Items.Count
                            btnIndexed.Text = String.Format("已索引圖檔 [{0}]", IndexedFiles.Count)

                            If pnlContent.Controls.Count > 0 Then
                                For Each item In pnlContent.Controls
                                    If item.GetType() Is GetType(ucOneView) Then
                                        For Each uc In CType(item, ucOneView).tblPanel.Controls
                                            If uc.GetType() Is GetType(ucPhotoViewer) Then
                                                Dim fi = CType(uc, ucPhotoViewer).fi
                                                If fi.FullName.ToLower() = (rs.Tag & "").ToString().ToLower() Then
                                                    CType(item, ucOneView).tblPanel.Controls.Remove(uc)
                                                End If
                                            End If
                                        Next
                                    ElseIf item.GetType() Is GetType(ucTwoView) Then
                                        For Each uc In CType(item, ucTwoView).tblPanel.Controls
                                            If uc.GetType() Is GetType(ucPhotoViewer) Then
                                                Dim fi = CType(uc, ucPhotoViewer).fi
                                                If fi.FullName.ToLower() = (rs.Tag & "").ToString().ToLower() Then
                                                    CType(item, ucTwoView).tblPanel.Controls.Remove(uc)
                                                End If
                                            End If
                                        Next
                                    ElseIf item.GetType() Is GetType(ucThreeView) Then
                                        For Each uc In CType(item, ucThreeView).tblPanel.Controls
                                            If uc.GetType() Is GetType(ucPhotoViewer) Then
                                                Dim fi = CType(uc, ucPhotoViewer).fi
                                                If fi.FullName.ToLower() = (rs.Tag & "").ToString().ToLower() Then
                                                    CType(item, ucThreeView).tblPanel.Controls.Remove(uc)
                                                End If
                                            End If
                                        Next
                                    End If
                                Next
                            End If
                        Else
                            MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnMultiEdit_Click(sender As Object, e As EventArgs) Handles btnMultiEdit.Click
        If lvFileList.CheckedItems.Count > 0 Then
            Dim frm As New frmMultiImagePropertyEditor
            frm.lvFileList = lvFileList
            If frm.ShowDialog(Me) = DialogResult.OK Then

            End If
        End If
    End Sub

    Private Sub UltraButton5_Click(sender As Object, e As EventArgs) Handles UltraButton5.Click
        Dim frm As New Selectors.frmSelectTreatment
        Dim heal_detail_no As String = ""
        Dim heal_part_no As String = ""
        Dim heal_name As String = ""
        If frm.ShowDialog(Me) = DialogResult.OK Then
            If frm.detail_no IsNot Nothing Then
                heal_detail_no = frm.detail_no.heal_detail_no
                heal_name = String.Format("{0}/{1}/{2}/{3}", frm.master_no.item_name, frm.item_no.item_name, frm.part_no.item_name, frm.detail_no.detail_name)
            ElseIf frm.part_no IsNot Nothing Then
                heal_part_no = String.Format("{0}-{1}", frm.item_no.heal_item_no, frm.part_no.heal_part_no)
                heal_name = String.Format("{0}/{1}/{2}", frm.master_no.item_name, frm.item_no.item_name, frm.part_no.item_name)
            ElseIf frm.item_no IsNot Nothing Then
                heal_detail_no = frm.item_no.heal_item_no
                heal_name = String.Format("{0}/{1}", frm.master_no.item_name, frm.item_no.item_name)
            ElseIf frm.master_no IsNot Nothing Then
                heal_detail_no = frm.master_no.heal_no
                heal_name = String.Format("{0}", frm.master_no.item_name)
            End If
        End If
        txtHealDetailNo.Text = heal_name
        If Not String.IsNullOrEmpty(heal_detail_no) Then
            txtHealDetailNo.Tag = heal_detail_no
        Else
            txtHealDetailNo.Tag = Nothing
        End If

    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        txtCustID.Text = String.Empty
        txtCustID.Tag = Nothing
        txtCustName.Text = String.Empty
        txtCustName.Tag = Nothing
        txtName.Text = String.Empty
        txtDescription.Text = String.Empty
        txtDoctor.Text = String.Empty
        txtDoctor.Tag = Nothing
        cboPeriod.SelectedIndex = -1
        dtpPhotoTime.Value = Nothing
        txtHealDetailNo.Text = Nothing
        chkProfile.Checked = False
        chkDisplay.Checked = False
        dtpIndexDate.Value = Nothing
        txtBirthdayMonth.Text = String.Empty
        txtBirthdayDay.Text = String.Empty

        chkPR_Agreement.Checked = False
        txtPR_Num.Text = String.Empty
        txtOrderNum.Text = String.Empty
    End Sub

    Private Sub chkAll_CheckStateChanged(sender As Object, e As EventArgs) Handles chkAll.CheckStateChanged
        If chkAll.CheckState = CheckState.Checked Then
            For Each item In lvFileList.Items
                If Not item.Disposed Then
                    lvFileList.SelectedItems.Add(item)
                End If
            Next
        Else
            lvFileList.SelectedItems.Clear()
        End If
        lvFileList.Focus()
    End Sub

    Private Sub lvFileList_ItemSelectionChanged(sender As Object, e As ItemSelectionChangedEventArgs) Handles lvFileList.ItemSelectionChanged
        For Each item In lvFileList.CheckedItems.ToList()
            If Not item.Disposed Then
                item.CheckState = CheckState.Unchecked
            End If
        Next
        For Each item In lvFileList.SelectedItems
            If Not item.Disposed Then
                item.CheckState = CheckState.Checked
            End If
        Next


    End Sub

    Private Sub lvFileList_ToolTipDisplaying(sender As Object, e As ToolTipDisplayingEventArgs) Handles lvFileList.ToolTipDisplaying
        'Dim dc As v_img_toc = e.Item.SubItems(0).Tag
        'Dim msg As String = String.Format("客戶編號:{0}" & vbCrLf & "客戶姓名:{1}" & vbCrLf & "醫師:{2}" & vbCrLf & "手術前後:{3}", dc.cust_id, dc.cust_name, dc.doctor, dc.period)
        'e.ToolTipText = msg
    End Sub

    Private Sub lvFileList_MouseLeave(sender As Object, e As EventArgs) Handles lvFileList.MouseLeave

    End Sub

    Private Sub lvFileList_MouseLeaveElement(sender As Object, e As UIElementEventArgs) Handles lvFileList.MouseLeaveElement
        Try
            If e.Element.GetType() Is GetType(UltraListViewIconicImageAreaUIElement) Then
                'If UltraToolTipManager1.IsToolTipVisible(lvFileList) Then
                '    UltraToolTipManager1.HideToolTip()
                '    UltraToolTipManager1.SetUltraToolTip(lvFileList, Nothing)
                'End If
                ToolTip1.SetToolTip(lvFileList, Nothing)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub lvFileList_MouseEnterElement(sender As Object, e As Infragistics.Win.UIElementEventArgs) Handles lvFileList.MouseEnterElement
        Try
            If e.Element.GetType() Is GetType(UltraListViewIconicImageAreaUIElement) Then
                Dim itm As UltraListViewItem = e.Element.GetContext
                Dim dc As v_img_toc = itm.SubItems(0).Tag
                If dc IsNot Nothing Then
                    Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "索引屬性資訊", DefaultableBoolean.True)
                    ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                    'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                    ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                    Dim msg As String = String.Format("客戶姓名:{0}" _
                                                      & vbCrLf & "客戶編號:{1}" _
                                                      & vbCrLf & "生日:{2}" _
                                                      & vbCrLf & "醫師:{3}" _
                                                      & vbCrLf & "手術前後:{4}" _
                                                      & vbCrLf & "拍攝日期:{5}" _
                                                      & vbCrLf & "療程項目:{6}" _
                                                      & vbCrLf & "病歷照:{7}" _
                                                      & vbCrLf & "屒示:{8}" _
                                                      & vbCrLf & "索引日期:{9}" _
                                                      & vbCrLf & "肖像權編號:{10}" _
                                                      & vbCrLf & "關鍵字:{11}" _
                                                      & vbCrLf & "檔案名稱:{12}" _
                                                      , dc.cust_name _
                                                      , dc.cust_id _
                                                      , dc.cust_birthday _
                                                      , dc.doctor _
                                                      , dc.period _
                                                      , IIf(dc.create_date.HasValue, dc.create_date.Value.ToString("yyyy年MM月dd日"), "") _
                                                      , dc.heal_name _
                                                      , IIf(dc.profile, "已指定", "") _
                                                      , IIf(dc.display, "已指定", "") _
                                                      , IIf(dc.index_date.HasValue, dc.index_date.Value.ToString("yyyy年MM月dd日"), "") _
                                                      , dc.doc_name _
                                                      , dc.doc_descr _
                                                      , dc.file_name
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

    Private Sub UltraSplitter2_Click(sender As Object, e As EventArgs) Handles UltraSplitter2.Click

    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If lvFileList.SelectedItems.Count > 0 Then
            If Not PhotoMain.AuthenticateUNCPath(PhotoMain.UNCPathType.Index) Then
                MessageBox.Show("已索引目錄無法讀取或驗證失敗", My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim photoNames As String = ""
            For Each item In lvFileList.SelectedItems
                Dim vLoc As v_img_toc = item.SubItems(0).Tag
                If String.IsNullOrEmpty(photoNames) Then
                    photoNames = String.Format("{0}/{1}", vLoc.cust_name, vLoc.file_name)
                Else
                    photoNames &= "," & String.Format("{0}/{1}", vLoc.cust_name, vLoc.file_name)
                End If
            Next
            If Not String.IsNullOrEmpty(photoNames) Then
                Factory.LogPhotoAccess(photoNames)
            End If

            Dim frm As New frmExportPhoto
            frm.export_count = lvFileList.SelectedItems.Count
            If frm.ShowDialog(Me) = DialogResult.OK Then
                Dim exportPath As String = frm.ExportPath
                Dim hasMainFolder = frm.HasMainDirectory
                Dim hasCustomerFolder = frm.HasCustomerDirectory

                Dim frmProcess As New frmProcessExport
                frmProcess.HasMainFolder = hasMainFolder
                frmProcess.HasCustomerFolder = hasCustomerFolder
                frmProcess.ExportPath = exportPath
                Dim lst As List(Of v_img_toc) = lvFileList.SelectedItems.Select(Function(p) CType(p.SubItems(0).Tag, v_img_toc)).ToList

                frmProcess.ExportLit = lst
                If frmProcess.ShowDialog(Me) = DialogResult.OK Then
                    MessageBox.Show("檔案匯出完成", My.Resources.Language.SystemInfo, MessageBoxButtons.OK)
                Else
                    Factory.ShowBalloonTip("取消匯出")
                End If
            End If
        End If
    End Sub

    Private Sub chk1x_CheckedChanged(sender As Object, e As EventArgs) Handles chk1x.CheckedChanged
        If chk1x.Checked Then
            chk2x.Checked = False
            chk3x.Checked = False
            chk4x.Checked = False
            tblContent.RowCount = 1
            tblContent.ColumnCount = 1

            Me.tblContent.ColumnStyles.Clear()
            Me.tblContent.RowStyles.Clear()

            Dim styles As TableLayoutColumnStyleCollection = Me.tblContent.ColumnStyles
            Dim style As New System.Windows.Forms.ColumnStyle(SizeType.Percent)
            style.Width = 100
            styles.Add(style)

            Dim RowStyles As TableLayoutRowStyleCollection = Me.tblContent.RowStyles
            Dim rowstyle As New System.Windows.Forms.RowStyle(SizeType.Percent)
            rowstyle.Height = 100
            RowStyles.Add(rowstyle)

            Dim hasControl As Boolean = False
            For Each item In tblContent.Controls
                Dim cp = tblContent.GetCellPosition(item)
                Dim col = cp.Column
                Dim row = cp.Row
                If Not (col = 0 AndAlso row = 0) Then
                    tblContent.Controls.Remove(item)
                End If
            Next

            pnlPhotoContainer.Height = 485
        End If
    End Sub

    Private Sub chk2x_CheckedChanged(sender As Object, e As EventArgs) Handles chk2x.CheckedChanged
        If chk2x.Checked Then
            NextPicturePosition = enuPictionPosition.LeftPanel
            chk1x.Checked = False
            chk3x.Checked = False
            chk4x.Checked = False

            tblContent.RowCount = 1
            tblContent.ColumnCount = 2

            Dim styles As TableLayoutColumnStyleCollection = Me.tblContent.ColumnStyles
            styles.Clear()
            For i As Integer = 1 To 2
                Dim style As New System.Windows.Forms.ColumnStyle(SizeType.Percent)
                style.Width = 50
                styles.Add(style)
            Next

            Dim rowstyles As TableLayoutRowStyleCollection = Me.tblContent.RowStyles
            rowstyles.Clear()
            For i As Integer = 1 To 1
                Dim style As New System.Windows.Forms.RowStyle(SizeType.Percent)
                style.Height = 100
                rowstyles.Add(style)
            Next

            For Each item In tblContent.Controls
                Dim cp = tblContent.GetCellPosition(item)

                Dim col = cp.Column
                Dim row = cp.Row
                If Not ((col = 0 AndAlso row = 0) OrElse (col = 1 AndAlso row = 0)) Then
                    tblContent.Controls.Remove(item)
                End If
            Next

            pnlPhotoContainer.Height = 485
        End If
    End Sub

    Private Sub chk3x_CheckedChanged(sender As Object, e As EventArgs) Handles chk3x.CheckedChanged
        If chk3x.Checked Then
            NextPicturePosition = enuPictionPosition.LeftPanel
            chk1x.Checked = False
            chk2x.Checked = False
            chk4x.Checked = False

            tblContent.RowCount = 1
            tblContent.ColumnCount = 3

            Dim styles As TableLayoutColumnStyleCollection = Me.tblContent.ColumnStyles
            styles.Clear()
            For i As Integer = 1 To 3
                Dim style As New System.Windows.Forms.ColumnStyle(SizeType.Percent)
                If i = 1 Then
                    style.Width = 34
                Else
                    style.Width = 33
                End If
                styles.Add(style)

            Next

            Dim rowstyles As TableLayoutRowStyleCollection = Me.tblContent.RowStyles
            rowstyles.Clear()
            For i As Integer = 1 To 1
                Dim style As New System.Windows.Forms.RowStyle(SizeType.Percent)
                style.Height = 100
                rowstyles.Add(style)
            Next

            Dim hasDownLeftPicture As Boolean = False
            For Each item In tblContent.Controls
                Dim cp = tblContent.GetCellPosition(item)

                Dim col = cp.Column
                Dim row = cp.Row
                If (col = 0 AndAlso row = 1) Then
                    hasDownLeftPicture = True
                    cp.Column = 2
                    cp.Row = 0
                    tblContent.SetCellPosition(item, cp)
                ElseIf (col = 1 AndAlso row = 1) Then
                    If Not hasDownLeftPicture Then
                        cp.Column = 2
                        cp.Row = 0
                        tblContent.SetCellPosition(item, cp)
                    Else
                        tblContent.Controls.Remove(item)
                    End If
                End If
            Next

            pnlPhotoContainer.Height = 485
        End If
    End Sub

    Private Sub chk4x_CheckedChanged_1(sender As Object, e As EventArgs) Handles chk4x.CheckedChanged
        If chk4x.Checked Then
            NextPicturePosition = enuPictionPosition.TopLeftPanel
            chk1x.Checked = False
            chk2x.Checked = False
            chk3x.Checked = False

            tblContent.RowCount = 2
            tblContent.ColumnCount = 2

            Dim ColumnStyles As TableLayoutColumnStyleCollection = Me.tblContent.ColumnStyles
            ColumnStyles.Clear()

            For i As Integer = 1 To 2
                Dim style As New System.Windows.Forms.ColumnStyle(SizeType.Percent)
                If i = 1 Then
                    style.Width = 50
                Else
                    style.Width = 50
                End If
                ColumnStyles.Add(style)
            Next

            Dim RowStyles As TableLayoutRowStyleCollection = Me.tblContent.RowStyles
            RowStyles.Clear()

            For i As Integer = 1 To 2
                Dim style As New System.Windows.Forms.RowStyle(SizeType.Percent)
                style.Height = 50
                RowStyles.Add(style)
            Next

            For Each item In tblContent.Controls
                Dim cp = tblContent.GetCellPosition(item)
                If cp.Row = 0 AndAlso cp.Column = 2 Then
                    cp.Column = 0
                    cp.Row = 1
                    tblContent.SetCellPosition(item, cp)
                End If
            Next
            pnlPhotoContainer.Height = 550
        End If
    End Sub

    Private Sub lvFileList_MouseMove(sender As Object, e As MouseEventArgs) Handles lvFileList.MouseMove
        If e.Button = Windows.Forms.MouseButtons.Left Then
            If lastMouseDown.HasValue Then
                Dim listView As UltraListView = sender

                Dim dragSize As Size = SystemInformation.DragSize
                Dim dragRect As Rectangle = New Rectangle(lastMouseDown.Value, dragSize)
                dragRect.X -= dragSize.Width / 2
                dragRect.Y -= dragSize.Height / 2

                If dragRect.Contains(e.Location) Then
                    Dim itemAtPoint As UltraListViewItem = listView.ItemFromPoint(e.Location)

                    If itemAtPoint IsNot Nothing Then
                        lastMouseDown = Nothing
                        dragItem = itemAtPoint
                        Dim dragItems = lvFileList.SelectedItems
                        listView.DoDragDrop(dragItems, DragDropEffects.Move)


                        'If chk1x.Checked Then
                        '    Dim ctrl = tblContent.GetControlFromPosition(0, 0)
                        '    If ctrl Is Nothing Then
                        '        ctrl = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl, 0, 0)
                        '    End If
                        'ElseIf chk2x.Checked Then
                        '    Dim ctrl = tblContent.GetControlFromPosition(0, 0)
                        '    If ctrl Is Nothing Then
                        '        ctrl = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl, 0, 0)
                        '    End If
                        '    Dim ctrl_1 = tblContent.GetControlFromPosition(1, 0)
                        '    If ctrl_1 Is Nothing Then
                        '        ctrl_1 = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl_1, 1, 0)
                        '    End If
                        'ElseIf chk3x.Checked Then
                        '    Dim ctrl = tblContent.GetControlFromPosition(0, 0)
                        '    If ctrl Is Nothing Then
                        '        ctrl = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl, 0, 0)
                        '    End If
                        '    Dim ctrl_1 = tblContent.GetControlFromPosition(1, 0)
                        '    If ctrl_1 Is Nothing Then
                        '        ctrl_1 = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl_1, 1, 0)
                        '    End If
                        '    Dim ctrl_2 = tblContent.GetControlFromPosition(2, 0)
                        '    If ctrl_2 Is Nothing Then
                        '        ctrl_2 = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl_2, 2, 0)
                        '    End If
                        'ElseIf chk4x.Checked Then
                        '    Dim ctrl = tblContent.GetControlFromPosition(0, 0)
                        '    If ctrl Is Nothing Then
                        '        ctrl = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl, 0, 0)
                        '    End If
                        '    Dim ctrl_1 = tblContent.GetControlFromPosition(1, 0)
                        '    If ctrl_1 Is Nothing Then
                        '        ctrl_1 = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl_1, 1, 0)
                        '    End If
                        '    Dim ctrl_2 = tblContent.GetControlFromPosition(0, 1)
                        '    If ctrl_2 Is Nothing Then
                        '        ctrl_2 = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl_2, 0, 1)
                        '    End If
                        '    Dim ctrl_3 = tblContent.GetControlFromPosition(1, 1)
                        '    If ctrl_3 Is Nothing Then
                        '        ctrl_3 = New Panel() With {.Dock = DockStyle.Fill}
                        '        tblContent.Controls.Add(ctrl_3, 1, 1)
                        '    End If
                        'End If
                    End If
                End If
            End If
        End If

    End Sub

    Private Sub lvFileList_DragOver(sender As Object, e As DragEventArgs) Handles lvFileList.DragOver
        Dim SelRows As SelectedRowsCollection = e.Data.GetData(GetType(SelectedRowsCollection))
        If SelRows.Count > 0 Then
            e.Effect = DragDropEffects.Move
            'If SelRows(0).Tag.GetType Is GetType(ListViewItem) Then
            '    e.Effect = DragDropEffects.None
            'Else
            '    e.Effect = DragDropEffects.Move
            'End If
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Dim lastCellPosition As TableLayoutPanelCellPosition = Nothing
    Private Sub TableLayoutPanel1_DragOver(sender As Object, e As DragEventArgs) Handles tblContent.DragOver
        Dim SelItemss As UltraListViewSelectedItemsCollection = e.Data.GetData(GetType(UltraListViewSelectedItemsCollection))
        'Dim SelImage As UltraPictureBox = e.Data.GetData(GetType(UltraPictureBox))
        If SelItemss IsNot Nothing AndAlso SelItemss.Count > 0 Then
            e.Effect = DragDropEffects.Move
            'Dim chd = tblContent.GetChildAtPoint(New Point(e.X, e.Y))
            'If chd IsNot Nothing Then
            '    Dim intCol = tblContent.GetColumn(chd)
            '    Dim intRow = tblContent.GetRow(chd)
            '    Dim lastCellPosition As New TableLayoutPanelCellPosition(intCol, intRow)
            'End If
            'ElseIf SelImage IsNot Nothing Then
            '    e.Effect = DragDropEffects.Move
            '    Dim chd = tblContent.GetChildAtPoint(New Point(e.X, e.Y))
            '    If chd IsNot Nothing Then
            '        Dim intCol = tblContent.GetColumn(chd)
            '        Dim intRow = tblContent.GetRow(chd)
            '        Dim lastCellPosition As New TableLayoutPanelCellPosition(intCol, intRow)
            '    End If
        Else
            e.Effect = DragDropEffects.None
            lastCellPosition = Nothing
        End If
    End Sub

    Private Sub txtName_MouseMove(sender As Object, e As MouseEventArgs) Handles txtName.MouseMove

    End Sub

    Enum enuPlaceLocation
        LeftPanel
        RightPanel
    End Enum

    Dim placeLocation As enuPlaceLocation = enuPlaceLocation.LeftPanel

    Dim ucLeft As ucPhotoViewer = Nothing
    Dim ucRight As ucPhotoViewer = Nothing
    Sub AddImageToTableLayout(file_path As String, column As Integer, row As Integer)
        Dim fi As New FileInfo(file_path)

        Dim uc As ucPhotoViewer = tblContent.GetControlFromPosition(column, row)
        If uc IsNot Nothing Then
            'If uc.pbxImage.Image IsNot Nothing Then
            '    CType(uc.pbxImage.Image, Image).Dispose()
            '    'uc.pbxImage.Dispose()
            'End If
            uc.Dispose()
            uc = Nothing
        End If
        uc = New ucPhotoViewer(fi)
        uc.Dock = DockStyle.Fill
        uc.Anchor = AnchorStyles.None
        uc.Width = tblContent.Width
        uc.Height = tblContent.Height
        uc.pbxImage.AllowDrop = True
        AddHandler uc.DragDrop, AddressOf ucPhotoViewer_DragDrop


        AddHandler uc.pbxImage.MouseDown, Sub(sender1 As Object, e1 As MouseEventArgs)
                                              If e1.Button = MouseButtons.Left Then
                                                  lastMouseDown = e1.Location
                                              Else
                                                  lastMouseDown = Nothing
                                              End If
                                          End Sub


        AddHandler uc.DragOver, AddressOf ucPhotoViewer_DragOver
        AddHandler uc.pbxImage.MouseMove, AddressOf pbxImage_MouseMove
        AddHandler uc.pbxImage.DragDrop, AddressOf ucPhotoViewerPictureBox_DragDrop

        AddHandler uc.pbxImage.DragOver, Sub(sender1 As Object, e1 As DragEventArgs)
                                             Dim SelItems As UltraListViewSelectedItemsCollection = e1.Data.GetData(GetType(UltraListViewSelectedItemsCollection))
                                             If SelItems IsNot Nothing AndAlso SelItems.Count = 1 Then
                                                 e1.Effect = DragDropEffects.All
                                             Else
                                                 e1.Effect = DragDropEffects.None
                                             End If

                                         End Sub

        tblContent.Controls.Add(uc, column, row)

        For Each item As Control In tblContent.Controls
            item.Dock = DockStyle.Fill
        Next
    End Sub

    Sub ucPhotoViewer_DragOver(sender As Object, e As DragEventArgs) Handles Panel8.DragOver
        'Dim uc As ucPhotoViewer = sender
        'Dim SelItems As UltraListViewSelectedItemsCollection = e.Data.GetData(GetType(UltraListViewSelectedItemsCollection))
        'If SelItems IsNot Nothing Then
        '    e.Effect = DragDropEffects.All
        'End If
        e.Effect = DragDropEffects.None
    End Sub
    Sub ucPhotoViewer_DragDrop(sender As Object, e As DragEventArgs)
        Dim SelItems As UltraListViewSelectedItemsCollection = e.Data.GetData(GetType(UltraListViewSelectedItemsCollection))
        If SelItems IsNot Nothing Then

        End If
    End Sub

    Sub ucPhotoViewerPictureBox_DragDrop(sender As Object, e As DragEventArgs)
        Dim SelItems As UltraListViewSelectedItemsCollection = e.Data.GetData(GetType(UltraListViewSelectedItemsCollection))
        If SelItems IsNot Nothing Then
            Dim toc As v_img_toc = SelItems(0).SubItems(0).Tag
            Dim filePath As String = toc.full_name
            Dim fi As New FileInfo(filePath)
            Dim uc As ucPhotoViewer = CType(sender, UltraPictureBox).GetContainerControl
            uc.RefreshImage(fi)
        End If
    End Sub

    Private Sub pbxImage_MouseMove(sender As Object, e As MouseEventArgs)
        If e.Button = Windows.Forms.MouseButtons.Left Then
            If lastMouseDown.HasValue Then
                Dim pbx As UltraPictureBox = sender
                Dim dragSize As Size = SystemInformation.DragSize
                Dim dragRect As Rectangle = New Rectangle(lastMouseDown.Value, dragSize)
                dragRect.X -= dragSize.Width / 2
                dragRect.Y -= dragSize.Height / 2

                If dragRect.Contains(e.Location) AndAlso pbx IsNot Nothing Then
                    lastMouseDown = Nothing
                    dragImageItem = pbx
                    tblContent.DoDragDrop(dragImageItem, DragDropEffects.Move)
                End If
            End If
        End If
    End Sub


    Private Sub btnFullScreen_Click(sender As Object, e As EventArgs) Handles btnFullScreen.Click
        Dim frm As New frmFullScreen
        Dim tblClone As New TableLayoutPanel

        If tblContent.Controls.Count = 0 Then
            MessageBox.Show(LangTo("必須先載入圖檔到顯示區"), My.Resources.Language.SystemInfo, MessageBoxButtons.OK)
            Exit Sub
        End If
        tblClone.Dock = DockStyle.Fill
        frm.pnlContent.Controls.Add(tblClone)

        tblClone.ColumnStyles.Clear()
        tblClone.RowStyles.Clear()
        tblClone.CellBorderStyle = TableLayoutPanelCellBorderStyle.InsetDouble
        For Each item In tblContent.ColumnStyles
            Dim newStyle = New System.Windows.Forms.ColumnStyle(SizeType.Percent)
            newStyle.Width = item.Width
            tblClone.ColumnStyles.Add(newStyle)
        Next
        For Each item In tblContent.RowStyles
            Dim newStyle = New System.Windows.Forms.RowStyle(SizeType.Percent)
            newStyle.Height = item.Height
            tblClone.RowStyles.Add(newStyle)
        Next

        For Each item As ucPhotoViewer In tblContent.Controls
            Dim cp = tblContent.GetCellPosition(item)
            Dim col = cp.Column
            Dim row = cp.Row

            Dim uc = New ucPhotoViewer(item.fi)

            If chk4x.Checked AndAlso col = 2 Then
                cp.Column = 0
                cp.Row = 1
                col = 0
                row = 1
            End If
            tblClone.Controls.Add(uc, col, row)
            uc.Dock = DockStyle.Fill
            uc.Anchor = AnchorStyles.None
            uc.Dock = DockStyle.Fill
        Next
        frm.TopMost = True
        frm.ShowDialog(Me)
        frm.Dispose()
        frm = Nothing
    End Sub

    Dim dragImageItem As UltraPictureBox = Nothing

    Private Sub Panel8_DragOver(sender As Object, e As DragEventArgs) Handles Panel8.DragOver
        Dim SelItem As UltraPictureBox = e.Data.GetData(GetType(UltraPictureBox))
        If SelItem IsNot Nothing Then
            e.Effect = DragDropEffects.Move
        End If
    End Sub

    Private Sub Panel8_DragDrop(sender As Object, e As DragEventArgs) Handles Panel8.DragDrop
        Dim SelItem As UltraPictureBox = e.Data.GetData(GetType(UltraPictureBox))
        If SelItem IsNot Nothing Then
            Dim uc As ucPhotoViewer = SelItem.GetContainerControl
            tblContent.Controls.Remove(uc)
        End If
    End Sub

    Dim dropPosition As Point = Nothing
    Private Sub tblContent_MouseUp(sender As Object, e As MouseEventArgs) Handles tblContent.MouseUp

    End Sub

    Private Sub tblContent_DragDrop(sender As Object, e As DragEventArgs) Handles tblContent.DragDrop
        Dim SelItems As UltraListViewSelectedItemsCollection = e.Data.GetData(GetType(UltraListViewSelectedItemsCollection))
        'Dim SelImage As UltraPictureBox = e.Data.GetData(GetType(UltraPictureBox))
        If SelItems IsNot Nothing AndAlso SelItems.Count > 0 Then
            Dim selectedCount As Integer = SelItems.Count
            If selectedCount > 4 Then
                selectedCount = 4
            End If
            If chk1x.Checked AndAlso selectedCount > 1 Then
                Select Case selectedCount
                    Case 2
                        chk2x.Checked = True
                    Case 3
                        chk3x.Checked = True
                    Case 4
                        chk4x.Checked = True
                End Select
            ElseIf chk2x.Checked AndAlso selectedCount > 2 Then
                Select Case selectedCount
                    Case 3
                        chk3x.Checked = True
                    Case 4
                        chk4x.Checked = True
                End Select
            ElseIf chk3x.Checked AndAlso selectedCount > 3 Then
                chk4x.Checked = True
            End If

            Dim existingControl = tblContent.GetChildAtPoint(New Point(e.X, e.Y))
            Dim existingCellPosition As TableLayoutPanelCellPosition = Nothing
            If existingControl IsNot Nothing Then
                existingCellPosition = tblContent.GetCellPosition(existingControl)
            End If
            Dim i As Integer = 0
            For Each item In SelItems
                i += 1

                Dim v_toc As v_img_toc = item.SubItems(0).Tag
                Dim filePath As String = v_toc.full_name
                If chk1x.Checked Then
                    AddImageToTableLayout(filePath, 0, 0)
                ElseIf chk2x.Checked Then
                    Dim ctrl = tblContent.GetControlFromPosition(0, 0)
                    Dim ctrl_1 = tblContent.GetControlFromPosition(1, 0)
                    If ctrl Is Nothing _
                        OrElse ctrl_1 Is Nothing Then
                        If ctrl Is Nothing Then
                            AddImageToTableLayout(filePath, 0, 0)
                        ElseIf ctrl_1 Is Nothing Then
                            AddImageToTableLayout(filePath, 1, 0)
                        End If
                    Else
                        Select Case NextPosition
                            Case enuPictionPosition.LeftPanel
                                AddImageToTableLayout(filePath, 0, 0)
                                NextPosition = enuPictionPosition.RightPanel
                            Case enuPictionPosition.RightPanel
                                AddImageToTableLayout(filePath, 1, 0)
                                NextPosition = enuPictionPosition.LeftPanel
                        End Select
                    End If
                    If i >= 2 Then
                        Exit For
                    End If
                ElseIf chk3x.Checked Then
                    Dim ctrl = tblContent.GetControlFromPosition(0, 0)
                    Dim ctrl_1 = tblContent.GetControlFromPosition(1, 0)
                    Dim ctrl_2 = tblContent.GetControlFromPosition(2, 0)
                    If ctrl Is Nothing _
                        OrElse ctrl_1 Is Nothing _
                        OrElse ctrl_2 Is Nothing Then
                        If ctrl Is Nothing Then
                            AddImageToTableLayout(filePath, 0, 0)
                        ElseIf ctrl_1 Is Nothing Then
                            AddImageToTableLayout(filePath, 1, 0)
                        ElseIf ctrl_2 Is Nothing Then
                            AddImageToTableLayout(filePath, 2, 0)
                        End If
                    Else
                        Select Case NextPosition
                            Case enuPictionPosition.LeftPanel
                                AddImageToTableLayout(filePath, 0, 0)
                                NextPosition = enuPictionPosition.MiddlePanel
                            Case enuPictionPosition.MiddlePanel
                                AddImageToTableLayout(filePath, 1, 0)
                                NextPosition = enuPictionPosition.RightPanel
                            Case enuPictionPosition.RightPanel
                                AddImageToTableLayout(filePath, 2, 0)
                                NextPosition = enuPictionPosition.LeftPanel
                        End Select
                    End If
                    If i >= 3 Then
                        Exit For
                    End If
                ElseIf chk4x.Checked Then
                    Dim ctrl = tblContent.GetControlFromPosition(0, 0)
                    Dim ctrl_1 = tblContent.GetControlFromPosition(1, 0)
                    Dim ctrl_2 = tblContent.GetControlFromPosition(0, 1)
                    Dim ctrl_3 = tblContent.GetControlFromPosition(1, 1)
                    If ctrl Is Nothing OrElse ctrl_1 Is Nothing OrElse ctrl_2 Is Nothing OrElse ctrl_3 Is Nothing Then
                        If ctrl Is Nothing Then
                            AddImageToTableLayout(filePath, 0, 0)
                        ElseIf ctrl_1 Is Nothing Then
                            AddImageToTableLayout(filePath, 1, 0)
                        ElseIf ctrl_2 Is Nothing Then
                            AddImageToTableLayout(filePath, 0, 1)
                        ElseIf ctrl_3 Is Nothing Then
                            AddImageToTableLayout(filePath, 1, 1)
                        End If
                    Else
                        Select Case NextPosition
                            Case enuPictionPosition.TopLeftPanel
                                AddImageToTableLayout(filePath, 0, 0)
                                NextPosition = enuPictionPosition.TopRightPanel
                            Case enuPictionPosition.TopRightPanel
                                AddImageToTableLayout(filePath, 1, 0)
                                NextPosition = enuPictionPosition.DownLeftPanel
                            Case enuPictionPosition.DownLeftPanel
                                AddImageToTableLayout(filePath, 0, 1)
                                NextPosition = enuPictionPosition.DownRightPanel
                            Case enuPictionPosition.DownRightPanel
                                AddImageToTableLayout(filePath, 1, 1)
                                NextPosition = enuPictionPosition.TopLeftPanel
                            Case Else
                                AddImageToTableLayout(filePath, 0, 0)
                                NextPosition = enuPictionPosition.TopRightPanel
                        End Select
                    End If
                    If i >= 4 Then
                        Exit For
                    End If
                End If
            Next



            'If e.Effect = DragDropEffects.Move Then
            '    Dim clientPoint As Point = Parent.PointToClient(New Point(e.X, e.Y))
            '    Dim ChildControl As Control = ParentControl.GetChildAtPoint(clientPoint)
            '    Dim ControlPosition As TableLayoutPanelCellPosition = ParentControl.GetCellPosition(ChildControl)
            '    columnp = ParentControl.GetColumn(ChildControl)
            '    rowp = ParentControl.GetRow(ChildControl)

            '    MessageBox.Show(String.Format("row:{0}, column:{1}", columnp, rowp))

            '    'ParentControl.Controls.Remove(Me)
            '    'Dim snapshotcontrol As Control = New customLabel
            '    'snapshotcontrol.Dock = DockStyle.Fill
            '    'columnp2 = ParentControl.GetColumn(snapshotcontrol)
            '    'rowp2 = ParentControl.GetRow(snapshotcontrol)
            '    'ParentControl.Controls.Add(snapshotcontrol, columnp, rowp)
            '    'ParentControl.SetColumnSpan(snapshotcontrol, 1)
            'End If
            'ElseIf SelImage IsNot Nothing Then


        End If








    End Sub

    Private Sub tblContent_MouseMove(sender As Object, e As MouseEventArgs) Handles tblContent.MouseMove
        If e.Button = Windows.Forms.MouseButtons.Left Then
            dropPosition = e.Location
        End If
    End Sub

    Public Function GetCellPosotion(p As Point) As TableLayoutPanelCellPosition
        Dim pos As TableLayoutPanelCellPosition = New TableLayoutPanelCellPosition(0, 0)
        Dim panel = tblContent
        Dim size As Size = panel.Size
        Dim cellAutoSize As SizeF = New SizeF(size.Width / panel.ColumnCount, size.Height / panel.RowCount)

        Dim y As Double = 0
        For i As Integer = 0 To panel.RowCount - 1
            Dim type As SizeType = panel.RowStyles(i).SizeType
            Dim height As Double = panel.RowStyles(i).Height
            Select Case type
                Case SizeType.Absolute
                    y += height
                Case SizeType.Percent
                    y += height / 100 * size.Height
                Case SizeType.AutoSize
                    y += cellAutoSize.Height
            End Select
            If y > p.Y Then
                pos.Row = i
                Exit For
            End If
        Next

        Dim x As Double = 0
        For i As Integer = 0 To panel.ColumnCount - 1

            Dim type As SizeType = panel.ColumnStyles(i).SizeType
            Dim width As Double = panel.ColumnStyles(i).Width
            Select Case type
                Case SizeType.Absolute
                    x += width
                Case SizeType.Percent
                    x += width / 100 * size.Width
                Case SizeType.AutoSize
                    x += cellAutoSize.Width
            End Select

            If x > p.X Then
                pos.Column = i
                Exit For
            End If
        Next
        Return pos
    End Function

    Private Sub UltraLabel18_DragDrop(sender As Object, e As DragEventArgs) Handles UltraLabel18.DragDrop
        Dim SelItem As UltraPictureBox = e.Data.GetData(GetType(UltraPictureBox))
        If SelItem IsNot Nothing Then
            Dim uc As ucPhotoViewer = SelItem.GetContainerControl
            'If uc.pbxImage.Image IsNot Nothing Then
            '    CType(uc.pbxImage.Image, Image).Dispose()
            '    uc.pbxImage.Image = Nothing
            'End If
            tblContent.Controls.Remove(uc)
            uc.Dispose()
            uc = Nothing
        End If
    End Sub

    Private Sub UltraLabel18_DragOver(sender As Object, e As DragEventArgs) Handles UltraLabel18.DragOver
        Dim SelItem As UltraPictureBox = e.Data.GetData(GetType(UltraPictureBox))
        If SelItem IsNot Nothing Then
            e.Effect = DragDropEffects.Move
        End If
    End Sub

    Private Sub btnListFullScreen_Click(sender As Object, e As EventArgs) Handles btnListFullScreen.Click
        Dim frm As New frmFullScreen
        Dim tblClone As New TableLayoutPanel
        Dim image_count As Integer = lvFileList.CheckedItems.Count
        If image_count = 0 Then
            MessageBox.Show(LangTo("必須先由清單選取圖檔"), My.Resources.Language.SystemInfo, MessageBoxButtons.OK)
            Exit Sub
            Exit Sub
        End If
        If image_count > 4 Then
            image_count = 4
        End If

        tblClone.Dock = DockStyle.Fill
        frm.pnlContent.Controls.Add(tblClone)

        tblClone.ColumnStyles.Clear()
        tblClone.RowStyles.Clear()
        tblClone.CellBorderStyle = TableLayoutPanelCellBorderStyle.InsetDouble

        Select Case image_count
            Case 1
            Case 2
            Case 3
            Case 4
        End Select

        For i As Integer = 1 To image_count
            If image_count = 4 AndAlso i > 2 Then
                Exit For
            End If
            Dim newStyle = New System.Windows.Forms.ColumnStyle(SizeType.Percent)
            Select Case image_count
                Case 1
                    newStyle.Width = 100
                Case 2, 4
                    newStyle.Width = 50
                Case 3
                    If i = 1 Then
                        newStyle.Width = 34
                    Else
                        newStyle.Width = 33
                    End If
            End Select

            tblClone.ColumnStyles.Add(newStyle)
        Next
        For i As Integer = 1 To 2
            If image_count < 4 AndAlso i > 1 Then
                Exit For
            End If
            Dim newStyle = New System.Windows.Forms.RowStyle(SizeType.Percent)
            If image_count = 4 Then
                newStyle.Height = 50
            Else
                newStyle.Height = 100
            End If
            tblClone.RowStyles.Add(newStyle)
        Next

        For i As Integer = 0 To lvFileList.CheckedItems.Count - 1
            Dim item As UltraListViewItem = lvFileList.CheckedItems(i)
            Dim col As Integer
            Dim row As Integer

            Dim toc As v_img_toc = item.SubItems(0).Tag
            Dim path As String = toc.full_name
            Dim fi As New FileInfo(path)
            Dim uc = New ucPhotoViewer(fi)

            Select Case i + 1
                Case 1
                    col = 0
                    row = 0
                Case 2
                    col = 1
                    row = 0
                Case 3
                    If image_count = 3 Then
                        col = 2
                        row = 0
                    ElseIf image_count = 4 Then
                        col = 0
                        row = 1
                    End If
                Case 4
                    col = 1
                    row = 1
            End Select

            tblClone.Controls.Add(uc, col, row)
            uc.Dock = DockStyle.Fill
            uc.Anchor = AnchorStyles.None
            uc.Dock = DockStyle.Fill
        Next
        frm.TopMost = True
        frm.ShowDialog(Me)
        frm.Dispose()
        frm = Nothing
    End Sub
End Class
