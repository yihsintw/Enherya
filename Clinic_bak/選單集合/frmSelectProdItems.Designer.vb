Namespace Selectors

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmSelectProdItems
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
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sub_cat")
            Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectProdItems))
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
            Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
            Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
            Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sub_cat")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
            Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
            Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
            Me.frmProdCategory_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.Panel5 = New System.Windows.Forms.Panel()
            Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
            Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
            Me.btnSelect = New Infragistics.Win.Misc.UltraButton()
            Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me.frmProdCategory_Fill_Panel.ClientArea.SuspendLayout()
            Me.frmProdCategory_Fill_Panel.SuspendLayout()
            Me.Panel2.SuspendLayout()
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel5.SuspendLayout()
            Me.TableLayoutPanel1.SuspendLayout()
            CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'frmProdCategory_Fill_Panel
            '
            '
            'frmProdCategory_Fill_Panel.ClientArea
            '
            Me.frmProdCategory_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
            Me.frmProdCategory_Fill_Panel.ClientArea.Controls.Add(Me.Panel5)
            Me.frmProdCategory_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
            resources.ApplyResources(Me.frmProdCategory_Fill_Panel, "frmProdCategory_Fill_Panel")
            Me.frmProdCategory_Fill_Panel.Name = "frmProdCategory_Fill_Panel"
            '
            'Panel2
            '
            Me.Panel2.Controls.Add(Me.grdResult)
            resources.ApplyResources(Me.Panel2, "Panel2")
            Me.Panel2.Name = "Panel2"
            '
            'grdResult
            '
            Me.grdResult.DataSource = Me.UltraDataSource1
            UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance1, "Appearance1")
            resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
            Appearance1.ForceApplyResources = "FontData|"
            UltraGridColumn1.CellAppearance = Appearance1
            resources.ApplyResources(Appearance2, "Appearance2")
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            Appearance2.ForceApplyResources = "FontData|"
            UltraGridColumn1.Header.Appearance = Appearance2
            resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
            UltraGridColumn1.Header.VisiblePosition = 0
            UltraGridColumn1.Width = 206
            UltraGridColumn1.ForceApplyResources = "Header"
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance3, "Appearance3")
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            Appearance3.ForceApplyResources = "FontData|"
            UltraGridColumn2.CellAppearance = Appearance3
            resources.ApplyResources(Appearance4, "Appearance4")
            resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
            Appearance4.ForceApplyResources = "FontData|"
            UltraGridColumn2.Header.Appearance = Appearance4
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 1
            UltraGridColumn2.Width = 127
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance5, "Appearance5")
            resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
            Appearance5.ForceApplyResources = "FontData|"
            UltraGridColumn3.CellAppearance = Appearance5
            resources.ApplyResources(Appearance6, "Appearance6")
            resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
            Appearance6.ForceApplyResources = "FontData|"
            UltraGridColumn3.Header.Appearance = Appearance6
            resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
            UltraGridColumn3.Header.VisiblePosition = 2
            UltraGridColumn3.Width = 338
            UltraGridColumn3.ForceApplyResources = "Header"
            UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance7, "Appearance7")
            resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
            Appearance7.ForceApplyResources = "FontData|"
            UltraGridColumn4.CellAppearance = Appearance7
            resources.ApplyResources(Appearance8, "Appearance8")
            resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
            Appearance8.ForceApplyResources = "FontData|"
            UltraGridColumn4.Header.Appearance = Appearance8
            resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
            UltraGridColumn4.Header.VisiblePosition = 3
            UltraGridColumn4.Width = 152
            UltraGridColumn4.ForceApplyResources = "Header"
            UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance9, "Appearance9")
            resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
            Appearance9.ForceApplyResources = "FontData|"
            UltraGridColumn5.CellAppearance = Appearance9
            resources.ApplyResources(Appearance10, "Appearance10")
            resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
            Appearance10.ForceApplyResources = "FontData|"
            UltraGridColumn5.Header.Appearance = Appearance10
            resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
            UltraGridColumn5.Header.VisiblePosition = 4
            UltraGridColumn5.Width = 91
            UltraGridColumn5.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5})
            UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
            UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
            Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            resources.ApplyResources(Me.grdResult, "grdResult")
            Me.grdResult.Name = "grdResult"
            '
            'UltraDataSource1
            '
            Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5})
            '
            'Panel5
            '
            Me.Panel5.Controls.Add(Me.TableLayoutPanel1)
            resources.ApplyResources(Me.Panel5, "Panel5")
            Me.Panel5.Name = "Panel5"
            '
            'TableLayoutPanel1
            '
            resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
            Me.TableLayoutPanel1.Controls.Add(Me.btnCancel, 1, 0)
            Me.TableLayoutPanel1.Controls.Add(Me.btnSelect, 0, 0)
            Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
            '
            'btnCancel
            '
            resources.ApplyResources(Me.btnCancel, "btnCancel")
            Me.btnCancel.Name = "btnCancel"
            '
            'btnSelect
            '
            Me.btnSelect.DialogResult = System.Windows.Forms.DialogResult.Cancel
            resources.ApplyResources(Me.btnSelect, "btnSelect")
            Me.btnSelect.Name = "btnSelect"
            '
            'UltraFormManager1
            '
            Me.UltraFormManager1.Form = Me
            '
            '_frmSelectTreatment_UltraFormManager_Dock_Area_Left
            '
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
            resources.ApplyResources(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left, "_frmSelectTreatment_UltraFormManager_Dock_Area_Left")
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left.Name = "_frmSelectTreatment_UltraFormManager_Dock_Area_Left"
            '
            '_frmSelectTreatment_UltraFormManager_Dock_Area_Right
            '
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
            resources.ApplyResources(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right, "_frmSelectTreatment_UltraFormManager_Dock_Area_Right")
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right.Name = "_frmSelectTreatment_UltraFormManager_Dock_Area_Right"
            '
            '_frmSelectTreatment_UltraFormManager_Dock_Area_Top
            '
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
            resources.ApplyResources(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top, "_frmSelectTreatment_UltraFormManager_Dock_Area_Top")
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top.Name = "_frmSelectTreatment_UltraFormManager_Dock_Area_Top"
            '
            '_frmSelectTreatment_UltraFormManager_Dock_Area_Bottom
            '
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
            resources.ApplyResources(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom, "_frmSelectTreatment_UltraFormManager_Dock_Area_Bottom")
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom.Name = "_frmSelectTreatment_UltraFormManager_Dock_Area_Bottom"
            '
            'frmSelectProdItems
            '
            Me.AcceptButton = Me.btnSelect
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.CancelButton = Me.btnSelect
            Me.Controls.Add(Me.frmProdCategory_Fill_Panel)
            Me.Controls.Add(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left)
            Me.Controls.Add(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right)
            Me.Controls.Add(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top)
            Me.Controls.Add(Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom)
            Me.Name = "frmSelectProdItems"
            Me.frmProdCategory_Fill_Panel.ClientArea.ResumeLayout(False)
            Me.frmProdCategory_Fill_Panel.ResumeLayout(False)
            Me.Panel2.ResumeLayout(False)
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel5.ResumeLayout(False)
            Me.TableLayoutPanel1.ResumeLayout(False)
            CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents frmProdCategory_Fill_Panel As Infragistics.Win.Misc.UltraPanel
        Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents Panel5 As System.Windows.Forms.Panel
        Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
        Friend WithEvents btnSelect As Infragistics.Win.Misc.UltraButton
        Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
        Friend WithEvents _frmSelectTreatment_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectTreatment_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectTreatment_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents _frmSelectTreatment_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
        Friend WithEvents grdResult As Infragistics.Win.UltraWinGrid.UltraGrid
    End Class
End Namespace