<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class home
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(home))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnTreatManage = New System.Windows.Forms.Button()
        Me.btnRegister = New System.Windows.Forms.Button()
        Me.btnCustomerService = New System.Windows.Forms.Button()
        Me.btnInventory = New System.Windows.Forms.Button()
        Me.btnAdvanceTools = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.btnBonus = New System.Windows.Forms.Button()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.btnTreatManage, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnRegister, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnCustomerService, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnInventory, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnAdvanceTools, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Button5, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnBonus, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnHome, 0, 3)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'btnTreatManage
        '
        resources.ApplyResources(Me.btnTreatManage, "btnTreatManage")
        Me.btnTreatManage.Name = "btnTreatManage"
        Me.btnTreatManage.UseVisualStyleBackColor = True
        '
        'btnRegister
        '
        resources.ApplyResources(Me.btnRegister, "btnRegister")
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.UseVisualStyleBackColor = True
        '
        'btnCustomerService
        '
        resources.ApplyResources(Me.btnCustomerService, "btnCustomerService")
        Me.btnCustomerService.Name = "btnCustomerService"
        Me.btnCustomerService.UseVisualStyleBackColor = True
        '
        'btnInventory
        '
        resources.ApplyResources(Me.btnInventory, "btnInventory")
        Me.btnInventory.Name = "btnInventory"
        Me.btnInventory.UseVisualStyleBackColor = True
        '
        'btnAdvanceTools
        '
        resources.ApplyResources(Me.btnAdvanceTools, "btnAdvanceTools")
        Me.btnAdvanceTools.Name = "btnAdvanceTools"
        Me.btnAdvanceTools.UseVisualStyleBackColor = True
        '
        'Button5
        '
        resources.ApplyResources(Me.Button5, "Button5")
        Me.Button5.Name = "Button5"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'btnBonus
        '
        resources.ApplyResources(Me.btnBonus, "btnBonus")
        Me.btnBonus.Name = "btnBonus"
        Me.btnBonus.UseVisualStyleBackColor = True
        '
        'btnHome
        '
        resources.ApplyResources(Me.btnHome, "btnHome")
        Me.btnHome.Name = "btnHome"
        Me.btnHome.UseVisualStyleBackColor = True
        '
        'home
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ControlBox = False
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "home"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnTreatManage As System.Windows.Forms.Button
    Friend WithEvents btnRegister As System.Windows.Forms.Button
    Friend WithEvents btnCustomerService As System.Windows.Forms.Button
    Friend WithEvents btnInventory As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents btnBonus As System.Windows.Forms.Button
    Friend WithEvents btnAdvanceTools As System.Windows.Forms.Button
    Friend WithEvents btnHome As System.Windows.Forms.Button
End Class
