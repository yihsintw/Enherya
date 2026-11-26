Imports System.ComponentModel
Imports System.Text
Imports Infragistics.Win.UltraWinToolbars
Imports UNC

Public Class PhotoMain
    Shared _unc As UNC.UNCAccess

    Public ImpersonatorUnIndex As AliasAccount = Nothing
    Public ImpersonatorIndex As AliasAccount = Nothing

    Public Function UncInst() As UNCAccess
        If _unc Is Nothing Then
            _unc = New UNCAccess
        End If
        Return _unc
    End Function

    Shared _unc_idx As UNC.UNCAccess
    Public Function UncInst_idx() As UNCAccess
        If _unc_idx Is Nothing Then
            _unc_idx = New UNCAccess
        End If
        Return _unc_idx
    End Function

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        LoadSettings()
    End Sub

    Function CreateUncConnections() As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim uidx_server As String = ""
            Dim idx_server As String = ""

            DeleteUncConnections()

            Dim errmsg As New List(Of String)

            If uidxPathExist Then
                If uidx_path.StartsWith("\\") AndAlso Not String.IsNullOrEmpty(uidx_user) Then
                    uidx_server = uidx_path.Replace("\\", "").Split("\")(0)
                    Dim arg As String = String.Format("use {0} /USER:{1} {2}", uidx_path, uidx_user, uidx_pass)
                    Dim si As New ProcessStartInfo("NET", arg)
                    si.WindowStyle = ProcessWindowStyle.Hidden
                    Dim p = Process.Start(si)
                    p.WaitForExit()
                    p.Dispose()
                End If
            Else
                errmsg.Add("未索引檔案路徑不存在或網路連線有問題")
                'errmsg.Add(String.Format("未索引檔案路徑[{0}] 不存在", uidx_path))
            End If

            If idxPathExist Then
                If idx_path.StartsWith("\\") AndAlso Not String.IsNullOrEmpty(idx_user) Then
                    idx_server = idx_path.Replace("\\", "").Split("\")(0)
                    If Not idx_server.Equals(uidx_server, StringComparison.OrdinalIgnoreCase) Then
                        Dim arg As String = String.Format("use {0} /USER:{1} {2}", idx_path, idx_user, idx_pass)
                        Dim si As New ProcessStartInfo("NET", arg)
                        si.WindowStyle = ProcessWindowStyle.Hidden
                        Dim p = Process.Start(si)
                        p.WaitForExit()
                        p.Dispose()
                    End If

                End If
            Else
                errmsg.Add("已索引檔案路徑不存在或網路連線有問題")
                'errmsg.Add(String.Format("已索引檔案路徑[{0}] 不存在", idx_path))
            End If
            If errmsg.Count > 0 Then
                Dim msg As String = String.Join(vbCrLf, errmsg)
                Throw New Exception(msg)
            End If
            rs.IsSuccess = True
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try
        Return rs
    End Function

    Sub DeleteUncConnections()

        Dim uidx_server As String = ""
        Dim idx_server As String = ""
        If uidxPathExist Then
            If uidx_path.StartsWith("\\") AndAlso Not String.IsNullOrEmpty(uidx_user) Then
                uidx_server = uidx_path.Replace("\\", "").Split("\")(0)
                Dim arg As String = String.Format("use /delete {0}", uidx_path)
                Dim si As New ProcessStartInfo("NET", arg)
                si.WindowStyle = ProcessWindowStyle.Hidden
                Dim p = Process.Start(si)
                p.WaitForExit()
                p.Dispose()
            End If
        End If

        If idxPathExist Then
            If idx_path.StartsWith("\\") AndAlso Not String.IsNullOrEmpty(idx_user) Then
                idx_server = idx_path.Replace("\\", "").Split("\")(0)
                If Not idx_server.Equals(uidx_server, StringComparison.OrdinalIgnoreCase) Then
                    Dim arg As String = String.Format("use /delete {0}", idx_path)
                    Dim si As New ProcessStartInfo("NET", arg)
                    si.WindowStyle = ProcessWindowStyle.Hidden
                    Dim p = Process.Start(si)
                    p.WaitForExit()
                    p.Dispose()
                End If

            End If
        End If

    End Sub

    Private Sub PhotoMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        
    End Sub

    Private Sub PhotoMain_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Select Case e.KeyData
            Case 131140
                If pnlContent.Controls.Count > 0 Then
                    For Each ctrl In pnlContent.Controls
                        If ctrl.GetType() Is GetType(ucUnindexedBrowser) Then

                        ElseIf ctrl.GetType() Is GetType(ucIndexedPhotos) Then
                            CType(ctrl, ucIndexedPhotos).btnListFullScreen.PerformClick()
                        End If
                    Next
                End If
            Case 131142
                If pnlContent.Controls.Count > 0 Then
                    For Each ctrl In pnlContent.Controls
                        If ctrl.GetType() Is GetType(ucUnindexedBrowser) Then

                        ElseIf ctrl.GetType() Is GetType(ucIndexedPhotos) Then
                            CType(ctrl, ucIndexedPhotos).btnFullScreen.PerformClick()
                        End If
                    Next
                End If
        End Select
    End Sub
    Private Sub main_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub InitLoad()
        If Not bwUncConn.IsBusy Then
            CType(UltraToolbarsManager1.Tools("未索引照片_1"), StateButtonTool).SharedProps.Enabled = False
            CType(UltraToolbarsManager1.Tools("已索引照片_1"), StateButtonTool).SharedProps.Enabled = False

            pb.ShowLoadingBar("初始化 ...")
            bwUncConn.RunWorkerAsync()


        End If
    End Sub

    Private Sub grdMenu_AfterSelectChange(sender As Object, e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        'If grdMenu.Selected.Rows.Count > 0 Then
        '    Dim selected As String = grdMenu.Selected.Rows(0).Cells("name").Value
        '    pnlContent.Controls.Clear()
        '    Select Case selected
        '        Case "未索引照片"
        '            Dim uc As New ucUnindexPhotos
        '            uc.Dock = DockStyle.Fill
        '            pnlContent.Controls.Add(uc)
        '        Case "已索引照片"
        '    End Select
        'End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "設定"
                Dim frm As New frmPhotoSettings
                frm.ShowDialog()
            Case "已索引照片_1"
                If CType(UltraToolbarsManager1.Tools("已索引照片_1"), StateButtonTool).Checked Then
                    CType(UltraToolbarsManager1.Tools("未索引照片_1"), StateButtonTool).Checked = False
                    Dim uc As New ucIndexedPhotos
                    
                    DisposeControls

                    uc.ParentControl = Me
                    uc.Dock = DockStyle.Fill
                    pnlContent.Controls.Add(uc)
                    CType(UltraToolbarsManager1.Tools("已索引照片_1"), StateButtonTool).SharedProps.Enabled = False
                    CType(UltraToolbarsManager1.Tools("未索引照片_1"), StateButtonTool).SharedProps.Enabled = True

                End If
            Case "未索引照片_1"
                If CType(UltraToolbarsManager1.Tools("未索引照片_1"), StateButtonTool).Checked Then
                    CType(UltraToolbarsManager1.Tools("已索引照片_1"), StateButtonTool).Checked = False
                    Dim uc As New ucUnindexedBrowser

                   DisposeControls

                    uc.ParentControl = Me
                    uc.Dock = DockStyle.Fill
                    pnlContent.Controls.Add(uc)
                    CType(UltraToolbarsManager1.Tools("未索引照片_1"), StateButtonTool).SharedProps.Enabled = False
                    CType(UltraToolbarsManager1.Tools("已索引照片_1"), StateButtonTool).SharedProps.Enabled = True
                End If
        End Select
    End Sub

    Enum UNCPathType
        Unindex
        Index
    End Enum
    Public Function AuthenticateUNCPath(tt As UNCPathType, Optional DeleteExistingConnections As Boolean = True) As Boolean
        Dim retval As Boolean

        If DeleteExistingConnections Then
            If uidx_path.StartsWith("\\") Then
                UNC.UNCAccess.NetUseDelete(uidx_path)
            End If

            If idx_path.StartsWith("\\") Then
                UNC.UNCAccess.NetUseDelete(idx_path)
            End If
        End If

        Select Case tt
            Case UNCPathType.Unindex

                If uidx_path.StartsWith("\\") Then
                    If Not String.IsNullOrEmpty(uidx_user) AndAlso Not String.IsNullOrEmpty(uidx_pass) Then
                        If ImpersonatorUnIndex Is Nothing Then
                            ImpersonatorUnIndex = New AliasAccount(uidx_user, uidx_pass, uidx_doman)
                        End If

                        retval = UncInst.NetUseWithCredentials(uidx_path, uidx_user, uidx_doman, uidx_pass)
                    Else
                        retval = My.Computer.FileSystem.DirectoryExists(uidx_path)
                    End If
                Else
                    retval = My.Computer.FileSystem.DirectoryExists(uidx_path)
                End If
            Case UNCPathType.Index

                If idx_path.StartsWith("\\") Then
                    If Not String.IsNullOrEmpty(idx_user) AndAlso Not String.IsNullOrEmpty(idx_pass) Then
                        If ImpersonatorIndex Is Nothing Then
                            ImpersonatorIndex = New AliasAccount(idx_user, idx_pass, idx_domain)
                        End If

                        retval = UncInst.NetUseWithCredentials(idx_path, idx_user, idx_domain, idx_pass)
                    Else
                        retval = My.Computer.FileSystem.DirectoryExists(idx_path)
                    End If
                Else
                    retval = My.Computer.FileSystem.DirectoryExists(idx_path)
                End If
        End Select
        Return retval
    End Function

    Sub DisposeControls()
        For Each c As UserControl In pnlContent.Controls
            If c.GetType() Is GetType(ucIndexedPhotos) Then
                CType(c, ucIndexedPhotos).pb.Hide()
                CType(c, ucIndexedPhotos).bwDeleteFile = Nothing
                CType(c, ucIndexedPhotos).bwDeleteImage = Nothing
                CType(c, ucIndexedPhotos).bwLoadIndexed = Nothing
                CType(c, ucIndexedPhotos).bwSearchIndexed = Nothing

                Dim lvFileList = CType(c, ucIndexedPhotos).lvFileList
                For Each item In lvFileList.Items
                    If item.Appearance.Image IsNot Nothing Then
                        CType(item.Appearance.Image, Image).Dispose()
                        'item.Dispose()
                    End If
                Next
                'lvFileList.Items.Clear()

                For Each item In CType(c, ucIndexedPhotos).tblContent.Controls
                    If CType(item, ucPhotoViewer).pbxImage.Image IsNot Nothing Then
                        CType(CType(item, ucPhotoViewer).pbxImage.Image, Image).Dispose()
                    End If
                    CType(item, ucPhotoViewer).Dispose()
                Next
            ElseIf c.GetType() Is GetType(ucUnindexedBrowser) Then
                CType(c, ucUnindexedBrowser).pb.Hide()
                CType(c, ucUnindexedBrowser).bwDeleteFile = Nothing
                CType(c, ucUnindexedBrowser).bwDeleteMissingFiles = Nothing
                CType(c, ucUnindexedBrowser).bwIndexImages = Nothing
                CType(c, ucUnindexedBrowser).bwLoadUnindexDB = Nothing
                CType(c, ucUnindexedBrowser).bwSearchUnindexFiles = Nothing

                Dim lvFileList = CType(c, ucUnindexedBrowser).lvFileList
                For Each item In lvFileList.Items
                    If item.Appearance.Image IsNot Nothing Then
                        CType(item.Appearance.Image, Image).Dispose()
                        'item.Dispose()
                    End If
                Next
                'lvFileList.Items.Clear()
            End If
            c.Dispose()
        Next
        pnlContent.Controls.Clear()
        GC.Collect()
    End Sub

    Private Sub PhotoMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If ImpersonatorUnIndex IsNot Nothing Then
            ImpersonatorUnIndex.EndImpersonation()
            ImpersonatorUnIndex = Nothing
        End If
        If ImpersonatorIndex IsNot Nothing Then
            ImpersonatorIndex.EndImpersonation()
            ImpersonatorIndex = Nothing
        End If
        main.DeleteAllNetworkSharedFolders()

        My.Forms.frmLoadingData.Hide()
        DisposeControls()
        'DeleteUncConnections()
        GC.Collect()
    End Sub

    Public Shared uidx_doman As String = ""
    Public Shared idx_domain As String = ""

    Public Shared uidx_path As String = ""
    Public Shared uidx_user As String = ""
    Public Shared uidx_pass As String = ""
    Public Shared idx_path As String = ""
    Public Shared idx_user As String = ""
    Public Shared idx_pass As String = ""
    Sub LoadSettings()
        main.DeleteAllNetworkSharedFolders()

        uidx_doman = ImageFactory.instance.UnindexedDomain
        uidx_path = ImageFactory.instance.UnindexedPath
        uidx_user = ImageFactory.instance.UnindexedUser
        uidx_pass = ImageFactory.instance.UnindexedPass
        If uidx_path.EndsWith("\") Then
            uidx_path = uidx_path.Substring(0, uidx_path.Length - 1)
        End If

        idx_domain = ImageFactory.instance.IndexedDomain
        idx_path = ImageFactory.instance.IndexedPath
        idx_user = ImageFactory.instance.IndexedUser
        idx_pass = ImageFactory.instance.IndexedPass
        If idx_path.EndsWith("\") Then
            idx_path = idx_path.Substring(0, idx_path.Length - 1)
        End If
        'pb.ShowLoadingBar("未索引檔案路徑驗證中...")
        'uidxPathExist = System.IO.Directory.Exists(uidx_path)
        'pb.ShowLoadingBar("已索引檔案路徑驗證中...")
        'idxPathExist = System.IO.Directory.Exists(idx_path)
    End Sub
    Private Sub bwUncConn_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUncConn.DoWork
        LoadSettings()
        Dim rs As New ReturnStatus
        rs.IsSuccess = True
        'Dim rs As ReturnStatus = CreateUncConnections()
        e.Result = rs
    End Sub

    Dim idxPathExist As Boolean = False
    Dim uidxPathExist As Boolean = False
    Private Sub bwUncConn_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUncConn.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        'Dim rs As ReturnStatus = e.Result
                        'If Not rs.IsSuccess Then
                        '    MessageBox.Show(rs.message, "網路/檔案路徑錯誤", MessageBoxButtons.OK)
                        'End If
                        CType(UltraToolbarsManager1.Tools("未索引照片_1"), StateButtonTool).SharedProps.Enabled = True
                        CType(UltraToolbarsManager1.Tools("已索引照片_1"), StateButtonTool).SharedProps.Enabled = True
                        CType(UltraToolbarsManager1.Tools("未索引照片_1"), StateButtonTool).Checked = True
                    End Sub)
    End Sub

   
    Private Sub PhotoMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If pnlContent.Controls.Count > 0 Then
                    For Each ctrl In pnlContent.Controls
                        If ctrl.GetType() Is GetType(ucUnindexedBrowser) Then
                            If CType(ctrl, ucUnindexedBrowser).lvFileList.SelectedItems.Count = 0 Then
                                CType(ctrl, ucUnindexedBrowser).btnSearch.PerformClick()
                            End If
                        ElseIf ctrl.GetType() Is GetType(ucIndexedPhotos) Then
                            If CType(ctrl, ucIndexedPhotos).lvFileList.SelectedItems.Count = 0 Then
                                CType(ctrl, ucIndexedPhotos).btnFindIndexed.PerformClick()
                            End If
                        End If
                    Next
                End If
        End Select
    End Sub

End Class
