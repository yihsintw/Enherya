<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucReply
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucReply))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lvAttach = New Infragistics.Win.UltraWinListView.UltraListView()
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel()
        Me.txtReply = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraPanel3 = New Infragistics.Win.Misc.UltraPanel()
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        Me.btnRemove = New Infragistics.Win.Misc.UltraButton()
        Me.lblStatus = New Infragistics.Win.Misc.UltraLabel()
        Me.lblNo = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.bwLoadImage = New System.ComponentModel.BackgroundWorker()
        Me.bwDeleteReply = New System.ComponentModel.BackgroundWorker()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.lvAttach, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel2.ClientArea.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.txtReply, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel3.ClientArea.SuspendLayout()
        Me.UltraPanel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraPanel1
        '
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        '
        'UltraPanel1.ClientArea
        '
        resources.ApplyResources(Me.UltraPanel1.ClientArea, "UltraPanel1.ClientArea")
        Me.UltraPanel1.ClientArea.Controls.Add(Me.Panel3)
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'Panel3
        '
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Controls.Add(Me.lvAttach)
        Me.Panel3.Name = "Panel3"
        '
        'lvAttach
        '
        resources.ApplyResources(Me.lvAttach, "lvAttach")
        Me.lvAttach.Name = "lvAttach"
        '
        'UltraPanel2
        '
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        '
        'UltraPanel2.ClientArea
        '
        resources.ApplyResources(Me.UltraPanel2.ClientArea, "UltraPanel2.ClientArea")
        Me.UltraPanel2.ClientArea.Controls.Add(Me.txtReply)
        Me.UltraPanel2.ClientArea.Controls.Add(Me.UltraPanel3)
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'txtReply
        '
        resources.ApplyResources(Me.txtReply, "txtReply")
        Me.txtReply.Name = "txtReply"
        Me.txtReply.ReadOnly = True
        Me.txtReply.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtReply.ShowOverflowIndicator = True
        Me.txtReply.TabStop = False
        '
        'UltraPanel3
        '
        resources.ApplyResources(Me.UltraPanel3, "UltraPanel3")
        Appearance2.BackColor = System.Drawing.Color.PeachPuff
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraPanel3.Appearance = Appearance2
        '
        'UltraPanel3.ClientArea
        '
        resources.ApplyResources(Me.UltraPanel3.ClientArea, "UltraPanel3.ClientArea")
        Me.UltraPanel3.ClientArea.Controls.Add(Me.lblTitle)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.btnRemove)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.lblStatus)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.lblNo)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel1)
        Me.UltraPanel3.Name = "UltraPanel3"
        '
        'lblTitle
        '
        resources.ApplyResources(Me.lblTitle, "lblTitle")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblTitle.Appearance = Appearance1
        Me.lblTitle.BorderStyleInner = Infragistics.Win.UIElementBorderStyle.Solid
        Me.lblTitle.Name = "lblTitle"
        '
        'btnRemove
        '
        resources.ApplyResources(Me.btnRemove, "btnRemove")
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        Appearance3.ImageHAlign = Infragistics.Win.HAlign.Left
        Appearance3.ImageVAlign = Infragistics.Win.VAlign.Middle
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.btnRemove.Appearance = Appearance3
        Me.btnRemove.Name = "btnRemove"
        '
        'lblStatus
        '
        resources.ApplyResources(Me.lblStatus, "lblStatus")
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.lblStatus.Appearance = Appearance6
        Me.lblStatus.Name = "lblStatus"
        '
        'lblNo
        '
        resources.ApplyResources(Me.lblNo, "lblNo")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.lblNo.Appearance = Appearance7
        Me.lblNo.Name = "lblNo"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance5
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'UltraSplitter1
        '
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 96
        '
        'bwLoadImage
        '
        '
        'bwDeleteReply
        '
        '
        'ucReply
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.UltraPanel2)
        Me.Controls.Add(Me.UltraSplitter1)
        Me.Controls.Add(Me.UltraPanel1)
        Me.Name = "ucReply"
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.lvAttach, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel2.ClientArea.ResumeLayout(False)
        Me.UltraPanel2.ResumeLayout(False)
        CType(Me.txtReply, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel3.ClientArea.ResumeLayout(False)
        Me.UltraPanel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraPanel3 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtReply As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents lblNo As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblStatus As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents lvAttach As Infragistics.Win.UltraWinListView.UltraListView
    Friend WithEvents bwLoadImage As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnRemove As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwDeleteReply As System.ComponentModel.BackgroundWorker

End Class
