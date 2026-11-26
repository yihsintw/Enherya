Imports Microsoft.Reporting.WinForms
Imports BeautyDAL

Public Class uc療程銷售清單_實收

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
        bwLoadMaster.RunWorkerAsync()
        Dim svrDate = Factory.ServerDateTime

        Dim temMaster As New List(Of heal_master)
        temMaster.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        cboMaster.DataSource = temMaster
        cboMaster.DisplayMember = "item_name"
        cboMaster.ValueMember = "heal_no"
        cboMaster.SelectedIndex = 0

        Dim tempItem As New List(Of heal_item)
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

        AddHandler Me.FindForm().FormClosing, Sub(sender As Object, e As FormClosingEventArgs)
                                                  If bwLoad IsNot Nothing Then
                                                      bwLoad.Dispose()
                                                      bwLoad = Nothing
                                                  End If
                                                  If bwLoadMaster IsNot Nothing Then
                                                      bwLoadMaster = Nothing
                                                  End If
                                                  If pb IsNot Nothing Then
                                                      pb.Hide()
                                                      pb = Nothing
                                                  End If
                                              End Sub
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
        Dim HealNo As String = cboMaster.Value
        Dim HealItemNo As String = cboItem.Value
        Dim HealDetailNo As String = cboDetail.Value

        dic.Add("Yr", dtpYrMon.Year)
        dic.Add("Mon", dtpYrMon.Month)
        dic.Add("HealNo", HealNo)
        dic.Add("HealItemNo", HealItemNo)
        dic.Add("HealDetailNo", HealDetailNo)

        pb.ShowLoadingBar()

        If Not bwLoad.IsBusy Then
            bwLoad.RunWorkerAsync(dic)
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim Yr As Integer = dic("Yr")
        Dim Mon As Integer = dic("Mon")
        Dim HealNo As String = dic("HealNo")
        Dim HealItemNo As String = dic("HealItemNo")
        Dim HealDetailNo As String = dic("HealDetailNo")

        e.Result = RptFactory.instance.療程銷售清單_實收(Yr, Mon, HealNo, HealItemNo, HealDetailNo)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Dim lst As List(Of rssp_VP_MonthlyHealItemsRealRecResult) = e.Result
        Dim empID As String = txtOrdEmpName.Tag & ""
        Dim createName As String = txtOrdEmpName.Text & ""
        If Not String.IsNullOrEmpty(createName) Then
            lst = lst.Where(Function(p) p.create_name = createName).ToList
        End If
        BeginInvoke(Sub()

                        Dim rds As ReportDataSource = Nothing
                        ReportViewer1.LocalReport.DataSources.Clear()

                        rds = New ReportDataSource(ReportName, lst)
                        ReportViewer1.LocalReport.DataSources.Add(rds)

                        'Dim rptDate As String = String.Format("報表月份 {0} 年 {1} 月:", ucDateFrom.Year, ucDateFrom.Month)
                        'ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("rptDate", rptDate)})

                        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                        ReportViewer1.ZoomMode = ZoomMode.PageWidth
                        Me.ReportViewer1.RefreshReport()

                        pb.Hide()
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
        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no).ToList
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

    Private Sub bwLoadMaster_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadMaster.DoWork
        MasterList = Treatment.instance.GetHealMasters
        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        ItemList = Treatment.instance.GetHealItems
        'ItemList.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
        DetailList = Treatment.instance.GetHealDetails
        'DetailList.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
    End Sub

    Private Sub bwLoadMaster_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadMaster.RunWorkerCompleted
        BeginInvoke(Sub()
                        MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部", .full_name = "全部"})
                        cboMaster.DataSource = MasterList
                        cboMaster.DisplayMember = "full_name"
                        cboMaster.ValueMember = "heal_no"
                        cboMaster.SelectedIndex = 0



                    End Sub)
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function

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
        Else
            txtOrdEmpName.Text = String.Empty
            txtOrdEmpName.Tag = Nothing
        End If
    End Sub

    Private Sub uc療程銷售清單_實收_ParentChanged(sender As Object, e As EventArgs) Handles Me.ParentChanged
        If Me.Parent Is Nothing Then
            If bwLoad IsNot Nothing Then
                bwLoad.Dispose()
                bwLoad = Nothing
            End If
            If bwLoadMaster IsNot Nothing Then
                bwLoadMaster = Nothing
            End If
            If pb IsNot Nothing Then
                pb.Hide()
                pb = Nothing
            End If
        End If
    End Sub

End Class
