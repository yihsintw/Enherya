Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinTabs
Imports Infragistics.Win.UltraWinTabControl

Public Class frmCommViewer
    Private _init_emp_id As String = ""
    Public Property init_emp_id() As String
        Get
            Return _init_emp_id
        End Get
        Set(ByVal value As String)
            _init_emp_id = value
        End Set
    End Property
    Private _init_YrMon As String = ""
    Public Property init_YrMon() As String
        Get
            Return _init_YrMon
        End Get
        Set(ByVal value As String)
            _init_YrMon = value
        End Set
    End Property

    Private _init_tabindex As Integer?
    Public Property init_tab() As Integer?
        Get
            Return _init_tabindex
        End Get
        Set(ByVal value As Integer?)
            _init_tabindex = value
        End Set
    End Property

    Private _init_run As Boolean = False
    Public Property init_run() As Boolean
        Get
            Return _init_run
        End Get
        Set(ByVal value As Boolean)
            _init_run = value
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
        '績效權重-開發階段, 系統管理員可看
        'If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
        '    bonusTabs.Tabs("saleWeights").Visible = True
        '    btnRatioWeightsSetting.Visible = True
        'Else
        '    bonusTabs.Tabs("saleWeights").Visible = False
        '    btnRatioWeightsSetting.Visible = False
        'End If
        'bonusTabs.Tabs(3).Visible = False
        '關閉操作Tab
        bonusTabs.Tabs("operate").Visible = False

        If Emp.Permission("CommPrint", Emp.enuPermissionType.enable_access, False) Then
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
        Else
            UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End If
        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False

        Dim monthList As New List(Of LookupString)
        Dim svrDate = Factory.ServerDateTime
        monthList.Add(New LookupString() With {.code = svrDate.ToString("yyyyMM"), .descr = svrDate.ToString("yyyy年MM月")})
        Dim preMonth = svrDate.AddMonths(-1)
        monthList.Add(New LookupString() With {.code = preMonth.ToString("yyyyMM"), .descr = preMonth.ToString("yyyy年MM月")})
        preMonth = svrDate.AddMonths(-2)
        monthList.Add(New LookupString() With {.code = preMonth.ToString("yyyyMM"), .descr = preMonth.ToString("yyyy年MM月")})

        pb.ShowLoadingBar("初始化中 ...")
        bwInitLoad.RunWorkerAsync()

        Dim calcSettings As CalcSettings
        calcSettings = UltraCalcManager1.GetCalcSettings(txtCashTotal)
        calcSettings.Alias = "CashTotal"
        calcSettings.PropertyName = "Text"
        'calcSettings.Formula = "sum( [//grdItems/Band 0/TotalPrice] ) + sum( [//grdProdList/ord020_items/balance] )"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtOperateTotal)
        calcSettings.Alias = "OperateTotal"
        calcSettings.PropertyName = "Text"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtSaleTotal)
        calcSettings.Alias = "SaleTotal"
        calcSettings.PropertyName = "Text"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtTransferTotal)
        calcSettings.Alias = "TransferTotal"
        calcSettings.PropertyName = "Text"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtCriticalItem1)
        calcSettings.Alias = "CriticalItem1"
        calcSettings.PropertyName = "Text"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtCriticalItem2)
        calcSettings.Alias = "CriticalItem2"
        calcSettings.PropertyName = "Text"

        calcSettings = UltraCalcManager1.GetCalcSettings(txtBonusTotal)
        calcSettings.Alias = "BonusTotal"
        calcSettings.PropertyName = "Text"
        calcSettings.Formula = " [//CashTotal] + [//OperateTotal] + [//SaleTotal] + [//TransferTotal]  + [//CriticalItem1]  + [//CriticalItem2] "
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "列印"
                Dim frmPrint As frm個績列印 = Nothing
                Select Case bonusTabs.ActiveTab.Key
                    Case "cash"
                        frmPrint = New frm個績列印(frm個績列印.enuReportType.收現)
                    Case "transfer"
                        frmPrint = New frm個績列印(frm個績列印.enuReportType.轉介)
                    Case "sale"
                        frmPrint = New frm個績列印(frm個績列印.enuReportType.績效)
                        frmPrint.TrialCal = TrialCal
                    Case "saleWeights"
                        frmPrint = New frm個績列印(frm個績列印.enuReportType.績效)
                        frmPrint.TrialCal = TrialCal
                    Case "operate"
                        frmPrint = New frm個績列印(frm個績列印.enuReportType.操作)
                    Case "CriticalItem1"
                        frmPrint = New frm個績列印(frm個績列印.enuReportType.重要銷售項目_1)
                    Case "CriticalItem2"
                        frmPrint = New frm個績列印(frm個績列印.enuReportType.重要銷售項目_2)
                End Select
                If cboEmp.SelectedItem IsNot Nothing Then
                    If cboEmp.SelectedItem.ListObject.GetType() Is GetType(empp010) Then
                        frmPrint.emp_name = CType(cboEmp.SelectedItem.ListObject, empp010).emp_name
                    End If
                End If

                If frmPrint IsNot Nothing Then
                    frmPrint.ShowDialog(Me)
                End If
            Case "儲存手術調整變更"
                If Not Emp.Permission("OpAdjust", Emp.enuPermissionType.enable_access, False) Then
                    MessageBox.Show(LangTo("你沒有變更[手術調整]欄位的權限"), LangTo("系統警告"), MessageBoxButtons.OK)
                    Exit Sub
                End If
                If saleTab.Controls.Count > 0 Then
                    Dim uc As ucSale_v2 = saleTab.Controls(0)
                    uc.grdConsultant.PerformAction(UltraGridAction.ExitEditMode)
                    Dim OperationAdjustAmounts = uc.OpAdjListt
                    If Not bwUpdateOperationAdjustAmount.IsBusy Then
                        pb.ShowLoadingBar("儲存手術調整變更 ...")
                        bwUpdateOperationAdjustAmount.RunWorkerAsync(OperationAdjustAmounts)
                    End If
                End If
        End Select
    End Sub

    Private Sub cboEmp_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboEmp.SelectionChangeCommitted

    End Sub

    Public TrialCal As Boolean = False
    Sub LoadCommission()
        Dim emp_id As String = cboEmp.Value
        TrialCal = chkTrial.Checked

        Dim yr As Integer = ucYM.Year
        Dim mn As Integer = ucYM.Month
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("emp_id", emp_id)
        dic.Add("yr", yr)
        dic.Add("mn", mn)

        pBar.ShowProgressBar()
        pb.ShowLoadingBar("資料載入中 ...")
        If Not bwLoadPComm.IsBusy Then
            bwLoadPComm.RunWorkerAsync(dic)
        End If


    End Sub

    Private Sub bwLoadPComm_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPComm.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim emp_id As String = dic("emp_id")
        Dim yr As Integer = dic("yr")
        Dim mn As Integer = dic("mn")
        pComm = Commission.Base.CalcTool.LoadEmpComm(emp_id, yr, mn, TrialCal)
        pComm.LoadCmmission()
    End Sub

    Private Sub bwLoadPComm_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPComm.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadBonus()
                        pBar.HideProgressBar()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadOperateBonus(ByVal bonus As Integer)
        txtOperateTotal.Text = bonus
    End Sub

    Sub LoadBonus()
        Dim emp_id As String = pComm.EmpInfo.emp_id
        Dim emp_name As String = pComm.EmpInfo.emp_name
        Dim PositionList As List(Of sec_Position) = Emp.GetPositionsByEmpID(emp_id)

        cashTab.Controls.Clear()
        transferTab.Controls.Clear()
        saleTab.Controls.Clear()
        saleWeightsTab.Controls.Clear()
        operateTab.Controls.Clear()
        TabCriticalItem1.Controls.Clear()
        TabCriticalItem2.Controls.Clear()

        'disabled 2023.05.30
        'Dim operateFactory = pComm.GetOperateCommissionList
        'Dim ucOperateObj As New ucOperate
        'AddHandler ucOperateObj.OperateBonus_OnLoaded, AddressOf LoadOperateBonus
        'ucOperateObj.emp_id = emp_id
        'ucOperateObj.PositionList = PositionList
        'ucOperateObj.operateFactory = operateFactory
        'ucOperateObj.Dock = DockStyle.Fill
        'operateTab.Controls.Add(ucOperateObj)
        'ucOperateObj.LoadData()



        Dim transferList = pComm.GetTransferList
        Dim intTotalTransfer As Integer = transferList.Select(Function(p) p.amount_referral).ToList().Sum()
        txtTransferTotal.Text = intTotalTransfer

        'Dim pnlTransfer As New Panel With {.Dock = DockStyle.Top}
        Dim ucTransferObj As New ucTransfer

        ucTransferObj.transferList = transferList
        ucTransferObj.Dock = DockStyle.Fill
        'pnlTransfer.Controls.Add(ucTransferObj)
        'pnlTransfer.AutoScroll = True
        transferTab.Controls.Add(ucTransferObj)
        ucTransferObj.LoadData()

        Dim cashList = pComm.GetCashCommissionList
        'If cashList.Count > 0 Then
        Dim intTotalCash As Integer = cashList.Select(Function(p) p.ind_shared_cash).ToList().Sum()
        txtCashTotal.Text = intTotalCash

        Dim pnlCash As New Panel With {.Dock = DockStyle.Top}
        Dim ucCashObj As New ucCash
        ucCashObj.cashList = cashList
        ucCashObj.Dock = DockStyle.Fill
        pnlCash.Controls.Add(ucCashObj)
        pnlCash.AutoScroll = True
        cashTab.Controls.Add(ucCashObj)
        ucCashObj.LoadData()


        Dim criticalItemList1 = pComm.GetCriticalItem1List(1)
        Dim intTotalCriticalItem1 As Integer = criticalItemList1.Select(Function(p) p.amount_aft_item).ToList().Sum()
        txtCriticalItem1.Text = intTotalCriticalItem1
        Dim ucCriticalItem1 As New ucCriticalItem_1
        ucCriticalItem1.CriticalItemList = criticalItemList1
        ucCriticalItem1.Dock = DockStyle.Fill
        'pnlCriticalItem1.Controls.Add(ucCriticalItem1)
        'pnlCriticalItem1.AutoScroll = True
        TabCriticalItem1.Controls.Add(ucCriticalItem1)
        ucCriticalItem1.LoadData()

        'CriticalItem2
        Dim criticalItemList2 = pComm.GetCriticalItem1List(2)
        Dim intTotalCriticalItem2 As Integer = criticalItemList2.Select(Function(p) p.amount_aft_item).ToList().Sum()
        txtCriticalItem2.Text = intTotalCriticalItem2
        Dim ucCriticalItem2 As New ucCriticalItem_2
        ucCriticalItem2.CriticalItemList = criticalItemList2
        ucCriticalItem2.Dock = DockStyle.Fill
        TabCriticalItem2.Controls.Add(ucCriticalItem2)
        ucCriticalItem2.LoadData()

