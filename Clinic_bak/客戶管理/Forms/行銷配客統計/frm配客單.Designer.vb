<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm配客單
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
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblItemName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblSourceName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.cboCompanyID = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cboHour = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpScheduleDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.btnAdd = New Infragistics.Win.Misc.UltraButton()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.bwInitialLoad = New System.ComponentModel.BackgroundWorker()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.lblCityName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCountryName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.cboCompanyID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.cboHour, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpScheduleDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblItemName)
        Me.Panel1.Controls.Add(Me.UltraLabel2)
        Me.Panel1.Controls.Add(Me.lblSourceName)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(473, 31)
        Me.Panel1.TabIndex = 0
        '
        'lblItemName
        '
        Appearance3.TextHAlignAsString = "Left"
        Appearance3.TextVAlignAsString = "Middle"
        Me.lblItemName.Appearance = Appearance3
        Me.lblItemName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblItemName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.lblItemName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblItemName.Location = New System.Drawing.Point(279, 0)
        Me.lblItemName.Name = "lblItemName"
        Me.lblItemName.Size = New System.Drawing.Size(176, 31)
        Me.lblItemName.TabIndex = 14
        '
        'UltraLabel2
        '
        Appearance5.TextHAlignAsString = "Right"
        Appearance5.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance5
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel2.Location = New System.Drawing.Point(189, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(90, 31)
        Me.UltraLabel2.TabIndex = 13
        Me.UltraLabel2.Text = "詢問項目:"
        '
        'lblSourceName
        '
        Appearance6.TextHAlignAsString = "Left"
        Appearance6.TextVAlignAsString = "Middle"
        Me.lblSourceName.Appearance = Appearance6
        Me.lblSourceName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblSourceName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.lblSourceName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblSourceName.Location = New System.Drawing.Point(90, 0)
        Me.lblSourceName.Name = "lblSourceName"
        Me.lblSourceName.Size = New System.Drawing.Size(99, 31)
        Me.lblSourceName.TabIndex = 12
        '
        'UltraLabel4
        '
        Appearance13.TextHAlignAsString = "Right"
        Appearance13.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance13
        Me.UltraLabel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel4.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel4.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(90, 31)
        Me.UltraLabel4.TabIndex = 11
        Me.UltraLabel4.Text = "客戶來源:"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.cboCompanyID)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        Me.Panel2.Controls.Add(Me.txtCustName)
        Me.Panel2.Controls.Add(Me.UltraLabel6)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 62)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(473, 31)
        Me.Panel2.TabIndex = 1
        '
        'cboCompanyID
        '
        Me.cboCompanyID.AutoSize = False
        Me.cboCompanyID.Dock = System.Windows.Forms.DockStyle.Left
        Me.cboCompanyID.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboCompanyID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cboCompanyID.Location = New System.Drawing.Point(345, 0)
        Me.cboCompanyID.Name = "cboCompanyID"
        Me.cboCompanyID.Size = New System.Drawing.Size(121, 31)
        Me.cboCompanyID.TabIndex = 1
        '
        'UltraLabel3
        '
        Appearance4.TextHAlignAsString = "Right"
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance4
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel3.Location = New System.Drawing.Point(203, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(142, 31)
        Me.UltraLabel3.TabIndex = 13
        Me.UltraLabel3.Text = "指派到哪個診所:"
        '
        'txtCustName
        '
        Appearance7.TextHAlignAsString = "Center"
        Me.txtCustName.Appearance = Appearance7
        Me.txtCustName.AutoSize = False
        Me.txtCustName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtCustName.Location = New System.Drawing.Point(90, 0)
        Me.txtCustName.Name = "txtCustName"
        Me.txtCustName.Size = New System.Drawing.Size(113, 31)
        Me.txtCustName.TabIndex = 0
        '
        'UltraLabel6
        '
        Appearance12.TextHAlignAsString = "Right"
        Appearance12.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance12
        Me.UltraLabel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel6.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel6.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(90, 31)
        Me.UltraLabel6.TabIndex = 11
        Me.UltraLabel6.Text = "客戶姓名:"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.cboHour)
        Me.Panel3.Controls.Add(Me.UltraLabel8)
        Me.Panel3.Controls.Add(Me.dtpScheduleDate)
        Me.Panel3.Controls.Add(Me.UltraLabel10)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 93)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(473, 31)
        Me.Panel3.TabIndex = 2
        '
        'cboHour
        '
        Me.cboHour.AutoSize = False
        Me.cboHour.Dock = System.Windows.Forms.DockStyle.Left
        Me.cboHour.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboHour.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.cboHour.Location = New System.Drawing.Point(332, 0)
        Me.cboHour.Name = "cboHour"
        Me.cboHour.Size = New System.Drawing.Size(95, 31)
        Me.cboHour.TabIndex = 1
        '
        'UltraLabel8
        '
        Appearance14.TextHAlignAsString = "Right"
        Appearance14.TextVAlignAsString = "Middle"
        Me.UltraLabel8.Appearance = Appearance14
        Me.UltraLabel8.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel8.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel8.Location = New System.Drawing.Point(242, 0)
        Me.UltraLabel8.Name = "UltraLabel8"
        Me.UltraLabel8.Size = New System.Drawing.Size(90, 31)
        Me.UltraLabel8.TabIndex = 13
        Me.UltraLabel8.Text = "預約時間:"
        '
        'dtpScheduleDate
        '
        Me.dtpScheduleDate.AutoSize = False
        Me.dtpScheduleDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpScheduleDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.dtpScheduleDate.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpScheduleDate.Location = New System.Drawing.Point(90, 0)
        Me.dtpScheduleDate.Name = "dtpScheduleDate"
        Me.dtpScheduleDate.Size = New System.Drawing.Size(152, 31)
        Me.dtpScheduleDate.TabIndex = 0
        '
        'UltraLabel10
        '
        Appearance15.TextHAlignAsString = "Right"
        Appearance15.TextVAlignAsString = "Middle"
        Me.UltraLabel10.Appearance = Appearance15
        Me.UltraLabel10.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel10.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel10.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel10.Name = "UltraLabel10"
        Me.UltraLabel10.Size = New System.Drawing.Size(90, 31)
        Me.UltraLabel10.TabIndex = 11
        Me.UltraLabel10.Text = "預約日期:"
        '
        'Panel4
        '
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 124)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(473, 31)
        Me.Panel4.TabIndex = 3
        '
        'btnCancel
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCancel.Appearance = Appearance1
        Me.btnCancel.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!)
        Me.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnCancel.Location = New System.Drawing.Point(239, 3)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(129, 25)
        Me.btnCancel.TabIndex = 16
        Me.btnCancel.Text = "取消"
        Me.btnCancel.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'btnAdd
        '
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.btnAdd.Appearance = Appearance2
        Me.btnAdd.ButtonStyle = Infragistics.Win.UIElementButtonStyle.PopupSoft
        Me.btnAdd.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!)
        Me.btnAdd.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnAdd.Location = New System.Drawing.Point(104, 3)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(129, 25)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "新增配客單"
        Me.btnAdd.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 155)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(473, 31)
        Me.Panel5.TabIndex = 4
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnAdd, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnCancel, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(473, 31)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'bwInitialLoad
        '
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.lblCityName)
        Me.Panel6.Controls.Add(Me.UltraLabel5)
        Me.Panel6.Controls.Add(Me.lblCountryName)
        Me.Panel6.Controls.Add(Me.UltraLabel9)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 31)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(473, 31)
        Me.Panel6.TabIndex = 5
        '
        'lblCityName
        '
        Appearance8.TextHAlignAsString = "Left"
        Appearance8.TextVAlignAsString = "Middle"
        Me.lblCityName.Appearance = Appearance8
        Me.lblCityName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCityName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.lblCityName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblCityName.Location = New System.Drawing.Point(279, 0)
        Me.lblCityName.Name = "lblCityName"
        Me.lblCityName.Size = New System.Drawing.Size(176, 31)
        Me.lblCityName.TabIndex = 14
        '
        'UltraLabel5
        '
        Appearance9.TextHAlignAsString = "Right"
        Appearance9.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance9
        Me.UltraLabel5.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel5.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel5.Location = New System.Drawing.Point(189, 0)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(90, 31)
        Me.UltraLabel5.TabIndex = 13
        Me.UltraLabel5.Text = "地區:"
        '
        'lblCountryName
        '
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.TextVAlignAsString = "Middle"
        Me.lblCountryName.Appearance = Appearance10
        Me.lblCountryName.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCountryName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.lblCountryName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblCountryName.Location = New System.Drawing.Point(55, 0)
        Me.lblCountryName.Name = "lblCountryName"
        Me.lblCountryName.Size = New System.Drawing.Size(134, 31)
        Me.lblCountryName.TabIndex = 12
        '
        'UltraLabel9
        '
        Appearance11.TextHAlignAsString = "Right"
        Appearance11.TextVAlignAsString = "Middle"
        Me.UltraLabel9.Appearance = Appearance11
        Me.UltraLabel9.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.UltraLabel9.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UltraLabel9.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel9.Name = "UltraLabel9"
        Me.UltraLabel9.Size = New System.Drawing.Size(55, 31)
        Me.UltraLabel9.TabIndex = 11
        Me.UltraLabel9.Text = "國家:"
        '
        'frm配客單
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(473, 200)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Panel1)
        Me.KeyPreview = True
        Me.Name = "frm配客單"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "配客單"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.cboCompanyID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.cboHour, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpScheduleDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblItemName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblSourceName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cboCompanyID As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents cboHour As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpScheduleDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAdd As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel5 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents bwInitialLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel6 As Panel
    Friend WithEvents lblCityName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCountryName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
End Class
