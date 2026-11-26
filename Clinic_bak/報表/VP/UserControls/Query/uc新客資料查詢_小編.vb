Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc新客資料查詢_小編

    Dim pb As New frmLoadingData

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

    Dim ReportTitle As String = ""
    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ReportTitle = "新客再下單統計"
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        ReportName = "新客資料查詢_小編"
        pnlEmp.Visible = True
        Dim lst As New List(Of empp010)
        lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = lst
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0

        MainReportFileName = String.Format("{0}.rdlc", ReportName)
        Dim svrDate = Factory.ServerDateTime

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
        'bwLoadEmp.RunWorkerAsync()
        cboCreateId.Visible = True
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


    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

    Sub LoadData()
        If Not bwLoad.IsBusy Then
            _dateFrom = dtpYrMon.DateFrom
            _dateEnd = dtpYrMon.dateEnd
            _empIdProperty = cboCreateId.Value
            _empNameProperty = cboCreateId.Text
            _onlyFrequenterOrder = chkOnlyFrequenterOrder.Checked
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If

    End Sub

    Private _yrProperty As Integer
    Private _empIdProperty As String = ""
    Private _empNameProperty As String = ""
    Private _onlyFrequenterOrder As Boolean = False

    Dim empList As List(Of empp010) = Nothing
    Dim newCustSearchList As List(Of rssp_VP_NewCustSearch_EditorResult)
    'Dim _dateFrom As Date, _dateEnd As Date
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        newCustSearchList = RptFactory.instance.新客資料查詢_小編(_dateFrom, _dateEnd)
    End Sub

    Sub LoadReport()
        Dim lst As New List(Of LookupString)
        Dim editorList = newCustSearchList.Where(Function(p) p.FromEditorName & "" <> "").Select(Function(p) p.FromEditorName).Distinct().ToList()
        For Each item In editorList
            lst.Add(New LookupString() With {.descr = item, .code = item})
        Next
        lst.Insert(0, New LookupString() With {.descr = "全部", .code = "ALL"})
        cboCreateId.DataSource = lst
        cboCreateId.DisplayMember = "descr"
        cboCreateId.ValueMember = "code"
        cboCreateId.SelectedIndex = 0

        cboCreateId.Enabled = True

        RefreshReport()

    End Sub

    Sub RefreshReport()
        Dim editorName = cboCreateId.Value

        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()
        Dim lst As List(Of rssp_VP_NewCustSearch_EditorResult) = newCustSearchList
        If editorName <> "ALL" Then
            lst = lst.Where(Function(p) p.FromEditorName = editorName).ToList()
        End If
        If _onlyFrequenterOrder Then
            lst = lst.Where(Function(p) p.TotalFrequenterOrder > 0).ToList()
        End If

        rds = New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim rptTitle As String = String.Format("新客資料查詢(小編) {0}-{1} ({2})", _dateFrom.ToString("yyyy/MM/dd"), _dateEnd.ToString("yyyy/MM/dd"), _empNameProperty)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

        Dim totalCustomer As Integer = lst.Select(Function(p) p.cust_id).Distinct().ToList.Count
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("TotalCustomer", totalCustomer)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth

        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadReport()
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
                        'Dim empId = CurrentUser.instance.LoginInfo.emp_id
                        'cboCreateId.DataSource = empList
                        'cboCreateId.DisplayMember = "emp_name"
                        'cboCreateId.ValueMember = "emp_id"

                        'cboCreateId.SelectedIndex = 0

                    End Sub)
    End Sub

    Private Sub chkOnlyFrequenterOrder_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub cboCreateId_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboCreateId.SelectionChangeCommitted
        RefreshReport()
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
