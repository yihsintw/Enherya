<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucNewCustConsult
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucNewCustConsult))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo1 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("選取執行對象", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo2 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("", Infragistics.Win.ToolTipImage.Info, "系統提示", Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance93 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo3 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("搜尋現存客戶", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo4 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("新增客戶基本資料", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlStep1 = New System.Windows.Forms.Panel()
        Me.btnAssignSchedule = New Infragistics.Win.Misc.UltraButton()
        Me.pnlTimeSlot = New System.Windows.Forms.Panel()
        Me.lblTimeSlot = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlEmpSelect = New System.Windows.Forms.Panel()
        Me.btnCreateID = New Infragistics.Win.Misc.UltraButton()
        Me.txtEmpID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlCust = New System.Windows.Forms.Panel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnExistCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtCustID = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cboEventDescr = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwInitLoad = New System.ComponentModel.BackgroundWorker()
        Me.pnlStep1.SuspendLayout()
        Me.pnlTimeSlot.SuspendLayout()
        Me.pnlEmpSelect.SuspendLayout()
        CType(Me.txtEmpID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCust.SuspendLayout()
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cboEventDescr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlStep1
        '
        Me.pnlStep1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlStep1.Controls.Add(Me.btnAssignSchedule)
        Me.pnlStep1.Controls.Add(Me.pnlTimeSlot)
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
        'btnCreateID
        '
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.btnCreateID.Appearance = Appearance3
        resources.ApplyResources(Me.btnCreateID, "btnCreateID")
        Me.btnCreateID.Name = "btnCreateID"
        resources.ApplyResources(UltraToolTipInfo1, "UltraToolTipInfo1")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnCreateID, UltraToolTipInfo1)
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
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance4.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'pnlCust
        '
        Me.pnlCust.Controls.Add(Me.txtCustName)
        Me.pnlCust.Controls.Add(Me.UltraLabel1)
        Me.pnlCust.Controls.Add(Me.btnExistCustSelect)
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
        Me.txtCustName.TabStop = False
        UltraToolTipInfo2.ToolTipImage = Infragistics.Win.ToolTipImage.Info
        resources.ApplyResources(UltraToolTipInfo2, "UltraToolTipInfo2")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.txtCustName, UltraToolTipInfo2)
        '
        'UltraLabel1
        '
        Appearance7.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance7.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'btnExistCustSelect
        '
        Appearance93.Image = CType(resources.GetObject("Appearance93.Image"), Object)
        resources.ApplyResources(Appearance93.FontData, "Appearance93.FontData")
        resources.ApplyResources(Appearance93, "Appearance93")
        Appearance93.ForceApplyResources = "FontData|"
        Me.btnExistCustSelect.Appearance = Appearance93
        resources.ApplyResources(Me.btnExistCustSelect, "btnExistCustSelect")
        Me.btnExistCustSelect.Name = "btnExistCustSelect"
        resources.ApplyResources(UltraToolTipInfo3, "UltraToolTipInfo3")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnExistCustSelect, UltraToolTipInfo3)
        '
        'btnCustSelect
        '
        Appearance10.Image = CType(resources.GetObject("Appearance10.Image"), Object)
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        resources.ApplyResources(Appearance10, "Appearance10")
        Appearance10.ForceApplyResources = "FontData|"
        Me.btnCustSelect.Appearance = Appearance10
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        resources.ApplyResources(UltraToolTipInfo4, "UltraToolTipInfo4")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnCustSelect, UltraToolTipInfo4)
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
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cboEventDescr)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cboEventDescr
        '
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.cboEventDescr.Appearance = Appearance11
        resources.ApplyResources(Me.cboEventDescr, "cboEventDescr")
        Me.cboEventDescr.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cboEventDescr.Name = "cboEventDescr"
        '
        'UltraLabel5
        '
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Appearance5.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance5
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'bwInitLoad
        '
        '
        'ucNewCustConsult
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlStep1)
        Me.Name = "ucNewCustConsult"
        Me.pnlStep1.ResumeLayout(False)
        Me.pnlTimeSlot.ResumeLayout(False)
        Me.pnlEmpSelect.ResumeLayout(False)
        CType(Me.txtEmpID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCust.ResumeLayout(False)
        CType(Me.txtCustName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cboEventDescr, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnExistCustSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents cboEventDescr As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents bwInitLoad As System.ComponentModel.BackgroundWorker
End Class
