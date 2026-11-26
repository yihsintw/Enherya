<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucFormFieldNameMapping
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("eDoc", -1)
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("AppFieldName", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FormFieldName")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("IsDisabled")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("AppFieldName")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FormFieldName")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("IsDisabled")
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtFormFieldName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtAppFieldName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.grdNameMapping = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsFieldNameMapping = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwUploadFile = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateDescription = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.txtFormFieldName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAppFieldName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.grdNameMapping, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsFieldNameMapping, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1277, 25)
        Me.Panel1.TabIndex = 0
        '
        'UltraLabel1
        '
        Appearance1.FontData.BoldAsString = "True"
        Appearance1.TextHAlignAsString = "Center"
        Appearance1.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance1
        Me.UltraLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(1277, 25)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "PDF表格欄位名稱設定"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtFormFieldName)
        Me.Panel2.Controls.Add(Me.UltraLabel3)
        Me.Panel2.Controls.Add(Me.txtAppFieldName)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 25)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1277, 27)
        Me.Panel2.TabIndex = 1
        '
        'txtFormFieldName
        '
        Appearance2.FontData.SizeInPoints = 12.0!
        Me.txtFormFieldName.Appearance = Appearance2
        Me.txtFormFieldName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtFormFieldName.Location = New System.Drawing.Point(384, 0)
        Me.txtFormFieldName.Name = "txtFormFieldName"
        Me.txtFormFieldName.Size = New System.Drawing.Size(204, 26)
        Me.txtFormFieldName.TabIndex = 30
        '
        'UltraLabel3
        '
        Appearance3.TextHAlignAsString = "Right"
        Appearance3.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance3
        Me.UltraLabel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(243, 0)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(141, 27)
        Me.UltraLabel3.TabIndex = 35
        Me.UltraLabel3.Text = "表格欄位名稱:"
        '
        'txtAppFieldName
        '
        Appearance56.FontData.SizeInPoints = 12.0!
        Me.txtAppFieldName.Appearance = Appearance56
        Me.txtAppFieldName.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtAppFieldName.Location = New System.Drawing.Point(100, 0)
        Me.txtAppFieldName.Name = "txtAppFieldName"
        Me.txtAppFieldName.Size = New System.Drawing.Size(143, 26)
        Me.txtAppFieldName.TabIndex = 33
        '
        'UltraLabel2
        '
        Appearance5.TextHAlignAsString = "Center"
        Appearance5.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance5
        Me.UltraLabel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.UltraLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(0, 0)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(100, 27)
        Me.UltraLabel2.TabIndex = 34
        Me.UltraLabel2.Text = "欄位說明:"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.grdNameMapping)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 52)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1277, 410)
        Me.Panel3.TabIndex = 2
        '
        'grdNameMapping
        '
        Me.grdNameMapping.DataSource = Me.dsFieldNameMapping
        Appearance23.BackColor = System.Drawing.Color.White
        Me.grdNameMapping.DisplayLayout.Appearance = Appearance23
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.ActivateOnly
        Appearance13.FontData.SizeInPoints = 12.0!
        Appearance13.TextHAlignAsString = "Left"
        UltraGridColumn4.CellAppearance = Appearance13
        Appearance14.FontData.SizeInPoints = 12.0!
        Appearance14.TextHAlignAsString = "Left"
        UltraGridColumn4.Header.Appearance = Appearance14
        UltraGridColumn4.Header.Caption = "欄位說明"
        UltraGridColumn4.Header.VisiblePosition = 0
        UltraGridColumn4.Width = 212
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance15.FontData.SizeInPoints = 12.0!
        Appearance15.TextHAlignAsString = "Left"
        UltraGridColumn5.CellAppearance = Appearance15
        UltraGridColumn5.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance16.FontData.SizeInPoints = 12.0!
        Appearance16.TextHAlignAsString = "Left"
        UltraGridColumn5.Header.Appearance = Appearance16
        UltraGridColumn5.Header.Caption = "表格欄位名稱"
        UltraGridColumn5.Header.VisiblePosition = 1
        UltraGridColumn5.Width = 237
        Appearance17.TextHAlignAsString = "Left"
        UltraGridColumn6.CellAppearance = Appearance17
        UltraGridColumn6.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.Edit
        Appearance18.TextHAlignAsString = "Center"
        UltraGridColumn6.Header.Appearance = Appearance18
        UltraGridColumn6.Header.Caption = "關閉"
        UltraGridColumn6.Header.VisiblePosition = 2
        UltraGridColumn6.Width = 99
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn4, UltraGridColumn5, UltraGridColumn6})
        UltraGridBand1.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        Appearance19.FontData.SizeInPoints = 12.0!
        UltraGridBand1.Override.CellAppearance = Appearance19
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance20.FontData.SizeInPoints = 12.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance20
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.ExtendedAutoDrag
        UltraGridBand1.SummaryFooterCaption = ""
        Me.grdNameMapping.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdNameMapping.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.TemplateOnBottom
        Me.grdNameMapping.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Me.grdNameMapping.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[True]
        Appearance38.BackColor = System.Drawing.Color.Transparent
        Me.grdNameMapping.DisplayLayout.Override.CardAreaAppearance = Appearance38
        Appearance39.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance39.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance39.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance39.FontData.BoldAsString = "True"
        Appearance39.FontData.Name = "Arial"
        Appearance39.FontData.SizeInPoints = 10.0!
        Appearance39.ForeColor = System.Drawing.Color.White
        Appearance39.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdNameMapping.DisplayLayout.Override.HeaderAppearance = Appearance39
        Appearance40.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance40.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance40.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdNameMapping.DisplayLayout.Override.RowSelectorAppearance = Appearance40
        Appearance41.BackColor = System.Drawing.Color.Yellow
        Me.grdNameMapping.DisplayLayout.Override.SelectedCellAppearance = Appearance41
        Appearance42.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance42.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance42.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance42.FontData.SizeInPoints = 11.0!
        Appearance42.ForeColor = System.Drawing.Color.Black
        Me.grdNameMapping.DisplayLayout.Override.SelectedRowAppearance = Appearance42
        Me.grdNameMapping.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdNameMapping.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdNameMapping.Location = New System.Drawing.Point(0, 0)
        Me.grdNameMapping.Name = "grdNameMapping"
        Me.grdNameMapping.Size = New System.Drawing.Size(1277, 410)
        Me.grdNameMapping.TabIndex = 0
        '
        'dsFieldNameMapping
        '
        UltraDataColumn3.DataType = GetType(Boolean)
        Me.dsFieldNameMapping.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3})
        Me.dsFieldNameMapping.Band.Key = "eDoc"
        '
        'bwLoad
        '
        '
        'bwUpdateDescription
        '
        '
        'ucFormFieldNameMapping
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucFormFieldNameMapping"
        Me.Size = New System.Drawing.Size(1277, 462)
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.txtFormFieldName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAppFieldName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.grdNameMapping, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsFieldNameMapping, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdNameMapping As UltraGrid
    Friend WithEvents dsFieldNameMapping As UltraDataSource
    Friend WithEvents bwUploadFile As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwUpdateDescription As System.ComponentModel.BackgroundWorker
    Friend WithEvents txtAppFieldName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtFormFieldName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
End Class
