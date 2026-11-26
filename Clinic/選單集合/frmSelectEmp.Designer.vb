Namespace Selectors

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmSelectEmp
        Inherits BaseForm ' System.Windows.Forms.Form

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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectEmp))
            Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
            Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.btnSearch = New Infragistics.Win.Misc.UltraButton()
            Me.btnSelect = New Infragistics.Win.Misc.UltraButton()
            Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
            Me.cbxPos = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
            Me.lblID = New System.Windows.Forms.Label()
            Me.Label1 = New System.Windows.Forms.Label()
            Me.Label2 = New System.Windows.Forms.Label()
            Me.txtEmpName = New System.Windows.Forms.TextBox()
            Me.txtEmpID = New System.Windows.Forms.TextBox()
            Me.pnlQuery = New System.Windows.Forms.Panel()
            Me.grdEmp = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.dsEmp = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
            Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me.Panel1.SuspendLayout()
            CType(Me.cbxPos, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlQuery.SuspendLayout()
            CType(Me.grdEmp, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dsEmp, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.btnSearch)
            Me.Panel1.Controls.Add(Me.btnSelect)
            Me.Panel1.Controls.Add(Me.btnCancel)
            Me.Panel1.Controls.Add(Me.cbxPos)
            Me.Panel1.Controls.Add(Me.lblID)
            Me.Panel1.Controls.Add(Me.Label1)
            Me.Panel1.Controls.Add(Me.Label2)
            Me.Panel1.Controls.Add(Me.txtEmpName)
            Me.Panel1.Controls.Add(Me.txtEmpID)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
            '
            'btnSearch
            '
            resources.ApplyResources(Me.btnSearch, "btnSearch")
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.StyleLibraryName = "MenuButton"
            Me.btnSearch.StyleSetName = "button"
            '
            'btnSelect
            '
            resources.ApplyResources(Me.btnSelect, "btnSelect")
            Me.btnSelect.Name = "btnSelect"
            Me.btnSelect.StyleLibraryName = "MenuButton"
            Me.btnSelect.StyleSetName = "button"
            '
            'btnCancel
            '
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            resources.ApplyResources(Me.btnCancel, "btnCancel")
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.StyleLibraryName = "MenuButton"
            Me.btnCancel.StyleSetName = "button"
            '
            'cbxPos
            '
            resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
            resources.ApplyResources(Appearance1, "Appearance1")
            Appearance1.ForceApplyResources = "FontData|"
            Me.cbxPos.Appearance = Appearance1
            Me.cbxPos.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
            Me.cbxPos.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
            resources.ApplyResources(Me.cbxPos, "cbxPos")
            Me.cbxPos.Name = "cbxPos"
            '
            'lblID
            '
            resources.ApplyResources(Me.lblID, "lblID")
            Me.lblID.Name = "lblID"
            '
            'Label1
            '
            resources.ApplyResources(Me.Label1, "Label1")
            Me.Label1.Name = "Label1"
            '
            'Label2
            '
            resources.ApplyResources(Me.Label2, "Label2")
            Me.Label2.Name = "Label2"
            '
            'txtEmpName
            '
            Me.txtEmpName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
            Me.txtEmpName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
            resources.ApplyResources(Me.txtEmpName, "txtEmpName")
            Me.txtEmpName.Name = "txtEmpName"
            '
            'txtEmpID
            '
            Me.txtEmpID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
            Me.txtEmpID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
            Me.txtEmpID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
            resources.ApplyResources(Me.txtEmpID, "txtEmpID")
            Me.txtEmpID.Name = "txtEmpID"
            '
            'pnlQuery
            '
            Me.pnlQuery.BackColor = System.Drawing.Color.PaleGoldenrod
            Me.pnlQuery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlQuery.Controls.Add(Me.grdEmp)
            Me.pnlQuery.Controls.Add(Me.UltraSplitter1)
            Me.pnlQuery.Controls.Add(Me.Panel1)
            resources.ApplyResources(Me.pnlQuery, "pnlQuery")
            Me.pnlQuery.Name = "pnlQuery"
            '
            'grdEmp
            '
            Me.grdEmp.DataSource = Me.dsEmp
            Appearance2.BackColor = System.Drawing.SystemColors.Window
            Appearance2.BorderColor = System.Drawing.SystemColors.InactiveCaption
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            resources.ApplyResources(Appearance2, "Appearance2")
            Appearance2.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Appearance = Appearance2
            UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
            UltraGridColumn1.Header.VisiblePosition = 0
            UltraGridColumn1.Width = 67
            UltraGridColumn1.ForceApplyResources = "Header"
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 1
            UltraGridColumn2.Width = 98
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
            UltraGridColumn3.Header.VisiblePosition = 2
            UltraGridColumn3.Width = 216
            UltraGridColumn3.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3})
            Me.grdEmp.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            Me.grdEmp.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
            Me.grdEmp.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
            Appearance3.BackColor = System.Drawing.SystemColors.ActiveBorder
            Appearance3.BackColor2 = System.Drawing.SystemColors.ControlDark
            Appearance3.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance3.BorderColor = System.Drawing.SystemColors.Window
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            resources.ApplyResources(Appearance3, "Appearance3")
            Appearance3.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.GroupByBox.Appearance = Appearance3
            Appearance10.ForeColor = System.Drawing.SystemColors.GrayText
            resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
            resources.ApplyResources(Appearance10, "Appearance10")
            Appearance10.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance10
            Me.grdEmp.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
            Appearance9.BackColor = System.Drawing.SystemColors.ControlLightLight
            Appearance9.BackColor2 = System.Drawing.SystemColors.Control
            Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
            Appearance9.ForeColor = System.Drawing.SystemColors.GrayText
            resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
            resources.ApplyResources(Appearance9, "Appearance9")
            Appearance9.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.GroupByBox.PromptAppearance = Appearance9
            Appearance16.BackColor = System.Drawing.SystemColors.Window
            Appearance16.ForeColor = System.Drawing.SystemColors.ControlText
            resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
            resources.ApplyResources(Appearance16, "Appearance16")
            Appearance16.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.ActiveCellAppearance = Appearance16
            Appearance19.BackColor = System.Drawing.SystemColors.Highlight
            Appearance19.ForeColor = System.Drawing.SystemColors.HighlightText
            resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
            resources.ApplyResources(Appearance19, "Appearance19")
            Appearance19.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.ActiveRowAppearance = Appearance19
            Me.grdEmp.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
            Me.grdEmp.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
            Appearance21.BackColor = System.Drawing.SystemColors.Window
            resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
            resources.ApplyResources(Appearance21, "Appearance21")
            Appearance21.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.CardAreaAppearance = Appearance21
            Appearance17.BorderColor = System.Drawing.Color.Silver
            Appearance17.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
            resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
            resources.ApplyResources(Appearance17, "Appearance17")
            Appearance17.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.CellAppearance = Appearance17
            Me.grdEmp.DisplayLayout.Override.CellPadding = 0
            Appearance15.BackColor = System.Drawing.SystemColors.Control
            Appearance15.BackColor2 = System.Drawing.SystemColors.ControlDark
            Appearance15.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
            Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
            Appearance15.BorderColor = System.Drawing.SystemColors.Window
            resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
            resources.ApplyResources(Appearance15, "Appearance15")
            Appearance15.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.GroupByRowAppearance = Appearance15
            resources.ApplyResources(Appearance14, "Appearance14")
            resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
            Appearance14.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.HeaderAppearance = Appearance14
            Me.grdEmp.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
            Appearance20.BackColor = System.Drawing.SystemColors.Window
            Appearance20.BorderColor = System.Drawing.Color.Silver
            resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
            resources.ApplyResources(Appearance20, "Appearance20")
            Appearance20.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.RowAppearance = Appearance20
            Appearance18.BackColor = System.Drawing.SystemColors.ControlLight
            resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
            resources.ApplyResources(Appearance18, "Appearance18")
            Appearance18.ForceApplyResources = "FontData|"
            Me.grdEmp.DisplayLayout.Override.TemplateAddRowAppearance = Appearance18
            resources.ApplyResources(Me.grdEmp, "grdEmp")
            Me.grdEmp.Name = "grdEmp"
            '
            'dsEmp
            '
            Me.dsEmp.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3})
            '
            'UltraSplitter1
            '
            resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
            Me.UltraSplitter1.Name = "UltraSplitter1"
            Me.UltraSplitter1.RestoreExtent = 0
            '
            'UltraFormManager1
            '
            Me.UltraFormManager1.Form = Me
            '
            '_frmSelectCustomer_UltraFormManager_Dock_Area_Left
            '
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
            resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left, "_frmSelectCustomer_UltraFormManager_Dock_Area_Left")
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Left"
            '
            '_frmSelectCustomer_UltraFormManager_Dock_Area_Right
            '
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
            resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right, "_frmSelectCustomer_UltraFormManager_Dock_Area_Right")
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Right"
            '
            '_frmSelectCustomer_UltraFormManager_Dock_Area_Top
            '
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
            resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top, "_frmSelectCustomer_UltraFormManager_Dock_Area_Top")
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Top"
            '
            '_frmSelectCustomer_UltraFormManager_Dock_Area_Bottom
            '
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
            resources.ApplyResources(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom, "_frmSelectCustomer_UltraFormManager_Dock_Area_Bottom")
            Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom.Name = "_frmSelectCustomer_UltraFormManager_Dock_Area_Bottom"
            '
            'frmSelectEmp
            '
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.CancelButton = Me.btnCancel
            Me.Controls.Add(Me.pnlQuery)
            Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Left)
            Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Right)
            Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Top)
            Me.Controls.Add(Me._frmSelectCustomer_UltraFormManager_Dock_Area_Bottom)
            Me.Name = "frmSelectEmp"
            Me.ShowIcon = False
            Me.Panel1.ResumeLayout(False)
            Me.Panel1.PerformLayout()
            CType(Me.cbxPos, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlQuery.ResumeLayout(False)
            CType(Me.grdEmp, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dsEmp, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents lblID As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtEmpName As System.Windows.Forms.TextBox
        Friend WithEvents txtEmpID As System.Windows.Forms.TextBox
        Friend WithEvents pnlQuery As System.Windows.Forms.Panel
        Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
        Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectCustomer_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents cbxPos As Infragistics.Win.UltraWinEditors.UltraComboEditor
        Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
        Friend WithEvents btnSelect As Infragistics.Win.Misc.UltraButton
        Friend WithEvents btnSearch As Infragistics.Win.Misc.UltraButton
        Friend WithEvents grdEmp As Infragistics.Win.UltraWinGrid.UltraGrid
        Friend WithEvents dsEmp As Infragistics.Win.UltraWinDataSource.UltraDataSource
    End Class

End Namespace