<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdvanceSetting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAdvanceSetting))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnEncodeDecode = New System.Windows.Forms.Button()
        Me.btnEmpAccMaintain = New System.Windows.Forms.Button()
        Me.btnImageRepository = New System.Windows.Forms.Button()
        Me.btnCAM = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.btnSystemMaintain = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.btnEncodeDecode, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnEmpAccMaintain, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnImageRepository, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnCAM, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Button1, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Button2, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.btnSystemMaintain, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Button5, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnHome, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Button3, 1, 3)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'btnEncodeDecode
        '
        resources.ApplyResources(Me.btnEncodeDecode, "btnEncodeDecode")
        Me.btnEncodeDecode.Name = "btnEncodeDecode"
        Me.btnEncodeDecode.UseVisualStyleBackColor = True
        '
        'btnEmpAccMaintain
        '
        resources.ApplyResources(Me.btnEmpAccMaintain, "btnEmpAccMaintain")
        Me.btnEmpAccMaintain.Name = "btnEmpAccMaintain"
        Me.btnEmpAccMaintain.UseVisualStyleBackColor = True
        '
        'btnImageRepository
        '
        resources.ApplyResources(Me.btnImageRepository, "btnImageRepository")
        Me.btnImageRepository.Name = "btnImageRepository"
        Me.btnImageRepository.UseVisualStyleBackColor = True
        '
        'btnCAM
        '
        resources.ApplyResources(Me.btnCAM, "btnCAM")
        Me.btnCAM.Name = "btnCAM"
        Me.btnCAM.UseVisualStyleBackColor = True
        '
        'Button1
        '
        resources.ApplyResources(Me.Button1, "Button1")
        Me.Button1.Name = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        resources.ApplyResources(Me.Button2, "Button2")
        Me.Button2.Name = "Button2"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'btnSystemMaintain
        '
        resources.ApplyResources(Me.btnSystemMaintain, "btnSystemMaintain")
        Me.btnSystemMaintain.Name = "btnSystemMaintain"
        Me.btnSystemMaintain.UseVisualStyleBackColor = True
        '
        'Button5
        '
        resources.ApplyResources(Me.Button5, "Button5")
        Me.Button5.Name = "Button5"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'btnHome
        '
        resources.ApplyResources(Me.btnHome, "btnHome")
        Me.btnHome.Name = "btnHome"
        Me.btnHome.UseVisualStyleBackColor = True
        '
        'Button3
        '
        resources.ApplyResources(Me.Button3, "Button3")
        Me.Button3.Name = "Button3"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'frmAdvanceSetting
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ControlBox = False
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmAdvanceSetting"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnImageRepository As System.Windows.Forms.Button
    Friend WithEvents btnEncodeDecode As System.Windows.Forms.Button
    Friend WithEvents btnEmpAccMaintain As System.Windows.Forms.Button
    Friend WithEvents btnHome As System.Windows.Forms.Button
    Friend WithEvents btnCAM As System.Windows.Forms.Button
    Friend WithEvents btnSystemMaintain As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
End Class
