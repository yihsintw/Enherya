Imports System.ComponentModel
Imports System.IO

Public Class frm配客資料比對
    Public Property SourceList As List(Of CustomerDailyInquerySource)
    Public Property ItemList As List(Of CustomerDailyInqueryItem)

    Sub InitialGrid()


    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "列印"
                Dim keyName = tabCtrl.ActiveTab.Key
                Select Case keyName
                    Case "EditorStat"
                        Dim frm As New frm行銷配客列印(frm行銷配客列印.enuReportType.小編配客統計)
                        frm.ReportSource = dt小編配客統計
                        frm.ReportHeader = "小編配客統計"

                        frm.ShowDialog()
                    Case "ClinicStat"
                        Dim frm As New frm行銷配客列印(frm行銷配客列印.enuReportType.診所配客明細)
                        frm.ReportSource = ClinicInqueryList
                        frm.ReportHeader = "診所配客明細"

                        frm.ShowDialog()
                End Select


            Case "刪除詢問統計表"
                If MessageBox.Show("警告:" & vbCrLf & vbCrLf & "還原詢問統計表將遺失之前表單輸入的數據" & vbCrLf & "確定繼續還原?", "資料遺失警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If
                If Not bwDeleteDailyInquery.IsBusy Then
                    pb.ShowLoadingBar("還原每日詢問統計表")
                    bwDeleteDailyInquery.RunWorkerAsync()
                End If
            Case "關閉"
                Me.Close()

        End Select
    End Sub
    Dim pb As New frmLoadingData

    Public Property EmpID As String
    Public Property EmpName As String
    Public Property EditorName As String
    Sub InitialLoad()
        Dim svrdate = Factory.ServerDateTime
        EmpID = CurrentUser.instance.LoginInfo.emp_id
        EmpName = CurrentUser.instance.LoginInfo.emp_name

        'ucYM.Year = svrdate.Year
        'ucYM.Month = svrdate.Month

        ucYM1.Year = svrdate.Year
        ucYM1.Month = svrdate.Month

        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("初始化")
            bwInitLoad.RunWorkerAsync()
        End If

        CompanyID = SysInfo.CompanyInfo.store_id
        Dim storeName As String = SysInfo.CompanyInfo.store_name

        tabCtrl.Tabs("ClinicStat").Text = String.Format("診所配客明細[{0}]", storeName)

    End Sub

    Public Property CompanyID As Integer

    Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)
    Private Sub frm匯入客戶來源_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()
    End Sub

    Dim dateFrom As Date
    Dim dateEnd As Date
    Sub UpdateInqueryDateLabel()
        'Dim selectedYM As String = String.Format("{0} 年 {1} 月", ucYM.Year, ucYM.Month)
        'lblDate.Text = String.Format("查詢區間:{0} (小編: {1})", selectedYM, SelectedEditorName)
    End Sub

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

    Public Property InqueryList As List(Of CustomerDailyInquery)
    Public Property DistributionList As List(Of CustomerDistribution)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        InqueryList = CustInqFactory.Instance.GetCustomerMonthInquery(SelectedEditor, inqueryYear, inqueryMonth)
        DistributionList = CustInqFactory.Instance.GetCustomerMonthDistributions(SelectedEditor, inqueryYear, inqueryMonth, inqueryType)

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)

    End Sub

    Sub UpdateToolbarButtons()
        'If rbnDaily.Checked Then
        '    If InqueryList.Count > 0 Then
        '        UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Enabled = True
        '    Else
        '        UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Visible = False
        '    End If
        'Else
        '    UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Visible = False
        'End If

        UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Visible = False
    End Sub



    Sub RefreshGrid()
        Try


            'grdNewCust.Update()
        Catch ex As Exception

        End Try

    End Sub

    Dim dt小編配客統計 As New DataTable
    Sub LoadGrid()
        Dim itemNames = InqueryList.Select(Function(p) p.ItemName).Distinct().Select(Function(f) New LookupItem With {.Name = f, .SortBy = 5}).ToList()
        For Each luItem In itemNames
            Dim itemName = luItem.Name
            Dim q = ItemList.FirstOrDefault(Function(f) f.ItemName = itemName)
            If q IsNot Nothing Then
                luItem.SortBy = q.SortBy
            End If
        Next
        itemNames = itemNames.OrderBy(Function(p) p.SortBy).ToList()

        dt小編配客統計.Clear()

        'dsCustDist.Rows.Clear()
        'dsCustDist.Rows.SetCount(itemNames.Count)
        'For i As Integer = 0 To itemNames.Count - 1
        '    Dim dc As LookupItem = itemNames(i)
        '    Dim itemName = dc.Name
        '    Dim inqueryCount = InqueryList.Where(Function(p) p.ItemName = itemName).Sum(Function(f) f.TotalCustomer)
        '    Dim distList = DistributionList.Where(Function(p) p.ItemName = itemName).ToList
        '    Dim distCount As Integer = distList.Count
        '    Dim gr = grdNewCust.Rows(i)
        '    Dim dr As UltraDataRow = gr.ListObject

        '    Dim taipeiCount As Integer = distList.Where(Function(p) p.CompanyID = 1).Count()
        '    Dim kaohsiungCount As Integer = distList.Where(Function(p) p.CompanyID = 2).Count()
        '    Dim tainanCount As Integer = distList.Where(Function(p) p.CompanyID = 3).Count()
        '    gr.Tag = dc
        '    dr.Tag = dc

        '    dr.SetCellValue("ItemName", itemName)
        '    dr.SetCellValue("Taipei", taipeiCount)
        '    dr.SetCellValue("Kaohsiung", kaohsiungCount)
        '    dr.SetCellValue("Tainan", tainanCount)


        '    dr.SetCellValue("InqueryCount", inqueryCount)
        '    dr.SetCellValue("DistCount", distCount)

        '    Dim drw As DataRow = dt小編配客統計.NewRow
        '    drw("ItemName") = itemName
        '    drw("TaipeiCount") = taipeiCount
        '    drw("KaohsiungCount") = kaohsiungCount
        '    drw("TainanCount") = tainanCount
        '    drw("InqueryCount") = inqueryCount
        '    drw("DistCount") = distCount
        '    dt小編配客統計.Rows.Add(drw)
        '    gr.Update()
        'Next
    End Sub

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs)
        UpdateInqueryDateLabel()
    End Sub

    Private Sub rbnDaily_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Private Sub rbnWeekly_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Private Sub rbnMonthly_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Private Sub rbnYearly_CheckedChanged(sender As Object, e As EventArgs)
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Public Property SelectedEditor As String
    Public Property SelectedEditorName As String
    Private Sub btnLoad_Click_1(sender As Object, e As EventArgs)
        'SelectedEditor = cboEmp.Value
        'SelectedEditorName = cboEmp.Text
        'LoadData()
    End Sub

    Dim inqueryMonth As Integer
    Dim inqueryYear As Integer
    Sub LoadData()
        'electedEditorName = cboEmp.Text
        'inqueryYear = ucYM.Year
        'inqueryMonth = ucYM.Month

        If Not bwLoad.IsBusy Then
            UpdateInqueryDateLabel()

            pb.ShowLoadingBar("載入統計")
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        'cboEmp.DataSource = OnlineEditorNameList
                        'cboEmp.DisplayMember = "EditorName"
                        'cboEmp.ValueMember = "EditorName"
                        'Dim editor = OnlineEditorNameList.FirstOrDefault(Function(p) p.EmpId = EmpID)
                        'If editor IsNot Nothing Then
                        '    EditorName = editor.EditorName
                        '    cboEmp.Value = EditorName
                        'Else
                        '    cboEmp.SelectedIndex = 0
                        'End If

                        'btnLoad.Enabled = True
                        'btnLoad.PerformClick()

                        Dim inList As List(Of LookupItem) = ItemList.Select(Function(f) New LookupItem With {.Name = f.ItemName, .SortBy = f.SortBy}).ToList()
                        inList = inList.OrderBy(Function(f) f.SortBy).ToList()
                        inList.Insert(0, New LookupItem With {.Name = "全部"})

                        cboItemName.DataSource = inList
                        cboItemName.DisplayMember = "Name"
                        cboItemName.ValueMember = "Name"
                        cboItemName.SelectedIndex = 0
                        btnSearch.Enabled = True
                        LoadSearch()
                    End Sub)
    End Sub

    Private Sub grdNewCust_AfterCellUpdate(sender As Object, e As CellEventArgs)
        Try
            Dim colName As String = e.Cell.Column.Key
            Dim itemName = e.Cell.Row.Cells("ItemName").Value
            Dim val As Integer? = Nothing
            If e.Cell.Value IsNot DBNull.Value Then
                val = e.Cell.Value
            Else
                val = Nothing
            End If
            Dim svrDate = Factory.ServerDateTime
            Select Case colName
                Case "ItemName"
                Case Else
                    Dim inq = InqueryList.Where(Function(p) p.ItemName = itemName AndAlso p.SourceName = colName).FirstOrDefault
                    If inq Is Nothing Then
                        inq = New CustomerDailyInquery
                        inq.InqueryKey = Guid.NewGuid
                        inq.ItemName = itemName
                        inq.SourceName = colName
                        inq.EmpID = CurrentUser.instance.LoginInfo.emp_id
                        inq.EmpName = CurrentUser.instance.LoginInfo.emp_name
                        inq.EditorName = EditorName
                        inq.InqueryDate = dateEnd
                        InqueryList.Add(inq)
                        e.Cell.Tag = inq
                    End If
                    inq.TotalCustomer = val
                    inq.UpdateDate = svrDate

                    UpdateInquery(inq)
            End Select
        Catch ex As Exception

        End Try

    End Sub

    Function UpdateInquery(inq As CustomerDailyInquery) As ReturnStatus
        If Not bwUpdate.IsBusy Then
            bwUpdate.RunWorkerAsync(inq)
        End If
    End Function


    Private Sub grdNewCust_KeyUp(sender As Object, e As KeyEventArgs)
        Select Case e.KeyCode
            Case Keys.Enter
                'grdNewCust.PerformAction(UltraGridAction.ExitEditMode)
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
        Dim rs = CustInqFactory.Instance.InitialInquery(EmpID, dateEnd, InqueryList)
        e.Result = rs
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
    Dim inqueryType As String = ""

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadSearch()
    End Sub

    Sub LoadSearch()
        Dim strInqueryType As String = ""
        inqueryYear_1 = ucYM1.Year
        inqueryMonth_1 = ucYM1.Month
        inqueryItemName = cboItemName.Value
        If rbnInqueryMonth.Checked Then
            inqueryType = "I"
            strInqueryType = "查詢"
        Else
            inqueryType = "S"
            strInqueryType = "預約"
        End If
        lblClinicLabel.Text = String.Format("{2}月份: {0} 年 {1} 月", inqueryYear_1, inqueryMonth_1, strInqueryType)
        If Not bwLoad_1.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad_1.RunWorkerAsync()
        End If
    End Sub

    Public Property ClinicInqueryList As New List(Of CustomerDistribution)

    Public Property CompleteList As New List(Of CustomerDistribution)
    Public Property PendingList As New List(Of CustomerDistribution)
    Public Property ReviewList As New List(Of CustomerDistribution)
    Private Sub bwLoad_1_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad_1.DoWork
        ClinicInqueryList = CustInqFactory.Instance.GetClinicMonthlyDistribution(inqueryYear_1, inqueryMonth_1, inqueryItemName, inqueryType)

        ClinicInqueryList = ClinicInqueryList.Where(Function(p) p.CompanyID = CompanyID).ToList

        CompleteList = ClinicInqueryList.Where(Function(p) Not String.IsNullOrEmpty(p.CustID) AndAlso p.EditorName = p.FromEditorName).ToList()

        PendingList = ClinicInqueryList.Where(Function(p) Not String.IsNullOrEmpty(p.CustID) AndAlso p.EditorName <> p.FromEditorName).ToList()

        ReviewList = ClinicInqueryList.Where(Function(p) String.IsNullOrEmpty(p.CustID)).ToList()


    End Sub

    Private Sub bwLoad_1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad_1.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim editorNames = CompleteList.Select(Function(p) p.EditorName).ToList().Distinct()
                        dsDetail.Rows.Clear()
                        dsDetail.Rows.SetCount(editorNames.Count)
                        For i As Integer = 0 To editorNames.Count - 1
                            Dim editorName As String = editorNames(i)

                            Dim gr = grdDetail.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            dr.Tag = editorName
                            gr.Tag = editorName

                            dr.SetCellValue("EditorName", editorName)

                            Dim lst = CompleteList.Where(Function(p) p.EditorName = editorName).ToList()
                            dr.SetCellValue("count", lst.Count)

                            dr.GetChildRows("detail").Clear()
                            dr.GetChildRows("detail").SetCount(lst.Count)
                            For j As Integer = 0 To lst.Count - 1
                                Dim grr = gr.ChildBands("detail").Rows(j)
                                Dim drr As UltraDataRow = grr.ListObject
                                Dim dc As CustomerDistribution = lst(j)
                                grr.Tag = dc
                                drr.Tag = dc

                                If dc.InqueryDate.HasValue Then
                                    drr.SetCellValue("InqueryDate", dc.InqueryDate)
                                End If

                                drr.SetCellValue("CustName", dc.CustName)

                                drr.SetCellValue("ItemName", dc.ItemName)
                                drr.SetCellValue("ScheduleDate", dc.Scheduletime)

                                drr.SetCellValue("CustID", dc.CustID)
                                If String.IsNullOrEmpty(dc.CustID) Then
                                    drr.SetCellValue("CustID", "-- 需校正/比對")
                                    grr.Cells("CustID").ButtonAppearance.ForeColor = Color.FromArgb(255, 255, 0, 0)
                                    grr.Cells("CustID").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 204, 204)
                                    grr.Cells("CustID").ButtonAppearance.Image = ImageList1.Images.Item("Delete")
                                    grr.Cells("CustID").ButtonAppearance.ImageHAlign = Infragistics.Win.HAlign.Right
                                Else
                                    'Ok
                                    grr.Cells("CustID").Appearance.Image = ImageList1.Images.Item("Ok")
                                    grr.Cells("CustID").Appearance.ImageHAlign = Infragistics.Win.HAlign.Right
                                End If
                                If dc.CreateDate.HasValue Then
                                    drr.SetCellValue("CreateDate", dc.CreateDate)
                                End If


                                grr.Update()
                            Next

                            Select Case inqueryType
                                Case "S"
                                    grdDetail.DisplayLayout.Bands("detail").Columns("ScheduleDate").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()
                                Case Else
                                    grdDetail.DisplayLayout.Bands("detail").Columns("InqueryDate").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()
                            End Select
                            gr.ExpandAll()
                            gr.Update()
                        Next
                        grdDetail.DisplayLayout.Bands(0).Columns("EditorName").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()

                        grdDetail.Update()

                        '待確認
                        editorNames = PendingList.Select(Function(p) p.EditorName).ToList().Distinct()
                        dsPending.Rows.Clear()
                        dsPending.Rows.SetCount(editorNames.Count)
                        For i As Integer = 0 To editorNames.Count - 1
                            Dim editorName As String = editorNames(i)

                            Dim gr = grdPending.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            dr.Tag = editorName
                            gr.Tag = editorName

                            dr.SetCellValue("EditorName", editorName)

                            Dim lst = PendingList.Where(Function(p) p.EditorName = editorName).ToList()
                            dr.SetCellValue("count", lst.Count)

                            dr.GetChildRows("detail").Clear()
                            dr.GetChildRows("detail").SetCount(lst.Count)
                            For j As Integer = 0 To lst.Count - 1
                                Dim grr = gr.ChildBands("detail").Rows(j)
                                Dim drr As UltraDataRow = grr.ListObject
                                Dim dc As CustomerDistribution = lst(j)
                                grr.Tag = dc
                                drr.Tag = dc

                                If dc.InqueryDate.HasValue Then
                                    drr.SetCellValue("InqueryDate", dc.InqueryDate)
                                End If

                                drr.SetCellValue("CustName", dc.CustName)

                                drr.SetCellValue("ItemName", dc.ItemName)
                                drr.SetCellValue("ScheduleDate", dc.Scheduletime)

                                drr.SetCellValue("CustID", dc.CustID)

                                If dc.CreateDate.HasValue Then
                                    drr.SetCellValue("CreateDate", dc.CreateDate)
                                End If

                                If String.IsNullOrEmpty(dc.FromEditorName) Then
                                    drr.SetCellValue("FromEditorName", "-- 確認客戶")
                                Else
                                    drr.SetCellValue("FromEditorName", dc.FromEditorName)
                                End If
                                grr.Cells("FromEditorName").ButtonAppearance.ForeColor = Color.Black
                                grr.Cells("FromEditorName").ButtonAppearance.BackColor = Color.FromArgb(255, 204, 204, 255)
                                grr.Cells("FromEditorName").ButtonAppearance.Image = ImageList1.Images.Item("Delete")
                                grr.Cells("FromEditorName").ButtonAppearance.ImageHAlign = Infragistics.Win.HAlign.Right



                                grr.Update()
                            Next

                            Select Case inqueryType
                                Case "S"
                                    grdPending.DisplayLayout.Bands("detail").Columns("ScheduleDate").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()
                                Case Else
                                    grdPending.DisplayLayout.Bands("detail").Columns("InqueryDate").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()
                            End Select
                            gr.ExpandAll()
                            gr.Update()
                        Next
                        grdPending.DisplayLayout.Bands(0).Columns("EditorName").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()

                        grdPending.Update()

                        '待修正
                        editorNames = ReviewList.Select(Function(p) p.EditorName).ToList().Distinct()
                        dsReview.Rows.Clear()
                        dsReview.Rows.SetCount(editorNames.Count)
                        For i As Integer = 0 To editorNames.Count - 1
                            Dim editorName As String = editorNames(i)

                            Dim gr = grdReview.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            dr.Tag = editorName
                            gr.Tag = editorName

                            dr.SetCellValue("EditorName", editorName)

                            Dim lst = ReviewList.Where(Function(p) p.EditorName = editorName).ToList()
                            dr.SetCellValue("count", lst.Count)

                            dr.GetChildRows("detail").Clear()
                            dr.GetChildRows("detail").SetCount(lst.Count)
                            For j As Integer = 0 To lst.Count - 1
                                Dim grr = gr.ChildBands("detail").Rows(j)
                                Dim drr As UltraDataRow = grr.ListObject
                                Dim dc As CustomerDistribution = lst(j)
                                grr.Tag = dc
                                drr.Tag = dc

                                If dc.InqueryDate.HasValue Then
                                    drr.SetCellValue("InqueryDate", dc.InqueryDate)
                                End If

                                drr.SetCellValue("CustName", dc.CustName)

                                drr.SetCellValue("ItemName", dc.ItemName)
                                drr.SetCellValue("ScheduleDate", dc.Scheduletime)

                                drr.SetCellValue("CustID", dc.CustID)
                                If String.IsNullOrEmpty(dc.CustID) Then
                                    drr.SetCellValue("CustID", "-- 尋找客戶")
                                    grr.Cells("CustID").ButtonAppearance.ForeColor = Color.FromArgb(255, 255, 0, 0)
                                    grr.Cells("CustID").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 204, 204)
                                    grr.Cells("CustID").ButtonAppearance.Image = ImageList1.Images.Item("Delete")
                                    grr.Cells("CustID").ButtonAppearance.ImageHAlign = Infragistics.Win.HAlign.Right
                                Else
                                    'Ok
                                    grr.Cells("CustID").ButtonAppearance.Image = ImageList1.Images.Item("Ok")
                                    grr.Cells("CustID").ButtonAppearance.ImageHAlign = Infragistics.Win.HAlign.Right
                                End If
                                If dc.CreateDate.HasValue Then
                                    drr.SetCellValue("CreateDate", dc.CreateDate)
                                End If


                                grr.Update()
                            Next

                            Select Case inqueryType
                                Case "S"
                                    grdReview.DisplayLayout.Bands("detail").Columns("ScheduleDate").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()
                                Case Else
                                    grdReview.DisplayLayout.Bands("detail").Columns("InqueryDate").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()
                            End Select
                            gr.ExpandAll()
                            gr.Update()
                        Next
                        grdReview.DisplayLayout.Bands(0).Columns("EditorName").SortIndicator = SortIndicator.Ascending '.Ascending() ' = SortIndicator.Ascending                        grdDetail.Update()
                        grdReview.Update()
                    End Sub)
    End Sub

    Private Sub grdDetail_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdDetail.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "CustID"
                Dim dc As CustomerDistribution = e.Cell.Row.Tag

                Dim custName As String = dc.CustName
                'Dim frm As New frm客戶校正比對()
                'frm.custDist = dc

                'frm.CustName = custName
                'If frm.ShowDialog() = DialogResult.OK Then
                '    e.Cell.ButtonAppearance.BackColor = Color.Black
                '    e.Cell.ButtonAppearance.Image = ImageList1.Images.Item("Ok")
                '    e.Cell.ButtonAppearance.ImageHAlign = Infragistics.Win.HAlign.Right
                'End If
        End Select
    End Sub

    Private Sub grdPending_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdPending.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "FromEditorName"
                Dim dc As CustomerDistribution = e.Cell.Row.Tag

                Dim custName As String = dc.CustName
                Dim frm As New frm客戶校正比對(EnuSearchState.Pending)
                frm.custDist = dc
                Dim startDate As New Date(inqueryYear_1, inqueryMonth_1, 1)
                Dim enddate As Date = startDate.AddMonths(1).AddDays(-1)
                frm.SearchStartDate = startDate
                frm.SearchEndDate = enddate
                frm.CustName = custName
                If frm.ShowDialog() = DialogResult.OK Then
                    LoadSearch()
                End If
        End Select
    End Sub

    Private Sub grdReview_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdReview.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "CustID"
                Dim dc As CustomerDistribution = e.Cell.Row.Tag

                Dim custName As String = dc.CustName
                Dim frm As New frm客戶校正比對(EnuSearchState.Review)
                frm.custDist = dc

                Dim startDate As New Date(inqueryYear_1, inqueryMonth_1, 1)
                Dim enddate As Date = startDate.AddMonths(1).AddDays(-1)
                frm.SearchStartDate = startDate
                frm.SearchEndDate = enddate
                frm.CustName = custName
                If frm.ShowDialog() = DialogResult.OK Then
                    LoadSearch()
                End If
        End Select
    End Sub

    Private Sub frm配客資料比對_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.T
                Factory.SetUcYearMonthPermission(ucYM1)
        End Select
    End Sub
End Class

