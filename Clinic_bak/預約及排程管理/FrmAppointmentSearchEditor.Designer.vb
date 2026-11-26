<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAppointmentSearchEditor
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
        Dim ScrollBarLook2 As Infragistics.Win.UltraWinScrollBar.ScrollBarLook = New Infragistics.Win.UltraWinScrollBar.ScrollBarLook()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAppointmentSearchEditor))
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ScrollBarLook1 As Infragistics.Win.UltraWinScrollBar.ScrollBarLook = New Infragistics.Win.UltraWinScrollBar.ScrollBarLook()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance89 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance44 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance46 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance47 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("MainTool")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.FrmAppointmentEditor_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.txtDescription = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraSplitter1 = New Infragistics.Win.Misc.UltraSplitter()
        Me.UltraPanel3 = New Infragistics.Win.Misc.UltraPanel()
        Me.cbxEndTime = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxStartTime = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.btnCustSelect = New Infragistics.Win.Misc.UltraButton()
        Me.lblCustName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraPanel2 = New Infragistics.Win.Misc.UltraPanel()
        Me.cbxDoctors = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.pnlOrder = New Infragistics.Win.Misc.UltraPanel()
        Me.txtFullName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnOrderItem = New Infragistics.Win.Misc.UltraButton()
        Me.txtHeal_Detail_No = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtOrderNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraPanel5 = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtEventDescr = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.pnlNewCustType = New System.Windows.Forms.Panel()
        Me.pnlOnlineEditorName = New System.Windows.Forms.Panel()
        Me.lblOnlineEditorName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel16 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblNewCustType = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel14 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxEventName = New Infragistics.Win.UltraWinEditors.UltraComboEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.SuspendLayout()
        Me.FrmAppointmentEditor_Fill_Panel.SuspendLayout()
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel3.ClientArea.SuspendLayout()
        Me.UltraPanel3.SuspendLayout()
        CType(Me.cbxEndTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbxStartTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        Me.UltraPanel2.SuspendLayout()
        CType(Me.cbxDoctors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlOrder.ClientArea.SuspendLayout()
        Me.pnlOrder.SuspendLayout()
        CType(Me.txtFullName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHeal_Detail_No, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOrderNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraPanel5.ClientArea.SuspendLayout()
        Me.UltraPanel5.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtEventDescr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlNewCustType.SuspendLayout()
        Me.pnlOnlineEditorName.SuspendLayout()
        CType(Me.cbxEventName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FrmAppointmentEditor_Fill_Panel
        '
        '
        'FrmAppointmentEditor_Fill_Panel.ClientArea
        '
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.txtDescription)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraLabel7)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraSplitter1)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel3)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel1)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.pnlOrder)
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.Controls.Add(Me.UltraPanel5)
        Me.FrmAppointmentEditor_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.FrmAppointmentEditor_Fill_Panel, "FrmAppointmentEditor_Fill_Panel")
        Me.FrmAppointmentEditor_Fill_Panel.Name = "FrmAppointmentEditor_Fill_Panel"
        ScrollBarLook2.ViewStyle = Infragistics.Win.UltraWinScrollBar.ScrollBarViewStyle.Office2007
        Me.FrmAppointmentEditor_Fill_Panel.ScrollBarLook = ScrollBarLook2
        '
        'txtDescription
        '
        Me.txtDescription.AcceptsReturn = True
        resources.ApplyResources(Me.txtDescription, "txtDescription")
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance20, "Appearance20")
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        Appearance20.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance20
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'UltraSplitter1
        '
        Me.UltraSplitter1.BackColor = System.Drawing.SystemColors.Control
        resources.ApplyResources(Me.UltraSplitter1, "UltraSplitter1")
        Me.UltraSplitter1.Name = "UltraSplitter1"
        Me.UltraSplitter1.RestoreExtent = 27
        '
        'UltraPanel3
        '
        '
        'UltraPanel3.ClientArea
        '
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxEndTime)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel5)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.cbxStartTime)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel4)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.dtpDate)
        Me.UltraPanel3.ClientArea.Controls.Add(Me.UltraLabel3)
        resources.ApplyResources(Me.UltraPanel3, "UltraPanel3")
        Me.UltraPanel3.Name = "UltraPanel3"
        ScrollBarLook1.ViewStyle = Infragistics.Win.UltraWinScrollBar.ScrollBarViewStyle.Office2007
        Me.UltraPanel3.ScrollBarLook = ScrollBarLook1
        '
        'cbxEndTime
        '
        resources.ApplyResources(Me.cbxEndTime, "cbxEndTime")
        Me.cbxEndTime.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxEndTime.Name = "cbxEndTime"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'cbxStartTime
        '
        resources.ApplyResources(Me.cbxStartTime, "cbxStartTime")
        Me.cbxStartTime.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxStartTime.Name = "cbxStartTime"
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
        'dtpDate
        '
        resources.ApplyResources(Me.dtpDate, "dtpDate")
        Me.dtpDate.DateTime = New Date(2010, 11, 6, 0, 0, 0, 0)
        Me.dtpDate.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.dtpDate.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpDate.FormatString = ""
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Value = New Date(2010, 11, 6, 0, 0, 0, 0)
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'UltraPanel1
        '
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.btnCustSelect)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.lblCustName)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraPanel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.cbxDoctors)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'btnCustSelect
        '
        Appearance89.Image = CType(resources.GetObject("Appearance89.Image"), Object)
        resources.ApplyResources(Appearance89.FontData, "Appearance89.FontData")
        resources.ApplyResources(Appearance89, "Appearance89")
        Appearance89.ForceApplyResources = "FontData|"
        Me.btnCustSelect.Appearance = Appearance89
        resources.ApplyResources(Me.btnCustSelect, "btnCustSelect")
        Me.btnCustSelect.Name = "btnCustSelect"
        '
        'lblCustName
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.lblCustName.Appearance = Appearance5
        resources.ApplyResources(Me.lblCustName, "lblCustName")
        Me.lblCustName.Name = "lblCustName"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'UltraPanel2
        '
        resources.ApplyResources(Me.UltraPanel2, "UltraPanel2")
        Me.UltraPanel2.Name = "UltraPanel2"
        '
        'cbxDoctors
        '
        resources.ApplyResources(Me.cbxDoctors, "cbxDoctors")
        Me.cbxDoctors.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.cbxDoctors.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxDoctors.Name = "cbxDoctors"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'pnlOrder
        '
        '
        'pnlOrder.ClientArea
        '
        Me.pnlOrder.ClientArea.Controls.Add(Me.txtFullName)
        Me.pnlOrder.ClientArea.Controls.Add(Me.UltraLabel8)
        Me.pnlOrder.ClientArea.Controls.Add(Me.btnOrderItem)
        Me.pnlOrder.ClientArea.Controls.Add(Me.txtHeal_Detail_No)
        Me.pnlOrder.ClientArea.Controls.Add(Me.UltraLabel9)
        Me.pnlOrder.ClientArea.Controls.Add(Me.txtOrderNo)
        Me.pnlOrder.ClientArea.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.pnlOrder, "pnlOrder")
        Me.pnlOrder.Name = "pnlOrder"
        '
        'txtFullName
        '
        resources.ApplyResources(Me.txtFullName, "txtFullName")
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.ReadOnly = True
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance8
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'btnOrderItem
        '
        resources.ApplyResources(Me.btnOrderItem, "btnOrderItem")
        Me.btnOrderItem.Name = "btnOrderItem"
        '
        'txtHeal_Detail_No
        '
        resources.ApplyResources(Me.txtHeal_Detail_No, "txtHeal_Detail_No")
        Me.txtHeal_Detail_No.Name = "txtHeal_Detail_No"
        Me.txtHeal_Detail_No.ReadOnly = True
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance9
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'txtOrderNo
        '
        resources.ApplyResources(Me.txtOrderNo, "txtOrderNo")
        Me.txtOrderNo.Name = "txtOrderNo"
        Me.txtOrderNo.ReadOnly = True
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance10
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'UltraPanel5
        '
        '
        'UltraPanel5.ClientArea
        '
        Me.UltraPanel5.ClientArea.Controls.Add(Me.Panel1)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.pnlNewCustType)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.cbxEventName)
        Me.UltraPanel5.ClientArea.Controls.Add(Me.UltraLabel12)
        resources.ApplyResources(Me.UltraPanel5, "UltraPanel5")
        Me.UltraPanel5.Name = "UltraPanel5"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtEventDescr)
        Me.Panel1.Controls.Add(Me.UltraLabel10)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance39, "Appearance39")
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        Appearance39.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance39
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'txtEventDescr
        '
        resources.ApplyResources(Me.txtEventDescr, "txtEventDescr")
        Me.txtEventDescr.Name = "txtEventDescr"
        '
        'pnlNewCustType
        '
        Me.pnlNewCustType.Controls.Add(Me.pnlOnlineEditorName)
        Me.pnlNewCustType.Controls.Add(Me.lblNewCustType)
        Me.pnlNewCustType.Controls.Add(Me.UltraLabel14)
        resources.ApplyResources(Me.pnlNewCustType, "pnlNewCustType")
        Me.pnlNewCustType.Name = "pnlNewCustType"
        '
        'pnlOnlineEditorName
        '
        Me.pnlOnlineEditorName.Controls.Add(Me.lblOnlineEditorName)
        Me.pnlOnlineEditorName.Controls.Add(Me.UltraLabel16)
        resources.ApplyResources(Me.pnlOnlineEditorName, "pnlOnlineEditorName")
        Me.pnlOnlineEditorName.Name = "pnlOnlineEditorName"
        '
        'lblOnlineEditorName
        '
        resources.ApplyResources(Appearance40.FontData, "Appearance40.FontData")
        resources.ApplyResources(Appearance40, "Appearance40")
        Appearance40.ForceApplyResources = "FontData|"
        Me.lblOnlineEditorName.Appearance = Appearance40
        resources.ApplyResources(Me.lblOnlineEditorName, "lblOnlineEditorName")
        Me.lblOnlineEditorName.Name = "lblOnlineEditorName"
        '
        'UltraLabel16
        '
        resources.ApplyResources(Appearance44, "Appearance44")
        resources.ApplyResources(Appearance44.FontData, "Appearance44.FontData")
        Appearance44.ForceApplyResources = "FontData|"
        Me.UltraLabel16.Appearance = Appearance44
        resources.ApplyResources(Me.UltraLabel16, "UltraLabel16")
        Me.UltraLabel16.Name = "UltraLabel16"
        '
        'lblNewCustType
        '
        resources.ApplyResources(Appearance46.FontData, "Appearance46.FontData")
        resources.ApplyResources(Appearance46, "Appearance46")
        Appearance46.ForceApplyResources = "FontData|"
        Me.lblNewCustType.Appearance = Appearance46
        resources.ApplyResources(Me.lblNewCustType, "lblNewCustType")
        Me.lblNewCustType.Name = "lblNewCustType"
        '
        'UltraLabel14
        '
        resources.ApplyResources(Appearance47, "Appearance47")
        resources.ApplyResources(Appearance47.FontData, "Appearance47.FontData")
        Appearance47.ForceApplyResources = "FontData|"
        Me.UltraLabel14.Appearance = Appearance47
        resources.ApplyResources(Me.UltraLabel14, "UltraLabel14")
        Me.UltraLabel14.Name = "UltraLabel14"
        '
        'cbxEventName
        '
        resources.ApplyResources(Me.cbxEventName, "cbxEventName")
        Me.cbxEventName.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.cbxEventName.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbxEventName.Name = "cbxEventName"
        Me.cbxEventName.ReadOnly = True
        Me.cbxEventName.TabStop = False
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
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Left
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left, "_FrmAppointmentEditor_Toolbars_Dock_Area_Left")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Left"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.MenuAnimationStyle = Infragistics.Win.UltraWinToolbars.MenuAnimationStyle.Random
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        Me.UltraToolbarsManager1.Style = Infragistics.Win.UltraWinToolbars.ToolbarStyle.Office2007
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2, ButtonTool3})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance11
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.Image = CType(resources.GetObject("Appearance12.Image"), Object)
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance12
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance13
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance14
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.Image = CType(resources.GetObject("Appearance15.Image"), Object)
        resources.ApplyResources(Appearance15, "Appearance15")
        Appearance15.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.Appearance = Appearance15
        resources.ApplyResources(Appearance16.FontData, "Appearance16.FontData")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = "FontData|"
        ButtonTool5.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance16
        resources.ApplyResources(ButtonTool5.SharedPropsInternal, "ButtonTool5.SharedPropsInternal")
        ButtonTool5.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool5.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(Appearance17.FontData, "Appearance17.FontData")
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesLarge.AppearanceOnToolbar = Appearance17
        resources.ApplyResources(Appearance18.FontData, "Appearance18.FontData")
        Appearance18.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance18
        resources.ApplyResources(Appearance19.FontData, "Appearance19.FontData")
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.AppearanceOnToolbar = Appearance19
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool4, ButtonTool5, ButtonTool6})
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Right
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right, "_FrmAppointmentEditor_Toolbars_Dock_Area_Right")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Right"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Top
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top, "_FrmAppointmentEditor_Toolbars_Dock_Area_Top")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Top"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom
        '
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom, "_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom")
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.Name = "_FrmAppointmentEditor_Toolbars_Dock_Area_Bottom"
        Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'FrmAppointmentSearchEditor
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.FrmAppointmentEditor_Fill_Panel)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._FrmAppointmentEditor_Toolbars_Dock_Area_Top)
        Me.KeyPreview = True
        Me.Name = "FrmAppointmentSearchEditor"
        Me.ShowIcon = False
        Me.FrmAppointmentEditor_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.FrmAppointmentEditor_Fill_Panel.ResumeLayout(False)
        CType(Me.txtDescription, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel3.ClientArea.ResumeLayout(False)
        Me.UltraPanel3.ClientArea.PerformLayout()
        Me.UltraPanel3.ResumeLayout(False)
        CType(Me.cbxEndTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbxStartTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ResumeLayout(False)
        Me.UltraPanel2.ResumeLayout(False)
        CType(Me.cbxDoctors, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlOrder.ClientArea.ResumeLayout(False)
        Me.pnlOrder.ClientArea.PerformLayout()
        Me.pnlOrder.ResumeLayout(False)
        CType(Me.txtFullName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHeal_Detail_No, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOrderNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraPanel5.ClientArea.ResumeLayout(False)
        Me.UltraPanel5.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtEventDescr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlNewCustType.ResumeLayout(False)
        Me.pnlOnlineEditorName.ResumeLayout(False)
        CType(Me.cbxEventName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents FrmAppointmentEditor_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _FrmAppointmentEditor_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents cbxDoctors As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel2 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCustName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraPanel3 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    'Friend WithEvents cbxStartTime As Clinic.TimeComboBox
    '    Friend WithEvents cbxEndTime As Clinic.TimeComboBox
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlOrder As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtOrderNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraSplitter1 As Infragistics.Win.Misc.UltraSplitter
    Friend WithEvents txtDescription As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxEndTime As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents cbxStartTime As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtHeal_Detail_No As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtFullName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraPanel5 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents cbxEventName As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnOrderItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtEventDescr As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnCustSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlNewCustType As Panel
    Friend WithEvents pnlOnlineEditorName As Panel
    Friend WithEvents lblOnlineEditorName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel16 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblNewCustType As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel14 As Infragistics.Win.Misc.UltraLabel
End Class
