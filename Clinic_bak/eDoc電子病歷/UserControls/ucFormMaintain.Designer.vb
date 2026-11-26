<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucFormMaintain
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucFormMaintain))
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("eDoc", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Pkey", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FileName")
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FileDescription")
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FileType")
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FileSize")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("UserUpdate")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("DateUpdate")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("btnView", 0)
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim SummarySettings1 As Infragistics.Win.UltraWinGrid.SummarySettings = New Infragistics.Win.UltraWinGrid.SummarySettings("", Infragistics.Win.UltraWinGrid.SummaryType.Count, Nothing, "Pkey", 0, True, "eDoc", 0, Infragistics.Win.UltraWinGrid.SummaryPosition.UseSummaryPositionColumn, "FileDescription", 2, True)
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance40 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance41 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance42 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("Pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FileName")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FileDescription")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FileType")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("FileSize")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("UserUpdate")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("DateUpdate")
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnDeleteFiles = New Infragistics.Win.Misc.UltraButton()
        Me.btnUploadFile = New Infragistics.Win.Misc.UltraButton()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.grdElecDoc = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.dsElecDoc = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.bwUploadFile = New System.ComponentModel.BackgroundWorker()
        Me.bwUpdateDescription = New System.ComponentModel.BackgroundWorker()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.grdElecDoc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dsElecDoc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.UltraLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1277, 27)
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
        Me.UltraLabel1.Size = New System.Drawing.Size(1277, 27)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "表單維護"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnDeleteFiles)
        Me.Panel2.Controls.Add(Me.btnUploadFile)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 27)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1277, 29)
        Me.Panel2.TabIndex = 1
        '
        'btnDeleteFiles
        '
        Appearance3.Image = CType(resources.GetObject("Appearance3.Image"), Object)
        Me.btnDeleteFiles.Appearance = Appearance3
        Me.btnDeleteFiles.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnDeleteFiles.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnDeleteFiles.Location = New System.Drawing.Point(120, 0)
        Me.btnDeleteFiles.Name = "btnDeleteFiles"
        Me.btnDeleteFiles.Size = New System.Drawing.Size(142, 29)
        Me.btnDeleteFiles.TabIndex = 2
        Me.btnDeleteFiles.Text = "移除表單"
        '
        'btnUploadFile
        '
        Appearance22.Image = CType(resources.GetObject("Appearance22.Image"), Object)
        Me.btnUploadFile.Appearance = Appearance22
        Me.btnUploadFile.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnUploadFile.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.btnUploadFile.Location = New System.Drawing.Point(0, 0)
        Me.btnUploadFile.Name = "btnUploadFile"
        Me.btnUploadFile.Size = New System.Drawing.Size(120, 29)
        Me.btnUploadFile.TabIndex = 1
        Me.btnUploadFile.Text = "上傳表單"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.grdElecDoc)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 56)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1277, 445)
        Me.Panel3.TabIndex = 2
        '
        'grdElecDoc
        '
        Me.grdElecDoc.DataSource = Me.dsElecDoc
        Appearance23.BackColor = System.Drawing.Color.White
        Me.grdElecDoc.DisplayLayout.Appearance = Appearance23
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance56.FontData.SizeInPoints = 12.0!
        Appearance56.TextHAlignAsString = "Right"
        UltraGridColumn1.CellAppearance = Appearance56
        Appearance57.FontData.SizeInPoints = 12.0!
        Appearance57.TextHAlignAsString = "Right"
        UltraGridColumn1.Header.Appearance = Appearance57
        UltraGridColumn1.Header.Caption = "索引"
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.TabStop = False
        UltraGridColumn1.Width = 70
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance58.FontData.SizeInPoints = 12.0!
        Appearance58.TextHAlignAsString = "Left"
        UltraGridColumn2.CellAppearance = Appearance58
        Appearance59.FontData.SizeInPoints = 12.0!
        Appearance59.TextHAlignAsString = "Left"
        UltraGridColumn2.Header.Appearance = Appearance59
        UltraGridColumn2.Header.Caption = "檔案名稱"
        UltraGridColumn2.Header.VisiblePosition = 2
        UltraGridColumn2.Width = 292
        Appearance60.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        Appearance60.FontData.SizeInPoints = 12.0!
        Appearance60.TextHAlignAsString = "Left"
        UltraGridColumn3.CellAppearance = Appearance60
        UltraGridColumn3.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance61.FontData.SizeInPoints = 12.0!
        Appearance61.TextHAlignAsString = "Left"
        UltraGridColumn3.Header.Appearance = Appearance61
        UltraGridColumn3.Header.Caption = "文件說明"
        UltraGridColumn3.Header.VisiblePosition = 1
        UltraGridColumn3.TabStop = False
        UltraGridColumn3.Width = 293
        UltraGridColumn4.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance62.TextHAlignAsString = "Left"
        UltraGridColumn4.CellAppearance = Appearance62
        Appearance63.TextHAlignAsString = "Left"
        UltraGridColumn4.Header.Appearance = Appearance63
        UltraGridColumn4.Header.Caption = "檔案類型"
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn4.TabStop = False
        UltraGridColumn4.Width = 99
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance64.FontData.SizeInPoints = 12.0!
        Appearance64.TextHAlignAsString = "Right"
        UltraGridColumn5.CellAppearance = Appearance64
        UltraGridColumn5.Format = ""
        Appearance65.FontData.SizeInPoints = 12.0!
        Appearance65.TextHAlignAsString = "Right"
        UltraGridColumn5.Header.Appearance = Appearance65
        UltraGridColumn5.Header.Caption = "檔案(KB)"
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn5.TabStop = False
        UltraGridColumn5.Width = 104
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance66.FontData.SizeInPoints = 12.0!
        Appearance66.TextHAlignAsString = "Left"
        UltraGridColumn6.CellAppearance = Appearance66
        Appearance67.FontData.SizeInPoints = 12.0!
        Appearance67.TextHAlignAsString = "Left"
        UltraGridColumn6.Header.Appearance = Appearance67
        UltraGridColumn6.Header.Caption = "上傳者"
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn6.TabStop = False
        UltraGridColumn6.Width = 106
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance68.FontData.SizeInPoints = 12.0!
        Appearance68.TextHAlignAsString = "Left"
        UltraGridColumn7.CellAppearance = Appearance68
        Appearance69.FontData.SizeInPoints = 12.0!
        Appearance69.TextHAlignAsString = "Left"
        UltraGridColumn7.Header.Appearance = Appearance69
        UltraGridColumn7.Header.Caption = "上傳日期"
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn7.TabStop = False
        UltraGridColumn7.Width = 200
        UltraGridColumn8.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
        UltraGridColumn8.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance70.FontData.SizeInPoints = 12.0!
        Appearance70.Image = Global.Clinic13.My.Resources.Resources.search1
        Appearance70.ImageHAlign = Infragistics.Win.HAlign.Center
        UltraGridColumn8.CellButtonAppearance = Appearance70
        Appearance71.TextHAlignAsString = "Center"
        UltraGridColumn8.Header.Appearance = Appearance71
        UltraGridColumn8.Header.Caption = "檢視"
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn8.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        UltraGridColumn8.Width = 70
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8})
        UltraGridBand1.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
        Appearance72.FontData.SizeInPoints = 12.0!
        UltraGridBand1.Override.CellAppearance = Appearance72
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance73.FontData.SizeInPoints = 12.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance73
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.ExtendedAutoDrag
        Appearance74.FontData.SizeInPoints = 11.0!
        Appearance74.TextVAlignAsString = "Middle"
        SummarySettings1.Appearance = Appearance74
        SummarySettings1.DisplayFormat = "檔案數量 ({0:#,##0})"
        SummarySettings1.GroupBySummaryValueAppearance = Appearance75
        SummarySettings1.Lines = 2
        UltraGridBand1.Summaries.AddRange(New Infragistics.Win.UltraWinGrid.SummarySettings() {SummarySettings1})
        UltraGridBand1.SummaryFooterCaption = ""
        Me.grdElecDoc.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdElecDoc.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.TemplateOnBottom
        Me.grdElecDoc.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.[True]
        Me.grdElecDoc.DisplayLayout.Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.[True]
        Appearance38.BackColor = System.Drawing.Color.Transparent
        Me.grdElecDoc.DisplayLayout.Override.CardAreaAppearance = Appearance38
        Appearance39.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance39.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance39.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance39.FontData.BoldAsString = "True"
        Appearance39.FontData.Name = "Arial"
        Appearance39.FontData.SizeInPoints = 10.0!
        Appearance39.ForeColor = System.Drawing.Color.White
        Appearance39.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdElecDoc.DisplayLayout.Override.HeaderAppearance = Appearance39
        Appearance40.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
        Appearance40.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
        Appearance40.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdElecDoc.DisplayLayout.Override.RowSelectorAppearance = Appearance40
        Appearance41.BackColor = System.Drawing.Color.Yellow
        Me.grdElecDoc.DisplayLayout.Override.SelectedCellAppearance = Appearance41
        Appearance42.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance42.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance42.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance42.FontData.SizeInPoints = 11.0!
        Appearance42.ForeColor = System.Drawing.Color.Black
        Me.grdElecDoc.DisplayLayout.Override.SelectedRowAppearance = Appearance42
        Me.grdElecDoc.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdElecDoc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.grdElecDoc.Location = New System.Drawing.Point(0, 0)
        Me.grdElecDoc.Name = "grdElecDoc"
        Me.grdElecDoc.Size = New System.Drawing.Size(1277, 445)
        Me.grdElecDoc.TabIndex = 0
        '
        'dsElecDoc
        '
        UltraDataColumn1.DataType = GetType(Integer)
        UltraDataColumn7.DataType = GetType(Date)
        Me.dsElecDoc.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7})
        Me.dsElecDoc.Band.Key = "eDoc"
        '
        'bwLoad
        '
        '
        'bwUploadFile
        '
        '
        'bwUpdateDescription
        '
        '
        'ucFormMaintain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ucFormMaintain"
        Me.Size = New System.Drawing.Size(1277, 501)
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.grdElecDoc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dsElecDoc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnUploadFile As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel3 As Panel
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents grdElecDoc As UltraGrid
    Friend WithEvents dsElecDoc As UltraDataSource
    Friend WithEvents bwUploadFile As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnDeleteFiles As Infragistics.Win.Misc.UltraButton
    Friend WithEvents bwUpdateDescription As System.ComponentModel.BackgroundWorker
End Class
