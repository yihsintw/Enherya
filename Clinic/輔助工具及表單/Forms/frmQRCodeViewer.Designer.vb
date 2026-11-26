<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmQRCodeViewer
    Inherits System.Windows.Forms.Form

    'Form 覆寫 Dispose 以清除元件清單。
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

    'Windows Form 設計工具的必要項
    Private components As System.ComponentModel.IContainer

    '注意: 以下為 Windows Form 設計工具所需的程序
    '可以使用 Windows Form 設計工具進行修改。
    '請不要使用程式碼編輯器進行修改。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.grpInput = New System.Windows.Forms.GroupBox()
        Me.nudPixelSize = New System.Windows.Forms.NumericUpDown()
        Me.lblPixelSize = New System.Windows.Forms.Label()
        Me.btnGenerate = New System.Windows.Forms.Button()
        Me.txtUrl = New System.Windows.Forms.TextBox()
        Me.lblUrl = New System.Windows.Forms.Label()
        Me.grpPreview = New System.Windows.Forms.GroupBox()
        Me.picQRCode = New System.Windows.Forms.PictureBox()
        Me.grpOutput = New System.Windows.Forms.GroupBox()
        Me.cboImageFormat = New System.Windows.Forms.ComboBox()
        Me.lblImageFormat = New System.Windows.Forms.Label()
        Me.btnCopy = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwCheckFileUploadStatus = New System.ComponentModel.BackgroundWorker()
        Me.grpInput.SuspendLayout()
        CType(Me.nudPixelSize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpPreview.SuspendLayout()
        CType(Me.picQRCode, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpOutput.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpInput
        '
        Me.grpInput.Controls.Add(Me.nudPixelSize)
        Me.grpInput.Controls.Add(Me.lblPixelSize)
        Me.grpInput.Controls.Add(Me.btnGenerate)
        Me.grpInput.Controls.Add(Me.txtUrl)
        Me.grpInput.Controls.Add(Me.lblUrl)
        Me.grpInput.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpInput.Location = New System.Drawing.Point(10, 10)
        Me.grpInput.Name = "grpInput"
        Me.grpInput.Padding = New System.Windows.Forms.Padding(10)
        Me.grpInput.Size = New System.Drawing.Size(364, 10)
        Me.grpInput.TabIndex = 0
        Me.grpInput.TabStop = False
        Me.grpInput.Text = "輸入設定"
        Me.grpInput.Visible = False
        '
        'nudPixelSize
        '
        Me.nudPixelSize.Location = New System.Drawing.Point(100, 75)
        Me.nudPixelSize.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
        Me.nudPixelSize.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.nudPixelSize.Name = "nudPixelSize"
        Me.nudPixelSize.Size = New System.Drawing.Size(120, 28)
        Me.nudPixelSize.TabIndex = 2
        Me.nudPixelSize.Value = New Decimal(New Integer() {20, 0, 0, 0})
        '
        'lblPixelSize
        '
        Me.lblPixelSize.AutoSize = True
        Me.lblPixelSize.Location = New System.Drawing.Point(15, 77)
        Me.lblPixelSize.Name = "lblPixelSize"
        Me.lblPixelSize.Size = New System.Drawing.Size(77, 20)
        Me.lblPixelSize.TabIndex = 3
        Me.lblPixelSize.Text = "像素大小:"
        '
        'btnGenerate
        '
        Me.btnGenerate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnGenerate.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenerate.Font = New System.Drawing.Font("Microsoft JhengHei UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGenerate.ForeColor = System.Drawing.Color.White
        Me.btnGenerate.Location = New System.Drawing.Point(214, 35)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(130, 70)
        Me.btnGenerate.TabIndex = 3
        Me.btnGenerate.Text = "生成 QR Code"
        Me.btnGenerate.UseVisualStyleBackColor = False
        '
        'txtUrl
        '
        Me.txtUrl.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtUrl.Location = New System.Drawing.Point(100, 32)
        Me.txtUrl.Name = "txtUrl"
        Me.txtUrl.Size = New System.Drawing.Size(94, 28)
        Me.txtUrl.TabIndex = 1
        '
        'lblUrl
        '
        Me.lblUrl.AutoSize = True
        Me.lblUrl.Location = New System.Drawing.Point(15, 35)
        Me.lblUrl.Name = "lblUrl"
        Me.lblUrl.Size = New System.Drawing.Size(43, 20)
        Me.lblUrl.TabIndex = 0
        Me.lblUrl.Text = "URL:"
        '
        'grpPreview
        '
        Me.grpPreview.Controls.Add(Me.picQRCode)
        Me.grpPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpPreview.Location = New System.Drawing.Point(10, 20)
        Me.grpPreview.Name = "grpPreview"
        Me.grpPreview.Padding = New System.Windows.Forms.Padding(10)
        Me.grpPreview.Size = New System.Drawing.Size(364, 311)
        Me.grpPreview.TabIndex = 1
        Me.grpPreview.TabStop = False
        Me.grpPreview.Text = "網頁上傳肖像權合約"
        '
        'picQRCode
        '
        Me.picQRCode.BackColor = System.Drawing.Color.White
        Me.picQRCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picQRCode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picQRCode.Location = New System.Drawing.Point(10, 31)
        Me.picQRCode.Name = "picQRCode"
        Me.picQRCode.Size = New System.Drawing.Size(344, 270)
        Me.picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picQRCode.TabIndex = 0
        Me.picQRCode.TabStop = False
        '
        'grpOutput
        '
        Me.grpOutput.Controls.Add(Me.cboImageFormat)
        Me.grpOutput.Controls.Add(Me.lblImageFormat)
        Me.grpOutput.Controls.Add(Me.btnCopy)
        Me.grpOutput.Controls.Add(Me.btnSave)
        Me.grpOutput.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.grpOutput.Location = New System.Drawing.Point(10, 331)
        Me.grpOutput.Name = "grpOutput"
        Me.grpOutput.Padding = New System.Windows.Forms.Padding(10)
        Me.grpOutput.Size = New System.Drawing.Size(364, 10)
        Me.grpOutput.TabIndex = 2
        Me.grpOutput.TabStop = False
        Me.grpOutput.Text = "輸出設定"
        Me.grpOutput.Visible = False
        '
        'cboImageFormat
        '
        Me.cboImageFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboImageFormat.FormattingEnabled = True
        Me.cboImageFormat.Location = New System.Drawing.Point(100, 32)
        Me.cboImageFormat.Name = "cboImageFormat"
        Me.cboImageFormat.Size = New System.Drawing.Size(150, 28)
        Me.cboImageFormat.TabIndex = 1
        '
        'lblImageFormat
        '
        Me.lblImageFormat.AutoSize = True
        Me.lblImageFormat.Location = New System.Drawing.Point(15, 35)
        Me.lblImageFormat.Name = "lblImageFormat"
        Me.lblImageFormat.Size = New System.Drawing.Size(77, 20)
        Me.lblImageFormat.TabIndex = 0
        Me.lblImageFormat.Text = "圖片格式:"
        '
        'btnCopy
        '
        Me.btnCopy.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCopy.Enabled = False
        Me.btnCopy.Location = New System.Drawing.Point(94, 28)
        Me.btnCopy.Name = "btnCopy"
        Me.btnCopy.Size = New System.Drawing.Size(120, 35)
        Me.btnCopy.TabIndex = 2
        Me.btnCopy.Text = "複製到剪貼簿"
        Me.btnCopy.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnSave.Enabled = False
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Microsoft JhengHei UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(224, 28)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(120, 35)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "儲存圖檔"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.Add(Me.btnClose)
        Me.pnlBottom.Controls.Add(Me.btnClear)
        Me.pnlBottom.Controls.Add(Me.lblStatus)
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(10, 341)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(364, 10)
        Me.pnlBottom.TabIndex = 3
        Me.pnlBottom.Visible = False
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Location = New System.Drawing.Point(244, 10)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(100, 35)
        Me.btnClose.TabIndex = 2
        Me.btnClose.Text = "關閉"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClear.Location = New System.Drawing.Point(134, 10)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 35)
        Me.btnClear.TabIndex = 1
        Me.btnClear.Text = "清除"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(10, 17)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(91, 20)
        Me.lblStatus.TabIndex = 0
        Me.lblStatus.Text = "請輸入 URL"
        '
        'bwInitLoad
        '
        Me.bwInitLoad.WorkerSupportsCancellation = True
        '
        'bwCheckFileUploadStatus
        '
        Me.bwCheckFileUploadStatus.WorkerSupportsCancellation = True
        '
        'frmQRCodeViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(384, 361)
        Me.Controls.Add(Me.grpPreview)
        Me.Controls.Add(Me.grpOutput)
        Me.Controls.Add(Me.grpInput)
        Me.Controls.Add(Me.pnlBottom)
        Me.Font = New System.Drawing.Font("Microsoft JhengHei UI", 12.0!)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MinimumSize = New System.Drawing.Size(400, 400)
        Me.Name = "frmQRCodeViewer"
        Me.Padding = New System.Windows.Forms.Padding(10)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "QR Code 產生器"
        Me.grpInput.ResumeLayout(False)
        Me.grpInput.PerformLayout()
        CType(Me.nudPixelSize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpPreview.ResumeLayout(False)
        CType(Me.picQRCode, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpOutput.ResumeLayout(False)
        Me.grpOutput.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpInput As GroupBox
    Friend WithEvents txtUrl As TextBox
    Friend WithEvents lblUrl As Label
    Friend WithEvents btnGenerate As Button
    Friend WithEvents grpPreview As GroupBox
    Friend WithEvents picQRCode As PictureBox
    Friend WithEvents grpOutput As GroupBox
    Friend WithEvents btnSave As Button
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents cboImageFormat As ComboBox
    Friend WithEvents lblImageFormat As Label
    Friend WithEvents btnCopy As Button
    Friend WithEvents nudPixelSize As NumericUpDown
    Friend WithEvents lblPixelSize As Label
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwCheckFileUploadStatus As System.ComponentModel.BackgroundWorker
End Class
