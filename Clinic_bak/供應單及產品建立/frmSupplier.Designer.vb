<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSupplier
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSupplier))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("main", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sup_no", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("company_name")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("company_type")
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("zip_code")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("address")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone1")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone2")
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_fax")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("comment")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("contact")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("contact_phone_work")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("contact_phone_mobile")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("contact_email")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("contact")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("contact_phone_work")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("contact_phone_mobile")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("contact_email")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sup_no")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("company_name")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("company_type")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("zip_code")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("address")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone1")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone2")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_fax")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("comment")
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.frmSupplier_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.UltraGrid1 = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnFilter = New Infragistics.Win.Misc.UltraButton()
        Me.txtSupName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmSupplier_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmSupplier_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmSupplier_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmSupplier_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.frmSupplier_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmSupplier_Fill_Panel.SuspendLayout()
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.txtSupName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmSupplier_Fill_Panel
        '
        '
        'frmSupplier_Fill_Panel.ClientArea
        '
        Me.frmSupplier_Fill_Panel.ClientArea.Controls.Add(Me.UltraGrid1)
        Me.frmSupplier_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmSupplier_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmSupplier_Fill_Panel, "frmSupplier_Fill_Panel")
        Me.frmSupplier_Fill_Panel.Name = "frmSupplier_Fill_Panel"
        '
        'UltraGrid1
        '
        Me.UltraGrid1.DataSource = Me.UltraDataSource1
        Appearance1.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Appearance = Appearance1
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        UltraGridColumn1.CellAppearance = Appearance6
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        UltraGridColumn1.Header.Appearance = Appearance7
        resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 89
        UltraGridColumn1.ForceApplyResources = "Header"
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        UltraGridColumn2.CellAppearance = Appearance8
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        UltraGridColumn2.Header.Appearance = Appearance9
        resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
        UltraGridColumn2.Header.VisiblePosition = 2
        UltraGridColumn2.Width = 173
        UltraGridColumn2.ForceApplyResources = "Header"
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        UltraGridColumn3.CellAppearance = Appearance10
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        UltraGridColumn3.Header.Appearance = Appearance11
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 1
        UltraGridColumn3.Width = 116
        UltraGridColumn3.ForceApplyResources = "Header"
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        UltraGridColumn4.CellAppearance = Appearance12
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        UltraGridColumn4.Header.Appearance = Appearance13
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.Width = 72
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        UltraGridColumn5.CellAppearance = Appearance14
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        UltraGridColumn5.Header.Appearance = Appearance15
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.Width = 219
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        UltraGridColumn6.CellAppearance = Appearance16
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        UltraGridColumn6.Header.Appearance = Appearance17
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn6.Width = 131
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        UltraGridColumn7.CellAppearance = Appearance18
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        UltraGridColumn7.Header.Appearance = Appearance19
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn7.Width = 148
        UltraGridColumn7.ForceApplyResources = "Header"
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        UltraGridColumn8.CellAppearance = Appearance20
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        UltraGridColumn8.Header.Appearance = Appearance21
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn8.Width = 136
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        UltraGridColumn9.CellAppearance = Appearance22
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        UltraGridColumn9.Header.Appearance = Appearance23
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn9.Width = 115
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.Header.VisiblePosition = 9
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10})
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        UltraGridBand1.Override.CellAppearance = Appearance24
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 0
        UltraGridColumn11.Width = 84
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 1
        UltraGridColumn12.ForceApplyResources = "Header"
        UltraGridColumn13.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 2
        UltraGridColumn13.ForceApplyResources = "Header"
        UltraGridColumn14.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 3
        UltraGridColumn14.Width = 222
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14})
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = "FontData|"
        UltraGridBand2.Override.CellAppearance = Appearance25
        UltraGridBand2.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Me.UltraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.UltraGrid1.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Appearance2.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.CardAreaAppearance = Appearance2
        Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance3.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance3.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForeColor = System.Drawing.Color.White
        Appearance3.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.HeaderAppearance = Appearance3
        Appearance4.BackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(130, Byte), Integer))
        Appearance4.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(68, Byte), Integer))
        Appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.RowSelectorAppearance = Appearance4
        Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance5.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance5.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraGrid1.DisplayLayout.Override.SelectedRowAppearance = Appearance5
        resources.ApplyResources(Me.UltraGrid1, "UltraGrid1")
        Me.UltraGrid1.Name = "UltraGrid1"
        '
        'UltraDataSource1
        '
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4})
        Me.UltraDataSource1.Band.ChildBands.AddRange(New Object() {UltraDataBand1})
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12, UltraDataColumn13})
        Me.UltraDataSource1.Band.Key = "main"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnFilter)
        Me.Panel1.Controls.Add(Me.txtSupName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnFilter
        '
        Me.btnFilter.ButtonStyle = Infragistics.Win.UIElementButtonStyle.ButtonSoft
        resources.ApplyResources(Me.btnFilter, "btnFilter")
        Me.btnFilter.Name = "btnFilter"
        '
        'txtSupName
        '
        resources.ApplyResources(Me.txtSupName, "txtSupName")
        Me.txtSupName.Name = "txtSupName"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance59, "Appearance59")
        resources.ApplyResources(Appearance59.FontData, "Appearance59.FontData")
        Appearance59.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance59
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        '_frmSupplier_Toolbars_Dock_Area_Left
        '
        Me._frmSupplier_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSupplier_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmSupplier_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmSupplier_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmSupplier_Toolbars_Dock_Area_Left, "_frmSupplier_Toolbars_Dock_Area_Left")
        Me._frmSupplier_Toolbars_Dock_Area_Left.Name = "_frmSupplier_Toolbars_Dock_Area_Left"
        Me._frmSupplier_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool5, ButtonTool6})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance61.Image = Global.Clinic13.My.Resources.Resources.one_cell_left
        resources.ApplyResources(Appearance61.FontData, "Appearance61.FontData")
        resources.ApplyResources(Appearance61, "Appearance61")
        Appearance61.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance61
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance62.Image = Global.Clinic13.My.Resources.Resources.Delivery_Man_Check
        resources.ApplyResources(Appearance62.FontData, "Appearance62.FontData")
        resources.ApplyResources(Appearance62, "Appearance62")
        Appearance62.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance62
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance63.Image = CType(resources.GetObject("Appearance63.Image"), Object)
        resources.ApplyResources(Appearance63.FontData, "Appearance63.FontData")
        resources.ApplyResources(Appearance63, "Appearance63")
        Appearance63.ForceApplyResources = "FontData|"
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance63
        resources.ApplyResources(ButtonTool7.SharedPropsInternal, "ButtonTool7.SharedPropsInternal")
        ButtonTool7.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool7.SharedPropsInternal.Enabled = False
        ButtonTool7.ForceApplyResources = "SharedPropsInternal"
        Appearance64.Image = CType(resources.GetObject("Appearance64.Image"), Object)
        resources.ApplyResources(Appearance64.FontData, "Appearance64.FontData")
        resources.ApplyResources(Appearance64, "Appearance64")
        Appearance64.ForceApplyResources = "FontData|"
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance64
        resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
        ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool8.SharedPropsInternal.Enabled = False
        ButtonTool8.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4, ButtonTool7, ButtonTool8})
        '
        '_frmSupplier_Toolbars_Dock_Area_Right
        '
        Me._frmSupplier_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSupplier_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmSupplier_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmSupplier_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmSupplier_Toolbars_Dock_Area_Right, "_frmSupplier_Toolbars_Dock_Area_Right")
        Me._frmSupplier_Toolbars_Dock_Area_Right.Name = "_frmSupplier_Toolbars_Dock_Area_Right"
        Me._frmSupplier_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmSupplier_Toolbars_Dock_Area_Top
        '
        Me._frmSupplier_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSupplier_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmSupplier_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmSupplier_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmSupplier_Toolbars_Dock_Area_Top, "_frmSupplier_Toolbars_Dock_Area_Top")
        Me._frmSupplier_Toolbars_Dock_Area_Top.Name = "_frmSupplier_Toolbars_Dock_Area_Top"
        Me._frmSupplier_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmSupplier_Toolbars_Dock_Area_Bottom
        '
        Me._frmSupplier_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmSupplier_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmSupplier_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmSupplier_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmSupplier_Toolbars_Dock_Area_Bottom, "_frmSupplier_Toolbars_Dock_Area_Bottom")
        Me._frmSupplier_Toolbars_Dock_Area_Bottom.Name = "_frmSupplier_Toolbars_Dock_Area_Bottom"
        Me._frmSupplier_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmSupplier
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmSupplier_Fill_Panel)
        Me.Controls.Add(Me._frmSupplier_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmSupplier_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmSupplier_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmSupplier_Toolbars_Dock_Area_Top)
        Me.Name = "frmSupplier"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.frmSupplier_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmSupplier_Fill_Panel.ResumeLayout(False)
        CType(Me.UltraGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtSupName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmSupplier_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmSupplier_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmSupplier_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmSupplier_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmSupplier_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraGrid1 As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnFilter As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtSupName As Infragistics.Win.UltraWinEditors.UltraTextEditor
End Class
