Imports Infragistics.Win.AppStyling
Imports Infragistics.Win.AppStyling.Runtime

Public Class frmElecDocSetting
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key.ToLower()
            Case "close"
                Me.Close()
        End Select
    End Sub

    Private Sub frmElecDocSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim islFile As String = "Styles\IG.isl"
        'islFile = "Styles\TheBlues.isl"
        Infragistics.Win.AppStyling.StyleManager.Load(islFile, True)
    End Sub

    Private Sub btnDocMaintain_Click(sender As Object, e As EventArgs) Handles btnDocMaintain.Click
        pnlContent.Controls.Clear()
        Dim uc As New ucFormMaintain()
        uc.Dock = DockStyle.Fill
        pnlContent.Controls.Add(uc)
    End Sub
End Class
