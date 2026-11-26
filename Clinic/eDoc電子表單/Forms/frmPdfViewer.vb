Imports System.IO
Imports Syncfusion.Pdf.Graphics
Imports Syncfusion.Pdf.Parsing
Imports Syncfusion.Pdf.Xfa
Imports Syncfusion.Windows.Forms.PdfViewer

Public Class frmPdfViewer
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Property PdfStream As Stream

    Public Sub New(s As Stream)
        Me.New()
        ' This call is required by the designer.
        PdfStream = s
    End Sub

    Private Sub frmPdfViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Dim fieldValues As IDictionary(Of String, Object) = New Dictionary(Of String, Object)

        'Dim filePath As String = "D:\Temp\xfaTemplate.pdf"
        ''Dim fs As New FileStream(filePath, FileMode.OpenOrCreate)
        'Dim ldoc As PdfLoadedDocument = New PdfLoadedDocument(filePath)

        'Dim lform As PdfLoadedForm = ldoc.Form
        'Dim fieldCollection As PdfLoadedFormFieldCollection = lform.Fields

        'Dim loadedField As PdfLoadedField = Nothing
        'If fieldCollection.TryGetField("DocName", loadedField) Then
        '    CType(loadedField, PdfLoadedTextBoxField).Text = "Yihsin Lin"
        'End If

        'Dim filePath1 As String = "D:\Temp\sample.pdf"
        'Dim outputFileStream As FileStream = New FileStream(filePath1, FileMode.Create, FileAccess.ReadWrite)
        'ldoc.Save(outputFileStream)

        'ldoc.Close(True)


        PdfViewerControl1.Load(PdfStream)
        '    {
        '    {"cust_name", "林小美"},
        '    {"name", "王小明"},
        '    {"email", "yihsin.tw@gmail.com"},
        '    {"gender_male", "On"},
        '    {"item_name", "器術/超音波溶脂/腰部/腰部"}
        '};
        'pdf.LoadDocumentFieldsByXfdf(PdfViewer, fieldValues);
    End Sub






    Public Sub LoadFormDataByXfdf(pdfViewer As PdfViewerControl, fieldValues As IDictionary(Of String, Object))

        'var helper = New SfPdfViewerHelper();
        'helper.AddFields(fieldValues);
        'Byte[] byteArray = Encoding.UTF8.GetBytes(helper.GetXfdfData());
        'Using (MemoryStream stream = New MemoryStream(byteArray))
        '{
        '    pdfViewer.ImportFormData(stream, DataFormat.XFdf);

        '}
    End Sub

    Private Sub PdfViewerControl1_DocumentLoaded(sender As Object, args As EventArgs) Handles PdfViewerControl1.DocumentLoaded

        'LoadFormData()
    End Sub

    Public Function LoadFormFieldsData(sender As Stream) As Stream

        Dim loadedDoc As New PdfLoadedDocument(sender)
        If loadedDoc.Form IsNot Nothing Then
            Dim loadedForm = loadedDoc.Form
            Dim fieldCollection As PdfLoadedFormFieldCollection = loadedForm.Fields
            Dim loadedField As PdfLoadedField = Nothing
            If fieldCollection.TryGetField("ItemName", loadedField) Then
                If TypeOf (loadedField) Is PdfLoadedTextBoxField Then

                    Dim font As PdfFont = New PdfCjkStandardFont(PdfCjkFontFamily.HeiseiMinchoW3, 11)
                    CType(loadedField, PdfLoadedTextBoxField).Font = font
                    CType(loadedField, PdfLoadedTextBoxField).Text = "林益新"
                    CType(loadedField, PdfLoadedTextBoxField).Flatten = True

                End If

            End If

        End If
        Dim retVal As New MemoryStream()
        loadedDoc.Save(retVal)
        loadedDoc.Close()
        Return retVal
    End Function

    Private Sub frmPdfViewer_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class