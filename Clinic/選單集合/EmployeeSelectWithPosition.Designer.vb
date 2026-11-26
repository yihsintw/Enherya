Namespace Selectors
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class EmployeeSelectWithPosition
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
            Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmployeeSelectWithPosition))
            Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
            Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_id")
            Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
            Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position_id")
            Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("position")
            Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("email")
            Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("account_disabled")
            Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
            Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_id")
            Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
            Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position_id")
            Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("position")
            Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("email")
            Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("account_disabled")
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.chkActiveAccounts = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
            Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
            Me.btnClearValue = New Infragistics.Win.Misc.UltraButton()
            Me.cboPositionList = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
            Me.btnConfirm = New Infragistics.Win.Misc.UltraButton()
            Me.lblPositionList = New Infragistics.Win.Misc.UltraLabel()
            Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
            Me.grdEmpList = New Infragistics.Win.UltraWinGrid.UltraGrid()
            Me.dsEmpList = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
            Me.btnClose = New Infragistics.Win.Misc.UltraButton()
            Me.bwLoad = New System.ComponentModel.BackgroundWorker()
            Me.Panel1.SuspendLayout()
            CType(Me.chkActiveAccounts, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.cboPositionList, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdEmpList, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dsEmpList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.chkActiveAccounts)
            Me.Panel1.Controls.Add(Me.UltraLabel2)
            Me.Panel1.Controls.Add(Me.btnClearValue)
            Me.Panel1.Controls.Add(Me.cboPositionList)
            Me.Panel1.Controls.Add(Me.btnConfirm)
            Me.Panel1.Controls.Add(Me.lblPositionList)
            Me.Panel1.Controls.Add(Me.UltraLabel1)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
            '
            'chkActiveAccounts
            '
            resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
            resources.ApplyResources(Appearance16, "Appearance16")
            Appearance16.ForceApplyResources = "FontData|"
            Me.chkActiveAccounts.Appearance = Appearance16
            Me.chkActiveAccounts.Checked = True
            Me.chkActiveAccounts.CheckState = System.Windows.Forms.CheckState.Checked
            resources.ApplyResources(Me.chkActiveAccounts, "chkActiveAccounts")
            Me.chkActiveAccounts.Name = "chkActiveAccounts"
            '
            'UltraLabel2
            '
            resources.ApplyResources(Appearance2, "Appearance2")
            resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
            Appearance2.ForceApplyResources = "FontData|"
            Me.UltraLabel2.Appearance = Appearance2
            resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
            Me.UltraLabel2.Name = "UltraLabel2"
            '
            'btnClearValue
            '
            Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
            resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
            resources.ApplyResources(Appearance13, "Appearance13")
            Appearance13.ForceApplyResources = "FontData|"
            Me.btnClearValue.Appearance = Appearance13
            Me.btnClearValue.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button
            resources.ApplyResources(Me.btnClearValue, "btnClearValue")
            Me.btnClearValue.Name = "btnClearValue"
            Me.btnClearValue.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
            '
            'cboPositionList
            '
            resources.ApplyResources(Me.cboPositionList, "cboPositionList")
            Me.cboPositionList.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
            Me.cboPositionList.Name = "cboPositionList"
            '
            'btnConfirm
            '
            Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
            resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
            resources.ApplyResources(Appearance3, "Appearance3")
            Appearance3.ForceApplyResources = "FontData|"
            Me.btnConfirm.Appearance = Appearance3
            Me.btnConfirm.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button
            resources.ApplyResources(Me.btnConfirm, "btnConfirm")
            Me.btnConfirm.Name = "btnConfirm"
            Me.btnConfirm.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
            '
            'lblPositionList
            '
            resources.ApplyResources(Appearance1, "Appearance1")
            resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
            Appearance1.ForceApplyResources = "FontData|"
            Me.lblPositionList.Appearance = Appearance1
            resources.ApplyResources(Me.lblPositionList, "lblPositionList")
            Me.lblPositionList.Name = "lblPositionList"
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
            'grdEmpList
            '
            Me.grdEmpList.DataSource = Me.dsEmpList
            Appearance19.BackColor = System.Drawing.Color.White
            resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
            resources.ApplyResources(Appearance19, "Appearance19")
            Appearance19.ForceApplyResources = "FontData|"
            Me.grdEmpList.DisplayLayout.Appearance = Appearance19
            UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance4, "Appearance4")
            Appearance4.ForceApplyResources = ""
            UltraGridColumn1.CellAppearance = Appearance4
            resources.ApplyResources(Appearance5, "Appearance5")
            Appearance5.ForceApplyResources = ""
            UltraGridColumn1.Header.Appearance = Appearance5
            resources.ApplyResources(UltraGridColumn1.Header, "UltraGridColumn1.Header")
            UltraGridColumn1.Header.VisiblePosition = 2
            UltraGridColumn1.Width = 78
            UltraGridColumn1.ForceApplyResources = "Header"
            UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance6, "Appearance6")
            Appearance6.ForceApplyResources = ""
            UltraGridColumn2.CellAppearance = Appearance6
            resources.ApplyResources(Appearance7, "Appearance7")
            Appearance7.ForceApplyResources = ""
            UltraGridColumn2.Header.Appearance = Appearance7
            resources.ApplyResources(UltraGridColumn2.Header, "UltraGridColumn2.Header")
            UltraGridColumn2.Header.VisiblePosition = 0
            UltraGridColumn2.Width = 105
            UltraGridColumn2.ForceApplyResources = "Header"
            UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance8, "Appearance8")
            Appearance8.ForceApplyResources = ""
            UltraGridColumn3.CellAppearance = Appearance8
            resources.ApplyResources(Appearance9, "Appearance9")
            Appearance9.ForceApplyResources = ""
            UltraGridColumn3.Header.Appearance = Appearance9
            UltraGridColumn3.Header.VisiblePosition = 1
            UltraGridColumn3.Hidden = True
            UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance10, "Appearance10")
            Appearance10.ForceApplyResources = ""
            UltraGridColumn4.CellAppearance = Appearance10
            resources.ApplyResources(Appearance11, "Appearance11")
            Appearance11.ForceApplyResources = ""
            UltraGridColumn4.Header.Appearance = Appearance11
            resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
            UltraGridColumn4.Header.VisiblePosition = 3
            UltraGridColumn4.Width = 153
            UltraGridColumn4.ForceApplyResources = "Header"
            UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance12, "Appearance12")
            Appearance12.ForceApplyResources = ""
            UltraGridColumn5.CellAppearance = Appearance12
            resources.ApplyResources(Appearance14, "Appearance14")
            Appearance14.ForceApplyResources = ""
            UltraGridColumn5.Header.Appearance = Appearance14
            resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
            UltraGridColumn5.Header.VisiblePosition = 4
            UltraGridColumn5.Width = 203
            UltraGridColumn5.ForceApplyResources = "Header"
            UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            resources.ApplyResources(Appearance15, "Appearance15")
            Appearance15.ForceApplyResources = ""
            UltraGridColumn6.Header.Appearance = Appearance15
            resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
            UltraGridColumn6.Header.VisiblePosition = 5
            UltraGridColumn6.Width = 76
            UltraGridColumn6.ForceApplyResources = "Header"
            UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6})
            UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
            Me.grdEmpList.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
            Me.grdEmpList.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.None
            Appearance20.BackColor = System.Drawing.Color.Transparent
            resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
            resources.ApplyResources(Appearance20, "Appearance20")
            Appearance20.ForceApplyResources = "FontData|"
            Me.grdEmpList.DisplayLayout.Override.CardAreaAppearance = Appearance20
            Me.grdEmpList.DisplayLayout.Override.CellPadding = 3
            resources.ApplyResources(Appearance21, "Appearance21")
            resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
            Appearance21.ForceApplyResources = "FontData|"
            Me.grdEmpList.DisplayLayout.Override.HeaderAppearance = Appearance21
            Appearance22.BorderColor = System.Drawing.Color.LightGray
            resources.ApplyResources(Appearance22, "Appearance22")
            resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
            Appearance22.ForceApplyResources = "FontData|"
            Me.grdEmpList.DisplayLayout.Override.RowAppearance = Appearance22
            Me.grdEmpList.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
            Appearance23.BackColor = System.Drawing.Color.LightSteelBlue
            Appearance23.BorderColor = System.Drawing.Color.Black
            Appearance23.ForeColor = System.Drawing.Color.Black
            resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
            resources.ApplyResources(Appearance23, "Appearance23")
            Appearance23.ForceApplyResources = "FontData|"
            Me.grdEmpList.DisplayLayout.Override.SelectedRowAppearance = Appearance23
            Me.grdEmpList.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.None
            resources.ApplyResources(Me.grdEmpList, "grdEmpList")
            Me.grdEmpList.Name = "grdEmpList"
            '
            'dsEmpList
            '
            UltraDataColumn3.DataType = GetType(Integer)
            UltraDataColumn6.DataType = GetType(Boolean)
            Me.dsEmpList.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
            '
            'btnClose
            '
            Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
            resources.ApplyResources(Me.btnClose, "btnClose")
            Me.btnClose.Name = "btnClose"
            '
            'bwLoad
            '
            '
            'EmployeeSelectWithPosition
            '
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.CancelButton = Me.btnClose
            Me.Controls.Add(Me.grdEmpList)
            Me.Controls.Add(Me.Panel1)
            Me.Controls.Add(Me.btnClose)
            Me.Name = "EmployeeSelectWithPosition"
            Me.Panel1.ResumeLayout(False)
            CType(Me.chkActiveAccounts, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.cboPositionList, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdEmpList, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dsEmpList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents lblPositionList As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents grdEmpList As Infragistics.Win.UltraWinGrid.UltraGrid
        Friend WithEvents dsEmpList As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents btnClose As Infragistics.Win.Misc.UltraButton
        Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
        Friend WithEvents btnConfirm As Infragistics.Win.Misc.UltraButton
        Friend WithEvents cboPositionList As Infragistics.Win.UltraWinEditors.UltraComboEditor
        Friend WithEvents btnClearValue As Infragistics.Win.Misc.UltraButton
        Friend WithEvents chkActiveAccounts As Infragistics.Win.UltraWinEditors.UltraCheckEditor
        Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    End Class
End Namespace