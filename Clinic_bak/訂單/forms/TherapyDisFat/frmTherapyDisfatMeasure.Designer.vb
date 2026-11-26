<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTherapyDisfatMeasure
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTherapyDisfatMeasure))
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey_log")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("part")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("measure_loc")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("left_status")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("right_status")
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtPart = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.frmProdOrderDetail_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnCancel = New Infragistics.Win.Misc.UltraButton()
        Me.btnModify = New Infragistics.Win.Misc.UltraButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtRightStatus = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.txtLeftStatus = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblWeight = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.txtMeasureLoc = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsMeasure = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.Panel1.SuspendLayout()
        CType(Me.txtPart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmProdOrderDetail_Fill_Panel.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.txtRightStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        CType(Me.txtLeftStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        CType(Me.txtMeasureLoc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsMeasure, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtPart)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'txtPart
        '
        resources.ApplyResources(Me.txtPart, "txtPart")
        Me.txtPart.Name = "txtPart"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance32
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'frmProdOrderDetail_Fill_Panel
        '
        '
        'frmProdOrderDetail_Fill_Panel.ClientArea
        '
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel7)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel6)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmProdOrderDetail_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmProdOrderDetail_Fill_Panel, "frmProdOrderDetail_Fill_Panel")
        Me.frmProdOrderDetail_Fill_Panel.Name = "frmProdOrderDetail_Fill_Panel"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.TableLayoutPanel1)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.btnCancel, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnModify, 0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'btnCancel
        '
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        '
        'btnModify
        '
        resources.ApplyResources(Me.btnModify, "btnModify")
        Me.btnModify.Name = "btnModify"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtRightStatus)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'txtRightStatus
        '
        resources.ApplyResources(Me.txtRightStatus, "txtRightStatus")
        Me.txtRightStatus.Name = "txtRightStatus"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance17, "Appearance17")
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        Appearance17.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance17
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.txtLeftStatus)
        Me.Panel7.Controls.Add(Me.lblWeight)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'txtLeftStatus
        '
        resources.ApplyResources(Me.txtLeftStatus, "txtLeftStatus")
        Me.txtLeftStatus.Name = "txtLeftStatus"
        '
        'lblWeight
        '
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        Me.lblWeight.Appearance = Appearance15
        resources.ApplyResources(Me.lblWeight, "lblWeight")
        Me.lblWeight.Name = "lblWeight"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.txtMeasureLoc)
        Me.Panel6.Controls.Add(Me.UltraLabel12)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'txtMeasureLoc
        '
        resources.ApplyResources(Me.txtMeasureLoc, "txtMeasureLoc")
        Me.txtMeasureLoc.Name = "txtMeasureLoc"
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsMeasure
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn2.DataType = GetType(System.Guid)
        Me.dsMeasure.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6})
        Me.dsMeasure.Band.Key = "micro_measures"
        '
        'frmTherapyDisfatMeasure
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmProdOrderDetail_Fill_Panel)
        Me.Name = "frmTherapyDisfatMeasure"
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtPart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmProdOrderDetail_Fill_Panel.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtRightStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        CType(Me.txtLeftStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        CType(Me.txtMeasureLoc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsMeasure, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents frmProdOrderDetail_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents dsMeasure As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents lblWeight As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtLeftStatus As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtPart As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtMeasureLoc As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtRightStatus As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnCancel As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnModify As Infragistics.Win.Misc.UltraButton
End Class
