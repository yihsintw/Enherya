<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpAccountMaintain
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
        Me.txtUserID = New System.Windows.Forms.TextBox
        Me.txtPass = New System.Windows.Forms.TextBox
        Me.Button2 = New System.Windows.Forms.Button
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtEmpName = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtPriorityID = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.lbxPositions = New System.Windows.Forms.ListBox
        Me.lbxAvailPositions = New System.Windows.Forms.ListBox
        Me.btnAddPosition = New System.Windows.Forms.Button
        Me.btnRemovePosition = New System.Windows.Forms.Button
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.cbxPriority = New System.Windows.Forms.ComboBox
        Me.SuspendLayout()
        '
        'txtUserID
        '
        Me.txtUserID.Location = New System.Drawing.Point(331, 5)
        Me.txtUserID.Name = "txtUserID"
        Me.txtUserID.Size = New System.Drawing.Size(138, 20)
        Me.txtUserID.TabIndex = 1
        Me.txtUserID.Tag = "admin"
        Me.txtUserID.Text = "admin"
        '
        'txtPass
        '
        Me.txtPass.Location = New System.Drawing.Point(331, 31)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPass.Size = New System.Drawing.Size(138, 20)
        Me.txtPass.TabIndex = 1
        Me.txtPass.Text = "Pass12345"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(485, 28)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 0
        Me.Button2.Text = "登入"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(258, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "使用者帳號"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(258, 34)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(67, 13)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "使用者密碼"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(261, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(31, 13)
        Me.Label5.TabIndex = 3
        Me.Label5.Text = "姓名"
        '
        'txtEmpName
        '
        Me.txtEmpName.Location = New System.Drawing.Point(298, 73)
        Me.txtEmpName.Name = "txtEmpName"
        Me.txtEmpName.Size = New System.Drawing.Size(166, 20)
        Me.txtEmpName.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(237, 110)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(55, 13)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "權限等級"
        '
        'txtPriorityID
        '
        Me.txtPriorityID.Location = New System.Drawing.Point(298, 107)
        Me.txtPriorityID.Name = "txtPriorityID"
        Me.txtPriorityID.ReadOnly = True
        Me.txtPriorityID.Size = New System.Drawing.Size(40, 20)
        Me.txtPriorityID.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(344, 110)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(55, 13)
        Me.Label7.TabIndex = 3
        Me.Label7.Text = "權限名稱"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(258, 140)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(31, 13)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "職位"
        '
        'lbxPositions
        '
        Me.lbxPositions.DisplayMember = "position"
        Me.lbxPositions.FormattingEnabled = True
        Me.lbxPositions.Location = New System.Drawing.Point(298, 140)
        Me.lbxPositions.Name = "lbxPositions"
        Me.lbxPositions.Size = New System.Drawing.Size(120, 134)
        Me.lbxPositions.TabIndex = 4
        Me.lbxPositions.ValueMember = "position_id"
        '
        'lbxAvailPositions
        '
        Me.lbxAvailPositions.FormattingEnabled = True
        Me.lbxAvailPositions.Location = New System.Drawing.Point(485, 140)
        Me.lbxAvailPositions.Name = "lbxAvailPositions"
        Me.lbxAvailPositions.Size = New System.Drawing.Size(120, 134)
        Me.lbxAvailPositions.TabIndex = 4
        '
        'btnAddPosition
        '
        Me.btnAddPosition.Location = New System.Drawing.Point(424, 158)
        Me.btnAddPosition.Name = "btnAddPosition"
        Me.btnAddPosition.Size = New System.Drawing.Size(55, 23)
        Me.btnAddPosition.TabIndex = 0
        Me.btnAddPosition.Text = "<<"
        Me.btnAddPosition.UseVisualStyleBackColor = True
        '
        'btnRemovePosition
        '
        Me.btnRemovePosition.Location = New System.Drawing.Point(424, 187)
        Me.btnRemovePosition.Name = "btnRemovePosition"
        Me.btnRemovePosition.Size = New System.Drawing.Size(55, 23)
        Me.btnRemovePosition.TabIndex = 0
        Me.btnRemovePosition.Text = ">>"
        Me.btnRemovePosition.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(298, 280)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(75, 23)
        Me.btnUpdate.TabIndex = 0
        Me.btnUpdate.Text = "更新"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'cbxPriority
        '
        Me.cbxPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxPriority.FormattingEnabled = True
        Me.cbxPriority.Location = New System.Drawing.Point(405, 106)
        Me.cbxPriority.Name = "cbxPriority"
        Me.cbxPriority.Size = New System.Drawing.Size(121, 21)
        Me.cbxPriority.TabIndex = 5
        '
        'EmpAccountMaintain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(611, 312)
        Me.ControlBox = False
        Me.Controls.Add(Me.cbxPriority)
        Me.Controls.Add(Me.lbxAvailPositions)
        Me.Controls.Add(Me.lbxPositions)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtPass)
        Me.Controls.Add(Me.txtUserID)
        Me.Controls.Add(Me.txtPriorityID)
        Me.Controls.Add(Me.txtEmpName)
        Me.Controls.Add(Me.btnRemovePosition)
        Me.Controls.Add(Me.btnAddPosition)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.Button2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Name = "EmpAccountMaintain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "員工帳號維護"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtUserID As System.Windows.Forms.TextBox
    Friend WithEvents txtPass As System.Windows.Forms.TextBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtEmpName As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtPriorityID As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents lbxPositions As System.Windows.Forms.ListBox
    Friend WithEvents lbxAvailPositions As System.Windows.Forms.ListBox
    Friend WithEvents btnAddPosition As System.Windows.Forms.Button
    Friend WithEvents btnRemovePosition As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents cbxPriority As System.Windows.Forms.ComboBox

End Class
