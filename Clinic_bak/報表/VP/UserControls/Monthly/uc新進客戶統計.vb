Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc新進客戶統計
    'Enum enuReportTitle
    '    依分類
    '    依療程
    'End Enum
    Dim pb As New frmLoadingData

    Dim ReportTitle As String = "" ' enuReportTitle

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

    Sub New(ReportTitle As String)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        Me.ReportTitle = ReportTitle
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        ReportName = "新進客戶統計"
        pnlEmp.Visible = True

        MainReportFileName = "新進客戶統計.rdlc"
        dtpYrMon.Year = DateTime.Today.Year
        dtpYrMon.Month = DateTime.Today.Month
    End Sub

    Sub LoadReportDefinition()
        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = eResource.GetName().Name.ToString()
        Dim eResourceName As String = ""
        Dim rds As ReportDataSource = Nothing

        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf subReportProcessing

        'Header
        'eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
        'ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '子報表
        'eResourceName = String.Format("{0}.{1}", proj_name, "未付清訂單明細.rdlc")
        'ReportViewer1.LocalReport.LoadSubreportDefinition("rptRevenueState_Period", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, MainReportFileName)
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

    Dim bolFromEditor As Boolean = False
    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        bolFromEditor = chkFromEditor.Checked
        If Not bwLoad.IsBusy Then
            LoadData()
        End If

    End Sub

    Dim emp_name As String = ""
    Sub LoadData()
        YrProperty = dtpYrMon.Year
        MonProperty = dtpYrMon.Month
        bolFromEditor = chkFromEditor.Checked

        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private YrMonProperty As String = ""
    Private EmpIdProperty As String = ""

    Dim _saleList As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result)
    Public Property saleList() As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result)
        Get
            Return _saleList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result))
            _saleList = value
        End Set
    End Property

    Dim empList As List(Of empp010) = Nothing

    Dim YrProperty As Integer
    Dim MonProperty As Integer

    Public Property NewCreatedCustomers As List(Of rssp_VP_MonthlyNewCreatedCustStatResult)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        NewCreatedCustomers = CommFactory.GetNewCreatedCustomers(YrProperty, MonProperty)
        If bolFromEditor Then
            NewCreatedCustomers = NewCreatedCustomers.Where(Function(p) Not String.IsNullOrEmpty(p.FromEditorName)).ToList()
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()




                        ReportName = "新進客戶統計"
                        rds = New ReportDataSource(ReportName, NewCreatedCustomers)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim rptTitle As String = String.Format("{0} 年 {1} 月新進客戶統計", dtpYrMon.Year, dtpYrMon.Month)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("TotalCount", NewCreatedCustomers.Count)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetEmployeesBySalePerfPosition()
        End If
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()

                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
