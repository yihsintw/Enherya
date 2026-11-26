Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO

Public Class frm個績列印

    Enum enuReportType
        收現
        轉介
        績效
        績效_權重
        操作
        重要銷售項目_1
        重要銷售項目_2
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

    Dim pb As New frmLoadingData

    Dim MasterList As List(Of heal_master)
    Dim ItemList As List(Of heal_item)
    Dim DetailList As List(Of heal_detail)

    Private _header_name As String
    Public Property headerName() As String
        Get
            Return _header_name
        End Get
        Set(ByVal value As String)
            _header_name = value
        End Set
    End Property

    Public Property TrialCal As Boolean = False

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

    Sub InitLoad()
        Select Case ReportType
            Case enuReportType.收現
                ReportName = "業績收現"
                ReportFileName = "收現.rdlc"
            Case enuReportType.轉介
                ReportName = "業績轉介"
                ReportFileName = "轉介.rdlc"
            Case enuReportType.績效
                ReportName = "業績績效"
                ReportFileName = "績效.rdlc"
            Case enuReportType.績效_權重
                ReportName = "業績績效(權重)"
                ReportFileName = "績效.rdlc"
            Case enuReportType.操作

            Case enuReportType.重要銷售項目_1
                ReportName = "重要銷售項目 (1)"
                ReportFileName = "p重要銷售項目1.rdlc"
            Case enuReportType.重要銷售項目_2
                ReportName = "重要銷售項目 (2)"
                ReportFileName = "p重要銷售項目2.rdlc"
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

    Dim ReportName As String = ""
    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        'btnFind.PerformClick()
        LoadData()
    End Sub

    Sub LoadData()
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim lst As New List(Of Object)
        Select Case ReportType
            Case enuReportType.收現
                ReportName = "業績收現"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金個表.dt收現)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.轉介
                ReportName = "業績轉介"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金個表.dt轉介)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.績效
                ReportName = "業績績效"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金個表.dt績效)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.績效_權重
                ReportName = "業績績效(權重)"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金個表.dt績效_權重)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.操作

            Case enuReportType.重要銷售項目_1
                ReportName = "重要銷售項目"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金個表.dt重要銷售項目_1)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.重要銷售項目_2
                ReportName = "重要銷售項目"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金個表.dt重要銷售項目_2)
                ReportViewer1.LocalReport.DataSources.Add(rds)
        End Select

        Dim param As ReportParameter
        If ReportType = enuReportType.績效 AndAlso TrialCal Then
            param = New ReportParameter("emp_name", String.Format("{0}" & vbCrLf & "(此為個人績效試算, 尚未排除[未審核]及[未入帳]結果)", emp_name))
        ElseIf ReportType = enuReportType.績效_權重 AndAlso TrialCal Then
            param = New ReportParameter("emp_name", String.Format("{0}" & vbCrLf & "(此為個人績效試算, 尚未排除[未審核]及[未入帳]結果)", emp_name))

        Else
            param = New ReportParameter("emp_name", emp_name)
        End If

        '此為個人績效試算結果, 尚未排除[未審核]及[未入帳]
        ReportViewer1.LocalReport.SetParameters(param)

        'Dim lst As List(Of rssp_VP_MonthlyProdItemsStatResult) = 'e.Result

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
        Dim db As New BeautyDAL.BeautyDCDataContext(strConn)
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
End Class