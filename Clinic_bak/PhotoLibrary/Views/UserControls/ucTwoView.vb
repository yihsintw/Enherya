Imports System.IO

Public Class ucTwoView

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Private Sub ucOneView_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim aa As String = ""
        'Dim bb As String = " "
        'Dim cc As String = ""
    End Sub

    Enum enuPlaceLocation
        LeftPanel
        RightPanel
    End Enum

    Dim placeLocation As enuPlaceLocation = enuPlaceLocation.LeftPanel

    Dim ucLeft As ucPhotoViewer = Nothing
    Dim ucRight As ucPhotoViewer = Nothing
    Sub Add(file_path As String)
        Dim fi As New FileInfo(file_path)

        Select Case placeLocation
            Case enuPlaceLocation.LeftPanel
                If ucLeft Is Nothing Then
                    Dim uc As New ucPhotoViewer(fi)
                    uc.Dock = DockStyle.Fill
                    uc.Anchor = AnchorStyles.None
                    uc.Width = tblPanel.Width
                    uc.Height = tblPanel.Height
                    ucLeft = uc
                Else
                    ucLeft.RefreshImage(fi)
                End If
                If tblPanel.GetControlFromPosition(0, 0) Is Nothing Then
                    tblPanel.Controls.Add(ucLeft, 0, 0)
                End If

                placeLocation = enuPlaceLocation.RightPanel
            Case enuPlaceLocation.RightPanel
                If ucRight Is Nothing Then
                    Dim uc As New ucPhotoViewer(fi)
                    uc.Dock = DockStyle.Fill
                    uc.Anchor = AnchorStyles.None
                    uc.Width = tblPanel.Width
                    uc.Height = tblPanel.Height
                    ucRight = uc
                Else
                    ucRight.RefreshImage(fi)
                End If
                If tblPanel.GetControlFromPosition(1, 0) Is Nothing Then
                    tblPanel.Controls.Add(ucRight, 1, 0)
                End If

                placeLocation = enuPlaceLocation.LeftPanel
        End Select

    End Sub
End Class
