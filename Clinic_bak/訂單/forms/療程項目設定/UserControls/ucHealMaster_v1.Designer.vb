<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucHealMaster_v1
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucHealMaster_v1))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Me.txtHealMasterID = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.chkDelete = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkEventCombo = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.cbxItemLvl = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.cbxTreatLogType = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtHealMasterName = New System.Windows.Forms.TextBox()
        Me.pnlPhoto = New System.Windows.Forms.Panel()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.Splitter1 = New System.Windows.Forms.Splitter()
        Me.txtInstruction = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.chkBusinessBonus = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.chkDelete, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkEventCombo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxItemLvl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxTreatLogType, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkBusinessBonus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtHealMasterID
        '
        Me.txtHealMasterID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        resources.ApplyResources(Me.txtHealMasterID, "txtHealMasterID")
        Me.txtHealMasterID.Name = "txtHealMasterID"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'Label5
        '
        resources.ApplyResources(Me.Label5, "Label5")
        Me.Label5.Name = "Label5"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.pnlPhoto)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.chkDelete)
        Me.Panel3.Controls.Add(Me.chkBusinessBonus)
        Me.Panel3.Controls.Add(Me.chkEventCombo)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Controls.Add(Me.cbxItemLvl)
        Me.Panel3.Controls.Add(Me.cbxTreatLogType)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.Label2)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.Label7)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.txtHealMasterName)
        Me.Panel3.Controls.Add(Me.txtHealMasterID)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'chkDelete
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.chkDelete.Appearance = Appearance2
        resources.ApplyResources(Me.chkDelete, "chkDelete")
        Me.chkDelete.Name = "chkDelete"
        '
        'chkEventCombo
        '
        resources.ApplyResources(Me.chkEventCombo, "chkEventCombo")
        Me.chkEventCombo.Name = "chkEventCombo"
        '
        'cbxItemLvl
        '
        Me.cbxItemLvl.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        resources.ApplyResources(Me.cbxItemLvl, "cbxItemLvl")
        Me.cbxItemLvl.Name = "cbxItemLvl"
        '
        'cbxTreatLogType
        '
        Me.cbxTreatLogType.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        resources.ApplyResources(Me.cbxTreatLogType, "cbxTreatLogType")
        ValueListItem1.DataValue = "L"
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "N"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "M"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        ValueListItem4.DataValue = "O"
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "D"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        Me.cbxTreatLogType.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1, ValueListItem2, ValueListItem3, ValueListItem4, ValueListItem5})
        Me.cbxTreatLogType.Name = "cbxTreatLogType"
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'Label7
        '
        resources.ApplyResources(Me.Label7, "Label7")
        Me.Label7.Name = "Label7"
        '
        'Label6
        '
        resources.ApplyResources(Me.Label6, "Label6")
        Me.Label6.Name = "Label6"
        '
        'txtHealMasterName
        '
        resources.ApplyResources(Me.txtHealMasterName, "txtHealMasterName")
        Me.txtHealMasterName.Name = "txtHealMasterName"
        '
        'pnlPhoto
        '
        resources.ApplyResources(Me.pnlPhoto, "pnlPhoto")
        Me.pnlPhoto.Name = "pnlPhoto"
        '
        'txtDescription
        '
        resources.ApplyResources(Me.txtDescription, "txtDescription")
        Me.txtDescription.Name = "txtDescription"
        '
        'Splitter1
        '
        resources.ApplyResources(Me.Splitter1, "Splitter1")
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.TabStop = False
        '
        'txtInstruction
        '
        resources.ApplyResources(Me.txtInstruction, "txtInstruction")
        Me.txtInstruction.Name = "txtInstruction"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnUpdate)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'btnUpdate
        '
        resources.ApplyResources(Me.btnUpdate, "btnUpdate")
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "no_picture")
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'bwUpdate
        '
        '
        'Label8
        '
        resources.ApplyResources(Me.Label8, "Label8")
        Me.Label8.Name = "Label8"
        '
        'chkBusinessBonus
        '
        resources.ApplyResources(Me.chkBusinessBonus, "chkBusinessBonus")
        Me.chkBusinessBonus.Name = "chkBusinessBonus"
        '
        'ucHealMaster_v1
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Info
        Me.Controls.Add(Me.txtInstruction)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucHealMaster_v1"
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.chkDelete, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkEventCombo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxItemLvl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxTreatLogType, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkBusinessBonus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtHealMasterID As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtHealMasterName As System.Windows.Forms.TextBox
    Friend WithEvents txtDescription As System.Windows.Forms.TextBox
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents txtInstruction As System.Windows.Forms.TextBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents pnlPhoto As System.Windows.Forms.Panel
    Friend WithEvents cbxTreatLogType As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents cbxItemLvl As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents chkEventCombo As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents chkDelete As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents chkBusinessBonus As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents Label8 As Label
End Class
