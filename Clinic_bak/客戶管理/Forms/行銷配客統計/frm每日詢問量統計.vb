Imports System.ComponentModel
Imports System.IO
Imports Infragistics.Win

Public Class frm每日詢問量統計
    Public Property SourceList As List(Of CustomerDailyInquerySource)
    Public Property ItemList As List(Of CustomerDailyInqueryItem)

    Sub InitialGrid()
        Dim svrDate = Factory.ServerDateTime
        If InqueryList Is Nothing Then
            InqueryList = New List(Of CustomerDailyInquery)
        End If
        InqueryList.Clear()


        For i As Integer = 0 To ItemList.Count - 1
            Dim itemName = ItemList(i).ItemName
            For Each item In SourceList
                Dim sourceName = item.SourceName

                Dim dc As New CustomerDailyInquery With {
                .EmpID = EmpID,
                .EmpName = EmpName,
                .EditorName = EditorName,
                .InqueryKey = Guid.NewGuid,
                .SourceName = sourceName,
                .ItemName = itemName,
                .InqueryDate = dateEnd,
                .UpdateDate = svrDate,
                .TotalCustomer = 0
                }

                InqueryList.Add(dc)
            Next
        Next
        If rbnDaily.Checked AndAlso
            Not String.IsNullOrEmpty(SelectedEditor) AndAlso
            SelectedEditor = EditorName Then

            If Not bwInitialInquery.IsBusy Then
                bwInitialInquery.RunWorkerAsync()
            End If
        Else
            RefreshGrid()
            pb.Hide()
        End If

    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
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

        dtpDate.Value = svrdate
        'UltraToolbarsManager1.Tools("新增詢問統計表").SharedProps.Enabled = False
        UltraToolbarsManager1.Tools("刪除詢問統計表").SharedProps.Enabled = False

        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("初始化")
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub
    Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)
    Private Sub frm匯入客戶來源_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()
    End Sub

    Dim dateFrom As Date
    Dim dateEnd As Date
    Sub UpdateInqueryDateLabel()
        Dim selectedDate As Date = dtpDate.Value
        selectedDate = selectedDate.Date
        Dim selectedDay = CType(selectedDate.DayOfWeek, Integer)
        If rbnDaily.Checked Then
            dateEnd = selectedDate
            dateFrom = selectedDate
        ElseIf rbnWeekly.Checked Then
            If selectedDay - 1 = 0 Then
                dateFrom = selectedDate
            Else
                If selectedDay = 0 Then
                    dateFrom = selectedDate.AddDays(-6)
                Else
                    dateFrom = selectedDate.AddDays(-(selectedDay - 1))
                End If

            End If

            If selectedDay = 0 Then
                dateEnd = selectedDate
            Else
                dateEnd = selectedDate.AddDays((7 - selectedDay))
            End If

        ElseIf rbnMonthly.Checked Then
            dateFrom = New Date(selectedDate.Year, selectedDate.Month, 1)
            dateEnd = dateFrom.AddMonths(1).AddDays(-1)
        ElseIf rbnYearly.Checked Then
            dateFrom = New Date(selectedDate.Year, 1, 1)
            dateEnd = dateFrom.AddYears(1).AddDays(-1)
        End If
        lblDate.Text = String.Format("查詢區間(詢間日期):{0} - {1} (小編: {2})", dateFrom.ToString("yyyy/MM/dd"), dateEnd.ToString("yyyy/MM/dd"), SelectedEditorName)
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        SourceList = CustInqFactory.Instance.GetInquerySourceList()
        ItemList = CustInqFactory.Instance.GetInqueryItemList()

        SourceCountries = CustInqFactory.Instance.GetSourceCountries()
        SourceCities = CustInqFactory.Instance.GetSourceCities()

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
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        InqueryList = CustInqFactory.Instance.GetCustomerDailyInquery(SelectedEditor, dateFrom, dateEnd)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            BacktoLoad()
                        End Sub)
        Else
            BacktoLoad()
        End If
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

    Sub BacktoLoad()
        LoadGrid()
    End Sub

    Sub RefreshGrid()
        Try
            dsCustDist.GetBandByKey("NewCust").Columns.Clear()
            Dim col1 = dsCustDist.GetBandByKey("NewCust").Columns.Add("ItemName", GetType(String))
            Dim sourceNamesT = InqueryList.Select(Function(f) f.SourceName).Distinct()
            Dim itemNamesT = InqueryList.Select(Function(f) f.ItemName).Distinct()
            Dim svrDate = Factory.ServerDateTime
            Dim sourceNames As New List(Of LookupItem)
            Dim itemNames As New List(Of LookupItem)
            For Each sourceName In sourceNamesT
                Dim inst = New LookupItem
                inst.Name = sourceName
                Dim q = SourceList.FirstOrDefault(Function(p) p.SourceName = sourceName)
                If q IsNot Nothing Then
                    inst.SortBy = q.SortBy
                Else
                    inst.SortBy = 100
                End If
                sourceNames.Add(inst)
            Next
            sourceNames.Add(New LookupItem With {.Name = "小計", .SortBy = 99999})
            sourceNames = sourceNames.OrderBy(Function(p) p.SortBy).ToList()

            For Each itemName In itemNamesT
                Dim inst = New LookupItem
                inst.Name = itemName
                Dim q = ItemList.FirstOrDefault(Function(p) p.ItemName = itemName)
                If q IsNot Nothing Then
                    inst.SortBy = q.SortBy
                Else
                    inst.SortBy = 100
                End If
                itemNames.Add(inst)
            Next
            itemNames.Add(New LookupItem With {.Name = "小計", .SortBy = 99999})
            itemNames = itemNames.OrderBy(Function(p) p.SortBy).ToList()

            For Each sourceName In sourceNames.OrderBy(Function(p) p.SortBy).Select(Function(a) a.Name).ToList()
                dsCustDist.GetBandByKey("NewCust").Columns.Add(sourceName, GetType(Integer?))
            Next

            For Each col In grdNewCust.DisplayLayout.Bands(0).Columns
                Dim colKey = col.Key

                Select Case colKey
                    Case "ItemName"
                        col.Header.Caption = "詢問項目"
                        col.Width = 170
                        col.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Left
                        col.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Left
                        col.CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
                        col.CellActivation = Activation.NoEdit
                    Case Else
                        col.Width = 100
                        col.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                        col.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
                        col.CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
                End Select
                col.CellAppearance.FontData.SizeInPoints = 11
                col.Header.Appearance.FontData.SizeInPoints = 11
            Next

            dsCustDist.Rows.Clear()
            dsCustDist.Rows.SetCount(itemNames.Count)
            For i As Integer = 0 To itemNames.Count - 1
                Dim gr = grdNewCust.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject

                Dim itemName = itemNames(i).Name
                dr.SetCellValue("ItemName", itemName)
                gr.Height = 35
                gr.Cells("ItemName").Activation = Activation.NoEdit
            Next

            For i As Integer = 0 To itemNames.Count - 1
                Dim itemName = itemNames(i).Name
                Dim gr = grdNewCust.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject

                For Each col In grdNewCust.DisplayLayout.Bands(0).Columns
                    Dim sourceName As String = col.Key
                    Select Case sourceName
                        Case "ItemName"
                        Case "小計"
                            Dim totalCustomer = InqueryList.Where(Function(p) p.ItemName = itemName).Sum(Function(f) f.TotalCustomer)
                            dr.SetCellValue(sourceName, totalCustomer)
                            gr.Cells(sourceName).Activation = Activation.NoEdit

                            If itemName = "小計" Then
                                Dim totalSum = InqueryList.Sum(Function(f) f.TotalCustomer)
                                dr.SetCellValue(sourceName, totalSum)
                                gr.Cells(sourceName).Activation = Activation.NoEdit
                            End If
                        Case Else
                            'gr.Cells(sourceName).Appearance.BackColor = Color.White
                            If rbnDaily.Checked AndAlso SelectedEditorName <> "全部" Then

                                Dim dc = InqueryList.Where(Function(p) p.ItemName = itemName AndAlso p.SourceName = sourceName).FirstOrDefault
                                If dc Is Nothing Then
                                    dc = New CustomerDailyInquery With {
                                    .InqueryKey = Guid.NewGuid,
                                    .SourceName = sourceName,
                                    .ItemName = itemName,
                                    .EmpID = EmpID,
                                    .EmpName = EmpName,
                                    .EditorName = EditorName,
                                    .InqueryDate = dateEnd,
                                    .TotalCustomer = 0,
                                    .UpdateDate = svrDate
                                    }
                                    InqueryList.Add(dc)
                                End If
                                Dim totalCustomer = dc.TotalCustomer

                                If totalCustomer.HasValue AndAlso totalCustomer > 0 Then
                                    dr.SetCellValue(sourceName, totalCustomer)
                                    gr.Cells(sourceName).Tag = dc
                                End If

                                If SelectedEditor = EditorName Then
                                    gr.Cells(sourceName).Appearance.BackColor = Color.FromArgb(255, 255, 236, 236)
                                    gr.Cells(sourceName).Activation = Activation.AllowEdit
                                Else
                                    gr.Cells(sourceName).Activation = Activation.NoEdit
                                End If

                            Else
                                Dim lst = InqueryList.Where(Function(p) p.ItemName = itemName AndAlso p.SourceName = sourceName).ToList
                                Dim totalCustomer = lst.Sum(Function(p) p.TotalCustomer)
                                If totalCustomer.HasValue AndAlso totalCustomer > 0 Then
                                    dr.SetCellValue(sourceName, totalCustomer)
                                    gr.Cells(sourceName).Tag = lst
                                End If
                                gr.Cells(sourceName).Activation = Activation.NoEdit
                            End If

                            If itemName = "小計" Then
                                Dim totalSum = InqueryList.Where(Function(p) p.SourceName = sourceName).Sum(Function(f) f.TotalCustomer)
                                dr.SetCellValue(sourceName, totalSum)
                                gr.Cells(sourceName).Activation = Activation.NoEdit
                            End If
                    End Select
                Next
            Next

            grdNewCust.Update()
        Catch ex As Exception

        End Try

    End Sub

    Sub LoadGrid()
        If InqueryList.Count > 0 Then
            RefreshGrid()
            pb.Hide()
        Else
            InitialGrid()
        End If
        UpdateToolbarButtons()
    End Sub

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        UpdateInqueryDateLabel()
    End Sub

    Private Sub rbnDaily_CheckedChanged(sender As Object, e As EventArgs) Handles rbnDaily.CheckedChanged
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Private Sub rbnWeekly_CheckedChanged(sender As Object, e As EventArgs) Handles rbnWeekly.CheckedChanged
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Private Sub rbnMonthly_CheckedChanged(sender As Object, e As EventArgs) Handles rbnMonthly.CheckedChanged
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Private Sub rbnYearly_CheckedChanged(sender As Object, e As EventArgs) Handles rbnYearly.CheckedChanged
        Dim rbn As RadioButton = sender
        If rbn.Checked Then
            UpdateInqueryDateLabel()
        End If
    End Sub

    Public Property SelectedEditor As String
    Public Property SelectedEditorName As String
    Private Sub btnLoad_Click_1(sender As Object, e As EventArgs) Handles btnLoad.Click
        SelectedEditor = cboEmp.Value
        SelectedEditorName = cboEmp.Text
        LoadData()
    End Sub

    Sub LoadData()
        If Not bwLoad.IsBusy Then
            UpdateInqueryDateLabel()

            pb.ShowLoadingBar("載入表單")
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        cboEmp.DataSource = OnlineEditorNameList
                        cboEmp.DisplayMember = "EditorName"
                        cboEmp.ValueMember = "EditorName"
                        Dim editor = OnlineEditorNameList.FirstOrDefault(Function(p) p.EmpId = EmpID)
                        If editor IsNot Nothing Then
                            EditorName = editor.EditorName
                            cboEmp.Value = EditorName
                        Else
                            cboEmp.SelectedIndex = 0
                        End If

                        btnLoad.Enabled = True
                        btnLoad.PerformClick()
                    End Sub)
    End Sub

    Private Sub grdNewCust_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdNewCust.AfterCellUpdate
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


    Private Sub grdNewCust_KeyUp(sender As Object, e As KeyEventArgs) Handles grdNewCust.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                grdNewCust.PerformAction(UltraGridAction.ExitEditMode)
            Case Keys.Tab
                'grdNewCust.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub grdNewCust_Paint(sender As Object, e As PaintEventArgs) Handles grdNewCust.Paint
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
        Dim lst = InqueryList.Where(Function(p) p.SourceName = sourceName AndAlso
                                                p.ItemName = itemName AndAlso
                                                p.TotalCustomer.HasValue AndAlso
                                                p.TotalCustomer.Value > 0).ToList

        dsInqueryDetail.Rows.Clear()
        dsInqueryDetail.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdInqueryDetail.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc = lst(i)
            dr.SetCellValue("InqueryDate", dc.InqueryDate.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("TotalCustomer", dc.TotalCustomer)
            dr.SetCellValue("EmpName", dc.EditorName)
            gr.Tag = dc
            dr.Tag = dc
        Next
        grdInqueryDetail.Update()
        If lst.Count > 0 Then
            grdInqueryDetail.Rows(0).Selected = True
        End If
    End Sub

    Public Property SelectedSourceName As String
    Public Property SelectedItemName As String

    Private Sub grdNewCust_AfterCellActivate(sender As Object, e As EventArgs) Handles grdNewCust.AfterCellActivate
        Try
            SelectedSourceName = grdNewCust.ActiveCell.Column.Key
            SelectedItemName = grdNewCust.ActiveCell.Row.Cells("ItemName").Value
            If SelectedSourceName <> "ItemName" Then
                lblInqueryDetail.Text = String.Format("詢間統計表明細 (來源: {0}, 項目: {1})", SelectedSourceName, SelectedItemName)

                Dim totalCustomer = grdNewCust.ActiveCell.Value
                If totalCustomer IsNot DBNull.Value AndAlso totalCustomer > 0 Then
                    LoadInqueryDetail(SelectedSourceName, SelectedItemName)
                Else
                    dsInqueryDetail.Rows.Clear()
                End If
            Else
                SelectedSourceName = ""
                SelectedItemName = ""
                lblInqueryDetail.Text = String.Format("詢間統計表明細 (來源: {0}, 項目: {1})", "未選取", "未選取")
            End If
        Catch ex As Exception

        End Try

    End Sub

    Dim SelectedInqueryKey As Guid? = Nothing
    Dim SelectedInquery As CustomerDailyInquery = Nothing
    Dim IsUserEditable As Boolean = False
    Dim TotalCustomer As Integer? = Nothing

    Private Sub grdInqueryDetail_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdInqueryDetail.AfterSelectChange
        Try
            TotalCustomer = Nothing

            If grdInqueryDetail.Selected.Rows.Count > 0 Then
                SelectedInquery = grdInqueryDetail.Selected.Rows(0).Tag
                Dim dc = SelectedInquery
                Dim editor = SelectedInquery.EditorName
                If editor = EditorName Then
                    btnAddDist.Visible = True
                    btnDeleteDist.Visible = True
                    btnAddArea.Visible = True
                    btnRemoveArea.Visible = True
                    IsUserEditable = True
                Else
                    btnAddDist.Visible = False
                    btnDeleteDist.Visible = False

                    btnAddArea.Visible = False
                    btnRemoveArea.Visible = False
                    IsUserEditable = False
                End If

                If dc.TotalCustomer.HasValue Then
                    TotalCustomer = dc.TotalCustomer.Value
                    lblTotalCustomer.Text = dc.TotalCustomer.Value


                    LoadAreaList(dc.InqueryKey)
                Else
                    lblDistBalance.Text = 0
                    btnAddDist.Enabled = False
                End If
            End If
        Catch ex As Exception

        End Try


    End Sub

    Sub LoadAreaList(inqueryKey As Guid)
        If Not bwLoadArea.IsBusy Then
            SelectedInqueryKey = inqueryKey
            pb.ShowLoadingBar("載入配客表")
            bwLoadArea.RunWorkerAsync()
        End If
    End Sub

    Dim SelectedCountryName As String
    Dim SelectedCityName As String
    Sub LoadDistritionList(dc As CustomerDailyInqueryArea)
        SelectedCountryName = dc.CountryName
        SelectedCityName = dc.CityName
        SelectedInqueryKey = dc.InqueryKey
        If Not bwLoadDist.IsBusy Then
            pb.ShowLoadingBar("載入配客表")
            bwLoadDist.RunWorkerAsync()
        End If
    End Sub

    Private Sub grdInqueryDetail_Paint(sender As Object, e As PaintEventArgs) Handles grdInqueryDetail.Paint
        Try

            If grdInqueryDetail.Selected.Rows.Count > 0 Then
                pnlDist.Visible = True
                pnlArea.Visible = True
            Else
                pnlDist.Visible = False
                pnlArea.Visible = False
            End If

            pnlDist.BringToFront()
            pnlArea.BringToFront()
        Catch ex As Exception

        End Try

    End Sub

    Public Property InqueryAreaList As New List(Of CustomerDailyInqueryArea)
    Public Property DistList As New List(Of CustomerDistribution)

    Private Sub grdDistDetail_Paint(sender As Object, e As PaintEventArgs) Handles grdDistDetail.Paint
        UpdateDistButtons()
    End Sub

    Private Sub bwLoadDist_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadDist.DoWork
        DistList = CustInqFactory.Instance.GetDistributionList(SelectedInqueryKey, SelectedCountryName, SelectedCityName)
    End Sub

    Private Sub bwLoadDist_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadDist.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        dsDistDetail.Rows.Clear()
                        dsDistDetail.Rows.SetCount(DistList.Count)
                        For i As Integer = 0 To DistList.Count - 1
                            Dim gr = grdDistDetail.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            Dim dc As CustomerDistribution = DistList(i)
                            gr.Tag = dc
                            dr.Tag = dc

                            dr.SetCellValue("CustName", dc.CustName)
                            dr.SetCellValue("CompanyName", dc.CompanyName)
                            dr.SetCellValue("ScheduleDate", dc.ScheduleDate)
                            dr.SetCellValue("ScheduleHour", dc.ScheduleHour)
                            dr.SetCellValue("ScheduleTime", dc.Scheduletime.Value.ToString("yyyy年MM月dd日HH時"))
                        Next
                        grdDistDetail.Update()
                        'UpdateDistButtons()
                    End Sub)
    End Sub

    Sub UpdateDistButtons()
        If grdDistDetail.Selected.Rows.Count > 0 Then
            btnDeleteDist.Enabled = True
        Else
            btnDeleteDist.Enabled = False
        End If

        If grdArea.ActiveRow IsNot Nothing Then
            Dim dc As CustomerDailyInqueryArea = grdArea.ActiveRow.Tag
            Dim inqueryKey = dc.InqueryKey
            If dc.CustomerNumber.HasValue Then
                Dim totalCustomer = dc.CustomerNumber.Value
                lblDistTotal.Text = totalCustomer

                Dim customerCount = DistList.Count()
                Dim balance = totalCustomer - customerCount
                If balance > 0 Then
                    btnAddDist.Enabled = True
                Else
                    btnAddDist.Enabled = False
                End If
                lblDistBalance.Text = balance
                If balance = 0 Then
                    btnAddDist.Enabled = False
                End If
            Else
                btnAddDist.Enabled = False
                lblDistBalance.Text = 0
            End If
        Else
            btnAddDist.Enabled = False
            lblDistTotal.Text = 0
        End If
    End Sub

    Private Sub btnAddDist_Click(sender As Object, e As EventArgs) Handles btnAddDist.Click
        If grdArea.ActiveRow IsNot Nothing Then
            SelectedActiveArea = grdArea.ActiveRow.Tag
        End If
        If SelectedActiveArea IsNot Nothing Then
            Dim frm As New frm配客單()
            frm.SelectedInquery = SelectedInquery
            frm.SelectedArea = SelectedActiveArea

            frm.EditorName = SelectedInquery.EditorName

            If frm.ShowDialog(Me) = DialogResult.OK Then
                If Not bwUpdateDist.IsBusy Then
                    pb.ShowLoadingBar("新增配客表")
                    bwUpdateDist.RunWorkerAsync(frm.ReturnDist)
                End If
            End If
        End If

    End Sub

    Private Sub btnDeleteDist_Click(sender As Object, e As EventArgs) Handles btnDeleteDist.Click
        If grdDistDetail.Selected.Rows.Count > 0 Then
            If MessageBox.Show("確定移除選取的配客表?", "警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                Exit Sub
            End If
            If Not bwUpdateDist.IsBusy Then
                pb.ShowLoadingBar("移除配客表...")
                Dim dc As CustomerDistribution = grdDistDetail.Selected.Rows(0).Tag
                dc.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateDist.RunWorkerAsync(dc)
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

    Private Sub bwUpdateDist_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateDist.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        Dim userState As String = rs.Tag
                        Select Case userState
                            Case "insert"
                                If rs.IsSuccess Then
                                    LoadDistritionList(SelectedActiveArea)
                                    Factory.ShowBalloonTip("新增成功")
                                Else
                                    MessageBox.Show(rs.message, "新增失敗", MessageBoxButtons.OK)
                                End If
                            Case "delete"
                                If rs.IsSuccess Then
                                    grdDistDetail.Selected.Rows(0).Delete(False)
                                    Factory.ShowBalloonTip("移除成功")
                                Else
                                    MessageBox.Show(rs.message, "移除失敗", MessageBoxButtons.OK)
                                End If
                        End Select
                    End Sub)
    End Sub

    Private Sub frm每日詢問量統計_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwInitialInquery = Nothing
        bwInitLoad = Nothing
        bwLoad = Nothing
        bwLoadDist = Nothing
        pb.Hide()
        pb.Dispose()
        pb = Nothing
    End Sub

    Private Sub bwLoadArea_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadArea.DoWork
        InqueryAreaList = CustInqFactory.Instance.GetInqueryArea(SelectedInqueryKey)
    End Sub

    Dim SourceCountries As New List(Of CustomerDailyInquerySourceCountry)
    Dim SourceCities As New List(Of CustomerDailyInquerySourceCity)
    Private Sub bwLoadArea_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadArea.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsArea.Rows.Clear()
                        dsArea.Rows.SetCount(InqueryAreaList.Count)


                        Dim ft = New Font("Arial", 11)
                        Dim areaTotalNum As Integer = 0
                        For i As Integer = 0 To InqueryAreaList.Count - 1
                            Dim dc As CustomerDailyInqueryArea = InqueryAreaList(i)
                            Dim gr = grdArea.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = dc
                            dr.Tag = dc
                            areaTotalNum += dc.CustomerNumber

                            dr.SetCellValue("CountryName", dc.CountryName)
                            dr.SetCellValue("CityName", dc.CityName)

                            gr.Cells("CountryName").Activation = Activation.NoEdit
                            gr.Cells("CityName").Activation = Activation.NoEdit

                            dr.SetCellValue("CustomerNumber", dc.CustomerNumber)
                            gr.Update()

                            Dim dpCountry As New UltraDropDown() ' UltraDropDown()
                            dpCountry.Font = ft
                            dpCountry.Text = ""
                            dpCountry.DataSource = SourceCountries
                            dpCountry.DisplayMember = "CountryName"
                            dpCountry.ValueMember = "CountryName"
                            dpCountry.Tag = dc
                            dpCountry.DisplayLayout.Bands(0).ColHeadersVisible = False

                            dpCountry.DisplayLayout.Bands(0).Columns("RecordState").Hidden = True

                            grdArea.DisplayLayout.Bands(0).Columns("CountryName").ValueList = dpCountry

                            Dim dpCity As New UltraDropDown()
                            Dim countryName = dc.CountryName
                            Dim lstCity = SourceCities.Where(Function(f) f.CountryName = countryName).ToList()
                            dpCity.Text = ""
                            dpCity.Tag = dc
                            dpCity.Font = ft
                            dpCity.DataSource = lstCity

                            dpCity.DisplayMember = "CityName"
                            dpCity.ValueMember = "CityName"
                            dpCity.DisplayLayout.Bands(0).ColHeadersVisible = False

                            grdArea.DisplayLayout.Bands(0).Columns("CityName").ValueList = dpCity

                            AddHandler dpCity.BeforeDropDown, Sub(s1 As Object, e1 As CancelEventArgs)
                                                                  dpCity = s1
                                                                  dc = dpCity.Tag
                                                                  countryName = dc.CountryName
                                                                  lstCity = SourceCities.Where(Function(f) f.CountryName = countryName).ToList()
                                                                  dpCity.DataSource = lstCity
                                                                  dpCity.DisplayMember = "CityName"
                                                                  dpCity.ValueMember = "CityName"

                                                                  dpCity.DisplayLayout.Bands(0).Columns("CountryName").Hidden = True
                                                                  dpCity.DisplayLayout.Bands(0).Columns("RecordState").Hidden = True
                                                              End Sub


                            gr.Cells("btnConfirm").Value = "更新"
                            'gr.Cells("btnConfirm").Activation = Activation.Disabled
                            gr.Cells("btnConfirm").Hidden = True
                        Next
                        grdArea.Update()


                        If TotalCustomer.HasValue Then
                            lblAreaTotalNumber.Text = TotalCustomer - areaTotalNum
                        End If


                        If IsUserEditable Then
                            grdArea.DisplayLayout.Bands(0).Columns("CountryName").CellActivation = Activation.AllowEdit
                            grdArea.DisplayLayout.Bands(0).Columns("CityName").CellActivation = Activation.AllowEdit
                            grdArea.DisplayLayout.Bands(0).Columns("CustomerNumber").CellActivation = Activation.AllowEdit
                        Else
                            grdArea.DisplayLayout.Bands(0).Columns("CountryName").CellActivation = Activation.NoEdit
                            grdArea.DisplayLayout.Bands(0).Columns("CityName").CellActivation = Activation.NoEdit
                            grdArea.DisplayLayout.Bands(0).Columns("CustomerNumber").CellActivation = Activation.NoEdit
                        End If
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub cboEmp_BeforeDropDown(sender As Object, e As CancelEventArgs) Handles cboEmp.BeforeDropDown

    End Sub

    Private Sub grdArea_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdArea.AfterCellUpdate
        Dim dc As CustomerDailyInqueryArea = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "CountryName"
                dc.CountryName = e.Cell.Value
            Case "CityName"
                dc.CityName = e.Cell.Value
            Case "CustomerNumber"
                dc.CustomerNumber = e.Cell.Value
        End Select

        If e.Cell.Column.Key <> "btnConfirm" Then
            If dc.RecordState = BaseBeauty.enuRecordState.None Then
                dc.RecordState = BaseBeauty.enuRecordState.Modified
                e.Cell.Row.Cells("btnConfirm").Hidden = False
            End If
        End If

    End Sub

    Private Sub grdArea_AfterColPosChanged(sender As Object, e As AfterColPosChangedEventArgs) Handles grdArea.AfterColPosChanged

    End Sub

    Private Sub grdDistDetail_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdDistDetail.AfterSelectChange

    End Sub

    Private Sub grdArea_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdArea.AfterSelectChange


    End Sub

    Private Sub grdArea_AfterCellActivate(sender As Object, e As EventArgs) Handles grdArea.AfterCellActivate

    End Sub

    Dim AreaTotalCustomer As Integer? = Nothing
    Dim AvailableAreaCustomer As Integer = 0
    Sub UpdateAreaTotalCustomer()
        AreaTotalCustomer = 0
        For Each gr In grdArea.Rows
            Dim dc As CustomerDailyInqueryArea = gr.Tag
            AreaTotalCustomer += dc.CustomerNumber
        Next
        If TotalCustomer.HasValue Then
            AvailableAreaCustomer = TotalCustomer - AreaTotalCustomer
        End If

    End Sub

    Function GetAreaTotalCustomerExcept(countryName As String, cityName As String) As Integer
        Dim retVal As Integer = 0
        For Each gr In grdArea.Rows
            Dim dc As CustomerDailyInqueryArea = gr.Tag
            If dc.CountryName = countryName AndAlso
                dc.CityName = cityName Then
                Continue For
            End If

            retVal += dc.CustomerNumber
        Next

        Return retVal

    End Function

    Private Sub grdArea_Paint(sender As Object, e As PaintEventArgs) Handles grdArea.Paint
        UpdateAreaTotalCustomer()

        If TotalCustomer.HasValue Then
            lblAreaTotalNumber.Text = TotalCustomer - AreaTotalCustomer
        Else
            lblAreaTotalNumber.Text = String.Empty
            lblTotalCustomer.Text = String.Empty
        End If

        Dim gr = grdArea.ActiveRow
        If gr IsNot Nothing Then
            Dim dc As CustomerDailyInqueryArea = gr.Tag
            If dc IsNot Nothing AndAlso
                dc.RecordState = BaseBeauty.enuRecordState.None Then

                'btnAddDist.Enabled = True
                'btnDeleteDist.Enabled = True

                'LoadDistritionList(dc)

            Else
                'btnAddDist.Enabled = False
                'btnDeleteDist.Enabled = False
            End If
        Else
            'btnAddDist.Enabled = False
            'btnDeleteDist.Enabled = False
            dsDistDetail.Rows.Clear()
        End If

        If TotalCustomer - AreaTotalCustomer > 0 Then
            btnAddArea.Enabled = True
        Else
            btnAddArea.Enabled = False
        End If

        'UpdateDistButtons()
    End Sub

    Private Sub btnAddArea_Click(sender As Object, e As EventArgs) Handles btnAddArea.Click
        Dim dc As New CustomerDailyInqueryArea
        UpdateAreaTotalCustomer()

        If AvailableAreaCustomer <= 0 Then
            MessageBox.Show("無可配客數量", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        If grdInqueryDetail.Selected.Rows.Count > 0 Then
            Dim cdi As CustomerDailyInquery = grdInqueryDetail.Selected.Rows(0).Tag
            Dim inqueryKey = cdi.InqueryKey

            InqueryAreaList.Add(dc)
            dc.RecordState = BaseBeauty.enuRecordState.Inserted

            Dim gr = grdArea.DisplayLayout.Bands(0).AddNew()
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc



            dc.CountryName = ""
            dc.CityName = ""
            dc.CustomerNumber = AvailableAreaCustomer
            dc.InqueryKey = inqueryKey
            dr.SetCellValue("CountryName", dc.CountryName)
            dr.SetCellValue("CityName", dc.CityName)
            dr.SetCellValue("CustomerNumber", dc.CustomerNumber)

            gr.Cells("btnConfirm").Value = "新增確認"

            Dim ft = New Font("Arial", 11)
            Dim dpCountry As UltraDropDown = grdArea.DisplayLayout.Bands(0).Columns("CountryName").ValueList
            If dpCountry Is Nothing Then
                dpCountry = New UltraDropDown() ' UltraDropDown()

                dpCountry.Font = ft
                dpCountry.Text = ""
                dpCountry.DataSource = SourceCountries
                dpCountry.DisplayMember = "CountryName"
                dpCountry.ValueMember = "CountryName"
                dpCountry.Tag = dc
                dpCountry.DisplayLayout.Bands(0).ColHeadersVisible = False

                dpCountry.DisplayLayout.Bands(0).Columns("RecordState").Hidden = True
            End If
            grdArea.DisplayLayout.Bands(0).Columns("CountryName").ValueList = dpCountry

            Dim dpCity As UltraDropDown = grdArea.DisplayLayout.Bands(0).Columns("CityName").ValueList
            If dpCity Is Nothing Then
                dpCity = New UltraDropDown
                dpCity.DisplayLayout.Bands(0).ColHeadersVisible = False

                dpCity.Tag = dc
                dpCity.Font = ft
                grdArea.DisplayLayout.Bands(0).Columns("CityName").ValueList = dpCity
            End If
            AddHandler dpCity.BeforeDropDown, Sub(s1 As Object, e1 As CancelEventArgs)
                                                  dpCity = s1
                                                  Dim countryName = dc.CountryName
                                                  Dim lstCity = SourceCities.Where(Function(f) f.CountryName = countryName).ToList()
                                                  dpCity.DataSource = lstCity
                                                  dpCity.DisplayMember = "CityName"
                                                  dpCity.ValueMember = "CityName"

                                                  dpCity.DisplayLayout.Bands(0).Columns("CountryName").Hidden = True
                                                  dpCity.DisplayLayout.Bands(0).Columns("RecordState").Hidden = True
                                              End Sub

        End If




    End Sub

    Private Sub btnRemoveArea_Click(sender As Object, e As EventArgs) Handles btnRemoveArea.Click
        If grdArea.ActiveRow IsNot Nothing Then
            If MessageBox.Show("確定移除?", "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                Exit Sub
            End If
            grdArea.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdArea_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdArea.AfterRowsDeleted
        UpdateAreaTotalCustomer()
    End Sub

    Private Sub grdArea_CellChange(sender As Object, e As CellEventArgs) Handles grdArea.CellChange
        Select Case e.Cell.Column.Key
            Case "CountryName"
                grdArea.PerformAction(UltraGridAction.ExitEditMode)

            Case "CityName"
                grdArea.PerformAction(UltraGridAction.ExitEditMode)

                '    Case "CustomerNumber"
                '        Dim dc As CustomerDailyInqueryArea = e.Cell.Row.Tag
                '        dc.CustomerNumber = e.Cell.Value
        End Select
    End Sub

    Private Sub grdArea_KeyDown(sender As Object, e As KeyEventArgs) Handles grdArea.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter, Keys.Tab
                If grdArea.ActiveCell IsNot Nothing AndAlso
            grdArea.ActiveCell.Column.Key = "CustomerNumber" Then

                    grdArea.PerformAction(UltraGridAction.ExitEditMode)
                End If
        End Select

    End Sub

    Private Sub grdArea_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdArea.BeforeCellUpdate
        Select Case e.Cell.Column.Key
            Case "CustomerNumber"
                Dim dc As CustomerDailyInqueryArea = e.Cell.Row.Tag
                Dim countryName = dc.CountryName
                Dim cityName = dc.CityName

                'Dim intAvailable As Integer = 0
                Dim totalNumberExcept = GetAreaTotalCustomerExcept(countryName, cityName)
                Dim currentCustomerNumber As Integer = e.Cell.Text

                'intAvailable = TotalCustomer - (totalNumberExcept + currentCustomerNumber)

                Dim originalNumber As Integer = 0
                If e.Cell.Value IsNot Nothing Then
                    originalNumber = e.Cell.Value
                End If

                If (currentCustomerNumber + totalNumberExcept) > TotalCustomer Then
                    MessageBox.Show("超過分配數量", "系統提示", MessageBoxButtons.OK)
                    e.Cancel = True
                End If
        End Select
    End Sub

    Dim SelectedAreaRow As UltraGridRow = Nothing
    Dim SelectedActiveArea As CustomerDailyInqueryArea

    Private Sub grdArea_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdArea.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnConfirm"
                Dim dc As CustomerDailyInqueryArea = e.Cell.Row.Tag
                Dim countryName = dc.CountryName
                Dim cityName = dc.CityName

                Dim customerNumber As Integer = 0
                If dc.CustomerNumber.HasValue Then
                    customerNumber = dc.CustomerNumber.Value
                End If

                If String.IsNullOrEmpty(countryName) OrElse
                    String.IsNullOrEmpty(cityName) Then

                    MessageBox.Show("國家和地區必須指定", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If

                If customerNumber = 0 Then
                    MessageBox.Show("詢問人數必須大於0", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If

                If InqueryAreaList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.CountryName = countryName AndAlso p.CityName = cityName).Count > 1 Then
                    MessageBox.Show("國家和地區不可重覆指定", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If

                If Not bwUpdateArea.IsBusy Then
                    pb.ShowLoadingBar()
                    SelectedAreaRow = e.Cell.Row
                    bwUpdateArea.RunWorkerAsync(dc)
                End If
        End Select
    End Sub

    Private Sub grdArea_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdArea.BeforeRowsDeleted
        Dim dc As CustomerDailyInqueryArea = e.Rows(0).Tag
        dc.RecordState = BaseBeauty.enuRecordState.Deleted
        pb.ShowLoadingBar()
        bwUpdateArea.RunWorkerAsync(dc)
    End Sub

    Private Sub bwUpdateArea_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateArea.DoWork
        Dim dc As CustomerDailyInqueryArea = e.Argument
        Dim rs = CustInqFactory.Instance.UpdateCustomerDailyInqueryArea(dc)
        rs.Tag = dc
        e.Result = rs

    End Sub

    Private Sub bwUpdateArea_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateArea.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Dim dc As CustomerDailyInqueryArea = rs.Tag
                            Select Case dc.RecordState
                                Case BaseBeauty.enuRecordState.Deleted
                                    InqueryAreaList.Remove(dc)
                                    Factory.ShowBalloonTip("移除成功")
                                Case Else
                                    Factory.ShowBalloonTip("更新成功")
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    If SelectedAreaRow IsNot Nothing Then
                                        SelectedAreaRow.Cells("btnConfirm").Value = "更新"
                                        SelectedAreaRow.Cells("btnConfirm").Hidden = True

                                        SelectedAreaRow.Cells("CountryName").Activation = Activation.NoEdit
                                        SelectedAreaRow.Cells("CityName").Activation = Activation.NoEdit
                                        SelectedAreaRow.Selected = True
                                        SelectedAreaRow.Activated = True

                                        UpdateDistButtons()
                                    End If

                            End Select
                        Else
                            MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub

    Private Sub grdArea_AfterRowActivate(sender As Object, e As EventArgs) Handles grdArea.AfterRowActivate
        Dim gr = grdArea.ActiveRow
        If gr IsNot Nothing Then
            Dim dc As CustomerDailyInqueryArea = gr.Tag
            If dc IsNot Nothing AndAlso
                dc.RecordState = BaseBeauty.enuRecordState.None Then

                btnAddDist.Enabled = True
                'btnDeleteDist.Enabled = True

                LoadDistritionList(dc)

            Else
                btnAddDist.Enabled = False
                'btnDeleteDist.Enabled = False
            End If
        Else
            btnAddDist.Enabled = False
            'btnDeleteDist.Enabled = False
        End If
    End Sub
End Class

Class LookupItem
    Public Property Name As String
    Public Property SortBy As Integer
End Class