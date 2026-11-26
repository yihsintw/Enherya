<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNewReply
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNewReply))
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo1 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("從剪貼簿內的記憶體讀取圖資", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolTipInfo2 As Infragistics.Win.UltraWinToolTip.UltraToolTipInfo = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo("從電腦中選取圖檔", Infragistics.Win.ToolTipImage.[Default], Nothing, Infragistics.Win.DefaultableBoolean.[Default])
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("回覆")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("回覆")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("取消")
        Me.frmNewReply_Fill_Panel = New Infragistics.Win.Misc.UltraPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtReply = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtEmail = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblReplier = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnlAttach = New System.Windows.Forms.Panel()
        Me.lvAttach = New Infragistics.Win.UltraWinListView.UltraListView()
        Me.pnlBmpButton = New System.Windows.Forms.TableLayoutPanel()
        Me.btnClip = New Infragistics.Win.Misc.UltraButton()
        Me.btnFile = New Infragistics.Win.Misc.UltraButton()
        Me.pnlStatus = New System.Windows.Forms.Panel()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.chkTrace = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkResolved = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.chkHandled = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me._frmNewReply_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmNewReply_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmNewReply_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmNewReply_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.bwAddNew = New System.ComponentModel.BackgroundWorker()
        Me.bwFtpUpload = New System.ComponentModel.BackgroundWorker()
        Me.UltraToolTipManager1 = New Infragistics.Win.UltraWinToolTip.UltraToolTipManager(Me.components)
        Me.bwSendEmail = New System.ComponentModel.BackgroundWorker()
        Me.frmNewReply_Fill_Panel.ClientArea.SuspendLayout()
        Me.frmNewReply_Fill_Panel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.txtReply, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.txtEmail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.pnlAttach.SuspendLayout()
        CType(Me.lvAttach, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBmpButton.SuspendLayout()
        Me.pnlStatus.SuspendLayout()
        Me.Panel8.SuspendLayout()
        CType(Me.chkTrace, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkResolved, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkHandled, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmNewReply_Fill_Panel
        '
        resources.ApplyResources(Me.frmNewReply_Fill_Panel, "frmNewReply_Fill_Panel")
        '
        'frmNewReply_Fill_Panel.ClientArea
        '
        resources.ApplyResources(Me.frmNewReply_Fill_Panel.ClientArea, "frmNewReply_Fill_Panel.ClientArea")
        Me.frmNewReply_Fill_Panel.ClientArea.Controls.Add(Me.Panel1)
        Me.frmNewReply_Fill_Panel.ClientArea.Controls.Add(Me.Panel2)
        Me.frmNewReply_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.frmNewReply_Fill_Panel.Name = "frmNewReply_Fill_Panel"
        '
        'Panel1
        '
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Controls.Add(Me.txtReply)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.btnCancel)
        Me.Panel1.Name = "Panel1"
        '
        'txtReply
        '
        resources.ApplyResources(Me.txtReply, "txtReply")
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.txtReply.Appearance = Appearance2
        Me.txtReply.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.txtReply.Name = "txtReply"
        '
        'Panel4
        '
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Controls.Add(Me.txtEmail)
        Me.Panel4.Controls.Add(Me.UltraLabel4)
        Me.Panel4.Controls.Add(Me.lblReplier)
        Me.Panel4.Controls.Add(Me.UltraLabel2)
        Me.Panel4.Controls.Add(Me.UltraLabel1)
        Me.Panel4.Name = "Panel4"
        '
        'txtEmail
        '
        resources.ApplyResources(Me.txtEmail, "txtEmail")
        Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(221, Byte), Integer))
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        resources.ApplyResources(Appearance3, "Appearance3")
        Appearance3.ForceApplyResources = "FontData|"
        Me.txtEmail.Appearance = Appearance3
        Me.txtEmail.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(221, Byte), Integer))
        Me.txtEmail.Name = "txtEmail"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance4
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'lblReplier
        '
        resources.ApplyResources(Me.lblReplier, "lblReplier")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        resources.ApplyResources(Appearance5, "Appearance5")
        Appearance5.ForceApplyResources = "FontData|"
        Me.lblReplier.Appearance = Appearance5
        Me.lblReplier.Name = "lblReplier"
        '
        'UltraLabel2
        '
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance6
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'UltraLabel1
        '
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Appearance7.BackColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForeColor = System.Drawing.Color.White
        resources.ApplyResources(Appearance7, "Appearance7")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance7
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'btnCancel
        '
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Controls.Add(Me.pnlAttach)
        Me.Panel2.Controls.Add(Me.pnlStatus)
        Me.Panel2.Name = "Panel2"
        '
        'pnlAttach
        '
        resources.ApplyResources(Me.pnlAttach, "pnlAttach")
        Me.pnlAttach.Controls.Add(Me.lvAttach)
        Me.pnlAttach.Controls.Add(Me.pnlBmpButton)
        Me.pnlAttach.Name = "pnlAttach"
        '
        'lvAttach
        '
        resources.ApplyResources(Me.lvAttach, "lvAttach")
        Me.lvAttach.Name = "lvAttach"
        '
        'pnlBmpButton
        '
        resources.ApplyResources(Me.pnlBmpButton, "pnlBmpButton")
        Me.pnlBmpButton.Controls.Add(Me.btnClip, 0, 0)
        Me.pnlBmpButton.Controls.Add(Me.btnFile, 1, 0)
        Me.pnlBmpButton.Name = "pnlBmpButton"
        '
        'btnClip
        '
        resources.ApplyResources(Me.btnClip, "btnClip")
        Appearance10.Image = Global.Clinic13.My.Resources.Resources.clipboard
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.btnClip.Appearance = Appearance10
        Me.btnClip.Name = "btnClip"
        resources.ApplyResources(UltraToolTipInfo1, "UltraToolTipInfo1")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnClip, UltraToolTipInfo1)
        '
        'btnFile
        '
        resources.ApplyResources(Me.btnFile, "btnFile")
        Appearance12.Image = Global.Clinic13.My.Resources.Resources.attachment
        resources.ApplyResources(Appearance12, "Appearance12")
        resources.ApplyResources(Appearance12.FontData, "Appearance12.FontData")
        Appearance12.ForceApplyResources = "FontData|"
        Me.btnFile.Appearance = Appearance12
        Me.btnFile.Name = "btnFile"
        resources.ApplyResources(UltraToolTipInfo2, "UltraToolTipInfo2")
        Me.UltraToolTipManager1.SetUltraToolTip(Me.btnFile, UltraToolTipInfo2)
        '
        'pnlStatus
        '
        resources.ApplyResources(Me.pnlStatus, "pnlStatus")
        Me.pnlStatus.Controls.Add(Me.Panel8)
        Me.pnlStatus.Controls.Add(Me.Panel7)
        Me.pnlStatus.Name = "pnlStatus"
        '
        'Panel8
        '
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Controls.Add(Me.chkTrace)
        Me.Panel8.Controls.Add(Me.chkResolved)
        Me.Panel8.Controls.Add(Me.chkHandled)
        Me.Panel8.Name = "Panel8"
        '
        'chkTrace
        '
        resources.ApplyResources(Me.chkTrace, "chkTrace")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        resources.ApplyResources(Appearance8, "Appearance8")
        Appearance8.ForceApplyResources = "FontData|"
        Me.chkTrace.Appearance = Appearance8
        Me.chkTrace.Name = "chkTrace"
        '
        'chkResolved
        '
        resources.ApplyResources(Me.chkResolved, "chkResolved")
        resources.ApplyResources(Appearance11.FontData, "Appearance11.FontData")
        resources.ApplyResources(Appearance11, "Appearance11")
        Appearance11.ForceApplyResources = "FontData|"
        Me.chkResolved.Appearance = Appearance11
        Me.chkResolved.Name = "chkResolved"
        '
        'chkHandled
        '
        resources.ApplyResources(Me.chkHandled, "chkHandled")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        resources.ApplyResources(Appearance9, "Appearance9")
        Appearance9.ForceApplyResources = "FontData|"
        Me.chkHandled.Appearance = Appearance9
        Me.chkHandled.Name = "chkHandled"
        '
        'Panel7
        '
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        '_frmNewReply_Toolbars_Dock_Area_Left
        '
        resources.ApplyResources(Me._frmNewReply_Toolbars_Dock_Area_Left, "_frmNewReply_Toolbars_Dock_Area_Left")
        Me._frmNewReply_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmNewReply_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmNewReply_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmNewReply_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmNewReply_Toolbars_Dock_Area_Left.Name = "_frmNewReply_Toolbars_Dock_Area_Left"
        Me._frmNewReply_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        resources.ApplyResources(Appearance1, "Appearance1")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraToolbarsManager1.Appearance = Appearance1
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2})
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance22.Image = Global.Clinic13.My.Resources.Resources.Reply
        resources.ApplyResources(Appearance22, "Appearance22")
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        Appearance22.ForceApplyResources = "FontData|"
        ButtonTool3.SharedPropsInternal.AppearancesSmall.Appearance = Appearance22
        resources.ApplyResources(ButtonTool3.SharedPropsInternal, "ButtonTool3.SharedPropsInternal")
        ButtonTool3.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool3.ForceApplyResources = "SharedPropsInternal"
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool3, ButtonTool4})
        '
        '_frmNewReply_Toolbars_Dock_Area_Right
        '
        resources.ApplyResources(Me._frmNewReply_Toolbars_Dock_Area_Right, "_frmNewReply_Toolbars_Dock_Area_Right")
        Me._frmNewReply_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmNewReply_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmNewReply_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmNewReply_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmNewReply_Toolbars_Dock_Area_Right.Name = "_frmNewReply_Toolbars_Dock_Area_Right"
        Me._frmNewReply_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmNewReply_Toolbars_Dock_Area_Top
        '
        resources.ApplyResources(Me._frmNewReply_Toolbars_Dock_Area_Top, "_frmNewReply_Toolbars_Dock_Area_Top")
        Me._frmNewReply_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmNewReply_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmNewReply_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmNewReply_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmNewReply_Toolbars_Dock_Area_Top.Name = "_frmNewReply_Toolbars_Dock_Area_Top"
        Me._frmNewReply_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmNewReply_Toolbars_Dock_Area_Bottom
        '
        resources.ApplyResources(Me._frmNewReply_Toolbars_Dock_Area_Bottom, "_frmNewReply_Toolbars_Dock_Area_Bottom")
        Me._frmNewReply_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmNewReply_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmNewReply_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmNewReply_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmNewReply_Toolbars_Dock_Area_Bottom.Name = "_frmNewReply_Toolbars_Dock_Area_Bottom"
        Me._frmNewReply_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'bwAddNew
        '
        '
        'bwFtpUpload
        '
        '
        'UltraToolTipManager1
        '
        Me.UltraToolTipManager1.ContainingControl = Me
        '
        'bwSendEmail
        '
        '
        'frmNewReply
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.frmNewReply_Fill_Panel)
        Me.Controls.Add(Me._frmNewReply_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmNewReply_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmNewReply_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmNewReply_Toolbars_Dock_Area_Top)
        Me.Name = "frmNewReply"
        Me.frmNewReply_Fill_Panel.ClientArea.ResumeLayout(False)
        Me.frmNewReply_Fill_Panel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.txtReply, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        CType(Me.txtEmail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.pnlAttach.ResumeLayout(False)
        CType(Me.lvAttach, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBmpButton.ResumeLayout(False)
        Me.pnlStatus.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        CType(Me.chkTrace, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkResolved, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkHandled, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents frmNewReply_Fill_Panel As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents _frmNewReply_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmNewReply_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmNewReply_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmNewReply_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pnlAttach As System.Windows.Forms.Panel
    Friend WithEvents pnlBmpButton As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnClip As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnFile As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtReply As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwAddNew As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblReplier As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtEmail As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents lvAttach As Infragistics.Win.UltraWinListView.UltraListView
    Friend WithEvents pnlStatus As System.Windows.Forms.Panel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents chkResolved As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents chkHandled As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents bwFtpUpload As System.ComponentModel.BackgroundWorker
    Friend WithEvents UltraToolTipManager1 As Infragistics.Win.UltraWinToolTip.UltraToolTipManager
    Friend WithEvents bwSendEmail As System.ComponentModel.BackgroundWorker
    Friend WithEvents chkTrace As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents btnCancel As System.Windows.Forms.Button
End Class
