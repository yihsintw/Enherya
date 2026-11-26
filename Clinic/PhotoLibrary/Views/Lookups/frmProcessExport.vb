Imports System.IO

Public Class frmProcessExport
    Private _HasMainFolder As Boolean
    Public Property HasMainFolder() As Boolean
        Get
            Return _HasMainFolder
        End Get
        Set(ByVal value As Boolean)
            _HasMainFolder = value
        End Set
    End Property

    Private _HasCustomerFolder As Boolean
    Public Property HasCustomerFolder() As Boolean
        Get
            Return _HasCustomerFolder
        End Get
        Set(ByVal value As Boolean)
            _HasCustomerFolder = value
        End Set
    End Property

    Private _ExportPath As String
    Public Property ExportPath() As String
        Get
            Return _ExportPath
        End Get
        Set(ByVal value As String)
            _ExportPath = value
        End Set
    End Property

    Private ExportList As List(Of v_img_toc)
    Public Property ExportLit() As List(Of v_img_toc)
        Get
            Return ExportList
        End Get
        Set(ByVal value As List(Of v_img_toc))
            ExportList = value
        End Set
    End Property

    Private Sub frmProcessExport_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwExport = Nothing
    End Sub

    Private Sub frmProcessExport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = String.Format("{0} 個檔案匯出中 ...", ExportList.Count)
        If Not bwExport.IsBusy Then
            pb.Value = 0
            bwExport.RunWorkerAsync()
        End If
    End Sub

    Event FileCopyCompleted(perc As Integer)
    Event FileCopyProcess(sourcePath As String, targetPath As String, fileName As String, perc As Integer)
    Sub OnFileCopyCompleted(perc As Integer) Handles Me.FileCopyCompleted
        BeginInvoke(Sub()
                        pb.Value = perc
                    End Sub)
    End Sub

    Sub OnFileCopyProcess(sourcePath As String, targetPath As String, fileName As String, perc As Integer) Handles Me.FileCopyProcess


    End Sub

    Private Sub bwExport_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwExport.DoWork
        Dim rs As New ReturnStatus
        Try
            Dim total_count As Integer = ExportLit.Count
            Dim current_count As Integer = 0
            Dim perc As Integer
            If Not ExportPath.EndsWith("\") Then
                ExportPath &= "\"
            End If
            Dim targetDirPath As String = ExportPath
            If HasMainFolder Then
                targetDirPath = String.Format("{0}Index_Photo\", targetDirPath)
            End If
            If Not My.Computer.FileSystem.DirectoryExists(targetDirPath) Then
                My.Computer.FileSystem.CreateDirectory(targetDirPath)
            End If
            For Each item In ExportLit
                current_count += 1
                perc = Math.Round((current_count / total_count) * 100, 0)
                Dim sourceDirPath As String = Trim(item.directory_path & "")
                Dim sourceFilePath As String = ""
                If Not sourceDirPath.EndsWith("\") Then
                    sourceDirPath &= "\"
                End If
                Dim sourceFileName As String = Trim(item.file_name & "")
                sourceFilePath = String.Format("{0}{1}", sourceDirPath, sourceFileName)
                Dim f As New FileInfo(sourceFilePath)
                If f.Exists Then
                    Dim file_name As String = item.file_name
                    Dim target_dir_path As String = targetDirPath
                    Dim target_file_path As String = ""
                    If HasCustomerFolder Then
                        Dim cust_id As String = Trim(item.cust_id & "")
                        Dim cust_name As String = Trim(item.cust_name & "")
                        target_dir_path = String.Format("{0}{1}-{2}\", target_dir_path, cust_id, cust_name)
                    End If
                    target_file_path = String.Format("{0}{1}", target_dir_path, file_name)

                    RaiseEvent FileCopyProcess(sourceDirPath, target_dir_path, file_name, perc)
                    If Not My.Computer.FileSystem.DirectoryExists(target_dir_path) Then
                        My.Computer.FileSystem.CreateDirectory(target_dir_path)
                    End If
                    f.CopyTo(target_file_path, True)
                End If
            Next
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwExport_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwExport.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "匯出圖檔失敗", MessageBoxButtons.OK)
                            Me.DialogResult = Windows.Forms.DialogResult.Cancel
                            Me.Close()
                        End If

                    End Sub)
    End Sub
End Class