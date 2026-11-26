Imports Microsoft.Reporting.WinForms
Imports BeautyDAL
Imports System.ComponentModel

Public Class uc新客諮詢統計表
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
        dtpYrMon.Year = DateTime.Today.Year
        dtpYrMon.Month = DateTime.Today.Month
        ReportName = "新客諮詢統計表"
        MainReportFileName = String.Format("{0}.rdlc", ReportName)

        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If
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
        cboEmpName.SelectedIndex = 0
        btnFind.PerformClick()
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
        If Not YrProperty.HasValue Then
            LoadData()
        ElseIf YrProperty <> dtpYrMon.Year OrElse MonProperty <> dtpYrMon.Month Then
            LoadData()
        Else
            If DataList IsNot Nothing Then
                ReLoadReport()
            Else
                LoadData()
            End If

        End If
    End Sub

    Private _YrProperty As Integer?
    Public Property YrProperty() As Integer?
        Get
            Return _YrProperty
        End Get
        Set(ByVal value As Integer?)
            _YrProperty = value
        End Set
    End Property
    Private _MonProperty As Integer?
    Public Property MonProperty() As Integer?
        Get
            Return _MonProperty
        End Get
        Set(ByVal value As Integer?)
            _MonProperty = value
        End Set
    End Property

    Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            Dim dic As New Dictionary(Of String, Object)
            dic.Add("yyyymm", dtpYrMon.GetYyyyMm)
            bwLoad.RunWorkerAsync(dic)
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim YrMon As String = dic("yyyymm")
        e.Result = RptFactory.instance.新客諮詢統計表(YrMon)
    End Sub

    Function GetConsultantList(lst As List(Of rssp_VP_MonthlyNewCustStat1Result)) As List(Of LookupString)
        Dim consultantList = lst.Select(Function(p) p.consultant).Distinct().ToList
        Dim cList As New List(Of LookupString)
        For Each item In consultantList
            cList.Add(New LookupString With {.descr = item, .code = item})
        Next
        cList.Insert(0, New LookupString() With {.descr = "全部", .code = ""})
        Return cList
    End Function

    Private _DataList As List(Of rssp_VP_MonthlyNewCustStat1Result)
    Public Property DataList() As List(Of rssp_VP_MonthlyNewCustStat1Result)
        Get
            Return _DataList
        End Get
        Set(ByVal value As List(Of rssp_VP_MonthlyNewCustStat1Result))
            _DataList = value
        End Set
    End Property

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        DataList = e.Result
        BeginInvoke(Sub()
                        YrProperty = dtpYrMon.Year
                        MonProperty = dtpYrMon.Month

                        Dim clist = GetConsultantList(DataList)
                        cboEmpName.DataSource = clist
                        cboEmpName.DisplayMember = "descr"
                        cboEmpName.ValueMember = "code"
                        cboEmpName.SelectedIndex = 0



                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()

                        rds = New ReportDataSource(ReportName, DataList)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim RptHeader As String = String.Format("{0} 年 {1} 月 {2}", dtpYrMon.Year, dtpYrMon.Month, ReportName)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()
                        pb.Hide()

                        ReLoadReport()
                    End Sub)
    End Sub

    Function GetSourceList(lst As List(Of rssp_VP_MonthlyNewCustStat1Result)) As List(Of LookupString)
        Dim srcList = lst.Select(Function(p) p.source_from).Distinct().ToList
        Dim cList As New List(Of LookupString)
        For Each item In srcList
            cList.Add(New LookupString With {.descr = item, .code = item})
        Next
        cList.Insert(0, New LookupString() With {.descr = "全部", .code = "ALL"})
        Return cList
    End Function

    Dim empList As List(Of empp010) = Nothing
    Dim newCustTypes As List(Of LookupString)
    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees.OrderBy(Function(p) p.emp_name).ToList
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If
    End Sub

    Private Sub cboEmpName_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboEmpName.SelectionChangeCommitted
        'ReLoadReport()
    End Sub

    Sub ReLoadReport()
        Dim consultant As String = cboEmpName.Value
        Dim source_from As String = (cbxNewCustType.Value & "").ToString().Trim()

        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()
        Dim lst = DataList
        If Not String.IsNullOrEmpty(consultant) OrElse Not String.IsNullOrEmpty(source_from) Then
            lst = DataList.Where(Function(p) (consultant = "" OrElse p.consultant = consultant) _
                                     AndAlso (String.IsNullOrEmpty(source_from) OrElse (p.source_from & "").Trim() = source_from)).ToList
        End If
        rds = New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim RptHeader As String = String.Format("{0} 年 {1} 月 {2}", dtpYrMon.Year, dtpYrMon.Month, ReportName)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth

        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub cbxSource_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxNewCustType.SelectionChangeCommitted
        'ReLoadReport()
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        Dim lst = ScheduleFactory.GetAppointmentNewCustEventTypes
        newCustTypes = New List(Of LookupString)
        newCustTypes.Add(New LookupString With {.descr = "全部", .code = ""})
        For Each item In lst
            newCustTypes.Add(New LookupString With {.descr = item.EventType, .code = item.EventType})
        Next
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        cbxNewCustType.DataSource = newCustTypes
                        cbxNewCustType.DisplayMember = "descr"
                        cbxNewCustType.ValueMember = "code"
                        cbxNewCustType.SelectedIndex = 0
                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
