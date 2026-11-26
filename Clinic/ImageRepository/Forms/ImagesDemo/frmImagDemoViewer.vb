Imports BeautyBase
Imports BeautyDAL
Public Class frmImagDemoViewer

    Delegate Sub delegExitToMenu()

    Sub ExitToMenu()
        Me.Close()
    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                If Me.InvokeRequired Then
                    Me.Invoke(New delegExitToMenu(AddressOf ExitToMenu))
                Else
                    Me.Close()
                End If
            Case "mnuDemo"
                pnlMain.Controls.Clear()
                Dim uc As New ucImageDemo
                uc.Name = "ucImageDemo"
                uc.Dock = DockStyle.Fill
                pnlMain.Controls.Add(uc)
            Case "mnuSetting"
                If Not Emp.Permission("ImgDemoSet", Emp.enuPermissionType.enable_access, True) Then
                    Exit Sub
                End If

                pnlMain.Controls.Clear()
                Dim uc As New ucImageSetting
                uc.Name = "ucImageSetting"
                uc.Dock = DockStyle.Fill
                pnlMain.Controls.Add(uc)
        End Select
    End Sub

    Private Sub frmImagDemoViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub
    Sub InitLoad()
        '先載入成果展示
        Dim uc As New ucImageDemo()
        uc.Name = "ucImageDemo"
        uc.Dock = DockStyle.Fill
        pnlMain.Controls.Clear()
        pnlMain.Controls.Add(uc)
    End Sub
End Class