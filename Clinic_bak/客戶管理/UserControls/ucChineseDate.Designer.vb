<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucChineseDate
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
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucChineseDate))
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.lblChinese = New Infragistics.Win.Misc.UltraLabel()
        Me.txtYear = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.lblYear = New Infragistics.Win.Misc.UltraLabel()
        Me.lblMonth = New Infragistics.Win.Misc.UltraLabel()
        Me.txtMonth = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.lblDay = New Infragistics.Win.Misc.UltraLabel()
        Me.txtDay = New Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit()
        Me.SuspendLayout()
        '
        'lblChinese
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.lblChinese.Appearance = Appearance3
        resources.ApplyResources(Me.lblChinese, "lblChinese")
        Me.lblChinese.Name = "lblChinese"
        '
        'txtYear
        '
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.txtYear.Appearance = Appearance4
        Me.txtYear.DataMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        Me.txtYear.DisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        resources.ApplyResources(Me.txtYear, "txtYear")
        Me.txtYear.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtYear.InputMask = "999"
        Me.txtYear.Name = "txtYear"
        Me.txtYear.PromptChar = Global.Microsoft.VisualBasic.ChrW(32)
        '
        'lblYear
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.lblYear.Appearance = Appearance5
        resources.ApplyResources(Me.lblYear, "lblYear")
        Me.lblYear.Name = "lblYear"
        '
        'lblMonth
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.lblMonth.Appearance = Appearance6
        resources.ApplyResources(Me.lblMonth, "lblMonth")
        Me.lblMonth.Name = "lblMonth"
        '
        'txtMonth
        '
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.txtMonth.Appearance = Appearance7
        Me.txtMonth.DataMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        Me.txtMonth.DisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        resources.ApplyResources(Me.txtMonth, "txtMonth")
        Me.txtMonth.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtMonth.InputMask = "99"
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.PromptChar = Global.Microsoft.VisualBasic.ChrW(32)
        '
        'lblDay
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblDay.Appearance = Appearance1
        resources.ApplyResources(Me.lblDay, "lblDay")
        Me.lblDay.Name = "lblDay"
        '
        'txtDay
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.txtDay.Appearance = Appearance2
        Me.txtDay.DataMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        Me.txtDay.DisplayMode = Infragistics.Win.UltraWinMaskedEdit.MaskMode.Raw
        resources.ApplyResources(Me.txtDay, "txtDay")
        Me.txtDay.EditAs = Infragistics.Win.UltraWinMaskedEdit.EditAsType.UseSpecifiedMask
        Me.txtDay.InputMask = "99"
        Me.txtDay.Name = "txtDay"
        Me.txtDay.PromptChar = Global.Microsoft.VisualBasic.ChrW(32)
        '
        'ucChineseDate
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.lblDay)
        Me.Controls.Add(Me.txtDay)
        Me.Controls.Add(Me.lblMonth)
        Me.Controls.Add(Me.txtMonth)
        Me.Controls.Add(Me.lblYear)
        Me.Controls.Add(Me.txtYear)
        Me.Controls.Add(Me.lblChinese)
        Me.Name = "ucChineseDate"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblChinese As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtYear As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit
    Friend WithEvents lblYear As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblMonth As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtMonth As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit
    Friend WithEvents lblDay As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtDay As Infragistics.Win.UltraWinMaskedEdit.UltraMaskedEdit

End Class
