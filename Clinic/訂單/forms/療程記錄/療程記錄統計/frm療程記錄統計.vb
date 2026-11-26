Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinTabControl

Public Class frm療程記錄統計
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

        cboStatus.SelectedIndex = 0

        'UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False


    End Sub

    Sub InitUserControls()
        Tab護理師跟診統計.Controls.Clear()
        Dim 護理師跟診統計 As New uc護理師跟診統計 With {.Dock = DockStyle.Fill}
        護理師跟診統計.uYearMonth = ucYM
        護理師跟診統計.cboStatus = cboStatus
        護理師跟診統計.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab護理師跟診統計.Controls.Add(護理師跟診統計)

        Tab美容師服務統計.Controls.Clear()
        Dim 美容師服務統計 As New uc美容師服務統計 With {.Dock = DockStyle.Fill}
        美容師服務統計.uYearMonth = ucYM
        美容師服務統計.cboStatus = cboStatus
        美容師服務統計.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab美容師服務統計.Controls.Add(美容師服務統計)

        Tab手術統計表.Controls.Clear()
        Dim 手術統計表 As New uc手術統計表 With {.Dock = DockStyle.Fill}
        手術統計表.uYearMonth = ucYM
        手術統計表.cboStatus = cboStatus
        手術統計表.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab手術統計表.Controls.Add(手術統計表)

        Tab光療統計表.Controls.Clear()
        Dim 光療統計表 As New uc光療統計表 With {.Dock = DockStyle.Fill}
        光療統計表.uYearMonth = ucYM
        光療統計表.cboStatus = cboStatus
        光療統計表.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab光療統計表.Controls.Add(光療統計表)

        Tab岩盤浴統計表.Controls.Clear()
        Dim 岩盤浴統計表 As New uc岩盤浴統計表 With {.Dock = DockStyle.Fill}
        岩盤浴統計表.uYearMonth = ucYM
        岩盤浴統計表.cboStatus = cboStatus
        岩盤浴統計表.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab岩盤浴統計表.Controls.Add(岩盤浴統計表)

        Tab微整統計表.Controls.Clear()
        Dim 微整統計表 As New uc微整統計表 With {.Dock = DockStyle.Fill}
        微整統計表.uYearMonth = ucYM
        微整統計表.cboStatus = cboStatus
        微整統計表.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab微整統計表.Controls.Add(微整統計表)

        Tab使用耗材統計表.Controls.Clear()
        Dim 使用耗材統計表 As New uc使用耗材統計表 With {.Dock = DockStyle.Fill}
        使用耗材統計表.uYearMonth = ucYM
        使用耗材統計表.cboStatus = cboStatus
        使用耗材統計表.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab使用耗材統計表.Controls.Add(使用耗材統計表)

        Tab開刀房分紅當月實收.Controls.Clear()
        Dim 開刀房分紅當月實收 As New uc開刀房分紅當月實收 With {.Dock = DockStyle.Fill}
        開刀房分紅當月實收.uYearMonth = ucYM
        開刀房分紅當月實收.cboStatus = cboStatus
        開刀房分紅當月實收.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab開刀房分紅當月實收.Controls.Add(開刀房分紅當月實收)

        Tab麻醉統計表.Controls.Clear()
        Dim 麻醉統計表 As New uc麻醉統計表 With {.Dock = DockStyle.Fill}
        麻醉統計表.uYearMonth = ucYM
        麻醉統計表.cboStatus = cboStatus
        麻醉統計表.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab麻醉統計表.Controls.Add(麻醉統計表)

        TabREDO查詢.Controls.Clear()
        Dim REDO查詢 As New ucREDO查詢 With {.Dock = DockStyle.Fill}
        REDO查詢.uYearMonth = ucYM
        REDO查詢.cboStatus = cboStatus
        REDO查詢.btnPrint = UltraToolbarsManager1.Tools("列印")
        TabREDO查詢.Controls.Add(REDO查詢)

        TabREDO統計.Controls.Clear()
        Dim REDO統計 As New ucREDO統計 With {.Dock = DockStyle.Fill}
        REDO統計.txtDoctorName = txtDoctorName
        REDO統計.uYearMonth = ucYM
        REDO統計.cboStatus = cboStatus
        REDO統計.btnPrint = UltraToolbarsManager1.Tools("列印")
        TabREDO統計.Controls.Add(REDO統計)

        Tab檢驗費用統計表.Controls.Clear()
        Dim 檢驗費用統計 As New uc檢驗費用統計表 With {.Dock = DockStyle.Fill}
        檢驗費用統計.uYearMonth = ucYM
        檢驗費用統計.cboStatus = cboStatus
        檢驗費用統計.btnPrint = UltraToolbarsManager1.Tools("列印")
        Tab檢驗費用統計表.Controls.Add(檢驗費用統計)


        Tab麻醉費用調整.Controls.Clear()
        Dim 麻醉費用調整 As New uc麻醉費用調整 With {.Dock = DockStyle.Fill}
        '麻醉費用調整.ucYM = ucYM
        Tab麻醉費用調整.Controls.Add(麻醉費用調整)
    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "列印"
                Dim frmPrint As frm療程記錄統計列印 = Nothing
                Select Case tabControl.ActiveTab.TabPage.Name
                    Case Tab護理師跟診統計.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.護理師跟診統計)
                        Yr = CType(Tab護理師跟診統計.Controls(0), uc護理師跟診統計).Yr
                        Mon = CType(Tab護理師跟診統計.Controls(0), uc護理師跟診統計).Mon
                    Case Tab美容師服務統計.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.美容師服務統計)
                        Yr = CType(Tab美容師服務統計.Controls(0), uc美容師服務統計).Yr
                        Mon = CType(Tab美容師服務統計.Controls(0), uc美容師服務統計).Mon
                    Case Tab手術統計表.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.手術統計表)
                        Yr = CType(Tab手術統計表.Controls(0), uc手術統計表).Yr
                        Mon = CType(Tab手術統計表.Controls(0), uc手術統計表).Mon
                    Case Tab光療統計表.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.光療統計表)
                        Yr = CType(Tab光療統計表.Controls(0), uc光療統計表).Yr
                        Mon = CType(Tab光療統計表.Controls(0), uc光療統計表).Mon
                    Case Tab岩盤浴統計表.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.岩盤浴統計表)
                        Yr = CType(Tab岩盤浴統計表.Controls(0), uc岩盤浴統計表).Yr
                        Mon = CType(Tab岩盤浴統計表.Controls(0), uc岩盤浴統計表).Mon
                    Case Tab微整統計表.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.微整統計表)
                        Yr = CType(Tab微整統計表.Controls(0), uc微整統計表).Yr
                        Mon = CType(Tab微整統計表.Controls(0), uc微整統計表).Mon
                    Case Tab使用耗材統計表.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.使用耗材統計表)

                        Yr = CType(Tab使用耗材統計表.Controls(0), uc使用耗材統計表).Yr
                        Mon = CType(Tab使用耗材統計表.Controls(0), uc使用耗材統計表).Mon
                    Case Tab開刀房分紅當月實收.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.開刀房分紅當月實收)

                        Yr = CType(Tab開刀房分紅當月實收.Controls(0), uc開刀房分紅當月實收).Yr
                        Mon = CType(Tab開刀房分紅當月實收.Controls(0), uc開刀房分紅當月實收).Mon
                    Case Tab麻醉統計表.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.麻醉統計表)

                        Yr = CType(Tab麻醉統計表.Controls(0), uc麻醉統計表).Yr
                        Mon = CType(Tab麻醉統計表.Controls(0), uc麻醉統計表).Mon
                    Case TabREDO查詢.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.REDO查詢)

                        Yr = CType(TabREDO查詢.Controls(0), ucREDO查詢).Yr
                        Mon = CType(TabREDO查詢.Controls(0), ucREDO查詢).Mon
                    Case TabREDO統計.Name
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.REDO統計)

                        Yr = CType(TabREDO統計.Controls(0), ucREDO統計).Yr
                        Mon = CType(TabREDO統計.Controls(0), ucREDO統計).Mon
                        frmPrint.emp_name = CType(TabREDO統計.Controls(0), ucREDO統計).strDoctorName
                    Case Tab檢驗費用統計表.Name
                        Yr = CType(Tab檢驗費用統計表.Controls(0), uc檢驗費用統計表).Yr
                        Mon = CType(Tab檢驗費用統計表.Controls(0), uc檢驗費用統計表).Mon

                        Dim grd = CType(Tab檢驗費用統計表.Controls(0), uc檢驗費用統計表).grdResult
                        'grd.Update()
                        Dim viewList As New List(Of sp_Stat_ExamFeeResult)
                        For Each gr In grd.Rows
                            viewList.Add(gr.Tag)
                        Next
                        BeautyBase.ReportTables.dt檢驗費用統計表 = viewList
                        frmPrint = New frm療程記錄統計列印(frm療程記錄統計列印.enuReportType.檢驗費用統計表)

                End Select
                If frmPrint IsNot Nothing Then
                    frmPrint.comm_year = Yr
                    frmPrint.comm_month = Mon

                    frmPrint.ShowDialog(Me)
                End If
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
        'Select Case stype
        '    Case "C"
        '        Yr = Date.Today.Year
        '        Mon = Date.Today.Month
        '    Case "P"
        '        Yr = Date.Today.AddMonths(-1).Year
        '        Mon = Date.Today.AddMonths(-1).Month
        'End Select
        Dim dic As New Dictionary(Of String, Object)
        dic.Add("emp_id", emp_id)
        dic.Add("yr", Yr)
        dic.Add("mn", Mon)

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
        pComm = Commission.Base.CalcTool.LoadComm(yr, mn)
        pComm.LoadSummReport()
    End Sub

    Private Sub bwLoadPComm_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPComm.RunWorkerCompleted
        BeginInvoke(Sub()
                    End Sub)
    End Sub

    Sub LoadOperateBonus(ByVal bonus As Integer)
        'txtOperateTotal.Text = bonus
    End Sub


    Sub GetSaleBonusOnLoaded(ByVal bonus As Integer)
        'txtSaleTotal.Text = bonus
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

    Private Sub UltraTabSharedControlsPage1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UltraTabSharedControlsPage1.Paint

    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles tabControl.SelectedTabChanged
        Select Case e.Tab.TabPage.Name
            Case Tab護理師跟診統計.Name _
                , Tab美容師服務統計.Name _
                , Tab手術統計表.Name _
                , Tab光療統計表.Name _
                , Tab岩盤浴統計表.Name _
                , Tab微整統計表.Name _
                , Tab使用耗材統計表.Name _
                , Tab開刀房分紅當月實收.Name _
                , Tab麻醉統計表.Name _
                , TabREDO查詢.Name _
                , TabREDO統計.Name _
                , Tab檢驗費用統計表.Name
                UltraToolbarsManager1.Tools("列印").SharedProps.Visible = True
            Case Else
                UltraToolbarsManager1.Tools("列印").SharedProps.Visible = False
        End Select


        Select Case e.Tab.TabPage.Name
            Case Tab開刀房分紅當月實收.Name, Tab麻醉統計表.Name _
                , TabREDO查詢.Name, TabREDO統計.Name _
                , Tab麻醉費用調整.Name
                pnlStatus.Visible = False
            Case Else
                pnlStatus.Visible = True
        End Select

        Select Case e.Tab.TabPage.Name
            Case TabREDO統計.Name
                pnlYrMn.Visible = False
                pnlRedoDoctor.Visible = True
            Case Else
                pnlYrMn.Visible = True
                pnlRedoDoctor.Visible = False
        End Select
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        LoadUserControls()
    End Sub

    Sub LoadUserControls()
        Select Case tabControl.ActiveTab.TabPage.Name
            Case Tab護理師跟診統計.Name
                Dim uc As uc護理師跟診統計 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab美容師服務統計.Name
                Dim uc As uc美容師服務統計 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab手術統計表.Name
                Dim uc As uc手術統計表 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab光療統計表.Name
                Dim uc As uc光療統計表 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab岩盤浴統計表.Name
                Dim uc As uc岩盤浴統計表 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab微整統計表.Name
                Dim uc As uc微整統計表 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab使用耗材統計表.Name
                Dim uc As uc使用耗材統計表 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab開刀房分紅當月實收.Name
                Dim uc As uc開刀房分紅當月實收 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab麻醉統計表.Name
                Dim uc As uc麻醉統計表 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case TabREDO查詢.Name
                Dim uc As ucREDO查詢 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case TabREDO統計.Name
                Dim uc As ucREDO統計 = tabControl.ActiveTab.TabPage.Controls(0)
                If String.IsNullOrEmpty(txtDoctorName.Text) Then
                    MessageBox.Show(LangTo("必須指定 REDO 醫師"), LangTo("系統提示"), MessageBoxButtons.OK)
                    Exit Sub
                End If
                uc.LoadData()
            Case Tab檢驗費用統計表.Name
                Dim uc As uc檢驗費用統計表 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData()
            Case Tab麻醉費用調整.Name
                Dim uc As uc麻醉費用調整 = tabControl.ActiveTab.TabPage.Controls(0)
                uc.LoadData(ucYM.Year, ucYM.Month)
        End Select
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

    Private Sub bwReferralUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwReferralUpdate.DoWork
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

    Private Sub bwReferralUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwReferralUpdate.RunWorkerCompleted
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

    Private Sub btnCustSearch_Click(sender As Object, e As EventArgs) Handles btnCustSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList As New List(Of String)
        posList.Add("醫生")
        frm.positionList = posList
        'frm.existItems = doctorList.Select(Function(p) p.doctor_id).ToList
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnRows IsNot Nothing Then
                Dim empIns = frm.returnRows(0)
                Dim emp_id = empIns.emp_id

                txtDoctorName.Text = empIns.emp_name
                txtDoctorName.Tag = empIns
                btnFind.PerformClick()
            End If
        End If
    End Sub
End Class