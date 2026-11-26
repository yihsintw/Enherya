Imports System.ComponentModel
Imports System.IO
Imports Infragistics.Win.UltraWinCalcManager

Public Class frm配客業績統計
    Public Property SourceList As List(Of CustomerDailyInquerySource)
    Public Property ItemList As List(Of CustomerDailyInqueryItem)

    Sub InitialGrid()


    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "列印"
                Dim frm As New frm行銷配客列印(frm行銷配客列印.enuReportType.配客業績統計)
                frm.ReportSource = ReportTables.dt配客業績統計
                frm.ReportHeader = "配客業績統計"
                frm.Show()
            Case "關閉"
                Me.Close()

        End Select
    End Sub
    Dim pb As New frmLoadingData

    Public Property EmpID As String
    Public Property EmpName As String

    Sub InitialLoad()
        'grdEditorStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "0%"
        'grdEditorStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "0%"
        'grdEditorStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "0%"

        'grdItemStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "0%"
        'grdItemStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "0%"
        'grdItemStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "0%"
        cboEditor.Enabled = False
        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If

        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False

        If Emp.Permission("DISTSALESTAT", Emp.enuPermissionType.enable_print, False, "", True) Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End If


        Dim svrdate = Factory.ServerDateTime
        EmpID = CurrentUser.instance.LoginInfo.emp_id
        EmpName = CurrentUser.instance.LoginInfo.emp_name

        ucYM.Year = svrdate.Year
        ucYM.Month = svrdate.Month


        EditorName = SysInfo.CompanyInfo.store_id
        Dim storeName As String = SysInfo.CompanyInfo.store_name

        cboEditor.SelectedIndex = 0
        UpdateLabelInqueryMonth()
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

    Dim dateFrom As Date
    Dim dateEnd As Date
    'Sub UpdateInqueryDateLabel()
    '    Dim selectedYM As String = String.Format("{0} 年 {1} 月", ucYM.Year, ucYM.Month)
    '    lblDate.Text = String.Format("查詢區間:{0} (小編: {1})", selectedYM, SelectedEditorName)
    'End Sub

    Public Property EditorList As List(Of AppointmentOnlineEditor)
    Dim IsCurrentUserEditor As Boolean = False
    Dim UserAsEditor As String
    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        Dim empID = CurrentUser.instance.LoginInfo.emp_id
        EditorList = ScheduleFactory.GetAppointmentOnlineEditors()
        Dim ed = EditorList.FirstOrDefault(Function(p) p.EmpId = empID)
        If ed IsNot Nothing Then
            IsCurrentUserEditor = True
            UserAsEditor = ed.EditorName
        Else
            IsCurrentUserEditor = False
            UserAsEditor = String.Empty
        End If
    End Sub

    Public Property StatList As List(Of sp_GetCustomerDistributionSaleStatResult)
    Public Property DistributionList As List(Of CustomerDistribution)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim rs As New ReturnStatus
        Try
            StatList = CustInqFactory.Instance.GetMonthlyDistributionSaleStat(DateType, ScheduleYear, ScheduleMonth)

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
        Dim editorName As String = cboEditor.Value
        If Not String.IsNullOrEmpty(editorName) Then
            lst = lst.Where(Function(p) p.EditorName = editorName).ToList()
        End If
        dsStat.Rows.Clear()
        dsStat.Rows.SetCount(lst.Count)

        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdStat.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim dc As sp_GetCustomerDistributionSaleStatResult = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("InqueryDate", dc.InqueryDate.Value.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("ScheduleDate", dc.ScheduleDate.Value.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("CustName", dc.CustName)
            dr.SetCellValue("OrderNum", dc.OrderNum)
            dr.SetCellValue("OrderAmount", dc.OrderAmount)
            dr.SetCellValue("ReceiveAmount", dc.ReceiveAmount)
            dr.SetCellValue("EditorName", dc.EditorName)
            dr.SetCellValue("EmpName", dc.EmpName)
            dr.SetCellValue("ItemName", dc.ItemName)
            dr.SetCellValue("OrderDate", dc.OrderDate)
            gr.Update()
        Next



        Dim b = grdStat.Rows.Band
        b.Columns("ScheduleDate").SortIndicator = SortIndicator.None
        b.Columns("OrderDate").SortIndicator = SortIndicator.None
        b.Columns("InqueryDate").SortIndicator = SortIndicator.None
        If rbnScheduleMonth.Checked Then
            b.Columns("ScheduleDate").SortIndicator = SortIndicator.Ascending
        ElseIf rbnOrderMonth.Checked Then
            b.Columns("OrderDate").SortIndicator = SortIndicator.Ascending
        Else
            b.Columns("InqueryDate").SortIndicator = SortIndicator.Ascending
        End If

        grdStat.Update()

        ReportTables.dt配客業績統計 = lst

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

    Dim ScheduleMonth As Integer
    Dim ScheduleYear As Integer
    Dim DateType As String = "S"
    'Dim CompanyID As Integer
    Sub LoadData()

        ScheduleYear = ucYM.Year
        ScheduleMonth = ucYM.Month
        If rbnInqueryMonth.Checked Then
            DateType = "I"
        ElseIf rbnScheduleMonth.Checked Then
            DateType = "S"
        ElseIf rbnOrderMonth.Checked Then
            DateType = "O"
        End If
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
    Private Sub bwLoad_1_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad_1.DoWork
        bwClinicInqueryList = CustInqFactory.Instance.GetClinicMonthlyDistribution(inqueryYear_1, inqueryMonth_1, inqueryItemName)
        ClinicInqueryList = ClinicInqueryList.Where(Function(p) p.CompanyID = EditorName).ToList
    End Sub

    Private Sub bwLoad_1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad_1.RunWorkerCompleted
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
        ScheduleYear = ucYM.Year
        ScheduleMonth = ucYM.Month
        Dim editorName As String = cboEditor.Text
        lblDate.Text = String.Format("預約區間: {0}年{1}月, 小編:{2}", ScheduleYear, ScheduleMonth, editorName)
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
                Dim custName = e.Cell.Value
                Dim dc As sp_GetCustomerDistributionSaleStatResult = e.Cell.Row.Tag
                Dim custID = dc.CustID
                Dim frm As New FrmOrderSearch()
                frm.CustID = custID
                frm.txtCustName.Text = custName
                frm.Show()
        End Select
    End Sub

    Private Sub frm配客業績統計_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.T
                Factory.SetUcYearMonthPermission(ucYM)
        End Select
    End Sub
End Class

