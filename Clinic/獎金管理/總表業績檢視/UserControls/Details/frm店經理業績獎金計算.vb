Public Class frm店經理業績獎金計算

    Public Property DocTorActualExpenseList As List(Of sp_GetDoctorActualExpenseResult)
    Public Property TotalReferralAmount As Integer
    Private _SaleList As List(Of sp_getComm_SummSaleResult)
    Public Property SaleList() As List(Of sp_getComm_SummSaleResult)
        Get
            Return _SaleList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummSaleResult))
            _SaleList = value
        End Set
    End Property

    Public Property AnesthesiaCostList As New List(Of sp_GetCommAnesthesiaCostResult)

    Private _emp_id As String
    Public Property emp_id() As String
        Get
            Return _emp_id
        End Get
        Set(ByVal value As String)
            _emp_id = value
        End Set
    End Property

    Private _emp_name As String
    Public Property emp_name() As String
        Get
            Return _emp_name
        End Get
        Set(ByVal value As String)
            _emp_name = value
        End Set
    End Property

    Private _comm_year As Integer
    Public Property comm_year() As Integer
        Get
            Return _comm_year
        End Get
        Set(ByVal value As Integer)
            _comm_year = value
        End Set
    End Property

    Private _ManagerBonusList As List(Of comm_group_manager)
    Public Property ManagerBonusList() As List(Of comm_group_manager)
        Get
            Return _ManagerBonusList
        End Get
        Set(ByVal value As List(Of comm_group_manager))
            _ManagerBonusList = value
        End Set
    End Property
    Private _MB As comm_group_manager
    Public Property MB() As comm_group_manager
        Get
            Return _MB
        End Get
        Set(ByVal value As comm_group_manager)
            _MB = value
        End Set
    End Property

    Private _comm_month As Integer
    Public Property comm_month() As Integer
        Get
            Return _comm_month
        End Get
        Set(ByVal value As Integer)
            _comm_month = value
        End Set
    End Property

    Private _BonusList As List(Of comm_group_manager)
    Public Property BonusList() As List(Of comm_group_manager)
        Get
            Return _BonusList
        End Get
        Set(ByVal value As List(Of comm_group_manager))
            _BonusList = value
        End Set
    End Property

    Private _ClinicMembers As List(Of comm_group_special_member)
    Public Property ClinicMembers() As List(Of comm_group_special_member)
        Get
            Return _ClinicMembers
        End Get
        Set(ByVal value As List(Of comm_group_special_member))
            _ClinicMembers = value
        End Set
    End Property

    Private Sub frm店經理業績獎金計算_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs) Handles Me.PreviewKeyDown

    End Sub


    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "列印"
                Dim frmPrint = New frm總表列印(frm總表列印.enuReportType.店經理業績)
                frmPrint.comm_year = comm_year
                frmPrint.comm_month = comm_month
                frmPrint.emp_name = emp_name
                frmPrint.ShowDialog(Me)
        End Select
    End Sub


    Private Sub frm店經理業績獎金計算_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
        LoadDoctorActualExpense()
    End Sub

    Sub LoadDoctorActualExpense()
        dsDoctorActualExpense.Rows.Clear()
        dsDoctorActualExpense.Rows.SetCount(DocTorActualExpenseList.Count)
        For i As Integer = 0 To DocTorActualExpenseList.Count - 1
            Dim gr = grdDoctorActualExpense.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As sp_GetDoctorActualExpenseResult = DocTorActualExpenseList(i)
            gr.Tag = dc
            dr.Tag = dc

            With dr
                .SetCellValue("emp_name", dc.emp_name)
                .SetCellValue("ClinicCost", dc.ClinicCost)
                .SetCellValue("TravelExpense", dc.TravelExpense)
                .SetCellValue("OtherExpense", dc.OtherExpense)
                .SetCellValue("TotalBaseExpense", dc.TotalBaseExpense)
                .SetCellValue("ActualExpense", dc.ActualExpense)
                .SetCellValue("OverExpense", dc.OverExpense)
                .SetCellValue("ExpenseShare", dc.ExpenseShare)
                .SetCellValue("OverExpenseShared", dc.OverExpenseShared)
            End With
            gr.Update()
        Next
    End Sub

    Public Property ManagerFrequenterWeigh As Double?
    Public Property ManagerReferralRate As Double?
    Public Property SummaryTransfer As New List(Of sp_getComm_SummSaleResult)

    Sub InitLoad()
        lblManagerName.Text = emp_name
        dsClinicMembers.Rows.Clear()
        dsClinicMembers.Rows.SetCount(ClinicMembers.Count)
        Dim total_perf As Integer = 0
        Dim dt As New BeautyBase.ReportDataSet.店經理業績DataTable
        Dim dt1 As New BeautyBase.ReportDataSet.店經理業績1DataTable
        BeautyBase.ReportFactory.業績獎金總表.dt店經理業績 = dt
        BeautyBase.ReportFactory.業績獎金總表.dt店經理業績1 = dt1
        Dim totalReferral As Integer = 0
        Dim net_perf As Integer = 0
        For i As Integer = 0 To ClinicMembers.Count - 1
            Dim gr = grdMember.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As comm_group_special_member = ClinicMembers(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("emp_name", dc.emp_name)
            Dim empId = dc.emp_id

            If Not ManagerFrequenterWeigh.HasValue Then
                ManagerFrequenterWeigh = 1
            End If

            If Not ManagerReferralRate.HasValue Then
                ManagerReferralRate = 1
            End If

            Dim shared_payment As Integer = SaleList.Where(Function(p) p.emp_id = empId).Sum(Function(p) p.amt_aft_ord)
            Dim NewPerf As Integer = SaleList.Where(Function(p) p.emp_id = empId AndAlso p.IsNewCust.Value).Sum(Function(p) p.amt_aft_item + p.amt_aft_adj).Value
            Dim OldAft As Integer = SaleList.Where(Function(p) p.emp_id = empId AndAlso p.IsNewCust.Value = False).Sum(Function(p) p.amt_aft_item + p.amt_aft_adj).Value

            Dim indAnes = AnesthesiaCostList.Where(Function(p) p.emp_id = empId).ToList()
            Dim NewAnes As Integer = indAnes.Where(Function(p) p.is_new_cust_order.Value).Sum(Function(p) p.cost_aft_item).Value
            Dim OldAnes As Integer = indAnes.Where(Function(p) p.is_new_cust_order.Value = False).Sum(Function(p) p.cost_aft_item).Value



            Dim OldPerf As Integer = Math.Round((OldAft - OldAnes) * ManagerFrequenterWeigh.Value, 0)

            Dim intCalulated成員認列業績 = NewPerf + OldAft
            Dim int成員認列業績 = intCalulated成員認列業績 - NewAnes - OldAnes

            'dr.SetCellValue("shared_payment", shared_payment)
            dr.SetCellValue("NewPerf", NewPerf)
            dr.SetCellValue("NewAnes", NewAnes)
            dr.SetCellValue("OldAnes", OldAnes)
            dr.SetCellValue("OldAft", OldAft)

            dr.SetCellValue("AmtAftItem", int成員認列業績)

            dr.SetCellValue("OldPerf", OldPerf)

            dr.SetCellValue("FrequenterWeigh", ManagerFrequenterWeigh)
            dr.SetCellValue("ReferralRate", ManagerReferralRate)

            Dim referral = SummaryTransfer.Where(Function(p) p.emp_id = empId).Sum(Function(p) p.referral_amount_update)
            dr.SetCellValue("Referral", referral)
            Dim adjReferral = Math.Round(referral * ManagerReferralRate.Value, 0)
            dr.SetCellValue("AdjReferral", adjReferral)
            totalReferral += adjReferral
            '成員總業績
            Dim totalPerf = NewPerf + OldPerf - NewAnes
            Dim netPerf = totalPerf - adjReferral
            dr.SetCellValue("TotalPerf", totalPerf)
            dr.SetCellValue("NetPerf", netPerf)
            gr.Update()
            total_perf += totalPerf
            net_perf += netPerf

            dt.Add店經理業績Row(dc.emp_name, netPerf)
        Next
        lblTotalPerformance.Text = total_perf.ToString("#,##0")
        lblTotalReferralAmount.Text = totalReferral.ToString("#,##0")
        lblNetPerformance.Text = net_perf.ToString("#,##0")

        '醫生基本費用
        Dim doctorActualExpense As Integer = Get醫師基本費用()
        lblDoctorActualExpense.Text = doctorActualExpense.ToString("#,##0")

        '調整後淨業績
        Dim net_perf_adj As Integer = 0
        If net_perf > Math.Abs(doctorActualExpense) Then
            net_perf_adj = net_perf - Math.Abs(doctorActualExpense)
        Else
            net_perf_adj = 0
        End If
        lblNetPerformanceAdj.Text = net_perf_adj.ToString("#,##0")

        total_perf = net_perf_adj

        dsGroupManager.Rows.Clear()
        dsGroupManager.Rows.SetCount(ManagerBonusList.Count)
        Dim bonus As Integer = 0
        For i As Integer = 0 To ManagerBonusList.Count - 1
            Dim gr = grdGroupManager.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As comm_group_manager = ManagerBonusList(i)
            dr.SetCellValue("amount_level", dc.AmountLevelDisplay)
            dr.SetCellValue("ratio", dc.ratio)
            Dim preset_amount = dc.preset_amount * 10000
            dr.SetCellValue("preset_amount", preset_amount)
            Dim intB As Integer? = 0
            Dim intP As Integer = 0
            If MB IsNot Nothing Then
                bonus = MB.bonus
                If MB.amount_level = dc.amount_level _
                    AndAlso MB.operator = dc.operator Then
                    dr.SetCellValue("performance", total_perf)
                    gr.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 224, 224)
                    dr.SetCellValue("bonus", bonus)
                    intP = total_perf
                    intB = bonus
                End If
            End If

            gr.Update()
            dt1.Add店經理業績1Row(dc.AmountLevelDisplay _
                             , dc.ratio _
                             , preset_amount _
                             , intP _
                             , intB)
        Next
        lblBonus.Text = bonus
        'lblTotalPerformance.Text = total_perf.ToString("#,##0")
    End Sub

    Function Get成員總業績(emp_id As String) As Integer
        Dim retVal As Integer = 0
        Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id)
        Dim 新客折後業績 = lst.Where(Function(f) f.IsNewCust.Value = True).Sum(Function(p) p.amt_aft_item).Value
        Dim 舊客折後業績 = lst.Where(Function(f) f.IsNewCust.Value = False).Sum(Function(p) p.amt_aft_item).Value

        Dim amt_aft_adj = lst.Sum(Function(p) p.amt_aft_adj)
        Dim transfer_amount = SummaryTransfer.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.referral_amount_update)
        If Not ManagerFrequenterWeigh.HasValue Then
            ManagerFrequenterWeigh = 1
        End If
        If Not ManagerReferralRate.HasValue Then
            ManagerReferralRate = 1
        End If

        retVal = 新客折後業績 + Math.Round(舊客折後業績 * ManagerFrequenterWeigh.Value, 0) - Math.Round(ManagerReferralRate.Value * transfer_amount, 0)
        Return retVal
    End Function

    Private Sub frm店經理業績獎金計算_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
    Public Property TransferOrders() As List(Of comm_transfer_order)
    Public Property OperationAdjustAmount() As List(Of comm_operation_adjust_amount)

    Private Sub grdMember_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdMember.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "AmtAftItem"
                Dim dc As comm_group_special_member = e.Cell.Row.Tag
                Dim emp_id = dc.emp_id
                Dim emp_name = dc.emp_name
                Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id).ToList()
                Dim frm As New frm淨業績
                frm.SaleList = lst
                frm.AnesthesiaCostList = AnesthesiaCostList
                frm.TransferOrders = TransferOrders
                frm.SummaryTransfer = SummaryTransfer
                frm.OperationAdjustAmount = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).ToList
                frm.emp_id = emp_id
                frm.emp_name = emp_name
                frm.comm_year = comm_year
                frm.comm_month = comm_month
                frm.ShowDialog(Me)
        End Select
    End Sub

    Function Get醫師基本費用() As Integer
        Dim retVal As Integer = 0
        retVal = DocTorActualExpenseList.Sum(Function(p) p.OverExpenseShared)
        Return retVal
    End Function
End Class