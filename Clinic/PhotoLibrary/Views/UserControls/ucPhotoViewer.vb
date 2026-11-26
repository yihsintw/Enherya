Imports System.IO

Public Class ucPhotoViewer
    Implements IDisposable

    Sub New(sender As FileInfo)
        InitializeComponent()
        fi = sender
    End Sub

    Private _img As Image
    Public Property img() As Image
        Get
            Return _img
        End Get
        Set(ByVal value As Image)
            _img = value
        End Set
    End Property
    Private _fi As FileInfo
    Public Property fi() As FileInfo
        Get
            Return _fi
        End Get
        Set(ByVal value As FileInfo)
            _fi = value
        End Set
    End Property
    Public Sub RestoreImageSize()
        pbxImage.Dock = DockStyle.Fill
        Dim w = pbxImage.Width
        Dim h = pbxImage.Height
        pbxImage.Dock = DockStyle.None
        pbxImage.Width = w
        pbxImage.Height = h
        pbxImage.Dock = DockStyle.Fill
    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "還原"
               RestoreImageSize
            Case "放大"
                pbxImage.Dock = DockStyle.None
                pbxImage.Width += 20%
                pbxImage.Height += 20%
                If Panel1.Width - pbxImage.Width >= 0 Then
                    pbxImage.Left = (Panel1.Width - pbxImage.Width) / 2
                Else
                    pbxImage.Left = 0
                End If
            Case "縮小"
                pbxImage.Dock = DockStyle.None
                pbxImage.Width -= 20%
                pbxImage.Height -= 20%
                Panel1.Update()
                If Panel1.Width - pbxImage.Width >= 0 Then
                    pbxImage.Left = (Panel1.Width - pbxImage.Width) / 2
                Else
                    pbxImage.Left = 0
                End If
            Case "轉左"
                Dim w = pbxImage.Width
                Dim h = pbxImage.Height ' CType(pbxImage.Image, Bitmap).Height
                CType(pbxImage.Image, Bitmap).RotateFlip(RotateFlipType.Rotate90FlipXY)
                pbxImage.Refresh()
            Case "轉右"
                Dim w = pbxImage.Width
                Dim h = pbxImage.Height ' CType(pbxImage.Image, Bitmap).Height
                CType(pbxImage.Image, Bitmap).RotateFlip(RotateFlipType.Rotate90FlipNone)
                pbxImage.Refresh()
        End Select
        Panel1.Update()
    End Sub

    Private Sub ucPhotoViewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        If fi IsNot Nothing Then
            Dim fs As New FileStream(fi.FullName, FileMode.Open, FileAccess.Read)
            img = Image.FromStream(fs)
            pbxImage.Image = img
            pbxImage.Dock = DockStyle.Fill
            pbxImage.Width = Panel1.Width
            pbxImage.Height = Panel1.Height

            fs.Close()
        Else

        End If
        RestoreImageSize()
    End Sub

    Public Sub RefreshImage(fi As FileInfo)
        Me.fi = fi
        If pbxImage.Image IsNot Nothing Then
            CType(pbxImage.Image, Image).Dispose()
            pbxImage.Image = Nothing
        End If
        If fi IsNot Nothing Then
            Dim fs As New FileStream(fi.FullName, FileMode.Open, FileAccess.Read)
            img = Image.FromStream(fs)
            pbxImage.Image = img
            pbxImage.Refresh()
            fs.Close()
            fs.Dispose()
            fs = Nothing
        End If

    End Sub

    Private m_PanStartPoint As New Point

    Private Sub pbxImage_Disposed(sender As Object, e As EventArgs) Handles pbxImage.Disposed

    End Sub
    Private Sub pbxImage_MouseDown(sender As Object, e As MouseEventArgs) Handles pbxImage.MouseDown
        m_PanStartPoint = New Point(e.X, e.Y)
    End Sub

    Private Sub pbxImage_MouseMove(sender As Object, e As MouseEventArgs) Handles pbxImage.MouseMove
        If e.Button = Windows.Forms.MouseButtons.Left Then
            'If CType(UltraToolbarsManager1.Tools("移動"), StateButtonTool).Checked Then
            'Here we get the change in coordinates.
            'We multiply it by -1 because of how the panels autoscroll works.
            'Dim DeltaX As Integer = (e.X - m_PanStartPoint.X) * -1
            'Dim DeltaY As Integer = (e.Y - m_PanStartPoint.Y) * -1
            Dim DeltaX As Integer = (m_PanStartPoint.X - e.X)
            Dim DeltaY As Integer = (m_PanStartPoint.Y - e.Y)
            'Set the new autoscroll position.
            'ALWAYS pass positive integers to the panels autoScrollPosition method
            Panel1.AutoScrollPosition =
                    New Drawing.Point((DeltaX - Panel1.AutoScrollPosition.X),
                                      (DeltaY - Panel1.AutoScrollPosition.Y))
            'End If
        End If
    End Sub

    Private Sub pbxImage_DoubleClick(sender As Object, e As EventArgs) Handles pbxImage.DoubleClick
        Dim f As FileInfo = fi
        Dim frm As New frmImageViewer(f)
        frm.img = pbxImage.Image
        frm.Show(Me)
    End Sub

    Private Sub ucPhotoViewer_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        'If pbxImage.Image IsNot Nothing Then
        '    CType(pbxImage.Image, Image).Dispose()
        '    pbxImage.Image = Nothing
        'End If
    End Sub
End Class
