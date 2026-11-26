Imports System.ComponentModel
Imports System.IO

Public Class ucFormMaintain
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
        dsElecDoc.Rows.Clear()
        dsElecDoc.Rows.SetCount(ElecDocList.Count)
        For i As Integer = 0 To ElecDocList.Count - 1
            Dim dc As ElecDoc = ElecDocList(i)
            Dim gr = grdElecDoc.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("PKey", dc.PKey)
                dr.SetCellValue("FileName", dc.FileName)
                dr.SetCellValue("FileDescription", dc.FileDescription)
                If dc.FileSize.HasValue Then
                    Dim fileSize As String = (dc.FileSize.Value / 1000).ToString("#,##0KB")
                    dr.SetCellValue("FileSize", fileSize)
                End If
                dr.SetCellValue("FileType", dc.FileType)
                dr.SetCellValue("UserUpdate", dc.UserUpdate)
                dr.SetCellValue("DateUpdate", dc.DateUpdate.Value.ToString("yyyy年MM月dd日"))

                gr.Update()
            End With
        Next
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
            rs = eDocFactory.instance.InsertElecDoc(upFile)
            If rs.IsSuccess Then
                upFile.RecordState = BaseBeauty.enuRecordState.None
                ElecDocList.Add(upFile)
            End If
        Next
        e.Result = rs
    End Sub

    Private Sub bwUploadFile_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUploadFile.RunWorkerCompleted
        BeginInvoke(Sub()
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
    End Sub

    Private Sub grdElecDoc_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdElecDoc.AfterRowsDeleted
        Factory.ShowBalloonTip("檔案刪除成功")
    End Sub

    Private Sub grdElecDoc_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdElecDoc.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "FileDescription"
                Dim dc As ElecDoc = e.Cell.Row.Tag
                dc.FileDescription = e.Cell.Value
                'dc.RecordState = BaseBeauty.enuRecordState.Modified
                If Not bwUpdateDescription.IsBusy Then
                    bwUpdateDescription.RunWorkerAsync(dc)
                End If
        End Select
    End Sub

    Private Sub bwUpdateDescription_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateDescription.DoWork
        Dim inst As ElecDoc = e.Argument
        Dim rs = eDocFactory.instance.UpdateElecDoc(inst)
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
            Case "btnView"
                Dim dc As ElecDoc = e.Cell.Row.Tag

                'Dim m_saveDlg As New SaveFileDialog()
                'm_saveDlg.FileName = dc.FileName
                'If m_saveDlg.ShowDialog <> DialogResult.OK Then Exit Sub

                Dim tempPath As String = Path.GetTempPath()
                Dim filePath As String = String.Format("{0}{1}", tempPath, dc.FileName)

                Dim ms As New MemoryStream(dc.Data.ToArray())
                Dim fs As New System.IO.FileStream(filePath, FileMode.Create)
                ms.WriteTo(fs)
                fs.Close()
                ms.Close()

                'Using fstream As Stream = m_saveDlg.OpenFile
                '    ms.WriteTo(fstream)
                'End Using
                Factory.OpenFile(filePath)
        End Select
    End Sub
End Class
