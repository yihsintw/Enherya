Namespace Selectors
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmSelectPositions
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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelectPositions))
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position_id")
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position_id")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
            Me.frmProdCategory_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
            Me.Panel5 = New System.Windows.Forms.Panel()
            Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
            Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
            Me.btnSelect = New Infragistics.Win.Misc.UltraButton()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me._frmSelectTreatment_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
            Me.frmProdCategory_Fill_Panel.ClientArea.SuspendLayout()
            Me.frmProdCategory_Fill_Panel.SuspendLayout()
            Me.Panel5.SuspendLayout()
            Me.TableLayoutPanel1.SuspendLayout()
            Me.Panel2.SuspendLayout()
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'frmProdCategory_Fill_Panel
            '
            '
            'frmProdCategory_Fill_Panel.ClientArea
            '
            Me.frmProdCategory_Fill_Panel.ClientArea.Controls.Add(Me.Panel5)
            Me.frmProdCategory_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
            Me.frmProdCategory_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
            resources.ApplyResources(Me.frmProdCategory_Fill_Panel, "frmProdCategory_Fill_Panel")
            Me.frmProdCategory_Fill_Panel.Name = "frmProdCategory_Fill_Panel"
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
            UltraGridColumn1.Header.VisiblePosition = 0
            UltraGridColumn1.Hidden = True
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 1
            UltraGridColumn2.Width = 175
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2})
            UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
            UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
            Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            resources.ApplyResources(Me.grdResult, "grdResult")
            Me.grdResult.Name = "grdResult"
            '
            'UltraDataSource1
            '
            UltraDataColumn1.DataType = GetType(Integer)
            Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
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
            'frmSelectPositions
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
            Me.Name = "frmSelectPositions"
            Me.frmProdCategory_Fill_Panel.ClientArea.ResumeLayout(False)
            Me.frmProdCategory_Fill_Panel.ResumeLayout(False)
            Me.Panel5.ResumeLayout(False)
            Me.TableLayoutPanel1.ResumeLayout(False)
            Me.Panel2.ResumeLayout(False)
            CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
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