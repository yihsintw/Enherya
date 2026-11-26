Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc療程消耗查詢

    Dim pb As New frmLoadingData

    Dim MasterList As List(Of heal_master)
    Dim ItemList As List(Of heal_item)
    Dim DetailList As List(Of heal_detail)
    Dim PartList As List(Of heal_part)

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

    Sub New(RptName As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.ReportName = RptName
    End Sub

    Sub InitLoad()
        Dim svrDate = Factory.ServerDateTime
        ucOrdDateFrom.Year = svrDate.Year
        ucOrdDateFrom.Month = svrDate.Month
        ucOrdDateEnd.Year = svrDate.Year
        ucOrdDateEnd.Month = svrDate.Month

        btnFind.Enabled = False
        bwLoadMaster.RunWorkerAsync()

        Dim temMaster As New List(Of heal_master)
        temMaster.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        cboHealMaster.DataSource = temMaster
        cboHealMaster.DisplayMember = "item_name"
        cboHealMaster.ValueMember = "heal_no"
        cboHealMaster.SelectedIndex = 0

        Dim tempItem As New List(Of heal_item)
        tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        cboHealItem.DataSource = tempItem
        cboHealItem.DisplayMember = "item_name"
        cboHealItem.ValueMember = "heal_item_no"
        cboHealItem.SelectedIndex = 0

        Dim tempPart As New List(Of heal_part)
        tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
        cboHealPart.DataSource = tempPart
        cboHealPart.DisplayMember = "item_name"
        cboHealPart.ValueMember = "heal_part_no"
        cboHealPart.SelectedIndex = 0

        Dim tempDetail As New List(Of heal_detail)
        tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
        cboHealDetail.DataSource = tempDetail
        cboHealDetail.DisplayMember = "detail_name"
        cboHealDetail.ValueMember = "heal_detail_no"
        cboHealDetail.SelectedIndex = 0
    End Sub

    Dim ReportName As String = "療程銷售清單_實收"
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

    Dim ordDateFrom As Date
    Dim ordDateEnd As Date


    Sub LoadData()
        heal_no = cboHealMaster.Value
        heal_item_no = cboHealItem.Value
        heal_part_no = cboHealPart.Value
        heal_detail_no = cboHealDetail.Value
        ord_emp_id = txtOrdEmpName.Tag & ""
        bal_filter = cboBalFilter.Value

        Dim YrFrom = ucOrdDateFrom.Year
        Dim MonFrom = ucOrdDateFrom.Month

        If MonFrom = 0 Then
            MonFrom = 1
        End If
        ordDateFrom = New Date(YrFrom, MonFrom, 1)

        Dim YrEnd = ucOrdDateEnd.Year
        Dim MonEnd = ucOrdDateEnd.Month

        If MonEnd = 0 Then
            MonEnd = 12
        End If
        ordDateEnd = New Date(YrEnd, MonEnd, 1).AddMonths(1).AddDays(-1)

        If Not String.IsNullOrEmpty(txtDoctor.Tag) Then
            doctorId = txtDoctor.Tag
        End If
        hasFacialCopyright = chkFacialCopyRight.Checked

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Dim heal_no As String, heal_item_no As String, heal_part_no As String, heal_detail_no As String _
        , ord_emp_id As String, bal_filter As String

    Dim TreatBalance As List(Of rssp_VP_Treat_ConsumeResult)
    Dim doctorId As String, hasFacialCopyright As Boolean = False

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        TreatBalance = BeautyBase.RptFactory.instance.GetVP_TreatConsume(heal_no,
                                                                         heal_item_no,
                                                                         heal_part_no,
                                                                         heal_detail_no,
                                                                         ord_emp_id,
                                                                         bal_filter,
                                                                         ordDateFrom,
                                                                         ordDateEnd,
                                                                         doctorId, hasFacialCopyright)

    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        cboHealMaster.SelectedIndex = 0
        cboHealItem.SelectedIndex = 0
        cboHealPart.SelectedIndex = 0
        cboHealDetail.SelectedIndex = 0
        txtOrdEmpName.Text = String.Empty
        txtOrdEmpName.Tag = Nothing
        cboBalFilter.SelectedIndex = 0

        txtDoctor.Text = String.Empty
        txtDoctor.Tag = Nothing
        chkFacialCopyRight.Checked = False

        ucOrdDateFrom.Year = DateTime.Today.Year
        ucOrdDateFrom.Year = DateTime.Today.Year

        ucOrdDateFrom.Year = DateTime.Today.Year
        ucOrdDateFrom.Month = DateTime.Today.Month

        ucOrdDateEnd.Year = DateTime.Today.Year
        ucOrdDateEnd.Month = DateTime.Today.Month
    End Sub

    Private Sub btnCustSearch_Click(sender As Object, e As EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        Dim exclist = New String() {"系統管理員", "庫存管理", "委外"}.ToList()
        frm.ExcludeList = exclist
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selEmp = frm.returnRows(0)
            Dim emp_name = selEmp.emp_name
            Dim emp_id = selEmp.emp_id
            txtOrdEmpName.Text = emp_name
            txtOrdEmpName.Tag = emp_id
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()
                        rds = New ReportDataSource(ReportName, TreatBalance)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        Dim param As New ReportParameter("RptHeader", ReportName)
                        ReportViewer1.LocalReport.SetParameters(param)

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth
                        Me.ReportViewer1.RefreshReport()

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        Dim exclist = New String() {"系統管理員", "庫存管理", "委外"}.ToList()
        frm.positionList = New String() {"醫生"}.ToList()
        frm.ExcludeList = exclist

        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selEmp = frm.returnRows(0)
            Dim emp_name = selEmp.emp_name
            Dim emp_id = selEmp.emp_id
            txtDoctor.Text = emp_name
            txtDoctor.Tag = emp_id
        End If
    End Sub

    Private Sub cboMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealItem.SelectionChangeCommitted
        Dim heal_item_no As String = cboHealItem.Value
        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim tempPart As New List(Of heal_part)
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no).ToList
            Dim part_nos = tempDetail.Select(Function(p) p.heal_part_no).ToList()
            tempPart = PartList.Where(Function(p) part_nos.Contains(p.heal_part_no)).ToList()

            For Each item In tempPart
                Dim heal_part_no As String = item.heal_part_no
                Dim dtl_cnt = tempDetail.Where(Function(p) p.heal_part_no = heal_part_no).ToList().Count
                item.item_name = String.Format("{0}({2})", item.item_name, heal_part_no, dtl_cnt)
            Next
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            tempDetail = New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        Else
            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub cboPart_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealPart.SelectionChangeCommitted
        Dim heal_part_no As String = cboHealPart.Value
        Dim heal_item_no As String = cboHealItem.Value
        If Not String.IsNullOrEmpty(heal_part_no) Then
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        Else
            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub bwLoadMaster_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadMaster.DoWork
        MasterList = Treatment.instance.GetHealMasters()

        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        ItemList = Treatment.instance.GetHealItems()
        'ItemList.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        DetailList = Treatment.instance.GetHealDetails()
        'DetailList.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
        PartList = Treatment.instance.GetHealParts(Nothing)

        For Each item In MasterList
            Dim cnt = DetailList.Where(Function(p) p.heal_no = item.heal_no).Count
            item.item_name = String.Format("{0}[{1}]({2})", item.item_name, item.heal_no, cnt)
        Next

        For Each item In ItemList
            Dim cnt = DetailList.Where(Function(p) p.heal_item_no = item.heal_item_no).Count
            item.item_name = String.Format("{0}[{1}]({2})", item.item_name, item.heal_item_no, cnt)
        Next

        For Each item In PartList
            item.item_name = String.Format("{0}[{1}]", item.item_name, item.heal_part_no)
        Next

        For Each item In DetailList
            item.detail_name = String.Format("{0}[{1}]", item.detail_name, item.heal_detail_no)
        Next
    End Sub

    Private Sub bwLoadMaster_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadMaster.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst = MasterList.ToList()
                        lst.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
                        cboHealMaster.DataSource = lst
                        cboHealMaster.DisplayMember = "item_name"
                        cboHealMaster.ValueMember = "heal_no"
                        cboHealMaster.SelectedIndex = 0


                        btnFind.Enabled = True
                    End Sub)
    End Sub

    Private Sub cboHealMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealMaster.SelectionChangeCommitted
        Dim heal_no As String = cboHealMaster.Value
        If Not String.IsNullOrEmpty(heal_no) Then
            Dim tempItem As New List(Of heal_item)
            tempItem = ItemList.Where(Function(p) p.heal_no = heal_no).ToList
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboHealItem.DataSource = tempItem
            cboHealItem.DisplayMember = "item_name"
            cboHealItem.ValueMember = "heal_item_no"
            cboHealItem.SelectedIndex = 0

            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        Else
            Dim tempItem As New List(Of heal_item)
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboHealItem.DataSource = tempItem
            cboHealItem.DisplayMember = "item_name"
            cboHealItem.ValueMember = "heal_item_no"
            cboHealItem.SelectedIndex = 0

            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        End If
    End Sub


End Class
