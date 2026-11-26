Imports System.IO
Imports Infragistics.Win.UltraWinToolbars

Public Class frmImageViewer
    Implements IDisposable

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

    Sub New(sender As FileInfo)
        InitializeComponent()
        fi = sender
    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "還原"
                pbxImage.Width = Panel1.Width
                pbxImage.Height = Panel1.Height
                pbxImage.Dock = DockStyle.Fill
                pbxImage.Dock = DockStyle.None
            Case "放大"
                'pbxImage.Dock = DockStyle.None
                pbxImage.Width += 20%
                pbxImage.Height += 20%
                If Panel1.Width - pbxImage.Width >= 0 Then
                    pbxImage.Left = (Panel1.Width - pbxImage.Width) / 2
                End If
                Me.Update()
            Case "縮小"
                'pbxImage.Dock = DockStyle.None
                pbxImage.Width -= 20%
                pbxImage.Height -= 20%
                If Panel1.Width - pbxImage.Width >= 0 Then
                    pbxImage.Left = (Panel1.Width - pbxImage.Width) / 2
                End If
                Me.Update()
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
    End Sub

    Private Sub frmImageViewer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        'If pbxImage.Image IsNot Nothing Then
        '    CType(pbxImage.Image, Image).Dispose()
        '    pbxImage.Image = Nothing
        'End If
        'Me.Dispose()
        'GC.Collect()
    End Sub

    Private Sub frmImageViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If img Is Nothing Then
            Dim fs As New FileStream(fi.FullName, FileMode.Open, FileAccess.Read)
            img = Image.FromStream(fs)
            fs.Close()
        End If
        pbxImage.Image = img

        pbxImage.Width = Panel1.Width
        pbxImage.Height = Panel1.Height
        'pbxImage.Dock = DockStyle.Fill
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private m_PanStartPoint As New Point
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

    Private Sub frmImageViewer_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        'If pbxImage.Image IsNot Nothing Then
        '    CType(pbxImage.Image, Image).Dispose()
        '    pbxImage.Image = Nothing
        'End If
    End Sub
End Class