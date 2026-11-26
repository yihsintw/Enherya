Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager
Imports System.ComponentModel

Public Class frm工獎檢視總表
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

    Private Sub frmCommStat_Load(sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitValues()
    End Sub

    Dim pb As New frmLoadingData
    Sub InitValues()
        pb.ShowLoadingBar("初始化中 ...")
        bwInitLoad.RunWorkerAsync()

        If Emp.Permission("OPSUMMBONUS", Emp.enuPermissionType.enable_modify) Then
            UltraToolbarsManager1.Tools("saveReferral").SharedProps.Visible = True
            UltraToolbarsManager1.Tools("saveReferral").SharedProps.Enabled = False
        Else
            UltraToolbarsManager1.Tools("saveReferral").SharedProps.Visible = False
        End If
        TabDoctorPrint.Controls.Clear()
        Dim ucDoctor As New uc醫師工獎列印
        ucDoctor.Dock = DockStyle.Fill
        TabDoctorPrint.Controls.Add(ucDoctor)
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "saveReferral"
                Dim ucSale As New uc工獎檢視總表
                If TabSummReport.Controls.Count > 0 Then
                    ucSale = TabSummReport.Controls(0)
                    ucSale.UpdateReferral()
                End If
            Case "mnuClose"
                Me.Close()
            Case "列印"
                Dim frmPrint As frm總表列印 = Nothing
                Select Case bonusTabs.ActiveTab.Key
                    Case "OpSumm"
                        'frmPrint = New frm總表列印(frm總表列印.enuReportType.業績總表)
                        'Case "Referral_System"
                        '    frmPrint = New frm總表列印(frm總表列印.enuReportType.轉介_電腦)
                        'Case "Referral_Setting"
                        '    frmPrint = New frm總表列印(frm總表列印.enuReportType.轉介_修正)
                        'Case "CriticalItem1"
                        '    frmPrint = New frm總表列印(frm總表列印.enuReportType.重要銷售項目_1)
                        'Case "CriticalItem2"
                        '    frmPrint = New frm總表列印(frm總表列印.enuReportType.重要銷售項目_2)
                        'Case "AllPerformance"
                        '    frmPrint = New frm總表列印(frm總表列印.enuReportType.所有人員績效統計)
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

    Dim ActiveTabKey As String = ""
    Sub LoadCommission()
        Yr = ucYM.Year
        Mon = ucYM.Month
        ActiveTabKey = bonusTabs.ActiveTab.Key
        If Not bwLoadPComm.IsBusy Then
            UltraToolbarsManager1.Tools("saveReferral").SharedProps.Enabled = False
            pb.ShowLoadingBar("資料載入中 ...")
            bwLoadPComm.RunWorkerAsync()
        End If

    End Sub

    Dim NurseHoursList As List(Of sp_Stat_NurseHourResult)
    Dim NurseServiceList As List(Of sp_Stat_NurseServiceResult)
    Dim RecordServiceList As List(Of sp_Stat_PractitionerServiceResult)
    Dim DoctorCommisions As List(Of sp_doctor_commissionResult)
    Public DoctorOrderItem As List(Of sp_doctor_Record_OrderItem_TempResult)
    Public DoctorCommTable As List(Of comm_operate_config)
    Public SummaryEmployee As List(Of sp_GetCompanySummaryEmployeeResult)
    Private Sub bwLoadPComm_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPComm.DoWork
        Select Case ActiveTabKey
            Case "OpSumm", "DoctorPrint"
                NurseHoursList = OrderFactory.GetStat_NurseHour(Yr, Mon, Nothing)
                NurseServiceList = OrderFactory.GetState_NurseService(Yr, Mon, Nothing)
                RecordServiceList = OrderFactory.GetState_PractitionerService(Yr, Mon, Nothing)
                DoctorCommisions = OrderFactory.GetDoctorCommissions(Yr, Mon, Nothing)
                DoctorOrderItem = OrderFactory.GetDoctorOrderItem(Yr, Mon)
                DoctorCommTable = OrderFactory.GetDoctorCommTable()

                SummaryEmployee = Emp.GetCompanySummaryEmployee(Yr, Mon)
        End Select
    End Sub

    Private Sub bwLoadPComm_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPComm.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadBonus()
                        pBar.HideProgressBar()
                        pb.Hide()
                        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
                    End Sub)
    End Sub

    Sub LoadOperateBonus(ByVal bonus As Integer)
        'txtOperateTotal.Text = bonus
    End Sub

    Sub LoadBonus()
        TabSummReport.Controls.Clear()

        '總表
        Dim ucSale As New uc工獎檢視總表

        ucSale.comm_year = Yr
        ucSale.comm_month = Mon
        ucSale.NurseHoursList = NurseHoursList
        ucSale.NurseServiceList = NurseServiceList
        ucSale.RecordServiceList = RecordServiceList
        ucSale.DoctorCommisions = DoctorCommisions
        ucSale.DoctorOrderItem = DoctorOrderItem
        ucSale.DoctorCommTable = DoctorCommTable
        ucSale.Dock = DockStyle.Fill
        ucSale.UltraToolbarsManager1 = UltraToolbarsManager1
        ucSale.chkIgnore = chkIgnore
        ucSale.SummaryEmployee = SummaryEmployee

        AddHandler ucSale.OnUpdateReferralCompleted, Sub()
                                                         'btnFind.PerformClick()
                                                     End Sub
        TabSummReport.Controls.Add(ucSale)

        ucSale.LoadData()

        Dim uc As uc醫師工獎列印 = TabDoctorPrint.Controls(0)
        Dim doctorList As List(Of LookupString) = uc.cbxDoctor.DataSource
        If doctorList Is Nothing Then
            doctorList = New List(Of LookupString)
        End If
        doctorList.Clear()

        Dim doctors = (From dc In DoctorCommisions Select dc.doctor_id, dc.doctor_name).Distinct
        Dim doctor_count As Integer = doctors.Count

        doctorList.Add(New LookupString() With {.descr = String.Format("請選取 [{0}人]...", doctor_count), .code = ""})
        For Each item In doctors
            doctorList.Add(New LookupString With {.descr = item.doctor_name, .code = item.doctor_id})
        Next
        uc.SetYearMonth(Yr, Mon)
        uc.cbxDoctor.DataSource = doctorList.ToList()
        uc.cbxDoctor.DisplayMember = "descr"
        uc.cbxDoctor.ValueMember = "code"
        uc.cbxDoctor.Update()
        uc.cbxDoctor.SelectedIndex = 0
        'If doctorList.Count > 0 Then
        '    uc.btnFind.Enabled = True
        'Else
        '    uc.btnFind.Enabled = False
        'End If
    End Sub

    Sub GetSaleBonusOnLoaded(ByVal bonus As Integer)
        'txtSaleTotal.Text = bonus
    End Sub

    Private Sub bwInitLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        'e.Result = Emp.GetAllEmployees()
        'Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        'CommPermissions = CommFactory.Get獎金檢視權限(emp_id)
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        Dim empList = e.Result
        BeginInvoke(Sub()
                        BackToMain_InitLoad(empList)
                    End Sub)
    End Sub
    Delegate Sub deleInitLoadAsync(ByVal empList As List(Of BeautyDAL.empp010))

    Sub BackToMain_InitLoad(ByVal empList As List(Of BeautyDAL.empp010))
        'Dim filterList As List(Of BeautyDAL.empp010)
        'Dim posList() As String = {"經理", "系統管理員"}
        'Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        'filterList = empList.Where(Function(p) CommPermissions.Where(Function(pp) pp.audit_emp_id = p.emp_id).Any OrElse p.emp_id = emp_id).ToList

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

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles bonusTabs.SelectedTabChanged
        Select Case e.Tab.Key
            Case "OpSumm"
                If TabSummReport.Controls.Count > 0 Then

                End If
            Case "DoctorPrint"
                If TabDoctorPrint.Controls.Count > 0 Then
                    Dim ctrl As uc醫師工獎列印 = TabDoctorPrint.Controls(0)
                    ctrl.YearProperty = Yr
                    ctrl.MonthProperty = Mon
                End If
        End Select
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        Dim strEmpName As String = "", strPos As String = ""
        LoadCommission()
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

    Private Sub frm工獎檢視總表_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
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
End Class