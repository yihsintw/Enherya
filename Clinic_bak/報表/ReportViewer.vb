Imports Microsoft.Reporting.WinForms
Imports BeautyBase
Imports BeautyDAL
Imports System.IO
Imports System.ComponentModel

Public Class ReportViewer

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
        formName = frmName

        ReportDefinition()
    End Sub

    Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ReportDefinition()
    End Sub

    Sub ReportDefinition()
        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = eResource.GetName().Name.ToString()
        Dim eResourceName As String = ""
        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.Reset()

        ReportViewer1.LocalReport.DataSources.Clear()
        AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf subReportProcessing

        Select Case formName
            Case enuFormName.DoctorOperation
                FormNameDescr = "醫師操作記錄檢視"
                '醫師操作記錄檢視
                eResourceName = String.Format("{0}.{1}", proj_name, LangReportName("DoctorOperation"))
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
                '報表明細
                'eResourceName = String.Format("{0}.{1}", proj_name, "OrderItems.rdlc")
                'ReportViewer1.LocalReport.LoadSubreportDefinition("OrderItems", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                'eResourceName = String.Format("{0}.{1}", proj_name, "ProdItems.rdlc")
                'ReportViewer1.LocalReport.LoadSubreportDefinition("ProdItems", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                'eResourceName = String.Format("{0}.{1}", proj_name, "OrderPayment.rdlc")
                'ReportViewer1.LocalReport.LoadSubreportDefinition("OrderPayment", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
                headerName = "醫師操作記錄檢視"
            Case enuFormName.ProdList
                '產品訂購清單
                FormNameDescr = "產品訂購清單"
                'Header
                eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '主報表
                eResourceName = String.Format("{0}.{1}", proj_name, "ProdOrderList.rdlc")
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                headerName = "產品訂購清單"
            Case enuFormName.ProdOrder
                '產品訂購單
                FormNameDescr = "產品訂購單"
                'Header
                eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '主報表
                eResourceName = String.Format("{0}.{1}", proj_name, "ProdOrder.rdlc")
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '報表明細
                eResourceName = String.Format("{0}.{1}", proj_name, "ProdOrder_Items.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("ProdOrder_Items", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                eResourceName = String.Format("{0}.{1}", proj_name, "ProdOrder_Payment.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("ProdOrder_Payment", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                headerName = "產品訂購單"
            Case enuFormName.InventoryAudit
                '盤點查帳報表
                FormNameDescr = "盤點查帳報表"
                'Header
                eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '主報表
                eResourceName = String.Format("{0}.{1}", proj_name, "InventoryAudit.rdlc")
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))


            Case enuFormName.Receiving
                FormNameDescr = "收貨單"
                'Header
                eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '主報表
                eResourceName = String.Format("{0}.{1}", proj_name, "Receiving.rdlc")
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '報表明細
                eResourceName = String.Format("{0}.{1}", proj_name, "Rec_Items.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("Rec_Items", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                headerName = "收貨單"
            Case enuFormName.OrderAgreement
                '主報表
                FormNameDescr = "白單"
                eResourceName = String.Format("{0}.{1}", proj_name, LangReportName("OrderAgreement"))
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
                '報表明細
                eResourceName = String.Format("{0}.{1}", proj_name, "OrderItems.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("OrderItems", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                eResourceName = String.Format("{0}.{1}", proj_name, "ProdItems.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("ProdItems", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                eResourceName = String.Format("{0}.{1}", proj_name, "OrderPayment.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("OrderPayment", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                eResourceName = String.Format("{0}.{1}", proj_name, "OrderItems_Event.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("OrderItems_Event", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                Dim reportName As String = String.Format("{0}({1})" & vbCrLf & "治療同意書", SysInfo.BranchFullName, SysInfo.BranchName)
                If IsSecretGarden Then
                    reportName = String.Format("{0}({1})" & vbCrLf & "治療同意書", "私密花園診所", SysInfo.BranchName)
                End If
                Dim param As New ReportParameter("ReportName", reportName)
                ReportViewer1.LocalReport.SetParameters(param)

            Case enuFormName.PurchaseOrder
                'Header
                FormNameDescr = "採購單"
                eResourceName = String.Format("{0}.{1}", proj_name, "CompanyHeader.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("CompanyHeader", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '主報表
                eResourceName = String.Format("{0}.{1}", proj_name, "PurchaseOrder.rdlc")
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                '報表明細
                eResourceName = String.Format("{0}.{1}", proj_name, "pos_items.rdlc")
                ReportViewer1.LocalReport.LoadSubreportDefinition("pos_items", Me.GetType.Assembly.GetManifestResourceStream(eResourceName))

                headerName = "採購單"
            Case enuFormName.保養消耗品清單
                '主報表
                FormNameDescr = "消耗品清單"
                eResourceName = String.Format("{0}.{1}", proj_name, LangReportName("ProdList"))
                ReportViewer1.LocalReport.LoadReportDefinition(Me.GetType.Assembly.GetManifestResourceStream(eResourceName))
                headerName = "保養品/消耗品清單"
                ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
                ReportViewer1.ZoomMode = ZoomMode.PageWidth
        End Select
        If Not bwLog.IsBusy
            bwLog.RunWorkerAsync()
        End If
    End Sub

    Private _param_values As Dictionary(Of String, Object)
    Public Property param_values() As Dictionary(Of String, Object)
        Get
            Return _param_values
        End Get
        Set(ByVal value As Dictionary(Of String, Object))
            _param_values = value
        End Set
    End Property

    Sub LoadProdListParameters(ByVal fname As enuFormName, ByVal dic As Dictionary(Of String, Object))
        formName = fname
        param_values = dic
    End Sub

    Private Sub ReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        pb.ShowLoadingBar("正在為報表載入資料中 ...")
        If Not bwLoad.IsBusy Then
            bwLoad.RunWorkerAsync()
        End If
        
        Select Case formName
            Case enuFormName.OrderAgreement
                bwOrderItems.RunWorkerAsync()
                bwProdItems.RunWorkerAsync()
                bwOrderPayments.RunWorkerAsync()
        End Select
    End Sub
    Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    Sub subReportProcessing(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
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
                Case "clinicDataSet_rec010_items"
                    qry = BeautyBase.SupFactory.GetRec_ItemsByRecNo(OrderNum)
                Case "clinicDataSet_pos010_items"
                    qry = BeautyBase.SupFactory.GetPOS_Items(OrderNum)
                Case "clinicDataSet_ord010_items"
                    qry = locOrderItems.Where(Function(p) Not p.parent_pkey.HasValue).ToList() ' BeautyBase.OrderFactory.GetReportOrderItemsByOrderNum(OrderNum)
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
                    qry = LocProdItems.Where(Function(p) Not p.parent_pkey.HasValue).ToList() ' OrderFactory.GetProdOrderItems(OrderNum)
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
        Select Case formName
            Case enuFormName.DoctorOperation
                Dim dic As Dictionary(Of String, Object) = _doc_num
                e.Result = Treatment.instance.GetDoctorOperations(dic("emp_id"), dic("yr"), dic("mon"))
            Case enuFormName.保養消耗品清單
                e.Result = OrderNum
                headerName = "保養品/消耗品清單"
            Case enuFormName.ProdList
                '產品訂購清單

                '載入資料
                Dim lst As New List(Of rssp_GetProdListResult)

                Dim order_no As String = "", orderStatus As String = "", balanceStatus As String = "", cust_name As String = ""
                If param_values IsNot Nothing Then
                    order_no = param_values("order_no")
                    orderStatus = param_values("orderStatus")
                    balanceStatus = param_values("balanceStatus")
                    cust_name = param_values("cust_name")
                    lst = OrderFactory.GetRS_ProdList(order_no, orderStatus, balanceStatus, cust_name)
                End If
                e.Result = lst
                headerName = "產品訂購清單"
            Case enuFormName.ProdOrder
                '載入資料
                Dim lst As New List(Of Object)
                Dim ord As ord020 = BeautyBase.OrderFactory.GetProdOrder(OrderNum)
                If ord Is Nothing Then
                    ord = New ord020
                End If
                lst.Add(ord)
                e.Result = lst
                headerName = "產品訂購單"
            Case enuFormName.InventoryAudit
                Dim yr As String = "", mon As String = ""
                yr = OrderNum.ToString().Substring(0, 4)
                mon = OrderNum.ToString().Substring(4, 2)
                Dim qryProd = InvFactory.GetInvList_v1(yr, mon)

                If String.IsNullOrEmpty(OrderNum) Then
                    headerName = String.Format("{0}年 {1}月盤點查帳報表", Date.Today.Year, Date.Today.Month)
                Else
                    Dim ClosedDate = InvFactory.GetClosedDate(yr, mon)
                    If ClosedDate IsNot Nothing Then
                        headerName = String.Format("{0}年 {1}月盤點查帳報表", ClosedDate.yr, ClosedDate.mon)
                    Else
                        headerName = "盤點查帳報表"
                    End If
                End If
                e.Result = qryProd
            Case enuFormName.Receiving
                '載入資料
                'Dim cmp = BeautyBase.Factory.GetCompany
                'rds = New ReportDataSource("clinicDataSet_company", cmp)
                'ReportViewer1.LocalReport.DataSources.Add(rds)

                Dim lst As New List(Of Object)
                Dim rec = BeautyBase.SupFactory.GetRec(OrderNum)
                If rec IsNot Nothing Then
                    lst.Add(rec)
                End If
                e.Result = lst

                headerName = "收貨單"
            Case enuFormName.OrderAgreement
                '載入資料
                Dim ord = BeautyBase.OrderFactory.GetOrderByOrderNum(OrderNum)
                Dim lst As New List(Of Object)
                If ord IsNot Nothing Then
                    lst.Add(ord)
                    If Not ord.secret_garden.HasValue Then
                        ord.secret_garden = False
                    End If
                    IsSecretGarden = ord.secret_garden.Value
                End If
                e.Result = lst

            Case enuFormName.PurchaseOrder
                '載入資料
                CompanyList = BeautyBase.Factory.GetCompany

                Dim lst As New List(Of Object)
                Dim pos = BeautyBase.SupFactory.GetPOS(OrderNum)
                If pos IsNot Nothing Then
                    lst.Add(pos)
                End If
                e.Result = lst
                headerName = "採購單"
        End Select
    End Sub

    Dim ev_list As List(Of ord010_item) = Nothing
    Dim ev_list_p As List(Of ord020_item) = Nothing

    Dim pb As New frmLoadingData
    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rds As ReportDataSource = Nothing

                        Select Case formName
                            Case enuFormName.DoctorOperation
                                Dim lst As List(Of sp_doctor_operationResult) = e.Result
                                rds = New ReportDataSource("DoctorOperation", lst)
                            Case enuFormName.保養消耗品清單
                                Dim lst As List(Of prod010) = e.Result
                                rds = New ReportDataSource("Prod010", lst)
                            Case enuFormName.ProdList
                                '產品訂購清單

                                '載入資料
                                Dim lst As List(Of rssp_GetProdListResult) = e.Result
                                rds = New ReportDataSource("clinicDataSet_ProdList", lst)
                            Case enuFormName.ProdOrder
                                '載入資料
                                Dim lst As List(Of Object) = e.Result
                                rds = New ReportDataSource("clinicDataSet_ord020", lst)
                            Case enuFormName.InventoryAudit
                                '盤點查帳報表
                                '載入資料
                                'Dim cmp = BeautyBase.Factory.GetCompany
                                'rds = New ReportDataSource("clinicDataSet_company", cmp)
                                'ReportViewer1.LocalReport.DataSources.Add(rds)

                                Dim qryProd = e.Result
                                rds = New ReportDataSource("clinicDataSet_sp_get_inv_list", qryProd)

                                ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptName", headerName)})
                            Case enuFormName.Receiving
                                '載入資料
                                Dim lst As List(Of Object) = e.Result
                                rds = New ReportDataSource("clinicDataSet_rec010", lst)
                            Case enuFormName.OrderAgreement
                                '載入資料
                                Dim lst As List(Of Object) = e.Result
                                rds = New ReportDataSource("clinicDataSet_ord010", lst)

                                Dim reportName As String = String.Format("{0}({1})" & vbCrLf & "治療同意書", SysInfo.BranchFullName, SysInfo.BranchName)
                                If IsSecretGarden Then
                                    reportName = String.Format("{0}({1})" & vbCrLf & "治療同意書", "私密花園診所", SysInfo.BranchName)
                                End If
                                Dim param As New ReportParameter("ReportName", reportName)
                                ReportViewer1.LocalReport.SetParameters(param)

                            Case enuFormName.PurchaseOrder
                                '載入資料
                                Dim cmp = CompanyList
                                rds = New ReportDataSource("clinicDataSet_company", cmp)
                                ReportViewer1.LocalReport.DataSources.Add(rds)

                                Dim lst As List(Of Object) = e.Result
                                rds = New ReportDataSource("clinicDataSet_pos010", lst)

                        End Select
                        If rds IsNot Nothing Then
                            ReportViewer1.LocalReport.DataSources.Add(rds)
                        End If

                        'ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        'ReportViewer1.ZoomMode = ZoomMode.PageWidth

                        If formName = enuFormName.OrderAgreement Then
                            產生訂單畫面()
                        Else
                            Me.ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
                            Me.ReportViewer1.ZoomMode = ZoomMode.PageWidth

                            Me.ReportViewer1.RefreshReport()
                            pb.Hide()
                        End If
                    End Sub)
    End Sub
    Dim LocOrderItems As List(Of ord010_item)
    Dim LocProdItems As New List(Of ord020_item)
    Dim LocOrderPayments As New List(Of ord010_payment)

    Private Sub bwOrderItems_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwOrderItems.DoWork
        LocOrderItems = BeautyBase.OrderFactory.GetReportOrderItemsByOrderNum(OrderNum)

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
        If Not bwLoad.IsBusy AndAlso _
            Not bwOrderItems.IsBusy AndAlso _
            Not bwProdItems.IsBusy AndAlso _
            Not bwOrderPayments.IsBusy Then

            ev_list = locOrderItems.Where(Function(p) p.parent_pkey.HasValue).ToList()
            ev_list_p = LocProdItems.Where(Function(p) p.parent_pkey.HasValue).ToList()

            Me.ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            Me.ReportViewer1.ZoomMode = ZoomMode.PageWidth
            Me.ReportViewer1.RefreshReport()
            pb.Hide()

        End If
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
        pb.Hide 
    End Sub

    Private Sub ReportViewer_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub ReportViewer_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown


        'If e.Modifiers = (Keys.Control Or Keys.Shift) Then
        '    If e.KeyCode = Keys.P Then
        '        IsPowerUp = Not IsPowerUp
        '        UpdateFormTitle()
        '    End If
        'End If
    End Sub
End Class