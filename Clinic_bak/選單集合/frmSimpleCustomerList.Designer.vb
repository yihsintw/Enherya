Namespace Selectors
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmSimpleCustomerList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSimpleCustomerList))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_id")
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_c")
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_w")
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("phone_h")
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("birthday")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("email")
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_id")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_c")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_w")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("phone_h")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("birthday")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("email")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.btnConfirm = New Infragistics.Win.Misc.UltraButton()
        Me.grdEmpList = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsEmpList = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.btnClose = New Infragistics.Win.Misc.UltraButton()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtDay = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtMon = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtPhone = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtCustId = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        CType(Me.grdEmpList,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dsEmpList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel2.SuspendLayout
        CType(Me.txtDay,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtMon,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtPhone,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtCustName,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtCustId,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'btnConfirm
        '
        Appearance1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer))
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.btnConfirm.Appearance = Appearance1
        Me.btnConfirm.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button
        resources.ApplyResources(Me.btnConfirm, "btnConfirm")
        Me.btnConfirm.Name = "btnConfirm"
        Me.btnConfirm.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'grdEmpList
        '
        Me.grdEmpList.DataSource = Me.dsEmpList
        Appearance19.BackColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        Me.grdEmpList.DisplayLayout.Appearance = Appearance19
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance24
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance25
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 0
        UltraGridColumn8.Width = 83
        UltraGridColumn8.ForceApplyResources = "Header"
        UltraGridColumn9.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance26
        resources.ApplyResources(Appearance27, "Appearance27")
        Appearance27.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance27
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 1
        UltraGridColumn9.Width = 119
        UltraGridColumn9.ForceApplyResources = "Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance28, "Appearance28")
        Appearance28.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance28
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance29
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 2
        UltraGridColumn10.Width = 124
        UltraGridColumn10.ForceApplyResources = "Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance30
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance31
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 3
        UltraGridColumn11.Width = 113
        UltraGridColumn11.ForceApplyResources = "Header"
        UltraGridColumn12.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = ""
        UltraGridColumn12.CellAppearance = Appearance32
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = ""
        UltraGridColumn12.Header.Appearance = Appearance33
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 4
        UltraGridColumn12.Hidden = true
        UltraGridColumn12.Width = 133
        UltraGridColumn12.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn13.Header, "UltraGridColumn13.Header")
        UltraGridColumn13.Header.VisiblePosition = 5
        UltraGridColumn13.Width = 167
        UltraGridColumn13.ForceApplyResources = "Header"
        resources.ApplyResources(UltraGridColumn14.Header, "UltraGridColumn14.Header")
        UltraGridColumn14.Header.VisiblePosition = 6
        UltraGridColumn14.Width = 224
        UltraGridColumn14.ForceApplyResources = "Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14})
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
        Me.dsEmpList.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7})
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
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnConfirm)
        Me.Panel2.Controls.Add(Me.UltraLabel7)
        Me.Panel2.Controls.Add(Me.txtDay)
        Me.Panel2.Controls.Add(Me.UltraLabel6)
        Me.Panel2.Controls.Add(Me.txtMon)
        Me.Panel2.Controls.Add(Me.UltraLabel5)
        Me.Panel2.Controls.Add(Me.txtPhone)
        Me.Panel2.Controls.Add(Me.UltraLabel4)
        Me.Panel2.Controls.Add(Me.txtCustName)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Controls.Add(Me.txtCustId)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'txtDay
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.txtDay.Appearance = Appearance5
        resources.ApplyResources(Me.txtDay, "txtDay")
        Me.txtDay.Name = "txtDay"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance17
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'txtMon
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.txtMon.Appearance = Appearance4
        resources.ApplyResources(Me.txtMon, "txtMon")
        Me.txtMon.Name = "txtMon"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance18, "Appearance18")
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance18
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'txtPhone
        '
        resources.ApplyResources(Me.txtPhone, "txtPhone")
        Me.txtPhone.Name = "txtPhone"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance3
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'txtCustName
        '
        resources.ApplyResources(Me.txtCustName, "txtCustName")
        Me.txtCustName.Name = "txtCustName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance16, "Appearance16")
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        Appearance16.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance16
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'txtCustId
        '
        resources.ApplyResources(Me.txtCustId, "txtCustId")
        Me.txtCustId.Name = "txtCustId"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance15
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'frmSimpleCustomerList
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.Controls.Add(Me.grdEmpList)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.Panel2)
        Me.KeyPreview = true
        Me.Name = "frmSimpleCustomerList"
        CType(Me.grdEmpList,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dsEmpList,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel2.ResumeLayout(false)
        CType(Me.txtDay,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtMon,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtPhone,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtCustName,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtCustId,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
        Friend WithEvents grdEmpList As Infragistics.Win.UltraWinGrid.UltraGrid
        Friend WithEvents dsEmpList As Infragistics.Win.UltraWinDataSource.UltraDataSource
        Friend WithEvents btnClose As Infragistics.Win.Misc.UltraButton
        Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
        Friend WithEvents btnConfirm As Infragistics.Win.Misc.UltraButton
        Friend WithEvents Panel2 As Panel
        Friend WithEvents txtCustName As Infragistics.Win.UltraWinEditors.UltraTextEditor
        Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents txtCustId As Infragistics.Win.UltraWinEditors.UltraTextEditor
        Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents txtPhone As Infragistics.Win.UltraWinEditors.UltraTextEditor
        Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents txtDay As Infragistics.Win.UltraWinEditors.UltraTextEditor
        Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
        Friend WithEvents txtMon As Infragistics.Win.UltraWinEditors.UltraTextEditor
    End Class
End Namespace