Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc客戶資料銷毀單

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

    Public BirthMonth As String = Nothing

    Dim _LastDate As Date?
    Public Property LastDate As Date?
        Get
            Return _LastDate
        End Get
        Set(value As Date?)
            _LastDate = value
            isChanged = True
        End Set
    End Property

    Dim ReportTitle As String = ""
    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ReportTitle = "客戶資料保留期限查詢"
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        ReportName = "客戶資料保留期限查詢"
        pnlEmp.Visible = True
        cboBirthMonth.SelectedIndex = 0
        cboSorting.SelectedIndex = 0

        dtpLastDate.Value = DateTime.Today.AddYears(-7)
        MainReportFileName = String.Format("{0}.rdlc", ReportName)

        Dim ucCustInfoDisposed As New uc客戶資料銷毀記錄()
        ucCustInfoDisposed.Dock = DockStyle.Fill
        pnlCustInfoDisposed.Controls.Add(ucCustInfoDisposed)

        AddHandler ucCustInfoDisposed.OnUpdateSuccess, Sub(sender As List(Of sp_CustInfoRetQryResult))
                                                           'isChanged = True
                                                           'custInfoRetQry = custInfoRetQry.Where(Function(p) Not p.doc_disposed).ToList()

                                                           'btnFind_Click(btnFind, Nothing)
                                                           'Dim uc As uc客戶資料銷毀記錄 = pnlCustInfoDisposed.Controls(0)
                                                           'uc.LoadData(custInfoRetQry)

                                                           custInfoRetQry = sender
                                                           LoadReport()
                                                       End Sub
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


        If chkDisplayByBirthMonth.Checked Then
            MainReportFileName = String.Format("{0}-生日月份分類.rdlc", ReportName)
        Else
            MainReportFileName = String.Format("{0}.rdlc", ReportName)
        End If
        '主報表
        eResourceName = String.Format("{0}.{1}", proj_name, MainReportFileName)
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        bwLoadEmp.RunWorkerAsync()

    End Sub

    Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    Sub subReportProcessing(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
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

    Dim isChanged As Boolean = False
    Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            If isChanged Then

                bwLoad.RunWorkerAsync()
            Else
                LoadReport()
            End If
        End If

    End Sub

    Private _onlyFrequenterOrder As Boolean = False

    Dim empList As List(Of empp010) = Nothing

    Dim custInfoRetQry As List(Of sp_CustInfoRetQryResult)
    'Dim _dateFrom As Date, _dateEnd As Date
    Dim intMonth As Integer? = Nothing


    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        'If Not String.IsNullOrEmpty(BirthMonth) Then
        '    intMonth = CType(BirthMonth, Integer)
        'Else
        '    intMonth = Nothing
        'End If

        custInfoRetQry = RptFactory.instance.uc客戶資料保留期限查詢(_LastDate, intMonth)
        custInfoRetQry = custInfoRetQry.OrderBy(Function(f) f.cust_name).OrderBy(Function(f) f.birth_month).ToList()
        Dim uc As uc客戶資料銷毀記錄 = pnlCustInfoDisposed.Controls(0)
        uc.LoadData(custInfoRetQry)
    End Sub

    Sub LoadReport()


        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        BirthMonth = cboBirthMonth.Value
        Dim lst As List(Of sp_CustInfoRetQryResult) = custInfoRetQry.ToList() '.OrderBy(Function(p) p.cust_name).OrderBy(Function(f) f.birth_month).ToList()

        Dim sortingType As String = cboSorting.Value
        Select Case sortingType
            Case "retention_period"
                lst = lst.OrderBy(Function(p) p.retention_period).OrderBy(Function(f) f.birth_month).ToList()
            Case "cust_name"
                lst = lst.OrderBy(Function(p) p.cust_name).OrderBy(Function(f) f.birth_month).ToList()
            Case Else
                lst = lst.OrderBy(Function(f) f.birth_month).ToList()
        End Select

        intMonth = Nothing
        If Not String.IsNullOrEmpty(BirthMonth) Then
            intMonth = BirthMonth
            lst = lst.Where(Function(p) p.birth_month = intMonth.Value).ToList()
        End If


        Dim _index As Integer = 0
        For Each item In lst
            _index += 1
            item.LineNum = _index
        Next

        rds = New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim rptTitle As String = String.Format("客戶資料保留期限查詢-最後資料日: {0})", LastDate.Value.ToString("yyyy/MM/dd"))
        If intMonth.HasValue Then
            rptTitle = rptTitle & String.Format("-客戶生日: {0}月", intMonth.Value)
        End If
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth

        Me.ReportViewer1.RefreshReport()

        isChanged = False

        pb.Hide()


    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadReport()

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




                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function

    Private Sub dtpLastDate_TextChanged(sender As Object, e As EventArgs) Handles dtpLastDate.TextChanged
        LastDate = dtpLastDate.Value
    End Sub

    Private Sub chkDisplayByBirthMonth_CheckStateChanged(sender As Object, e As EventArgs) Handles chkDisplayByBirthMonth.CheckStateChanged
        LoadReportDefinition()
    End Sub
End Class
