<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucProgressBar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucProgressBar))
        Me.ActivityIndicator = New Infragistics.Win.UltraActivityIndicator.UltraActivityIndicator()
        Me.SuspendLayout()
        '
        'ActivityIndicator
        '
        Me.ActivityIndicator.AnimationEnabled = True
        Me.ActivityIndicator.AnimationSpeed = 10
        Me.ActivityIndicator.CausesValidation = True
        resources.ApplyResources(Me.ActivityIndicator, "ActivityIndicator")
        Me.ActivityIndicator.Name = "ActivityIndicator"
        Me.ActivityIndicator.TabStop = True
        '
        'ucProgressBar
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ActivityIndicator)
        Me.Name = "ucProgressBar"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ActivityIndicator As Infragistics.Win.UltraActivityIndicator.UltraActivityIndicator

End Class
