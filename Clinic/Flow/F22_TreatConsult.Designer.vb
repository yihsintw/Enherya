<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F22_TreatConsult
    Inherits BaseForm 'System.Windows.Forms.Form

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
        Me.btnOrderConfirm = New System.Windows.Forms.Button
        Me.btnExistingCustomer = New System.Windows.Forms.Button
        Me.pnlContent = New System.Windows.Forms.Panel
        Me.pnlNavigate.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlNavigate
        '
        Me.pnlNavigate.BackColor = System.Drawing.Color.Snow
        Me.pnlNavigate.Controls.Add(Me.btnOrderConfirm)
        Me.pnlNavigate.Controls.Add(Me.btnExistingCustomer)
        Me.pnlNavigate.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlNavigate.Location = New System.Drawing.Point(0, 0)
        Me.pnlNavigate.Name = "pnlNavigate"
        Me.pnlNavigate.Size = New System.Drawing.Size(753, 40)
        Me.pnlNavigate.TabIndex = 0
        '
        'btnOrderConfirm
        '
        Me.btnOrderConfirm.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnOrderConfirm.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOrderConfirm.Location = New System.Drawing.Point(637, 0)
        Me.btnOrderConfirm.Name = "btnOrderConfirm"
        Me.btnOrderConfirm.Size = New System.Drawing.Size(116, 40)
        Me.btnOrderConfirm.TabIndex = 1
        Me.btnOrderConfirm.Text = "確認訂單"
        Me.btnOrderConfirm.UseVisualStyleBackColor = True
        '
        'btnExistingCustomer
        '
        Me.btnExistingCustomer.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnExistingCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExistingCustomer.Location = New System.Drawing.Point(0, 0)
        Me.btnExistingCustomer.Name = "btnExistingCustomer"
        Me.btnExistingCustomer.Size = New System.Drawing.Size(169, 40)
        Me.btnExistingCustomer.TabIndex = 0
        Me.btnExistingCustomer.Text = "回客戶資本資料"
        Me.btnExistingCustomer.UseVisualStyleBackColor = True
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
        'F22_TreatConsult
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(753, 336)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlNavigate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.Name = "F22_TreatConsult"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "建議療程"
        Me.pnlNavigate.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlNavigate As System.Windows.Forms.Panel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents btnOrderConfirm As System.Windows.Forms.Button
    Friend WithEvents btnExistingCustomer As System.Windows.Forms.Button
End Class
