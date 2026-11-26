<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc轉介修正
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc轉介修正))
        Dim Appearance217 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("amount")
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance224 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance225 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance231 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance232 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim Appearance233 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance230 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance221 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlSummTransfer = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.grdSummTransfer = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsSummTransfer = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel16 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel17 = New System.Windows.Forms.Panel()
        Me.txtSummTotalTransfer = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.pnlSummTransfer.SuspendLayout
        Me.Panel9.SuspendLayout
        CType(Me.grdSummTransfer,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsSummTransfer,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel16.SuspendLayout
        Me.Panel7.SuspendLayout
        Me.Panel17.SuspendLayout
        CType(Me.txtSummTotalTransfer,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel13.SuspendLayout
        Me.Panel4.SuspendLayout
        Me.SuspendLayout
        '
        'pnlSummTransfer
        '
        Me.pnlSummTransfer.Controls.Add(Me.Panel9)
        Me.pnlSummTransfer.Controls.Add(Me.Panel7)
        Me.pnlSummTransfer.Controls.Add(Me.Panel4)
        resources.ApplyResources(Me.pnlSummTransfer, "pnlSummTransfer")
        Me.pnlSummTransfer.Name = "pnlSummTransfer"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.grdSummTransfer)
        Me.Panel9.Controls.Add(Me.Panel16)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'grdSummTransfer
        '
        Me.grdSummTransfer.DataSource = Me.dsSummTransfer
        Appearance217.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance217.FontData, "Appearance217.FontData")
        resources.ApplyResources(Appearance217, "Appearance217")
        Appearance217.ForceApplyResources = "FontData|"
        Me.grdSummTransfer.DisplayLayout.Appearance = Appearance217
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = ""
        UltraGridColumn1.CellAppearance = Appearance1
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = ""
        UltraGridColumn1.Header.Appearance = Appearance3
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 99
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = ""
        UltraGridColumn2.CellAppearance = Appearance4
        resources.ApplyResources(UltraGridColumn2, "UltraGridColumn2")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = ""
        UltraGridColumn2.Header.Appearance = Appearance5
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 97
        UltraGridColumn2.ForceApplyResources = "|Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2})
        Me.grdSummTransfer.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Appearance224.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance224.FontData, "Appearance224.FontData")
        resources.ApplyResources(Appearance224, "Appearance224")
        Appearance224.ForceApplyResources = "FontData|"
        Me.grdSummTransfer.DisplayLayout.Override.CardAreaAppearance = Appearance224
        Appearance225.BackColor = System.Drawing.Color.FromArgb(CType(CType(175,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(130,Byte),Integer))
        Appearance225.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99,Byte),Integer), CType(CType(122,Byte),Integer), CType(CType(68,Byte),Integer))
        Appearance225.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance225.FontData, "Appearance225.FontData")
        Appearance225.ForeColor = System.Drawing.Color.White
        Appearance225.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance225, "Appearance225")
        Appearance225.ForceApplyResources = "FontData|"
        Me.grdSummTransfer.DisplayLayout.Override.HeaderAppearance = Appearance225
        Appearance231.BackColor = System.Drawing.Color.FromArgb(CType(CType(175,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(130,Byte),Integer))
        Appearance231.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99,Byte),Integer), CType(CType(122,Byte),Integer), CType(CType(68,Byte),Integer))
        Appearance231.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance231.FontData, "Appearance231.FontData")
        resources.ApplyResources(Appearance231, "Appearance231")
        Appearance231.ForceApplyResources = "FontData|"
        Me.grdSummTransfer.DisplayLayout.Override.RowSelectorAppearance = Appearance231
        Appearance232.BackColor = System.Drawing.Color.FromArgb(CType(CType(251,Byte),Integer), CType(CType(230,Byte),Integer), CType(CType(148,Byte),Integer))
        Appearance232.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238,Byte),Integer), CType(CType(149,Byte),Integer), CType(CType(21,Byte),Integer))
        Appearance232.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance232.FontData, "Appearance232.FontData")
        resources.ApplyResources(Appearance232, "Appearance232")
        Appearance232.ForceApplyResources = "FontData|"
        Me.grdSummTransfer.DisplayLayout.Override.SelectedRowAppearance = Appearance232
        resources.ApplyResources(Me.grdSummTransfer, "grdSummTransfer")
        Me.grdSummTransfer.Name = "grdSummTransfer"
        '
        'dsSummTransfer
        '
        UltraDataColumn2.DataType = GetType(Integer)
        Me.dsSummTransfer.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        '
        'Panel16
        '
        Me.Panel16.Controls.Add(Me.Panel5)
        Me.Panel16.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.Panel16, "Panel16")
        Me.Panel16.Name = "Panel16"
        '
        'Panel5
        '
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'UltraLabel10
        '
        Appearance233.BackColor = System.Drawing.Color.Khaki
        resources.ApplyResources(Appearance233, "Appearance233")
        resources.ApplyResources(Appearance233.FontData, "Appearance233.FontData")
        Appearance233.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance233
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Panel17)
        Me.Panel7.Controls.Add(Me.Panel13)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'Panel17
        '
        Me.Panel17.Controls.Add(Me.txtSummTotalTransfer)
        Me.Panel17.Controls.Add(Me.UltraLabel11)
        resources.ApplyResources(Me.Panel17, "Panel17")
        Me.Panel17.Name = "Panel17"
        '
        'txtSummTotalTransfer
        '
        resources.ApplyResources(Appearance230, "Appearance230")
        resources.ApplyResources(Appearance230.FontData, "Appearance230.FontData")
        Appearance230.ForceApplyResources = "FontData|"
        Me.txtSummTotalTransfer.Appearance = Appearance230
        resources.ApplyResources(Me.txtSummTotalTransfer, "txtSummTotalTransfer")
        Me.txtSummTotalTransfer.Name = "txtSummTotalTransfer"
        Me.txtSummTotalTransfer.ReadOnly = true
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'Panel13
        '
        Me.Panel13.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel13, "Panel13")
        Me.Panel13.Name = "Panel13"
        '
        'UltraLabel3
        '
        Appearance221.BackColor = System.Drawing.Color.Khaki
        resources.ApplyResources(Appearance221, "Appearance221")
        resources.ApplyResources(Appearance221.FontData, "Appearance221.FontData")
        Appearance221.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance221
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Panel6)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'Panel6
        '
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'uc轉介修正
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlSummTransfer)
        Me.Name = "uc轉介修正"
        Me.pnlSummTransfer.ResumeLayout(false)
        Me.Panel9.ResumeLayout(false)
        CType(Me.grdSummTransfer,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsSummTransfer,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel16.ResumeLayout(false)
        Me.Panel7.ResumeLayout(false)
        Me.Panel17.ResumeLayout(false)
        Me.Panel17.PerformLayout
        CType(Me.txtSummTotalTransfer,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel13.ResumeLayout(false)
        Me.Panel4.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents pnlSummTransfer As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents grdSummTransfer As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel16 As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel17 As System.Windows.Forms.Panel
    Friend WithEvents txtSummTotalTransfer As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel13 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents dsSummTransfer As Infragistics.Win.UltraWinDataSource.UltraDataSource

End Class