#Region "業績"
        Dim saleList = pComm.GetSaleCommissionList
        Dim anesthesiaList = CommFactory.GetAnesthesiaCost(pComm.comm_year, pComm.comm_month)
        Dim opAdjList = pComm.GetOperationAdjustAmounts
        Dim ucSaleObj As New ucSale_v2
        ucSaleObj.emp_id = emp_id
        ucSaleObj.emp_name = emp_name
        ucSaleObj.saleList = saleList
        ucSaleObj.SaleBonusConfigs = pComm.SaleBonusConfigs
        ucSaleObj.OpAdjListt = opAdjList
        ucSaleObj.comm_year = pComm.comm_year
        ucSaleObj.comm_month = pComm.comm_month
        ucSaleObj.TrialCal = TrialCal
        ucSaleObj.AnesthesiacostList = anesthesiaList

        AddHandler ucSaleObj.GetBonus_OnLoaded, AddressOf GetSaleBonusOnLoaded
        ucSaleObj.LoadData()
        ucSaleObj.Dock = DockStyle.Fill
        saleTab.Controls.Add(ucSaleObj)
#End Region

        'added 績效權重 2023.05.30
#Region "績效權重"
        'Dim saleWeightsList = pComm.GetSaleCommissionList_v2

        'Dim ucSaleWeightsObj As New ucSaleWeights
        'With ucSaleWeightsObj
        '    .emp_id = emp_id
        '    .emp_name = emp_name
        '    .saleList = saleWeightsList
        '    .SaleBonusConfigs = pComm.SaleBonusConfigs
        '    .OpAdjListt = opAdjList
        '    .comm_year = pComm.comm_year
        '    .comm_month = pComm.comm_month
        '    .TrialCal = TrialCal
        '    .AnesthesiacostList = anesthesiaList

        '    'AddHandler .GetBonus_OnLoaded, AddressOf GetSaleBonusOnLoaded
        '    .LoadData()
        '    .Dock = DockStyle.Fill
        '    saleWeightsTab.Controls.Add(ucSaleWeightsObj)
        'End With

