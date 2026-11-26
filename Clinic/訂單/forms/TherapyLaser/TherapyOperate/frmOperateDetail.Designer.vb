<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOperateDetail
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOperateDetail))
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orderP_num")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("balance")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("img_id")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_claimed")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("orderP_num")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_type")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("amount")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_id")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_date")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sys_payment_type")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("payment_descr")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("create_name")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("invoice_type")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("invoice_no")
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuUpdate")
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtHealDetailNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpOperateDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtEndMinute = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtEndHour = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtStartMinute = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtStartHour = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtOperateDescription = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.cbxDoctor = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.frmProdOrderDetail_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.lvAssistants = New System.Windows.Forms.ListView()
        Me.cbxNurse = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.txtDetailName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtItemName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtMasterName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me.dsBodyItems = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bsPayment = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.Panel1.SuspendLayout()
        CType(Me.txtHealDetailNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpOperateDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.txtEndMinute, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEndHour, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStartMinute, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStartHour, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.txtOperateDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmProdOrderDetail_Fill_Panel.SuspendLayout()
        Me.Panel7.SuspendLayout()
        CType(Me.cbxNurse, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        Me.Panel6.SuspendLayout()
        CType(Me.txtDetailName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtItemName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMasterName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsBodyItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bsPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtHealDetailNo)
        Me.Panel1.Controls.Add(Me.UltraLabel13)
        Me.Panel1.Controls.Add(Me.dtpOperateDate)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'txtHealDetailNo
        '
        resources.ApplyResources(Me.txtHealDetailNo, "txtHealDetailNo")
        Me.txtHealDetailNo.Name = "txtHealDetailNo"
        Me.txtHealDetailNo.ReadOnly = True
        '
        'UltraLabel13
        '
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance11
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'dtpOperateDate
        '
        resources.ApplyResources(Me.dtpOperateDate, "dtpOperateDate")
        Me.dtpOperateDate.Name = "dtpOperateDate"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance19, "Appearance19")
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        Appearance19.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance19
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtEndMinute)
        Me.Panel2.Controls.Add(Me.UltraLabel10)
        Me.Panel2.Controls.Add(Me.txtEndHour)
        Me.Panel2.Controls.Add(Me.UltraLabel7)
        Me.Panel2.Controls.Add(Me.txtStartMinute)
        Me.Panel2.Controls.Add(Me.UltraLabel5)
        Me.Panel2.Controls.Add(Me.txtStartHour)
        Me.Panel2.Controls.Add(Me.UltraLabel4)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'txtEndMinute
        '
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        Me.txtEndMinute.Appearance = Appearance20
        resources.ApplyResources(Me.txtEndMinute, "txtEndMinute")
        Me.txtEndMinute.Name = "txtEndMinute"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance21, "Appearance21")
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        Appearance21.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance21
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'txtEndHour
        '
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        Me.txtEndHour.Appearance = Appearance22
        resources.ApplyResources(Me.txtEndHour, "txtEndHour")
        Me.txtEndHour.Name = "txtEndHour"
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance23, "Appearance23")
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        Appearance23.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance23
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'txtStartMinute
        '
        resources.ApplyResources(Appearance24, "Appearance24")
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        Appearance24.ForceApplyResources = "FontData|"
        Me.txtStartMinute.Appearance = Appearance24
        resources.ApplyResources(Me.txtStartMinute, "txtStartMinute")
        Me.txtStartMinute.Name = "txtStartMinute"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance25, "Appearance25")
        resources.ApplyResources(Appearance25.FontData, "Appearance25.FontData")
        Appearance25.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance25
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'txtStartHour
        '
        resources.ApplyResources(Appearance26, "Appearance26")
        resources.ApplyResources(Appearance26.FontData, "Appearance26.FontData")
        Appearance26.ForceApplyResources = "FontData|"
        Me.txtStartHour.Appearance = Appearance26
        resources.ApplyResources(Me.txtStartHour, "txtStartHour")
        Me.txtStartHour.Name = "txtStartHour"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance27, "Appearance27")
        resources.ApplyResources(Appearance27.FontData, "Appearance27.FontData")
        Appearance27.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance27
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance28, "Appearance28")
        resources.ApplyResources(Appearance28.FontData, "Appearance28.FontData")
        Appearance28.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance28
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.txtOperateDescription)
        Me.Panel3.Controls.Add(Me.UltraLabel2)
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Name = "Panel3"
        '
        'txtOperateDescription
        '
        resources.ApplyResources(Me.txtOperateDescription, "txtOperateDescription")
        Me.txtOperateDescription.Name = "txtOperateDescription"
        Me.txtOperateDescription.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance29, "Appearance29")
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        Appearance29.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance29
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.cbxDoctor)
        Me.Panel4.Controls.Add(Me.Panel5)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'cbxDoctor
        '
        resources.ApplyResources(Me.cbxDoctor, "cbxDoctor")
        Me.cbxDoctor.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctor.Name = "cbxDoctor"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance30, "Appearance30")
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance30
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance31, "Appearance31")
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        Appearance31.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance31
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'frmProdOrderDetail_Fill_Panel
        '
        '
        'frmProdOrderDetail_Fill_Panel.ClientArea
        '
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel7)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel3)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel6)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmProdOrderDetail_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmProdOrderDetail_Fill_Panel, "frmProdOrderDetail_Fill_Panel")
        Me.frmProdOrderDetail_Fill_Panel.Name = "frmProdOrderDetail_Fill_Panel"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.lvAssistants)
        Me.Panel7.Controls.Add(Me.cbxNurse)
        Me.Panel7.Controls.Add(Me.Panel8)
        Me.Panel7.Controls.Add(Me.Panel4)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'lvAssistants
        '
        resources.ApplyResources(Me.lvAssistants, "lvAssistants")
        Me.lvAssistants.Name = "lvAssistants"
        Me.lvAssistants.UseCompatibleStateImageBehavior = False
        Me.lvAssistants.View = System.Windows.Forms.View.SmallIcon
        '
        'cbxNurse
        '
        resources.ApplyResources(Me.cbxNurse, "cbxNurse")
        Me.cbxNurse.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxNurse.Name = "cbxNurse"
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.UltraLabel8)
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Name = "Panel8"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.txtDetailName)
        Me.Panel6.Controls.Add(Me.UltraLabel9)
        Me.Panel6.Controls.Add(Me.txtItemName)
        Me.Panel6.Controls.Add(Me.UltraLabel11)
        Me.Panel6.Controls.Add(Me.txtMasterName)
        Me.Panel6.Controls.Add(Me.UltraLabel12)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'txtDetailName
        '
        resources.ApplyResources(Me.txtDetailName, "txtDetailName")
        Me.txtDetailName.Name = "txtDetailName"
        Me.txtDetailName.ReadOnly = True
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance12
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'txtItemName
        '
        resources.ApplyResources(Me.txtItemName, "txtItemName")
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.ReadOnly = True
        '
        'UltraLabel11
        '
        resources.ApplyResources(Appearance32, "Appearance32")
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        Appearance32.ForceApplyResources = "FontData|"
        Me.UltraLabel11.Appearance = Appearance32
        resources.ApplyResources(Me.UltraLabel11, "UltraLabel11")
        Me.UltraLabel11.Name = "UltraLabel11"
        '
        'txtMasterName
        '
        resources.ApplyResources(Me.txtMasterName, "txtMasterName")
        Me.txtMasterName.Name = "txtMasterName"
        Me.txtMasterName.ReadOnly = True
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance33, "Appearance33")
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        Appearance33.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance33
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        'dsBodyItems
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn7.DataType = GetType(Integer)
        UltraDataColumn8.DataType = GetType(Double)
        UltraDataColumn9.DataType = GetType(Double)
        UltraDataColumn11.DataType = GetType(Boolean)
        Me.dsBodyItems.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11})
        Me.dsBodyItems.Band.Key = "ord020_items"
        '
        'bsPayment
        '
        UltraDataColumn12.DataType = GetType(System.Guid)
        UltraDataColumn15.DataType = GetType(Integer)
        UltraDataColumn17.DataType = GetType(Date)
        Me.bsPayment.Band.Columns.AddRange(New Object() {UltraDataColumn12, UltraDataColumn13, UltraDataColumn14, UltraDataColumn15, UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22})
        '
        '_frmProdOrderDetail_Toolbars_Dock_Area_Left
        '
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmProdOrderDetail_Toolbars_Dock_Area_Left, "_frmProdOrderDetail_Toolbars_Dock_Area_Left")
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Left.Name = "_frmProdOrderDetail_Toolbars_Dock_Area_Left"
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        resources.ApplyResources(Appearance34, "Appearance34")
        Appearance34.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance34
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool1})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance35.Image = CType(resources.GetObject("Appearance35.Image"), Object)
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        resources.ApplyResources(Appearance35, "Appearance35")
        Appearance35.ForceApplyResources = "FontData|"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance35
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        Appearance36.Image = CType(resources.GetObject("Appearance36.Image"), Object)
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        resources.ApplyResources(Appearance36, "Appearance36")
        Appearance36.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance36
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4})
        '
        '_frmProdOrderDetail_Toolbars_Dock_Area_Right
        '
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmProdOrderDetail_Toolbars_Dock_Area_Right, "_frmProdOrderDetail_Toolbars_Dock_Area_Right")
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Right.Name = "_frmProdOrderDetail_Toolbars_Dock_Area_Right"
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmProdOrderDetail_Toolbars_Dock_Area_Top
        '
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmProdOrderDetail_Toolbars_Dock_Area_Top, "_frmProdOrderDetail_Toolbars_Dock_Area_Top")
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Top.Name = "_frmProdOrderDetail_Toolbars_Dock_Area_Top"
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmProdOrderDetail_Toolbars_Dock_Area_Bottom
        '
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom, "_frmProdOrderDetail_Toolbars_Dock_Area_Bottom")
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom.Name = "_frmProdOrderDetail_Toolbars_Dock_Area_Bottom"
        Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmOperateDetail
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmProdOrderDetail_Fill_Panel)
        Me.Controls.Add(Me._frmProdOrderDetail_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmProdOrderDetail_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmProdOrderDetail_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmProdOrderDetail_Toolbars_Dock_Area_Top)
        Me.Name = "frmOperateDetail"
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtHealDetailNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpOperateDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.txtEndMinute, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEndHour, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStartMinute, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStartHour, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.txtOperateDescription, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.cbxDoctor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.frmProdOrderDetail_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmProdOrderDetail_Fill_Panel.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        CType(Me.cbxNurse, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel8.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        CType(Me.txtDetailName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtItemName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMasterName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsBodyItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bsPayment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmProdOrderDetail_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmProdOrderDetail_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmProdOrderDetail_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmProdOrderDetail_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmProdOrderDetail_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents dsBodyItems As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents bsPayment As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents dtpOperateDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents txtOperateDescription As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents cbxDoctor As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtStartHour As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtEndMinute As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtEndHour As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtStartMinute As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents cbxNurse As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents lvAssistants As System.Windows.Forms.ListView
    Friend WithEvents txtMasterName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtDetailName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtItemName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtHealDetailNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
End Class
