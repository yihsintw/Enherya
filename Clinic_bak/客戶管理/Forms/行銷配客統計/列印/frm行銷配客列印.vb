Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO

Public Class frm行銷配客列印

    Enum enuReportType
        新客預約檢查
        小編配客統計
        診所配客明細
        配客業績統計
        效益分析
        到店客戶統計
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
            Case enuReportType.到店客戶統計
                ReportName = "到店客戶統計"
                ReportFileName = "到店客戶統計.rdlc"
            Case enuReportType.新客預約檢查
                ReportName = "新客預約檢查"
                ReportFileName = "新客預約檢查.rdlc"
            Case enuReportType.小編配客統計
                ReportName = "小編配客統計"
                ReportFileName = "小編配客統計.rdlc"
            Case enuReportType.診所配客明細
                ReportName = "診所配客明細"
                ReportFileName = "診所配客明細.rdlc"
            Case enuReportType.配客業績統計
                ReportName = "配客業績統計"
                ReportFileName = "配客業績統計.rdlc"
            Case enuReportType.效益分析
                ReportName = "效益分析"
                ReportFileName = "配客效益分析.rdlc"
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

    Public Property ReportSource As Object
    Public Property ReportHeader As String
    Sub LoadData()
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim lst As New List(Of Object)
        Dim reportTitle As String = ""
        Select Case ReportType
            Case enuReportType.到店客戶統計
                Dim ds = ReportTables.dt到店客戶統計
                For Each item In ds
                    If String.IsNullOrEmpty(item.OrderNum) Then
                        item.SalePrice = Nothing
                        item.Payment = Nothing
                    End If
                Next
                ReportName = "到店客戶統計"
                rds = New ReportDataSource(ReportName, ReportSource)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.新客預約檢查
                ReportName = "新客預約檢查"
                rds = New ReportDataSource(ReportName, ReportSource)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.小編配客統計
                ReportName = "小編配客統計"
                rds = New ReportDataSource(ReportName, ReportSource)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.診所配客明細
                ReportName = "診所配客明細"
                rds = New ReportDataSource(ReportName, ReportSource)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.配客業績統計
                ReportName = "配客業績統計"
                rds = New ReportDataSource(ReportName, ReportSource)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.效益分析
                ReportName = "效益分析1"
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt配客效益分析1)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                ReportName = "效益分析2"
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt配客效益分析2)
                ReportViewer1.LocalReport.DataSources.Add(rds)
        End Select

        Dim param As ReportParameter
        param = New ReportParameter("ReportTitle", ReportHeader)
        ReportViewer1.LocalReport.SetParameters(param)
        Select Case ReportType
            Case enuReportType.到店客戶統計
                Dim ds = ReportTables.dt到店客戶統計
                Dim regCount = ds.Select(Function(p) p.CustName).Distinct().ToList().Count
                Dim hasOrderCount = ds.Where(Function(p) Not String.IsNullOrEmpty(p.OrderNum)).Select(Function(p) p.CustName).Distinct().ToList().Count
                Dim noOrderCount = ds.Where(Function(p) String.IsNullOrEmpty(p.OrderNum)).Select(Function(p) p.CustName).Distinct().ToList().Count

                Dim percHasOrder = IIf(regCount > 0, Math.Round(hasOrderCount / regCount, 2), 0)
                Dim percNoOrder = IIf(regCount > 0, Math.Round(noOrderCount / regCount, 2), 0)
                param = New ReportParameter("RegCount", String.Format("{0} 人", regCount))
                ReportViewer1.LocalReport.SetParameters(param)
                param = New ReportParameter("HasOrderCount", String.Format("{0} 人({1:0%})", hasOrderCount, percHasOrder))
                ReportViewer1.LocalReport.SetParameters(param)
                param = New ReportParameter("NoOrderCount", String.Format("{0} 人({1:0%})", noOrderCount, percNoOrder))
                ReportViewer1.LocalReport.SetParameters(param)
        End Select


        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()

        'pb.Hide()
    End Sub

    Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    Sub subReportProcessing(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)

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

    Private Sub Frm行銷配客列印_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class