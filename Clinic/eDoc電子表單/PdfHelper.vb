
Imports System.IO
Imports System.Text
Imports Microsoft.Office.Interop.Excel
Imports Syncfusion.Pdf.Parsing
Imports Syncfusion.Pdf.Xfa
Imports Syncfusion.Windows.Forms.PdfViewer

Public Class PdfHelper


    Public Property fieldData As StringBuilder = New StringBuilder()

    Public Sub New()
        fieldData = New StringBuilder()
    End Sub

    Public Function AddField(fieldName As String, fieldValue As String) As PdfHelper
        fieldData.Append(String.Format("<field name=""{0}""><value>{1}</value></field>", fieldName, fieldValue))
        Return Me
    End Function

    Public Function AddFields(fields As IDictionary(Of String, Object)) As PdfHelper
        For Each field In fields
            fieldData.Append(String.Format("<field name=""{0}""><value>{1}</value></field>", field.Key, field.Value))
        Next

        Return Me
    End Function

    Public Function GetXfdfDataFromString() As String
        Dim bData As String = "<?xml version=""1.0"" encoding=""utf-8"" ?><xfdf xmlns=""http://ns.adobe.com/xfdf/"" xml:space=""preserve""><fields>" & vbCrLf
        Dim eData As String = vbCrLf & "</fields></xfdf>"
        Dim sb As StringBuilder = New StringBuilder()
        sb.Append(bData)
        sb.Append(fieldData)
        sb.Append(eData)
        Return sb.ToString()
    End Function

    Public Function GetXfdfDataFromBytes() As Stream
        Dim byteArray As Byte() = Encoding.UTF8.GetBytes(GetXfdfDataFromString())
        Dim s As MemoryStream = New MemoryStream(byteArray)
        Return s
    End Function


    Public Shared Sub LoadFormDataByXfdf(pdfForm As PdfLoadedForm, fieldValues As IDictionary(Of String, Object))


        Dim helper = New PdfHelper()
        helper.AddFields(fieldValues)
        Dim byteArray As Byte() = Encoding.UTF8.GetBytes(helper.GetXfdfDataFromString())
        Using ss As New MemoryStream(byteArray)
            pdfForm.ImportDataXFDF(ss)
        End Using

    End Sub

    'Public Shared Function FindField(pdfViewer As PdfViewerControl, fieldName As String, fieldValue As Object) As FormField
    '    FormField? retVal = null;
    '    foreach(var field In pdfViewer.FormFields)
    '    {
    '        If (field.Name.ToLower() == fieldName.ToLower()) Then
    '                    {
    '            retVal = field;
    '            If (fieldValue! = null) Then
    '                            {
    '                If (field.GetType() == TypeOf (Syncfusion.Maui.PdfViewer.TextFormField)) Then
    '                                    {
    '                    ((Syncfusion.Maui.PdfViewer.TextFormField)field).Text = (string)fieldValue;
    '                }
    '                ElseIf (field.GetType() == TypeOf (Syncfusion.Maui.PdfViewer.ComboBoxFormField)) Then
    '                                    {
    '                    ((Syncfusion.Maui.PdfViewer.ComboBoxFormField)field).SelectedItem = (string)fieldValue;
    '                }
    '                ElseIf (field.GetType() == TypeOf (Syncfusion.Maui.PdfViewer.CheckboxFormField)) Then
    '                                    {
    '                    ((Syncfusion.Maui.PdfViewer.CheckboxFormField)field).IsChecked = (Boolean)fieldValue;
    '                }
    '            }

    '            break;
    '        }
    '    }
    '    Return retVal;
    'End Function

    'Public Static void SetFieldControlValues(SfPdfViewer pdfViewer, IDictionary<String,Object> fieldValues)
    '{

    '    foreach (var field in pdfViewer.FormFields)
    '    {
    '        If (fieldValues.Any(f >= f.Key.ToLower() == field.Name.ToLower()))
    '        {
    '            If (field.GetType() == TypeOf (Syncfusion.Maui.PdfViewer.TextFormField))
    '            {
    '                ((Syncfusion.Maui.PdfViewer.TextFormField)field).Text = (string)fieldValues[field.Name];
    '            }
    '            ElseIf (field.GetType() == TypeOf (Syncfusion.Maui.PdfViewer.ComboBoxFormField))
    '            {
    '                ((Syncfusion.Maui.PdfViewer.ComboBoxFormField)field).SelectedItem = (string)fieldValues[field.Name];
    '            }
    '            ElseIf (field.GetType() == TypeOf (Syncfusion.Maui.PdfViewer.CheckboxFormField))
    '            {
    '                ((Syncfusion.Maui.PdfViewer.CheckboxFormField)field).IsChecked = (Boolean)fieldValues[field.Name];
    '            }
    '        }
    '    }

    '}

    'Public Static Async Task<Stream> GetDocumentStreamFromUrl(String url)
    '{
    '    HttpClient client = New HttpClient();
    '    HttpResponseMessage response = await client.GetAsync(url);
    '    Stream stream = await response.Content.ReadAsStreamAsync();
    '    Return stream;
    '}

    'Public Static Async Task<Stream> GetDocumentStreamFromResource(Assembly assembly, String pdfFullPath)
    '{
    '    var s = assembly.GetManifestResourceStream(pdfFullPath);
    '    Return s;
    '}

    'Public Static Async void LoadDocumentFromUrl(SfPdfViewer pdfViewer,String url)
    '{
    '    Stream stream = await GetDocumentStreamFromUrl(url);
    '    pdfViewer.DocumentSource = stream;
    '}





End Class

