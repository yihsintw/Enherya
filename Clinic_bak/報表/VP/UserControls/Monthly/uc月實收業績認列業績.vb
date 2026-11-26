Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc月實收業績認列業績
    'Enum enuReportTitle
    '    依分類
    '    依療程
    'End Enum
    Dim pb As New frmLoadingData

    Dim ReportTitle As String = "" ' enuReportTitle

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
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        ReportName = "月實收業績/認列業績(業務)"
        pnlEmp.Visible = True
        Dim lst As New List(Of empp010)
        lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = lst
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0

        MainReportFileName = "月實收業績認列業績.rdlc"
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


    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        If cboCreateId.SelectedItem Is Nothing Then
            MessageBox.Show(LangTo("必須先選擇一個處理人員"), LangTo("系統提示"), MessageBoxButtons.OK)
            cboCreateId.Focus()
            Exit Sub
        End If
        If Not bwLoad.IsBusy Then
            LoadData()
        End If

    End Sub

    Dim emp_name As String = ""
    Sub LoadData()
        YrProperty = dtpYrMon.Year
        MonProperty = dtpYrMon.Month
        EmpIdProperty = cboCreateId.Value
        Dim emp As empp010 = cboCreateId.SelectedItem.ListObject
        emp_name = emp.emp_name
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private YrMonProperty As String = ""
    Private EmpIdProperty As String = ""

    Dim _saleList As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result)
    Public Property saleList() As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result)
        Get
            Return _saleList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result))
            _saleList = value
        End Set
    End Property

    Dim empList As List(Of empp010) = Nothing

    Dim YrProperty As Integer
    Dim MonProperty As Integer

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        saleList = CommFactory.GetCommSale_v1(EmpIdProperty, YrProperty, MonProperty)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()


                        Dim dt As New DataTable
                        dt.Columns.Add(New DataColumn("payment_date", GetType(Date)))
                        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
                        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
                        dt.Columns.Add(New DataColumn("reviewed", GetType(Boolean)))
                        dt.Columns.Add(New DataColumn("booked", GetType(Boolean)))
                        dt.Columns.Add(New DataColumn("ord_sale", GetType(Integer)))
                        dt.Columns.Add(New DataColumn("payment", GetType(Integer)))
                        dt.Columns.Add(New DataColumn("perc_ord", GetType(Double)))
                        dt.Columns.Add(New DataColumn("shared_payment", GetType(Integer)))
                        dt.Columns.Add(New DataColumn("amt_aft_ord", GetType(Integer)))
                        dt.Columns.Add(New DataColumn("amt_aft_item", GetType(Integer)))
                        dt.Columns.Add(New DataColumn("referral_name", GetType(String)))
                        dt.Columns.Add(New DataColumn("amt_aft_tsf", GetType(Integer)))
                        dt.Columns.Add(New DataColumn("amt_aft_adj", GetType(Integer)))
                        dt.Columns.Add(New DataColumn("op_adj", GetType(Integer)))

                        Dim strPosition As String = ""
                        Dim PositionList As List(Of sec_Position) = Factory.GetPositions
                        Dim 醫美師ID As Integer = PositionList.Where(Function(p) p.position = "醫美師").FirstOrDefault.position_id
                        Dim 諮詢師ID As Integer = PositionList.Where(Function(p) p.position = "諮詢師").FirstOrDefault.position_id

                        Dim consultantBonus As Integer = 0
                        Dim beautyBonus As Integer = 0
                        Dim intTotalCount As Integer = saleList.Count

                        Dim strBType As String = ""
                        Dim lstSumm = (From l In saleList Select l.payment_date, l.order_num, l.cust_name, l.ord_sale, l.payment, l.perc_ord, l.referral_name).ToList().Distinct()

                        Dim idx As Integer
                        For i As Integer = 0 To lstSumm.Count - 1
                            idx = i
                            Dim dtr As DataRow = dt.Rows.Add

                            With lstSumm(i)
                                Dim referral_name As String = .referral_name & ""
                                dtr("payment_date") = .payment_date
                                dtr("cust_name") = .cust_name
                                dtr("order_num") = .order_num
                                '審核
                                If Not saleList.Where(Function(p) p.order_num = .order_num AndAlso Not (p.is_reviewed.HasValue AndAlso p.is_reviewed = True)).Any Then
                                    dtr("reviewed") = True
                                Else
                                    dtr("reviewed") = False
                                End If

                                '入帳
                                If Not saleList.Where(Function(p) p.order_num = .order_num AndAlso p.booked = False).Any Then
                                    dtr("booked") = True
                                Else
                                    dtr("booked") = False
                                End If
                                dtr("ord_sale") = .ord_sale
                                dtr("payment") = .payment
                                dtr("perc_ord") = .perc_ord

                                Dim shared_payment = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                                dtr("shared_payment") = shared_payment

                                Dim amt_aft_ord = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
                                dtr("amt_aft_ord") = amt_aft_ord

                                Dim amt_aft_item = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
                                dtr("amt_aft_item") = amt_aft_item
                                dtr("referral_name") = referral_name

                                Dim amt_aft_tsf = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
                                dtr("amt_aft_tsf") = amt_aft_tsf

                                Dim amt_aft_adj = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
                                dtr("amt_aft_adj") = amt_aft_adj

                                Dim op_adj = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.op_adj).ToList.Sum
                                dtr("op_adj") = op_adj
                            End With
                        Next

                        Dim lst = dt

                        ReportName = "業績績效"
                        rds = New ReportDataSource(ReportName, lst)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim rptTitle As String = String.Format("{0} 年 {1} 月實收業績/認列業績(業務)-{2}", dtpYrMon.Year, dtpYrMon.Month, emp_name)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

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
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "AccountFullName"
                        cboCreateId.ValueMember = "emp_id"
                        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
                        Dim emp = empList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                        If emp IsNot Nothing Then
                            For Each item In cboCreateId.Items
                                If item.ListObject Is emp Then
                                    cboCreateId.SelectedItem = item
                                    Exit For
                                End If
                            Next
                        End If
                        If cboCreateId.SelectedIndex < 0 Then
                            cboCreateId.SelectedIndex = 0
                        End If
                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
