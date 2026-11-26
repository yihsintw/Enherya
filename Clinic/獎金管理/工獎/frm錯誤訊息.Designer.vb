<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm錯誤訊息
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Band 0", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("UserName")
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Topic")
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Message")
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("UserName")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Topic")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Message")
        Me.grdErrors = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsError = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        CType(Me.grdErrors, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsError, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'grdErrors
        '
        Me.grdErrors.DataSource = Me.dsError
        Me.grdErrors.DisplayLayout.AutoFitStyle = Infragistics.Win.UltraWinGrid.AutoFitStyle.ResizeAllColumns
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance1.TextHAlignAsString = "Left"
        UltraGridColumn1.CellAppearance = Appearance1
        Appearance2.TextHAlignAsString = "Left"
        UltraGridColumn1.Header.Appearance = Appearance2
        UltraGridColumn1.Header.Caption = "員工"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Width = 128
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance3.TextHAlignAsString = "Left"
        UltraGridColumn2.CellAppearance = Appearance3
        Appearance4.TextHAlignAsString = "Left"
        UltraGridColumn2.Header.Appearance = Appearance4
        UltraGridColumn2.Header.Caption = "位置"
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Width = 152
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance5.TextHAlignAsString = "Left"
        UltraGridColumn3.CellAppearance = Appearance5
        Appearance6.TextHAlignAsString = "Left"
        UltraGridColumn3.Header.Appearance = Appearance6
        UltraGridColumn3.Header.Caption = "說明"
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 283
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3})
        Appearance7.FontData.SizeInPoints = 12.0!
        UltraGridBand1.Override.CellAppearance = Appearance7
        Appearance8.FontData.SizeInPoints = 12.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance8
        Me.grdErrors.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdErrors.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdErrors.Location = New System.Drawing.Point(0, 0)
        Me.grdErrors.Name = "grdErrors"
        Me.grdErrors.Size = New System.Drawing.Size(584, 333)
        Me.grdErrors.TabIndex = 0
        '
        'dsError
        '
        Me.dsError.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3})
        '
        'btnClose
        '
        Me.btnClose.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnClose.Font = New System.Drawing.Font("PMingLiU", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnClose.Location = New System.Drawing.Point(509, 0)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 29)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "關閉"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 333)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(584, 29)
        Me.Panel1.TabIndex = 2
        '
        'frm錯誤訊息
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 362)
        Me.Controls.Add(Me.grdErrors)
        Me.Controls.Add(Me.Panel1)
        Me.KeyPreview = True
        Me.Name = "frm錯誤訊息"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "錯誤訊息"
        CType(Me.grdErrors, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsError, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grdErrors As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents btnClose As Button
    Friend WithEvents dsError As UltraDataSource
    Friend WithEvents Panel1 As Panel
End Class