<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucImageViewerOnly
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucImageViewerOnly))
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pbxImage = New Infragistics.Win.UltraWinEditors.UltraPictureBox
        Me.SuspendLayout()
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "no_picture")
        '
        'pbxImage
        '
        Me.pbxImage.BorderShadowColor = System.Drawing.Color.Empty
        Me.pbxImage.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.pbxImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbxImage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbxImage.Location = New System.Drawing.Point(0, 0)
        Me.pbxImage.Name = "pbxImage"
        Me.pbxImage.Size = New System.Drawing.Size(305, 255)
        Me.pbxImage.TabIndex = 0
        '
        'ucImageViewerOnly
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbxImage)
        Me.Name = "ucImageViewerOnly"
        Me.Size = New System.Drawing.Size(305, 255)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents pbxImage As Infragistics.Win.UltraWinEditors.UltraPictureBox

End Class
