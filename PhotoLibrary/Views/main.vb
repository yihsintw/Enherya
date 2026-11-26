Public Class main

    Private Sub main_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Dim ds As New ultrdatasource

        'lstMenu.DataBindings = bs
        InitLoad()
    End Sub

    Sub InitLoad()
        dsMenu.Rows.SetCount(2)
        dsMenu.Rows(0).SetCellValue("name", "未索引照片")
        dsMenu.Rows(1).SetCellValue("name", "已索引照片")
        grdMenu.Update()
        grdMenu.Rows(0).Selected = True
    End Sub

    Private Sub grdMenu_AfterSelectChange(sender As Object, e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdMenu.AfterSelectChange
        If grdMenu.Selected.Rows.Count > 0 Then
            Dim selected As String = grdMenu.Selected.Rows(0).Cells("name").Value
            pnlContent.Controls.Clear()
            Select Case selected
                Case "未索引照片"
                    Dim uc As New ucUnindexPhotos
                    uc.Dock = DockStyle.Fill
                    pnlContent.Controls.Add(uc)
                Case "已索引照片"
            End Select
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "設定"
        End Select
    End Sub
End Class
