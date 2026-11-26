Imports System.IO
Imports Infragistics.Win.UltraWinListView
Imports Infragistics.Win.UltraMessageBox
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.Misc

Public Class ucUnindexPhotos
    Private _ParentForm As Form
    Public Property ParentControl() As Form
        Get
            Return _ParentForm
        End Get
        Set(ByVal value As Form)
            _ParentForm = value
        End Set
    End Property

    Dim pb As BeautyBase.LoadingData = New BeautyBase.LoadingData
    'Implements pb
    Private Sub btnFindUnindex_Click(sender As Object, e As EventArgs) Handles btnFindUnindex.Click
        If Not bwLoadUnindex.IsBusy Then
            Try
                pb.ShowLoadingBar("未索引檔案搜尋中...")
                bwLoadUnindex.RunWorkerAsync()
            Catch ex As Exception

            End Try

        End If
    End Sub

    Private Sub bwLoadUnindex_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadUnindex.DoWork
        Dim rs As New ReturnStatus
        Try
            rs.tag = ImageController.instance.SearchUnindexFiles()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwLoadUnindex_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadUnindex.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            If e.Error Is Nothing Then
                                SearchUnindexBackToMain(e.Result)
                            Else
                                MessageBox.Show(e.Error.Message, "系統警告", MessageBoxButtons.OK)
                            End If

                        End Sub)
        Else
            If e.Error Is Nothing Then
                SearchUnindexBackToMain(e.Result)
            Else
                MessageBox.Show(e.Error.Message, "系統警告", MessageBoxButtons.OK)
            End If
        End If
    End Sub

    Sub SearchUnindexBackToMain(rs As ReturnStatus)
        If rs.IsSuccess Then
            Dim lst As List(Of FileInfo) = rs.tag
            lvFileList.Items.Clear()
            lvFileList.Update()
            Dim extnames() As String = {".png", ".gif", ".jpg", ".bmp"}
            Dim fileIndex As Integer = 0
            For Each f In lst
                fileIndex += 1

                Dim ext_name As String = (f.Extension & "").Trim().ToLower()
                If Not extnames.Contains(ext_name) Then
                    Continue For
                End If
                Dim sItems As New List(Of UltraListViewSubItem)
                Dim lvItem = lvFileList.Items.Add(Nothing, f.Name)
                Dim dirName As String = f.DirectoryName
                lvItem.SubItems("DirName").Value = dirName
                lvItem.SubItems("FileSize").Value = Math.Round(f.Length / 1024, 0)
                lvItem.SubItems("CreateTime").Value = f.CreationTime
                lvItem.Tag = f

                lvItem.Appearance.Image = Image.FromFile(f.FullName).GetThumbnailImage(240, 180, Nothing, Nothing)

                'lvFileList.Update()
                pb.ShowLoadingBar(String.Format("未索引檔案搜尋中 ({0})...", lvFileList.Items.Count))
            Next
            Factory.ShowBalloonTip("未索引圖片檔載入完成" & vbCrLf & String.Format("共載入 {0} 檔案", lvFileList.Items.Count))
            pb.Hide()
        Else
            pb.Hide()
            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
        End If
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
        lvFileList.View = UltraListViewStyle.Thumbnails
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnDetail.Click
        lvFileList.View = UltraListViewStyle.Details
    End Sub

    Private Sub btnIcon_Click(sender As Object, e As EventArgs) Handles btnIcon.Click
        lvFileList.View = UltraListViewStyle.Icons
    End Sub

    Private Sub lvFileList_ItemSelectionChanging(sender As Object, e As ItemSelectionChangingEventArgs) Handles lvFileList.ItemSelectionChanging
        If e.SelectedItems.Count > 0 Then
            Dim f As FileInfo = e.SelectedItems(0).Tag
            lblSelectedFileName.Text = f.Name
            pbxSelected.Image = e.SelectedItems(0).Appearance.Image
            btnIndex.Enabled = False
            pbxSelected.Tag = e.SelectedItems(0)
            chkSelected.Checked = (e.SelectedItems(0).CheckState = CheckState.Checked)

            If e.SelectedItems(0).SubItems(0).Tag Is Nothing Then
                Dim toc As New img_toc
                toc.source_file_name = f.Name
                toc.source_directory_path = e.SelectedItems(0).SubItems("DirName").Text
                toc.file_size = Math.Round(f.Length / 1024, 0)
                toc.file_type = f.Extension
                toc.create_date = e.SelectedItems(0).SubItems("CreateTime").Text
                If CurrentUser.instance.LoginInfo IsNot Nothing Then
                    toc.create_name = CurrentUser.instance.LoginInfo.emp_name
                Else
                    toc.create_name = "Admin"
                End If

                e.SelectedItems(0).SubItems(0).Tag = toc
                AddHandler toc.PropertyChanged, AddressOf OnPropertyChanged
            End If
            LoadProperties()

        End If
    End Sub

    Sub OnPropertyChanged(sender As Object, e As System.ComponentModel.PropertyChangedEventArgs)
        Select Case e.PropertyName

        End Select
        chkSelected.Checked = True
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
        dtpBirthday.DataBindings.Clear()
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
        dtpBirthday.DataBindings.Add("Value", toc, "cust_birthday", True, DataSourceUpdateMode.OnPropertyChanged)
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

    Private Sub ucUnindexPhotos_Load(sender As Object, e As EventArgs) Handles Me.Load
        ParentControl.Text = String.Format("圖片管理系統 - [{0}]", "未索引圖檔匯入")
        btnFindUnindex.PerformClick()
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
                    Dim msg As String = ""

                    If lvFileList.SelectedItems.Count > 1 Then
                        msg = String.Format("確定刪除 {0} 個圖檔?", lvFileList.SelectedItems.Count)
                    Else
                        Dim f As FileInfo
                        f = lvFileList.SelectedItems(0).Tag
                        msg = String.Format("確定刪除此圖檔 [{0}]?", f.Name)
                    End If
                    Dim caption As String = "警告: 此圖檔將永久被移除"

                    Dim mbxInfo As New UltraMessageBoxInfo(MessageBoxStyle.Default, Me, msg, caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, Infragistics.Win.DefaultableBoolean.Default)
                    If UltraMessageBoxManager1.ShowMessageBox(mbxInfo) = DialogResult.Cancel Then
                        Exit Sub
                    End If

                    If Not bwDeleteFile.IsBusy Then
                        pb.ShowLoadingBar("刪檔案中...")
                        bwDeleteFile.RunWorkerAsync(lvFileList.SelectedItems)
                    End If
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
        If lvFileList.SelectedItems.Count > 0 Then
            pnlFileProperty.Enabled = True
        Else
            pnlFileProperty.Enabled = False
        End If
        lblTotalFiles.Text = lvFileList.Items.Count

        If lvFileList.CheckedItems.Count > 0 Then
            btnIndex.Enabled = True
        Else
            btnIndex.Enabled = False
            CleanProperties()
        End If
        btnIndex.Text = String.Format("索引圖檔 [{0}]", lvFileList.CheckedItems.Count)
    End Sub

    Private Sub btnFindCustomer_Click(sender As Object, e As EventArgs) Handles btnFindCustomer.Click
        Dim frm As New Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                Dim cust As customer = frm.returnCustomer
                cust_id = cust.cust_id
                Dim cust_name As String = cust.cust_name
                Dim dob = cust.birthday
                txtCustID.Text = cust_id
                txtCustName.Text = cust_name
                If cust.birthday.HasValue Then
                    dtpBirthday.Value = cust.birthday
                Else
                    dtpBirthday.Value = Nothing
                End If

            End If
        End If
    End Sub

    Private Sub chkSelected_CheckStateChanged(sender As Object, e As EventArgs) Handles chkSelected.CheckStateChanged
        If chkSelected.Checked Then
            CType(pbxSelected.Tag, UltraListViewItem).CheckState = CheckState.Checked
        Else
            CType(pbxSelected.Tag, UltraListViewItem).CheckState = CheckState.Unchecked
        End If
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim frm As New Selectors.frmSelectEmp((New String() {"醫生"}).ToList)
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.returnEMP
            txtDoctor.Text = emp.emp_name
            txtDoctor.Tag = emp.emp_id
        End If
    End Sub

    Private Sub btnIndex_Click(sender As Object, e As EventArgs) Handles btnIndex.Click
        If lvFileList.CheckedItems.Count > 0 Then
            If Not bwIndexImages.IsBusy Then
                pb.ShowLoadingBar("索引圖檔中...")
                Dim lst As New List(Of img_toc)
                For Each item As UltraListViewItem In lvFileList.CheckedItems
                    Dim toc As img_toc = item.SubItems(0).Tag
                    lst.Add(toc)
                Next
                bwIndexImages.RunWorkerAsync(lst)
            End If
        End If
    End Sub

    Private Sub bwIndexImages_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwIndexImages.DoWork
        Dim lst As List(Of img_toc) = e.Argument
        Dim v_list As New List(Of v_img_toc)
        For Each item In lst
            v_list.Add(ImageController.ConvertImgTocToView(item))
        Next
        'Dim rs = ImageController.instance.IndexPhoto(v_list)
        'e.Result = rs
    End Sub

    Private Sub bwIndexImages_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwIndexImages.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            For Each lvitem As UltraListViewItem In lvFileList.CheckedItems
                                lvFileList.Items.Remove(lvitem)
                            Next
                        Else
                            MessageBox.Show(rs.message, "索引失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class
