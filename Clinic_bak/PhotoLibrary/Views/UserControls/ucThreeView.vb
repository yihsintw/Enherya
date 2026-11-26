Imports System.IO

Public Class ucThreeView

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub ucOneView_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Enum enuPlaceLocation
        LeftPanel
        MiddlePanel
        RightPanel
    End Enum

    Dim placeLocation As enuPlaceLocation = enuPlaceLocation.LeftPanel

    Dim ucLeft As ucPhotoViewer = Nothing
    Dim ucRight As ucPhotoViewer = Nothing
    Dim ucMiddle As ucPhotoViewer = Nothing

    Sub Add(file_path As String)
        Dim fi As New FileInfo(file_path)

        Select Case placeLocation
            Case enuPlaceLocation.LeftPanel
                If ucLeft Is Nothing Then
                    Dim uc As New ucPhotoViewer(fi)
                    uc.Dock = DockStyle.Fill
                    uc.Width = tblPanel.Width / 3
                    'uc.Height = tblPanel.Height
                    'uc.pbxImage.Anchor = AnchorStyles.Left
                    ucLeft = uc
                Else
                    ucLeft.RefreshImage(fi)
                End If
                If tblPanel.GetControlFromPosition(0, 0) Is Nothing Then
                    tblPanel.Controls.Add(ucLeft, 0, 0)
                End If

                placeLocation = enuPlaceLocation.MiddlePanel
            Case enuPlaceLocation.MiddlePanel
                If ucMiddle Is Nothing Then
                    Dim uc As New ucPhotoViewer(fi)
                    uc.Dock = DockStyle.Fill
                    'uc.pbxImage.Anchor = AnchorStyles.Left
                    uc.Width = tblPanel.Width / 3
                    'uc.Height = tblPanel.Height
                    ucMiddle = uc
                Else
                    ucMiddle.RefreshImage(fi)
                End If
                If tblPanel.GetControlFromPosition(1, 0) Is Nothing Then
                    tblPanel.Controls.Add(ucMiddle, 1, 0)
                End If

                placeLocation = enuPlaceLocation.RightPanel
            Case enuPlaceLocation.RightPanel
                If ucRight Is Nothing Then
                    Dim uc As New ucPhotoViewer(fi)
                    uc.Dock = DockStyle.Fill
                    'uc.pbxImage.Anchor = AnchorStyles.Left
                    uc.Width = tblPanel.Width / 3
                    'uc.Height = tblPanel.Height
                    ucRight = uc
                Else
                    ucRight.RefreshImage(fi)
                End If
                If tblPanel.GetControlFromPosition(2, 0) Is Nothing Then
                    tblPanel.Controls.Add(ucRight, 2, 0)
                End If

                placeLocation = enuPlaceLocation.LeftPanel
        End Select

    End Sub
End Class
