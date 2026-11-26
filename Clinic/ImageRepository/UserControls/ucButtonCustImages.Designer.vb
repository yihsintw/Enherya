<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucButtonCustImages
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
        Me.components = New System.ComponentModel.Container
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim UltraToolTipInfo1 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("療程前後照片對照", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Me.ucBtnCustImage = New Infragistics.Win.Misc.UltraButton
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.SuspendLayout()
        '
        'ucBtnCustImage
        '
        Appearance1.Image = Global.Clinic13.My.Resources.Resources.Accountant_Edit
        Me.ucBtnCustImage.Appearance = Appearance1
        Me.ucBtnCustImage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucBtnCustImage.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ucBtnCustImage.Location = New System.Drawing.Point(0, 0)
        Me.ucBtnCustImage.Name = "ucBtnCustImage"
        Me.ucBtnCustImage.Size = New System.Drawing.Size(128, 31)
        Me.ucBtnCustImage.TabIndex = 0
        Me.ucBtnCustImage.Text = "術前/後 [0/0]"
        UltraToolTipInfo1.ToolTipText = "療程前後照片對照"
        Me.UltraToolTipManager1.SetUltraToolTip(Me.ucBtnCustImage, UltraToolTipInfo1)
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'ucButtonCustImages
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ucBtnCustImage)
        Me.Name = "ucButtonCustImages"
        Me.Size = New System.Drawing.Size(128, 31)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucBtnCustImage As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager

End Class
