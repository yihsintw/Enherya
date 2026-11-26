Imports System.ComponentModel
Imports System.IO
Imports Infragistics.Win.UltraWinCalcManager

Public Class frm配客效益分析
    Public Property SourceList As List(Of CustomerDailyInquerySource)
    Public Property ItemList As List(Of CustomerDailyInqueryItem)

    Sub InitialGrid()


    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "列印"
                Dim frm As New frm行銷配客列印(frm行銷配客列印.enuReportType.效益分析)
                frm.ReportSource = ReportTables.dt配客效益分析1
                frm.ReportHeader = String.Format("配客效益分析({0})", lblDate.Text)
                frm.Show()
            Case "關閉"
                Me.Close()

        End Select
    End Sub
    Dim pb As New frmLoadingData

    Public Property EmpID As String
    Public Property EmpName As String
    Public Property EditorName As String
    Sub InitialLoad()

        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
        If Emp.Permission("DISTPERFDIAG", Emp.enuPermissionType.enable_print, False, "", True) Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End If

        grdEditorStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "0%"
        grdEditorStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "0%"
        grdEditorStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "0%"

        grdItemStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "0%"
        grdItemStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "0%"
        grdItemStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "0%"


        Dim svrdate = Factory.ServerDateTime
        EmpID = CurrentUser.instance.LoginInfo.emp_id
        EmpName = CurrentUser.instance.LoginInfo.emp_name

        ucYM.Year = svrdate.Year
        ucYM.Month = svrdate.Month





        CompanyID = SysInfo.CompanyInfo.store_id
        Dim storeName As String = SysInfo.CompanyInfo.store_name


        cboClinic.SelectedIndex = 0
        btnAnalysis.Enabled = True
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

    Public Property CompanyID As Integer

    Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)
    Private Sub frm匯入客戶來源_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()
    End Sub

    Dim dateFrom As Date
    Dim dateEnd As Date
    'Sub UpdateInqueryDateLabel()
    '    Dim selectedYM As String = String.Format("{0} 年 {1} 月", ucYM.Year, ucYM.Month)
    '    lblDate.Text = String.Format("查詢區間:{0} (小編: {1})", selectedYM, SelectedEditorName)
    'End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        SourceList = CustInqFactory.Instance.GetInquerySourceList()
        ItemList = CustInqFactory.Instance.GetInqueryItemList()

        OnlineEditorNameList = ScheduleFactory.GetOnlineEditors()
        OnlineEditorNameList = OnlineEditorNameList.Where(Function(p) Not String.IsNullOrEmpty(p.EmpId)).ToList()
        Dim allItem As New AppointmentOnlineEditor() With {
        .EmpId = "",
        .EmpName = "全部",
        .EditorName = "全部"
        }
        OnlineEditorNameList.Insert(0, allItem)
    End Sub

    Public Property InqueryList As List(Of CustomerDistributeStat)
    Public Property DistributionList As List(Of CustomerDistribution)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim rs As New ReturnStatus
        Try
            InqueryList = CustInqFactory.Instance.GetClinicMonthlyDistributionStat(InqueryYear, InqueryMonth, CompanyID)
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
                            LoadGrid()
                            pb.Hide()
                        Else
                            pb.Hide()
                            MessageBox.Show(rs.message, "錯誤訊息", MessageBoxButtons.OK)
                        End If

                    End Sub)

    End Sub


    Sub RefreshGrid()
        Try


            grdEditorStat.Update()
        Catch ex As Exception

        End Try

    End Sub

    Dim dt小編配客統計 As New DataTable
    Sub LoadGrid()

        Dim editorList = InqueryList.Where(Function(p) p.StatType = "1").ToList()
        dsEditorStat.Rows.Clear()
        dsEditorStat.Rows.SetCount(editorList.Count)

        '銷售/詢問
        Dim intUnitInq As Integer = 0
        '成交/詢問
        Dim intSuccessPerc As Double = 0

        For i As Integer = 0 To editorList.Count - 1
            Dim gr = grdEditorStat.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim dc As CustomerDistributeStat = editorList(i)
            gr.Tag = dc
            dr.Tag = dc


            dr.SetCellValue("ItemName", dc.ItemName)
            dr.SetCellValue("InqueryNumber", dc.InqueryNumber)
            '配客數/率
            dr.SetCellValue("DistributeNumber", dc.DistributeNumber)
            dr.SetCellValue("DistributePerc", dc.DistributePerc)
            '到店數/率
            dr.SetCellValue("RegisterNumber", dc.RegisterNumber)
            dr.SetCellValue("RegisterPerc", dc.RegisterPerc)
            '成交數/率
            dr.SetCellValue("SuccessNumber", dc.SuccessNumber)
            dr.SetCellValue("SuccessPerc", dc.SuccessPerc)
            '有成交的訂單總金額
            dr.SetCellValue("SaleAmount", dc.SaleAmount)

            '銷售/詢問
            intUnitInq = 0
            '成交/詢問
            intSuccessPerc = 0
            If dc.InqueryNumber > 0 Then
                intUnitInq = Math.Round(dc.SaleAmount / dc.InqueryNumber)
                intSuccessPerc = Math.Round(dc.SuccessNumber / dc.InqueryNumber, 3)
            Else
                intUnitInq = 0
                intSuccessPerc = 0
            End If
            dr.SetCellValue("SaleInq", intUnitInq)
            dr.SetCellValue("SuccessInq", intSuccessPerc)


            gr.Update()
        Next
        Dim InqueryNumber = grdEditorStat.Rows.Sum(Function(p) p.Cells("InqueryNumber").Value)
        Dim SaleAmount As Integer = grdEditorStat.Rows.Sum(Function(p) p.Cells("SaleAmount").Value)
        If InqueryNumber > 0 Then
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "sum([DistributeNumber]) / sum([InqueryNumber])"
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitInquery").Formula = "sum([SaleAmount]) / sum([InqueryNumber])"
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitInquery").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, InqueryNumber)
        Else
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "0%"
        End If
        Dim DistributeNumber = grdEditorStat.Rows.Sum(Function(p) p.Cells("DistributeNumber").Value)
        If DistributeNumber > 0 Then
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "sum([RegisterNumber]) / sum([DistributeNumber])"
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitDist").Formula = "sum([SaleAmount]) / sum([DistributeNumber])"
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitDist").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, DistributeNumber)
        Else
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "0%"
        End If
        Dim RegisterNumber = grdEditorStat.Rows.Sum(Function(p) p.Cells("RegisterNumber").Value)
        If RegisterNumber > 0 Then
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "sum([SuccessNumber]) / sum([RegisterNumber])"
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitRegister").Formula = "sum([SaleAmount]) / sum([RegisterNumber])"
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitRegister").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, RegisterNumber)
        Else
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "0%"
        End If
        Dim SuccessNumber = grdEditorStat.Rows.Sum(Function(p) p.Cells("SuccessNumber").Value)
        If SuccessNumber > 0 Then
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitSuccess").Formula = "sum([SaleAmount]) / sum([SuccessNumber])"
            grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitSuccess").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, SuccessNumber)
        End If

        '銷售/詢問
        intUnitInq = 0
        '成交/詢問
        intSuccessPerc = 0
        If InqueryNumber > 0 Then
            intUnitInq = Math.Round(SaleAmount / InqueryNumber)
            intSuccessPerc = Math.Round(SuccessNumber / InqueryNumber, 3)
        Else
            intUnitInq = 0
            intSuccessPerc = 0
        End If
        grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitSaleInq1").Formula = intUnitInq
        grdEditorStat.DisplayLayout.Bands("Stat").Summaries("UnitSuccessInq1").Formula = intSuccessPerc

        grdEditorStat.Update()

        ReportTables.dt配客效益分析1 = editorList


        Dim itemList = InqueryList.Where(Function(p) p.StatType = "2").ToList()
        dsItemStat.Rows.Clear()
        dsItemStat.Rows.SetCount(itemList.Count)

        For i As Integer = 0 To itemList.Count - 1
            Dim gr = grdItemStat.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim dc As CustomerDistributeStat = itemList(i)
            gr.Tag = dc
            dr.Tag = dc


            dr.SetCellValue("ItemName", dc.ItemName)
            dr.SetCellValue("InqueryNumber", dc.InqueryNumber)
            '配客數/率
            dr.SetCellValue("DistributeNumber", dc.DistributeNumber)
            dr.SetCellValue("DistributePerc", dc.DistributePerc)
            '到店數/率
            dr.SetCellValue("RegisterNumber", dc.RegisterNumber)
            dr.SetCellValue("RegisterPerc", dc.RegisterPerc)
            '成交數/率
            dr.SetCellValue("SuccessNumber", dc.SuccessNumber)
            dr.SetCellValue("SuccessPerc", dc.SuccessPerc)
            '有成交的訂單總金額
            dr.SetCellValue("SaleAmount", dc.SaleAmount)

            '銷售/詢問
            intUnitInq = 0
            '成交/詢問
            intSuccessPerc = 0
            If dc.InqueryNumber > 0 Then
                intUnitInq = Math.Round(dc.SaleAmount / dc.InqueryNumber)
                intSuccessPerc = Math.Round(dc.SuccessNumber / dc.InqueryNumber, 3)
            Else
                intUnitInq = 0
                intSuccessPerc = 0
            End If
            dr.SetCellValue("SaleInq", intUnitInq)
            dr.SetCellValue("SuccessInq", intSuccessPerc)

            gr.Update()
        Next

        SaleAmount = grdItemStat.Rows.Sum(Function(p) p.Cells("SaleAmount").Value)
        InqueryNumber = grdItemStat.Rows.Sum(Function(p) p.Cells("InqueryNumber").Value)
        If InqueryNumber > 0 Then
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "sum([DistributeNumber]) / sum([InqueryNumber])"
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitInquery").Formula = "sum([SaleAmount]) / sum([InqueryNumber])"
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitInquery").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, InqueryNumber)
        Else
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("DistPerc").Formula = "0%"
        End If
        DistributeNumber = grdItemStat.Rows.Sum(Function(p) p.Cells("DistributeNumber").Value)
        If DistributeNumber > 0 Then
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "sum([RegisterNumber]) / sum([DistributeNumber])"
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitDist").Formula = "sum([SaleAmount]) / sum([DistributeNumber])"
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitDist").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, DistributeNumber)
        Else
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("RegPerc").Formula = "0%"
        End If
        RegisterNumber = grdItemStat.Rows.Sum(Function(p) p.Cells("RegisterNumber").Value)
        If RegisterNumber > 0 Then
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "sum([SuccessNumber]) / sum([RegisterNumber])"
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitRegister").Formula = "sum([SaleAmount]) / sum([RegisterNumber])"
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitRegister").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, RegisterNumber)
        Else
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("SucPerc").Formula = "0%"
        End If

        SuccessNumber = grdItemStat.Rows.Sum(Function(p) p.Cells("SuccessNumber").Value)
        If SuccessNumber > 0 Then
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitSuccess").Formula = "sum([SaleAmount]) / sum([SuccessNumber])"
            grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitSuccess").ToolTipText = String.Format("單位金額 = {0} / {1}", SaleAmount, SuccessNumber)
        End If

        '銷售/詢問
        intUnitInq = 0
        '成交/詢問
        intSuccessPerc = 0
        If InqueryNumber > 0 Then
            intUnitInq = Math.Round(SaleAmount / InqueryNumber)
            intSuccessPerc = Math.Round(SuccessNumber / InqueryNumber, 3)
        Else
            intUnitInq = 0
            intSuccessPerc = 0
        End If
        grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitSaleInq1").Formula = intUnitInq
        grdItemStat.DisplayLayout.Bands("Stat").Summaries("UnitSuccessInq1").Formula = intSuccessPerc


        grdItemStat.Update()

        ReportTables.dt配客效益分析2 = itemList

        If itemList.Count > 0 Then
            Factory.ShowBalloonTip(String.Format("{0} 載入完成", lblDate.Text))
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
        Else
            Factory.ShowBalloonTip("查無記錄")
            UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
        End If



    End Sub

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

    Dim InqueryMonth As Integer
    Dim InqueryYear As Integer
    'Dim CompanyID As Integer
    Sub LoadData()
        CompanyID = cboClinic.Value
        InqueryYear = ucYM.Year
        InqueryMonth = ucYM.Month

        If Not bwLoad.IsBusy Then
            UpdateLabelInqueryMonth()

            pb.ShowLoadingBar("載入統計")
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                        Dim editor = OnlineEditorNameList.FirstOrDefault(Function(p) p.EmpId = EmpID)


                        btnAnalysis.Enabled = True
                        btnAnalysis.PerformClick()

                        Dim inList As List(Of LookupItem) = ItemList.Select(Function(f) New LookupItem With {.Name = f.ItemName, .SortBy = f.SortBy}).ToList()
                        inList = inList.OrderBy(Function(f) f.SortBy).ToList()
                        inList.Insert(0, New LookupItem With {.Name = "全部"})


                        LoadSearch()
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
                grdEditorStat.PerformAction(UltraGridAction.ExitEditMode)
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
        LoadSearch()
    End Sub

    Sub LoadSearch()

        If Not bwLoad_1.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad_1.RunWorkerAsync()
        End If
    End Sub

    Public Property ClinicInqueryList As New List(Of CustomerDistribution)
    Private Sub bwLoad_1_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad_1.DoWork
        ClinicInqueryList = CustInqFactory.Instance.GetClinicMonthlyDistribution(inqueryYear_1, inqueryMonth_1, inqueryItemName)
        ClinicInqueryList = ClinicInqueryList.Where(Function(p) p.CompanyID = CompanyID).ToList
    End Sub

    Private Sub bwLoad_1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad_1.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                    End Sub)
    End Sub

    Private Sub UcYM_YearValueChanged(sender As Object, e As EventArgs) Handles ucYM.YearValueChanged
        UpdateLabelInqueryMonth()
    End Sub

    Private Sub ucYM_TextChanged(sender As Object, e As EventArgs) Handles ucYM.TextChanged

    End Sub

    Private Sub ucYM_MonthSelectChangeCommented(sender As Object, e As EventArgs) Handles ucYM.MonthSelectChangeCommitted
        UpdateLabelInqueryMonth()
    End Sub

    Sub UpdateLabelInqueryMonth()
        InqueryYear = ucYM.Year
        InqueryMonth = ucYM.Month
        Dim loc As String = cboClinic.Text
        lblDate.Text = String.Format("查詢區間: {0}年{1}月, 診所:{2}", InqueryYear, InqueryMonth, loc)
    End Sub

    Private Sub BtnAnalysis_Click(sender As Object, e As EventArgs) Handles btnAnalysis.Click
        LoadData()
    End Sub

    Private Sub cboClinic_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboClinic.SelectionChangeCommitted
        UpdateLabelInqueryMonth()
    End Sub

    Private Sub frm配客效益分析_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.T
                Factory.SetUcYearMonthPermission(ucYM)
        End Select
    End Sub
End Class

