<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChangeServer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangeServer))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cbxServer = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.lblConnServer = New Infragistics.Win.Misc.UltraLabel()
        Me.txtAddress = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnTestConnection = New Infragistics.Win.Misc.UltraButton()
        Me.btnChange = New Infragistics.Win.Misc.UltraButton()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.Panel1.SuspendLayout
        CType(Me.cbxServer,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtAddress,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel2.SuspendLayout
        Me.Panel3.SuspendLayout
        Me.SuspendLayout
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cbxServer)
        Me.Panel1.Controls.Add(Me.lblConnServer)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'cbxServer
        '
        resources.ApplyResources(Me.cbxServer, "cbxServer")
        Me.cbxServer.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxServer.Name = "cbxServer"
        '
        'lblConnServer
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblConnServer.Appearance = Appearance1
        resources.ApplyResources(Me.lblConnServer, "lblConnServer")
        Me.lblConnServer.Name = "lblConnServer"
        '
        'txtAddress
        '
        resources.ApplyResources(Me.txtAddress, "txtAddress")
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ReadOnly = true
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtAddress)
        Me.Panel2.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnTestConnection)
        Me.Panel3.Controls.Add(Me.btnChange)
        Me.Panel3.Controls.Add(Me.btnCancel)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'btnTestConnection
        '
        resources.ApplyResources(Me.btnTestConnection, "btnTestConnection")
        Me.btnTestConnection.Name = "btnTestConnection"
        '
        'btnChange
        '
        resources.ApplyResources(Me.btnChange, "btnChange")
        Me.btnChange.Name = "btnChange"
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        '
        'frmChangeServer
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "frmChangeServer"
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        CType(Me.cbxServer,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtAddress,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel2.ResumeLayout(false)
        Me.Panel3.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblConnServer As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxServer As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents txtAddress As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnChange As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnTestConnection As Infragistics.Win.Misc.UltraButton
End Class
