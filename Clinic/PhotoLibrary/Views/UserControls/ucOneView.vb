Imports System.IO

Public Class ucOneView
    Private file_path As String
    Public Property NewProperty() As String
        Get
            Return file_path
        End Get
        Set(ByVal value As String)
            file_path = value
        End Set
    End Property
    Sub New(filePath As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        file_path = filePath
    End Sub

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Private Sub ucOneView_DragOver(sender As Object, e As DragEventArgs) Handles Me.DragOver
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
    Private Sub ucOneView_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim uc As ucPhotoViewer = Nothing
        If Not String.IsNullOrEmpty(file_path) Then
            tblPanel.Controls.Clear()
            Dim fi As New FileInfo(file_path)
            uc = New ucPhotoViewer(fi)
            uc.Dock = DockStyle.Fill
            uc.Anchor = AnchorStyles.None
            uc.Width = tblPanel.Width
            uc.Height = tblPanel.Height

            tblPanel.Controls.Add(uc, 0, 0)
        End If
    End Sub

    Private Sub tblPanel_DragOver(sender As Object, e As DragEventArgs) Handles tblPanel.DragOver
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

    Private Sub ucOneView_DragLeave(sender As Object, e As EventArgs) Handles MyBase.DragLeave
       
    End Sub
End Class
