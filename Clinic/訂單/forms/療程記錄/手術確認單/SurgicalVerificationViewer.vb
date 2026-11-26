Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO
Imports System.ComponentModel

Public Class SurgicalVerificationViewer

    Enum enuFormName
        OrderAgreement
        PurchaseOrder
        Receiving
        InventoryAudit
        ProdOrder
        ProdList
        保養消耗品清單
        DoctorOperation
    End Enum

    Public Property LocOrder As ord010
    Public Property SurgicalDate As Date
    Public Property DoctorList As List(Of record_item_doctor)
    Public Property NurseList As List(Of record_item_nurse)

    Private _doc_num As Object
    Public Property OrderNum() As Object
        Get
            Return _doc_num
        End Get
        Set(ByVal value As Object)
            _doc_num = value
        End Set
    End Property

    Private _formName As enuFormName
    Public Property FormName() As enuFormName
        Get
            Return _formName
        End Get
        Set(ByVal value As enuFormName)
            _formName = value
        End Set
    End Property

    Public FormNameDescr As String


    Private _header_name As String
    Public Property headerName() As String
        Get
            Return _header_name
        End Get
        Set(ByVal value As String)
            _header_name = value
        End Set
    End Property


    Sub New(ByVal strDocNum As Object, ByVal frmName As enuFormName)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        OrderNum = strDocNum
        FormName = frmName

        ReportDefinition()
    End Sub

    Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ReportDefinition()
    End Sub

    Sub ReportDefinition()
        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = Nothing
        If eResource IsNot Nothing Then
            proj_name = eResource.GetName().Name.ToString()
        Else
            proj_name = "Clinic13"
        End If

        Dim eResourceName As String = ""
        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()

        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf subReportProcessing


        '主報表
        FormNameDescr = "手術確認單"
        eResourceName = String.Format("{0}.{1}", proj_name, "SurgicalVerficationForm.rdlc")
        ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
        '報表明細
        eResourceName = String.Format("{0}.{1}", proj_name, "SurgicalItems.rdlc")
        ReportViewer1.LocalReport.LoadSubreportDefinition("SurgicalItems", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        eResourceName = String.Format("{0}.{1}", proj_name, "SurgicalDoctors.rdlc")
        ReportViewer1.LocalReport.LoadSubreportDefinition("SurgicalDoctors", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

        eResourceName = String.Format("{0}.{1}", proj_name, "SurgicalNurses.rdlc")
        ReportViewer1.LocalReport.LoadSubreportDefinition("SurgicalNurses", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))


        If Not bwLog.IsBusy Then
            bwLog.RunWorkerAsync()
        End If
    End Sub

    Sub LoadProdListParameters(ByVal fname As enuFormName, ByVal dic As Dictionary(Of String, Object))
        FormName = fname
        param_values = dic
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        pb.ShowLoadingBar("正在為報表載入資料中 ...")
        If Not bwLoad.IsBusy Then
            bwLoad.RunWorkerAsync()
        End If

        bwOrderItems.RunWorkerAsync()
    End Sub
    Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    Sub subReportProcessing(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        Dim db As New BeautyDAL.BeautyDCDataContext(strConn)
        Dim qry As Object = Nothing
        'clinicDataSet_ord010_it

        For Each sourceName In e.DataSourceNames
            Select Case sourceName
                Case "clinicDataSet_company"
                    qry = BeautyBase.Factory.GetCompany
                    If qry.count > 0 Then
                        CType(qry(0), BeautyDAL.company).report_name = headerName
                    End If

                Case "clinicDataSet_ord010_items"
                    For Each item In LocOrderItems
                        item.is_count = 1
                    Next
                    qry = LocOrderItems.Where(Function(p) Not p.parent_pkey.HasValue).ToList() ' BeautyBase.OrderFactory.GetReportOrderItemsByOrderNum(OrderNum)
                Case "SurgicalDoctors"
                    qry = DoctorList.ToList
                    If qry.Count = 0 Then
                        qry.Add(New record_item_doctor)
                    End If

                Case "SurgicalNurses"
                    qry = NurseList.ToList()
                    If qry.Count = 0 Then
                        qry.Add(New record_item_nurse)
                    End If

                Case "event_combo"
                    Dim parent_pkey As Guid = New Guid(e.Parameters("parent_pkey").Values(0))
                    Dim lst As New List(Of ord010_item)

                    lst.AddRange(ev_list.Where(Function(p) p.parent_pkey.Value = parent_pkey).ToList())
                    For Each item In ev_list_p.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey.Value = parent_pkey).ToList()
                        Dim n As New ord010_item
                        n.sale_type = item.sale_type_name
                        n.heal_detail_no = item.prod_no
                        n.item_name = item.prod_name
                        n.detail_full_name = item.prod_name
                        Dim unit As String = ""
                        unit = item.prod_spec
                        If Not String.IsNullOrEmpty(unit) Then
                            unit &= "/" & item.prod_unit
                        End If
                        n.unit = unit
                        n.qty = item.qty
                        n.sale_count = item.qty
                        lst.Add(n)
                    Next
                    qry = lst
                Case "clinicDataSet_ord020_items"
                    'qry = LocProdItems.Where(Function(p) Not p.parent_pkey.HasValue).ToList() ' OrderFactory.GetProdOrderItems(OrderNum)
                    'If qry Is Nothing Then
                    '    qry = New List(Of ord020_item)
                    'End If
                Case "clinicDataSet_ord010_payment_new"
                    qry = LocOrderPayments 'BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(OrderNum)
                Case "clinicDataSet_ord020_payment"
                    qry = BeautyBase.OrderFactory.GetProdPaymentByOrderNum(OrderNum) '.GetProdOrderItems(doc_num)
            End Select
            Dim rds As ReportDataSource = New ReportDataSource(sourceName, qry)
            e.DataSources.Add(rds)
        Next
    End Sub

    Private CompanyList As New List(Of company)
    Dim IsSecretGarden As Boolean = False


    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        '載入資料
        'Dim ord = BeautyBase.OrderFactory.GetOrderByOrderNum(OrderNum)
        Dim lst As New List(Of Object)
        If LocOrder IsNot Nothing Then
            lst.Add(LocOrder)
        End If
        e.Result = lst
    End Sub

    Dim ev_list As List(Of ord010_item) = Nothing
    Dim ev_list_p As List(Of ord020_item) = Nothing

    Dim pb As New frmLoadingData
    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing

                        '載入資料
                        Dim lst As List(Of Object) = e.Result
                        rds = New ReportDataSource("clinicDataSet_ord010", lst)

                        'Dim reportName As String = String.Format("{0}({1})" & vbCrLf & "治療同意書", SysInfo.BranchFullName, SysInfo.BranchName)
                        'If IsSecretGarden Then
                        '    reportName = String.Format("{0}({1})" & vbCrLf & "治療同意書", "私密花園診所", SysInfo.BranchName)
                        'End If
                        'Dim param As New ReportParameter("ReportName", reportName)
                        'ReportViewer1.LocalReport.SetParameters(param)


                        If rds IsNot Nothing Then
                            ReportViewer1.LocalReport.DataSources.Add(rds)
                        End If

                        'ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        'ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        If FormName = enuFormName.OrderAgreement Then
                            產生訂單畫面()
                        Else
                            Me.ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
                            Me.ReportViewer1.ZoomMode = ZoomMode.PageWidth

                            Me.ReportViewer1.RefreshReport()
                            pb.Hide()
                        End If
                    End Sub)
    End Sub
    Public Property LocOrderItems As New List(Of ord010_item)
    'Dim LocProdItems As New List(Of ord020_item)
    'Dim LocOrderPayments As New List(Of ord010_payment)

    Private Sub bwOrderItems_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwOrderItems.DoWork
        'LocOrderItems = BeautyBase.OrderFactory.GetReportOrderItemsByOrderNum(OrderNum)

        '白單不顯示業績獎勵項目
        LocOrderItems = LocOrderItems.Where(Function(p) p.BusinessBonus = False).ToList()
    End Sub

    Private Sub bwProdItems_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwProdItems.DoWork
        LocProdItems = OrderFactory.GetProdOrderItems(OrderNum)
        For Each item In LocProdItems
            item.sale_type = item.sale_type_name
        Next
    End Sub

    Private Sub bwOrderPayments_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwOrderPayments.DoWork
        LocOrderPayments = BeautyBase.OrderFactory.GetOrderPaymentsByOrderNum(OrderNum)
    End Sub

    Sub 產生訂單畫面()
        'ev_list = LocOrderItems.Where(Function(p) p.parent_pkey.HasValue).ToList()
        'ev_list_p = LocProdItems.Where(Function(p) p.parent_pkey.HasValue).ToList()

        Me.ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
        Me.ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()
        pb.Hide()
    End Sub

    Private Sub bwOrderItems_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwOrderItems.RunWorkerCompleted
        BeginInvoke(Sub()
                        產生訂單畫面()
                    End Sub)
    End Sub

    Private Sub bwOrderPayments_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwOrderPayments.RunWorkerCompleted
        BeginInvoke(Sub()
                        產生訂單畫面()
                    End Sub)
    End Sub

    Private Sub bwProdItems_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwProdItems.RunWorkerCompleted
        BeginInvoke(Sub()
                        產生訂單畫面()
                    End Sub)
    End Sub

    Private Sub ReportViewer1_Print(sender As Object, e As ReportPrintEventArgs) Handles ReportViewer1.Print
        If TypeOf (OrderNum) Is String Then
            Factory.LogReportAccess(FormNameDescr, "列印", "SUCCESS", "#" & OrderNum)
        Else
            Factory.LogReportAccess(FormNameDescr, "列印", "SUCCESS", "")
        End If

    End Sub

    Private Sub ReportViewer1_ReportExport(sender As Object, e As ReportExportEventArgs) Handles ReportViewer1.ReportExport
        If TypeOf (OrderNum) Is String Then
            Factory.LogReportAccess(FormNameDescr, "匯出", "SUCCESS", "#" & OrderNum)
        Else
            Factory.LogReportAccess(FormNameDescr, "匯出", "SUCCESS", "")
        End If

    End Sub

    Private Sub bwLog_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLog.DoWork
        If TypeOf (OrderNum) Is String Then
            Factory.LogReportAccess(FormNameDescr, "檢視", "SUCCESS", "#" & OrderNum)
        Else
            Factory.LogReportAccess(FormNameDescr, "檢視", "SUCCESS", "")
        End If

    End Sub

    Private Sub ReportViewer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwProdItems = Nothing
        bwLoad = Nothing
        bwLoad = Nothing
        bwOrderItems = Nothing
        bwOrderPayments = Nothing
        pb.Hide()
    End Sub

    Private Sub ReportViewer_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub ReportViewer_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown

    End Sub
End Class