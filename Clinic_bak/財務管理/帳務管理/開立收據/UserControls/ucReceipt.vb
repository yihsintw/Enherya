Imports Microsoft.Reporting.WinForms

Public Class ucReceipt

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()

        Dim ReportFileName As String = "Receipt.rdlc"
        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = eResource.GetName().Name.ToString()
        Dim eResourceName As String = ""
        Dim rds As ReportDataSource = Nothing

        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf subReportProcessing

        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, ReportFileName)
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
    End Sub

    Dim pb As New frmLoadingData

    Dim MasterList As List(Of heal_master)
    Dim ItemList As List(Of heal_item)
    Dim DetailList As List(Of heal_detail)

    Private _header_name As String
    Public Property headerName() As String
        Get
            Return _header_name
        End Get
        Set(ByVal value As String)
            _header_name = value
        End Set
    End Property

    Private _paymentList As List(Of ord010_payment)
    Public Property PaymentList() As List(Of ord010_payment)
        Get
            Return _paymentList
        End Get
        Set(ByVal value As List(Of ord010_payment))
            _paymentList = value
        End Set
    End Property

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Sub InitLoad()
        Dim systemDate = Factory.ServerDateTime
    End Sub

    Dim ReportName As String = "元和雅醫美診所門診醫療費用收據"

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

    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        'e.Result = RptFactory.instance.手刷單報表(dateFrom, dateEnd, HandSheet, Order)
        Dim order_nums = PaymentList.Select(Function(p) p.order_num).Distinct().ToList()
        For Each order_num In order_nums
            Dim ord = OrderFactory.GetOrderByOrderNum(order_num)
            If ord IsNot Nothing Then
                Dim lst = PaymentList.Where(Function(p) p.order_num = order_num).ToList()
                For Each pay In lst
                    pay.cust_name = ord.cust_name
                    pay.cust_national_id = ord.cust_national_id
                    pay.cust_dob = ord.cust_dob
                    pay.order_date = ord.create_date
                    Select Case ord.cust_gender
                        Case "M"
                            pay.cust_gender = LangTo("男性")
                        Case "F"
                            pay.cust_gender = LangTo("女性")
                        Case Else
                            pay.cust_gender = ord.cust_gender
                    End Select
                    pay.cust_id = ord.cust_id
                Next
            End If
        Next
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        'Dim lst As List(Of rssp_VP_MonthlyHandSheetResult) = e.Result
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()

                        rds = New ReportDataSource("Receipt", PaymentList)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim RptHeader As String = ""
                        Select Case SysInfo.CompanyInfo.store_id
                            Case 1
                                RptHeader = "元和雅整形外科診所"
                            Case 2
                                RptHeader = "高雄元和雅診所"
                            Case 3
                                RptHeader = "元和雅醫美診所"
                            Case Else
                                RptHeader = "*元和雅醫美診所*"
                        End Select
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth
                        Me.ReportViewer1.RefreshReport()

                        pb.Hide()
                    End Sub)
    End Sub
End Class
