Imports System.ComponentModel

Public Class frmVideoLink
    Enum enuFormMode
        AddNew
        Modify
    End Enum
#Region "Properties"
    Public Property FormMode As enuFormMode = enuFormMode.AddNew

    Public Property NewDoc As ElecDoc

    Public Property ElecDocList As List(Of ElecDoc)

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
#End Region
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs)
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub frmVideoLink_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim strUrl As String = Trim(txtVidLink.Text & "")
        Dim strNum As String = Trim(txtVidNum.Text & "").ToUpper()
        Dim strName As String = Trim(txtVidName.Text & "")

        If String.IsNullOrEmpty(strUrl) Then
            MessageBox.Show("影片連結必須提供", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(strNum) Then
            MessageBox.Show("影片編號必須提供", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(strName) Then
            MessageBox.Show("影片說明必須提供", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If


        Select Case FormMode
            Case enuFormMode.AddNew
                If ElecDocList.Any(Function(f) f.FormNum = strNum) Then
                    MessageBox.Show("編號已經存在", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                    Exit Sub
                End If

                NewDoc = New ElecDoc
                With NewDoc
                    .FileName = strUrl
                    .FormNum = strNum
                    .FileDescription = strName
                    .FileType = "URL"
                    .RecordState = BaseBeauty.enuRecordState.Inserted
                    .UserUpdate = CurrentUser.instance.LoginInfo.emp_name
                    .DateUpdate = DateTime.Now

                End With
            Case enuFormMode.Modify
                With ModifyObj
                    .FileName = strUrl
                    .FormNum = strNum
                    .FileDescription = strName
                    .FileType = "URL"
                    .RecordState = BaseBeauty.enuRecordState.Modified
                    .UserUpdate = CurrentUser.instance.LoginInfo.emp_name
                    .DateUpdate = DateTime.Now
                End With
        End Select


        If Not bwInsertData.IsBusy Then
            pb.ShowLoadingBar("新增連結")
            bwInsertData.RunWorkerAsync(NewDoc)
        End If
    End Sub

    Private Sub bwInsertData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInsertData.DoWork
        Dim obj As ElecDoc = e.Argument
        Dim rs As New ReturnStatus()

        Select Case FormMode
            Case enuFormMode.AddNew
                rs = eDocFactory.instance.InsertElecDoc(obj)
                If rs.IsSuccess Then
                    obj.RecordState = BaseBeauty.enuRecordState.None
                    ElecDocList.Add(obj)
                End If
            Case enuFormMode.Modify
                rs = eDocFactory.instance.UpdateElecDoc(ModifyObj)
                If rs.IsSuccess Then
                    ModifyObj.RecordState = BaseBeauty.enuRecordState.None
                End If
        End Select

        e.Result = rs
    End Sub

    Private Sub bwInsertData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInsertData.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("連結新增成功")
                            Me.DialogResult = DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Public Property ModifyObj As New ElecDoc
    Public Function LoadModifyUrlInfo(sender As ElecDoc) As DialogResult
        FormMode = enuFormMode.Modify
        ModifyObj = sender
        With ModifyObj
            txtVidLink.Text = .FileName
            txtVidName.Text = .FileDescription
            txtVidNum.Text = .FormNum
            btnAdd.Text = "更新"
        End With

        Return Me.ShowDialog()
    End Function
End Class