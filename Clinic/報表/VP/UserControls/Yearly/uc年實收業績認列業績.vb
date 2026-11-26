Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class Uc年實收業績認列業績

    Dim pb As New frmLoadingData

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
    Public Property DateFrom() As Date
        Get
            Return _dateFrom
        End Get
        Set(ByVal value As Date)
            _dateFrom = value
        End Set
    End Property

    Private _dateEnd As Date
    Public Property DateEnd() As Date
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
    'Sub InitLoad()
    '    Select Case ReportTitle
    '        Case enuReportTitle.依分類
    '            ReportName = "月銷售統計依分類"
    '            pnlEmp.Visible = False
    '        Case enuReportTitle.依療程
    '            ReportName = "月銷售統計依療程"
    '            pnlEmp.Visible = True
    '            Dim lst As New List(Of empp010)
    '            lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
    '            cboCreateId.DataSource = lst
    '            cboCreateId.DisplayMember = "emp_name"
    '            cboCreateId.ValueMember = "emp_id"
    '            cboCreateId.SelectedIndex = 0
    '    End Select

    '    MainReportFileName = String.Format("{0}.rdlc", ReportName)
    '    txtYear.Text = DateTime.Today.Year
    'End Sub

    Sub LoadReportDefinition()
        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = eResource.GetName().Name.ToString()
        Dim eResourceName As String = ""
        Dim rds As ReportDataSource = Nothing

        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubReportProcessing

        'Header
        'eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
        'ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        '子報表
        'eResourceName = String.Format("{0}.{1}", proj_name, "未付清訂單明細.rdlc")
        'ReportViewer1.LocalReport.LoadSubreportDefinition("rptRevenueState_Period", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        MainReportFileName = "年實收業績認列業績.rdlc"
        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, MainReportFileName)
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim intYear = DateTime.Today.Year

        InitLoad()
        If Not bwLoadEmp.IsBusy Then
            bwLoadEmp.RunWorkerAsync(intYear)
        End If
    End Sub

    Dim dtDetail As List(Of CommDetail)
    Dim dtReport As List(Of CommReport)

    Class CommDetail
        Private _position As String
        Public Property Position() As String
            Get
                Return _position
            End Get
            Set(ByVal value As String)
                _position = value
            End Set
        End Property
        Private _emp_id As String
        Public Property Emp_id() As String
            Get
                Return _emp_id
            End Get
            Set(ByVal value As String)
                _emp_id = value
            End Set
        End Property
        Private _emp_name As String
        Public Property Emp_name() As String
            Get
                Return _emp_name
            End Get
            Set(ByVal value As String)
                _emp_name = value
            End Set
        End Property
        Private _amt_ind_total As Integer
        Public Property Amt_ind_total() As Integer
            Get
                Return _amt_ind_total
            End Get
            Set(ByVal value As Integer)
                _amt_ind_total = value
            End Set
        End Property
        Private _amt_aft_ord As Integer
        Public Property Amt_aft_ord() As Integer
            Get
                Return _amt_aft_ord
            End Get
            Set(ByVal value As Integer)
                _amt_aft_ord = value
            End Set
        End Property
        Private _amt_aft_item As Integer
        Public Property Amt_aft_item() As Integer
            Get
                Return _amt_aft_item
            End Get
            Set(ByVal value As Integer)
                _amt_aft_item = value
            End Set
        End Property
        Private _amt_aft As Integer
        Public Property Amt_aft() As Integer
            Get
                Return _amt_aft
            End Get
            Set(ByVal value As Integer)
                _amt_aft = value
            End Set
        End Property
        Private _yr As Integer
        Public Property Yr() As Integer
            Get
                Return _yr
            End Get
            Set(ByVal value As Integer)
                _yr = value
            End Set
        End Property
        Private _mon As Integer
        Public Property Mon() As Integer
            Get
                Return _mon
            End Get
            Set(ByVal value As Integer)
                _mon = value
            End Set
        End Property
    End Class
    Class CommReport
        Private _yr As Integer
        Public Property Yr() As Integer
            Get
                Return _yr
            End Get
            Set(ByVal value As Integer)
                _yr = value
            End Set
        End Property
        Private _mon As Integer
        Public Property Mon() As Integer
            Get
                Return _mon
            End Get
            Set(ByVal value As Integer)
                _mon = value
            End Set
        End Property
        Private _comm_type As String
        Public Property Comm_type() As String
            Get
                Return _comm_type
            End Get
            Set(ByVal value As String)
                _comm_type = value
            End Set
        End Property
        Private _amount As Integer
        Public Property Amount() As Integer
            Get
                Return _amount
            End Get
            Set(ByVal value As Integer)
                _amount = value
            End Set
        End Property
    End Class
    Sub InitLoad()
        dtDetail = New List(Of CommDetail)
        dtReport = New List(Of CommReport)
    End Sub

    Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    Sub SubReportProcessing(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        'Dim dt As DataTable = Nothing
        'Dim pn() As String = {"@docnum"}
        'Dim dbt() As System.Data.SqlDbType = {SqlDbType.Int}
        'Dim pv() As Object = {_docnum}
        Dim db As New BeautyDAL.BeautyDCDataContext(strConn)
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
                        CType(qry(0), BeautyDAL.company).report_name = HeaderName
                    End If
            End Select
            Dim rds As ReportDataSource = New ReportDataSource(sourceName, qry)
            e.DataSources.Add(rds)
        Next

    End Sub


    Private Sub BtnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        LoadReport()
    End Sub
    Dim empInst As empp010 = Nothing
    Sub LoadReport()
        Dim intYear As Integer = ucYr.Year


        If Not bwLoad.IsBusy Then
            empInst = Nothing
            If cboCreateId.SelectedIndex > -1 Then
                Dim emp_id = cboCreateId.Value
                If Not String.IsNullOrEmpty(emp_id) Then
                    empInst = cboCreateId.SelectedItem.ListObject
                End If

                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync(intYear)
            End If
        End If
    End Sub



    Private YearProperty As Integer?
    Private EmpIdProperty As String = ""

    Dim ManagerList As List(Of comm_manager)
    Dim ConsultantList As List(Of comm_consultant)
    Dim empList As List(Of empp010) = Nothing

    Private Sub BwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        LoadCommission(e.Argument)
    End Sub

    Public Event UpdateMessage(msg As String)
    Sub LoadCommission(intYear As Integer)
        If Not YearProperty.HasValue OrElse (YearProperty.HasValue AndAlso YearProperty.Value <> intYear) Then
            YearProperty = intYear

            Dim yr As Integer, mon As Integer
            yr = YearProperty.Value
            Dim pComm As Commission.Base.PersonalCommission = Nothing
            dtDetail.Clear()
            For i As Integer = 1 To 12
                mon = i
                Dim msg As String = String.Format("載入 {0} 年 {1} 月資料中...", yr, mon)
                RaiseEvent UpdateMessage(msg)
                pComm = New Commission.Base.PersonalCommission(yr, mon) With {
                    .comm_month = mon
                }
                SaleList = pComm.GetSummSaleList
                LoadData(yr, mon)
            Next
        End If
    End Sub

    Sub OnUpdateMessage(msg As String) Handles Me.UpdateMessage
        BeginInvoke(Sub()
                        pb.ShowLoadingBar(msg)
                    End Sub)

    End Sub


    Public Sub LoadData(yr As Integer, mon As Integer)
        Dim percManager As Double = 0
        Dim percConsultant As Double = 0
        Dim qryConfig = ConfigList.Where(Function(p) p.comm_type = "SM").FirstOrDefault
        If qryConfig IsNot Nothing Then
            If Not qryConfig.perc1.HasValue Then
                qryConfig.perc1 = 0
            End If
            Dim dblPerc = qryConfig.perc1 / 100
            percManager = dblPerc
        End If

        Dim amt_aft_ord As Integer = SaleList.Where(Function(p) p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
        Dim amt_aft_item As Integer = SaleList.Where(Function(p) p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
        Dim amt_aft_adj As Integer = SaleList.Where(Function(p) p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
        Dim total_op_adj As Integer = SaleList.Where(Function(p) p.op_adj.HasValue).Select(Function(p) p.op_adj.Value).ToList.Sum
        Dim amt_aft_total As Integer = amt_aft_item + amt_aft_adj + total_op_adj

        Dim amt_aft_tsf As Integer = SaleList.Where(Function(p) p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
        Dim amt_final = amt_aft_total - amt_aft_tsf

        'Dim amt_critical_item1 = CriticalItemList1.Where(Function(p) p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
        'Dim amt_critical_item2 = CriticalItemList2.Where(Function(p) p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum

        Dim EnableTsfSetting As Boolean = False
        Dim sys_TotalTsf As Integer = 0

        '諮詢師
        Dim ConsultList = SaleList.Where(Function(p) p.position = "諮詢師").ToList
        Dim ConsultEmps = (From emp In ConsultList Select emp.emp_id, emp.emp_name).ToList.Distinct
        For Each item In ConsultEmps
            Dim dc = item
            Dim emp_id = dc.emp_id
            Dim emp_name = dc.emp_name
            Dim is_manager As Boolean = False
            If ManagerList.Where(Function(p) p.emp_id = emp_id).Any Then
                is_manager = True
            End If
            Dim qryConsultant = ConsultantList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
            percConsultant = 0
            If qryConsultant IsNot Nothing Then
                percConsultant = qryConsultant.perc / 100
            End If
            amt_aft_ord = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
            amt_aft_item = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
            amt_aft_adj = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
            Dim op_adj = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.op_adj.HasValue).Select(Function(p) p.op_adj.Value).ToList.Sum
            Dim amt_aft = amt_aft_item + amt_aft_adj + op_adj

            amt_aft_tsf = ConsultList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
            'If EnableTsfSetting Then
            '    Dim qryIndTsf = IndTransferList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
            '    If qryIndTsf IsNot Nothing Then
            '        amt_aft_tsf = qryIndTsf.amount
            '    End If
            'End If

            'amt_critical_item1 = CriticalItemList1.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
            'amt_critical_item2 = CriticalItemList2.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
            'Dim amt_cash = CashList.Where(Function(p) p.emp_id = emp_id AndAlso p.ind_shared_cash.HasValue).Select(Function(p) p.ind_shared_cash).ToList.Sum
            'Dim amt_ind_tsf = TransferList.Where(Function(p) p.referral_id = emp_id AndAlso p.amount_referral.HasValue).Select(Function(p) p.amount_referral).ToList.Sum
            'If Not amt_cash.HasValue Then
            '    amt_cash = 0
            'End If
            'If Not amt_ind_tsf.HasValue Then
            '    amt_ind_tsf = 0
            'End If

            Dim amt_perf = Math.Round(amt_final * percConsultant, 0)
            'Dim amt_ind_total = amt_perf + amt_cash + amt_ind_tsf

            Dim dtr As New CommDetail
            dtDetail.Add(dtr)
            dtr.Position = "諮詢師"
            dtr.Emp_id = emp_id
            dtr.Emp_name = emp_name
            dtr.Amt_aft_ord = amt_aft_ord
            dtr.Amt_aft_item = amt_aft_item
            dtr.Amt_aft = amt_aft
            dtr.Yr = yr
            dtr.Mon = mon
        Next


        '醫美師
        Dim BeautyList = SaleList.Where(Function(p) p.position = "醫美師").ToList
        Dim BeautyEmps = (From emp In BeautyList Select emp.emp_id, emp.emp_name).ToList.Distinct
        For Each item In BeautyEmps
            Dim dc = item
            Dim emp_id = dc.emp_id
            Dim emp_name = dc.emp_name
            amt_aft_ord = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
            amt_aft_item = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
            amt_aft_adj = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
            Dim op_adj = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.op_adj.HasValue).Select(Function(p) p.op_adj).ToList.Sum
            Dim amt_aft = amt_aft_item + amt_aft_adj + op_adj

            amt_aft_tsf = BeautyList.Where(Function(p) p.emp_id = emp_id AndAlso p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum

            'amt_critical_item1 = CriticalItemList1.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum
            'amt_critical_item2 = CriticalItemList2.Where(Function(p) p.sale_emp_id = emp_id AndAlso p.amount_aft_item.HasValue).Select(Function(p) p.amount_aft_item).ToList.Sum

            'Dim amt_cash = CashList.Where(Function(p) p.emp_id = emp_id AndAlso p.ind_shared_cash.HasValue).Select(Function(p) p.ind_shared_cash).ToList.Sum
            'Dim amt_ind_tsf = TransferList.Where(Function(p) p.referral_id = emp_id AndAlso p.amount_referral.HasValue).Select(Function(p) p.amount_referral).ToList.Sum
            If EnableTsfSetting Then
                'Dim qryIndTsf = IndTransferList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                'If qryIndTsf IsNot Nothing Then
                '    amt_aft_tsf = qryIndTsf.amount
                'End If
            End If

            'If Not amt_cash.HasValue Then
            '    amt_cash = 0
            'End If
            'If Not amt_ind_tsf.HasValue Then
            '    amt_ind_tsf = 0
            'End If

            'Dim perc_perf = GetBonusPerc(amt_aft_total)
            'Dim amt_perf = Math.Round(perc_perf * amt_aft_total, 0)

            'Dim amt_ind_total = amt_perf + amt_cash + amt_ind_tsf

            Dim dtr As New CommDetail
            dtDetail.Add(dtr)
            dtr.Position = "醫美師"
            dtr.Emp_id = emp_id
            dtr.Emp_name = emp_name
            dtr.Amt_aft_ord = amt_aft_ord
            dtr.Amt_aft_item = amt_aft_item
            dtr.Amt_aft = amt_aft
            dtr.Yr = yr
            dtr.Mon = mon
        Next

        '經理
        For Each item In ManagerList
            Dim dc As comm_manager = item
            Dim amt_perf = Math.Round(amt_final * percManager, 0)

            Dim dtr As New CommDetail
            dtDetail.Add(dtr)
            dtr.Position = "經理"
            dtr.Emp_id = dc.emp_id
            dtr.Emp_name = dc.emp_name
            dtr.Yr = yr
            dtr.Mon = mon
        Next
    End Sub


    Private Sub BwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        Dim strReportType As String = ""

                        dtReport.Clear()
                        Dim emp_id As String = cboCreateId.Value
                        For i As Integer = 1 To 12
                            Dim idx As Integer = i
                            Dim aft_ord As Integer = 0
                            Dim aft_item As Integer = 0
                            If String.IsNullOrEmpty(emp_id) Then
                                aft_ord = dtDetail.Where(Function(p) p.Mon = idx).Sum(Function(p) p.Amt_aft_ord)
                                aft_item = dtDetail.Where(Function(p) p.Mon = idx).Sum(Function(p) p.Amt_aft_item)
                            Else
                                aft_ord = dtDetail.Where(Function(p) p.Mon = idx AndAlso p.Emp_id = emp_id).Sum(Function(p) p.Amt_aft_ord)
                                aft_item = dtDetail.Where(Function(p) p.Mon = idx AndAlso p.Emp_id = emp_id).Sum(Function(p) p.Amt_aft_item)
                            End If

                            Dim rpt As New CommReport With {
                                .Yr = YearProperty,
                                .Mon = i,
                                .Comm_type = LangTo("分攤收款分配"),
                                .Amount = aft_ord
                            }
                            dtReport.Add(rpt)

                            rpt = New CommReport With {
                                .Yr = YearProperty,
                                .Mon = i,
                                .Comm_type = LangTo("認列業績"),
                                .Amount = aft_item
                            }
                            dtReport.Add(rpt)
                        Next


                        ReportName = "年實收業績認列業績"
                        rds = New ReportDataSource(ReportName, dtReport)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        'Dim CHART = dtReport
                        'rds = New ReportDataSource("CHART", CHART)
                        'ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim emp_name As String = ""
                        If cboCreateId.SelectedItem IsNot Nothing Then
                            If cboCreateId.SelectedIndex = 0 Then
                                emp_name = cboCreateId.Text
                            Else
                                emp_name = CType(cboCreateId.SelectedItem.ListObject, empp010).emp_name
                            End If
                        End If

                        Dim rptTitle As String = String.Format("{0} 年 實收業績/認列業績(業務)-{1}", ucYr.Year, emp_name)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()
                        pb.Hide()
                    End Sub)
    End Sub

    Private _pComm As Commission.Base.PersonalCommission
    Public Property PComm() As Commission.Base.PersonalCommission
        Get
            Return _pComm
        End Get
        Set(ByVal value As Commission.Base.PersonalCommission)
            _pComm = value
        End Set
    End Property
    Dim SaleList As List(Of sp_getComm_SummSaleResult)
    Dim ConfigList As List(Of comm_config)
    Dim BonusConfigList As List(Of comm_sale_bonus_config)

    Private Sub BwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        empList = BeautyBase.Emp.GetEmployeesBySalePerfPosition()
        empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部", .AccountFullName = "全部"})

        Dim pComm = New Commission.Base.PersonalCommission(DateTime.Today.Year, DateTime.Today.Month)
        ConfigList = pComm.GetConfigList
        BonusConfigList = pComm.GetBonusConfigList
        ManagerList = pComm.GetManagerList
        ConsultantList = pComm.GetConsultantList

        'LoadCommission(e.Argument)
    End Sub

    Private Sub BwLoadEmp_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "AccountFullName"
                        cboCreateId.Value = "emp_id"
                        cboCreateId.SelectedIndex = 0
                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return ucYr
    End Function
End Class
