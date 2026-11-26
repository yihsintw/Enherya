<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucImageViewer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucImageViewer))
        Dim UltraToolTipInfo1 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("從本機載入現有圖片", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim UltraToolTipInfo2 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("從影像裝置截取圖片", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pbxImage = New System.Windows.Forms.PictureBox
        Me.btnBrowse = New System.Windows.Forms.Button
        Me.btnCAM = New System.Windows.Forms.Button
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.Panel1.SuspendLayout()
        CType(Me.pbxImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnBrowse)
        Me.Panel1.Controls.Add(Me.btnCAM)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel1.Location = New System.Drawing.Point(320, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(35, 240)
        Me.Panel1.TabIndex = 10
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "no_picture")
        '
        'pbxImage
        '
        Me.pbxImage.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pbxImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbxImage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbxImage.Image = Global.ImageRepository.My.Resources.Resources.no_picture
        Me.pbxImage.InitialImage = CType(resources.GetObject("pbxImage.InitialImage"), System.Drawing.Image)
        Me.pbxImage.Location = New System.Drawing.Point(0, 0)
        Me.pbxImage.Name = "pbxImage"
        Me.pbxImage.Size = New System.Drawing.Size(320, 240)
        Me.pbxImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxImage.TabIndex = 9
        Me.pbxImage.TabStop = False
        '
        'btnBrowse
        '
        Me.btnBrowse.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnBrowse.Image = Global.ImageRepository.My.Resources.Resources.folder
        Me.btnBrowse.Location = New System.Drawing.Point(0, 190)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(35, 25)
        Me.btnBrowse.TabIndex = 0
        UltraToolTipInfo1.ToolTipText = "從本機載入現有圖片"
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnBrowse, UltraToolTipInfo1)
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'btnCAM
        '
        Me.btnCAM.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnCAM.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCAM.Image = Global.ImageRepository.My.Resources.Resources.camera3
        Me.btnCAM.Location = New System.Drawing.Point(0, 215)
        Me.btnCAM.Name = "btnCAM"
        Me.btnCAM.Size = New System.Drawing.Size(35, 25)
        Me.btnCAM.TabIndex = 1
        UltraToolTipInfo2.ToolTipText = "從影像裝置截取圖片"
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnCAM, UltraToolTipInfo2)
        Me.btnCAM.UseVisualStyleBackColor = True
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'ucImageViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbxImage)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucImageViewer"
        Me.Size = New System.Drawing.Size(355, 240)
        Me.Panel1.ResumeLayout(False)
        CType(Me.pbxImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pbxImage As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCAM As System.Windows.Forms.Button
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager

End Class
