Imports Microsoft.Reporting.WinForms
Imports BeautyDAL
Imports System.ComponentModel

Public Class uc手術執行查詢
    Enum enuFormName
        ucRevenue_State
    End Enum
    Dim pb As New frmLoadingData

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

    Public IsRedo As Boolean = False

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        InitLoad()
        LoadReportDefinition()
    End Sub
    Private MainReportFileName As String = ""
    Private ReportName As String = ""
    Sub InitLoad()
        With DateTime.Today
            'dtpOrderDateFrom.Year = .Year
            'dtpOrderDateFrom.Month = .Month
            'dtpOrderDateEnd.Year = .Year
            'dtpOrderDateEnd.Month = .Month

            dtpExecDateFrom.Year = .Year
            dtpExecDateFrom.Month = .Month
            dtpExecDateEnd.Year = .Year
            dtpExecDateEnd.Month = .Month
        End With

        ddlOrderBy.SelectedIndex = 0
        ReportName = "手術執行查詢"
        MainReportFileName = String.Format("{0}.rdlc", ReportName)

        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadReportDefinition()
        Dim eResource As System.Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim proj_name As String = "Clinic13"
        Try
            If eResource IsNot Nothing Then
                proj_name = eResource.GetName().Name.ToString()
            End If
        Catch ex As Exception

        End Try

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
        'bwLoadEmp.RunWorkerAsync()


        'btnFind.PerformClick()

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


    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If pickedProdItems.Count = 0 Then
            MessageBox.Show("手術耗材必須至少選取1項", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        LoadData()
    End Sub

    Function OrderDateHasValue() As Boolean
        Return (OrderDateFrom.HasValue AndAlso OrderDateEnd.HasValue)
    End Function

    Function ExecDateHasValue() As Boolean
        Return (ExecDateFrom.HasValue AndAlso ExecDateEnd.HasValue)
    End Function


    Private YearProperty As Integer, MonthProperty As Integer
    Sub LoadData()
        ExecDateFrom = Nothing
        ExecDateEnd = Nothing
        OrderDateFrom = Nothing
        OrderDateEnd = Nothing
        If dtpExecDateFrom.HasValue Then
            ExecDateFrom = dtpExecDateFrom.GetFirstDayOfTheMonth
        End If
        If dtpExecDateEnd.HasValue Then
            ExecDateEnd = dtpExecDateEnd.GetLastDayOfTheMonth
        End If
        If dtpOrderDateFrom.HasValue Then
            OrderDateFrom = dtpOrderDateFrom.GetFirstDayOfTheMonth
        End If
        If dtpOrderDateEnd.HasValue Then
            OrderDateEnd = dtpOrderDateEnd.GetLastDayOfTheMonth
        End If

        OrderNum = (txtOrderNum.Text & "").Trim()

        HealItemNo = cboHealDetail.Value
        If String.IsNullOrEmpty(HealItemNo) Then
            HealItemNo = cboHealPart.Value
            If Not String.IsNullOrEmpty(HealItemNo) Then
                HealItemNo = $"{cboHealItem.Value}-{HealItemNo}"
            Else
                HealItemNo = cboHealItem.Value
                If String.IsNullOrEmpty(HealItemNo) Then
                    HealItemNo = cboHealMaster.Value
                End If
            End If
        End If

        CustId = txtCustName.Tag & ""
        DocId = txtDocName.Tag & ""
        CreateId = txtEmpName.Tag & ""
        ReferralName = (txtReferralName.Text & "").Trim()

        If ddlOrderBy.SelectedIndex >= 0 Then
            OrderBy = ddlOrderBy.Value
        End If

        If Not ExecDateHasValue() AndAlso
                Not OrderDateHasValue() AndAlso
                String.IsNullOrEmpty(OrderNum) AndAlso
                String.IsNullOrEmpty(HealItemNo) AndAlso
                String.IsNullOrEmpty(CustId) AndAlso
                String.IsNullOrEmpty(DocId) AndAlso
                String.IsNullOrEmpty(CreateId) AndAlso
                String.IsNullOrEmpty(ReferralName) Then

            MessageBox.Show("至少要提供一種查詢條件", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        IsRedo = chkREDOList.Checked

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If

    End Sub

    Public Property CustId As String
    Public Property OrderNum As String
    Public Property DocId As String
    Public Property CreateId As String
    Public Property HealItemNo As String
    Public Property ExecDateFrom As Date? = Nothing
    Public Property ExecDateEnd As Date? = Nothing
    Public Property OrderDateFrom As Date? = Nothing
    Public Property OrderDateEnd As Date? = Nothing
    Public Property ReferralName As String
    Public Property OrderBy As String = "ExecDate"

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim lst = RptFactory.instance.手術執行查詢(CustId,
                                             OrderNum,
                                             DocId,
                                             CreateId,
                                             HealItemNo,
                                             ExecDateFrom,
                                             ExecDateEnd,
                                             OrderDateFrom,
                                             OrderDateEnd,
                                             ReferralName,
                                             IsRedo)

        Select Case OrderBy
            Case "OrderDate"
                lst = lst.OrderBy(Function(f) f.order_date).ToList()
            Case "OrderNum"
                lst = lst.OrderBy(Function(f) f.order_num).ToList()
            Case "CustName"
                lst = lst.OrderBy(Function(f) f.cust_name).ToList()
            Case "ItemName"
                lst = lst.OrderBy(Function(f) f.comb_names).ToList()
            Case "DocName"
                lst = lst.OrderBy(Function(f) f.doctor_names).ToList()
            Case "ReferralName"
                lst = lst.OrderBy(Function(f) f.referral_name).ToList()
            Case "CreateName"
                lst = lst.OrderBy(Function(f) f.create_name).ToList()
            Case Else
                lst = lst.OrderBy(Function(f) f.execute_date).ToList()
        End Select

        'For i As Integer = 0 To lst.Count - 1
        '    lst(i).line_num = i + 1
        'Next
        e.Result = lst
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Try
                            Dim lst As List(Of rssp_VP_OpExecSearchResult) = e.Result

                            Dim rds As ReportDataSource = Nothing
                            ReportViewer1.LocalReport.DataSources.Clear()

                            rds = New ReportDataSource(ReportName, lst)
                            ReportViewer1.LocalReport.DataSources.Add(rds)

                            'Dim RptHeader As String = String.Format("{0} 年 {1} 月 {2}", dtpYrMon.Year, dtpYrMon.Month, ReportName)
                            Dim RptHeader As String = String.Format("{0}", ReportName)

                            ReportViewer1.LocalReport.SetParameters(New ReportParameter() {New ReportParameter("RptHeader", RptHeader)})

                            ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                            ReportViewer1.ZoomMode = ZoomMode.PageWidth

                            Me.ReportViewer1.RefreshReport()
                        Catch ex As Exception
                        Finally
                            pb.Hide()
                        End Try




                    End Sub)
    End Sub

    Dim empList As List(Of empp010) = Nothing
    Private Sub bwLoadEmp_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadEmp.DoWork
        If empList Is Nothing Then
            empList = Emp.GetAllEmployees
            empList.Insert(0, New empp010 With {.emp_id = "", .emp_name = "全部"})
        End If
    End Sub

    Overrides Function GetDatePicker() As BaseUserControl
        Return dtpYrMon
    End Function

    Private pickedProdItems As New List(Of prod_record)

    Private Sub btnEmpSearch_Click(sender As Object, e As EventArgs) Handles btnEmpSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        Dim exclist = New String() {"系統管理員", "庫存管理", "委外"}.ToList()
        frm.ExcludeList = exclist
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selEmp = frm.returnRows(0)
            Dim emp_name = selEmp.emp_name
            Dim emp_id = selEmp.emp_id
            txtEmpName.Text = emp_name
            txtEmpName.Tag = emp_id
        End If
    End Sub

    Private Sub btnClearCreateName_Click(sender As Object, e As EventArgs) Handles btnClearCreateName.Click
        txtEmpName.Text = String.Empty
        txtEmpName.Tag = Nothing
    End Sub

    Private Sub btnDoctorSearch_Click(sender As Object, e As EventArgs) Handles btnDoctorSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        Dim posList As List(Of String) = {"醫師", "醫生"}.ToList
        frm.positionList = posList

        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selEmp = frm.returnRows(0)
            Dim emp_name = selEmp.emp_name
            Dim emp_id = selEmp.emp_id
            txtDocName.Text = emp_name
            txtDocName.Tag = emp_id
        End If
    End Sub

    Private Sub btnClearDocName_Click(sender As Object, e As EventArgs) Handles btnClearDocName.Click
        txtDocName.Text = String.Empty
        txtDocName.Tag = Nothing
    End Sub

    Private Sub btnCustSearch_Click(sender As Object, e As EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.frmSimpleCustomerList(Selectors.frmSimpleCustomerList.enuSelectMode.SingleSelect)
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selCust = frm.ReturnRow
            Dim cust_name = selCust.cust_name
            Dim cust_id = selCust.cust_id
            txtCustName.Text = cust_name
            txtCustName.Tag = cust_id
        End If
    End Sub

    Private Sub btnClearHealItem_Click(sender As Object, e As EventArgs) Handles btnClearHealItem.Click
        txtCustName.Text = String.Empty
        txtCustName.Tag = Nothing
    End Sub

    Private Sub btnClearOrderNum_Click(sender As Object, e As EventArgs) Handles btnClearOrderNum.Click
        txtOrderNum.Text = String.Empty
        txtOrderNum.Tag = Nothing
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs)
        Dim frm As New Selectors.frm手術使用耗材清單_查詢()
        If pickedProdItems Is Nothing Then
            pickedProdItems = New List(Of prod_record)
        End If
        frm.PickedProdItems = pickedProdItems

        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selectedItems = frm.returnRows
            pickedProdItems.Clear()
            pickedProdItems.AddRange(selectedItems)



            If pickedProdItems.Count > 0 Then
                btnFind.PerformClick()
            End If
            'IsDataDirty = True
        End If
    End Sub

    Public Property MasterList As List(Of heal_master)
    Public Property ItemList As List(Of heal_item)
    Public Property DetailList As List(Of heal_detail)
    Public Property PartList As List(Of heal_part)


    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        MasterList = Treatment.instance.GetHealMasters().Where(Function(f) {"01", "02"}.Contains(f.heal_no)).ToList()
        ItemList = Treatment.instance.GetHealItems()
        DetailList = Treatment.instance.GetHealDetails()
        PartList = Treatment.instance.GetHealParts(Nothing)

        'For Each item In MasterList
        '    item.ItemNamewNo = String.Format("[{0}]{1}", item.heal_no, item.item_name)
        'Next
        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})

        'For Each item In ItemList
        '    item.ItemNamewNo = String.Format("[{0}]{1}", item.heal_item_no, item.item_name)
        'Next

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

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        'Dim masterItems = MasterList.Where(Function(f) {"01", "02"}.Contains(f.heal_no)).ToList()
                        'masterItems.Insert(0, New heal_master With {.heal_no = "", .item_name = "", .full_name = "", .ItemNamewNo = ""})
                        'cboHealMaster.DataSource = masterItems
                        'cboHealMaster.DisplayMember = "ItemNamewNo"
                        'cboHealMaster.ValueMember = "heal_no"
                        'cboHealMaster.Update()

                        'Dim healItems As New List(Of heal_item)
                        'healItems.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "", .ItemNamewNo = ""})
                        'cboHealItem.DataSource = healItems
                        'cboHealItem.DisplayMember = "ItemNamewNo"
                        'cboHealItem.ValueMember = "heal_item_no"
                        'cboHealItem.Update()

                        'cboHealItem.SelectedIndex = 0

                        'cboHealMaster.SelectedIndex = 0


                        Dim lst = MasterList.ToList()
                        lst.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
                        cboHealMaster.DataSource = lst
                        cboHealMaster.DisplayMember = "item_name"
                        cboHealMaster.ValueMember = "heal_no"
                        cboHealMaster.SelectedIndex = 0

                    End Sub)
    End Sub

    Private Sub UltraButton6_Click(sender As Object, e As EventArgs) Handles UltraButton6.Click
        cboHealMaster.SelectedIndex = 0
        cboHealMaster_SelectionChangeCommitted(cboHealMaster, Nothing)
    End Sub

    Private Sub btnClearOrderDate_Click(sender As Object, e As EventArgs) Handles btnClearOrderDate.Click
        dtpOrderDateFrom.CleanData()
        dtpOrderDateEnd.CleanData()
    End Sub

    Private Sub btnClearExecDate_Click(sender As Object, e As EventArgs) Handles btnClearExecDate.Click
        dtpExecDateFrom.CleanData()
        dtpExecDateEnd.CleanData()
    End Sub

    Private Sub btnFind_Click_1(sender As Object, e As EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

    Private Sub uc手術執行查詢_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnFind.PerformClick()
        End Select
    End Sub

    Private Sub btnRemoveReferralName_Click(sender As Object, e As EventArgs) Handles btnRemoveReferralName.Click
        txtReferralName.Text = String.Empty
    End Sub

    Private Sub cboHealMaster_SelectionChanged(sender As Object, e As EventArgs) Handles cboHealMaster.SelectionChanged
        'If cboHealMaster.SelectedIndex = 0 Then
        '    Dim healItems As New List(Of heal_item)
        '    healItems.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "", .ItemNamewNo = ""})
        '    cboHealItem.DataSource = healItems
        '    cboHealItem.DisplayMember = "ItemNamewNo"
        '    cboHealItem.ValueMember = "heal_item_no"
        '    cboHealItem.Update()
        '    cboHealItem.SelectedIndex = 0
        'ElseIf cboHealMaster.SelectedIndex > 0 Then
        '    Dim healNo As String = cboHealMaster.Value

        '    Dim healItems As List(Of heal_item) = ItemList.Where(Function(f) f.heal_no = healNo).ToList()
        '    healItems.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "", .ItemNamewNo = ""})
        '    cboHealItem.DataSource = healItems
        '    cboHealItem.DisplayMember = "ItemNamewNo"
        '    cboHealItem.ValueMember = "heal_item_no"
        '    cboHealItem.Update()
        '    cboHealItem.SelectedIndex = 0
        'Else

        'End If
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

    Private Sub cboHealItem_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealItem.SelectionChangeCommitted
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

    Private Sub cboHealPart_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealPart.SelectionChangeCommitted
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


End Class
