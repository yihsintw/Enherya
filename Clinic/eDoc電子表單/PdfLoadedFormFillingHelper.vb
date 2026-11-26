Imports System.IO
Imports Syncfusion.Pdf.Graphics
Imports Syncfusion.Pdf.Parsing
Imports Syncfusion.Pdf.Xfa
Imports Syncfusion.Windows.Forms.PdfViewer
Imports Syncfusion.XPS

Public Class PdfLoadedFormFillingHelper
    Public Property CustObj As customer
    Public Property Doc1Obj As empp010
    Public Property Doc2Obj As empp010
    Public Property DetailObj As heal_detail
    Public Property MedEduObj As MedEdu
    Public Property PdfStream As Stream
    ' Public Property FieldNameMapping As List(Of AppFormFieldNameMapping)
    Public Property FieldNameValueMappingList As List(Of sp_GetFieldNameMappingResult)

    Sub New()

    End Sub

    'Sub New(sender As Stream, _fieldNameMapping As List(Of AppFormFieldNameMapping), _medEduObj As MedEdu)
    '    Me.New()
    '    FieldNameMapping = _fieldNameMapping
    '    MedEduObj = _medEduObj
    '    PdfStream = sender
    'End Sub

    Sub New(sender As Stream, _fieldNameMapping As List(Of sp_GetFieldNameMappingResult), _medEduObj As MedEdu)
        Me.New()
        FieldNameValueMappingList = _fieldNameMapping
        MedEduObj = _medEduObj
        PdfStream = sender
    End Sub

    Public Function LoadFormFieldsData() As Stream
        Dim retVal As New MemoryStream()
        Dim loadedDoc As New PdfLoadedDocument(PdfStream)
        Try
            Dim _date = DateTime.Now
            Dim _year = _date.Year
            Dim _month = _date.Month
            Dim _day = _date.Day
            Dim _hour = _date.Hour
            Dim _minute = _date.Minute

            Dim font As PdfFont
            If frmMedEducation.FontTtf_Kaiu IsNot Nothing Then
                font = frmMedEducation.FontTtf_Kaiu
            End If

            If loadedDoc.Form IsNot Nothing Then
                Dim loadedForm = loadedDoc.Form
                Dim fieldCollection As PdfLoadedFormFieldCollection = loadedForm.Fields
                For Each item In FieldNameValueMappingList
                    Dim appFieldName As String = item.AppFieldName
                    Dim formFieldName As String = item.FormFieldName
                    Dim formFieldValue As Object = item.FormFieldValue

                    'Select Case appFieldName
                    '    Case "@年"
                    '        formFieldValue = _year
                    '    Case "@月"
                    '        formFieldValue = _month
                    '    Case "@日"
                    '        formFieldValue = _day
                    '    Case "@時"
                    '        formFieldValue = _hour
                    '    Case "@分"
                    '        formFieldValue = _minute
                    'End Select


                    'If MedEduObj IsNot Nothing Then
                    '    Select Case appFieldName
                    '        Case "客戶病歷號碼"
                    '            formFieldValue = MedEduObj.CustId
                    '        Case "客戶姓名"
                    '            formFieldValue = MedEduObj.CustName
                    '        Case "療程代碼"
                    '            formFieldValue = MedEduObj.heal_detail_no
                    '        Case "療程項目"
                    '            formFieldValue = MedEduObj.ItemName
                    '        Case "醫生1姓名"
                    '            formFieldValue = MedEduObj.DocName
                    '        Case "醫生2姓名"
                    '            formFieldValue = MedEduObj.DocName2
                    '    End Select
                    'End If

                    'If CustObj IsNot Nothing Then
                    '    Select Case appFieldName
                    '        Case "客戶生日"
                    '            If CustObj.birthday.HasValue Then
                    '                formFieldValue = CustObj.birthday.Value.ToString("yyyy年mm月dd日")
                    '            End If
                    '        Case "客戶生日日"
                    '            If CustObj.birthday.HasValue Then
                    '                formFieldValue = CustObj.birthday.Value.ToString("dd")
                    '            End If
                    '        Case "客戶生日月"
                    '            If CustObj.birthday.HasValue Then
                    '                formFieldValue = CustObj.birthday.Value.ToString("MM")
                    '            End If
                    '        Case "客戶生日年"
                    '            If CustObj.birthday.HasValue Then
                    '                formFieldValue = CustObj.birthday.Value.ToString("yyyy")
                    '            End If
                    '        Case "客戶地址"
                    '            formFieldValue = CustObj.address
                    '        Case "客戶性別"
                    '            Select Case CustObj.sex
                    '                Case "F"
                    '                    formFieldValue = "女"
                    '                Case "M"
                    '                    formFieldValue = "男"
                    '            End Select
                    '        Case "客戶性別女"
                    '            Select Case CustObj.sex
                    '                Case "F"
                    '                    formFieldValue = True
                    '                Case "M"
                    '                    formFieldValue = False
                    '            End Select
                    '        Case "客戶性別男"
                    '            Select Case CustObj.sex
                    '                Case "F"
                    '                    formFieldValue = False
                    '                Case "M"
                    '                    formFieldValue = True
                    '            End Select
                    '    End Select
                    'End If


                    If formFieldValue IsNot Nothing Then
                        Dim loadedField As PdfLoadedField = Nothing
                        If fieldCollection.TryGetField(formFieldName, loadedField) Then
                            If TypeOf (loadedField) Is PdfLoadedTextBoxField Then
                                'TextBoxField
                                Dim txtField As PdfLoadedTextBoxField = loadedField
                                fontSize = txtField.Font.Size
                                'fontSize = 11

                                If font Is Nothing Then
                                    font = New PdfCjkStandardFont(PdfCjkFontFamily.HeiseiMinchoW3, fontSize)
                                End If

                                With txtField
                                    .Font = font

                                    .Text = formFieldValue
                                    .Flatten = True
                                End With
                            ElseIf TypeOf (loadedField) Is PdfLoadedCheckBoxField Then
                                'CheckBoxField
                                Dim chkField As PdfLoadedCheckBoxField = loadedField
                                fontSize = chkField.Font.Size
                                'fontSize = 11
                                If font Is Nothing Then
                                    font = New PdfCjkStandardFont(PdfCjkFontFamily.HeiseiMinchoW3, fontSize)
                                End If

                                With chkField
                                    .Font = font
                                    .Checked = formFieldValue
                                    .Flatten = True
                                End With
                            End If

                        End If
                    End If

                Next

                loadedDoc.Save(retVal)
                loadedDoc.Close()
            Else
                retVal = PdfStream
            End If
        Catch ex As Exception
            retVal = PdfStream
        End Try


        Return retVal
    End Function

End Class
