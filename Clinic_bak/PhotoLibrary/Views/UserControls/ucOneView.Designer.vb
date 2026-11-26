<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucOneView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucOneView))
        Me.tblPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.SuspendLayout()
        '
        'tblPanel
        '
        Me.tblPanel.AllowDrop = True
        resources.ApplyResources(Me.tblPanel, "tblPanel")
        Me.tblPanel.Name = "tblPanel"
        '
        'ucOneView
        '
        Me.AllowDrop = True
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.tblPanel)
        Me.Name = "ucOneView"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tblPanel As TableLayoutPanel
End Class
