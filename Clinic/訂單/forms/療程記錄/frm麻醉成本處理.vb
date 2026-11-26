Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinTabControl

Public Class frm麻醉成本處理

    Dim AnesthesiaList As List(Of sp_AnesthsiaCostProcessResult)

    Private _UseDefaultSetting As Boolean
    ''' <summary>
    ''' 是否採用後台設定(預設轉介金額設定)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property UseDefaultSetting() As Boolean
        Get
            Return _UseDefaultSetting
        End Get
        Set(ByVal value As Boolean)
            _UseDefaultSetting = value
        End Set
    End Property

    Private _comm_perm As List(Of comm_permission)
    Public Property CommPermissions() As List(Of comm_permission)
        Get
            Return _comm_perm
        End Get
        Set(ByVal value As List(Of comm_permission))
            _comm_perm = value
        End Set
    End Property

    Private _pComm As Commission.Base.PersonalCommission
    Public Property pComm() As Commission.Base.PersonalCommission
        Get
            Return _pComm
        End Get
        Set(ByVal value As Commission.Base.PersonalCommission)
            _pComm = value
        End Set
    End Property

    Private Sub frmCommStat_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitValues()
    End Sub

    Dim pb As New frmLoadingData
    Sub InitValues()
        Dim svrDate = Factory.ServerDateTime

        ucYM.Year = svrDate.Year
        ucYM.Month = svrDate.Month

        InitUserControls()


        'Dim MonthList As New List(Of LookupString)
        'MonthList.Add(New LookupString With {.code = svrDate.ToString("yyyyMM"), .descr = svrDate.ToString("yyyy年MM月")})
        'Dim valueMonth = svrDate.AddMonths(-1)
        'MonthList.Add(New LookupString With {.code = valueMonth.ToString("yyyyMM"), .descr = valueMonth.ToString("yyyy年MM月")})
        'valueMonth = svrDate.AddMonths(-2)
        'MonthList.Add(New LookupString With {.code = valueMonth.ToString("yyyyMM"), .descr = valueMonth.ToString("yyyy年MM月")})
        'cboMonth.DataSource = MonthList
        'cboMonth.DisplayMember = "descr"
        'cboMonth.ValueMember = "code"
        'cboMonth.SelectedIndex = 0

        'cboStatus.SelectedIndex = 0

        'UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False


    End Sub

    Sub InitUserControls()

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()

        End Select
    End Sub

    Private Sub cboEmp_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private _Yr As Integer
    Public Property Yr() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property Mon() As Integer
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer)
            _Mon = value
        End Set
    End Property

    Sub LoadCommission()
        Dim emp_id As String = "" 'cboEmp.Value
        Yr = ucYM.Year
        Mon = ucYM.Month

        Dim dic As New Dictionary(Of String, Object)
        dic.Add("emp_id", emp_id)
        dic.Add("yr", Yr)
        dic.Add("mn", Mon)

        pBar.ShowProgressBar()
        pb.ShowLoadingBar("資料載入中 ...")


    End Sub

    Private Sub bwLoadPComm_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs)
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim emp_id As String = dic("emp_id")
        Dim yr As Integer = dic("yr")
        Dim mn As Integer = dic("mn")
        pComm = Commission.Base.CalcTool.LoadComm(yr, mn)
        pComm.LoadSummReport()
    End Sub

    Private Sub bwLoadPComm_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs)
        BeginInvoke(Sub()
                    End Sub)
    End Sub

    Sub LoadOperateBonus(ByVal bonus As Integer)
        'txtOperateTotal.Text = bonus
    End Sub


    Sub GetSaleBonusOnLoaded(ByVal bonus As Integer)
        'txtSaleTotal.Text = bonus
    End Sub

    Private Sub bwInitLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs)
        e.Result = Emp.GetAllEmployees()
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        CommPermissions = CommFactory.Get獎金檢視權限(emp_id)
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs)
        Dim empList = e.Result
        BeginInvoke(Sub()
                        BackToMain_InitLoad(empList)
                    End Sub)
    End Sub
    Delegate Sub deleInitLoadAsync(ByVal empList As List(Of BeautyDAL.empp010))

    Sub BackToMain_InitLoad(ByVal empList As List(Of BeautyDAL.empp010))
        Dim filterList As List(Of BeautyDAL.empp010)
        Dim posList() As String = {"經理", "系統管理員"}
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        filterList = empList.Where(Function(p) CommPermissions.Where(Function(pp) pp.audit_emp_id = p.emp_id).Any OrElse p.emp_id = emp_id).ToList

        'cboEmp.DataSource = filterList
        'cboEmp.DisplayMember = "AccountFullName"
        'cboEmp.ValueMember = "emp_id"

        'cboEmp.Value = emp_id ' "admin" '"瑛偵" 'CurrentUser.instance.LoginInfo.emp_id
        'cboEmp_SelectionChangeCommitted(Nothing, Nothing)
        pb.Hide()
    End Sub

    Private Sub cboMonth_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'LoadCommission()
    End Sub

    Private Sub UltraTabSharedControlsPage1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs)

    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs)
        Select Case e.Tab.TabPage.Name

            Case Else
                UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End Select

        Select Case e.Tab.TabPage.Name

            Case Else
                'pnlStatus.Visible = True
        End Select

        Select Case e.Tab.TabPage.Name

            Case Else
                pnlYrMn.Visible = True
                'pnlRedoDoctor.Visible = False
        End Select
    End Sub

    Public Property YearProperty As Integer
    Public Property MonthProperty As Integer

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        If Not bwLoad.IsBusy Then
            YearProperty = ucYM.Year
            MonthProperty = ucYM.Month
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadUserControls()

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub frm總表業績檢視_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        bwInitLoad = Nothing
        bwLoadPComm = Nothing
        If pb IsNot Nothing Then
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub bwReferralUpdate_DoWork(sender As Object, e As DoWorkEventArgs)
        Dim arr As Object() = e.Argument
        Dim enableSummReferral As Boolean = arr(0)
        Dim SummTranserUpdate As List(Of sp_getComm_SummSaleResult) = arr(1)

        Dim SaleList As New List(Of comm_transfer_order)
        Dim orders = SummTranserUpdate.Select(Function(p) New With {p.payment_date, p.order_num, p.emp_id}).Distinct()

        For Each item In orders
            Dim payment_date = item.payment_date
            Dim order_num = item.order_num
            Dim emp_id = item.emp_id
            Dim ord = SummTranserUpdate.Where(Function(p) p.payment_date = payment_date _
                                                              AndAlso p.order_num = order_num _
                                                              AndAlso p.emp_id = emp_id).FirstOrDefault

            Dim payment = SummTranserUpdate.Where(Function(p) p.payment_date = payment_date _
                                                              AndAlso p.order_num = order_num _
                                                              AndAlso p.emp_id = emp_id).ToList().Sum(Function(p) p.payment)

            Dim referral_amount = SummTranserUpdate.Where(Function(p) p.payment_date = payment_date _
                                                              AndAlso p.order_num = order_num _
                                                              AndAlso p.emp_id = emp_id).ToList().Sum(Function(p) p.referral_amount_update)
            Dim emp_name = ord.emp_name
            Dim inst As New comm_transfer_order
            inst.yr = pComm.comm_year
            inst.mon = pComm.comm_month
            inst.order_num = order_num
            inst.emp_id = emp_id
            inst.emp_name = emp_name
            inst.payment_date = payment_date
            inst.payment = payment
            inst.amount = referral_amount
            inst.create_date = DateTime.Now
            inst.create_user = CurrentUser.instance.LoginInfo.emp_name
            SaleList.Add(inst)
        Next

        Dim rs = BeautyBase.OrderFactory.UpdateCommTransferOrders(Yr, Mon, SaleList)
        rs.Tag = SaleList
        e.Result = rs
    End Sub

    Private Sub bwReferralUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs)
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result

                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("儲存轉介修正成功"))
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("系統錯誤"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub frm療程記錄統計_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnFind.PerformClick()
        End Select

        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(ucYM)
            End Select
        End If

        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub btnCustSearch_Click(sender As Object, e As EventArgs)
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList As New List(Of String)
        posList.Add("醫生")
        frm.positionList = posList
        'frm.existItems = doctorList.Select(Function(p) p.doctor_id).ToList
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnRows IsNot Nothing Then
                Dim empIns = frm.returnRows(0)
                Dim emp_id = empIns.emp_id
                pb.ShowLoadingBar()
                'txtDoctorName.Text = empIns.emp_name
                'txtDoctorName.Tag = empIns
                btnFind.PerformClick()
            End If
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        AnesthesiaList = OrderFactory.GetAnesthesiaCostProcess(YearProperty, MonthProperty)

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()

        'Dim anesthetistIDs = AnesthesiaList.Select(Function(p) p.anesthetist_id).ToList().Distinct
        'dsAnesthetists.Rows.Clear()
        'dsAnesthetists.Rows.SetCount(anesthetistIDs.Count)
        'For i As Integer = 0 To anesthetistIDs.Count - 1
        '    Dim anesthetistID = anesthetistIDs(i)
        '    Dim anes = AnesthesiaList.FirstOrDefault(Function(p) p.anesthetist_id = anesthetistID)
        '    Dim anesthetistName = anes.anesthetist
        '    Dim gr = grdAnesthetist.Rows(i)
        '    Dim dr As UltraDataRow = gr.ListObject
        '    dr.Tag = anesthetistID
        '    gr.Tag = anesthetistID

        '    Dim cost = AnesthesiaList.Where(Function(p) p.anesthetist_id = anesthetistID).Sum(Function(p) p.anesthesia_cost)

        '    dr.SetCellValue("anesthetist", anesthetistName)
        '    dr.SetCellValue("cost", cost)
        '    gr.Update()
        'Next
        'grdAnesthetist.Update()


        'Dim anesthetistLookup As New List(Of LookupString)
        'For Each anesthetistID In anesthetistIDs
        '    Dim anesthetistName = AnesthesiaList.FirstOrDefault(Function(p) p.anesthetist_id = anesthetistID).anesthetist
        '    anesthetistLookup.Add(New LookupString() With {.descr = anesthetistName, .code = anesthetistID})
        'Next
        'anesthetistLookup.Insert(0, New LookupString() With {.code = "", .descr = "全部"})
        'cboAnesthetist.DataSource = anesthetistLookup
        'cboAnesthetist.DisplayMember = "descr"
        'cboAnesthetist.ValueMember = "code"
        'cboAnesthetist.SelectedIndex = 0

        LoadContentGrid()
    End Sub

    Sub LoadContentGrid()
        'Dim dt = BeautyBase.ReportTables.dt麻醉統計表
        'dt.Rows.Clear()
        'Dim selectedAnesthetist As String = cboAnesthetist.Value

        Dim recordItemIDs As List(Of Integer) '= AnesthesiaList.Where(Function(p) p.record_item_id.HasValue).Select(Function(p) p.record_item_id.Value).Distinct()
        If Not String.IsNullOrEmpty(selectedAnesthetist) Then
            recordItemIDs = AnesthesiaList.Where(Function(p) p.anesthetist_id = selectedAnesthetist AndAlso p.record_item_id.HasValue).Select(Function(p) p.record_item_id.Value).Distinct().ToList()
        Else
            recordItemIDs = AnesthesiaList.Where(Function(p) p.record_item_id.HasValue).Select(Function(p) p.record_item_id.Value).Distinct().ToList()
        End If

        dsAnesthesia.Rows.Clear()
        dsAnesthesia.Rows.SetCount(recordItemIDs.Count)
        For i As Integer = 0 To recordItemIDs.Count - 1

            Dim recordItemID = recordItemIDs(i)
            Dim recordID As Integer
            Dim detailList = AnesthesiaList.Where(Function(p) p.record_item_id = recordItemID).ToList()
            If Not String.IsNullOrEmpty(selectedAnesthetist) Then
                detailList = detailList.Where(Function(p) p.anesthetist_id = selectedAnesthetist).ToList()
            End If

            Dim anesthesiaCost = detailList.Sum(Function(p) p.anesthesia_cost)
            recordID = detailList(0).record_id
            Dim filterType = detailList(0).filter_type
            Dim filterGrp As String = detailList(0).filter_grp

            Dim dc As sp_AnesthsiaCostProcessResult = detailList.FirstOrDefault(Function(p) p.record_item_id = recordItemID)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc

            With dr
                .SetCellValue("execute_time_from", dc.execute_time_from)
                .SetCellValue("execute_time_end", dc.execute_time_end)
                .SetCellValue("execute_totals", dc.execute_totals)

                If dc.execute_date.HasValue Then
                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                .SetCellValue("cust_name", dc.cust_name)
                .SetCellValue("order_num", dc.order_num)
                .SetCellValue("record_item_id", String.Format("{0}-{1}", dc.record_id, dc.record_item_id))

                Dim arr_detail = dc.detail_name.Split(",")
                If arr_detail.Count > 1 Then
                    .SetCellValue("detail_name", String.Format("{0} [{1}]", arr_detail(0), arr_detail.Count))
                Else
                    .SetCellValue("detail_name", arr_detail(0))
                End If
                .SetCellValue("cost", anesthesiaCost)

                If detailList.Count = 1 Then
                    .SetCellValue("anesthetist", detailList(0).anesthetist)
                Else
                    Dim anesthetistNames = detailList.Select(Function(p) p.anesthetist).ToList()
                    .SetCellValue("anesthetist", String.Join(",", anesthetistNames.ToArray()))
                End If


                If arr_detail.Count > 1 Then
                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(arr_detail.Count - 1)
                    For j As Integer = 1 To arr_detail.Count - 1
                        Dim grr = gr.ChildBands("detail").Rows(j - 1)
                        grr.Cells("detail_name").Value = arr_detail(j)
                        grr.Update()
                    Next
                End If

                dr.GetChildRows("anesthesia").Clear()
                dr.GetChildRows("anesthesia").SetCount(detailList.Count)
                For j As Integer = 0 To detailList.Count - 1
                    Dim grr = gr.ChildBands("anesthesia").Rows(j)
                    Dim drr As UltraDataRow = grr.ListObject
                    Dim dc_anesth As sp_AnesthsiaCostProcessResult = detailList(j)
                    grr.Tag = dc_anesth
                    drr.Tag = dc_anesth

                    drr.SetCellValue("anesthetist", dc_anesth.anesthetist)
                    drr.SetCellValue("cost", dc_anesth.anesthesia_cost)

                    'If Not detailList(j).adj_cost.HasValue Then
                    '    detailList(j).adj_cost = detailList(j).anesthesia_cost
                    'End If
                    'grr.Cells("adj_cost").Value = detailList(j).adj_cost
                    drr.SetCellValue("adj_cost", dc_anesth.adj_cost)


                    'If Not detailList(j).is_adjusted.HasValue Then
                    '    detailList(j).is_adjusted = False
                    'End If
                    'grr.Cells("is_adjusted").Value = detailList(j).is_adjusted
                    drr.SetCellValue("is_adjusted", dc_anesth.is_adjusted)

                    grr.Update()
                Next

                Dim is_adj = detailList.Any(Function(f) f.is_adjusted)
                .SetCellValue("is_adjusted", is_adj)


                .SetCellValue("filter_type", String.Format("{0}-{1}", filterGrp, filterType))

                Select Case filterGrp
                    Case 1
                        gr.Cells("filter_type").Appearance.BackColor = Color.FromArgb(255, 255, 255, 192)
                    Case 2
                        gr.Cells("filter_type").Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    Case 3
                        gr.Cells("filter_type").Appearance.BackColor = Color.FromArgb(255, 255, 192, 255)
                End Select
            End With
            gr.Update()

            'dt.Adddt麻醉統計表Row(dc.execute_date _
            '                      , dc.cust_name _
            '                      , dc.order_num _
            '                      , RTrim(dc.detail_name).Replace(",", vbCrLf) _
            '                      , anesthesiaCost)
        Next

        grdResult.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Ascending

        'For Each gr In grdAnesthetist.Rows
        '    Dim anesthetistID = gr.Tag
        '    gr.Appearance.BackColor = Drawing.Color.Transparent
        '    If Not String.IsNullOrEmpty(selectedAnesthetist) Then
        '        If anesthetistID = selectedAnesthetist Then
        '            gr.Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 255, 128)
        '        End If
        '    End If
        'Next
    End Sub

    Private Sub grdResult_AfterExitEditMode(sender As Object, e As EventArgs) Handles grdResult.AfterExitEditMode

    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "adj_cost"
                Dim dc As sp_AnesthsiaCostProcessResult = e.Cell.Row.Tag
                Dim dr As UltraDataRow = e.Cell.Row.ListObject
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.adj_cost = e.Cell.Value
                    If dc.anesthesia_cost <> dc.adj_cost Then
                        dc.is_adjusted = True
                        dc.adj_user = CurrentUser.instance.LoginInfo.emp_name
                        dc.adj_date = DateTime.Now
                    Else
                        dc.is_adjusted = False
                        dc.adj_user = Nothing
                        dc.adj_date = Nothing
                    End If
                Else
                    dc.is_adjusted = False
                    dc.adj_cost = dc.anesthesia_cost
                    dc.adj_user = Nothing
                    dc.adj_date = Nothing

                    dr.SetCellValue("adj_cost", dc.adj_cost)
                End If
                dr.SetCellValue("is_adjusted", dc.is_adjusted)

                If Not bwUpdateAnesthCost.IsBusy Then
                    bwUpdateAnesthCost.RunWorkerAsync(dc)
                End If

                Dim record_item_id = dc.record_item_id.Value
                Dim isAdjusted = AnesthesiaList.Any(Function(f) f.record_item_id = record_item_id And f.is_adjusted)
                e.Cell.Row.ParentRow.Cells("is_adjusted").Value = isAdjusted
        End Select

    End Sub

    Private Sub grdResult_KeyDown(sender As Object, e As KeyEventArgs) Handles grdResult.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter, Keys.Tab
                If grdResult.ActiveCell IsNot Nothing Then
                    If grdResult.ActiveCell.Column.Key = "adj_cost" Then
                        grdResult.PerformAction(UltraGridAction.ExitEditMode)
                    End If
                End If
        End Select
    End Sub

    Private Sub bwUpdateAnesthCost_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateAnesthCost.DoWork
        Dim dc As sp_AnesthsiaCostProcessResult = e.Argument

        Dim rs = OrderFactory.UpdateAnesthesiaCostProcess(dc)
        e.Result = rs
    End Sub

    Private Sub bwUpdateAnesthCost_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateAnesthCost.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If Not rs.IsSuccess Then
                            Factory.ShowBalloonTip(rs.message)
                        End If
                    End Sub)
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        e.Row.Expanded = Not e.Row.Expanded
    End Sub
End Class