Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc年銷售統計_療程項目
    Enum enuReportTitle
        依分類
        依療程
    End Enum
    Dim pb As New frmLoadingData

    Dim ReportTitle As enuReportTitle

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

    Sub New(ReportTitle As enuReportTitle)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        Me.ReportTitle = ReportTitle
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        Select Case ReportTitle
            Case enuReportTitle.依分類
                ReportName = "年銷售統計依分類"
                pnlEmp.Visible = False
            Case enuReportTitle.依療程
                ReportName = "年銷售統計依療程"
                pnlEmp.Visible = True
                Dim lst As New List(Of empp010)
                lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
                cboCreateId.DataSource = lst
                cboCreateId.DisplayMember = "emp_name"
                cboCreateId.ValueMember = "emp_id"
                cboCreateId.SelectedIndex = 0
        End Select

        MainReportFileName = String.Format("{0}.rdlc", ReportName)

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
        Select Case ReportTitle
            Case enuReportTitle.依分類
                cboCreateId.Visible = False
            Case enuReportTitle.依療程
                bwLoadEmp.RunWorkerAsync()
                cboCreateId.Visible = True
        End Select
        ' btnFind.PerformClick()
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

    Dim heal_no As String = ""
    Dim master_name As String = ""
    Dim create_name As String = ""
    Sub LoadData()
        YrProperty = ucYr.Year
        EmpIdProperty = cboCreateId.Value
        heal_no = cboHealMaster.Value

        If String.IsNullOrEmpty(heal_no) Then
            MessageBox.Show("必須選取一個療程類別", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        master_name = cboHealMaster.Text
        create_name = cboCreateId.Text

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private YrProperty As Integer
    Private EmpIdProperty As String = ""

    Dim empList As List(Of empp010) = Nothing
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Select Case ReportTitle
            Case enuReportTitle.依分類
                e.Result = RptFactory.instance.年銷售統計依分類(YrProperty)
            Case enuReportTitle.依療程
                e.Result = RptFactory.instance.年銷售統計依療程(YrProperty, heal_no, EmpIdProperty)

        End Select

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted

        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        Dim strReportType As String = ""
                        Select Case ReportTitle
                            Case enuReportTitle.依分類
                                strReportType = "依分類"
                                Dim lst As List(Of rssp_VP_YearlySaleStat_v1Result) = e.Result
                                rds = New ReportDataSource(ReportName, lst)
                                ReportViewer1.LocalReport.DataSources.Add(rds)
                                Dim CHART As List(Of rssp_VP_YearlySaleStat_v1Result) = lst.OrderByDescending(Function(p) p.pay_amt).Take(5).ToList
                                rds = New ReportDataSource("CHART", CHART)
                                ReportViewer1.LocalReport.DataSources.Add(rds)
                            Case enuReportTitle.依療程
                                strReportType = "依療程"
                                Dim lst As List(Of rssp_VP_YearlySalesStatByHealResult) = e.Result
                                rds = New ReportDataSource(ReportName, lst)
                                ReportViewer1.LocalReport.DataSources.Add(rds)

                                Dim CHART As List(Of rssp_VP_YearlySalesStatByHealResult) = lst.OrderByDescending(Function(p) p.pay_amt).Take(5).ToList
                                rds = New ReportDataSource("CHART", CHART)
                                ReportViewer1.LocalReport.DataSources.Add(rds)
                        End Select
                        Dim report_type As String = strReportType
                        If report_type = "依療程" Then
                            report_type = "依療程項目"
                        End If
                        Dim tail_message As String = ""
                        tail_message = String.Format("類別: {0}", master_name)
                        If Not String.IsNullOrEmpty(create_name) Then
                            tail_message &= String.Format("(處理人員:{0})", create_name)
                        End If
                        Dim rptTitle As String = String.Format("{0} 年銷售統計({1}) {2}", ucYr.Year, report_type, tail_message)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()
                        pb.Hide()
                    End Sub)
    End Sub

    Dim healMasters As List(Of heal_master)
    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If
        If healMasters Is Nothing Then
            healMasters = Treatment.instance.GetHealMasters()
            For Each item In healMasters
                item.item_name = String.Format("{0} {1}", item.heal_no, item.item_name)
            Next
            healMasters.Insert(0, New heal_master With {.heal_no = "", .item_name = "請選取一個療程類別"})
        End If
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "emp_name"
                        cboCreateId.ValueMember = "emp_id"
                        cboCreateId.SelectedIndex = 0

                        cboHealMaster.DataSource = healMasters
                        cboHealMaster.DisplayMember = "item_name"
                        cboHealMaster.ValueMember = "heal_no"
                        cboHealMaster.SelectedIndex = 0
                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return ucYr
    End Function
End Class
