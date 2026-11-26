Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc保養品耗材庫存明細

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

    Private _RootList As List(Of item_root)
    Public Property RootList() As List(Of item_root)
        Get
            Return _RootList
        End Get
        Set(ByVal value As List(Of item_root))
            _RootList = value
        End Set
    End Property

    Private _CatList As List(Of prod_sub_category)
    Public Property CatList() As List(Of prod_sub_category)
        Get
            Return _CatList
        End Get
        Set(ByVal value As List(Of prod_sub_category))
            _CatList = value
        End Set
    End Property

    Private _ProdList As List(Of prod010)
    Public Property ProdList() As List(Of prod010)
        Get
            Return _ProdList
        End Get
        Set(ByVal value As List(Of prod010))
            _ProdList = value
        End Set
    End Property



    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Sub InitLoad()
        Dim ServerDateTime = Factory.ServerDateTime
        ReportName = "保養品耗材庫存明細"

        Dim rootItems As New List(Of item_root)
        rootItems.Insert(0, New item_root With {.pkey_root = Guid.Empty, .item_name = "全部"})
        cboRoot.DataSource = rootItems
        cboRoot.DisplayMember = "item_name"
        cboRoot.ValueMember = "pkey_root"
        cboRoot.SelectedIndex = 0

        Dim CatItems As New List(Of prod_sub_category)
        CatItems.Insert(0, New prod_sub_category With {.pkey_sub_cat = Guid.Empty, .prod_sub_cat = "全部"})
        cboCat.DataSource = CatItems
        cboCat.DisplayMember = "prod_sub_cat"
        cboCat.ValueMember = "pkey_sub_cat"
        cboCat.SelectedIndex = 0

        Dim prodItems As New List(Of prod010)
        prodItems.Insert(0, New prod010 With {.prod_no = "", .prod_name = "全部"})
        cboProdName.DataSource = prodItems
        cboProdName.DisplayMember = "prod_name"
        cboProdName.ValueMember = "prod_no"
        cboProdName.SelectedIndex = 0

        Dim ClosedDate As New List(Of LookupString)
        ClosedDate.Insert(0, New LookupString With {.descr = ServerDateTime.ToString("yyyy 年 MM 月"), .code = ServerDateTime.ToString("yyyyMM")})
        cbxCloseDate.DataSource = ClosedDate
        cbxCloseDate.DisplayMember = "descr"
        cbxCloseDate.ValueMember = "code"
        cbxCloseDate.SelectedIndex = 0

        bwLoadClosedDate.RunWorkerAsync()
        bwLoadRoot.RunWorkerAsync()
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
        Dim yyyymm As String = cbxCloseDate.Value
        pb.ShowLoadingBar()

        If ClosedDateProperty <> yyyymm Then
            bwLoad.RunWorkerAsync(yyyymm)
        Else
            RefreshReport()
        End If
    End Sub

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
        ClosedDateProperty = e.Argument
        Dim yr As Integer = ClosedDateProperty.Substring(0, 4)
        Dim mon As Integer = ClosedDateProperty.Substring(4, 2)
        InvList = InvFactory.GetInvList_v1(yr, mon)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        RefreshReport()
                    End Sub)
    End Sub

    Sub RefreshReport()
        Dim prod_no As String = cboProdName.Value
        Dim pkey_cat As Guid = cboCat.Value
        Dim root_name As String = cboRoot.Text
        Dim lst As List(Of sp_get_inv_list_v1Result) = InvList

        If InvList Is Nothing Then
            bwLoad.RunWorkerAsync(cbxCloseDate.Value)
        End If
        If root_name <> "全部" Then
            lst = lst.Where(Function(p) p.root_name = root_name).ToList
        End If
        If pkey_cat <> Guid.Empty Then
            lst = lst.Where(Function(p) p.pkey_sub_cat = pkey_cat).ToList
        End If
        If Not String.IsNullOrEmpty(prod_no) Then
            lst = lst.Where(Function(p) p.prod_no = prod_no).ToList
        End If

        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()

        rds = New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim RptHeader As String = String.Format("{0} {1}", cbxCloseDate.Text, ReportName)
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth
        Me.ReportViewer1.RefreshReport()
        pb.Hide()
    End Sub

    Private Sub cboRoot_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboRoot.SelectionChangeCommitted
        Dim pkey_root As Guid = cboRoot.Value
        If pkey_root <> Guid.Empty Then
            Dim CatItems = CatList.Where(Function(p) p.pkey_root = pkey_root AndAlso p.deleted = False).ToList
            CatItems.Insert(0, New prod_sub_category With {.pkey_sub_cat = Guid.Empty, .prod_sub_cat = "全部"})
            cboCat.DataSource = CatItems
            cboCat.DisplayMember = "prod_sub_cat"
            cboCat.ValueMember = "pkey_sub_cat"
            cboCat.SelectedIndex = 0

            Dim prodItems As New List(Of prod010)
            prodItems.Insert(0, New prod010 With {.prod_no = "", .prod_name = "全部"})
            cboProdName.DataSource = prodItems
            cboProdName.DisplayMember = "prod_name"
            cboProdName.ValueMember = "prod_no"
            cboProdName.SelectedIndex = 0
        Else
            Dim CatItems As New List(Of prod_sub_category)
            CatItems.Insert(0, New prod_sub_category With {.pkey_sub_cat = Guid.Empty, .prod_sub_cat = "全部"})
            cboCat.DataSource = CatItems
            cboCat.DisplayMember = "prod_sub_cat"
            cboCat.ValueMember = "pkey_sub_cat"
            cboCat.SelectedIndex = 0

            Dim prodItems As New List(Of prod010)
            prodItems.Insert(0, New prod010 With {.prod_no = "", .prod_name = "全部"})
            cboProdName.DataSource = prodItems
            cboProdName.DisplayMember = "prod_name"
            cboProdName.ValueMember = "prod_no"
            cboProdName.SelectedIndex = 0
        End If

    End Sub

    Private Sub cboItem_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboCat.SelectionChangeCommitted
        Dim pkey_cat As Guid = cboCat.Value
        If pkey_cat <> Guid.Empty Then
            Dim prodItems = ProdList.Where(Function(p) p.pkey_sub_cat.HasValue AndAlso p.pkey_sub_cat = pkey_cat AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted = True)).ToList
            prodItems.Insert(0, New prod010 With {.prod_no = "", .prod_name = "全部"})
            cboProdName.DataSource = prodItems
            cboProdName.DisplayMember = "prod_name"
            cboProdName.ValueMember = "prod_no"
            cboProdName.SelectedIndex = 0
        Else
            Dim prodItems As New List(Of prod010)
            prodItems.Insert(0, New prod010 With {.prod_no = "", .prod_name = "全部"})
            cboProdName.DataSource = prodItems
            cboProdName.DisplayMember = "prod_name"
            cboProdName.ValueMember = "prod_no"
            cboProdName.SelectedIndex = 0
        End If
    End Sub

    Private Sub bwLoadRoot_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadRoot.DoWork
        RootList = SupFactory.GetProdItemRoots()
        CatList = SupFactory.GetProdCats
        ProdList = SupFactory.GetProdList
    End Sub

    Private Sub bwLoadRoot_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadRoot.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim RootItems = RootList
                        RootItems.Insert(0, New item_root With {.pkey_root = Guid.Empty, .item_name = "全部"})
                        cboRoot.DataSource = RootItems
                        cboRoot.DisplayMember = "item_name"
                        cboRoot.ValueMember = "pkey_root"
                        cboRoot.SelectedIndex = 0
                    End Sub)
    End Sub

    Private Sub cboProdName_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboProdName.SelectionChangeCommitted

    End Sub

    Private Sub bwLoadClosedDate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadClosedDate.DoWork
        e.Result = InvFactory.Get月結月份()
    End Sub

    Private Sub bwLoadClosedDate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadClosedDate.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lookupObj = e.Result
                        cbxCloseDate.DataSource = lookupObj
                        cbxCloseDate.DisplayMember = "descr"
                        cbxCloseDate.ValueMember = "code"
                        cbxCloseDate.SelectedIndex = 0
                    End Sub)
    End Sub
End Class
