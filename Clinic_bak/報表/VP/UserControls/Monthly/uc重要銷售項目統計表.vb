Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc重要銷售項目統計表
    Dim pb = My.Forms.frmLoadingData

    Dim ReportTitle As String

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
        ReportName = ReportTitle
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        Dim svrDate = Factory.ServerDateTime

        dtpYrMon.Year = svrDate.Year
        dtpYrMon.Month = svrDate.Month
        MainReportFileName = String.Format("{0}.rdlc", ReportName) '

        Dim lst As New List(Of LookupString)
        lst.Add(New LookupString With {.descr = "療程", .code = "H"})
        lst.Add(New LookupString With {.descr = "保養品", .code = "P"})
        lst.Insert(0, New LookupString With {.descr = "全部", .code = ""})

        cboItemType.DataSource = lst
        cboItemType.DisplayMember = "descr"
        cboItemType.ValueMember = "code"
        cboItemType.SelectedIndex = 0

        Dim lst1 = New List(Of LookupString)
        lst1.Add(New LookupString With {.descr = "重要銷售項目一", .code = "1"})
        lst1.Add(New LookupString With {.descr = "重要銷售項目二", .code = "2"})
        cboCriticalItem.DataSource = lst1
        cboCriticalItem.DisplayMember = "descr"
        cboCriticalItem.ValueMember = "code"
        cboCriticalItem.SelectedIndex = 0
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

        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, MainReportFileName)
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'InitLoad()
        'btnFind.PerformClick()
        lblEmpName.Visible = False
        cboEmpName.Visible = False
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
        YrMonProperty = dtpYrMon.GetYyyyMm
        ItemTypeProperty = cboItemType.Value
        CriticalItemNoProperty = cboCriticalItem.Value
        CriticalItemProperty = cboCriticalItem.Text
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
        
    End Sub

    Private YrMonProperty As String = ""
    Private ItemTypeProperty As String = ""
    Private CriticalItemProperty As String = ""
    Private CriticalItemNoProperty As Integer = 1
    Dim empList As List(Of empp010) = Nothing
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim Yr As Integer = YrMonProperty.Substring(0, 4)
        Dim Mon As Integer = YrMonProperty.Substring(4, 2)
        Dim item_no As Integer = CriticalItemNoProperty
        Dim lst = RptFactory.instance.重要銷售項目統計表(item_no, Yr, Mon)
        If Not String.IsNullOrEmpty(ItemTypeProperty) Then
            e.Result = lst.Where(Function(p) p.item_type = ItemTypeProperty).ToList
        Else
            e.Result = lst.ToList()
        End If
    End Sub

    Private _rptList As List(Of rssp_VP_MonthlyCriticalItemsResult)
    Public Property RptList() As List(Of rssp_VP_MonthlyCriticalItemsResult)
        Get
            Return _rptList
        End Get
        Set(ByVal value As List(Of rssp_VP_MonthlyCriticalItemsResult))
            _rptList = value
        End Set
    End Property

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        Dim strReportType As String = ""

                        RptList = e.Result
                        rds = New ReportDataSource(ReportName, RptList)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim rptTitle As String = String.Format("{0} 年 {1} 月 {2} 統計表", dtpYrMon.Year, dtpYrMon.Month, CriticalItemProperty)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

                        'ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()

                        Dim EmpList As New List(Of LookupString)
                        Dim tmpList = RptList.Select(Function(p) p.sale_emp_id).ToList.Distinct()
                        For Each emp_id In tmpList
                            If Not EmpList.Where(Function(p) p.code = emp_id).Any Then
                                Dim qry = RptList.Where(Function(p) p.sale_emp_id = emp_id).FirstOrDefault
                                If qry IsNot Nothing Then
                                    EmpList.Add(New LookupString With {.code = qry.sale_emp_id, .descr = qry.sale_emp_name})
                                End If
                            End If
                        Next
                        If EmpList.Count > 0 Then
                            EmpList.Insert(0, New LookupString With {.descr = "全部", .code = ""})
                            cboEmpName.DataSource = EmpList
                            cboEmpName.DisplayMember = "descr"
                            cboEmpName.ValueMember = "code"
                            cboEmpName.SelectedIndex = 0
                            lblEmpName.Visible = True
                            cboEmpName.Visible = True
                        Else
                            lblEmpName.Visible = False
                            cboEmpName.Visible = False
                        End If

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboItemType.DataSource = empList
                        cboItemType.DisplayMember = "emp_name"
                        cboItemType.ValueMember = "emp_id"
                        cboItemType.SelectedIndex = 0
                    End Sub)
    End Sub

    Private Sub ReportViewer1_Load(sender As Object, e As EventArgs) Handles ReportViewer1.Load

    End Sub

    Private Sub cboEmpName_SelectionChanged(sender As Object, e As EventArgs) Handles cboEmpName.SelectionChanged
        If RptList Is Nothing Then
            Exit Sub
        End If
        Dim lst As List(Of rssp_VP_MonthlyCriticalItemsResult)
        Dim emp_id As String = cboEmpName.Value
        If Not String.IsNullOrEmpty(emp_id) Then
            lst = RptList.Where(Function(p) p.sale_emp_id = emp_id).ToList
        Else
            lst = RptList.ToList
        End If
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()
        Dim strReportType As String = ""
        rds = New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim rptTitle As String = String.Format("{0} 年 {1} 月 {2} 統計表", dtpYrMon.Year, dtpYrMon.Month, CriticalItemProperty)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

        'ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth

        Me.ReportViewer1.RefreshReport()
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
