<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F23_OrderConfirm
    Inherits BaseForm ' System.Windows.Forms.Form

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
        Me.Button1 = New System.Windows.Forms.Button
        Me.btnConsulting = New System.Windows.Forms.Button
        Me.btnPrevious = New System.Windows.Forms.Button
        Me.pnlContent = New System.Windows.Forms.Panel
        Me.pnlNavigate.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlNavigate
        '
        Me.pnlNavigate.BackColor = System.Drawing.Color.Snow
        Me.pnlNavigate.Controls.Add(Me.Button1)
        Me.pnlNavigate.Controls.Add(Me.btnConsulting)
        Me.pnlNavigate.Controls.Add(Me.btnPrevious)
        Me.pnlNavigate.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlNavigate.Location = New System.Drawing.Point(0, 0)
        Me.pnlNavigate.Name = "pnlNavigate"
        Me.pnlNavigate.Size = New System.Drawing.Size(753, 40)
        Me.pnlNavigate.TabIndex = 0
        '
        'Button1
        '
        Me.Button1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(169, 0)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(110, 40)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "取消訂單"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnConsulting
        '
        Me.btnConsulting.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnConsulting.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConsulting.Location = New System.Drawing.Point(637, 0)
        Me.btnConsulting.Name = "btnConsulting"
        Me.btnConsulting.Size = New System.Drawing.Size(116, 40)
        Me.btnConsulting.TabIndex = 1
        Me.btnConsulting.Text = "預約時間"
        Me.btnConsulting.UseVisualStyleBackColor = True
        '
        'btnPrevious
        '
        Me.btnPrevious.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnPrevious.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrevious.Location = New System.Drawing.Point(0, 0)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(169, 40)
        Me.btnPrevious.TabIndex = 0
        Me.btnPrevious.Text = "回建議療程"
        Me.btnPrevious.UseVisualStyleBackColor = True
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
        'F23_TreatConsult
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(753, 336)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlNavigate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.Name = "F23_TreatConsult"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "確認訂單"
        Me.pnlNavigate.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlNavigate As System.Windows.Forms.Panel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents btnConsulting As System.Windows.Forms.Button
    Friend WithEvents btnPrevious As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
