Namespace Selectors
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmOrderListSelectors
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
            Me.components = New System.ComponentModel.Container()
            Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOrderListSelectors))
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_date")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
            Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
            Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_date")
            Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
            Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("create_name")
            Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
            Me.dsOrder = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.Panel1.SuspendLayout()
            CType(Me.dsOrder, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.UltraLabel1)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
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
            'dsOrder
            '
            Me.dsOrder.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
            '
            'grdResult
            '
            Me.grdResult.DataSource = Me.dsOrder
            Appearance14.BackColor = System.Drawing.Color.White
            resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
            resources.ApplyResources(Appearance14, "Appearance14")
            Appearance14.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Appearance = Appearance14
            UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance2, "Appearance2")
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            Appearance2.ForceApplyResources = "FontData|"
            UltraGridColumn1.CellAppearance = Appearance2
            resources.ApplyResources(Appearance3, "Appearance3")
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            Appearance3.ForceApplyResources = "FontData|"
            UltraGridColumn1.Header.Appearance = Appearance3
            resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
            UltraGridColumn1.Header.VisiblePosition = 0
            UltraGridColumn1.Width = 118
            UltraGridColumn1.ForceApplyResources = "Header"
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance4, "Appearance4")
            resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
            Appearance4.ForceApplyResources = "FontData|"
            UltraGridColumn2.CellAppearance = Appearance4
            resources.ApplyResources(Appearance5, "Appearance5")
            resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
            Appearance5.ForceApplyResources = "FontData|"
            UltraGridColumn2.Header.Appearance = Appearance5
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 1
            UltraGridColumn2.Width = 102
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance6, "Appearance6")
            resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
            Appearance6.ForceApplyResources = "FontData|"
            UltraGridColumn3.CellAppearance = Appearance6
            resources.ApplyResources(Appearance7, "Appearance7")
            resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
            Appearance7.ForceApplyResources = "FontData|"
            UltraGridColumn3.Header.Appearance = Appearance7
            resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
            UltraGridColumn3.Header.VisiblePosition = 2
            UltraGridColumn3.Width = 93
            UltraGridColumn3.ForceApplyResources = "Header"
            UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance8, "Appearance8")
            resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
            Appearance8.ForceApplyResources = "FontData|"
            UltraGridColumn4.CellAppearance = Appearance8
            resources.ApplyResources(Appearance9, "Appearance9")
            resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
            Appearance9.ForceApplyResources = "FontData|"
            UltraGridColumn4.Header.Appearance = Appearance9
            resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
            UltraGridColumn4.Header.VisiblePosition = 3
            UltraGridColumn4.Width = 76
            UltraGridColumn4.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4})
            resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
            resources.ApplyResources(Appearance10, "Appearance10")
            Appearance10.ForceApplyResources = "FontData|"
            UltraGridBand1.Header.Appearance = Appearance10
            resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
            resources.ApplyResources(Appearance11, "Appearance11")
            Appearance11.ForceApplyResources = "FontData|"
            UltraGridBand1.Override.CellAppearance = Appearance11
            resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
            resources.ApplyResources(Appearance12, "Appearance12")
            Appearance12.ForceApplyResources = "FontData|"
            UltraGridBand1.Override.HeaderAppearance = Appearance12
            Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            Appearance15.BackColor = System.Drawing.Color.Transparent
            resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
            resources.ApplyResources(Appearance15, "Appearance15")
            Appearance15.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance15
            Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
            Appearance16.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
            Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
            Appearance16.ForeColor = System.Drawing.Color.White
            Appearance16.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
            resources.ApplyResources(Appearance16, "Appearance16")
            Appearance16.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance16
            Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
            Appearance17.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
            Appearance17.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
            resources.ApplyResources(Appearance17, "Appearance17")
            Appearance17.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance17
            Appearance18.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
            Appearance18.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
            Appearance18.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
            resources.ApplyResources(Appearance18, "Appearance18")
            Appearance18.ForceApplyResources = "FontData|"
            Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance18
            resources.ApplyResources(Me.grdResult, "grdResult")
            Me.grdResult.Name = "grdResult"
            '
            'frmOrderListSelectors
            '
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.grdResult)
            Me.Controls.Add(Me.Panel1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmOrderListSelectors"
            Me.ShowIcon = False
            Me.Panel1.ResumeLayout(False)
            CType(Me.dsOrder, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents dsOrder As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    End Class
End Namespace
