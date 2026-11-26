Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc當月實收明細_來自小編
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
        ReportName = "當月實收明細"
        MainReportFileName = String.Format("{0}.rdlc", ReportName)

        Dim lst As New List(Of empp010)
        lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = lst
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0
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
        bwLoadEmp.RunWorkerAsync()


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
        LoadData()
    End Sub

    Sub LoadData()
        pb.ShowLoadingBar()
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("yyyymm", dtpYrMon.GetYyyyMm)
        dic.Add("create_id", cboCreateId.Value)
        dic.Add("editor", cboEditor.Value)
        bwLoad.RunWorkerAsync(dic)
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim YrMon As String = dic("yyyymm")
        Dim CreateId As String = dic("create_id")
        Dim editor As String = dic("editor") & ""
        Dim lst = RptFactory.instance.當月實收明細(YrMon, CreateId)
        If editor = "ALL" Then
            lst = lst.Where(Function(p) _
                                Not String.IsNullOrEmpty(p.OrderShared) _
                                AndAlso p.OrderShared.Split(",").Where(Function(p1) _
                                                                   editors.Contains(p1)).Any
                                                                   ).ToList()
        Else
            If Not String.IsNullOrEmpty(editor) Then
                lst = lst.Where(Function(p) p.OrderShared.Split(",").Contains(editor)).ToList
            Else
                lst = lst.Where(Function(p) Not String.IsNullOrEmpty(p.OrderShared) _
                                    AndAlso p.OrderShared.Split(",").Contains(editor)).ToList
            End If

        End If
        e.Result = lst
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Dim lst As List(Of rssp_VP_MonthlyIncomeReportResult) = e.Result
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        ReportName = "當月實收明細"
                        rds = New ReportDataSource(ReportName, lst)
                        ReportViewer1.LocalReport.DataSources.Add(rds)
                        ReportName = "當月實收明細(來自小編)"

                        Dim RptHeader As String = String.Format("{0} 年 {1} 月 {2}", dtpYrMon.Year, dtpYrMon.Month, ReportName)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()
                        pb.Hide()
                    End Sub)
    End Sub

    Dim empList As List(Of empp010) = Nothing
    Dim editorList As List(Of AppointmentOnlineEditor) = Nothing
    Dim editors As List(Of String)
    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If

        If editorList Is Nothing Then
            editorList = ScheduleFactory.GetOnlineEditors()
            For Each item In editorList
                item.EditorName = String.Format("{0}-{1}", item.EditorName, item.EmpName)
            Next
            editors = editorList.Where(Function(p) Not String.IsNullOrEmpty(Trim(p.EmpId & ""))).Select(Function(p) p.EmpId).ToList()
            editorList.Insert(0, New AppointmentOnlineEditor With {.EmpId = "ALL", .EditorName = "全部"})

        End If
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "emp_name"
                        cboCreateId.ValueMember = "emp_id"
                        cboCreateId.SelectedIndex = 0

                        cboEditor.DataSource = editorList
                        cboEditor.DisplayMember = "EditorName"
                        cboEditor.ValueMember = "EmpId"
                        cboEditor.SelectedIndex = 0

                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
