<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucDoorTreatment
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucDoorTreatment))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlStep1 = New System.Windows.Forms.Panel()
        Me.btnAssignSchedule = New Infragistics.Win.Misc.UltraButton()
        Me.pnlTimeSlot = New System.Windows.Forms.Panel()
        Me.lblTimeSlot = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlEmpSelect = New System.Windows.Forms.Panel()
        Me.pnlPractitioner = New System.Windows.Forms.Panel()
        Me.btnPractitionerId = New Infragistics.Win.Misc.UltraButton()
        Me.txtPractitionerId = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCreateID = New Infragistics.Win.Misc.UltraButton()
        Me.txtEmpID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlCust = New System.Windows.Forms.Panel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtCustID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlStep1.SuspendLayout()
        Me.pnlTimeSlot.SuspendLayout()
        Me.pnlEmpSelect.SuspendLayout()
        Me.pnlPractitioner.SuspendLayout()
        CType(Me.txtPractitionerId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEmpID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCust.SuspendLayout()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlStep1
        '
        Me.pnlStep1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlStep1.Controls.Add(Me.btnAssignSchedule)
        Me.pnlStep1.Controls.Add(Me.pnlTimeSlot)
        Me.pnlStep1.Controls.Add(Me.pnlPractitioner)
        Me.pnlStep1.Controls.Add(Me.pnlEmpSelect)
        Me.pnlStep1.Controls.Add(Me.pnlCust)
        resources.ApplyResources(Me.pnlStep1, "pnlStep1")
        Me.pnlStep1.Name = "pnlStep1"
        '
        'btnAssignSchedule
        '
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(252, Byte), Integer))
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.btnAssignSchedule.Appearance = Appearance2
        resources.ApplyResources(Me.btnAssignSchedule, "btnAssignSchedule")
        Me.btnAssignSchedule.Name = "btnAssignSchedule"
        Me.btnAssignSchedule.UseOsThemes = Infragistics.Win.DefaultableBoolean.[True]
        '
        'pnlTimeSlot
        '
        Me.pnlTimeSlot.Controls.Add(Me.lblTimeSlot)
        Me.pnlTimeSlot.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.pnlTimeSlot, "pnlTimeSlot")
        Me.pnlTimeSlot.Name = "pnlTimeSlot"
        '
        'lblTimeSlot
        '
        Appearance8.BackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(253, Byte), Integer))
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.lblTimeSlot.Appearance = Appearance8
        resources.ApplyResources(Me.lblTimeSlot, "lblTimeSlot")
        Me.lblTimeSlot.Name = "lblTimeSlot"
        '
        'UltraLabel3
        '
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance6.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'pnlEmpSelect
        '
        Me.pnlEmpSelect.Controls.Add(Me.btnCreateID)
        Me.pnlEmpSelect.Controls.Add(Me.txtEmpID)
        Me.pnlEmpSelect.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.pnlEmpSelect, "pnlEmpSelect")
        Me.pnlEmpSelect.Name = "pnlEmpSelect"
        '
        'pnlPractitioner
        '
        Me.pnlPractitioner.Controls.Add(Me.btnPractitionerId)
        Me.pnlPractitioner.Controls.Add(Me.txtPractitionerId)
        Me.pnlPractitioner.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.pnlPractitioner, "pnlPractitioner")
        Me.pnlPractitioner.Name = "pnlPractitioner"
        '
        'btnPractitionerId
        '
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.btnPractitionerId.Appearance = Appearance3
        resources.ApplyResources(Me.btnPractitionerId, "btnPractitionerId")
        Me.btnPractitionerId.Name = "btnPractitionerId"
        '
        'txtPractitionerId
        '
        Appearance11.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(168, Byte), Integer))
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.txtPractitionerId.Appearance = Appearance11
        resources.ApplyResources(Me.txtPractitionerId, "txtPractitionerId")
        Me.txtPractitionerId.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.txtPractitionerId.Name = "txtPractitionerId"
        Me.txtPractitionerId.ReadOnly = True
        Me.txtPractitionerId.TabStop = False
        '
        'UltraLabel5
        '
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance4.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'btnCreateID
        '
        Appearance7.Image = CType(resources.GetObject("Appearance7.Image"), Object)
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.btnCreateID.Appearance = Appearance7
        resources.ApplyResources(Me.btnCreateID, "btnCreateID")
        Me.btnCreateID.Name = "btnCreateID"
        '
        'txtEmpID
        '
        resources.ApplyResources(Me.txtEmpID, "txtEmpID")
        Me.txtEmpID.Name = "txtEmpID"
        Me.txtEmpID.ReadOnly = True
        Me.txtEmpID.TabStop = False
        '
        'UltraLabel2
        '
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance10.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance10
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'pnlCust
        '
        Me.pnlCust.Controls.Add(Me.txtCustName)
        Me.pnlCust.Controls.Add(Me.UltraLabel1)
        Me.pnlCust.Controls.Add(Me.btnCustSelect)
        Me.pnlCust.Controls.Add(Me.txtCustID)
        Me.pnlCust.Controls.Add(Me.UltraLabel4)
        resources.ApplyResources(Me.pnlCust, "pnlCust")
        Me.pnlCust.Name = "pnlCust"
        '
        'txtCustName
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.txtCustName.Appearance = Appearance9
        resources.ApplyResources(Me.txtCustName, "txtCustName")
        Me.txtCustName.Name = "txtCustName"
        Me.txtCustName.ReadOnly = True
        '
        'UltraLabel1
        '
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance5.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance5
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'btnCustSelect
        '
        Appearance93.Image = CType(resources.GetObject("Appearance93.Image"), Object)
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = "FontData|"
        Me.btnCustSelect.Appearance = Appearance93
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        '
        'txtCustID
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.txtCustID.Appearance = Appearance1
        resources.ApplyResources(Me.txtCustID, "txtCustID")
        Me.txtCustID.Name = "txtCustID"
        Me.txtCustID.ReadOnly = True
        Me.txtCustID.TabStop = False
        '
        'UltraLabel4
        '
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance17.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance17
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'pnlContent
        '
        resources.ApplyResources(Me.pnlContent, "pnlContent")
        Me.pnlContent.Name = "pnlContent"
        '
        'ucDoorTreatment
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlStep1)
        Me.Name = "ucDoorTreatment"
        Me.pnlStep1.ResumeLayout(False)
        Me.pnlTimeSlot.ResumeLayout(False)
        Me.pnlEmpSelect.ResumeLayout(False)
        Me.pnlPractitioner.ResumeLayout(False)
        CType(Me.txtPractitionerId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEmpID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCust.ResumeLayout(False)
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlStep1 As System.Windows.Forms.Panel
    Friend WithEvents btnCreateID As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtEmpID As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents btnAssignSchedule As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblTimeSlot As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlTimeSlot As System.Windows.Forms.Panel
    Friend WithEvents pnlEmpSelect As System.Windows.Forms.Panel
    Friend WithEvents pnlCust As System.Windows.Forms.Panel
    Friend WithEvents txtCustID As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnPractitionerId As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtPractitionerId As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlPractitioner As Panel
End Class
