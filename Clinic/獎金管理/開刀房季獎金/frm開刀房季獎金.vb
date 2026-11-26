Imports System.ComponentModel

Public Class frm開刀房季獎金
    Private Sub frm一致性檢查例外清單_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    ucYS.OpenFullPermission = Not ucYS.OpenFullPermission
                    If ucYS.OpenFullPermission Then
                        ucYS.SetPermissionType(ucYearMonth.enuPermissionType.Full)
                    Else
                        ucYS.SetPermissionType(ucYearMonth.enuPermissionType.Limited)
                    End If
            End Select
        End If

        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "列印"
                PrintReport()
            Case "儲存變更"
                grdResult.PerformAction(UltraGridAction.ExitEditMode)

                If Not bwInitialLoad.IsBusy Then
                    pb.ShowLoadingBar("儲存變更中....")
                    bwInitialLoad.RunWorkerAsync()
                End If
        End Select
    End Sub

    Sub PrintReport()
        Dim dt As New DataTable()
        dt.Columns.Add("NurseName", GetType(String))
        dt.Columns.Add("Bonus", GetType(Integer))
        dt.Columns.Add("ServiceHour", GetType(Double))
        dt.Columns.Add("WeighRate", GetType(Double))


        For Each gr In grdResult.Rows
            Dim dr = dt.NewRow()
            dt.Rows.Add(dr)

            dr("NurseName") = gr.GetCellValue("NurseName")
            dr("Bonus") = gr.GetCellValue("Bonus")
            dr("ServiceHour") = gr.GetCellValue("ServiceHour")
            dr("WeighRate") = gr.GetCellValue("WeighRate")
        Next

        ReportTables.dt開刀房季獎金 = dt

        Dim frm As New frm開刀房季獎金列印(frm開刀房季獎金列印.enuReportType.開刀房季獎金)
        frm.ReportHeader = String.Format("開刀房季獎金列印-{0} 年 {1} 季", SearchYear, SearchSeason)
        frm.Show()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Dim healMasters As New List(Of heal_master)
    Dim healItems As New List(Of heal_item)
    Dim healParts As New List(Of heal_part)
    Dim healDetails As New List(Of heal_detail)

    Private Sub frm開刀房季獎金_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()

        If Not bwInitialLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitialLoad.RunWorkerAsync()
        End If
    End Sub

    Public Sub CollectCompanySummarySurgery()
        If Not bwCollectCompanySummary.IsBusy Then
            Dim svrDate = Factory.ServerDateTime
            SearchYear = svrDate.Year
            BonusMonth1 = svrDate.Month

            bwCollectCompanySummary.RunWorkerAsync()
        End If
    End Sub

    Sub InitialLoad()
        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
        Dim seasonIndex As Integer
        'If DateTime.Now.Month Mod 3 = 0 Then
        '    seasonIndex = (DateTime.Now.Month / 3) - 1
        'Else
        '    seasonIndex = Math.Floor(DateTime.Now.Month / 3)
        'End If
        'cbxSeason.SelectedIndex = seasonIndex

        UpdateProperties()
    End Sub

    Dim Bonus1List As New List(Of sp_Stat_BonusSharedPaymentResult)
    Dim Bonus2List As New List(Of sp_Stat_BonusSharedPaymentResult)
    Dim Bonus3List As New List(Of sp_Stat_BonusSharedPaymentResult)

    Dim anesthesia1List As New List(Of sp_Stat_AnesthsiaResult)
    Dim anesthesia2List As New List(Of sp_Stat_AnesthsiaResult)
    Dim anesthesia3List As List(Of sp_Stat_AnesthsiaResult)



    Public Property NurseHours1() As List(Of sp_Stat_NurseHourResult)
    Public Property NurseServices1() As List(Of sp_Stat_NurseServiceResult)
    Public Property NurseHours2() As List(Of sp_Stat_NurseHourResult)
    Public Property NurseServices2() As List(Of sp_Stat_NurseServiceResult)
    Public Property NurseHours3() As List(Of sp_Stat_NurseHourResult)
    Public Property NurseServices3() As List(Of sp_Stat_NurseServiceResult)

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        Bonus1List = OrderFactory.GetStat_BonusSharedPayment(SearchYear, BonusMonth1)
        Bonus2List = OrderFactory.GetStat_BonusSharedPayment(SearchYear, BonusMonth2)
        Bonus3List = OrderFactory.GetStat_BonusSharedPayment(SearchYear, BonusMonth3)

        anesthesia1List = OrderFactory.GetState_AnesthesiaCost(SearchYear, BonusMonth1)
        anesthesia2List = OrderFactory.GetState_AnesthesiaCost(SearchYear, BonusMonth2)
        anesthesia3List = OrderFactory.GetState_AnesthesiaCost(SearchYear, BonusMonth3)


        NurseHours1 = OrderFactory.GetStat_NurseHour(SearchYear, BonusMonth1)
        NurseHours2 = OrderFactory.GetStat_NurseHour(SearchYear, BonusMonth2)
        NurseHours3 = OrderFactory.GetStat_NurseHour(SearchYear, BonusMonth3)

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        LoadItems()
                        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True

                    End Sub)
    End Sub

    Dim totalWeighRate1 As Double = 0
    Dim totalWeighRate2 As Double = 0
    Dim totalWeighRate3 As Double = 0
    Dim totalServiceHours1 As Double = 0
    Dim totalServiceHours2 As Double = 0
    Dim totalServiceHours3 As Double = 0


    Sub LoadItems()
        BonusInfoUpdate()

        Dim nurses = NurseHours1.Select(Function(p) p.nurse_id).Distinct().ToList()
        nurses.AddRange(NurseHours2.Where(Function(p) Not nurses.Contains(p.nurse_id)).Select(Function(p) p.nurse_id).Distinct())
        nurses.AddRange(NurseHours3.Where(Function(p) Not nurses.Contains(p.nurse_id)).Select(Function(p) p.nurse_id).Distinct())
        nurses = nurses.Distinct().ToList()

        dsNurse.Rows.Clear()
        dsNurse.Rows.SetCount(nurses.Count)
        Dim clinicWeighRate As Double = 0

        Dim clinicTotalServiceHours1 = NurseHours1.Sum(Function(p) p.service_hours)
        Dim clinicTotalServiceHours2 = NurseHours2.Sum(Function(p) p.service_hours)
        Dim clinicTotalServiceHours3 = NurseHours3.Sum(Function(p) p.service_hours)

        totalWeighRate1 = 0
        totalWeighRate2 = 0
        totalWeighRate3 = 0

        Dim totalWeighHour1 As Double = 0
        Dim totalWeighHour2 As Double = 0
        Dim totalWeighHour3 As Double = 0

        For i As Integer = 0 To nurses.Count - 1
            Dim nurseID As String = nurses(i)
            Dim nurseName As String = ""
            Dim lst1 = NurseHours1.Where(Function(p) p.nurse_id = nurseID).ToList()
            Dim lst2 = NurseHours2.Where(Function(p) p.nurse_id = nurseID).ToList()
            Dim lst3 = NurseHours3.Where(Function(p) p.nurse_id = nurseID).ToList()
            If lst1.Any Then
                nurseName = lst1.FirstOrDefault.nurse_name
            ElseIf lst2.Any Then
                nurseName = lst2.FirstOrDefault.nurse_name
            ElseIf lst3.Any Then
                nurseName = lst3.FirstOrDefault.nurse_name
            End If

            Dim hours1 = NurseHours1.Where(Function(p) p.nurse_id = nurseID).OrderBy(Function(p) p.execute_date).ToList
            Dim nurseTotalServiceHours1 = hours1.Sum(Function(p) p.service_hours)


            Dim hours2 = NurseHours2.Where(Function(p) p.nurse_id = nurseID).OrderBy(Function(p) p.execute_date).ToList
            Dim nurseTotalServiceHours2 = hours2.Sum(Function(p) p.service_hours)


            Dim hours3 = NurseHours3.Where(Function(p) p.nurse_id = nurseID).OrderBy(Function(p) p.execute_date).ToList
            Dim nurseTotalServiceHours3 = hours3.Sum(Function(p) p.service_hours)


            Dim nurseTotalHours = nurseTotalServiceHours1 + nurseTotalServiceHours2 + nurseTotalServiceHours3

            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            dr.SetCellValue("NurseName", nurseName)
            dr.SetCellValue("ServiceHour", nurseTotalHours)
            dr.GetChildRows("MonthInfo").Clear()
            dr.GetChildRows("MonthInfo").SetCount(3)

            Dim totalBonus As Integer = 0
            Dim weighRate As Double = 0
            Dim totalNurseWeighRate As Double = 0
            For j As Integer = 0 To 2
                Dim grr = gr.ChildBands("MonthInfo").Rows(j)
                Dim drr As UltraDataRow = grr.ListObject

                Dim bonus As Integer = 0
                Dim totalBoardMonths As Integer = 0

                Dim bonusDate As Date
                Dim serviceHours As Double = 0
                Dim clinicTotalServiceHours As Double = 0
                Select Case j
                    Case 0
                        serviceHours = nurseTotalServiceHours1
                        clinicTotalServiceHours = clinicTotalServiceHours1

                        drr.SetCellValue("Month", String.Format("{0}月", BonusMonth1))

                        bonusDate = New Date(SearchYear, BonusMonth1, 1).AddMonths(1).AddDays(-1)
                    Case 1
                        serviceHours = nurseTotalServiceHours2
                        clinicTotalServiceHours = clinicTotalServiceHours2

                        drr.SetCellValue("Month", String.Format("{0}月", BonusMonth2))

                        bonusDate = New Date(SearchYear, BonusMonth2, 1).AddMonths(1).AddDays(-1)
                    Case 2
                        serviceHours = nurseTotalServiceHours3
                        clinicTotalServiceHours = clinicTotalServiceHours3

                        drr.SetCellValue("Month", String.Format("{0}月", BonusMonth3))

                        bonusDate = New Date(SearchYear, BonusMonth3, 1).AddMonths(1).AddDays(-1)
                End Select
                drr.SetCellValue("Servicehour", serviceHours)

                Dim nurseBoard = NurseBoardList.FirstOrDefault(Function(p) p.EmpID = nurseID)
                If nurseBoard IsNot Nothing Then
                    totalBoardMonths = GetBoardTotalMonths(bonusDate, nurseBoard.BoardYear, nurseBoard.BoardMonth)
                End If
                drr.SetCellValue("TotalBoardMonths", totalBoardMonths)

                Dim nurseWeighRate As Double = 0
                Dim bWeighRate = BoardWeighList.Where(Function(p) p.WeighOperator = "未達" AndAlso totalBoardMonths < p.BoardYear).OrderBy(Function(p) p.BoardYear).FirstOrDefault
                If bWeighRate IsNot Nothing Then
                    nurseWeighRate = bWeighRate.WeighRate
                Else
                    bWeighRate = BoardWeighList.Where(Function(p) p.WeighOperator = "超過" AndAlso totalBoardMonths >= p.BoardYear).OrderBy(Function(p) p.BoardYear).FirstOrDefault
                    If bWeighRate IsNot Nothing Then
                        nurseWeighRate = bWeighRate.WeighRate
                    End If
                End If
                drr.SetCellValue("BoardWeigh", nurseWeighRate)
                totalNurseWeighRate = totalNurseWeighRate + nurseWeighRate


                Select Case j
                    Case 0
                        totalWeighRate1 = totalWeighRate1 + nurseWeighRate
                        totalWeighHour1 = totalWeighHour1 + nurseTotalServiceHours1 * nurseWeighRate
                    Case 1
                        totalWeighRate2 = totalWeighRate2 + nurseWeighRate
                        totalWeighHour2 = totalWeighHour2 + nurseTotalServiceHours2 * nurseWeighRate
                    Case 2
                        totalWeighRate3 = totalWeighRate3 + nurseWeighRate
                        totalWeighHour3 = totalWeighHour3 + nurseTotalServiceHours3 * nurseWeighRate
                End Select
            Next


            dr.SetCellValue("Bonus", totalBonus)

            Dim avgWeighRate = Math.Round(totalNurseWeighRate / 3, 1)
            dr.SetCellValue("WeighRate", avgWeighRate)

            gr.Update()
        Next
        grdResult.Update()

        For i As Integer = 0 To dsNurse.Rows.Count - 1
            Dim dr As UltraDataRow = dsNurse.Rows(i)
            Dim nurseBonus1 As Integer = 0
            Dim nurseBonus2 As Integer = 0
            Dim nurseBonus3 As Integer = 0
            For j As Integer = 0 To 2
                Dim drr As UltraDataRow = dr.GetChildRows("MonthInfo")(j)
                Dim nurseServiceHour As Double = drr.GetCellValue("ServiceHour")
                Dim nurseWeighRate As Double = drr.GetCellValue("BoardWeigh")
                Dim nurseWeighHour = nurseServiceHour * nurseWeighRate
                Dim comment As String = ""
                nurseWeighRate = drr.GetCellValue("BoardWeigh")
                Select Case j
                    Case 0

                        If totalWeighHour1 > 0 Then
                            nurseBonus1 = Bonus1 * (nurseWeighHour / totalWeighHour1)
                        End If
                        drr.SetCellValue("Bonus", nurseBonus1)
                        comment = String.Format("{4} = {0} x ({3} x {1}) / {2}",
                                                                  Bonus1.ToString("#,##0"),
                                                                  nurseWeighRate.ToString("#,##0.0#"),
                                                                  totalWeighHour1.ToString("#,##0.0#"),
                                                                  nurseServiceHour.ToString("#,##0.0#"),
                                                                  nurseBonus1.ToString("#,##0"))


                    Case 1
                        If totalWeighHour2 > 0 Then
                            nurseBonus2 = Bonus2 * (nurseWeighHour / totalWeighHour2)
                        End If
                        drr.SetCellValue("Bonus", nurseBonus2)
                        comment = String.Format("{4} = {0} x ({3} x {1}) / {2}",
                                                                  Bonus2.ToString("#,##0"),
                                                                  nurseWeighRate.ToString("#,##0.0#"),
                                                                  totalWeighHour2.ToString("#,##0.0#"), nurseServiceHour,
                                                                  nurseBonus2.ToString("#,##0"))

                    Case 2
                        If totalWeighHour3 > 0 Then
                            nurseBonus3 = Bonus3 * (nurseWeighHour / totalWeighHour3)
                        End If
                        drr.SetCellValue("Bonus", nurseBonus3)

                        comment = String.Format("{4} = {0} x ({3} x {1}) / {2}",
                                                                  Bonus3.ToString("#,##0"),
                                                                  nurseWeighRate.ToString("#,##0.0#"),
                                                                  totalWeighHour3.ToString("#,##0.0#"),
                                                                  nurseServiceHour.ToString("#,##0.0#"),
                                                                  nurseBonus3.ToString("#,##0"))

                End Select
                drr.SetCellValue("Comment", comment)
            Next
            Dim nurseTotalBonus As Integer = nurseBonus1 + nurseBonus2 + nurseBonus3
            dr.SetCellValue("Bonus", nurseTotalBonus)
        Next

        grdResult.Update()

        lblWeighRate1.Text = String.Format("{0}月權重總合:", BonusMonth1)
        lblWeighRate2.Text = String.Format("{0}月權重總合:", BonusMonth2)
        lblWeighRate3.Text = String.Format("{0}月權重總合:", BonusMonth3)


        txtWeighRate1.Text = totalWeighHour1
        txtWeighRate2.Text = totalWeighHour2
        txtWeighRate3.Text = totalWeighHour3

        BonusInfoUpdate()

    End Sub

    Function GetBoardTotalMonths(svrDate As DateTime, boardYear As Integer, boardMonth As Integer) As Integer
        Dim totalMonths As Integer = 0

        If boardYear = svrDate.Year Then
            totalMonths = svrDate.Month - boardMonth
        Else
            totalMonths = svrDate.Month - 1
            totalMonths = totalMonths + (svrDate.Year - boardYear - 1) * 12 + (12 - boardMonth + 1)

        End If
        Return totalMonths
    End Function

    Dim BonusRate As Double = 0.004
    Dim PerfAmt1 As Integer = 0, PerfAmt2 As Integer = 0, PerfAmt3 As Integer = 0
    Dim Bonus1 As Integer = 0, Bonus2 As Integer = 0, Bonus3 As Integer = 0

    Sub BonusInfoUpdate()
        Dim sharedPayment1 = Bonus1List.Sum(Function(p) p.shared_payment).Value
        Dim sharedPayment2 = Bonus2List.Sum(Function(p) p.shared_payment).Value
        Dim sharedPayment3 = Bonus3List.Sum(Function(p) p.shared_payment).Value

        Dim aneCost1 = anesthesia1List.Sum(Function(p) p.anesthesia_cost).Value
        Dim aneCost2 = anesthesia2List.Sum(Function(p) p.anesthesia_cost).Value
        Dim aneCost3 = anesthesia3List.Sum(Function(p) p.anesthesia_cost).Value

        Dim PerfAmt1 = sharedPayment1 - aneCost1
        Dim PerfAmt2 = sharedPayment2 - aneCost2
        Dim PerfAmt3 = sharedPayment3 - aneCost3

        Bonus1 = Math.Round(PerfAmt1 * BonusRate, 0)
        Bonus2 = Math.Round(PerfAmt2 * BonusRate, 0)
        Bonus3 = Math.Round(PerfAmt3 * BonusRate, 0)
        Dim totalBonus = bonus1 + bonus2 + Bonus3

        txtBonus1.Value = Bonus1.ToString("#,##0")
        Dim ti As New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo()
        ti.ToolTipTitle = "計算方法1"
        ti.ToolTipText = String.Format("淨業績:{0}(收款分配:{2} - 麻醉成本:{3}) X 獎金比率:{1}", PerfAmt1.ToString("#,##0"), BonusRate, sharedPayment1.ToString("#,##0"), aneCost1.ToString("#,##0"))
        UltraToolTipManager1.SetUltraToolTip(txtBonus1, ti)

        txtBonus2.Value = Bonus2.ToString("#,##0")
        ti = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo()
        ti.ToolTipTitle = "計算方法2"
        ti.ToolTipText = String.Format("淨業績:{0}(收款分配:{2} - 麻醉成本:{3}) X 獎金比率:{1}", PerfAmt2.ToString("#,##0"), BonusRate, sharedPayment2.ToString("#,##0"), aneCost2.ToString("#,##0"))
        UltraToolTipManager1.SetUltraToolTip(txtBonus2, ti)

        txtBonus3.Value = Bonus3.ToString("#,##0")
        ti = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo()
        ti.ToolTipTitle = "計算方法3"
        ti.ToolTipText = String.Format("淨業績:{0}(收款分配:{2} - 麻醉成本:{3}) X 獎金比率:{1}", PerfAmt3.ToString("#,##0"), BonusRate, sharedPayment3.ToString("#,##0"), aneCost3.ToString("#,##0"))
        UltraToolTipManager1.SetUltraToolTip(txtBonus3, ti)

        'txtTotalBonus.Text = totalBonus
        ti = New Infragistics.Win.UltraWinToolTip.UltraToolTipInfo()
        ti.ToolTipTitle = "計算方法"
        ti.ToolTipText = String.Format("{0}月獎金 + {1}月獎金 + {2}月獎金", BonusMonth1, BonusMonth2, BonusMonth3)
        'UltraToolTipManager1.SetUltraToolTip(txtTotalBonus, ti)
    End Sub

    Dim IsDataDirty As Boolean = False
    Sub ChangeSaveChangeStatus(IsEnabled As Boolean)
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = IsEnabled

        IsDataDirty = IsEnabled
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs)
        If grdResult.Selected.Rows.Count > 0 Then
            grdResult.Selected.Rows(0).Delete(False)
        End If
    End Sub

    Private Sub grdResult_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdResult.AfterRowsDeleted
        ChangeSaveChangeStatus(True)
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            If MessageBox.Show("確定移除選定的項目?", "移除警告", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Dim dc As record_exception_item = e.Rows(0).Tag
                dc.RecordState = BaseBeauty.enuRecordState.Deleted
            Else
                e.Cancel = True
            End If
        End If
    End Sub

    Dim NurseBoardList As New List(Of comm_NurseBoard)
    Dim BoardWeighList As New List(Of comm_NurseBoardWeigh)

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitialLoad.DoWork
        NurseBoardList = CommFactory.GetNurseBoardList()
        BoardWeighList = CommFactory.GetNurseBoardWeighList()
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitialLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                    End Sub)
    End Sub

    Public Property SearchYear As Integer
    Public Property SearchSeason As Integer
    Public Property BonusMonth1 As Integer
    Public Property BonusMonth2 As Integer

    Public Property BonusMonth3 As Integer

    Public Property ReportYear As Integer
    Public Property ReportMonth As Integer

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        UpdateProperties()

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("資料載入中...")
            bwLoad.RunWorkerAsync()

        End If

        If Not bwCollectCompanySummary.IsBusy Then
            bwCollectCompanySummary.RunWorkerAsync()
        End If
    End Sub

    Sub UpdateProperties()
        SearchYear = ucYS.Year
        SearchSeason = ucYS.Season
        Select Case SearchSeason
            Case 1
                BonusMonth1 = 1
                BonusMonth2 = 2
                BonusMonth3 = 3
            Case 2
                BonusMonth1 = 4
                BonusMonth2 = 5
                BonusMonth3 = 6
            Case 3
                BonusMonth1 = 7
                BonusMonth2 = 8
                BonusMonth3 = 9
            Case 4
                BonusMonth1 = 10
                BonusMonth2 = 11
                BonusMonth3 = 12
        End Select

        lblBonus1.Text = String.Format("{0} 月獎金", BonusMonth1)
        lblBonus2.Text = String.Format("{0} 月獎金", BonusMonth2)
        lblBonus3.Text = String.Format("{0} 月獎金", BonusMonth3)

        lblWeighRate1.Text = String.Format("{0} 月權重總合", BonusMonth1)
        lblWeighRate2.Text = String.Format("{0} 月權重總合", BonusMonth2)
        lblWeighRate3.Text = String.Format("{0} 月權重總合", BonusMonth3)


    End Sub

    Private Sub cbxSeason_SelectionChangeCommitted(sender As Object, e As EventArgs)
        UpdateProperties()
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub bwCollectCompanySummary_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwCollectCompanySummary.DoWork
        CollectCompanySummary()
    End Sub

    Sub CollectCompanySummary()
        Dim lastDay As Integer = 20
        'Dim svrDate = Factory.ServerDateTime
        Dim intSeason = ucYS.Season
        ReportYear = ucYS.Year
        Select Case intSeason
            Case 1
                ReportMonth = 1
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 2
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 3
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
            Case 2
                ReportMonth = 4
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 5
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 6
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
            Case 3
                ReportMonth = 7
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 8
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 9
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
            Case 4
                ReportMonth = 10
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 11
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
                ReportMonth = 12
                OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
        End Select
        'ReportMonth = svrDate.Month
        '更新開刀房獎金

        'If svrDate.Day < 20 OrElse
        '    main.IsPowerUp Then
        '    svrDate = svrDate.AddMonths(-1)
        '    ReportYear = svrDate.Year
        '    ReportMonth = svrDate.Month
        '    OrderFactory.UpdateeCommpanySummarySurgery(ReportYear, ReportMonth)
        'End If
    End Sub


    Sub UpdateCommpanySummary(reportYear As Integer, reportMonth As Integer)
        Bonus1List = OrderFactory.GetStat_BonusSharedPayment(reportYear, reportMonth)
        anesthesia1List = OrderFactory.GetState_AnesthesiaCost(reportYear, reportMonth)
        NurseHours1 = OrderFactory.GetStat_NurseHour(reportYear, reportMonth)

        Dim nurses = NurseHours1.Select(Function(p) p.nurse_id).Distinct().ToList()
        Dim clinicWeighRate As Double = 0
        Dim clinicTotalServiceHours1 = NurseHours1.Sum(Function(p) p.service_hours)

        totalWeighRate1 = 0
        Dim totalWeighHour1 As Double = 0

        Dim summaryList As New List(Of CompanySummarySurgery)

        For i As Integer = 0 To nurses.Count - 1
            Dim nurseID As String = nurses(i)
            Dim nurseName As String = ""
            Dim lst1 = NurseHours1.Where(Function(p) p.nurse_id = nurseID).ToList()
            nurseName = lst1.FirstOrDefault.nurse_name

            Dim summ As New CompanySummarySurgery
            summaryList.Add(summ)
            summ.Pkey = Guid.NewGuid
            summ.ReportYear = SearchYear
            summ.ReportMonth = BonusMonth1
            summ.EmpID = nurseID
            summ.EmpName = nurseName
            summ.CreateDate = Date.Now()
            summ.CreateUser = CurrentUser.instance.LoginInfo.emp_name

            Dim hours1 = NurseHours1.Where(Function(p) p.nurse_id = nurseID).OrderBy(Function(p) p.execute_date).ToList
            Dim nurseTotalServiceHours1 = hours1.Sum(Function(p) p.service_hours)

            summ.ServiceHours = nurseTotalServiceHours1

            Dim totalBonus As Integer = 0
            Dim weighRate As Double = 0
            Dim totalNurseWeighRate As Double = 0




            Dim bonus As Integer = 0
            Dim totalBoardMonths As Integer = 0
            Dim bonusDate As Date = New Date(SearchYear, BonusMonth1, 1).AddMonths(1).AddDays(-1)
            Dim serviceHours As Double = nurseTotalServiceHours1
            Dim clinicTotalServiceHours As Double = clinicTotalServiceHours1

            Dim nurseBoard = NurseBoardList.FirstOrDefault(Function(p) p.EmpID = nurseID)
            If nurseBoard IsNot Nothing Then
                totalBoardMonths = GetBoardTotalMonths(bonusDate, nurseBoard.BoardYear, nurseBoard.BoardMonth)
            End If

            summ.BoardMonths = totalBoardMonths

            Dim nurseWeighRate As Double = 0
            Dim bWeighRate = BoardWeighList.Where(Function(p) p.WeighOperator = "未達" AndAlso totalBoardMonths < p.BoardYear).OrderBy(Function(p) p.BoardYear).FirstOrDefault
            If bWeighRate IsNot Nothing Then
                nurseWeighRate = bWeighRate.WeighRate
            Else
                bWeighRate = BoardWeighList.Where(Function(p) p.WeighOperator = "超過" AndAlso totalBoardMonths >= p.BoardYear).OrderBy(Function(p) p.BoardYear).FirstOrDefault
                If bWeighRate IsNot Nothing Then
                    nurseWeighRate = bWeighRate.WeighRate
                End If
            End If
            summ.WeighRate = nurseWeighRate
            totalNurseWeighRate = totalNurseWeighRate + nurseWeighRate

            totalWeighRate1 = totalWeighRate1 + nurseWeighRate
            totalWeighHour1 = totalWeighHour1 + nurseTotalServiceHours1 * nurseWeighRate


            Dim nurseServiceHour As Double = summ.ServiceHours
            Dim nurseWeighHour = nurseServiceHour * nurseWeighRate


            Dim nurseBonus1 As Integer = 0
            If totalWeighHour1 > 0 Then
                nurseBonus1 = Bonus1 * (nurseWeighHour / totalWeighHour1)
            End If
            summ.Bonus = nurseBonus1

            Dim comment As String = ""
            comment = String.Format("{4} = {0} x ({3} x {1}) / {2}",
                                                              Bonus1.ToString("#,##0"),
                                                              nurseWeighRate.ToString("#,##0.0#"),
                                                              totalWeighHour1.ToString("#,##0.0#"),
                                                              nurseServiceHour.ToString("#,##0.0#"),
                                                              nurseBonus1.ToString("#,##0"))

            summ.Memo = comment
        Next
    End Sub


    Private Sub bwCollectCompanySummary_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwCollectCompanySummary.RunWorkerCompleted

    End Sub
End Class