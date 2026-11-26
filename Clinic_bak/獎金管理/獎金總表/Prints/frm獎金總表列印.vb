Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO

Public Class frm獎金總表列印

    Enum enuReportType
        業績獎金
        轉介獎金
        工作獎金
        醫師獎金
        盟鑫
        映華
        媛緹美
        元和雅國際
        至真
        爵寶
        台北
        高雄
        台南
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
            Case enuReportType.業績獎金
                ReportName = "獎金總表_業績獎金"
                'ReportFileName = "業績獎金總表.rdlc"
                ReportFileName = "獎金總表_業績獎金.rdlc"
            Case enuReportType.轉介獎金
                ReportName = "轉介獎金"
                ReportFileName = "獎金總表_轉介獎金.rdlc"
            Case enuReportType.工作獎金
                ReportName = "獎金總表_工作獎金"
                ReportFileName = "獎金總表_工作獎金.rdlc"
            Case enuReportType.醫師獎金
                ReportName = "獎金總表_醫師獎金"
                ReportFileName = "獎金總表_醫師獎金.rdlc"
            Case enuReportType.盟鑫
                ReportName = "獎金總表_盟鑫"
                ReportFileName = "獎金總表_盟鑫.rdlc"
            Case enuReportType.映華, enuReportType.媛緹美, enuReportType.至真, enuReportType.爵寶, enuReportType.元和雅國際, enuReportType.台北, enuReportType.高雄, enuReportType.台南
                ReportName = "獎金總表_All"
                ReportFileName = "獎金總表_All.rdlc"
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
            Case enuReportType.業績獎金
                ReportName = "獎金總表_業績獎金"
                If ReportFactory.獎金總表.dt業績獎金 IsNot Nothing Then
                    rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt業績獎金)
                ElseIf ReportFactory.獎金總表.dt業績獎金_ov IsNot Nothing Then
                    rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt業績獎金_ov)
                End If

                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 業績獎金", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)

                'rds = New ReportDataSource("業績總表明細", ReportFactory.業績獎金總表.dt業績總表明細)
                'ReportViewer1.LocalReport.DataSources.Add(rds)
            Case enuReportType.轉介獎金
                ReportName = "獎金總表_轉介獎金"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt轉介獎金)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 轉介獎金", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.工作獎金
                ReportName = "獎金總表_工作獎金"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt工作獎金)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 工作獎金", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.醫師獎金
                ReportName = "獎金總表_醫師獎金"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt醫師獎金)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 醫師獎金", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.盟鑫
                ReportName = "獎金總表_盟鑫"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt盟鑫)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(盟鑫)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.映華
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt映華)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(映華)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.媛緹美
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt媛緹美)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(媛緹美)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.至真
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dtZhiZhen)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(至真)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.爵寶
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dtJueBao)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(爵寶)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.元和雅國際
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt元和雅國際)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(元和雅國際)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.台北
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt台北)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(元和雅整形外科-台北)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.高雄
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt高雄)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(高雄元和雅)", comm_year, comm_month.ToString("00"))
                Dim para As New ReportParameter("Title", parapValue)
                ReportViewer1.LocalReport.SetParameters(para)
            Case enuReportType.台南
                ReportName = "獎金總表_All"
                rds = New ReportDataSource(ReportName, ReportFactory.獎金總表.dt台南)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim parapValue As String = String.Format("{0}年{1}月 員工獎金(元和雅醫美-台南)", comm_year, comm_month.ToString("00"))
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