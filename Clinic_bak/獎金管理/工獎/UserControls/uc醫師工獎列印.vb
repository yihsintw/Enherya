Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc醫師工獎列印

    Dim pb As New frmLoadingData
    Public DoctorList As New List(Of LookupString)
    Public YearProperty As Integer?
    Public MonthProperty As Integer?
    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Sub InitLoad()
        Dim ServerDateTime = Factory.ServerDateTime
        ReportName = "醫師工獎"
        DoctorList = cbxDoctor.DataSource
        If DoctorList Is Nothing Then
            DoctorList = New List(Of LookupString)
            Dim blankItem As New LookupString With {.code = "", .descr = "請選擇"}
            DoctorList.Add(blankItem)
            cbxDoctor.DataSource = DoctorList
            cbxDoctor.DisplayMember = "code"
            cbxDoctor.ValueMember = "descr"
        End If
        If DoctorList.Count > 0 Then
            cbxDoctor.SelectedIndex = 0
        End If

        Dim svrDate = Factory.ServerDateTime
        YearProperty = svrDate.Year
        MonthProperty = svrDate.Month
    End Sub

    Public Sub SetYearMonth(yr As Integer, mon As Integer)
        YearProperty = yr
        MonthProperty = mon
        lblYearMonth.Text = String.Format("{0}年 {1}月", yr, mon)
    End Sub
    Dim ReportName As String = ""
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

        'btnFind.PerformClick()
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

            End Select
            Dim rds As ReportDataSource = New ReportDataSource(sourceName, qry)
            e.DataSources.Add(rds)
        Next

    End Sub

    Dim doctor_id As String = ""

    Private ClosedDateProperty As String = Nothing
    Private ClaimList As List(Of rssp_VP_MonthlyProdClaimResult)

    Private _InvList As List(Of sp_get_inv_list_v1Result)
    Public Property InvList() As List(Of sp_get_inv_list_v1Result)
        Get
            Return _InvList
        End Get
        Set(ByVal value As List(Of sp_get_inv_list_v1Result))
            _InvList = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        'ClosedDateProperty = e.Argument
        'Dim yr As Integer = ClosedDateProperty.Substring(0, 4)
        'Dim mon As Integer = ClosedDateProperty.Substring(4, 2)
        'InvList = InvFactory.GetInvList_v1(yr, mon)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        RefreshReport()
                    End Sub)
    End Sub

    Sub RefreshReport()
        If BeautyBase.ReportTables.dt醫師工獎 Is Nothing Then
            BeautyBase.ReportTables.dt醫師工獎 = New BeautyBase.ReportDataSet.dt醫師工獎DataTable
        End If
        Dim lst = BeautyBase.ReportTables.dt醫師工獎.Where(Function(p) p.doctor_id = doctor_id).ToList()

        ReportViewer1.LocalReport.DataSources.Clear()
        Dim rds As New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim RptHeader As String = String.Format("{0} 醫師 {1}年 {2}月工獎", cbxDoctor.Text, YearProperty, MonthProperty)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub bwLoadClosedDate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadClosedDate.DoWork
        e.Result = InvFactory.Get月結月份()
    End Sub

    Private Sub cbxDoctor_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxDoctor.SelectionChangeCommitted
        doctor_id = cbxDoctor.Value
        If Not String.IsNullOrEmpty(doctor_id) Then
            RefreshReport()
        End If
    End Sub
End Class
