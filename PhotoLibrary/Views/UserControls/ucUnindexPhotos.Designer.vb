<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucUnindexPhotos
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucUnindexPhotos))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFindUnindex = New Infragistics.Win.Misc.UltraButton()
        Me.bwLoadUnindex = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFindUnindex)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(922, 34)
        Me.Panel1.TabIndex = 0
        '
        'btnFindUnindex
        '
        Appearance1.Image = CType(resources.GetObject("Appearance1.Image"), Object)
        Me.btnFindUnindex.Appearance = Appearance1
        Me.btnFindUnindex.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnFindUnindex.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnFindUnindex.Location = New System.Drawing.Point(0, 0)
        Me.btnFindUnindex.Name = "btnFindUnindex"
        Me.btnFindUnindex.Size = New System.Drawing.Size(171, 34)
        Me.btnFindUnindex.TabIndex = 0
        Me.btnFindUnindex.Text = "載入未索引照片檔"
        '
        'ucUnindexPhotos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucUnindexPhotos"
        Me.Size = New System.Drawing.Size(922, 334)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnFindUnindex As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoadUnindex As System.ComponentModel.BackgroundWorker

End Class
