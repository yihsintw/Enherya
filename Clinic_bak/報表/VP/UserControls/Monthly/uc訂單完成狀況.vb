Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc訂單完成狀況
    Dim pb As New frmLoadingData

    Dim _reportTitle As String = "" ' enuReportTitle

    Private _header_name As String
    Public Property HeaderName() As String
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

        Me._reportTitle = ReportTitle
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        ReportName = "訂單完成狀況"
        pnlEmp.Visible = True
        Dim lst As New List(Of empp010)
        lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = lst
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0

        MainReportFileName = "訂單完成狀況.rdlc"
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

        
        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, MainReportFileName)
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not bwLoadEmp.IsBusy Then
            bwLoadEmp.RunWorkerAsync()
        End If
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


    Dim _empId As String = ""
    Dim _empName As String = ""
    Dim _yr As Integer 
    Dim _mon As Integer 
    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        If cboCreateId.SelectedItem Is Nothing Then
            MessageBox.Show(LangTo("必須先選擇一個處理人員"), LangTo("系統提示"), MessageBoxButtons.OK)
            cboCreateId.Focus()
            Exit Sub
        End If
        _yr = dtpYrMon.Year 
        _mon = dtpYrMon.Month 
        _empId = cboCreateId.Value 
        _empName = cboCreateId.Text

        If Not bwLoad.IsBusy Then
            LoadData()
        End If

    End Sub

    Dim emp_name As String = ""
    Sub LoadData()
        _yr = dtpYrMon.Year
        _mon = dtpYrMon.Month
        _empid = cboCreateId.Value
        _empname = cboCreateId.Text
        
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Dim _saleList As List(Of rssp_VP_MonthlyOrderCompleteStatusResult)
    Public Property SaleList() As List(Of rssp_VP_MonthlyOrderCompleteStatusResult)
        Get
            Return _saleList
        End Get
        Set(ByVal value As List(Of rssp_VP_MonthlyOrderCompleteStatusResult))
            _saleList = value
        End Set
    End Property

    Dim empList As List(Of empp010) = Nothing

    Dim YrProperty As Integer
    Dim MonProperty As Integer

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        saleList = ReportFactory.instance.訂單完成狀況(_yr, _mon, _empid) 
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        

                        ReportName = "訂單完成狀況"
                        rds = New ReportDataSource(ReportName, SaleList)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim rptTitle As String = String.Format("{0} 年 {1} 月 {3}-{2}", _yr, _mon, _empName, ReportName)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", rptTitle)})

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
                        empList.Insert(0, New empp010 With {.AccountFullName = "全部", .emp_id = ""})
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "AccountFullName"
                        cboCreateId.ValueMember = "emp_id"
                        cboCreateId.SelectedIndex = 0
                        'Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
                        'Dim emp = empList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                        'If emp IsNot Nothing Then
                        '    For Each item In cboCreateId.Items
                        '        If item.ListObject Is emp Then
                        '            cboCreateId.SelectedItem = item
                        '            Exit For
                        '        End If
                        '    Next
                        'End If

                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
