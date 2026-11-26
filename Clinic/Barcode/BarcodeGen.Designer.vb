<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BarcodeGen
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(BarcodeGen))
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraButton1 = New Infragistics.Win.Misc.UltraButton()
        Me.UltraExplorerBar1 = New Infragistics.Win.UltraWinExplorerBar.UltraExplorerBar()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtCodeText = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.pbxQR = New System.Windows.Forms.PictureBox()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pbxPdf417 = New System.Windows.Forms.PictureBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.pbxCode39 = New System.Windows.Forms.PictureBox()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.bw = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraExplorerBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtCodeText, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        Me.Panel8.SuspendLayout()
        CType(Me.pbxQR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.pbxPdf417, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel9.SuspendLayout()
        CType(Me.pbxCode39, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraButton1
        '
        Appearance4.BackColor = System.Drawing.Color.Green
        Appearance4.ForeColor = System.Drawing.Color.White
        Me.UltraButton1.Appearance = Appearance4
        Me.UltraButton1.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        Me.UltraButton1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.UltraButton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraButton1.Location = New System.Drawing.Point(0, 525)
        Me.UltraButton1.Name = "UltraButton1"
        Me.UltraButton1.Size = New System.Drawing.Size(352, 31)
        Me.UltraButton1.TabIndex = 0
        Me.UltraButton1.Text = "產生條碼"
        Me.UltraButton1.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'UltraExplorerBar1
        '
        Me.UltraExplorerBar1.Location = New System.Drawing.Point(135, 94)
        Me.UltraExplorerBar1.Name = "UltraExplorerBar1"
        Me.UltraExplorerBar1.Size = New System.Drawing.Size(8, 8)
        Me.UltraExplorerBar1.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtCodeText)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(352, 36)
        Me.Panel1.TabIndex = 2
        '
        'txtCodeText
        '
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtCodeText.Appearance = Appearance6
        Me.txtCodeText.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.txtCodeText.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCodeText.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtCodeText.Location = New System.Drawing.Point(109, 0)
        Me.txtCodeText.Name = "txtCodeText"
        Me.txtCodeText.Size = New System.Drawing.Size(243, 31)
        Me.txtCodeText.TabIndex = 1
        Me.txtCodeText.Text = "H01-03-01-04"
        '
        'UltraLabel1
        '
        Appearance7.TextHAlignAsString = "Right"
        Appearance7.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance7
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(109, 36)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "條碼文字:"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.Panel8)
        Me.Panel6.Controls.Add(Me.Panel7)
        Me.Panel6.Controls.Add(Me.PictureBox2)
        Me.Panel6.Controls.Add(Me.UltraLabel5)
        Me.Panel6.Controls.Add(Me.PictureBox1)
        Me.Panel6.Controls.Add(Me.UltraLabel4)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 324)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(352, 196)
        Me.Panel6.TabIndex = 7
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.pbxQR)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel8.Location = New System.Drawing.Point(0, 31)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(352, 166)
        Me.Panel8.TabIndex = 17
        '
        'pbxQR
        '
        Me.pbxQR.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pbxQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxQR.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbxQR.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbxQR.InitialImage = CType(resources.GetObject("pbxQR.InitialImage"), System.Drawing.Image)
        Me.pbxQR.Location = New System.Drawing.Point(0, 0)
        Me.pbxQR.Margin = New System.Windows.Forms.Padding(4)
        Me.pbxQR.Name = "pbxQR"
        Me.pbxQR.Size = New System.Drawing.Size(352, 166)
        Me.pbxQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxQR.TabIndex = 11
        Me.pbxQR.TabStop = False
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.UltraLabel6)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(352, 31)
        Me.Panel7.TabIndex = 16
        '
        'UltraLabel6
        '
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance5.ForeColor = System.Drawing.Color.Yellow
        Appearance5.TextHAlignAsString = "Center"
        Appearance5.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance5
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(352, 31)
        Me.UltraLabel6.TabIndex = 0
        Me.UltraLabel6.Text = "QR Code"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.PictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox2.InitialImage = CType(resources.GetObject("PictureBox2.InitialImage"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(352, 196)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 15
        Me.PictureBox2.TabStop = False
        '
        'UltraLabel5
        '
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance2.ForeColor = System.Drawing.Color.Yellow
        Appearance2.TextHAlignAsString = "Center"
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance2
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(352, 196)
        Me.UltraLabel5.TabIndex = 14
        Me.UltraLabel5.Text = "QR Code"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(352, 196)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 13
        Me.PictureBox1.TabStop = False
        '
        'UltraLabel4
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance1.ForeColor = System.Drawing.Color.Yellow
        Appearance1.TextHAlignAsString = "Center"
        Appearance1.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance1
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(352, 196)
        Me.UltraLabel4.TabIndex = 12
        Me.UltraLabel4.Text = "QR Code"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel2)
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 180)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(352, 144)
        Me.Panel3.TabIndex = 8
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.pbxPdf417)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 29)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(352, 111)
        Me.Panel2.TabIndex = 7
        '
        'pbxPdf417
        '
        Me.pbxPdf417.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pbxPdf417.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxPdf417.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbxPdf417.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbxPdf417.InitialImage = CType(resources.GetObject("pbxPdf417.InitialImage"), System.Drawing.Image)
        Me.pbxPdf417.Location = New System.Drawing.Point(0, 0)
        Me.pbxPdf417.Margin = New System.Windows.Forms.Padding(4)
        Me.pbxPdf417.Name = "pbxPdf417"
        Me.pbxPdf417.Size = New System.Drawing.Size(352, 111)
        Me.pbxPdf417.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxPdf417.TabIndex = 11
        Me.pbxPdf417.TabStop = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.UltraLabel2)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(352, 29)
        Me.Panel4.TabIndex = 6
        '
        'UltraLabel2
        '
        Appearance8.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance8.ForeColor = System.Drawing.Color.Yellow
        Appearance8.TextHAlignAsString = "Center"
        Appearance8.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance8
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(352, 29)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "二維條碼(PDF417)"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.Panel9)
        Me.Panel5.Controls.Add(Me.Panel10)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 36)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(352, 144)
        Me.Panel5.TabIndex = 9
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.pbxCode39)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 29)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(352, 111)
        Me.Panel9.TabIndex = 7
        '
        'pbxCode39
        '
        Me.pbxCode39.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pbxCode39.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxCode39.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbxCode39.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbxCode39.InitialImage = CType(resources.GetObject("pbxCode39.InitialImage"), System.Drawing.Image)
        Me.pbxCode39.Location = New System.Drawing.Point(0, 0)
        Me.pbxCode39.Margin = New System.Windows.Forms.Padding(4)
        Me.pbxCode39.Name = "pbxCode39"
        Me.pbxCode39.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.pbxCode39.Size = New System.Drawing.Size(352, 111)
        Me.pbxCode39.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxCode39.TabIndex = 11
        Me.pbxCode39.TabStop = False
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.UltraLabel3)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel10.Location = New System.Drawing.Point(0, 0)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(352, 29)
        Me.Panel10.TabIndex = 6
        '
        'UltraLabel3
        '
        Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance3.ForeColor = System.Drawing.Color.Yellow
        Appearance3.TextHAlignAsString = "Center"
        Appearance3.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance3
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(352, 29)
        Me.UltraLabel3.TabIndex = 0
        Me.UltraLabel3.Text = "條碼(Code39Standard)"
        '
        'bw
        '
        '
        'BarcodeGen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(352, 556)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.UltraExplorerBar1)
        Me.Controls.Add(Me.UltraButton1)
        Me.KeyPreview = True
        Me.Name = "BarcodeGen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "條碼產生器"
        CType(Me.UltraExplorerBar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.txtCodeText, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        CType(Me.pbxQR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.pbxPdf417, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        CType(Me.pbxCode39, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UltraButton1 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraExplorerBar1 As Infragistics.Win.UltraWinExplorerBar.UltraExplorerBar
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtCodeText As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents pbxQR As PictureBox
    Friend WithEvents Panel7 As Panel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pbxPdf417 As PictureBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents pbxCode39 As PictureBox
    Friend WithEvents Panel10 As Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bw As System.ComponentModel.BackgroundWorker
End Class
