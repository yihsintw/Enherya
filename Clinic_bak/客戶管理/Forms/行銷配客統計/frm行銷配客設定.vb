Imports System.ComponentModel
Imports System.IO

Public Class frm行銷配客設定
    Public Property SourceList As List(Of CustomerDailyInquerySource)
    Public Property ItemList As List(Of CustomerDailyInqueryItem)

    Sub InitialGrid()


    End Sub

    Dim pb As New frmLoadingData

    Public Property EmpID As String
    Public Property EmpName As String
    Public Property EditorName As String
    Sub InitialLoad()
        Dim svrdate = Factory.ServerDateTime
        EmpID = CurrentUser.instance.LoginInfo.emp_id
        EmpName = CurrentUser.instance.LoginInfo.emp_name



        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar("初始化")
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

    Public Property CompanyID As Integer

    Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)
    Private Sub frm匯入客戶來源_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()
    End Sub

    Dim dateFrom As Date
    Dim dateEnd As Date
    Dim CountryList As New List(Of CustomerDailyInquerySourceCountry)
    Dim CityList As New List(Of CustomerDailyInquerySourceCity)

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        SourceList = CustInqFactory.Instance.GetInquerySourceList()
        ItemList = CustInqFactory.Instance.GetInqueryItemList()

        CountryList = CustInqFactory.Instance.GetSourceCountries()
        CityList = CustInqFactory.Instance.GetSourceCities()
    End Sub

    Public Property InqueryList As List(Of CustomerDailyInquery)
    Public Property DistributionList As List(Of CustomerDistribution)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        InqueryList = CustInqFactory.Instance.GetCustomerMonthInquery(SelectedEditor, inqueryYear, inqueryMonth)
        DistributionList = CustInqFactory.Instance.GetCustomerMonthDistributions(SelectedEditor, inqueryYear, inqueryMonth)

    End Sub







    Dim dt小編配客統計 As New DataTable


    Public Property SelectedEditor As String
    Public Property SelectedEditorName As String

    Dim inqueryMonth As Integer
    Dim inqueryYear As Integer


    Function UpdateInquery(inq As CustomerDailyInquery) As ReturnStatus
        If Not bwUpdate.IsBusy Then
            bwUpdate.RunWorkerAsync(inq)
        End If
    End Function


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


    Public Property DistList As New List(Of CustomerDistribution)

    Private Sub bwLoadDist_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadDist.DoWork
        DistList = CustInqFactory.Instance.GetDistributionList(SelectedInqueryKey, SelectedCountryName, SelectedCityName)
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

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadSource()
                        LoadItem()

                        LoadCountry
                        pb.Hide()


                    End Sub)
    End Sub

    Sub LoadSource()
        dsSource.Rows.Clear()
        dsSource.Rows.SetCount(SourceList.Count)
        For i As Integer = 0 To SourceList.Count - 1
            Dim dc As CustomerDailyInquerySource = SourceList(i)
            Dim gr = grdSource.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("SourceName", dc.SourceName)
            dr.SetCellValue("SortBy", dc.SortBy)

            gr.Update()
        Next
    End Sub

    Sub LoadItem()
        dsItem.Rows.Clear()
        dsItem.Rows.SetCount(ItemList.Count)
        For i As Integer = 0 To ItemList.Count - 1
            Dim dc As CustomerDailyInqueryItem = ItemList(i)
            Dim gr = grdItem.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("ItemName", dc.ItemName)
            dr.SetCellValue("SortBy", dc.SortBy)

            gr.Update()
        Next
    End Sub

    Sub LoadCountry()
        dsCountry.Rows.Clear()
        dsCountry.Rows.SetCount(CountryList.Count)
        For i As Integer = 0 To CountryList.Count - 1
            Dim dc As CustomerDailyInquerySourceCountry = CountryList(i)
            Dim gr = grdCountry.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("CountryName", dc.CountryName)

            gr.Update()
        Next
    End Sub

    Sub LoadCity()
        If grdCountry.ActiveRow IsNot Nothing Then
            Dim gr = grdCountry.ActiveRow
            Dim dc As CustomerDailyInquerySourceCountry = gr.Tag

            Dim countryName = dc.CountryName
            SelectedCountryName = countryName
            Dim lst = CityList.Where(Function(p) p.CountryName = countryName).ToList()
            dsCity.Rows.Clear()
            dsCity.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim dc1 As CustomerDailyInquerySourceCity = lst(i)
                Dim gr1 = grdCity.Rows(i)
                Dim dr1 As UltraDataRow = gr1.ListObject
                gr1.Tag = dc1
                dr1.Tag = dc1
                dr1.SetCellValue("CityName", dc1.CityName)

                gr1.Update()
            Next

        End If
    End Sub

    Private Sub grdCountry_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdCountry.AfterSelectChange
        LoadCity()
    End Sub

    Private Sub grdSource_Paint(sender As Object, e As PaintEventArgs) Handles grdSource.Paint
        If grdSource.ActiveRow IsNot Nothing Then
            btnRemoveSource.Enabled = True
        Else
            btnRemoveSource.Enabled = False
        End If
    End Sub

    Private Sub grdItem_Paint(sender As Object, e As PaintEventArgs) Handles grdItem.Paint
        If grdItem.ActiveRow IsNot Nothing Then
            btnRemoveItem.Enabled = True
        Else
            btnRemoveItem.Enabled = False
        End If
    End Sub

    Private Sub grdItem_AfterRowActivate(sender As Object, e As EventArgs) Handles grdItem.AfterRowActivate

    End Sub

    Private Sub grdSource_AfterRowActivate(sender As Object, e As EventArgs) Handles grdSource.AfterRowActivate

    End Sub

    Private Sub grdCountry_Paint(sender As Object, e As PaintEventArgs) Handles grdCountry.Paint
        If grdItem.ActiveRow IsNot Nothing Then
            btnRemoveCountry.Enabled = True
        Else
            btnRemoveCountry.Enabled = False
        End If
    End Sub

    Private Sub grdCity_Paint(sender As Object, e As PaintEventArgs) Handles grdCity.Paint
        If grdCity.Selected.Rows.Count > 0 Then
            btnRemoveCity.Enabled = True
        Else
            btnRemoveCity.Enabled = False
        End If
    End Sub

    Private Sub btnAddSource_Click(sender As Object, e As EventArgs) Handles btnAddSource.Click
        Dim frm As New frm新增配客項目(frm新增配客項目.enuItemTypes.InquerySource)
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim sourceName = (frm.ItemName & "").Trim()
            If SourceList.Where(Function(p) Trim(p.SourceName).ToLower() = Trim(sourceName).ToLower()).Any Then
                MessageBox.Show("來源項目己經存在", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newSource As New CustomerDailyInquerySource() With {
            .SourceName = sourceName,
            .SortBy = 0
            }
            newSource.RecordState = BaseBeauty.enuRecordState.Inserted
            If Not bwUpdateSource.IsBusy Then
                bwUpdateSource.RunWorkerAsync(newSource)
            End If

        End If
    End Sub

    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        Dim frm As New frm新增配客項目(frm新增配客項目.enuItemTypes.InqueryItem)
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim itemName = (frm.ItemName & "").Trim()
            If ItemList.Where(Function(p) Trim(p.ItemName).ToLower() = Trim(itemName).ToLower()).Any Then
                MessageBox.Show("項目己經存在", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newItem As New CustomerDailyInqueryItem() With {
            .ItemName = itemName,
            .SortBy = 0
            }

            newItem.RecordState = BaseBeauty.enuRecordState.Inserted
            If Not bwUpdateItem.IsBusy Then
                bwUpdateItem.RunWorkerAsync(newItem)
            End If


        End If
    End Sub

    Private Sub tnAddCountry_Click(sender As Object, e As EventArgs) Handles tnAddCountry.Click
        Dim frm As New frm新增配客項目(frm新增配客項目.enuItemTypes.InqueryCountry)
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim countryName = (frm.ItemName & "").Trim()
            If CountryList.Where(Function(p) Trim(p.CountryName).ToLower() = Trim(countryName).ToLower()).Any Then
                MessageBox.Show("國家己經存在", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newItem As New CustomerDailyInquerySourceCountry() With {
            .CountryName = countryName
            }

            newItem.RecordState = BaseBeauty.enuRecordState.Inserted
            If Not bwUpdateCountry.IsBusy Then
                bwUpdateCountry.RunWorkerAsync(newItem)
            End If


        End If
    End Sub

    Private Sub btnAddCity_Click(sender As Object, e As EventArgs) Handles btnAddCity.Click
        Dim frm As New frm新增配客項目(frm新增配客項目.enuItemTypes.InqueryCity)
        If frm.ShowDialog(Me) = DialogResult.OK Then

            Dim CityName = (frm.ItemName & "").Trim()
            If CityList.Where(Function(p) Trim(p.CountryName).ToLower() = SelectedCountryName.ToLower() AndAlso Trim(p.CityName).ToLower() = Trim(CityName).ToLower()).Any Then
                MessageBox.Show("城市地區己經存在", "系統提示", MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newItem As New CustomerDailyInquerySourceCity() With {
                .CountryName = SelectedCountryName,
                .CityName = CityName
            }

            newItem.RecordState = BaseBeauty.enuRecordState.Inserted
            If Not bwUpdateCity.IsBusy Then
                bwUpdateCity.RunWorkerAsync(newItem)
            End If


        End If
    End Sub

    Private Sub bwUpdateSource_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateSource.DoWork
        Dim dc As CustomerDailyInquerySource = e.Argument
        Dim rs = CustInqFactory.Instance.UpdateSource(dc)
        rs.Tag = dc
        e.Result = rs
    End Sub

    Private Sub bwUpdateSource_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateSource.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Dim dc As CustomerDailyInquerySource = rs.Tag
                        If rs.IsSuccess Then

                            Select Case dc.RecordState
                                Case BaseBeauty.enuRecordState.Inserted
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    SourceList.Insert(0, dc)
                                    Dim dr As UltraDataRow = dsSource.Rows.Insert(0)
                                    Dim sourceName = dc.SourceName
                                    dr.SetCellValue("SourceName", sourceName)
                                    dr.SetCellValue("SortBy", 0)
                                    dr.Tag = dc
                                    Dim gr = grdSource.Rows(0)
                                    gr.Tag = dc
                                    gr.Cells("SortBy").Activated = True
                                    grdSource.PerformAction(UltraGridAction.EnterEditMode)
                                    gr.Cells("SortBy").SelectAll()

                                    Factory.ShowBalloonTip("新增成功")
                                Case BaseBeauty.enuRecordState.Modified
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    Factory.ShowBalloonTip("更新成功")

                                    grdSource.DisplayLayout.Bands(0).Columns("SortBy").SortIndicator = SortIndicator.Ascending
                                    grdSource.Refresh()
                                Case BaseBeauty.enuRecordState.Deleted
                                    SourceList.Remove(dc)

                                    Factory.ShowBalloonTip("刪除成功")
                                    Dim gr = grdSource.Rows.FirstOrDefault(Function(p) p.Tag Is dc)
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                            End Select

                        Else
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdSource_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdSource.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "SortBy"
                Dim dc As CustomerDailyInquerySource = e.Cell.Row.Tag
                dc.SortBy = e.Cell.Value
                If Not bwUpdateSource.IsBusy Then
                    dc.RecordState = BaseBeauty.enuRecordState.Modified
                    bwUpdateSource.RunWorkerAsync(dc)
                End If
        End Select
    End Sub

    Private Sub grdSource_KeyDown(sender As Object, e As KeyEventArgs) Handles grdSource.KeyDown
        If grdSource.ActiveRow IsNot Nothing _
            AndAlso grdSource.ActiveRow.Cells("SortBy").Activated Then
            Select Case e.KeyCode
                Case Keys.Enter
                    grdSource.PerformAction(UltraGridAction.ExitEditMode)
            End Select
        End If

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "重新排序"
                grdSource.DisplayLayout.Bands(0).Columns("SortBy").SortIndicator = SortIndicator.Ascending
                grdSource.Refresh()

                grdItem.DisplayLayout.Bands(0).Columns("SortBy").SortIndicator = SortIndicator.Ascending
                grdItem.Refresh()
        End Select
    End Sub

    Private Sub frm行銷配客設定_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub btnRemoveSource_Click(sender As Object, e As EventArgs) Handles btnRemoveSource.Click
        If grdSource.ActiveRow IsNot Nothing Then
            If Not bwUpdateSource.IsBusy Then
                If MessageBox.Show("確定刪除諮詢來源?" & vbCrLf & "(刪除的項目將無法還原)", "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If

                Dim dc As CustomerDailyInquerySource = grdSource.ActiveRow.Tag
                dc.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateSource.RunWorkerAsync(dc)
            End If


        End If
    End Sub

    Private Sub bwUpdateItem_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateItem.DoWork
        Dim dc As CustomerDailyInqueryItem = e.Argument
        Dim rs = CustInqFactory.Instance.UpdateItem(dc)
        rs.Tag = dc
        e.Result = rs
    End Sub

    Private Sub bwUpdateItem_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Dim dc As CustomerDailyInqueryItem = rs.Tag
                        If rs.IsSuccess Then

                            Select Case dc.RecordState
                                Case BaseBeauty.enuRecordState.Inserted
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    ItemList.Insert(0, dc)
                                    Dim dr As UltraDataRow = dsItem.Rows.Insert(0)
                                    Dim itemName = dc.ItemName
                                    dr.SetCellValue("ItemName", itemName)
                                    dr.SetCellValue("SortBy", 0)
                                    dr.Tag = dc
                                    Dim gr = grdItem.Rows(0)
                                    gr.Tag = dc
                                    gr.Cells("SortBy").Activated = True
                                    grdItem.PerformAction(UltraGridAction.EnterEditMode)
                                    gr.Cells("SortBy").SelectAll()

                                    Factory.ShowBalloonTip("新增成功")
                                Case BaseBeauty.enuRecordState.Modified
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    Factory.ShowBalloonTip("更新成功")

                                    grdItem.DisplayLayout.Bands(0).Columns("SortBy").SortIndicator = SortIndicator.Ascending
                                    grdItem.Refresh()
                                Case BaseBeauty.enuRecordState.Deleted
                                    ItemList.Remove(dc)

                                    Factory.ShowBalloonTip("刪除成功")
                                    Dim gr = grdItem.Rows.FirstOrDefault(Function(p) p.Tag Is dc)
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                            End Select

                        Else
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdItem_KeyDown(sender As Object, e As KeyEventArgs) Handles grdItem.KeyDown
        If grdItem.ActiveRow IsNot Nothing _
            AndAlso grdItem.ActiveRow.Cells("SortBy").Activated Then
            Select Case e.KeyCode
                Case Keys.Enter
                    grdItem.PerformAction(UltraGridAction.ExitEditMode)
            End Select
        End If
    End Sub

    Private Sub grdItem_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdItem.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "SortBy"
                Dim dc As CustomerDailyInqueryItem = e.Cell.Row.Tag
                dc.SortBy = e.Cell.Value
                If Not bwUpdateItem.IsBusy Then
                    dc.RecordState = BaseBeauty.enuRecordState.Modified
                    bwUpdateItem.RunWorkerAsync(dc)
                End If
        End Select
    End Sub

    Private Sub btnRemoveItem_Click(sender As Object, e As EventArgs) Handles btnRemoveItem.Click
        If grdItem.ActiveRow IsNot Nothing Then
            If Not bwUpdateItem.IsBusy Then
                If MessageBox.Show("確定刪除諮詢項目?" & vbCrLf & "(刪除的項目將無法還原)", "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If

                Dim dc As CustomerDailyInqueryItem = grdItem.ActiveRow.Tag
                dc.RecordState = BaseBeauty.enuRecordState.Deleted
                bwUpdateItem.RunWorkerAsync(dc)
            End If


        End If
    End Sub

    Private Sub bwUpdateCountry_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateCountry.DoWork
        Dim dc As CustomerDailyInquerySourceCountry = e.Argument
        Dim rs = CustInqFactory.Instance.UpdateCountry(dc)
        rs.Tag = dc
        e.Result = rs
    End Sub

    Private Sub bwUpdateCountry_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateCountry.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Dim dc As CustomerDailyInquerySourceCountry = rs.Tag
                        If rs.IsSuccess Then

                            Select Case dc.RecordState
                                Case BaseBeauty.enuRecordState.Inserted
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    CountryList.Insert(0, dc)
                                    Dim dr As UltraDataRow = dsCountry.Rows.Insert(0)
                                    Dim countryName = dc.CountryName
                                    dr.SetCellValue("CountryName", countryName)
                                    dr.Tag = dc
                                    Dim gr = grdCountry.Rows(0)
                                    gr.Tag = dc
                                    gr.Activated = True
                                    gr.Selected = True

                                    Factory.ShowBalloonTip("新增成功")

                                    LoadCity()
                                Case BaseBeauty.enuRecordState.Modified
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    Factory.ShowBalloonTip("更新成功")
                                Case BaseBeauty.enuRecordState.Deleted
                                    CountryList.Remove(dc)

                                    Factory.ShowBalloonTip("刪除成功")
                                    Dim gr = grdCountry.Rows.FirstOrDefault(Function(p) p.Tag Is dc)
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                            End Select

                        Else
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnRemoveCountry_Click(sender As Object, e As EventArgs) Handles btnRemoveCountry.Click
        If grdCountry.ActiveRow IsNot Nothing Then
            If Not bwUpdateCountry.IsBusy Then
                Dim dc As CustomerDailyInquerySourceCountry = grdCountry.ActiveRow.Tag
                Dim countryName As String = dc.CountryName

                If CityList.Where(Function(p) p.CountryName = countryName).Any Then
                    MessageBox.Show("必須先清空國家內所有城市地區後" & vbCrLf & "才能刪除此國家項目", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If


                If MessageBox.Show("確定刪除此項目?" & vbCrLf & "(刪除的項目將無法還原)", "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If


                dc.RecordState = BaseBeauty.enuRecordState.Deleted
                    bwUpdateCountry.RunWorkerAsync(dc)
                End If
            End If
    End Sub

    Private Sub bwUpdateCity_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateCity.DoWork
        Dim dc As CustomerDailyInquerySourceCity = e.Argument
        Dim rs = CustInqFactory.Instance.UpdateCity(dc)
        rs.Tag = dc
        e.Result = rs
    End Sub

    Private Sub bwUpdateCity_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateCity.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Dim dc As CustomerDailyInquerySourceCity = rs.Tag
                        If rs.IsSuccess Then

                            Select Case dc.RecordState
                                Case BaseBeauty.enuRecordState.Inserted
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    CityList.Insert(0, dc)
                                    Dim dr As UltraDataRow = dsCity.Rows.Insert(0)
                                    Dim countryName = dc.CountryName
                                    Dim cityName = dc.CityName
                                    dr.SetCellValue("CityName", cityName)
                                    dr.Tag = dc
                                    Dim gr = grdCity.Rows(0)
                                    gr.Tag = dc
                                    gr.Activated = True
                                    gr.Selected = True

                                    Factory.ShowBalloonTip("新增成功")

                                Case BaseBeauty.enuRecordState.Modified
                                    dc.RecordState = BaseBeauty.enuRecordState.None
                                    Factory.ShowBalloonTip("更新成功")
                                Case BaseBeauty.enuRecordState.Deleted
                                    CityList.Remove(dc)

                                    Factory.ShowBalloonTip("刪除成功")
                                    Dim gr = grdCity.Rows.FirstOrDefault(Function(p) p.Tag Is dc)
                                    If gr IsNot Nothing Then
                                        gr.Delete(False)
                                    End If
                            End Select

                        Else
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnRemoveCity_Click(sender As Object, e As EventArgs) Handles btnRemoveCity.Click
        If grdCity.Selected.Rows.Count > 0 Then
            If Not bwDeleteCity.IsBusy Then

                If MessageBox.Show(String.Format("確定刪除選取的[{0}]項目?", grdCity.Selected.Rows.Count) & vbCrLf & "(刪除的項目將無法還原)", "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If
                bwDeleteCity.RunWorkerAsync(grdCity.Selected.Rows)
            End If
        End If
    End Sub

    Private Sub bwDeleteCity_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteCity.DoWork
        Dim args As SelectedRowsCollection = e.Argument
        Dim lst As New List(Of CustomerDailyInquerySourceCity)
        For Each gr As UltraGridRow In args
            Dim dc As CustomerDailyInquerySourceCity = gr.Tag
            dc.RecordState = BaseBeauty.enuRecordState.Deleted
            lst.Add(dc)
        Next
        Dim rs = CustInqFactory.Instance.DeleteCities(lst)
        rs.Tag = args
        rs.Tag1 = lst
        e.Result = rs
    End Sub

    Private Sub bwDeleteCity_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDeleteCity.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Dim coll As SelectedRowsCollection = rs.Tag
                        Dim lst As List(Of CustomerDailyInquerySourceCity) = rs.Tag1
                        If rs.IsSuccess Then
                            For Each item In lst
                                CityList.Remove(item)
                            Next
                            grdCity.DeleteSelectedRows(False)
                            Factory.ShowBalloonTip("刪除成功")
                        Else
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class

