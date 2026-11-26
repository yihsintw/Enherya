Public Class frmExportPhoto
    Private _export_count As Integer
    Public Property export_count() As Integer
        Get
            Return _export_count
        End Get
        Set(ByVal value As Integer)
            _export_count = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "取消"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub btnBrowsing_Click(sender As Object, e As EventArgs) Handles btnBrowsing.Click
        Dim dlg As New FolderBrowserDialog
        If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.Cancel Then
            Exit Sub
        End If
        Dim dir_path As String = dlg.SelectedPath
        txtTargetDirectory.Text = dir_path
    End Sub

    Private _ExportPath As String
    Public Property ExportPath() As String
        Get
            Return _ExportPath
        End Get
        Set(ByVal value As String)
            _ExportPath = value
        End Set
    End Property

    Private _HasMainDirectory As Boolean = True
    Public Property HasMainDirectory() As Boolean
        Get
            Return _HasMainDirectory
        End Get
        Set(ByVal value As Boolean)
            _HasMainDirectory = value
        End Set
    End Property

    Private _HasCustomerDirectory As Boolean = True
    Public Property HasCustomerDirectory() As Boolean
        Get
            Return _HasCustomerDirectory
        End Get
        Set(ByVal value As Boolean)
            _HasCustomerDirectory = value
        End Set
    End Property



    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If String.IsNullOrEmpty(txtTargetDirectory.Text) Then
            MessageBox.Show("匯出路徑不可空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        ExportPath = txtTargetDirectory.Text
        If Not My.Computer.FileSystem.DirectoryExists(ExportPath) Then
            MessageBox.Show(String.Format("指定的匯出目錄[{0}]不存在", ExportPath), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
            Exit Sub
        End If
        HasMainDirectory = chkCreateMainDirectory.Checked
        HasCustomerDirectory = chkCreateCustomerDirectory.Checked
        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub frmExportPhoto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = String.Format("匯出 {0} 個圖檔", export_count)
    End Sub
End Class