Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO

Public Class frm客戶管理列印

    Enum enuReportType
        生日祝賀
        新產品推廣
        肖像權客戶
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
    Private _parameter1 As Object
    Public Property parameter1() As Object
        Get
            Return _parameter1
        End Get
        Set(ByVal value As Object)
            _parameter1 = value
        End Set
    End Property
    Private _parameter2 As Object
    Public Property parameter2() As Object
        Get
            Return _parameter2
        End Get
        Set(ByVal value As Object)
            _parameter2 = value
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

    Sub New(rpt_type As enuReportType)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ReportType = rpt_type
    End Sub

    Sub New(rpt_type As enuReportType, ParamArray param() As Object)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ReportType = rpt_type
        If param.Count > 0 Then
            parameter1 = param(0)
            If param.Count > 1 Then
                parameter2 = param(1)
            End If
        End If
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
            Case enuReportType.生日祝賀
                ReportName = "生日祝賀"
                ReportFileName = "生日祝賀.rdlc"
            Case enuReportType.新產品推廣
                ReportName = "新產品推廣"
                ReportFileName = "新產品推廣.rdlc"
            Case enuReportType.肖像權客戶
                ReportName = "肖像權客戶"
                ReportFileName = "肖像權客戶.rdlc"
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

        Select Case ReportType
            Case enuReportType.生日祝賀
            Case enuReportType.新產品推廣
            Case enuReportType.肖像權客戶
                eResourceName = String.Format("{0}.{1}", proj_name, "療程項目.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("療程項目", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
        End Select
    End Sub

    Dim ReportName As String = ""
    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        LoadData()
    End Sub

    Sub LoadData()
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim lst As New List(Of Object)
        Select Case ReportType
            Case enuReportType.生日祝賀
                ReportName = "生日祝賀"
                rds = New ReportDataSource(ReportName, PrintFactory.客戶管理.生日祝賀.OrderByDescending(Function(c) c.last_order_date).ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)
                Dim param As String = String.Format("{0}月", Convert.ToInt32(parameter1).ToString().PadLeft(2, "0"))
                Dim p As New ReportParameter("mon", param)
                ReportViewer1.LocalReport.SetParameters(p)
            Case enuReportType.新產品推廣
                ReportName = "新產品推廣"
                rds = New ReportDataSource(ReportName, PrintFactory.客戶管理.新產品推廣)
                ReportViewer1.LocalReport.DataSources.Add(rds)
                Dim param As String = String.Format("{0}月", Convert.ToInt32(parameter1).ToString().PadLeft(2, "0"))
                Dim p As New ReportParameter("mon", param)
                ReportViewer1.LocalReport.SetParameters(p)

            Case enuReportType.肖像權客戶
                ReportName = "肖像權客戶"
                'Dim pList = ReportFactory.客戶資訊.dt肖像權客戶
                'Dim custIDs = pList.Select(Function(p) p.cust_id).Distinct()
                Dim rptList = ReportFactory.客戶資訊.dt肖像權客戶H
                'For Each custID In custIDs
                '    Dim cust = pList.FirstOrDefault(Function(p) p.cust_id = custID)
                '    If cust IsNot Nothing Then
                '        rptList.Add(cust)
                '    End If
                'Next
                rds = New ReportDataSource(ReportName, rptList)
                ReportViewer1.LocalReport.DataSources.Add(rds)
                Dim customerCount = rptList.Select(Function(pp) pp.cust_id).Distinct().Count
                Dim title As String = String.Format("肖像權資訊查詢回傳人數:{0}人", customerCount)
                Dim param As New ReportParameter("title", title)
                ReportViewer1.LocalReport.SetParameters(param)

        End Select

        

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
                Case "肖像權客戶D"
                    Dim custID As String = e.Parameters("cust_id").Values(0)
                    Dim lst = ReportFactory.客戶資訊.dt肖像權客戶.Where(Function(p) p.cust_id = custID).ToList()

                    qry = lst.OrderBy(Function(p) p.order_num).ToList()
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


    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Select Case ReportType
            Case enuReportType.生日祝賀

        End Select

    End Sub

    Private Sub frm客戶管理列印_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class