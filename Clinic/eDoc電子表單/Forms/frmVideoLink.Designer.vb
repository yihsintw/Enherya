<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmVideoLink
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmVideoLink_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.btnAdd = New Infragistics.Win.Misc.UltraButton()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtVidName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtVidNum = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtVidLink = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwInsertData = New System.ComponentModel.BackgroundWorker()
        Me.frmVideoLink_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmVideoLink_Fill_Panel.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.txtVidName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.txtVidNum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.txtVidLink, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'frmVideoLink_Fill_Panel
        '
        '
        'frmVideoLink_Fill_Panel.ClientArea
        '
        Me.frmVideoLink_Fill_Panel.ClientArea.Controls.Add(Me.Panel7)
        Me.frmVideoLink_Fill_Panel.ClientArea.Controls.Add(Me.Panel4)
        Me.frmVideoLink_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmVideoLink_Fill_Panel.ClientArea.Controls.Add(Me.Panel5)
        Me.frmVideoLink_Fill_Panel.ClientArea.Controls.Add(Me.Panel6)
        Me.frmVideoLink_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmVideoLink_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmVideoLink_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmVideoLink_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmVideoLink_Fill_Panel.Location = New System.Drawing.Point(0, 0)
        Me.frmVideoLink_Fill_Panel.Name = "frmVideoLink_Fill_Panel"
        Me.frmVideoLink_Fill_Panel.Size = New System.Drawing.Size(439, 211)
        Me.frmVideoLink_Fill_Panel.TabIndex = 0
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 168)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(439, 38)
        Me.Panel7.TabIndex = 6
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnCancel, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnAdd, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(439, 38)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'btnCancel
        '
        Appearance20.Image = Global.Clinic13.My.Resources.Resources.x_square_icon
        Me.btnCancel.Appearance = Appearance20
        Me.btnCancel.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(222, 3)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(99, 32)
        Me.btnCancel.TabIndex = 1
        Me.btnCancel.Text = "取消"
        '
        'btnAdd
        '
        Appearance21.Image = Global.Clinic13.My.Resources.Resources.media_video_icon
        Me.btnAdd.Appearance = Appearance21
        Me.btnAdd.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(124, 3)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(92, 32)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "新增"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.txtVidName)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 84)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(439, 28)
        Me.Panel5.TabIndex = 2
        '
        'txtVidName
        '
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtVidName.Appearance = Appearance16
        Me.txtVidName.AutoSize = False
        Me.txtVidName.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtVidName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtVidName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtVidName.Location = New System.Drawing.Point(0, 0)
        Me.txtVidName.Name = "txtVidName"
        Me.txtVidName.Size = New System.Drawing.Size(439, 28)
        Me.txtVidName.TabIndex = 0
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.UltraLabel2)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 56)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(439, 28)
        Me.Panel6.TabIndex = 5
        '
        'UltraLabel2
        '
        Appearance19.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance19
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(137, 28)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "影片說明"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtVidNum)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 140)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(439, 28)
        Me.Panel4.TabIndex = 3
        '
        'txtVidNum
        '
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtVidNum.Appearance = Appearance17
        Me.txtVidNum.AutoSize = False
        Me.txtVidNum.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtVidNum.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVidNum.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtVidNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtVidNum.Location = New System.Drawing.Point(0, 0)
        Me.txtVidNum.Name = "txtVidNum"
        Me.txtVidNum.Size = New System.Drawing.Size(191, 28)
        Me.txtVidNum.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 112)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(439, 28)
        Me.Panel3.TabIndex = 2
        '
        'UltraLabel3
        '
        Appearance14.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance14
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(137, 28)
        Me.UltraLabel3.TabIndex = 0
        Me.UltraLabel3.Text = "影片編號"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtVidLink)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 28)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(439, 28)
        Me.Panel2.TabIndex = 1
        '
        'txtVidLink
        '
        Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtVidLink.Appearance = Appearance18
        Me.txtVidLink.AutoSize = False
        Me.txtVidLink.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtVidLink.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtVidLink.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtVidLink.Location = New System.Drawing.Point(0, 0)
        Me.txtVidLink.Name = "txtVidLink"
        Me.txtVidLink.Size = New System.Drawing.Size(439, 28)
        Me.txtVidLink.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(439, 28)
        Me.Panel1.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance15.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance15
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(137, 28)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "影片連結(Url)"
        '
        'bwInsertData
        '
        '
        'frmVideoLink
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(439, 211)
        Me.Controls.Add(Me.frmVideoLink_Fill_Panel)
        Me.KeyPreview = True
        Me.Name = "frmVideoLink"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "影片連結"
        Me.frmVideoLink_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmVideoLink_Fill_Panel.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        CType(Me.txtVidName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.txtVidNum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtVidLink, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents frmVideoLink_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtVidLink As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtVidName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtVidNum As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel7 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAdd As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwInsertData As System.ComponentModel.BackgroundWorker
End Class
