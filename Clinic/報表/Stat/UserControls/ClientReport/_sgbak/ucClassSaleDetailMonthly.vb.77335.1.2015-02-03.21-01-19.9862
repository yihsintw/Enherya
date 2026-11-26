Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class ucClassSaleDetailMonthly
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
        ucDateFrom.Year = DateTime.Today.Year
        ucDateFrom.Month = DateTime.Today.Month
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

        eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
        ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, "rptClassSaleDetailMonthly.rdlc")
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '載入資料
        Dim lst As New List(Of rssp_ClassSaleDetailResult)
        lst = BeautyBase.RptFactory.instance.GetClassSaleDetailMonthly(ucDateFrom.Year, ucDateFrom.Month, "CREDIT")
        If lst.Count = 0 Then
            lst.Add(New rssp_ClassSaleDetailResult)
        End If
        rds = New ReportDataSource("clinicDataSet_ClassSaleDetail_CREDIT", lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim lst1 As New List(Of rssp_ClassSaleDetailResult)
        lst1 = BeautyBase.RptFactory.instance.GetClassSaleDetailMonthly(ucDateFrom.Year, ucDateFrom.Month, "CASH")
        If lst1.Count = 0 Then
            lst1.Add(New rssp_ClassSaleDetailResult)
        End If
        Dim rds1 = New ReportDataSource("clinicDataSet_ClassSaleDetail_CASH", lst1)
        ReportViewer1.LocalReport.DataSources.Add(rds1)

        Dim lst2 As New List(Of rssp_ClassSaleDetailResult)
        lst2 = BeautyBase.RptFactory.instance.GetClassSaleDetailMonthly(ucDateFrom.Year, ucDateFrom.Month, "")
        If lst2.Count = 0 Then
            lst2.Add(New rssp_ClassSaleDetailResult)
        End If
        Dim rds2 = New ReportDataSource("clinicDataSet_ClassSaleDetail", lst2)
        ReportViewer1.LocalReport.DataSources.Add(rds2)

        headerName = "月課程銷售明細表"

        Dim rptDate As String = String.Format("報表月份 {0} 年 {1} 月:", ucDateFrom.Year, ucDateFrom.Month)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("rptDate", rptDate)})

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

        '載入資料
        Dim lst As New List(Of rssp_ClassSaleDetailResult)
        lst = BeautyBase.RptFactory.instance.GetClassSaleDetailMonthly(ucDateFrom.Year, ucDateFrom.Month, "CREDIT")
        If lst.Count = 0 Then
            lst.Add(New rssp_ClassSaleDetailResult)
        End If
        rds = New ReportDataSource("clinicDataSet_ClassSaleDetail_CREDIT", lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim lst1 As New List(Of rssp_ClassSaleDetailResult)
        lst1 = BeautyBase.RptFactory.instance.GetClassSaleDetailMonthly(ucDateFrom.Year, ucDateFrom.Month, "CASH")
        If lst1.Count = 0 Then
            lst1.Add(New rssp_ClassSaleDetailResult)
        End If
        Dim rds1 = New ReportDataSource("clinicDataSet_ClassSaleDetail_CASH", lst1)
        ReportViewer1.LocalReport.DataSources.Add(rds1)

        Dim lst2 As New List(Of rssp_ClassSaleDetailResult)
        lst2 = BeautyBase.RptFactory.instance.GetClassSaleDetailMonthly(ucDateFrom.Year, ucDateFrom.Month, "")
        If lst2.Count = 0 Then
            lst2.Add(New rssp_ClassSaleDetailResult)
        End If
        Dim rds2 = New ReportDataSource("clinicDataSet_ClassSaleDetail", lst2)
        ReportViewer1.LocalReport.DataSources.Add(rds2)

        headerName = "月課程銷售明細表"

        Dim rptDate As String = String.Format("報表月份 {0} 年 {1} 月:", ucDateFrom.Year, ucDateFrom.Month)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("rptDate", rptDate)})
        Me.ReportViewer1.RefreshReport()

    End Sub

   
End Class
