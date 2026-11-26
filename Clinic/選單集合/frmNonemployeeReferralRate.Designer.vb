Namespace Selectors
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class frmNonemployeeReferralRate
        Inherits System.Windows.Forms.Form

        'Form overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()>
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
        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNonemployeeReferralRate))
            Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralUserName")
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralRate")
            Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ReferralCount", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Descending, False)
            Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralUserName")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralRate")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("ReferralCount")
            Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
            Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
            Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
            Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
            Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuAdd")
            Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
            Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Me.frmProdCategory_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
            Me.grdNonemployeeReferralRate = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.dsNonemployeeReferralRate = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.txtName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
            Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
            Me._frmProdCategory_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
            Me._frmProdCategory_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me._frmProdCategory_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me._frmProdCategory_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
            Me.bwLoad = New System.ComponentModel.BackgroundWorker()
            Me.frmProdCategory_Fill_Panel.ClientArea.SuspendLayout()
            Me.frmProdCategory_Fill_Panel.SuspendLayout()
            CType(Me.grdNonemployeeReferralRate, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dsNonemployeeReferralRate, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            CType(Me.txtName, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'frmProdCategory_Fill_Panel
            '
            '
            'frmProdCategory_Fill_Panel.ClientArea
            '
            Me.frmProdCategory_Fill_Panel.ClientArea.Controls.Add(Me.grdNonemployeeReferralRate)
            Me.frmProdCategory_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
            Me.frmProdCategory_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
            resources.ApplyResources(Me.frmProdCategory_Fill_Panel, "frmProdCategory_Fill_Panel")
            Me.frmProdCategory_Fill_Panel.Name = "frmProdCategory_Fill_Panel"
            '
            'grdNonemployeeReferralRate
            '
            Me.grdNonemployeeReferralRate.DataSource = Me.dsNonemployeeReferralRate
            Appearance1.BackColor = System.Drawing.Color.White
            Appearance1.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance1.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
            resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
            resources.ApplyResources(Appearance1, "Appearance1")
            Appearance1.ForceApplyResources = "FontData|"
            Me.grdNonemployeeReferralRate.DisplayLayout.Appearance = Appearance1
            UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
            UltraGridColumn1.Header.VisiblePosition = 0
            UltraGridColumn1.Width = 105
            UltraGridColumn1.ForceApplyResources = "Header"
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance13, "Appearance13")
            resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
            Appearance13.ForceApplyResources = "FontData|"
            UltraGridColumn2.CellAppearance = Appearance13
            resources.ApplyResources(Appearance14, "Appearance14")
            resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
            Appearance14.ForceApplyResources = "FontData|"
            UltraGridColumn2.Header.Appearance = Appearance14
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 1
            UltraGridColumn2.Width = 48
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance15, "Appearance15")
            resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
            Appearance15.ForceApplyResources = "FontData|"
            UltraGridColumn3.CellAppearance = Appearance15
            resources.ApplyResources(Appearance16, "Appearance16")
            resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
            Appearance16.ForceApplyResources = "FontData|"
            UltraGridColumn3.Header.Appearance = Appearance16
            resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
            UltraGridColumn3.Header.VisiblePosition = 2
            UltraGridColumn3.Width = 88
            UltraGridColumn3.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3})
            UltraGridBand1.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.Yes
            UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
            UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
            Me.grdNonemployeeReferralRate.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            Me.grdNonemployeeReferralRate.DisplayLayout.InterBandSpacing = 10
            Appearance2.BackColor = System.Drawing.Color.Transparent
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            resources.ApplyResources(Appearance2, "Appearance2")
            Appearance2.ForceApplyResources = "FontData|"
            Me.grdNonemployeeReferralRate.DisplayLayout.Override.CardAreaAppearance = Appearance2
            Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance3.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Appearance3.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance3.ForeColor = System.Drawing.Color.White
            resources.ApplyResources(Appearance3, "Appearance3")
            Appearance3.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            Appearance3.ForceApplyResources = "FontData|"
            Me.grdNonemployeeReferralRate.DisplayLayout.Override.HeaderAppearance = Appearance3
            Appearance4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
            resources.ApplyResources(Appearance4, "Appearance4")
            Appearance4.ForceApplyResources = "FontData|"
            Me.grdNonemployeeReferralRate.DisplayLayout.Override.RowAppearance = Appearance4
            Appearance5.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(255, Byte), Integer))
            Appearance5.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Appearance5.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
            resources.ApplyResources(Appearance5, "Appearance5")
            Appearance5.ForceApplyResources = "FontData|"
            Me.grdNonemployeeReferralRate.DisplayLayout.Override.RowSelectorAppearance = Appearance5
            Me.grdNonemployeeReferralRate.DisplayLayout.Override.RowSelectorWidth = 12
            Me.grdNonemployeeReferralRate.DisplayLayout.Override.RowSpacingBefore = 2
            Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(129, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(226, Byte), Integer))
            Appearance6.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(254, Byte), Integer))
            Appearance6.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance6.ForeColor = System.Drawing.Color.Black
            resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
            resources.ApplyResources(Appearance6, "Appearance6")
            Appearance6.ForceApplyResources = "FontData|"
            Me.grdNonemployeeReferralRate.DisplayLayout.Override.SelectedRowAppearance = Appearance6
            Me.grdNonemployeeReferralRate.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(208, Byte), Integer))
            Me.grdNonemployeeReferralRate.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
            resources.ApplyResources(Me.grdNonemployeeReferralRate, "grdNonemployeeReferralRate")
            Me.grdNonemployeeReferralRate.Name = "grdNonemployeeReferralRate"
            '
            'dsNonemployeeReferralRate
            '
            UltraDataColumn2.DataType = GetType(Double)
            UltraDataColumn3.DataType = GetType(Integer)
            Me.dsNonemployeeReferralRate.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3})
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.txtName)
            Me.Panel1.Controls.Add(Me.UltraLabel1)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
            '
            'txtName
            '
            resources.ApplyResources(Me.txtName, "txtName")
            Me.txtName.Name = "txtName"
            '
            'UltraLabel1
            '
            resources.ApplyResources(Appearance17, "Appearance17")
            resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
            Appearance17.ForceApplyResources = "FontData|"
            Me.UltraLabel1.Appearance = Appearance17
            resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
            Me.UltraLabel1.Name = "UltraLabel1"
            '
            '_frmProdCategory_Toolbars_Dock_Area_Left
            '
            Me._frmProdCategory_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmProdCategory_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
            Me._frmProdCategory_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
            Me._frmProdCategory_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmProdCategory_Toolbars_Dock_Area_Left, "_frmProdCategory_Toolbars_Dock_Area_Left")
            Me._frmProdCategory_Toolbars_Dock_Area_Left.Name = "_frmProdCategory_Toolbars_Dock_Area_Left"
            Me._frmProdCategory_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
            '
            'UltraToolbarsManager1
            '
            resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
            resources.ApplyResources(Appearance7, "Appearance7")
            Appearance7.ForceApplyResources = "FontData|"
            Me.UltraToolbarsManager1.Appearance = Appearance7
            Me.UltraToolbarsManager1.DesignerFlags = 1
            Me.UltraToolbarsManager1.DockWithinContainer = Me
            Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
            Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
            UltraToolbar1.DockedColumn = 0
            UltraToolbar1.DockedRow = 0
            UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1})
            resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
            Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
            Appearance8.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
            resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
            resources.ApplyResources(Appearance8, "Appearance8")
            Appearance8.ForceApplyResources = "FontData|"
            ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance8
            resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
            ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
            ButtonTool3.ForceApplyResources = "SharedPropsInternal"
            Appearance9.Image = CType(resources.GetObject("Appearance9.Image"), Object)
            resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
            resources.ApplyResources(Appearance9, "Appearance9")
            Appearance9.ForceApplyResources = "FontData|"
            ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance9
            resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
            ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.DefaultForToolType
            ButtonTool4.ForceApplyResources = "SharedPropsInternal"
            Appearance10.Image = CType(resources.GetObject("Appearance10.Image"), Object)
            resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
            resources.ApplyResources(Appearance10, "Appearance10")
            Appearance10.ForceApplyResources = "FontData|"
            ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance10
            resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
            ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.DefaultForToolType
            ButtonTool6.ForceApplyResources = "SharedPropsInternal"
            Appearance11.Image = CType(resources.GetObject("Appearance11.Image"), Object)
            resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
            resources.ApplyResources(Appearance11, "Appearance11")
            Appearance11.ForceApplyResources = "FontData|"
            ButtonTool8.SharedPropsInternal.AppearancesLarge.Appearance = Appearance11
            Appearance12.Image = CType(resources.GetObject("Appearance12.Image"), Object)
            resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
            resources.ApplyResources(Appearance12, "Appearance12")
            Appearance12.ForceApplyResources = "FontData|"
            ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
            resources.ApplyResources(ButtonTool8.SharedPropsInternal, "ButtonTool8.SharedPropsInternal")
            ButtonTool8.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.DefaultForToolType
            ButtonTool8.SharedPropsInternal.Enabled = False
            ButtonTool8.ForceApplyResources = "SharedPropsInternal"
            Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6, ButtonTool8})
            '
            '_frmProdCategory_Toolbars_Dock_Area_Right
            '
            Me._frmProdCategory_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmProdCategory_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
            Me._frmProdCategory_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
            Me._frmProdCategory_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmProdCategory_Toolbars_Dock_Area_Right, "_frmProdCategory_Toolbars_Dock_Area_Right")
            Me._frmProdCategory_Toolbars_Dock_Area_Right.Name = "_frmProdCategory_Toolbars_Dock_Area_Right"
            Me._frmProdCategory_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
            '
            '_frmProdCategory_Toolbars_Dock_Area_Top
            '
            Me._frmProdCategory_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmProdCategory_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
            Me._frmProdCategory_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
            Me._frmProdCategory_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmProdCategory_Toolbars_Dock_Area_Top, "_frmProdCategory_Toolbars_Dock_Area_Top")
            Me._frmProdCategory_Toolbars_Dock_Area_Top.Name = "_frmProdCategory_Toolbars_Dock_Area_Top"
            Me._frmProdCategory_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
            '
            '_frmProdCategory_Toolbars_Dock_Area_Bottom
            '
            Me._frmProdCategory_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmProdCategory_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
            Me._frmProdCategory_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
            Me._frmProdCategory_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Me._frmProdCategory_Toolbars_Dock_Area_Bottom, "_frmProdCategory_Toolbars_Dock_Area_Bottom")
            Me._frmProdCategory_Toolbars_Dock_Area_Bottom.Name = "_frmProdCategory_Toolbars_Dock_Area_Bottom"
            Me._frmProdCategory_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
            '
            'bwLoad
            '
            '
            'frmNonemployeeReferralRate
            '
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.frmProdCategory_Fill_Panel)
            Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Left)
            Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Right)
            Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Bottom)
            Me.Controls.Add(Me._frmProdCategory_Toolbars_Dock_Area_Top)
            Me.KeyPreview = True
            Me.Name = "frmNonemployeeReferralRate"
            Me.frmProdCategory_Fill_Panel.ClientArea.ResumeLayout(False)
            Me.frmProdCategory_Fill_Panel.ResumeLayout(False)
            CType(Me.grdNonemployeeReferralRate, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dsNonemployeeReferralRate, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            CType(Me.txtName, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
        Friend WithEvents frmProdCategory_Fill_Panel As Infragistics.Win.Misc.UltraPanel
        Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents _frmProdCategory_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
        Friend WithEvents grdNonemployeeReferralRate As Infragistics.Win.UltraWinGrid.UltraGrid
        Friend WithEvents dsNonemployeeReferralRate As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
        Friend WithEvents Panel1 As Panel
        Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents txtName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    End Class
End Namespace