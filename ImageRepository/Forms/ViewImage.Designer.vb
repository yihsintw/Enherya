<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ViewImage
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ViewImage))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.btnChoose = New System.Windows.Forms.Button
        Me.ImageLibrary = New System.Windows.Forms.ImageList(Me.components)
        Me.UltraFormManager1 = New Infragistics.Win.UltraWinForm.UltraFormManager(Me.components)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top = New Infragistics.Win.UltraWinForm.UltraFormDockArea
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom = New Infragistics.Win.UltraWinForm.UltraFormDockArea
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left = New Infragistics.Win.UltraWinForm.UltraFormDockArea
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right = New Infragistics.Win.UltraWinForm.UltraFormDockArea
        Me.pbxContent = New System.Windows.Forms.PictureBox
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbxContent, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(8, 296)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(393, 37)
        Me.Panel1.TabIndex = 1
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnChoose, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(393, 37)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'btnChoose
        '
        Me.btnChoose.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnChoose.Location = New System.Drawing.Point(134, 3)
        Me.btnChoose.Name = "btnChoose"
        Me.btnChoose.Size = New System.Drawing.Size(125, 31)
        Me.btnChoose.TabIndex = 0
        Me.btnChoose.Text = "關閉"
        Me.btnChoose.UseVisualStyleBackColor = True
        '
        'ImageLibrary
        '
        Me.ImageLibrary.ImageStream = CType(resources.GetObject("ImageLibrary.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageLibrary.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageLibrary.Images.SetKeyName(0, "no_picture")
        '
        'UltraFormManager1
        '
        Me.UltraFormManager1.Form = Me
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Top
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Top
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.Location = New System.Drawing.Point(0, 0)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Top"
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top.Size = New System.Drawing.Size(409, 27)
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Bottom
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.InitialResizeAreaExtent = 8
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 333)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom"
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom.Size = New System.Drawing.Size(409, 8)
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Left
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Left
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.InitialResizeAreaExtent = 8
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.Location = New System.Drawing.Point(0, 27)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Left"
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left.Size = New System.Drawing.Size(8, 306)
        '
        '_EmpAccountMaintain_UltraFormManager_Dock_Area_Right
        '
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinForm.DockedPosition.Right
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.FormManager = Me.UltraFormManager1
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.InitialResizeAreaExtent = 8
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.Location = New System.Drawing.Point(401, 27)
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.Name = "_EmpAccountMaintain_UltraFormManager_Dock_Area_Right"
        Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right.Size = New System.Drawing.Size(8, 306)
        '
        'pbxContent
        '
        Me.pbxContent.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.pbxContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbxContent.Location = New System.Drawing.Point(8, 27)
        Me.pbxContent.Name = "pbxContent"
        Me.pbxContent.Size = New System.Drawing.Size(393, 269)
        Me.pbxContent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxContent.TabIndex = 0
        Me.pbxContent.TabStop = False
        '
        'ViewImage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(409, 341)
        Me.Controls.Add(Me.pbxContent)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Left)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Right)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Top)
        Me.Controls.Add(Me._EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ViewImage"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "檢視器"
        Me.Panel1.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        CType(Me.UltraFormManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbxContent, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pbxContent As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnChoose As System.Windows.Forms.Button
    Friend WithEvents ImageLibrary As System.Windows.Forms.ImageList
    Friend WithEvents UltraFormManager1 As Infragistics.Win.UltraWinForm.UltraFormManager
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Left As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Right As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Top As Infragistics.Win.UltraWinForm.UltraFormDockArea
    Friend WithEvents _EmpAccountMaintain_UltraFormManager_Dock_Area_Bottom As Infragistics.Win.UltraWinForm.UltraFormDockArea
End Class
