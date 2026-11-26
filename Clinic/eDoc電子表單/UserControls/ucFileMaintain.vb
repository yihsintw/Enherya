Imports System.ComponentModel
Imports System.IO

Public Class ucFileMaintain
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Dim m_openFileDialog As OpenFileDialog
    Dim filesSelected As String()
    Dim myStream As FileStream = Nothing
    Private Sub btnUploadFile_Click(sender As Object, e As EventArgs) Handles btnUploadFile.Click
        m_openFileDialog = New OpenFileDialog
        'm_openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        m_openFileDialog.FilterIndex = 1
        m_openFileDialog.Multiselect = True
        Try
            If Not bwUploadFile.IsBusy Then
                If m_openFileDialog.ShowDialog() = DialogResult.OK Then
                    pb.ShowLoadingBar("上傳檔案")
                    filesSelected = m_openFileDialog.FileNames
                    'myStream = m_openFileDialog.OpenFile()
                    bwUploadFile.RunWorkerAsync()
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "", MessageBoxButtons.OK)
        End Try

    End Sub

    Private Sub ucFormMaintain_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub

    Sub InitialLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Public Property ElecDocList As List(Of ElecDoc)
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        ElecDocList = eDocFactory.instance.GetElecDocs()

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If Me.Parent IsNot Nothing Then
            BeginInvoke(Sub()
                            LoadGrid()
                        End Sub)
        End If
    End Sub

    Sub LoadGrid()
        Dim lst = ElecDocList.ToList()

        Dim searchFileName As String = txtFileName.Text
        Dim searchFormNum As String = (txtFormNum.Text & "").ToUpper()
        Dim searchFormName As String = txtFormName.Text

        If Not String.IsNullOrEmpty(searchFileName) Then
            lst = lst.Where(Function(p) p.FileName.Contains(searchFileName)).ToList()
        End If
        If Not String.IsNullOrEmpty(searchFormNum) Then
            lst = lst.Where(Function(p) p.FormNum.Contains(searchFormNum)).ToList()
        End If
        If Not String.IsNullOrEmpty(searchFormName) Then
            lst = lst.Where(Function(p) p.FileDescription.Contains(searchFormName)).ToList()
        End If


        dsElecDoc.Rows.Clear()
        dsElecDoc.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As ElecDoc = lst(i)
            Dim gr = grdElecDoc.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("PKey", dc.PKey)
                dr.SetCellValue("FileName", dc.FileName)
                dr.SetCellValue("FileDescription", dc.FileDescription)
                dr.SetCellValue("FormNum", dc.FormNum)
                If dc.FileSize.HasValue Then
                    Dim fileSize As String = (dc.FileSize.Value / 1000).ToString("#,##0KB")
                    dr.SetCellValue("FileSize", fileSize)
                End If
                dr.SetCellValue("FileType", dc.FileType)
                dr.SetCellValue("UserUpdate", dc.UserUpdate)
                dr.SetCellValue("DateUpdate", dc.DateUpdate.Value.ToString("yyyy年MM月dd日"))
                dr.SetCellValue("LinkedCount", dc.LinkedCount)

                Select Case dc.FileType
                    Case "URL"
                        gr.Cells("btnView").ButtonAppearance.Image = My.Resources.eye_icon

                    Case Else
                End Select
                gr.Update()
            End With
        Next
        grdElecDoc.DisplayLayout.Bands(0).Columns("FormNum").SortIndicator = SortIndicator.Ascending
        grdElecDoc.ActiveRow = Nothing
        grdElecDoc.Update()
        pb.Hide()
    End Sub

    Private Sub bwUploadFile_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUploadFile.DoWork
        Dim rs As New ReturnStatus

        Dim uploadedFiles As New List(Of ElecDoc)
        For Each fileFullName As String In filesSelected
            myStream = New FileStream(fileFullName, FileMode.Open)

            Dim fileData As Byte() = New Byte(myStream.Length - 1) {}
            Using streamReader As New StreamReader(myStream)
                For i As Integer = 0 To myStream.Length - 1
                    fileData(i) = CByte(myStream.ReadByte())
                Next
            End Using

            'Dim fileFullName As String = m_openFileDialog.FileName
            Dim fileInfo = My.Computer.FileSystem.GetFileInfo(fileFullName)
            Dim fileName As String = fileInfo.Name
            Dim fileExt As String = fileInfo.Extension
            Dim upFile As New BeautyDAL.ElecDoc

            upFile.FileName = fileName
            upFile.FileDescription = fileName.Replace(fileExt, "")
            upFile.FileSize = fileData.Length
            upFile.RecordState = BaseBeauty.enuRecordState.Inserted
            upFile.DateUpdate = Now
            upFile.UserUpdate = CurrentUser.instance.LoginInfo.emp_name
            Dim ext As String = m_openFileDialog.FileName.Substring(InStrRev(m_openFileDialog.FileName, ".")).ToLower
            upFile.FileType = fileExt.Replace(".", "").ToUpper()
            upFile.Data = fileData

            Dim FileDescription = upFile.FileDescription
            If FileDescription.Contains(" ") Then
                Dim formNum = (FileDescription.Split(" ")(0) & "").Trim().ToUpper()
                upFile.FormNum = formNum
                upFile.FileDescription = (FileDescription.Split(" ")(1) & "").Trim()
            End If

            Dim existedFile = ElecDocList.FirstOrDefault(Function(f) f.FormNum = upFile.FormNum)
            If existedFile IsNot Nothing Then
                rs = eDocFactory.instance.UpdateElecDoc(upFile, existedFile.PKey, True)
                If rs.IsSuccess Then
                    existedFile.FileDescription = upFile.FileDescription
                    existedFile.FormNum = upFile.FormNum
                    existedFile.FileName = upFile.FileName
                    existedFile.FileSize = upFile.FileSize
                    existedFile.FileType = upFile.FileType
                    existedFile.UserUpdate = upFile.UserUpdate
                    existedFile.DateUpdate = upFile.DateUpdate
                End If
            Else
                rs = eDocFactory.instance.InsertElecDoc(upFile)
                If rs.IsSuccess Then
                    upFile.RecordState = BaseBeauty.enuRecordState.None
                    ElecDocList.Add(upFile)
                End If
            End If
        Next
        e.Result = rs
    End Sub

    Private Sub bwUploadFile_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUploadFile.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("表單上傳完成")
                            LoadGrid()
                        Else
                            Throw New Exception(rs.message)
                        End If
                    End Sub)
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnDeleteFiles.Click
        If grdElecDoc.Selected.Rows.Count > 0 Then
            grdElecDoc.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub ucFormMaintain_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint

    End Sub

    Private Sub grdElecDoc_Paint(sender As Object, e As PaintEventArgs) Handles grdElecDoc.Paint
        If grdElecDoc.Selected.Rows.Count > 0 Then
            btnDeleteFiles.Text = String.Format("移除表單({0})", grdElecDoc.Selected.Rows.Count)
            btnDeleteFiles.Enabled = True
        Else
            btnDeleteFiles.Text = "移除表單"
            btnDeleteFiles.Enabled = False
        End If
    End Sub

    Private Sub grdElecDoc_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdElecDoc.BeforeRowsDeleted
        Dim msg As String = String.Format("確定刪除 {0} 個檔案", e.Rows.Count)
        e.DisplayPromptMsg = False
        Try
            If MessageBox.Show(msg, "警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
            Else
                Dim lst As New List(Of ElecDoc)
                For Each item In e.Rows
                    lst.Add(item.Tag)
                Next
                Dim rs = eDocFactory.instance.DeleteElecDocs(lst)
                If rs.IsSuccess Then
                    For Each item In lst
                        ElecDocList.Remove(item)
                    Next
                Else
                    e.Cancel = True
                    MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                End If
            End If
        Catch ex As Exception
            msg = ex.Message
        End Try

    End Sub

    Private Sub grdElecDoc_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdElecDoc.AfterRowsDeleted
        Factory.ShowBalloonTip("檔案刪除成功")
    End Sub

    Private Sub grdElecDoc_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdElecDoc.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "FileDescription"
                Dim dc As ElecDoc = e.Cell.Row.Tag
                If e.Cell.Value Is DBNull.Value Then
                    dc.FileDescription = ""
                Else
                    dc.FileDescription = e.Cell.Value
                End If

                'dc.RecordState = BaseBeauty.enuRecordState.Modified
                If Not bwUpdateDescription.IsBusy Then
                    bwUpdateDescription.RunWorkerAsync(dc)
                End If
            Case "FormNum"

                Dim dc As ElecDoc = e.Cell.Row.Tag
                dc.FormNum = e.Cell.Value

                If Not bwUpdateDescription.IsBusy Then
                    bwUpdateDescription.RunWorkerAsync(dc)
                End If
        End Select
    End Sub

    Private Sub bwUpdateDescription_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateDescription.DoWork
        Dim inst As ElecDoc = e.Argument
        Dim rs = eDocFactory.instance.UpdateElecDocDescr(inst)
        e.Result = rs
    End Sub

    Private Sub bwUpdateDescription_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateDescription.RunWorkerCompleted
        If Me.Parent IsNot Nothing Then
            BeginInvoke(Sub()
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                Factory.ShowBalloonTip("更新成功")
                            End If
                        End Sub)
        End If
    End Sub

    Private Sub grdElecDoc_KeyUp(sender As Object, e As KeyEventArgs) Handles grdElecDoc.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                If grdElecDoc.ActiveCell IsNot Nothing Then
                    If grdElecDoc.ActiveCell.IsInEditMode Then
                        grdElecDoc.PerformAction(UltraGridAction.ExitEditMode)
                    End If
                End If
        End Select
    End Sub

    Private Sub grdElecDoc_BeforeCellDeactivate(sender As Object, e As CancelEventArgs) Handles grdElecDoc.BeforeCellDeactivate

    End Sub

    Private Sub grdElecDoc_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdElecDoc.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "LinkedCount"
                Dim frm As New frmHealDetailLinkList()
                Dim eDoc As ElecDoc = e.Cell.Row.Tag
                frm.EDoc = eDoc

                AddHandler frm.OnUpdateCompleted, Sub()
                                                      InitialLoad()
                                                  End Sub
                If frm.ShowDialog(Me) = DialogResult.OK Then

                End If
            Case "btnView"
                If Not bwOpenFile.IsBusy Then
                    Dim dc As ElecDoc = e.Cell.Row.Tag
                    Dim tempPath As String = Path.GetTempPath()
                    Dim filePath As String = String.Format("{0}{1}", tempPath, dc.FileName)

                    Dim filePkey = dc.PKey

                    pb.ShowLoadingBar("讀取檔案")
                    Dim dic As New Dictionary(Of String, Object)
                    With dic
                        dic.Add("filePkey", filePkey)
                        dic.Add("filePath", filePath)
                    End With
                    bwOpenFile.RunWorkerAsync(dic)


                End If








        End Select
    End Sub

    Private Sub bwOpenFile_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwOpenFile.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument

        Dim rs = eDocFactory.instance.GetElecDocFile(dic("filePkey"))
        'rs.Tag = dic("filePath")
        If rs.IsSuccess Then
            Dim fileType As String = rs.message
            Select Case fileType
                Case "URL"
                Case Else
                    Dim tempPath As String = Path.GetTempPath()
                    Dim filePath As String = String.Format("{0}{1}", tempPath, rs.Tag)
                    rs.Tag = filePath
            End Select

        Else
            rs.message = "找不到檔案"
        End If
        e.Result = rs

    End Sub

    Private Sub bwOpenFile_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwOpenFile.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result

                        If rs.IsSuccess Then
                            Dim fileType As String = rs.message
                            Dim filePath As String = rs.Tag
                            Select Case fileType
                                Case "URL"
                                Case Else
                                    Dim bytes As Byte() = rs.Tag1
                                    Dim ms = New MemoryStream(bytes)
                                    Using fs As New System.IO.FileStream(filePath, FileMode.OpenOrCreate)
                                        ms.WriteTo(fs)
                                        fs.Close()
                                        ms.Close()
                                    End Using
                            End Select
                            Factory.OpenFile(filePath)
                        Else
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnCleanFormFilter_Click(sender As Object, e As EventArgs) Handles btnCleanFormFilter.Click
        txtFileName.Text = String.Empty
        txtFormNum.Text = String.Empty
        txtFormName.Text = String.Empty
    End Sub

    Private Sub txtFileName_TextChanged(sender As Object, e As EventArgs) Handles txtFileName.TextChanged
        'LoadGrid()
    End Sub

    Private Sub txtFormNum_TextChanged(sender As Object, e As EventArgs) Handles txtFormNum.TextChanged
        'LoadGrid()
    End Sub

    Private Sub txtFormName_TextChanged(sender As Object, e As EventArgs) Handles txtFormName.TextChanged
        'LoadGrid()
    End Sub

    Private Sub btnAddMediaLink_Click(sender As Object, e As EventArgs) Handles btnAddMediaLink.Click
        Dim frm As New frmVideoLink()
        frm.ElecDocList = ElecDocList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            LoadGrid()
        End If

    End Sub

    Private Sub grdElecDoc_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdElecDoc.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "FileName"
                Clipboard.SetText(e.Cell.Value)
                Factory.ShowBalloonTip("儲存到剪貼簿")

                Dim frm As New frmVideoLink()
                frm.ElecDocList = ElecDocList
                If frm.LoadModifyUrlInfo(e.Cell.Row.Tag) = DialogResult.OK Then
                    LoadGrid()
                End If
        End Select
    End Sub
End Class