#End Region

        ucTransferObj.BringToFront()
        'ucOperateObj.BringToFront()
        ucCashObj.BringToFront()
        ucCriticalItem1.BringToFront()
        ucCriticalItem2.BringToFront()
        'ucSaleWeightsObj.BringToFront()
        ucSaleObj.BringToFront()

        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True

        If Emp.Permission("OpAdjust", Emp.enuPermissionType.enable_access, False) Then
            If bonusTabs.ActiveTab IsNot Nothing Then
                Select Case bonusTabs.ActiveTab.Key
                    Case "sale"
                        If pComm IsNot Nothing Then
                            UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = True
                        Else
                            UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
                        End If
                    Case Else
                        UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
                End Select
            Else
                UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
            End If
        Else
            UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
        End If

    End Sub

    Sub GetSaleBonusOnLoaded(ByVal bonus As Integer)
        txtSaleTotal.Text = bonus
    End Sub

    Private Sub bwInitLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        e.Result = Emp.GetAllEmployees()
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        CommPermissions = CommFactory.Get獎金檢視權限(emp_id)
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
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
        filterList = empList.Where(Function(p) CommPermissions.Where(Function(pp) pp.audit_emp_id = p.emp_id).Any OrElse p.emp_id = emp_id AndAlso p.account_disabled = False).ToList


        If Not String.IsNullOrEmpty(init_YrMon) Then
            Dim yr As Integer = init_YrMon.Substring(0, 4)
            Dim mon As Integer = init_YrMon.Substring(4, 2)
            ucYM.Year = yr
            ucYM.Month = mon
        End If

        cboEmp.DataSource = filterList
        cboEmp.DisplayMember = "AccountFullName"
        cboEmp.ValueMember = "emp_id"

        cboEmp.Value = emp_id
        If Not String.IsNullOrEmpty(init_emp_id) Then
            cboEmp.Value = init_emp_id
        End If
        cboEmp_SelectionChangeCommitted(Nothing, Nothing)


        If init_tab.HasValue Then
            bonusTabs.Tabs(init_tab.Value).Selected = True
        End If

        pb.Hide()

        If init_run Then
            btnFind.PerformClick()
        End If
    End Sub

    Private Sub cboMonth_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'LoadCommission()
    End Sub

    Private Sub UltraTabSharedControlsPage1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UltraTabSharedControlsPage1.Paint

    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles bonusTabs.SelectedTabChanged
        If bonusTabs.ActiveTab.TabControl.Controls.Count > 0 Then
            bonusTabs.ActiveTab.TabControl.Controls(0).BringToFront()
        End If

        Select Case bonusTabs.ActiveTab.Key
            Case "saleWeights"
                UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
                If saleWeightsTab.Controls.Count > 0 Then
                    Dim PerformanceBonus As Integer? = CType(saleWeightsTab.Controls(0), ucSaleWeights).PerformanceBonus
                    If PerformanceBonus.HasValue Then
                        txtSaleTotal.Text = PerformanceBonus.Value
                    End If
                End If
            Case Else
                UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
                If saleTab.Controls.Count > 0 Then
                    Dim PerformanceBonus As Integer? = CType(saleTab.Controls(0), ucSale_v2).PerformanceBonus
                    If PerformanceBonus.HasValue Then
                        txtSaleTotal.Text = PerformanceBonus.Value
                    End If
                End If
        End Select

    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        Dim strName = cboEmp.Text
        Dim strEmpID As String = cboEmp.Value
        Dim strEmpName As String = "", strPos As String = ""
        strEmpName = strName.Split(" ".ToCharArray())(0)
        If Not String.IsNullOrEmpty(strName) Then
            strPos = strName.Split(" ".ToCharArray())(1).Replace("[", "").Replace("]", "")
        End If
        lblEmpName.Text = strEmpName
        lblEmpName.Tag = strEmpID
        lblPos.Text = strPos
        LoadCommission()
        'LoadBonus()
    End Sub

    Private Sub bonusTabs_TabIndexChanged(sender As Object, e As EventArgs) Handles bonusTabs.TabIndexChanged
        'Select Case bonusTabs.ActiveTab.Index
        '    Case 0
        '    Case 1
        '        transferTab.Controls(0).BringToFront()
        '    Case 2
        '        saleTab.Controls(0).BringToFront()

        'End Select
    End Sub

    Private Sub frmCommViewer_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        bwInitLoad = Nothing
        bwLoadPComm = Nothing
        If pb IsNot Nothing Then
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private Sub bwUpdateOperationAdjustAmount_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateOperationAdjustAmount.DoWork
        Dim OperationAdjustAmounts As List(Of comm_operation_adjust_amount) = e.Argument
        Dim emp_id = pComm.emp_id
        Dim yr = pComm.comm_year
        Dim mon = pComm.comm_month
        Dim rs = CommFactory.UpdateOperationAdjustAmounts(emp_id, yr, mon, OperationAdjustAmounts)
        e.Result = rs
    End Sub

    Private Sub bonusTabs_TabScrolling(sender As Object, e As TabScrollingEventArgs) Handles bonusTabs.TabScrolling

    End Sub

    Private Sub bonusTabs_Paint(sender As Object, e As PaintEventArgs) Handles bonusTabs.Paint
        If Emp.Permission("OpAdjust", Emp.enuPermissionType.enable_access, False) Then
            If bonusTabs.ActiveTab IsNot Nothing Then
                Select Case bonusTabs.ActiveTab.Key
                    Case "sale"
                        If pComm IsNot Nothing Then
                            UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = True
                        Else
                            UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
                        End If
                    Case Else
                        UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
                End Select
            Else
                UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
            End If
        Else
            UltraToolbarsManager1.Tools("儲存手術調整變更").SharedProps.Visible = False
        End If

    End Sub

    Private Sub bwUpdateOperationAdjustAmount_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateOperationAdjustAmount.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("儲存變更成功")
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub frmCommViewer_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    Factory.SetUcYearMonthPermission(ucYM)
            End Select
        End If
    End Sub

    Private Sub btnRatioWeightsSetting_Click(sender As Object, e As EventArgs) Handles btnRatioWeightsSetting.Click
        Dim frm As New frm業績權重設定
        frm.ShowDialog()
    End Sub
End Class