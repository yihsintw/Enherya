<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucServicePlan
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucServicePlan))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnEmpSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtEmpName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlTool = New System.Windows.Forms.Panel()
        Me.btnCheckIn = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddPlan = New Infragistics.Win.Misc.UltraButton()
        Me.btnViewPlan = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.bwLoadTreatment = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadServicePlans = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTool.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlContent
        '
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(0, 64)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(1082, 462)
        Me.pnlContent.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnEmpSelect)
        Me.Panel1.Controls.Add(Me.txtEmpName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1082, 32)
        Me.Panel1.TabIndex = 5
        '
        'btnEmpSelect
        '
        Appearance1.Image = CType(resources.GetObject("Appearance1.Image"), Object)
        Appearance1.ImageHAlign = Infragistics.Win.HAlign.Center
        Me.btnEmpSelect.Appearance = Appearance1
        Me.btnEmpSelect.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnEmpSelect.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnEmpSelect.Location = New System.Drawing.Point(193, 0)
        Me.btnEmpSelect.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnEmpSelect.Name = "btnEmpSelect"
        Me.btnEmpSelect.Size = New System.Drawing.Size(28, 32)
        Me.btnEmpSelect.TabIndex = 9
        '
        'txtEmpName
        '
        Me.txtEmpName.AutoSize = False
        Me.txtEmpName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtEmpName.Font = New System.Drawing.Font("PMingLiU", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.txtEmpName.Location = New System.Drawing.Point(102, 0)
        Me.txtEmpName.Margin = New System.Windows.Forms.Padding(2)
        Me.txtEmpName.Name = "txtEmpName"
        Me.txtEmpName.ReadOnly = True
        Me.txtEmpName.Size = New System.Drawing.Size(91, 32)
        Me.txtEmpName.TabIndex = 8
        '
        'UltraLabel1
        '
        Appearance2.FontData.SizeInPoints = 14.0!
        Appearance2.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance2
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel1.Font = New System.Drawing.Font("PMingLiU", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(102, 32)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "業務人員:"
        '
        'pnlTool
        '
        Me.pnlTool.Controls.Add(Me.btnCheckIn)
        Me.pnlTool.Controls.Add(Me.btnAddPlan)
        Me.pnlTool.Controls.Add(Me.btnViewPlan)
        Me.pnlTool.Controls.Add(Me.UltraLabel2)
        Me.pnlTool.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTool.Location = New System.Drawing.Point(0, 32)
        Me.pnlTool.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlTool.Name = "pnlTool"
        Me.pnlTool.Size = New System.Drawing.Size(1082, 32)
        Me.pnlTool.TabIndex = 10
        '
        'btnCheckIn
        '
        Appearance18.FontData.SizeInPoints = 14.0!
        Appearance18.Image = Global.Clinic13.My.Resources.Resources.Resolved
        Me.btnCheckIn.Appearance = Appearance18
        Me.btnCheckIn.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnCheckIn.Font = New System.Drawing.Font("PMingLiU", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnCheckIn.Location = New System.Drawing.Point(380, 0)
        Me.btnCheckIn.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCheckIn.Name = "btnCheckIn"
        Me.btnCheckIn.Size = New System.Drawing.Size(113, 32)
        Me.btnCheckIn.TabIndex = 13
        Me.btnCheckIn.Text = "到店記錄"
        '
        'btnAddPlan
        '
        Appearance3.FontData.SizeInPoints = 14.0!
        Appearance3.Image = Global.Clinic13.My.Resources.Resources.plus
        Me.btnAddPlan.Appearance = Appearance3
        Me.btnAddPlan.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnAddPlan.Font = New System.Drawing.Font("PMingLiU", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnAddPlan.Location = New System.Drawing.Point(245, 0)
        Me.btnAddPlan.Margin = New System.Windows.Forms.Padding(2)
        Me.btnAddPlan.Name = "btnAddPlan"
        Me.btnAddPlan.Size = New System.Drawing.Size(135, 32)
        Me.btnAddPlan.TabIndex = 12
        Me.btnAddPlan.Text = "建立計劃表"
        '
        'btnViewPlan
        '
        Appearance4.FontData.SizeInPoints = 14.0!
        Appearance4.Image = Global.Clinic13.My.Resources.Resources.DetailView
        Me.btnViewPlan.Appearance = Appearance4
        Me.btnViewPlan.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnViewPlan.Font = New System.Drawing.Font("PMingLiU", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnViewPlan.Location = New System.Drawing.Point(102, 0)
        Me.btnViewPlan.Margin = New System.Windows.Forms.Padding(2)
        Me.btnViewPlan.Name = "btnViewPlan"
        Me.btnViewPlan.Size = New System.Drawing.Size(143, 32)
        Me.btnViewPlan.TabIndex = 11
        Me.btnViewPlan.Text = "查看計劃表"
        '
        'UltraLabel2
        '
        Appearance15.FontData.SizeInPoints = 14.0!
        Appearance15.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance15
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("PMingLiU", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Margin = New System.Windows.Forms.Padding(2)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(102, 32)
        Me.UltraLabel2.TabIndex = 0
        Me.UltraLabel2.Text = "工具選取:"
        '
        'bwLoadTreatment
        '
        '
        'bwLoadServicePlans
        '
        '
        'ucServicePlan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlTool)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucServicePlan"
        Me.Size = New System.Drawing.Size(1082, 526)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtEmpName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTool.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlContent As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnEmpSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtEmpName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents pnlTool As Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnCheckIn As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddPlan As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnViewPlan As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwLoadTreatment As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadServicePlans As System.ComponentModel.BackgroundWorker
End Class
