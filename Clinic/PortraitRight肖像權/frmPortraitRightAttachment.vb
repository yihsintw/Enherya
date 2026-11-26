Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel
Imports System.Data.Linq
Imports System.IO



''' <summary>
''' 肖像權類別
''' </summary>
Public Class frmPortraitRightAttachment
    Enum enuFormMode
        Edit
        DisplayOnly
    End Enum

    Public Property FormMode As enuFormMode = enuFormMode.DisplayOnly

    Public Property AttachmentList() As EntitySet(Of PortraitRightAttachment)

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = DialogResult.OK
                'Me.Close()
            Case "UploadFile"
                AddNewAttachment()
            Case "mnuSave"
                grdList.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar(LangTo("儲存變更中..."))
                    bwUpdate.RunWorkerAsync()

                End If

        End Select
    End Sub

    Dim m_openFileDialog As OpenFileDialog
    Dim filesSelected As String()
    Dim myStream As FileStream = Nothing
    Sub AddNewAttachment()
        m_openFileDialog = New OpenFileDialog
        'm_openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        m_openFileDialog.FilterIndex = 1
        m_openFileDialog.Multiselect = True
        Try
            If Not bwUploadFile.IsBusy Then
                If m_openFileDialog.ShowDialog() = DialogResult.OK Then
                    pb.ShowLoadingBar("上傳檔案")
                    filesSelected = m_openFileDialog.FileNames
                    bwUploadFile.RunWorkerAsync()
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "", MessageBoxButtons.OK)
        End Try

        'Dim typeName = InputBox("請輸入手術類別名稱" & Environment.NewLine & "(注意: 新增後不可更動)", "新增手術類別")
        'If String.IsNullOrEmpty(typeName) Then
        '    'MessageBox.Show("手術類別名稱不可為空")
        '    Return
        'End If
        'Dim newAttach As New PortraitRightAttachment With {.ProcedureTypeName = typeName, .IsEnabled = True,
        '    .CreateUser = CurrentUser.instance.LoginInfo.emp_name,
        '    .CreateDate = DateTime.Now}

        'Dim gr = grdList.DisplayLayout.Bands(0).AddNew()
        'Dim dr As UltraDataRow = gr.ListObject
        'gr.Tag = newType
        'dr.Tag = newType
        'With dr
        '    .SetCellValue("ProcedureTypeName", newType.ProcedureTypeName)
        '    .SetCellValue("ProcedureTypeDescription", newType.ProcedureTypeDescription)
        '    .SetCellValue("IsEnabled", newType.IsEnabled)
        'End With
        'gr.Update()
    End Sub

    Private Sub frmPortraitRightProcedureType_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub New(attList As EntitySet(Of PortraitRightAttachment), formMode As enuFormMode)
        Me.New()
        ' This call is required by the designer.
        Me.FormMode = formMode
        AttachmentList = attList
    End Sub

    Sub InitLoad()
        Me.Text = "上傳合約工具"
        Select Case Me.FormMode
            Case enuFormMode.Edit

            Case enuFormMode.DisplayOnly

                UltraToolbarsManager1.Tools("UploadFile").SharedProps.Visible = False

                grdList.DisplayLayout.Bands(0).Columns("DeleteFile").Hidden = True
                grdList.DisplayLayout.Override.AllowAddNew = AllowAddNew.No
                Me.Width -= 50
        End Select

        LoadGrid()


    End Sub

    Sub LoadGrid()
        dsList.Rows.Clear()
        dsList.Rows.SetCount(AttachmentList.Count)
        For i As Integer = 0 To AttachmentList.Count - 1
            Dim dc As PortraitRightAttachment = AttachmentList(i)
            Dim gr = grdList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            With dr
                .SetCellValue("FileName", dc.FileName)
                .SetCellValue("FileExtension", dc.FileExtension)
                .SetCellValue("CreateUser", dc.CreateUser)
                .SetCellValue("CreateDate", dc.CreateDate)
            End With
            gr.Update()
        Next

        grdList.Update()

        Me.Text = $"上傳合約工具(已上傳 {AttachmentList.Count} 個檔案)"



    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As System.ComponentModel.PropertyChangedEventArgs)

    End Sub

    Private Sub grdList_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.AfterCellUpdate
        Dim dc As PortraitRightProcedureType = e.Cell.Row.Tag

        Select Case e.Cell.Column.Key
            Case "IsEnabled"
                dc.IsEnabled = e.Cell.Value
            Case "ProcedureTypeDescription"
                dc.ProcedureTypeDescription = e.Cell.Value
        End Select
        If dc.RecordState = BaseBeauty.enuRecordState.None Then
            dc.RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Private Sub grdList_CellChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.CellChange
        Select Case e.Cell.Column.Key
            Case "heal_record"
                grdList.PerformAction(UltraGridAction.ExitEditMode)
            Case Else
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
        End Select


    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        ProcedureTypeList = eDocFactory.instance.GetProtraitRightProcedureTypeList()
        'If ProcedureTypeList.Count = 0 Then
        '    ProcedureTypeList.Add(New PortraitRightProcedureType() With {.PortraitRightProcedureTypeId = 1, .ProcedureTypeName = "AA", .ProcedureTypeDescription = "AA", .IsEnabled = True})
        '    ProcedureTypeList.Add(New PortraitRightProcedureType() With {.PortraitRightProcedureTypeId = 2, .ProcedureTypeName = "BB", .ProcedureTypeDescription = "BB", .IsEnabled = True})
        '    ProcedureTypeList.Add(New PortraitRightProcedureType() With {.PortraitRightProcedureTypeId = 3, .ProcedureTypeName = "CC", .ProcedureTypeDescription = "CC", .IsEnabled = True})

        'End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False


                    End Sub)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = eDocFactory.instance.UpdatePortraitRightProcedureTypes(ProcedureTypeList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("更新成功"))
                            Me.Close()
                        Else
                            Factory.ShowBalloonTip(rs.message, LangTo("更新失敗"))
                        End If
                    End Sub)
    End Sub

    Private Sub bwUpdateHealRecord_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateHealRecord.DoWork
        'e.Result = Treatment.instance.UpdateHealRecord(prod)
    End Sub

    Private Sub frmOperateCostSetting_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Public Event OnItemSelected(sender As Object, e As PortraitRightProcedureType)
    Public Property SelectedRow As PortraitRightProcedureType = Nothing
    Private Sub grdList_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdList.DoubleClickRow
        Dim dc As PortraitRightAttachment = e.Row.Tag
        If dc IsNot Nothing Then
            ViewFile(dc)
        End If
    End Sub

    Private Sub bwUploadFile_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUploadFile.DoWork
        Dim rs As New ReturnStatus
        Try
            For Each fileFullName In filesSelected
                'Dim uploadedFiles As New List(Of ElecDoc)
                'Dim fileFullName As String = filesSelected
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

                Dim ext As String = m_openFileDialog.FileName.Substring(InStrRev(m_openFileDialog.FileName, ".")).ToLower
                Dim newAtt As New PortraitRightAttachment
                With newAtt
                    .Data = fileData
                    .FileName = fileName
                    .FileExtension = ext
                    .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                    .CreateDate = DateTime.Now
                End With
                AttachmentList.Add(newAtt)
            Next

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
    End Sub

    Public Event OnSuccessFileUploaded()
    Public Event OnDeleteFile()

    Private Sub bwUploadFile_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUploadFile.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        RaiseEvent OnSuccessFileUploaded()
                        pb.Hide()
                    End Sub)

    End Sub

    Private Sub grdList_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdList.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "ViewFile"
                Dim att As PortraitRightAttachment = e.Cell.Row.Tag
                ViewFile(att)
            Case "DeleteFile"
                e.Cell.Row.Delete(False)
        End Select
    End Sub

    Private Sub ViewFile(att As PortraitRightAttachment)
        Dim fileName As String = att.FileName
        Dim data = att.Data
        Factory.ViewFile(fileName, data.ToArray)
    End Sub



    Private Sub grdList_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdList.BeforeRowsDeleted
        Dim dc As PortraitRightAttachment = e.Rows(0).Tag
        If MessageBox.Show($"確定移除[{dc.FileName}]檔案", "", MessageBoxButtons.YesNo) = DialogResult.No Then
            e.Cancel = True
            Exit Sub
        End If
        AttachmentList.Remove(dc)
    End Sub

    Private Sub grdList_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdList.AfterRowsDeleted
        Me.Text = $"上傳合約工具(已上傳 {AttachmentList.Count} 個檔案)"
        RaiseEvent OnDeleteFile()
    End Sub
End Class