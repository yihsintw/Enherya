Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class ucCashBonus
    Enum enuFormName
        CashBonus
    End Enum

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

    Sub New(ByVal frmName As enuFormName)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        formName = frmName
    End Sub

    Sub InitLoad()
        'dtpFrom.Value = DateTime.Today()
    End Sub
    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()

        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = eResource.GetName().Name.ToString()
        Dim eResourceName As String = ""
        Dim rds As ReportDataSource = Nothing

        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf subReportProcessing

        'doc_num = "E00000012"
        'formName = "OrderAgreement"

        Select Case formName
            Case enuFormName.CashBonus
                'Header
                Dim doc_num As Integer = 100000134
                eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '主報表
                eResourceName = String.Format("{0}.{1}", proj_name, "rptCashBonus.rdlc")
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '載入資料
                Dim lst As New List(Of rssp_cash_bonusResult)
                lst = BeautyBase.RptFactory.instance.GetCashBonus(ucDateFrom.Year, ucDateFrom.Month)

                If lst.Count = 0 Then
                    lst.Add(New rssp_cash_bonusResult())
                End If

                rds = New ReportDataSource("clinicDataSet_cash_bonus", lst)
                ReportViewer1.LocalReport.DataSources.Add(rds)

                'Dim lst1 = BeautyBase.RptFactory.instance.GetTotalPayment(dtpFrom.Value)
                'If lst1.Count = 0 Then
                '    lst1.Add(New rssp_getTotalPaymentResult())
                'End If

                'rds = New ReportDataSource("clinicDataSet_TotalPayment", lst1)
                'ReportViewer1.LocalReport.DataSources.Add(rds)

                'Dim lst2 = BeautyBase.RptFactory.instance.GetPayableTotal(dtpFrom.Value)
                'If lst2.Count = 0 Then
                '    lst2.Add(New rssp_getPayableTotalResult())
                'End If
                'rds = New ReportDataSource("clinicDataSet_PayableTotal", lst2)
                'ReportViewer1.LocalReport.DataSources.Add(rds)

                headerName = "現金獎金分配表"
        End Select

        Dim rptDate As String = String.Format("報表月份 {0} 年 {1} 月:", ucDateFrom.Year, ucDateFrom.Month)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("rptDate", rptDate)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()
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
        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim lst As New List(Of rssp_cash_bonusResult)
        lst = BeautyBase.RptFactory.instance.GetCashBonus(ucDateFrom.Year, ucDateFrom.Month)

        If lst.Count = 0 Then
            lst.Add(New rssp_cash_bonusResult())
        End If

        rds = New ReportDataSource("clinicDataSet_cash_bonus", lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim rptDate As String = String.Format("報表月份 {0} 年 {1} 月:", ucDateFrom.Year, ucDateFrom.Month)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("rptDate", rptDate)})

        Me.ReportViewer1.RefreshReport()
    End Sub
End Class
