Imports Microsoft.Reporting.WinForms
Imports BeautyDAL
Imports System.ComponentModel

Public Class uc當月訂單療程消耗統計

    Dim pb As New frmLoadingData

    Public property MasterList As List(Of heal_master)
    Public property ItemList As List(Of heal_item)
    Public property DetailList As List(Of heal_detail)
    Public property PartList As List(Of heal_part)

    public ReportTitle As string

    Private _header_name As String
    Public Property HeaderName() As String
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

    Sub New(ReportTitle As string)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        Me.ReportTitle = ReportTitle
        InitLoad()
        LoadReportDefinition()
    End Sub

    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        ReportName = "當月訂單療程消耗統計"
        MainReportFileName = String.Format("{0}.rdlc", ReportName)

        Dim svrDate = Factory.ServerDateTime

        If Not bwLoadMaster.IsBusy Then
            bwLoadMaster.RunWorkerAsync()
        End If

        If Not bwLoadEmp.IsBusy Then
            bwLoadEmp.RunWorkerAsync()
        End If

        Dim temMaster As New List(Of heal_master)
        temMaster.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部", .full_name = "全部"})
        cboMaster.DataSource = temMaster
        cboMaster.DisplayMember = "full_name"
        cboMaster.ValueMember = "heal_no"
        cboMaster.SelectedIndex = 0

        Dim tempItem As New List(Of heal_item)
        tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        cboItem.DataSource = tempItem
        cboItem.DisplayMember = "full_name"
        cboItem.ValueMember = "heal_item_no"
        cboItem.SelectedIndex = 0

        Dim tempPart As New List(Of heal_part)
        tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
        cboPart.DataSource = tempPart
        cboPart.DisplayMember = "item_name"
        cboPart.ValueMember = "heal_part_no"
        cboPart.SelectedIndex = 0


        Dim tempDetail As New List(Of heal_detail)
        tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
        cboDetail.DataSource = tempDetail
        cboDetail.DisplayMember = "detail_name"
        cboDetail.ValueMember = "heal_detail_no"
        cboDetail.SelectedIndex = 0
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
       ' InitLoad
        btnFind.PerformClick()
    End Sub

    

    Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    Sub subReportProcessing(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        'Dim dt As DataTable = Nothing
        'Dim pn() As String = {"@docnum"}
        'Dim dbt() As System.Data.SqlDbType = {SqlDbType.Int}
        'Dim pv() As Object = {_docnum}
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

    Dim _masterNo As String = ""
    Dim _itemNo As String = ""
    Dim _partNo As String =  ""
    Dim _detailNo As String = ""
    Dim _displayUnuseAmount As Boolean = True
    Dim _createId As String = ""
    Sub LoadData()
        If Not bwLoad.IsBusy Then
            If dtpYrMon.DateFrom.HasValue Then
                _startYear = dtpYrMon.DateFrom.Value.Year
                _startMonth = dtpYrMon.DateFrom.Value.Month
            End If
            If dtpYrMon.dateEnd.HasValue Then
                _endYear = dtpYrMon.dateEnd.Value.Year
                _endMonth = dtpYrMon.dateEnd.Value.Month
            End If

            _masterNo = cboMaster.Value
            _itemNo = cboItem.Value
            _partNo = cboPart.Value
            _detailNo = cboDetail.Value
            _createId = cboCreateId.Value

            _displayUnuseAmount = chkDisplayUnUseAmount.Checked

            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If

    End Sub

    Private _startYear As Integer, _startMonth As Integer
    Private _endYear As Integer, _endMonth As Integer


    Dim empList As List(Of empp010) = Nothing
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim lst = RptFactory.instance.Get_VP_MonthlyHealUseStat(_startYear,
                                                                _startMonth,
                                                                _endYear,
                                                                _endMonth)

        If _displayUnuseAmount Then
            lst = lst.Where(Function(p) p.UnusedAmount.HasValue AndAlso p.UnusedAmount.Value > 0).ToList()
        End If

        If Not String.IsNullOrEmpty(_masterNo) Then
            If Not String.IsNullOrEmpty(_itemNo) Then
                If Not String.IsNullOrEmpty(_partNo) Then
                    If Not String.IsNullOrEmpty(_detailNo) Then
                        lst = lst.Where(Function(p) p.HealDetailNo = _detailNo).ToList()
                    Else
                        lst = lst.Where(Function(p) p.HealDetailNo.Substring(0, _itemNo.Length + 3) = _itemNo & "-" & _partNo).ToList()

                    End If
                Else
                    lst = lst.Where(Function(p) p.HealDetailNo.Substring(0, _itemNo.Length) = _itemNo).ToList()
                End If

            Else
                lst = lst.Where(Function(p) p.HealDetailNo.Substring(0, _masterNo.Length) = _masterNo).ToList()
            End If
        End If

        ContentList = lst
    End Sub
    Public Property ContentList As List(Of rssp_VP_MonthlyHealUseStatResult)

    Sub LoadEmp()
        Dim lst As List(Of rssp_VP_MonthlyHealUseStatResult) = ContentList.ToList()
        Dim emps = (From e In lst Select e.CreateId, e.CreateUser).ToList().Distinct()
        Dim empList As New List(Of empp010)
        For Each emp In emps
            empList.Add(New empp010 With {.emp_id = emp.CreateId, .emp_name = emp.CreateUser})
        Next
        empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        cboCreateId.DataSource = empList
        cboCreateId.DisplayMember = "emp_name"
        cboCreateId.ValueMember = "emp_id"
        cboCreateId.SelectedIndex = 0
    End Sub

    Sub ReloadReport()
        Dim lst = ContentList.ToList()

        If Not String.IsNullOrEmpty(_createId) Then
            lst = lst.Where(Function(p) p.CreateId = _createId).ToList()
        End If

        Dim rds As ReportDataSource = Nothing
        ReportViewer1.LocalReport.DataSources.Clear()
        Dim strReportType As String = ""


        rds = New ReportDataSource(ReportName, lst)
        ReportViewer1.LocalReport.DataSources.Add(rds)

        Dim rptTitle As String = ""
        If _startYear = _endYear _
           AndAlso _startMonth = _endMonth Then
            rptTitle = String.Format("{0} 年 {1} 月 訂單療程消耗統計", _startYear, _startMonth)
        Else
            rptTitle = String.Format("{0} 年 {1} 月 至 {2} 年 {3} 月 訂單療程消耗統計",
                                     _startYear,
                                     _startMonth,
                                     _endYear,
                                     _endMonth)
        End If

        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("ReportName", rptTitle)})

        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.PageWidth

        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadEmp()

                        ReloadReport()

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwLoadMaster_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadMaster.DoWork
        MasterList = Treatment.instance.GetHealMasters
        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        ItemList = Treatment.instance.GetHealItems
        
        PartList = Treatment.instance.GetHealParts(False)
        For each item In PartList
            Dim partNo = item.heal_part_no
            item.item_name = String.Format("[{1}]{0}", item.item_name, partNo)
        Next

        'ItemList.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        DetailList = Treatment.instance.GetHealDetails
        'DetailList.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
        For each item In DetailList
            Dim healDetailNo As String = item.heal_detail_no
            Dim arr = healDetailNo.Split("-")
            Dim detailNo = arr(arr.Count-1)
            item.detail_name = String.Format("[{1}]{0}", item.detail_name, detailNo)
        Next
    End Sub

    Private Sub bwLoadMaster_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadMaster.RunWorkerCompleted
        BeginInvoke(Sub()
            MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部", .full_name = "全部"})
            cboMaster.DataSource = MasterList
            cboMaster.DisplayMember = "full_name"
            cboMaster.ValueMember = "heal_no"
            cboMaster.SelectedIndex = 0

                        

                       End Sub)
    End Sub

    Private Sub cboMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboMaster.SelectionChangeCommitted
        Dim heal_no As String = cboMaster.Value
        If Not String.IsNullOrEmpty(heal_no) Then
            Dim tempItem As New List(Of heal_item)
            tempItem = ItemList.Where(Function(p) p.heal_no = heal_no).ToList
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "full_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempItem As New List(Of heal_item)
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "full_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboDetail.DataSource = tempPart
            cboDetail.DisplayMember = "item_name"
            cboDetail.ValueMember = "heal_part_no"
            cboDetail.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub cboItem_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboItem.SelectionChangeCommitted
        Dim heal_item_no As String = cboItem.Value
        Dim tempPart As New List(Of heal_part)
        Dim tempDetail As New List(Of heal_detail)
        tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
        tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})

        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim healParts = detailList.Where(Function(p) p.heal_item_no = heal_item_no).Select(Function(p) p.heal_part_no).ToList().Distinct()
            dim tmpList = PartList.Where(Function(p) healParts.Contains(p.heal_part_no)).ToList()
            tempPart.AddRange(tmpList)
        End If

        cboPart.DataSource = tempPart
        cboPart.DisplayMember = "item_name"
        cboPart.ValueMember = "heal_part_no"
        cboPart.SelectedIndex = 0

        cboDetail.DataSource = tempDetail
        cboDetail.DisplayMember = "detail_name"
        cboDetail.ValueMember = "heal_detail_no"
        cboDetail.SelectedIndex = 0
    End Sub

    Private Sub cboPart_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboPart.SelectionChangeCommitted
        Dim heal_item_no As String = cboItem.Value
        Dim heal_part_no As String = cboPart.Value 
        If Not String.IsNullOrEmpty(heal_part_no) Then
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If
    End Sub

    'Public Property EmpList As List(Of empp010)
    Private Sub bwLoadEmp_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If
    End Sub

    Private Sub bwLoadEmp_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadEmp.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboCreateId.DataSource = empList
                        cboCreateId.DisplayMember = "emp_name"
                        cboCreateId.ValueMember = "emp_id"
                        cboCreateId.SelectedIndex = 0
                    End Sub)
    End Sub

    Private Sub uc當月訂單療程消耗統計_HandleCreated(sender As Object, e As EventArgs) Handles Me.HandleCreated

    End Sub

    Private Sub cboCreateId_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboCreateId.SelectionChangeCommitted
        _createId = cboCreateId.Value

        If Not bwLoad.IsBusy Then
            ReloadReport()
        End If

    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function
End Class
