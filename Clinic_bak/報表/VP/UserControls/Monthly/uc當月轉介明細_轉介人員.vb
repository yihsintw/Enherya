Imports Microsoft.Reporting.WinForms
Imports BeautyDAL
Imports System.ComponentModel

Public Class uc當月轉介明細_轉介人員
    Dim pb = My.Forms.frmLoadingData

    Dim ReportTitle As String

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
        MainReportFileName = "當月轉介明細-轉介人員.rdlc"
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
        'btnFind.PerformClick()

        'btnFind.Enabled = False
        'If Not bwLoadEmp.IsBusy()
        '    bwLoadEmp.RunWorkerAsync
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

    Dim _referral As String = ""
    Sub LoadData()
        YrMonProperty = dtpYrMon.GetYyyyMm
        _referral = txtReferralName.Text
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
        dim lst  = RptFactory.instance.當月轉介明細(Yr, Mon)
        e.Result = lst.Where(Function(p) p.referral_name.Contains(_referral)).ToList()
    End Sub

    Private _rptList As List(Of rssp_VP_MonthlyTransferResult)
    Public Property RptList() As List(Of rssp_VP_MonthlyTransferResult)
        Get
            Return _rptList
        End Get
        Set(ByVal value As List(Of rssp_VP_MonthlyTransferResult))
            _rptList = value
        End Set
    End Property

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        Dim strReportType As String = ""

                        RptList = e.Result
                        RptList = RptList.OrderBy(Function(p) p.payment_date).ToList
                        'Select Case cboReferral.Value
                        '    Case "收款日期"
                        '        RptList = RptList.OrderBy(Function(p) p.payment_date).ToList
                        '    Case Else
                        '        RptList = RptList.OrderBy(Function(p) p.referral_name).ToList
                        'End Select

                        rds = New ReportDataSource("當月轉介明細", RptList)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim rptTitle As String = String.Format("{0} 年 {1} 月 {2}", dtpYrMon.Year, dtpYrMon.Month, ReportName)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

                        'ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
        End If
    End Sub

    Private Sub ReportViewer1_Load(sender As Object, e As EventArgs) Handles ReportViewer1.Load

    End Sub

    Private Sub cboSorting_SelectionChangeCommitted(sender As Object, e As EventArgs) 
        'If RptList Is Nothing Then
        '    Exit Sub
        'End If
        'Dim lst As List(Of rssp_VP_MonthlyTransferResult)
        'Select Case cboReferral.Value
        '    Case "收款日期"
        '        lst = RptList.OrderBy(Function(p) p.payment_date).ToList
        '    Case Else
        '        lst = RptList.ToList.OrderBy(Function(p) p.referral_name).ToList
        'End Select

        'Dim rds As ReportDataSource = Nothing
        'ReportViewer1.LocalReport.DataSources.Clear()
        'Dim strReportType As String = ""
        'rds = New ReportDataSource(ReportName, lst)
        'ReportViewer1.LocalReport.DataSources.Add(rds)

        'Dim rptTitle As String = String.Format("{0} 年 {1} 月 {2}", dtpYrMon.Year, dtpYrMon.Month, ReportName)
        'ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

        ''ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        'ReportViewer1.ZoomMode = ZoomMode.PageWidth

        'Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        'cboReferral.DataSource = empList
                        'cboReferral.DisplayMember = "emp_name"
                        'cboReferral.ValueMember = "emp_id"
                        'If empList.Count > 0 Then
                        '    btnFind.Enabled = True
                        '    cboReferral.SelectedIndex = 0
                        'End If
                    End Sub)
    End Sub

    Private Sub txtReferralName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtReferralName.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnFind.PerformClick()
        End Select
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
