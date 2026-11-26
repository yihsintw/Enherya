Public Class frmFullScreen
    Implements IDisposable

    Private Sub frmFullScreen_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        For Each item In pnlContent.Controls
            If TypeOf (item) Is TableLayoutPanel Then
                Dim tbl As TableLayoutPanel = item
                For Each uc In tbl.Controls
                    If TypeOf (uc) Is ucPhotoViewer Then
                        CType(CType(uc, ucPhotoViewer).pbxImage.Image, Image).Dispose()
                        CType(uc, ucPhotoViewer).Dispose()
                    End If
                Next
            End If
        Next
        Me.Dispose()
        GC.Collect()
    End Sub

    Private Sub frmFullScreen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'For Each item As ucPhotoViewer In tblContent.Controls
        '    item.RestoreImageSize()
        'Next
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub frmFullScreen_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class