Imports Microsoft.Reporting.WinForms
Imports BeautyDAL
Imports System.ComponentModel

Public Class uc新客諮詢成交率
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
        LoadCOnsultItem()
        ReportName = "新客諮詢成交率"
        MainReportFileName = String.Format("{0}.rdlc", ReportName)
        rbtnNewCustType.Checked = True
        cboConsultItem.SelectedIndex = 0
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

    Dim yyyyMM As String = ""
    Dim _newCustType As String = ""
    Dim _onlineEditor As String = ""
    Dim _searchType As String = "T"
    Dim _consultItem As String = ""
    Sub LoadData()
        If Not bwLoad.IsBusy Then
            yyyyMM = dtpYrMon.GetYyyyMm
            _newCustType = cboNewCustType.Value
            _onlineEditor = cboOnlineEditor.Value
            If rbtnOnlineEditor.Checked Then
                _searchType = "E"
            Else
                _searchType = "T"
            End If
            _consultItem = cboConsultItem.Value
            If _consultItem = "全部" Then
                _consultItem = ""
            End If
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()

        End If

    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim yr As Integer = yyyyMM.Substring(0, 4)
        Dim mon As Integer = yyyyMM.Substring(4, 2)
        e.Result = RptFactory.instance.新客諮詢成交率(yr, mon, _searchType, _newCustType, _onlineEditor, _consultItem)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted

        BeginInvoke(Sub()
                        Dim lst As List(Of rssp_VP_MonthlyNewCustTransactionStatResult) = e.Result
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()

                        rds = New ReportDataSource(ReportName, lst)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim RptHeader As String = String.Format("{0} 年 {1} 月 {2}", dtpYrMon.Year, dtpYrMon.Month, ReportName)
                        If String.IsNullOrEmpty(_onlineEditor) Then
                            _onlineEditor = "全部"
                        End If
                        If String.IsNullOrEmpty(_newCustType) Then
                            _newCustType = "全部"
                        End If
                        If String.IsNullOrEmpty(_consultItem) Then
                            _consultItem = "全部"
                        End If
                        Dim searchCriteria As String = String.Format("({0}, 諮詢項目: {1})", "查詢方式-" & IIf(_searchType = "E", "線上小編: " & _onlineEditor, "新客類型: " & _newCustType), _consultItem)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("SearchCriteria", searchCriteria)})
                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()
                        pb.Hide()
                    End Sub)
    End Sub

    Dim _newCustTypes As New List(Of LookupString)
    Dim _onlineEditors As New List(Of LookupString)
    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        _newCustTypes.Add(New LookupString With {.descr = "全部", .code = ""})
        _onlineEditors.Add(New LookupString With {.descr = "全部", .code = ""})

        Dim lst1 = ScheduleFactory.GetAppointmentNewCustEventTypes
        For Each item In lst1
            _newCustTypes.Add(New LookupString With {.descr = item.EventType, .code = item.EventType})
        Next
        Dim lst2 = ScheduleFactory.GetAppointmentOnlineEditors
        For Each item In lst2
            _onlineEditors.Add(New LookupString With {.descr = item.EditorName, .code = item.EditorName})
        Next
        ConsultItemList = CustInqFactory.Instance.GetInqueryItemList()
        ConsultItemList.Insert(0, New CustomerDailyInqueryItem With {.ItemName = "全部", .SortBy = 0})
    End Sub
    Public Property ConsultItemList As List(Of CustomerDailyInqueryItem)

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboNewCustType.DataSource = _newCustTypes
                        cboNewCustType.DisplayMember = "descr"
                        cboNewCustType.ValueMember = "code"

                        cboOnlineEditor.DataSource = _onlineEditors
                        cboOnlineEditor.DisplayMember = "descr"
                        cboOnlineEditor.ValueMember = "code"

                        cboNewCustType.SelectedIndex = 0
                        cboOnlineEditor.SelectedIndex = 0

                        cboConsultItem.DataSource = ConsultItemList.OrderBy(Function(p) p.SortBy).ToList()
                        cboConsultItem.DisplayMember = "ItemName"
                        cboConsultItem.ValueMember = "ItemName"
                        btnFind.PerformClick()
                    End Sub)
    End Sub

    Private Sub rbtnNewCustType_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnNewCustType.CheckedChanged
        If rbtnNewCustType.Checked Then
            cboNewCustType.SelectedIndex = 0
            cboOnlineEditor.SelectedIndex = 0
        End If
    End Sub

    Private Sub rbtnOnlineEditor_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnOnlineEditor.CheckedChanged
        If rbtnOnlineEditor.Checked Then
            cboNewCustType.SelectedIndex = 0
            cboOnlineEditor.SelectedIndex = 0
        End If
    End Sub

    Private Sub dtpYrMon_MonthSelectChangeCommitted(sender As Object, e As EventArgs) Handles dtpYrMon.MonthSelectChangeCommitted
        LoadCOnsultItem()
    End Sub

    Dim searchYear As Integer, searchMonth As Integer
    Sub LoadCOnsultItem()
        searchYear = dtpYrMon.Year
        searchMonth = dtpYrMon.Month
        If Not bwLoadConsultItem.IsBusy Then
            bwLoadConsultItem.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwLoadConsultItem_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadConsultItem.DoWork
        ConsultItemList = OrderFactory.GetConsultItems(searchYear, searchMonth).OrderBy(Function(p) p.ItemName).ToList()
        ConsultItemList.Insert(0, New CustomerDailyInqueryItem With {.ItemName = "全部", .SortBy = 0})
    End Sub

    Private Sub bwLoadConsultItem_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadConsultItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboConsultItem.DataSource = ConsultItemList
                        cboConsultItem.DisplayMember = "ItemName"
                        cboConsultItem.ValueMember = "ItemName"
                        cboConsultItem.SelectedIndex = 0
                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
