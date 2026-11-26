Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class ucRevenue_StatePeriod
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
        'txtYr.Value = DateTime.Today.Year.ToString()
        'txtEndYr.Value = DateTime.Today.Year.ToString()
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
        eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
        ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '子報表
        eResourceName = String.Format("{0}.{1}", proj_name, "rptRevenueState_Period.rdlc")
        ReportViewer1.LocalReport.LoadSubreportDefinition("rptRevenueState_Period", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, "rptRevenueState_frame.rdlc")
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '載入資料
        Dim lst As New List(Of YearMonthClass)
        If ucDateFrom.Year = ucDateEnd.Year Then
            For mon As Integer = ucDateFrom.Month To ucDateEnd.Month
                lst.Add(New YearMonthClass With {.yr = ucDateFrom.Year, .mon = mon})
            Next
        Else
            For yr As Integer = ucDateFrom.Year To ucDateEnd.Year
                If yr = ucDateFrom.Year Then
                    For mon As Integer = ucDateFrom.Month To 12
                        lst.Add(New YearMonthClass With {.yr = yr, .mon = mon})
                    Next
                ElseIf yr = ucDateEnd.Year Then
                    For mon As Integer = 1 To ucDateEnd.Month
                        lst.Add(New YearMonthClass With {.yr = yr, .mon = mon})
                    Next
                Else
                    For mon As Integer = 1 To 12
                        lst.Add(New YearMonthClass With {.yr = yr, .mon = mon})
                    Next
                End If
            Next
        End If
        
        If lst.Count = 0 Then
            lst.Add(New YearMonthClass)
        End If

        rds = New ReportDataSource("clinicDataSet_Years", lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        headerName = "月營收分析統計表"

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()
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
                Case "clinicDataSet_Revenue_Stat"
                    Dim yr As Integer = 0
                    Dim mon As Integer = 0
                    If e.Parameters.Count > 0 Then
                        If e.Parameters(0).Values.Count > 0 Then
                            yr = e.Parameters(0).Values(0)
                            mon = e.Parameters(1).Values(0)
                        End If
                    End If
                    If yr > 0 Then
                        qry = BeautyBase.RptFactory.instance.GetRevenue_State(yr, mon)
                        If qry.Count = 0 Then
                            qry.Add(New rssp_Revenue_StatResult)
                        End If
                    End If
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

        Dim lst As New List(Of YearMonthClass)
        If ucDateFrom.Year = ucDateEnd.Year Then
            For mon As Integer = ucDateFrom.Month To ucDateEnd.Month
                lst.Add(New YearMonthClass With {.yr = ucDateFrom.Year, .mon = mon})
            Next
        Else
            For yr As Integer = ucDateFrom.Year To ucDateEnd.Year
                If yr = ucDateFrom.Year Then
                    For mon As Integer = ucDateFrom.Month To 12
                        lst.Add(New YearMonthClass With {.yr = yr, .mon = mon})
                    Next
                ElseIf yr = ucDateEnd.Year Then
                    For mon As Integer = 1 To ucDateEnd.Month
                        lst.Add(New YearMonthClass With {.yr = yr, .mon = mon})
                    Next
                Else
                    For mon As Integer = 1 To 12
                        lst.Add(New YearMonthClass With {.yr = yr, .mon = mon})
                    Next
                End If
            Next
        End If

        If lst.Count = 0 Then
            lst.Add(New YearMonthClass)
        End If

        rds = New ReportDataSource("clinicDataSet_Years", lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        headerName = "月營收分析統計表"

        Me.ReportViewer1.RefreshReport()
    End Sub
End Class

Class YearMonthClass

    Private _year As Integer
    Public Property yr() As Integer
        Get
            Return _year
        End Get
        Set(ByVal value As Integer)
            _year = value
        End Set
    End Property

    Private _month As Integer
    Public Property mon() As Integer
        Get
            Return _month
        End Get
        Set(ByVal value As Integer)
            _month = value
        End Set
    End Property
End Class