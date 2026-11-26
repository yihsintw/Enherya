<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPhotoBeforeAfterCompare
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPhotoBeforeAfterCompare))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnClose = New Infragistics.Win.Misc.UltraButton()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlBefore = New System.Windows.Forms.Panel()
        Me.pnlAfter = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnClose)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Yes
        resources.ApplyResources(Me.btnClose, "btnClose")
        Me.btnClose.Name = "btnClose"
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.pnlBefore, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.pnlAfter, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.UltraLabel1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.UltraLabel2, 1, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'pnlBefore
        '
        resources.ApplyResources(Me.pnlBefore, "pnlBefore")
        Me.pnlBefore.Name = "pnlBefore"
        '
        'pnlAfter
        '
        resources.ApplyResources(Me.pnlAfter, "pnlAfter")
        Me.pnlAfter.Name = "pnlAfter"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'frmPhotoBeforeAfterCompare
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.Panel3)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPhotoBeforeAfterCompare"
        Me.Panel3.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlBefore As System.Windows.Forms.Panel
    Friend WithEvents pnlAfter As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnClose As Infragistics.Win.Misc.UltraButton
End Class
