<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mnuSystemMaintain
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mnuSystemMaintain))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.btnAdvanceTools = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.btnProdIDMaintain = New System.Windows.Forms.Button()
        Me.btnNumGen = New System.Windows.Forms.Button()
        Me.btnAppAccessPermission = New System.Windows.Forms.Button()
        Me.btnPositionsMaintain = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.btnHome, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Button1, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Button3, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Button5, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnAdvanceTools, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Button4, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnProdIDMaintain, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnNumGen, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnAppAccessPermission, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnPositionsMaintain, 1, 1)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'btnHome
        '
        resources.ApplyResources(Me.btnHome, "btnHome")
        Me.btnHome.Name = "btnHome"
        Me.btnHome.UseVisualStyleBackColor = True
        '
        'Button1
        '
        resources.ApplyResources(Me.Button1, "Button1")
        Me.Button1.Name = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button3
        '
        resources.ApplyResources(Me.Button3, "Button3")
        Me.Button3.Name = "Button3"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button5
        '
        resources.ApplyResources(Me.Button5, "Button5")
        Me.Button5.Name = "Button5"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'btnAdvanceTools
        '
        resources.ApplyResources(Me.btnAdvanceTools, "btnAdvanceTools")
        Me.btnAdvanceTools.Name = "btnAdvanceTools"
        Me.btnAdvanceTools.UseVisualStyleBackColor = True
        '
        'Button4
        '
        resources.ApplyResources(Me.Button4, "Button4")
        Me.Button4.Name = "Button4"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'btnProdIDMaintain
        '
        resources.ApplyResources(Me.btnProdIDMaintain, "btnProdIDMaintain")
        Me.btnProdIDMaintain.Name = "btnProdIDMaintain"
        Me.btnProdIDMaintain.UseVisualStyleBackColor = True
        '
        'btnNumGen
        '
        resources.ApplyResources(Me.btnNumGen, "btnNumGen")
        Me.btnNumGen.Name = "btnNumGen"
        Me.btnNumGen.UseVisualStyleBackColor = True
        '
        'btnAppAccessPermission
        '
        resources.ApplyResources(Me.btnAppAccessPermission, "btnAppAccessPermission")
        Me.btnAppAccessPermission.Name = "btnAppAccessPermission"
        Me.btnAppAccessPermission.UseVisualStyleBackColor = True
        '
        'btnPositionsMaintain
        '
        resources.ApplyResources(Me.btnPositionsMaintain, "btnPositionsMaintain")
        Me.btnPositionsMaintain.Name = "btnPositionsMaintain"
        Me.btnPositionsMaintain.UseVisualStyleBackColor = True
        '
        'mnuSystemMaintain
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ControlBox = False
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "mnuSystemMaintain"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnProdIDMaintain As System.Windows.Forms.Button
    Friend WithEvents btnHome As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents btnAdvanceTools As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents btnNumGen As System.Windows.Forms.Button
    Friend WithEvents btnAppAccessPermission As System.Windows.Forms.Button
    Friend WithEvents btnPositionsMaintain As System.Windows.Forms.Button
End Class
