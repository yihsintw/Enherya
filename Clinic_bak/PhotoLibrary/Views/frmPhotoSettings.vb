Public Class frmPhotoSettings
    Private _IndexedPath As String = ""
    Private _UnindexedPath As String = ""
    Private _IndexedUser As String = ""
    Private _IndexedPass As String = ""
    Private _UnindexedUser As String = ""
    Private _UnindexedPass As String = ""
    Private _UnindexedDomain As String = ""
    Private _IndexedDomain As String = ""

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "儲存並關閉"
                Dim rs As ReturnStatus
                rs = AuthUnindexedPath()
                If Not rs.IsSuccess Then
                    If MessageBox.Show("未索引設定有誤, 要繼續儲存", "系統提示", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                        Exit Sub
                    End If
                End If
                rs = AuthIndexedPath()
                If Not rs.IsSuccess Then
                    If MessageBox.Show("已索引設定有誤, 要繼續儲存", "系統提示", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                        Exit Sub
                    End If
                End If

                _IndexedDomain = txtIndexDomain.Text
                _UnindexedDomain = txtUnindexDomain.Text
                _IndexedPath = txtIndexedPath.Text
                _UnindexedPath = txtUnindexPath.Text
                _IndexedUser = txtIndexUser.Text
                _IndexedPass = txtIndexPass.Text
                _UnindexedUser = txtUnindexUser.Text
                _UnindexedPass = txtUnindexPass.Text

                'ErrorProvider1.SetError(txtUnindexPath, Nothing)
                'ErrorProvider1.SetError(txtIndexedPath, Nothing)

                'If String.IsNullOrEmpty(_UnindexedPath) Then
                '    ErrorProvider1.SetError(txtUnindexPath, "必須指定未索引路徑")
                '    MessageBox.Show("必須指定未索引路徑", "警告", MessageBoxButtons.OK)
                '    txtUnindexPath.Focus()
                '    Exit Sub
                'ElseIf String.IsNullOrEmpty(_IndexedPath) Then
                '    ErrorProvider1.SetError(txtIndexedPath, "必須指定未索引路徑")
                '    MessageBox.Show("必須指定已索引路徑", "警告", MessageBoxButtons.OK)
                '    txtIndexedPath.Focus()
                '    Exit Sub
                'ElseIf Not My.Computer.FileSystem.DirectoryExists(_UnindexedPath) Then
                '    ErrorProvider1.SetError(txtUnindexPath, "無效的路徑")
                '    MessageBox.Show("[未索引路徑]無效的路徑", "警告", MessageBoxButtons.OK)
                '    txtUnindexPath.Focus()
                '    txtUnindexPath.SelectAll()
                '    Exit Sub
                'ElseIf Not My.Computer.FileSystem.DirectoryExists(_IndexedPath) Then
                '    ErrorProvider1.SetError(txtIndexedPath, "無效的路徑")
                '    MessageBox.Show("[已索引路徑]無效的路徑", "警告", MessageBoxButtons.OK)
                '    txtIndexedPath.Focus()
                '    txtIndexedPath.SelectAll()
                '    Exit Sub
                'End If

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar()
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub frmPhotoSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim lst = ImageFactory.instance.GetImagePath()
        Dim idx_domain = lst.Where(Function(p) p.name = "IDX_DOMAIN").FirstOrDefault
        If idx_domain IsNot Nothing Then
            _IndexedDomain = idx_domain.strVal
        End If
        Dim idx_path = lst.Where(Function(p) p.name = "IDX_PATH").FirstOrDefault
        If idx_path IsNot Nothing Then
            _IndexedPath = idx_path.strVal
        End If
        Dim idxUser = lst.Where(Function(p) p.name = "IDX_USER").FirstOrDefault
        If idxUser IsNot Nothing Then
            _IndexedUser = idxUser.strVal
        End If
        Dim idxPass = lst.Where(Function(p) p.name = "IDX_PASS").FirstOrDefault
        If idxPass IsNot Nothing Then
            _IndexedPass = idxPass.strVal
        End If

        Dim uidx_domain = lst.Where(Function(p) p.name = "UIDX_DOMAIN").FirstOrDefault
        If uidx_domain IsNot Nothing Then
            _UnindexedDomain = uidx_domain.strVal
        End If
        Dim uidx_path = lst.Where(Function(p) p.name = "UIDX_PATH").FirstOrDefault
        If uidx_path IsNot Nothing Then
            _UnindexedPath = uidx_path.strVal
        End If
        Dim uidxUser = lst.Where(Function(p) p.name = "UIDX_USER").FirstOrDefault
        If uidxUser IsNot Nothing Then
            _UnindexedUser = uidxUser.strVal
        End If
        Dim uidxPass = lst.Where(Function(p) p.name = "UIDX_PASS").FirstOrDefault
        If uidxPass IsNot Nothing Then
            _UnindexedPass = uidxPass.strVal
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        If e.Error Is Nothing Then
                            txtIndexDomain.Text = _IndexedDomain
                            txtUnindexDomain.Text = _UnindexedDomain
                            txtIndexedPath.Text = _IndexedPath
                            txtUnindexPath.Text = _UnindexedPath
                            txtIndexUser.Text = _IndexedUser
                            txtIndexPass.Text = _IndexedPass
                            txtUnindexUser.Text = _UnindexedUser
                            txtUnindexPass.Text = _UnindexedPass
                        Else
                            MessageBox.Show(e.Error.Message, "讀取錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnCustSelect_Click(sender As Object, e As EventArgs) Handles btnCustSelect.Click
        Dim dlg As New FolderBrowserDialog
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtUnindexPath.Text = dlg.SelectedPath
        End If
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim dlg As New FolderBrowserDialog
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtIndexedPath.Text = dlg.SelectedPath
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = ImageFactory.instance.UpdateImagePath(_UnindexedDomain, _UnindexedPath, _UnindexedUser, _UnindexedPass, _IndexedDomain, _IndexedPath, _IndexedUser, _IndexedPass)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        If e.Error Is Nothing Then
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                ImageFactory.instance.LoadImagePaths()
                                Factory.ShowBalloonTip("設定變更成功")
                                Me.Close()
                            Else
                                MessageBox.Show(rs.message, "更新錯誤", MessageBoxButtons.OK)
                            End If

                        Else
                            MessageBox.Show(e.Error.Message, "更新錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Function AuthUnindexedPath() As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim strPath As String = txtUnindexPath.Text
            Dim strUser As String = txtUnindexUser.Text
            Dim strPass As String = txtUnindexPass.Text
            Dim strDomain As String = txtUnindexDomain.Text

            If String.IsNullOrEmpty(strPath) Then
                Throw New Exception("未索引路徑必須填寫 ")
            End If

            If Not String.IsNullOrEmpty(txtIndexedPath.Text) Then
                UNC.UNCAccess.NetUseDelete(txtIndexedPath.Text)
            End If
            If Not String.IsNullOrEmpty(txtUnindexPath.Text) Then
                UNC.UNCAccess.NetUseDelete(txtUnindexPath.Text)
            End If

            If strPath.StartsWith("\\") Then
                If Not String.IsNullOrEmpty(strUser) AndAlso Not String.IsNullOrEmpty(strPass) Then
                    Using auth As New UNC.UNCAccess
                        If auth.NetUseWithCredentials(strPath, strUser, strDomain, strPass) Then
                            rs.message = "通過驗證"
                        Else
                            Throw New Exception("驗證失敗,或者分享目錄不存在")
                        End If
                    End Using
                Else
                    If My.Computer.FileSystem.DirectoryExists(strPath) Then
                        rs.message = "通過驗證, 目錄存在"
                    Else
                        Throw New Exception("通過驗證, 目錄不存在")
                    End If
                End If
               
            Else
                If My.Computer.FileSystem.DirectoryExists(strPath) Then
                    rs.message = "通過驗證, 目錄存在"
                Else
                    Throw New Exception("通過驗證, 目錄不存在")
                End If
            End If
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
    Private Sub btnVerifyUnindex_Click(sender As Object, e As EventArgs) Handles btnVerifyUnindex.Click
        Dim strPath As String = txtUnindexPath.Text
        Dim strUser As String = txtUnindexUser.Text
        Dim strPass As String = txtUnindexPass.Text
        Dim strDomain As String = txtUnindexDomain.Text
        Using auth As New UNC.UNCAccess
            Dim rs = AuthUnindexedPath()
            MessageBox.Show(rs.message, "系統提示", MessageBoxButtons.OK)
        End Using
    End Sub

    Function AuthIndexedPath() As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim strPath As String = txtIndexedPath.Text
            Dim strUser As String = txtIndexUser.Text
            Dim strPass As String = txtIndexPass.Text
            Dim strDomain As String = txtIndexDomain.Text
            If String.IsNullOrEmpty(strPath) Then
                Throw New Exception("已索引路徑必須填寫 ")
            End If

            If Not String.IsNullOrEmpty(txtIndexedPath.Text) Then
                UNC.UNCAccess.NetUseDelete(txtIndexedPath.Text)
            End If
            If Not String.IsNullOrEmpty(txtUnindexPath.Text) Then
                UNC.UNCAccess.NetUseDelete(txtUnindexPath.Text)
            End If

            If strPath.StartsWith("\\") Then
                If Not String.IsNullOrEmpty(strUser) AndAlso Not String.IsNullOrEmpty(strPass) Then
                    Using auth As New UNC.UNCAccess
                        If auth.NetUseWithCredentials(strPath, strUser, strDomain, strPass) Then
                            rs.message = "通過驗證"
                        Else
                            Throw New Exception("驗證失敗,或者分享目錄不存在")
                        End If
                    End Using
                Else
                    If My.Computer.FileSystem.DirectoryExists(strPath) Then
                        rs.message = "通過驗證, 目錄存在"
                    Else
                        Throw New Exception("通過驗證, 目錄不存在")
                    End If
                End If
                
            Else
                If My.Computer.FileSystem.DirectoryExists(strPath) Then
                    rs.message = "通過驗證, 目錄存在"
                Else
                    Throw New Exception("通過驗證, 目錄不存在")
                End If
            End If

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
    Private Sub btnVerifyIndex_Click(sender As Object, e As EventArgs) Handles btnVerifyIndex.Click
        Dim rs = AuthIndexedPath()
        MessageBox.Show(rs.message, "系統提示", MessageBoxButtons.OK)
        
    End Sub
End Class