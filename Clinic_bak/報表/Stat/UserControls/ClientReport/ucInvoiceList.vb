Imports Microsoft.Reporting.WinForms
Imports BeautyDAL
'Imports Acrobat

Public Class ucInvoiceList
    Enum enuFormName
        ucRevenue_State
    End Enum

    Private _formName As enuFormName
    Public Property formName() As enuFormName
        Get
            Return _formName
        End Get
        Set(ByVal value As enuFormName)
            _formName = value
        End Set
    End Property

    Private _header_name As String
    Public Property headerName() As String
        Get
            Return _header_name
        End Get
        Set(ByVal value As String)
            _header_name = value
        End Set
    End Property


    Private _dateFrom As Date
    Public Property dateFrom() As Date
        Get
            Return _dateFrom
        End Get
        Set(ByVal value As Date)
            _dateFrom = value
        End Set
    End Property

    Private _dateEnd As Date
    Public Property dateEnd() As Date
        Get
            Return _dateEnd
        End Get
        Set(ByVal value As Date)
            _dateEnd = value
        End Set
    End Property

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Sub InitLoad()
        'dtpFrom.Value = DateTime.Today()
    End Sub
    
    Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    Sub subReportProcessing(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        'Dim dt As DataTable = Nothing
        'Dim pn() As String = {"@docnum"}
        'Dim dbt() As System.Data.SqlDbType = {SqlDbType.Int}
        'Dim pv() As Object = {_docnum}
        Dim db As New BeautyDAL.BeautyClassesDataContext(strConn)
        Dim qry As Object = Nothing
        'clinicDataSet_ord010_it

        For Each sourceName In e.DataSourceNames
            Select Case sourceName
                Case "clinicDataSet_company"
                    qry = BeautyBase.Factory.GetCompany
                    If qry.count > 0 Then
                        CType(qry(0), BeautyDAL.company).report_name = headerName
                    End If
            End Select
            Dim rds As ReportDataSource = New ReportDataSource(sourceName, qry)
            e.DataSources.Add(rds)
        Next

    End Sub


    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim lst As New List(Of rssp_invoice_listResult)
        lst = BeautyBase.RptFactory.instance.GetInvoiceList(ucDateFrom.Year, ucDateFrom.Month, ucDateEnd.Year, ucDateEnd.Month)
        If lst.Count = 0 Then
            lst.Add(New rssp_invoice_listResult)
        End If

        rds = New ReportDataSource("clinicDataSet_invoice_list", lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim rptDate As String = String.Format("報表月份: {0} 年 {1} 月 至 {2} 年 {3} 月", ucDateFrom.Year.ToString(), ucDateFrom.Month.ToString().PadLeft(2, "0"), ucDateEnd.Year.ToString(), ucDateEnd.Month.ToString().PadLeft(2, "0"))
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("rptDate", rptDate)})

        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()

        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = eResource.GetName().Name.ToString()
        Dim eResourceName As String = ""
        Dim rds As ReportDataSource = Nothing

        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf subReportProcessing

        'doc_num = "E00000012"
        'formName = "OrderAgreement"
        'Header
        Dim doc_num As Integer = 100000134
        eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
        ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, "rptInvoiceList.rdlc")
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '載入資料
        Dim lst As New List(Of rssp_invoice_listResult)
        lst = BeautyBase.RptFactory.instance.GetInvoiceList(ucDateFrom.Year, ucDateFrom.Month, ucDateEnd.Year, ucDateEnd.Month)
        If lst.Count = 0 Then
            lst.Add(New rssp_invoice_listResult)
        End If

        rds = New ReportDataSource("clinicDataSet_invoice_list", lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        headerName = "發票號碼清單"

        Dim rptDate As String = String.Format("報表月份: {0} 年 {1} 月 至 {2} 年 {3} 月", ucDateFrom.Year.ToString(), ucDateFrom.Month.ToString().PadLeft(2, "0"), ucDateEnd.Year.ToString(), ucDateEnd.Month.ToString().PadLeft(2, "0"))
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("rptDate", rptDate)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()

        'Try
        '    Dim bytes As Byte() = ReportViewer1.LocalReport.Render("PDF", Nothing, String.Empty, String.Empty, "pdf", Nothing, Nothing)
        '    Dim dirPath As String = My.Computer.FileSystem.GetFileInfo(My.Computer.FileSystem.GetTempFileName).DirectoryName
        '    Dim fullPath As String = My.Computer.FileSystem.GetTempFileName & "_enherya.pdf" 'String.Format("{0}{1}", dirPath, fileName)
        '    '刪除暫存檔
        '    For Each item In My.Computer.FileSystem.GetFiles(dirPath, FileIO.SearchOption.SearchTopLevelOnly, "*.pdf")
        '        Try
        '            If item.EndsWith("_enherya.pdf") Then
        '                My.Computer.FileSystem.DeleteFile(item, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently)
        '            End If
        '        Catch ex As Exception
        '        End Try
        '    Next
        '    '建立暫存檔()
        '    Dim fs As New IO.FileStream(fullPath, IO.FileMode.OpenOrCreate)
        '    fs.Write(bytes, 0, bytes.Length)
        '    fs.Close()

        '    '開啟暫存檔(必須事先要安裝 Acrobat Reader)
        '    Dim proc As New Process
        '    proc.StartInfo.FileName = fullPath
        '    proc.Start()
        'Catch ex As Exception

        'End Try
    End Sub
End Class
