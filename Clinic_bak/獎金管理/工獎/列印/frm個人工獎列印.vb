Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO

Public Class frm個人工獎列印

    Enum enuReportType
        美容師工獎
        護理師工獎
    End Enum
    Private _ReportType As enuReportType
    Public Property ReportType() As enuReportType
        Get
            Return _ReportType
        End Get
        Set(ByVal value As enuReportType)
            _ReportType = value
        End Set
    End Property

    Private _emp_name As String
    Public Property emp_name() As String
        Get
            Return _emp_name
        End Get
        Set(ByVal value As String)
            _emp_name = value
        End Set
    End Property

    Private _report_name As String
    Public Property reportName() As String
        Get
            Return _report_name
        End Get
        Set(ByVal value As String)
            _report_name = value
        End Set
    End Property
    Dim pb As New frmLoadingData

    Private _header_name As String
    Public Property headerName() As String
        Get
            Return _header_name
        End Get
        Set(ByVal value As String)
            _header_name = value
        End Set
    End Property

    Sub New(rpt_type As enuReportType)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ReportType = rpt_type
    End Sub

    Private _ReportFileName As String
    Public Property ReportFileName() As String
        Get
            Return _ReportFileName
        End Get
        Set(ByVal value As String)
            _ReportFileName = value
        End Set
    End Property

    Dim _sortedColumnName As String = ""
    Dim _sortedColumnName1 As String = ""
    Sub InitLoad()
        Select Case ReportType
            Case enuReportType.美容師工獎
                ReportFileName = "美容師工獎.rdlc"
            Case enuReportType.護理師工獎
                ReportFileName = "護理師工獎.rdlc"
        End Select

        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = eResource.GetName().Name.ToString()
        Dim eResourceName As String = ""
        Dim rds As ReportDataSource = Nothing

        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf subReportProcessing

        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, ReportFileName)
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        'btnFind.PerformClick()
        LoadData()
    End Sub

    Sub LoadData()
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim lst As New List(Of Object)
        _sortedColumnName = ReportTables.SortedColumnName
        _sortedColumnName1 = ReportTables.SortedColumnName1
        Dim sortedIndicator As String = Trim(ReportTables.SortedIndicator).ToLower()
        Dim sortedIndicator1 As String = Trim(ReportTables.SortedIndicator1).ToLower()

        Select Case ReportType
            Case enuReportType.美容師工獎
                Dim dt As List(Of BeautyBase.ReportDataSet.dt美容師服務工獎Row) = ReportTables.dt美容師服務工獎.ToList()
                Dim rd As List(Of BeautyBase.ReportDataSet.dt美容師服務工獎Row) = dt
                If Not String.IsNullOrEmpty(_sortedColumnName) Then

                    If sortedIndicator = "descending" Then
                        Select Case ReportTables.SortedColumnName.ToLower()
                            Case "execute_date"
                                rd = dt.OrderByDescending(Function(c) c.execute_date).ToList()
                            Case "service_name"
                                rd = dt.OrderByDescending(Function(c) c.service_name).ToList()
                            Case "order_num"
                                rd = dt.OrderByDescending(Function(c) c.order_num).ToList()
                            Case "cust_name"
                                rd = dt.OrderByDescending(Function(c) c.cust_name).ToList()
                            Case "unit"
                                rd = dt.OrderByDescending(Function(c) c.unit).ToList()
                            Case "unit_price"
                                rd = dt.OrderByDescending(Function(c) c.unit_price).ToList()
                            Case "qty"
                                rd = dt.OrderByDescending(Function(c) c.qty).ToList()
                            Case "is_reviewed"
                                rd = dt.OrderByDescending(Function(c) c.is_reviewed).ToList()
                            Case "bonus"
                                rd = dt.OrderByDescending(Function(c) c.bonus).ToList()
                        End Select
                    Else
                        Select Case ReportTables.SortedColumnName.ToLower()
                            Case "execute_date"
                                rd = dt.OrderBy(Function(c) c.execute_date).ToList()
                            Case "service_name"
                                rd = dt.OrderBy(Function(c) c.service_name).ToList()
                            Case "order_num"
                                rd = dt.OrderBy(Function(c) c.order_num).ToList()
                            Case "cust_name"
                                rd = dt.OrderBy(Function(c) c.cust_name).ToList()
                            Case "unit"
                                rd = dt.OrderBy(Function(c) c.unit).ToList()
                            Case "unit_price"
                                rd = dt.OrderBy(Function(c) c.unit_price).ToList()
                            Case "qty"
                                rd = dt.OrderBy(Function(c) c.qty).ToList()
                            Case "is_reviewed"
                                rd = dt.OrderBy(Function(c) c.is_reviewed).ToList()
                            Case "bonus"
                                rd = dt.OrderBy(Function(c) c.bonus).ToList()
                        End Select
                    End If

                End If

                rds = New ReportDataSource("美容師",rd)

                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.護理師工獎
                Dim dt跟診 As List(Of BeautyBase.ReportDataSet.dt護理師跟診工獎Row) = ReportTables.dt護理師跟診工獎.ToList()
                Dim rd跟診 As List(Of BeautyBase.ReportDataSet.dt護理師跟診工獎Row) = dt跟診
                If Not String.IsNullOrEmpty(_sortedColumnName) Then
                    If sortedIndicator = "descending" Then
                        Select Case ReportTables.SortedColumnName.ToLower()
                            Case "execute_date"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.execute_date).ToList()
                            Case "cust_name"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.cust_name).ToList()
                            Case "doctor_name"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.doctor_name).ToList()
                            Case "order_num"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.order_num).ToList()
                            Case "detail_nme"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.detail_name).ToList()
                            Case "service_period"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.service_period).ToList()
                            Case "service_hours"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.service_hours).ToList()
                            Case "service_pay"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.service_pay).ToList()
                            Case "is_reviewed"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.is_reviewed).ToList()
                            Case "service_hours_reviewed"
                                rd跟診 = dt跟診.OrderByDescending(Function(c) c.service_hours_reviewed).ToList()
                        End Select
                    Else
                        Select Case ReportTables.SortedColumnName.ToLower()
                            Case "execute_date"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.execute_date).ToList()
                            Case "cust_name"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.cust_name).ToList()
                            Case "doctor_name"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.doctor_name).ToList()
                            Case "order_num"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.order_num).ToList()
                            Case "detail_nme"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.detail_name).ToList()
                            Case "service_period"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.service_period).ToList()
                            Case "service_hours"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.service_hours).ToList()
                            Case "service_pay"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.service_pay).ToList()
                            Case "is_reviewed"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.is_reviewed).ToList()
                            Case "service_hours_reviewed"
                                rd跟診 = dt跟診.OrderBy(Function(c) c.service_hours_reviewed).ToList()
                        End Select
                    End If
                End If
                rds = New ReportDataSource("護理師跟診", rd跟診)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim dt As List(Of BeautyBase.ReportDataSet.dt護理師服務工獎Row) = ReportTables.dt護理師服務工獎.ToList()
                Dim rd As List(Of BeautyBase.ReportDataSet.dt護理師服務工獎Row) = dt
                If Not String.IsNullOrEmpty(_sortedColumnName1) Then
                    If sortedIndicator1 = "descending" Then
                        Select Case ReportTables.SortedColumnName1.ToLower()
                            Case "execute_date"
                                rd = dt.OrderByDescending(Function(c) c.execute_date).ToList()
                            Case "service_name"
                                rd = dt.OrderByDescending(Function(c) c.service_name).ToList()
                            Case "order_num"
                                rd = dt.OrderByDescending(Function(c) c.order_num).ToList()
                            Case "cust_name"
                                rd = dt.OrderByDescending(Function(c) c.cust_name).ToList()
                            Case "unit"
                                rd = dt.OrderByDescending(Function(c) c.unit).ToList()
                            Case "unit_price"
                                rd = dt.OrderByDescending(Function(c) c.unit_price).ToList()
                            Case "qty"
                                rd = dt.OrderByDescending(Function(c) c.qty).ToList()
                            Case "is_reviewed"
                                rd = dt.OrderByDescending(Function(c) c.is_reviewed).ToList()
                            Case "bonus"
                                rd = dt.OrderByDescending(Function(c) c.bonus).ToList()
                        End Select
                    Else
                        Select Case ReportTables.SortedColumnName1.ToLower()
                            Case "execute_date"
                                rd = dt.OrderBy(Function(c) c.execute_date).ToList()
                            Case "service_name"
                                rd = dt.OrderBy(Function(c) c.service_name).ToList()
                            Case "order_num"
                                rd = dt.OrderBy(Function(c) c.order_num).ToList()
                            Case "cust_name"
                                rd = dt.OrderBy(Function(c) c.cust_name).ToList()
                            Case "unit"
                                rd = dt.OrderBy(Function(c) c.unit).ToList()
                            Case "unit_price"
                                rd = dt.OrderBy(Function(c) c.unit_price).ToList()
                            Case "qty"
                                rd = dt.OrderBy(Function(c) c.qty).ToList()
                            Case "is_reviewed"
                                rd = dt.OrderBy(Function(c) c.is_reviewed).ToList()
                            Case "bonus"
                                rd = dt.OrderBy(Function(c) c.bonus).ToList()
                        End Select
                    End If
                End If

                rds = New ReportDataSource("護理師服務", rd)
                ReportViewer1.LocalReport.DataSources.Add(rds)
        End Select

        Dim param As New ReportParameter("reportName", reportName)
        ReportViewer1.LocalReport.SetParameters(param)

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()

        'pb.Hide()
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

    Private Sub frm個人工獎列印_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class