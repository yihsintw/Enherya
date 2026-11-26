Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc手刷單報表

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

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Sub InitLoad()
        Dim systemDate = Factory.ServerDateTime

        cboHandSheet.SelectedIndex = 0
        cboOrder.SelectedIndex = 0
    End Sub

    Dim ReportName As String = "手刷單報表"
    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()

        Dim ReportFileName As String = String.Format("{0}.rdlc", ReportName)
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

        btnFind.PerformClick()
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
        Dim dic As New Dictionary(Of String, Object)
        Dim dateFrom As Nullable(Of Date) = ucYM.DateFrom
        Dim dateEnd As Nullable(Of Date) = ucYM.dateEnd
        Dim HandSheet As String = cboHandSheet.Value
        Dim Order As String = cboOrder.Value
        dic.Add("dateFrom", dateFrom)
        dic.Add("dateEnd", dateEnd)
        dic.Add("HandSheet", HandSheet)
        dic.Add("Order", Order)

        pb.ShowLoadingBar()

        bwLoad.RunWorkerAsync(dic)
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim dateFrom As Nullable(Of Date) = dic("dateFrom")
        Dim dateEnd As Nullable(Of Date) = dic("dateEnd")
        Dim HandSheet As String = dic("HandSheet")
        Dim Order As String = dic("Order")

        e.Result = RptFactory.instance.手刷單報表(dateFrom, dateEnd, HandSheet, Order)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Dim lst As List(Of rssp_VP_MonthlyHandSheetResult) = e.Result
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()

                        rds = New ReportDataSource(ReportName, lst)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim RptHeader As String = String.Format("{0}-{1} {2}", ucYM.DateFrom.ToString("yyyy/MM/dd"), ucYM.dateEnd.ToString("yyyy/MM/dd"), ReportName)
                        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth
                        Me.ReportViewer1.RefreshReport()

                        pb.Hide()
                    End Sub)
    End Sub


    Private Sub bwLoadMaster_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadMaster.DoWork
        MasterList = Treatment.instance.GetHealMasters
        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        ItemList = Treatment.instance.GetHealItems
        'ItemList.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        DetailList = Treatment.instance.GetHealDetails
        'DetailList.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return ucYM
    End Function
End Class
