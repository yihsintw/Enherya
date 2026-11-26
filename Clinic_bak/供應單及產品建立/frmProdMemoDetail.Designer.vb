<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProdMemoDetail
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmProdMemoDetail))
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmProdMemoDetail_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtMemo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblCreateDate = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCreateName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraButton2 = New Infragistics.Win.Misc.UltraButton()
        Me.UltraButton1 = New Infragistics.Win.Misc.UltraButton()
        Me.frmProdMemoDetail_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmProdMemoDetail_Fill_Panel.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.txtMemo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'frmProdMemoDetail_Fill_Panel
        '
        '
        'frmProdMemoDetail_Fill_Panel.ClientArea
        '
        Me.frmProdMemoDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmProdMemoDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmProdMemoDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmProdMemoDetail_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmProdMemoDetail_Fill_Panel, "frmProdMemoDetail_Fill_Panel")
        Me.frmProdMemoDetail_Fill_Panel.Name = "frmProdMemoDetail_Fill_Panel"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtMemo)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'txtMemo
        '
        resources.ApplyResources(Me.txtMemo, "txtMemo")
        Me.txtMemo.Name = "txtMemo"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.lblCreateDate)
        Me.Panel3.Controls.Add(Me.UltraLabel3)
        Me.Panel3.Controls.Add(Me.lblCreateName)
        Me.Panel3.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'lblCreateDate
        '
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        Me.lblCreateDate.Appearance = Appearance12
        resources.ApplyResources(Me.lblCreateDate, "lblCreateDate")
        Me.lblCreateDate.Name = "lblCreateDate"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance11
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'lblCreateName
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        Me.lblCreateName.Appearance = Appearance13
        resources.ApplyResources(Me.lblCreateName, "lblCreateName")
        Me.lblCreateName.Name = "lblCreateName"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance14
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraButton2)
        Me.Panel1.Controls.Add(Me.UltraButton1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'UltraButton2
        '
        resources.ApplyResources(Me.UltraButton2, "UltraButton2")
        Me.UltraButton2.Name = "UltraButton2"
        '
        'UltraButton1
        '
        resources.ApplyResources(Me.UltraButton1, "UltraButton1")
        Me.UltraButton1.Name = "UltraButton1"
        '
        'frmProdMemoDetail
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmProdMemoDetail_Fill_Panel)
        Me.Name = "frmProdMemoDetail"
        Me.frmProdMemoDetail_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmProdMemoDetail_Fill_Panel.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.txtMemo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents frmProdMemoDetail_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents lblCreateDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCreateName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraButton2 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraButton1 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtMemo As Infragistics.Win.UltraWinEditors.UltraTextEditor
End Class
