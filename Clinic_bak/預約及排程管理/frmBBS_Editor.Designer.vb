<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBBS_Editor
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBBS_Editor))
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSave")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuDelete")
        Me.frmBBS_Editor_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.txtComment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.pnlAppointmentMode = New System.Windows.Forms.Panel()
        Me.dtpEnd = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.dtpFrom = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.chkTainan = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkKaohsiung = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkTaipei = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCreateDate = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblCreateName = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me._frmBBS_Editor_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmBBS_Editor_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmBBS_Editor_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwDelete = New System.ComponentModel.BackgroundWorker()
        Me.frmBBS_Editor_Fill_Panel.ClientArea.SuspendLayout
        Me.frmBBS_Editor_Fill_Panel.SuspendLayout
        CType(Me.txtComment,System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlAppointmentMode.SuspendLayout
        CType(Me.dtpEnd,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dtpFrom,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel1.SuspendLayout
        CType(Me.chkTainan,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.chkKaohsiung,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.chkTaipei,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.UltraToolbarsManager1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'frmBBS_Editor_Fill_Panel
        '
        '
        'frmBBS_Editor_Fill_Panel.ClientArea
        '
        Me.frmBBS_Editor_Fill_Panel.ClientArea.Controls.Add(Me.txtComment)
        Me.frmBBS_Editor_Fill_Panel.ClientArea.Controls.Add(Me.pnlAppointmentMode)
        Me.frmBBS_Editor_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmBBS_Editor_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        resources.ApplyResources(Me.frmBBS_Editor_Fill_Panel, "frmBBS_Editor_Fill_Panel")
        Me.frmBBS_Editor_Fill_Panel.Name = "frmBBS_Editor_Fill_Panel"
        '
        'txtComment
        '
        resources.ApplyResources(Me.txtComment, "txtComment")
        Me.txtComment.Name = "txtComment"
        Me.txtComment.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'pnlAppointmentMode
        '
        Me.pnlAppointmentMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(204,Byte),Integer), CType(CType(207,Byte),Integer), CType(CType(255,Byte),Integer))
        Me.pnlAppointmentMode.Controls.Add(Me.dtpEnd)
        Me.pnlAppointmentMode.Controls.Add(Me.UltraLabel5)
        Me.pnlAppointmentMode.Controls.Add(Me.dtpFrom)
        Me.pnlAppointmentMode.Controls.Add(Me.UltraLabel2)
        Me.pnlAppointmentMode.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.pnlAppointmentMode, "pnlAppointmentMode")
        Me.pnlAppointmentMode.Name = "pnlAppointmentMode"
        '
        'dtpEnd
        '
        resources.ApplyResources(Me.dtpEnd, "dtpEnd")
        Me.dtpEnd.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpEnd.Name = "dtpEnd"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance13, "Appearance13")
        resources.ApplyResources(Appearance13.FontData, "Appearance13.FontData")
        Appearance13.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance13
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'dtpFrom
        '
        resources.ApplyResources(Me.dtpFrom, "dtpFrom")
        Me.dtpFrom.FormatProvider = New System.Globalization.CultureInfo("zh-TW")
        Me.dtpFrom.Name = "dtpFrom"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance11, "Appearance11")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        Appearance11.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance11
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance14, "Appearance14")
        resources.ApplyResources(Appearance14.FontData, "Appearance14.FontData")
        Appearance14.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance14
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(204,Byte),Integer), CType(CType(207,Byte),Integer), CType(CType(255,Byte),Integer))
        Me.Panel1.Controls.Add(Me.chkTainan)
        Me.Panel1.Controls.Add(Me.chkKaohsiung)
        Me.Panel1.Controls.Add(Me.chkTaipei)
        Me.Panel1.Controls.Add(Me.UltraLabel4)
        Me.Panel1.Controls.Add(Me.lblCreateDate)
        Me.Panel1.Controls.Add(Me.UltraLabel3)
        Me.Panel1.Controls.Add(Me.lblCreateName)
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'chkTainan
        '
        resources.ApplyResources(Appearance20.FontData, "Appearance20.FontData")
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = "FontData|"
        Me.chkTainan.Appearance = Appearance20
        resources.ApplyResources(Me.chkTainan, "chkTainan")
        Me.chkTainan.Name = "chkTainan"
        '
        'chkKaohsiung
        '
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        Me.chkKaohsiung.Appearance = Appearance22
        resources.ApplyResources(Me.chkKaohsiung, "chkKaohsiung")
        Me.chkKaohsiung.Name = "chkKaohsiung"
        '
        'chkTaipei
        '
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        Me.chkTaipei.Appearance = Appearance21
        resources.ApplyResources(Me.chkTaipei, "chkTaipei")
        Me.chkTaipei.Name = "chkTaipei"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance4
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'lblCreateDate
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.lblCreateDate.Appearance = Appearance1
        resources.ApplyResources(Me.lblCreateDate, "lblCreateDate")
        Me.lblCreateDate.Name = "lblCreateDate"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance2
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'lblCreateName
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.lblCreateName.Appearance = Appearance3
        resources.ApplyResources(Me.lblCreateName, "lblCreateName")
        Me.lblCreateName.Name = "lblCreateName"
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
        '_frmBBS_Editor_Toolbars_Dock_Area_Left
        '
        Me._frmBBS_Editor_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBBS_Editor_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmBBS_Editor_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmBBS_Editor_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBBS_Editor_Toolbars_Dock_Area_Left, "_frmBBS_Editor_Toolbars_Dock_Area_Left")
        Me._frmBBS_Editor_Toolbars_Dock_Area_Left.Name = "_frmBBS_Editor_Toolbars_Dock_Area_Left"
        Me._frmBBS_Editor_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance5
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2, ButtonTool5})
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.TextOnlyAlways
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4, ButtonTool6})
        '
        '_frmBBS_Editor_Toolbars_Dock_Area_Right
        '
        Me._frmBBS_Editor_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBBS_Editor_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmBBS_Editor_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmBBS_Editor_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBBS_Editor_Toolbars_Dock_Area_Right, "_frmBBS_Editor_Toolbars_Dock_Area_Right")
        Me._frmBBS_Editor_Toolbars_Dock_Area_Right.Name = "_frmBBS_Editor_Toolbars_Dock_Area_Right"
        Me._frmBBS_Editor_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmBBS_Editor_Toolbars_Dock_Area_Top
        '
        Me._frmBBS_Editor_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBBS_Editor_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmBBS_Editor_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmBBS_Editor_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBBS_Editor_Toolbars_Dock_Area_Top, "_frmBBS_Editor_Toolbars_Dock_Area_Top")
        Me._frmBBS_Editor_Toolbars_Dock_Area_Top.Name = "_frmBBS_Editor_Toolbars_Dock_Area_Top"
        Me._frmBBS_Editor_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmBBS_Editor_Toolbars_Dock_Area_Bottom
        '
        Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom, "_frmBBS_Editor_Toolbars_Dock_Area_Bottom")
        Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom.Name = "_frmBBS_Editor_Toolbars_Dock_Area_Bottom"
        Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'bwUpdate
        '
        '
        'bwDelete
        '
        '
        'frmBBS_Editor
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.frmBBS_Editor_Fill_Panel)
        Me.Controls.Add(Me._frmBBS_Editor_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmBBS_Editor_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmBBS_Editor_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmBBS_Editor_Toolbars_Dock_Area_Top)
        Me.Name = "frmBBS_Editor"
        Me.frmBBS_Editor_Fill_Panel.ClientArea.ResumeLayout(false)
        Me.frmBBS_Editor_Fill_Panel.ResumeLayout(false)
        CType(Me.txtComment,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlAppointmentMode.ResumeLayout(false)
        Me.pnlAppointmentMode.PerformLayout
        CType(Me.dtpEnd,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dtpFrom,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel1.ResumeLayout(false)
        CType(Me.chkTainan,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.chkKaohsiung,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.chkTaipei,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.UltraToolbarsManager1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmBBS_Editor_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmBBS_Editor_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmBBS_Editor_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmBBS_Editor_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmBBS_Editor_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblCreateName As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtComment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblCreateDate As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents pnlAppointmentMode As System.Windows.Forms.Panel
    Friend WithEvents dtpFrom As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents dtpEnd As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents chkTaipei As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents chkTainan As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents chkKaohsiung As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwDelete As System.ComponentModel.BackgroundWorker
End Class
