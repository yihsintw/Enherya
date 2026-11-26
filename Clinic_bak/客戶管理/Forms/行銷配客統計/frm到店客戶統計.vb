Imports System.ComponentModel
Imports System.IO
Imports Infragistics.Win.UltraWinCalcManager

Public Class frm到店客戶統計
    Public Property AppCode As String = ""
    Public Property SourceList As List(Of CustomerDailyInquerySource)
    Public Property ItemList As List(Of CustomerDailyInqueryItem)
    Dim CompanyID As Integer

    Sub InitialGrid()


    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "列印"
                Dim lst As New List(Of sp_GetCustomerDistributionCustomerDateRangeInputResult)
                For Each gr In grdStat.Rows
                    lst.Add(gr.Tag)
                Next
                ReportTables.dt到店客戶統計 = lst
                Dim frm As New frm行銷配客列印(frm行銷配客列印.enuReportType.到店客戶統計)
                frm.ReportSource = ReportTables.dt到店客戶統計
                frm.ReportHeader = "到店客戶統計"
                frm.Show()
            Case "關閉"
                Me.Close()

        End Select
    End Sub
    Dim pb As New frmLoadingData

    Public Property EmpID As String
    Public Property EmpName As String

    Sub InitialLoad()
        cboEditor.Enabled = False
        cboEditor.SelectedIndex = 0
        cboOrderStatus.SelectedIndex = 0

        If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            btnAdvSearch.Visible = True
        Else
            btnAdvSearch.Visible = False
        End If


        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False

        If Emp.Permission(AppCode, Emp.enuPermissionType.enable_print, False, "", True) Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End If



        EmpID = CurrentUser.instance.LoginInfo.emp_id
        EmpName = CurrentUser.instance.LoginInfo.emp_name

        Dim svrdate = Factory.ServerDateTime
        ucYM.Year = svrdate.Year
        ucYM.Month = svrdate.Month


        CompanyID = SysInfo.CompanyInfo.store_id

        UpdateLabelInqueryMonth()

        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Sub InitialDT小編配客統計()
        dt小編配客統計 = New DataTable
        dt小編配客統計.Columns.Add(New DataColumn() With {.ColumnName = "ItemName", .DataType = GetType(String)})
        dt小編配客統計.Columns.Add(New DataColumn() With {.ColumnName = "TaipeiCount", .DataType = GetType(String)})
        dt小編配客統計.Columns.Add(New DataColumn() With {.ColumnName = "KaohsiungCount", .DataType = GetType(String)})
        dt小編配客統計.Columns.Add(New DataColumn() With {.ColumnName = "TainanCount", .DataType = GetType(String)})

        dt小編配客統計.Columns.Add(New DataColumn() With {.ColumnName = "InqueryCount", .DataType = GetType(String)})
        dt小編配客統計.Columns.Add(New DataColumn() With {.ColumnName = "DistCount", .DataType = GetType(String)})
    End Sub

    Public Property EditorName As String

    Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)
    Private Sub frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()
    End Sub

    'Sub UpdateInqueryDateLabel()
    '    Dim selectedYM As String = String.Format("{0} 年 {1} 月", ucYM.Year, ucYM.Month)
    '    lblDate.Text = String.Format("查詢區間:{0} (小編: {1})", selectedYM, SelectedEditorName)
    'End Sub

    Public Property EditorList As List(Of AppointmentOnlineEditor)
    Dim IsCurrentUserEditor As Boolean = False
    Dim UserAsEditor As String
    Dim InqueryNameList As New List(Of String)
    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        'Dim empID = CurrentUser.instance.LoginInfo.emp_id
        'EditorList = ScheduleFactory.GetAppointmentOnlineEditors()
        'Dim ed = EditorList.FirstOrDefault(Function(p) p.EmpId = empID)
        'If ed IsNot Nothing Then
        '    IsCurrentUserEditor = True
        '    UserAsEditor = ed.EditorName
        'Else
        '    IsCurrentUserEditor = False
        '    UserAsEditor = String.Empty
        'End If
        InqueryNameList = New List(Of String)
        Dim lst = BeautyBase.CustInqFactory.Instance.GetInqueryItemList()
        For Each item In lst.OrderBy(Function(p) p.SortBy)
            InqueryNameList.Add(item.ItemName)
        Next
    End Sub

    Public Property StatList As List(Of sp_GetCustomerDistributionCustomerDateRangeInputResult)
    Public Property DistributionList As List(Of CustomerDistribution)

    Public Property DateFrom As Date? = Nothing
    Public Property DateEnd As Date? = Nothing
    Public Property InqueryNames As List(Of String) = Nothing
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim rs As New ReturnStatus
        Try
            StatList = CustInqFactory.Instance.Get到店客戶統計(DateFrom, DateEnd, CreateUserID, EditorName, OrderStatus, InqueryNames)

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            If LoadEditorList() Then
                                LoadGrid()
                            Else
                                dsStat.Rows.Clear()
                                Factory.ShowBalloonTip("查無記錄")
                            End If

                            pb.Hide()
                        Else
                            pb.Hide()
                            MessageBox.Show(rs.message, "錯誤訊息", MessageBoxButtons.OK)
                        End If

                    End Sub)

    End Sub


    Sub RefreshGrid()
        Try


            grdStat.Update()
        Catch ex As Exception

        End Try

    End Sub

    Dim dt小編配客統計 As New DataTable
    Sub LoadGrid()
        Dim lst = StatList
        EditorName = cboEditor.Value
        If Not String.IsNullOrEmpty(EditorName) Then
            lst = lst.Where(Function(p) p.EditorName = EditorName).ToList()
        End If
        lst = lst.OrderBy(Function(p) p.RegisterDate).ToList()

        dsStat.Rows.Clear()
        dsStat.Rows.SetCount(lst.Count)

        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdStat.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim dc As sp_GetCustomerDistributionCustomerDateRangeInputResult = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("CustName", dc.CustName)
            gr.Cells("CustName").ToolTipText = String.Format("客戶編號:{0}", dc.CustID & "")
            If Not String.IsNullOrEmpty(dc.CustID) Then
                gr.Cells("CustName").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
                gr.Cells("CustName").Appearance.Cursor = Cursors.Hand
                gr.Cells("CustName").Appearance.ForeColor = Color.Blue
            End If
            dr.SetCellValue("InqueryName", dc.InqueryName)
            If dc.RegisterDate.HasValue Then
                dr.SetCellValue("RegisterDate", dc.RegisterDate.Value.ToString("yyyy年MM月dd日"))
            End If

            dr.SetCellValue("OrderNum", dc.OrderNum)
            If Not String.IsNullOrEmpty(dc.OrderNum) Then
                dr.SetCellValue("SalePrice", dc.SalePrice)
                dr.SetCellValue("Payment", dc.Payment)

                gr.Cells("OrderNum").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
                gr.Cells("OrderNum").Appearance.Cursor = Cursors.Hand
                gr.Cells("OrderNum").Appearance.ForeColor = Color.Blue
            End If
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("EditorName", dc.EditorName)

            If dc.Confirmed.Value AndAlso Not dc.CheckLocal.Value Then
                '在第一階段客戶資料判斷即confirmed
                gr.Appearance.BackColor = Color.FromArgb(255, 224, 255, 224)
            ElseIf dc.CheckLocal.Value Then
                '需要在回診所資料庫判斷是否客戶為小編分配
                gr.Appearance.BackColor = Color.FromArgb(255, 224, 224, 255)
            End If
            If String.IsNullOrEmpty(dc.OrderNum) Then
                gr.Appearance.BackColor = Color.FromArgb(255, 255, 224, 224)
            End If
            If dc.Birthday.HasValue Then
                dr.SetCellValue("Birthday", dc.Birthday.Value.ToString("yyyy/MM/dd"))
            End If
            dr.SetCellValue("Phone", dc.Phone)
            gr.Update()
        Next
        grdStat.DisplayLayout.Bands(0).Columns("RegisterDate").SortIndicator = SortIndicator.Ascending

        grdStat.Update()
        Dim regCount = lst.Select(Function(p) p.CustName).Distinct().ToList().Count
        Dim hasOrderCount = lst.Where(Function(p) Not String.IsNullOrEmpty(p.OrderNum)).Select(Function(p) p.CustName).Distinct().ToList().Count
        Dim noOrderCount = lst.Where(Function(p) String.IsNullOrEmpty(p.OrderNum)).Select(Function(p) p.CustName).Distinct().ToList().Count

        lblRegCount.Text = regCount
        Dim percHasOrder = IIf(regCount > 0, Math.Round(hasOrderCount / regCount, 2), 0)
        lblHasOrderCount.Text = String.Format("{0} ({1:0%})", hasOrderCount, percHasOrder)
        Dim percNoOrder = IIf(regCount > 0, Math.Round(noOrderCount / regCount, 2), 0)
        lblNoOrderCount.Text = String.Format("{0} ({1:0%})", noOrderCount, percNoOrder)

        ReportTables.dt到店客戶統計 = lst

        If lst.Count > 0 Then
            Factory.ShowBalloonTip(String.Format("{0} 載入完成", lblDate.Text))
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
        Else
            Factory.ShowBalloonTip("查無記錄")
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
        End If

    End Sub

    Function LoadEditorList() As Boolean
        Dim retval = False
        Dim editors = StatList.Select(Function(p) p.EditorName).Distinct().ToList()
        Dim lst As New List(Of LookupString)

        lst.Add(New LookupString With {.descr = "全部", .code = ""})
        For Each item In editors
            lst.Add(New LookupString With {.descr = item, .code = item})
        Next
        cboEditor.DataSource = lst
        cboEditor.DisplayMember = "descr"
        cboEditor.ValueMember = "code"

        If IsCurrentUserEditor Then
            If editors.Where(Function(p) Trim(p & "").ToUpper() = Trim(UserAsEditor & "").ToUpper).Any Then
                retval = True
            End If
        End If

        If retval Then
            'cboEditor.SelectedText = UserAsEditor
            For Each item In cboEditor.Items
                If Trim(item.DataValue & "").ToUpper() = UserAsEditor Then
                    cboEditor.SelectedItem = item
                    Exit For
                End If
            Next
        Else
            cboEditor.SelectedIndex = 0
        End If

        If Emp.Permission("DISTSALESTAT", Emp.enuPermissionType.enable_viewall, False, "", True) Then
            '可檢視全部
            cboEditor.Enabled = True
            retval = True
        Else
            cboEditor.Enabled = False
        End If

        Return retval
    End Function

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs)
        UpdateLabelInqueryMonth()
    End Sub

    Private Sub rbnDaily_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateLabelInqueryMonth()
        End If
    End Sub

    Private Sub rbnWeekly_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateLabelInqueryMonth()
        End If
    End Sub

    Private Sub rbnMonthly_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateLabelInqueryMonth()
        End If
    End Sub

    Private Sub rbnYearly_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateLabelInqueryMonth()
        End If
    End Sub

    Public Property SelectedEditor As String
    Public Property SelectedEditorName As String
    Private Sub btnLoad_Click_1(sender As Object, e As EventArgs)

        LoadData()
    End Sub
    ''' <summary>
    ''' 到店月份
    ''' </summary>
    Dim RegMonth As Integer
    ''' <summary>
    ''' 到店年份
    ''' </summary>
    Dim RegYear As Integer
    ''' <summary>
    ''' 處理人員ID
    ''' </summary>
    Dim CreateUserID As String = ""
    ''' <summary>
    ''' 處理人員姓名
    ''' </summary>
    Dim CreateUserName As String = ""
    ''' <summary>
    ''' 成交狀態
    ''' </summary>
    Dim OrderStatus As String

    Sub LoadData()

        RegYear = ucYM.Year
        RegMonth = ucYM.Month
        DateFrom = New Date(RegYear, RegMonth, 1)
        DateEnd = DateFrom.Value.AddMonths(1).AddDays(-1)
        CreateUserID = ""
        CreateUserName = ""
        EditorName = ""
        OrderStatus = ""
        InqueryNames = Nothing
        If txtCreateUser.Tag IsNot Nothing Then
            Dim emp As empp010 = txtCreateUser.Tag
            CreateUserID = emp.emp_id
            CreateUserName = emp.emp_name
        End If
        cboEditor.SelectedIndex = 0
        EditorName = cboEditor.Value
        cboEditor.Enabled = False

        OrderStatus = cboOrderStatus.Value

        If Not bwLoad.IsBusy Then
            'UpdateLabelInqueryMonth()

            pb.ShowLoadingBar("載入統計")
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadDataAdv()
        EditorName = ""
        cboEditor.SelectedIndex = 0
        EditorName = cboEditor.Value
        cboEditor.Enabled = False
        If Not bwLoad.IsBusy Then
            'UpdateLabelInqueryMonth()

            pb.ShowLoadingBar("載入統計")
            bwLoad.RunWorkerAsync()
        End If
    End Sub


    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        btnAnalysis.Enabled = True
                    End Sub)
    End Sub



    Function UpdateInquery(inq As CustomerDailyInquery) As ReturnStatus
        If Not bwUpdate.IsBusy Then
            bwUpdate.RunWorkerAsync(inq)
        End If
    End Function


    Private Sub grdNewCust_KeyUp(sender As Object, e As KeyEventArgs)
        Select Case e.KeyCode
            Case Keys.Enter
                grdStat.PerformAction(UltraGridAction.ExitEditMode)
            Case Keys.Tab
                'grdNewCust.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub grdNewCust_Paint(sender As Object, e As PaintEventArgs)
        Try
            'If InqueryList IsNot Nothing AndAlso InqueryList.Count > 0 Then
            '    If SelectedEditor = EmpID Then
            '        UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Visible = True
            '        UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Enabled = True
            '    Else
            '        UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Visible = False
            '    End If

            'Else
            '    UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Visible = False
            'End If
            UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Visible = False
        Catch ex As Exception

        End Try

    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim inq = e.Argument
        Dim rs = CustInqFactory.Instance.UpdateInquery(inq)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("儲存成功")
                        Else
                            MessageBox.Show(rs.message, "變更失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwDeleteDailyInquery_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteDailyInquery.DoWork
        Dim rs = CustInqFactory.Instance.DeleteInquery(EmpID, dateEnd)
        e.Result = rs
    End Sub

    Private Sub bwDeleteDailyInquery_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDeleteDailyInquery.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            'InitialGrid()
                            'LoadData()
                            'btnLoad.PerformClick()
                            'LoadData()

                            Factory.ShowBalloonTip("更新成功" & vbCrLf & "請重新載入表單")
                        Else
                            MessageBox.Show(rs.message, "更新表單失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwInitialInquery_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitialInquery.DoWork
        'Dim rs = CustInqFactory.Instance.InitialInquery(EmpID, dateEnd, InqueryList)
        'e.Result = rs
    End Sub

    Private Sub bwInitialInquery_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitialInquery.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            RefreshGrid()
                        Else
                            MessageBox.Show(rs.message, "初始化失敗", MessageBoxButtons.OK)
                        End If
                        pb.Hide()
                    End Sub)
    End Sub

    ''' <summary>
    ''' 載入Inquery明細
    ''' </summary>
    ''' <param name="sourceName"></param>
    ''' <param name="itemName"></param>
    Sub LoadInqueryDetail(sourceName As String, itemName As String)

    End Sub

    Public Property SelectedSourceName As String
    Public Property SelectedItemName As String


    Dim SelectedInqueryKey As Guid? = Nothing
    Dim SelectedCountryName As String = Nothing
    Dim SelectedCityName As String = Nothing
    Dim SelectedInquery As CustomerDailyInquery = Nothing


    Sub LoadDistritionList(inqueryKey As Guid, countryName As String, cityName As String)
        If Not bwLoadDist.IsBusy Then
            SelectedInqueryKey = inqueryKey
            SelectedCountryName = countryName
            SelectedCityName = cityName
            pb.ShowLoadingBar("載入配客表")
            bwLoadDist.RunWorkerAsync()
        End If
    End Sub

    Private Sub grdInqueryDetail_Paint(sender As Object, e As PaintEventArgs)


    End Sub

    Public Property DistList As New List(Of CustomerDistribution)

    Private Sub bwLoadDist_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadDist.DoWork
        DistList = CustInqFactory.Instance.GetDistributionList(SelectedInqueryKey, SelectedCountryName, SelectedCityName)
    End Sub

    Private Sub bwLoadDist_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadDist.RunWorkerCompleted

    End Sub


    Private Sub btnAddDist_Click(sender As Object, e As EventArgs)
        Dim frm As New frm配客單()
        frm.SelectedInquery = SelectedInquery
        frm.EditorName = SelectedInquery.EditorName

        If frm.ShowDialog(Me) = DialogResult.OK Then
            If Not bwUpdateDist.IsBusy Then
                pb.ShowLoadingBar("新增配客表")
                bwUpdateDist.RunWorkerAsync(frm.ReturnDist)
            End If
        End If
    End Sub



    Private Sub bwUpdateDist_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateDist.DoWork
        Dim dist As CustomerDistribution = e.Argument
        Dim rs = CustInqFactory.Instance.UpdateCustomerDistribution(dist)
        Select Case dist.RecordState
            Case BaseBeauty.enuRecordState.Inserted
                rs.Tag = "insert"
            Case BaseBeauty.enuRecordState.Deleted
                rs.Tag = "delete"
                If rs.IsSuccess Then
                    Dim distKey = dist.DistKey
                    Dim delItem = DistList.FirstOrDefault(Function(p) p.DistKey = distKey)
                    If delItem IsNot Nothing Then
                        DistList.Remove(delItem)
                    End If
                End If
        End Select
        e.Result = rs
    End Sub

    Private Sub frm配客資料統計_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwInitialInquery = Nothing
        bwLoad = Nothing
        bwInitLoad = Nothing

        pb.Hide()
        pb.Dispose()
        pb = Nothing
    End Sub

    Dim inqueryYear_1 As Integer
    Dim inqueryMonth_1 As Integer
    Dim inqueryItemName As String
    Private Sub btnSearch_Click(sender As Object, e As EventArgs)
        'LoadSearch()
    End Sub

    Public Property ClinicInqueryList As New List(Of CustomerDistribution)
    Private Sub bwLoad_1_DoWork(sender As Object, e As DoWorkEventArgs)
        bwClinicInqueryList = CustInqFactory.Instance.GetClinicMonthlyDistribution(inqueryYear_1, inqueryMonth_1, inqueryItemName)
        ClinicInqueryList = ClinicInqueryList.Where(Function(p) p.CompanyID = EditorName).ToList
    End Sub

    Private Sub bwLoad_1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs)
        BeginInvoke(Sub()
                        pb.Hide()

                    End Sub)
    End Sub

    Private Sub UcYM_YearValueChanged(sender As Object, e As EventArgs)
        UpdateLabelInqueryMonth()
    End Sub

    Private Sub ucYM_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub ucYM_MonthSelectChangeCommented(sender As Object, e As EventArgs)
        UpdateLabelInqueryMonth()
    End Sub

    Sub UpdateLabelInqueryMonth()
        RegYear = ucYM.Year
        RegMonth = ucYM.Month
        Dim editorName As String = cboEditor.Text
        lblDate.Text = String.Format("到店客戶統計(到店區間: {0}年{1}月)", RegYear, RegMonth)
    End Sub

    Private Sub BtnAnalysis_Click(sender As Object, e As EventArgs) Handles btnAnalysis.Click
        LoadData()
    End Sub

    Private Sub cboClinic_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboEditor.SelectionChangeCommitted
        UpdateLabelInqueryMonth()

        LoadGrid()
    End Sub

    Private Sub grdStat_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdStat.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "CustName"
                Dim dc As sp_GetCustomerDistributionCustomerDateRangeInputResult = e.Cell.Row.Tag
                Dim custID = dc.CustID & ""
                If Not String.IsNullOrEmpty(custID) Then
                    FrmOrderSearch.ShowOrdersByCustID(custID)
                End If
            Case "OrderNum"
                Dim dc As sp_GetCustomerDistributionCustomerInputResult = e.Cell.Row.Tag
                Dim orderNum = dc.OrderNum & ""
                Dim custID = dc.CustID
                If Not String.IsNullOrEmpty(orderNum) Then
                    If Not orderNum.Contains(",") Then
                        FrmOrderSearch.ShowOrdersByOrderNum(orderNum)
                    Else
                        If Not String.IsNullOrEmpty(custID) Then
                            FrmOrderSearch.ShowOrdersByCustID(custID)
                        End If

                    End If

                End If
        End Select
    End Sub

    Private Sub btnDeleteOrderCreateUser_Click(sender As Object, e As EventArgs) Handles btnDeleteOrderCreateUser.Click
        txtCreateUser.Text = String.Empty
        txtCreateUser.Tag = Nothing
    End Sub

    Private Sub btnAddrGen_Click(sender As Object, e As EventArgs) Handles btnAddrGen.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim ems = frm.returnRows()
            If ems.Count > 0 Then
                Dim em = ems(0)
                Dim empID = em.emp_id
                Dim empName = em.emp_name
                txtCreateUser.Text = empName
                txtCreateUser.Tag = em
            End If

        End If
    End Sub

    Private Sub btnAdvSearch_Click(sender As Object, e As EventArgs) Handles btnAdvSearch.Click
        Dim frm As New frm到店客戶統計進階查詢
        frm.InqueryNameList = InqueryNameList
        frm.ucDateFrom.Year = ucYM.Year
        frm.ucDateFrom.Month = ucYM.Month
        frm.ucDateEnd.Year = ucYM.Year
        frm.ucDateEnd.Month = ucYM.Month
        frm.cboOrderStatus.SelectedIndex = cboOrderStatus.SelectedIndex
        frm.txtCreateUser.Tag = txtCreateUser.Tag
        frm.txtCreateUser.Value = txtCreateUser.Value

        If frm.ShowDialog(Me) = DialogResult.OK Then
            DateFrom = frm.DateFrom
            DateEnd = frm.DateEnd
            CreateUserID = frm.CreateUserID
            CreateUserName = frm.CreateUserName
            OrderStatus = frm.OrderStatus
            InqueryNames = frm.InqueryNames

            txtCreateUser.Tag = frm.txtCreateUser.Tag
            txtCreateUser.Value = frm.txtCreateUser.Value
            cboOrderStatus.SelectedIndex = frm.cboOrderStatus.SelectedIndex

            LoadDataAdv()
        End If
    End Sub

    Private Sub frm到店客戶統計_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.T
                Factory.SetUcYearMonthPermission(ucYM)
        End Select
    End Sub
End Class

