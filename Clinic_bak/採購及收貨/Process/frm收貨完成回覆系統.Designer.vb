<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm收貨完成回覆系統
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
        Me.components = New System.ComponentModel.Container()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pb = New Clinic13.ucProgressBar()
        Me.bwProcess = New System.ComponentModel.BackgroundWorker()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.ConnStatus = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UpdateStatus = New Infragistics.Win.Misc.UltraLabel()
        Me.bwConn = New System.ComponentModel.BackgroundWorker()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.txtStatus = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pb
        '
        Me.pb.Dock = System.Windows.Forms.DockStyle.Top
        Me.pb.Location = New System.Drawing.Point(0, 117)
        Me.pb.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.pb.Name = "pb"
        Me.pb.Size = New System.Drawing.Size(428, 36)
        Me.pb.TabIndex = 0
        '
        'bwProcess
        '
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 153)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(428, 83)
        Me.Panel1.TabIndex = 1
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 87.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 261.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.UltraLabel1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.UltraLabel2, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.UltraLabel5, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.ConnStatus, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.UltraLabel6, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.UpdateStatus, 2, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(428, 83)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance6.TextHAlignAsString = "Center"
        Appearance6.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance6
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel1.Location = New System.Drawing.Point(4, 4)
        Me.UltraLabel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(72, 33)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "分店"
        '
        'UltraLabel2
        '
        Appearance7.TextHAlignAsString = "Center"
        Appearance7.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance7
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel2.Location = New System.Drawing.Point(4, 45)
        Me.UltraLabel2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(72, 34)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "媛緹美"
        '
        'UltraLabel5
        '
        Appearance12.TextHAlignAsString = "Center"
        Appearance12.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance12
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel5.Location = New System.Drawing.Point(84, 4)
        Me.UltraLabel5.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(79, 33)
        Me.UltraLabel5.TabIndex = 0
        Me.UltraLabel5.Text = "連線狀態"
        '
        'ConnStatus
        '
        Appearance4.TextHAlignAsString = "Center"
        Appearance4.TextVAlignAsString = "Middle"
        Me.ConnStatus.Appearance = Appearance4
        Me.ConnStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ConnStatus.Location = New System.Drawing.Point(84, 45)
        Me.ConnStatus.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ConnStatus.Name = "ConnStatus"
        Me.ConnStatus.Size = New System.Drawing.Size(79, 34)
        Me.ConnStatus.TabIndex = 0
        '
        'UltraLabel6
        '
        Appearance13.TextHAlignAsString = "Left"
        Appearance13.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance13
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel6.Location = New System.Drawing.Point(171, 4)
        Me.UltraLabel6.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(253, 33)
        Me.UltraLabel6.TabIndex = 0
        Me.UltraLabel6.Text = "更新狀態"
        '
        'UpdateStatus
        '
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.TextVAlignAsString = "Middle"
        Me.UpdateStatus.Appearance = Appearance10
        Me.UpdateStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UpdateStatus.Location = New System.Drawing.Point(171, 45)
        Me.UpdateStatus.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.UpdateStatus.Name = "UpdateStatus"
        Me.UpdateStatus.Size = New System.Drawing.Size(253, 34)
        Me.UpdateStatus.TabIndex = 0
        '
        'bwConn
        '
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'txtStatus
        '
        Me.txtStatus.AutoSize = False
        Me.txtStatus.Dock = System.Windows.Forms.DockStyle.Top
        Me.txtStatus.Location = New System.Drawing.Point(0, 0)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtStatus.Multiline = True
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(428, 117)
        Me.txtStatus.TabIndex = 2
        '
        'frm收貨完成回覆系統
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(428, 236)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pb)
        Me.Controls.Add(Me.txtStatus)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "frm收貨完成回覆系統"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "收貨完成回覆系統"
        Me.Panel1.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pb As ucProgressBar
    Friend WithEvents bwProcess As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ConnStatus As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwConn As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UpdateStatus As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents txtStatus As Infragistics.Win.UltraWinEditors.UltraTextEditor
End Class
