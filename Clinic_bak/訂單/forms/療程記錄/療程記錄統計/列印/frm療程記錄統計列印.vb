Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO

Public Class frm療程記錄統計列印

    Enum enuReportType
        護理師跟診統計
        美容師服務統計
        手術統計表
        光療統計表
        岩盤浴統計表
        微整統計表
        使用耗材統計表
        開刀房分紅當月實收
        麻醉統計表
        檢驗費用統計表
        REDO查詢
        REDO統計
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
    Private _comm_year As Integer
    Public Property comm_year() As Integer
        Get
            Return _comm_year
        End Get
        Set(ByVal value As Integer)
            _comm_year = value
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
    Private _comm_month As Integer
    Public Property comm_month() As Integer
        Get
            Return _comm_month
        End Get
        Set(ByVal value As Integer)
            _comm_month = value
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
            Case enuReportType.護理師跟診統計
                ReportName = "護理師跟診統計"
                ReportFileName = "護理師跟診統計.rdlc"
            Case enuReportType.美容師服務統計
                ReportName = "美容師服務統計"
                ReportFileName = "美容師服務統計.rdlc"
            Case enuReportType.手術統計表
                ReportName = "手術統計表"
                ReportFileName = "手術統計表.rdlc"
            Case enuReportType.光療統計表
                ReportName = ReportType.ToString()
                ReportFileName = String.Format("{0}.rdlc", ReportType.ToString())
            Case enuReportType.岩盤浴統計表
                ReportName = ReportType.ToString()
                ReportFileName = String.Format("{0}.rdlc", ReportType.ToString())
            Case enuReportType.微整統計表
                ReportName = ReportType.ToString()
                ReportFileName = String.Format("{0}.rdlc", ReportType.ToString())
            Case enuReportType.使用耗材統計表
                ReportName = ReportType.ToString()
                ReportFileName = String.Format("{0}.rdlc", ReportType.ToString())
            Case enuReportType.開刀房分紅當月實收
                ReportName = ReportType.ToString()
                ReportFileName = String.Format("{0}.rdlc", ReportType.ToString())
            Case enuReportType.麻醉統計表
                ReportName = ReportType.ToString()
                ReportFileName = String.Format("{0}.rdlc", ReportType.ToString())
            Case enuReportType.檢驗費用統計表
                ReportName = ReportType.ToString()
                ReportFileName = String.Format("{0}.rdlc", ReportType.ToString())
            Case enuReportType.REDO查詢, enuReportType.REDO統計
                ReportName = "REDO"
                ReportFileName = "REDO.rdlc"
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

    Sub LoadData()
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim lst As New List(Of Object)
        Select Case ReportType
            Case enuReportType.護理師跟診統計
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt護理師跟診統計.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.美容師服務統計
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt美容師服務統計.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.手術統計表
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt手術使統計表.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.光療統計表
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt光療統計表.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.岩盤浴統計表
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt岩盤浴統計表.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.微整統計表
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt微整統計表.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)

            Case enuReportType.使用耗材統計表
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt使用耗材統計表.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.開刀房分紅當月實收
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt開刀房分紅當月實收.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.麻醉統計表
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt麻醉統計表.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.檢驗費用統計表
                rds = New ReportDataSource(ReportName, BeautyBase.ReportTables.dt檢驗費用統計表.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 {2}", comm_year, comm_month.ToString("00"), ReportName)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.REDO查詢
                rds = New ReportDataSource("REDO", BeautyBase.ReportTables.dtREDO.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 REDO查詢", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.REDO統計
                rds = New ReportDataSource("REDO", BeautyBase.ReportTables.dtREDO.ToList())
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0} 醫師 REDO統計", emp_name)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
        End Select

        'Dim lst As List(Of rssp_VP_MonthlyProdItemsStatResult) = 'e.Result

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()

        'pb.Hide()
    End Sub

    Dim ReportName As String = ""
    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        'btnFind.PerformClick()
        LoadData()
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

    Private Sub frm總表列印_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class