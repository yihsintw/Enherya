Imports System.Drawing.Imaging
Imports System.IO
Imports Infragistics.Win.AppStyling
Imports Infragistics.Win.AppStyling.Runtime
Imports Syncfusion.Pdf.Graphics
Imports Syncfusion.Pdf.Parsing

Public Class frmElecDocSetting
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key.ToLower()
            Case "close"
                Me.Close()
        End Select
    End Sub

    Private Sub frmElecDocSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        main.ApplyAppStyle(1)
        'Dim islFile As String = "Styles\IG.isl"
        'islFile = "Styles\TheBlues.isl"
        'Infragistics.Win.AppStyling.StyleManager.Load(islFile, True)
    End Sub

    Private Sub btnDocMaintain_Click(sender As Object, e As EventArgs) Handles btnFileMaintain.Click
        pnlContent.Controls.Clear()
        Dim uc As New ucFileMaintain()
        uc.Dock = DockStyle.Fill
        pnlContent.Controls.Add(uc)
    End Sub

    Private Sub btnTreatmentForm_Click(sender As Object, e As EventArgs) Handles btnTreatmentForm.Click
        pnlContent.Controls.Clear()
        Dim uc As New ucTreatDocMaintain()
        uc.Dock = DockStyle.Fill
        pnlContent.Controls.Add(uc)
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs)

        Dim filePath As String = "D:\Temp\xfaTemplate.pdf"
        'Dim fs As New FileStream(filePath, FileMode.OpenOrCreate)
        Dim ldoc As PdfLoadedDocument = New PdfLoadedDocument(filePath)

        Dim lForm As PdfLoadedForm = ldoc.Form()

        'lForm.IsDefaultEncoding = True

        'Dim fieldCollection As PdfLoadedFormFieldCollection = lForm.Fields
        'If fieldCollection.TryGetField("CustName", loadedField) Then
        '    CType(loadedField, PdfLoadedTextBoxField).Text = "林君翰"
        'End If

        'Dim loadedField As PdfLoadedField = Nothing
        'If fieldCollection.TryGetField("DocName", loadedField) Then
        '    CType(loadedField, PdfLoadedTextBoxField).Text = "Yihsin Lin"
        'End If


        'Dim ss As New ExportFormSettings
        'With ss
        '    .DataFormat = DataFormat.XFdf
        '    .FormName = "TEST"
        'End With
        'lform.ExportData("D:\Temp\xFDF.pdf", ss)

        Dim helper As New PdfHelper()
        helper.AddField("DocName", "Yihsin Lin")
        helper.AddField("CustName", "林君翰")
        lForm.ImportDataXFDF(helper.GetXfdfDataFromBytes())

        'lform.ImportDataXFDF("d:\temp\xFDF.xfdf")

        'lForm.Flatten = True

        Dim ms As New MemoryStream
        ldoc.Save(ms)
        ldoc.Close()

        'Dim tempPath As String = Path.GetTempPath()
        'Dim outTempFilePath As String = String.Format("D:\temp\{1}.pdf", tempPath, DateTime.Now.Ticks.ToString())
        'Using outFileStream As New FileStream(outTempFilePath, FileMode.Create, System.IO.FileAccess.Write)
        '    ms.Position = 0
        '    ms.CopyTo(outFileStream)
        'End Using



        Factory.OpenFileFromStream(ms)

    End Sub

    Private Sub btnFieldNameMapping_Click(sender As Object, e As EventArgs) Handles btnFieldNameMapping.Click
        pnlContent.Controls.Clear()
        Dim uc As New ucFormFieldNameMapping()
        uc.Dock = DockStyle.Fill
        pnlContent.Controls.Add(uc)
    End Sub

    Private Sub frmElecDocSetting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        main.ApplyAppStyle(0)
    End Sub
End Class
