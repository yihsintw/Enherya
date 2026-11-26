Namespace Selectors


    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmSelectYrMonth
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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectYrMonth))
            Me.UcYearMonth1 = New Clinic13.ucYearMonth()
            Me.btnOk = New Infragistics.Win.Misc.UltraButton()
            Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
            Me.SuspendLayout()
            '
            'UcYearMonth1
            '
            Me.UcYearMonth1.DataValue = New Date(2014, 2, 1, 0, 0, 0, 0)
            resources.ApplyResources(Me.UcYearMonth1, "UcYearMonth1")
            Me.UcYearMonth1.Month = 2
            Me.UcYearMonth1.Name = "UcYearMonth1"
            Me.UcYearMonth1.Year = 2014
            '
            'btnOk
            '
            Me.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK
            resources.ApplyResources(Me.btnOk, "btnOk")
            Me.btnOk.Name = "btnOk"
            '
            'btnCancel
            '
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            resources.ApplyResources(Me.btnCancel, "btnCancel")
            Me.btnCancel.Name = "btnCancel"
            '
            'frmSelectYrMonth
            '
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnOk)
            Me.Controls.Add(Me.UcYearMonth1)
            Me.Name = "frmSelectYrMonth"
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents UcYearMonth1 As Clinic13.ucYearMonth
        Friend WithEvents btnOk As Infragistics.Win.Misc.UltraButton
        Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    End Class
End Namespace