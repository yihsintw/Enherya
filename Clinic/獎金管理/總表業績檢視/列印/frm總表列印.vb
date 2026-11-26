Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO

Public Class frm總表列印

    Enum enuReportType
        業績總表
        業績總表_權重
        轉介_電腦
        轉介_修正
        重要銷售項目_1
        重要銷售項目_2
        個人淨業績
        個人淨業績_權重
        店經理業績
        所有人員績效統計
        當月轉介發放
        當月轉介待發放
        當月轉介客訴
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
            Case enuReportType.業績總表
                ReportName = "業績總表"
                'ReportFileName = "業績獎金總表.rdlc"
                ReportFileName = "業績總表.rdlc"
            Case enuReportType.業績總表_權重
                ReportName = "業績總表"
                ReportFileName = "業績總表.rdlc"
            Case enuReportType.轉介_修正
                ReportName = "轉介(修正)"
                ReportFileName = "轉介_電腦修正.rdlc"
            Case enuReportType.轉介_電腦
                ReportName = "轉介(電腦)"
                ReportFileName = "轉介_電腦.rdlc"
            Case enuReportType.重要銷售項目_1
                ReportName = "重要銷售項目 (1)"
                ReportFileName = "重要銷售項目1.rdlc"
            Case enuReportType.重要銷售項目_2
                ReportName = "重要銷售項目 (2)"
                ReportFileName = "重要銷售項目2.rdlc"
            Case enuReportType.個人淨業績
                ReportName = "個人淨業績"
                ReportFileName = "個人淨業績.rdlc"
            Case enuReportType.個人淨業績_權重
                ReportName = "個人淨業績"
                ReportFileName = "個人淨業績_權重.rdlc"
            Case enuReportType.店經理業績
                ReportName = "店經理業績"
                ReportFileName = "店經理業績.rdlc"
            Case enuReportType.所有人員績效統計
                ReportName = "所有人員績效統計"
                ReportFileName = "所有人員績效統計.rdlc"
            Case enuReportType.當月轉介發放
                ReportName = "當月轉介發放"
                ReportFileName = "當月轉介發放.rdlc"
            Case enuReportType.當月轉介客訴
                ReportName = "當月轉介客訴"
                ReportFileName = "當月轉介客訴.rdlc"
            Case enuReportType.當月轉介待發放
                ReportName = "當月轉介待發放"
                ReportFileName = "當月轉介待發放.rdlc"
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
            Case enuReportType.業績總表
                ReportName = "業績總表"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt業績總表)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 業績總表", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.業績總表_權重
                ReportName = "業績總表"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt業績總表_權重)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 業績總表(權重)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.轉介_電腦
                ReportName = "轉介電腦"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt轉介電腦)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.轉介_修正
                ReportName = "轉介修正"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt轉介修正)
                ReportViewer1.LocalReport.DataSources.Add(rds)
                ReportName = "轉介修正個人"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt轉介修正個人)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.重要銷售項目_1
                ReportName = "重要銷售項目"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt重要銷售項目1)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.重要銷售項目_2
                ReportName = "重要銷售項目"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt重要銷售項目2)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.個人淨業績
                ReportName = "個人淨業績"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt個人淨業績)
                Dim parapValue As String = String.Format("{0}年{1}月 {2} 個人淨業績", comm_year, comm_month.ToString("00"), emp_name)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.個人淨業績_權重
                ReportName = "個人淨業績"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt個人淨業績_權重)
                Dim parapValue As String = String.Format("{0}年{1}月 {2} 個人淨業績(權重)", comm_year, comm_month.ToString("00"), emp_name)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
                ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.店經理業績
                ReportName = "店經理業績"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt店經理業績)
                ReportViewer1.LocalReport.DataSources.Add(rds)
                ReportName = "店經理業績1"
                Dim rds1 = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt店經理業績1)
                ReportViewer1.LocalReport.DataSources.Add(rds1)

                Dim parapValue As String = String.Format("{0}年{1}月 {2} 店經理業績", comm_year, comm_month.ToString("00"), emp_name)
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.所有人員績效統計
                ReportName = "所有人員績效統計"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt所有人員績效統計)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 所有人員績效統計", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.當月轉介發放
                ReportName = "當月轉介發放"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt轉介發放清單)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 當月轉介發放", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.當月轉介客訴
                ReportName = "當月轉介客訴"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt轉介發放客訴清單)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 當月轉介客訴", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.當月轉介待發放
                ReportName = "當月轉介待發放"
                rds = New ReportDataSource(ReportName, ReportFactory.業績獎金總表.dt轉介發放清單)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 當月轉介待發放", comm_year, comm_month.ToString("00"))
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

    Private Sub frm總表列印_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class