Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc當日實收明細
    Enum enuFormName
        ucRevenue_State
    End Enum
    Dim pb As New frmLoadingData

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

        InitLoad()
        LoadReportDefinition()
    End Sub
    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        Dim svrDate As Date = Factory.ServerDateTime
        'dtpRec.Value = svrDate

        ReportName = "當日實收明細"
        MainReportFileName = String.Format("{0}.rdlc", ReportName)

        Dim lst As New List(Of empp010)
        lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = lst
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0


        Dim priorDate As Date = svrDate.AddDays(-1)
        If priorDate.DayOfWeek = 0 Then
            priorDate = priorDate.AddDays(-1)
        End If

        Dim priorDate2 As Date = priorDate.AddDays(-1)
        If priorDate2.DayOfWeek = 0 Then
            priorDate2 = priorDate2.AddDays(-1)
        End If


        Dim dateList As New List(Of LookupString)
        dateList.Add(New LookupString With {.descr = svrDate.ToString("yyyy年MM月dd日"), .code = svrDate})
        dateList.Add(New LookupString With {.descr = priorDate.ToString("yyyy年MM月dd日"), .code = priorDate})
        dateList.Add(New LookupString With {.descr = priorDate2.ToString("yyyy年MM月dd日"), .code = priorDate2})
        cboRec.DataSource = dateList
        cboRec.DisplayMember = "descr"
        cboRec.ValueMember = "code"
        cboRec.SelectedIndex = 0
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
        btnFind.PerformClick()
        'If Not bwLoadEmp.IsBusy Then
        '    bwLoadEmp.RunWorkerAsync()
        'End If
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
        LoadData()
    End Sub

    Dim OrderDate As Date? = Nothing
    Sub LoadData()
        If Not OrderDate.HasValue OrElse (OrderDate.HasValue AndAlso OrderDate.Value <> cboRec.Value) Then
            OrderDate = cboRec.Value
            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If
        Else
            LoadReport()
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim DateRec = OrderDate.Value
        reports = RptFactory.instance.當日實收明細(DateRec)
    End Sub

    Sub LoadEmpCombo()
        empList = New List(Of empp010)
        If reports IsNot Nothing Then
            Dim lst = (From l In reports Select l.create_id, l.create_name).ToList().Distinct()
            For Each e In lst
                empList.Add(New empp010 With {.emp_id = e.create_id, .emp_name = e.create_name})
            Next
        End If

        empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = empList
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0
    End Sub

    Sub RefreshReport()
        Dim lst = reports
        If Not String.IsNullOrEmpty(cboCreateId.Value) Then
            Dim createId As String = cboCreateId.Value
            lst = lst.Where(Function(p) p.create_id = createId).ToList()
        End If
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        rds = New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim dte As Date = OrderDate
        Dim RptHeader As String = String.Format("{0} {1}" & vbCrLf & SysInfo.BranchFullName, dte.ToString("yyyy 年 M 月 d 日"), "銷貨收入明細")
        Dim Creator As String = CurrentUser.instance.LoginInfo.emp_name
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("Creator", Creator)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth

        Me.ReportViewer1.RefreshReport()
    End Sub

    Sub LoadReport()
        LoadEmpCombo()
        RefreshReport()

    End Sub

    Dim reports As List(Of rssp_VP_DailyIncomeReportResult) = Nothing

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadReport()
                        pb.Hide()
                    End Sub)
    End Sub

    Dim empList As List(Of empp010) = Nothing
    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "emp_name"
                        cboCreateId.ValueMember = "emp_id"
                        cboCreateId.SelectedIndex = 0
                    End Sub)
    End Sub

    Private Sub cboCreateId_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboCreateId.SelectionChangeCommitted
        RefreshReport()
    End Sub

End Class
