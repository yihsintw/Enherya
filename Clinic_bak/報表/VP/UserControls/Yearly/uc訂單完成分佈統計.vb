Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc訂單完成分佈統計
    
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

        ReportTitle = "訂單完成分佈統計"
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
                ReportName = "訂單完成分佈統計"
                pnlEmp.Visible = True
                Dim lst As New List(Of empp010)
                lst.Add(New empp010 With {.emp_id = "", .emp_name = "全部"})
                cboCreateId.DataSource = lst
                cboCreateId.DisplayMember = "emp_name"
                cboCreateId.ValueMember = "emp_id"
                cboCreateId.SelectedIndex = 0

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
        bwLoadEmp.RunWorkerAsync()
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
        _yrProperty = ucYr.Year
        _empIdProperty = cboCreateId.Value
        _empNameProperty = cboCreateId.Text
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private _yrProperty As Integer
    Private _empIdProperty As String = ""
    Private _empNameProperty As String = ""

    Dim empList As List(Of empp010) = Nothing
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        e.Result = RptFactory.instance.訂單完成分佈統計(_yrProperty, _empIdProperty)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        Dim lst As List(Of rssp_VP_YearlyOrderCompleteStatResult) = e.Result
                        rds = New ReportDataSource(ReportName, lst)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim dt As New DataTable
                        dt.Columns.Add(New DataColumn With {.ColumnName = "SalePrice", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "PayM", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "PayM1", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "PayM2", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "PayM3", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "PayM4", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "PayM5", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "TotalPayM", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "Completion", .DataType = GetType(Integer)})
                        dt.Columns.Add(New DataColumn With {.ColumnName = "MonthPayment", .DataType = GetType(Integer)})

                        Dim dr = dt.NewRow
                        Dim totalSalePrice = lst.Where(Function(p) p.item = "訂單金額" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dr("SalePrice") = totalSalePrice
                        dr("PayM") = lst.Where(Function(p) p.item = "實收M" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dr("PayM1") = lst.Where(Function(p) p.item = "實收M+1" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dr("PayM2") = lst.Where(Function(p) p.item = "實收M+2" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dr("PayM3") = lst.Where(Function(p) p.item = "實收M+3" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dr("PayM4") = lst.Where(Function(p) p.item = "實收M+4" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dr("PayM5") = lst.Where(Function(p) p.item = "實收M+5" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        Dim totalPayM = lst.Where(Function(p) p.item = "實收金額" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dr("TotalPayM") = totalPayM
                        dr("Completion") = IIf(totalSalePrice > 0, totalPayM / totalSalePrice, 0)
                        dr("MonthPayment") = lst.Where(Function(p) p.item = "當月實收" AndAlso p.mon <= 12).Sum(Function(p) p.val)
                        dt.Rows.Add(dr)
                        rds = New ReportDataSource("訂單完成率總表", dt)
                        ReportViewer1.LocalReport.DataSources.Add(rds)


                        ReportViewer1.LocalReport.DataSources.Add(rds)
                        Dim rptTitle As String = String.Format("{0} 年訂單完成分佈統計({1})", _yrProperty, _empNameProperty)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        Me.ReportViewer1.RefreshReport()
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
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "emp_name"
                        cboCreateId.ValueMember = "emp_id"
                        cboCreateId.SelectedIndex = 0
                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return ucYr
    End Function
End Class
