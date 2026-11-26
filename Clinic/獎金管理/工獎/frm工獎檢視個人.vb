Imports BeautyBase
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager
Imports System.ComponentModel

Public Class frm工獎檢視個人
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


        TabNurse.Controls.Clear()
        Dim ucNurse As New uc個人工獎檢視_護理師 With {
            .Dock = DockStyle.Fill
        }
        TabNurse.Controls.Add(ucNurse)

        TabPractitioner.Controls.Clear()
        Dim ucPractitioner As New uc個人工獎檢視_美容師 With {
            .Dock = DockStyle.Fill
        }
        TabPractitioner.Controls.Add(ucPractitioner)

        bonusTabs.Tabs("Practitioner").Visible = False
        bonusTabs.Tabs("Nurse").Visible = False
        UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "saveReferral"
                Dim ucSale As New uc工獎檢視總表
                If TabPractitioner.Controls.Count > 0 Then
                    ucSale = TabPractitioner.Controls(0)
                    ucSale.UpdateReferral()
                End If
            Case "mnuClose"
                Me.Close()
            Case "列印"
                Dim frmPrint As frm個人工獎列印 = Nothing
                Dim reportName As String = ""
                Select Case bonusTabs.ActiveTab.Key
                    Case "Practitioner"
                        frmPrint = New frm個人工獎列印(frm個人工獎列印.enuReportType.美容師工獎)
                        reportName = String.Format("{0}年 {1}月 美容師({2}) 服務工獎", Yr, Mon, emp_name)
                        If TabPractitioner.Controls.Count > 0 Then
                            Dim uc As uc個人工獎檢視_美容師 = TabPractitioner.Controls(0)
                            Dim b = uc.grdResult.DisplayLayout.Bands("detail3")
                            If b IsNot Nothing AndAlso b.SortedColumns.Count > 0 Then
                                BeautyBase.ReportTables.SortedColumnName = b.SortedColumns(0).Key
                                BeautyBase.ReportTables.SortedIndicator = b.SortedColumns(0).SortIndicator.ToString().ToLower()
                            End If
                        End If
                    Case "Nurse"
                        frmPrint = New frm個人工獎列印(frm個人工獎列印.enuReportType.護理師工獎)
                        reportName = String.Format("{0}年 {1}月 護理師({2}) 跟診/服務工獎", Yr, Mon, emp_name)

                        If TabNurse.Controls.Count > 0 Then
                            Dim uc As uc個人工獎檢視_護理師 = TabNurse.Controls(0)
                            Dim b = uc.grdResult.DisplayLayout.Bands("detail2")
                            If b IsNot Nothing AndAlso b.SortedColumns.Count > 0 Then
                                BeautyBase.ReportTables.SortedColumnName = b.SortedColumns(0).Key
                                BeautyBase.ReportTables.SortedIndicator = b.SortedColumns(0).SortIndicator.ToString().ToLower()
                            End If

                            Dim b1 = uc.grdResult.DisplayLayout.Bands("service1")
                            If b1 IsNot Nothing AndAlso b1.SortedColumns.Count > 0 Then
                                BeautyBase.ReportTables.SortedColumnName1 = b1.SortedColumns(0).Key
                                BeautyBase.ReportTables.SortedIndicator1 = b1.SortedColumns(0).SortIndicator.ToString().ToLower()
                            End If
                        End If
                End Select
                If frmPrint IsNot Nothing Then
                    frmPrint.reportName = reportName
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
    Dim emp_id As String = ""
    Sub LoadCommission()
        Yr = ucYM.Year
        Mon = ucYM.Month
        emp_id = cboEmp.Value
        If String.IsNullOrEmpty(emp_id) _
            OrElse bonusTabs.ActiveTab Is Nothing Then

            Exit Sub
        End If

        emp_name = CType(cboEmp.SelectedItem.ListObject, empp010).emp_name
        ActiveTabKey = bonusTabs.ActiveTab.Key
        If Not bwLoadPComm.IsBusy Then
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

    Private Sub bwLoadPComm_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPComm.DoWork
        Select Case ActiveTabKey
            Case "Practitioner"
                RecordServiceList = OrderFactory.GetState_PractitionerService(Yr, Mon, Nothing)
                RecordServiceList = RecordServiceList.Where(Function(p) p.practitioner_id = emp_id).ToList
            Case "Nurse"
                NurseHoursList = OrderFactory.GetStat_NurseHour(Yr, Mon, Nothing)

                NurseServiceList = OrderFactory.GetState_NurseService(Yr, Mon, Nothing)

                NurseHoursList = NurseHoursList.Where(Function(p) p.nurse_id = emp_id).ToList
                NurseServiceList = NurseServiceList.Where(Function(p) p.nurser_id = emp_id).ToList()
        End Select
    End Sub

    Private Sub bwLoadPComm_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPComm.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadBonus()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadOperateBonus(ByVal bonus As Integer)
        'txtOperateTotal.Text = bonus
    End Sub

    Sub LoadBonus()
        Select Case ActiveTabKey
            Case "Practitioner"
                TabPractitioner.Controls.Clear()

                Dim ucSale As New uc個人工獎檢視_美容師 With {
                    .comm_year = Yr,
                    .comm_month = Mon,
                    .RecordServiceList = RecordServiceList,
                    .Dock = DockStyle.Fill,
                    .UltraToolbarsManager1 = UltraToolbarsManager1
                }
                If RecordServiceList.Count > 0 Then
                    UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
                Else
                    UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
                End If
                AddHandler ucSale.OnUpdateReferralCompleted, Sub()
                                                                 'btnFind.PerformClick()
                                                             End Sub
                TabPractitioner.Controls.Add(ucSale)

                ucSale.LoadData()

            Case "Nurse" '
                TabNurse.Controls.Clear()
                Dim ucSale As New uc個人工獎檢視_護理師 With {
                    .comm_year = Yr,
                    .comm_month = Mon,
                    .NurseHoursList = NurseHoursList,
                    .NurseServiceList = NurseServiceList,
                    .Dock = DockStyle.Fill,
                    .UltraToolbarsManager1 = UltraToolbarsManager1
                }

                If NurseHoursList.Count > 0 OrElse NurseServiceList.Count > 0 Then
                    UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = True
                Else
                    UltraToolbarsManager1.Tools("列印").SharedProps.Enabled = False
                End If

                AddHandler ucSale.OnUpdateReferralCompleted, Sub()
                                                                 'btnFind.PerformClick()
                                                             End Sub
                TabNurse.Controls.Add(ucSale)
                ucSale.LoadData()
        End Select

    End Sub

    Sub GetSaleBonusOnLoaded(ByVal bonus As Integer)
        'txtSaleTotal.Text = bonus
    End Sub

    Dim empList As New List(Of empp010)
    Dim filterList As New List(Of empp010)
    Private Sub bwInitLoad_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        empList = Emp.GetAllEmployees()
        Dim lst = empList.Where(Function(p) p.AccountFullName.Contains("美容師") _
                                           OrElse p.AccountFullName.Contains("醫美師") _
                                           OrElse p.AccountFullName.Contains("護理師")).ToList
        Dim lstB = empList.Where(Function(p) p.AccountFullName.Contains("美容師") _
                                     OrElse p.AccountFullName.Contains("醫美師")).ToList
        Dim lstN = empList.Where(Function(p) p.AccountFullName.Contains("護理師")).ToList

        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
            filterList = lst
        Else
            filterList = lst.Where(Function(p) p.emp_id = emp_id).ToList()
            If Emp.Permission("OpBonusPB", Emp.enuPermissionType.enable_access) Then
                filterList.AddRange(lstB.Where(Function(p) p.emp_id <> emp_id).ToList())
            End If
            If Emp.Permission("OpBonusPN", Emp.enuPermissionType.enable_access) Then
                filterList.AddRange(lstN.Where(Function(p) p.emp_id <> emp_id).ToList())
            End If
        End If
        If Not filterList.Where(Function(p) p.emp_id = emp_id).Any Then
            filterList.Add(empList.FirstOrDefault(Function(p) p.emp_id = emp_id))
        End If
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        Dim empList = e.Result
        BeginInvoke(Sub()

                        BackToMain_InitLoad(empList)
                    End Sub)
    End Sub
    Delegate Sub deleInitLoadAsync(ByVal empList As List(Of BeautyDAL.empp010))

    Sub BackToMain_InitLoad(ByVal empList As List(Of BeautyDAL.empp010))
        cboEmp.DataSource = filterList
        cboEmp.DisplayMember = "AccountFullName"
        cboEmp.ValueMember = "emp_id"

        Dim empId = CurrentUser.instance.LoginInfo.emp_id
        If filterList.FirstOrDefault(Function(p) p.emp_id = empId) IsNot Nothing Then
            cboEmp.Value = empId
        End If
        pb.Hide()
    End Sub

    Private Sub cboMonth_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'LoadCommission()
    End Sub

    Private Sub UltraTabSharedControlsPage1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UltraTabSharedControlsPage1.Paint

    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles bonusTabs.SelectedTabChanged

    End Sub

    Dim emp_name As String = ""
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

    Private Sub cboEmp_SelectionChanged(sender As Object, e As EventArgs) Handles cboEmp.SelectionChanged
        Dim txt = cboEmp.Text
        bonusTabs.Tabs("Practitioner").Visible = False
        bonusTabs.Tabs("Nurse").Visible = False

        If txt.Contains("美容師") Then
            bonusTabs.Tabs("Practitioner").Visible = True
            bonusTabs.Tabs("Practitioner").Active = True
        End If
        If txt.Contains("護理師") Then
            bonusTabs.Tabs("Nurse").Visible = True
            bonusTabs.Tabs("Nurse").Active = True
        End If
        If cboEmp.SelectedIndex >= 0 _
            AndAlso bonusTabs.ActiveTab IsNot Nothing Then
            btnFind.Enabled = True
        Else
            btnFind.Enabled = False
        End If
    End Sub

    Private Sub frm工獎檢視個人_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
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