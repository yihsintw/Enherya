<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F21_NewCustomer
    Inherits BaseForm 'Inherits System.Windows.Forms.Form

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
        Me.pnlNavigate = New System.Windows.Forms.Panel
        Me.btnInsert = New System.Windows.Forms.Button
        Me.btnCenter = New System.Windows.Forms.Button
        Me.pnlContent = New System.Windows.Forms.Panel
        Me.btnHome = New System.Windows.Forms.Button
        Me.pnlNavigate.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlNavigate
        '
        Me.pnlNavigate.BackColor = System.Drawing.Color.Snow
        Me.pnlNavigate.Controls.Add(Me.btnHome)
        Me.pnlNavigate.Controls.Add(Me.btnInsert)
        Me.pnlNavigate.Controls.Add(Me.btnCenter)
        Me.pnlNavigate.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlNavigate.Location = New System.Drawing.Point(0, 0)
        Me.pnlNavigate.Name = "pnlNavigate"
        Me.pnlNavigate.Size = New System.Drawing.Size(753, 40)
        Me.pnlNavigate.TabIndex = 0
        '
        'btnInsert
        '
        Me.btnInsert.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnInsert.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInsert.Location = New System.Drawing.Point(654, 0)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(99, 40)
        Me.btnInsert.TabIndex = 2
        Me.btnInsert.Text = "新增"
        Me.btnInsert.UseVisualStyleBackColor = True
        '
        'btnCenter
        '
        Me.btnCenter.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnCenter.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCenter.Location = New System.Drawing.Point(0, 0)
        Me.btnCenter.Name = "btnCenter"
        Me.btnCenter.Size = New System.Drawing.Size(130, 40)
        Me.btnCenter.TabIndex = 0
        Me.btnCenter.Text = "回診療中心"
        Me.btnCenter.UseVisualStyleBackColor = True
        '
        'pnlContent
        '
        Me.pnlContent.AutoScroll = True
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(0, 40)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(753, 296)
        Me.pnlContent.TabIndex = 0
        '
        'btnHome
        '
        Me.btnHome.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnHome.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHome.Location = New System.Drawing.Point(130, 0)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(93, 40)
        Me.btnHome.TabIndex = 3
        Me.btnHome.Text = "回主頁"
        Me.btnHome.UseVisualStyleBackColor = True
        '
        'F21_NewCustomer
        '
        Me.AcceptButton = Me.btnInsert
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(753, 336)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlNavigate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.Name = "F21_NewCustomer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "建立新客戶"
        Me.pnlNavigate.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlNavigate As System.Windows.Forms.Panel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents btnCenter As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents btnHome As System.Windows.Forms.Button
End Class
