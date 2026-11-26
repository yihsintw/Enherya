<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm生日提醒選項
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
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm生日提醒選項))
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._Root_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._Root_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._Root_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me._Root_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnCustRemindCancel = New Infragistics.Win.Misc.UltraButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnCustRemindD = New Infragistics.Win.Misc.UltraButton()
        Me.btnCustRemindD7 = New Infragistics.Win.Misc.UltraButton()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'UltraFormManager1
        '
        Me.UltraFormManager1.Form = Me
        Me.UltraFormManager1.FormStyleSettings.IsGlassSupported = True
        Me.UltraFormManager1.FormStyleSettings.Style = Infragistics.Win.UltraWinForm.UltraFormStyle.Office2000
        Me.UltraFormManager1.UseOsThemes = Infragistics.Win.DefaultableBoolean.[True]
        '
        '_Root_UltraFormManager_Dock_Area_Right
        '
        Me._Root_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._Root_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._Root_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
        Me._Root_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._Root_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
        Me._Root_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._Root_UltraFormManager_Dock_Area_Right, "_Root_UltraFormManager_Dock_Area_Right")
        Me._Root_UltraFormManager_Dock_Area_Right.Name = "_Root_UltraFormManager_Dock_Area_Right"
        '
        '_Root_UltraFormManager_Dock_Area_Left
        '
        Me._Root_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._Root_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._Root_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
        Me._Root_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._Root_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
        Me._Root_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._Root_UltraFormManager_Dock_Area_Left, "_Root_UltraFormManager_Dock_Area_Left")
        Me._Root_UltraFormManager_Dock_Area_Left.Name = "_Root_UltraFormManager_Dock_Area_Left"
        '
        '_Root_UltraFormManager_Dock_Area_Bottom
        '
        Me._Root_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._Root_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._Root_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
        Me._Root_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._Root_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
        Me._Root_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 4
        resources.ApplyResources(Me._Root_UltraFormManager_Dock_Area_Bottom, "_Root_UltraFormManager_Dock_Area_Bottom")
        Me._Root_UltraFormManager_Dock_Area_Bottom.Name = "_Root_UltraFormManager_Dock_Area_Bottom"
        '
        '_Root_UltraFormManager_Dock_Area_Top
        '
        Me._Root_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._Root_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._Root_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
        Me._Root_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._Root_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
        resources.ApplyResources(Me._Root_UltraFormManager_Dock_Area_Top, "_Root_UltraFormManager_Dock_Area_Top")
        Me._Root_UltraFormManager_Dock_Area_Top.Name = "_Root_UltraFormManager_Dock_Area_Top"
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.btnCustRemindCancel, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnCustRemindD7, 0, 1)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'btnCustRemindCancel
        '
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        resources.ApplyResources(Appearance2, "Appearance2")
        Appearance2.ForceApplyResources = "FontData|"
        Me.btnCustRemindCancel.Appearance = Appearance2
        Me.btnCustRemindCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCustRemindCancel, "btnCustRemindCancel")
        Me.btnCustRemindCancel.Name = "btnCustRemindCancel"
        Me.btnCustRemindCancel.StyleLibraryName = "MenuButton"
        Me.btnCustRemindCancel.StyleSetName = "button"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnCustRemindD)
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Name = "Panel1"
        '
        'btnCustRemindD
        '
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        resources.ApplyResources(Appearance6, "Appearance6")
        Appearance6.ForceApplyResources = "FontData|"
        Me.btnCustRemindD.Appearance = Appearance6
        resources.ApplyResources(Me.btnCustRemindD, "btnCustRemindD")
        Me.btnCustRemindD.Name = "btnCustRemindD"
        Me.btnCustRemindD.StyleLibraryName = "MenuButton"
        Me.btnCustRemindD.StyleSetName = "button"
        '
        'btnCustRemindD7
        '
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        resources.ApplyResources(Appearance4, "Appearance4")
        Appearance4.ForceApplyResources = "FontData|"
        Me.btnCustRemindD7.Appearance = Appearance4
        resources.ApplyResources(Me.btnCustRemindD7, "btnCustRemindD7")
        Me.btnCustRemindD7.Name = "btnCustRemindD7"
        Me.btnCustRemindD7.StyleLibraryName = "MenuButton"
        Me.btnCustRemindD7.StyleSetName = "button"
        '
        'frm生日提醒選項
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCustRemindCancel
        Me.ControlBox = False
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me._Root_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._Root_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._Root_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._Root_UltraFormManager_Dock_Area_Bottom)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frm生日提醒選項"
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents _Root_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _Root_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _Root_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _Root_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCustRemindD7 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnCustRemindD As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnCustRemindCancel As Infragistics.Win.Misc.UltraButton
End Class
