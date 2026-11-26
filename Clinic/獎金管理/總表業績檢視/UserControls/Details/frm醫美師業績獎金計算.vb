Public Class frm醫美師業績獎金計算
    Private _SaleList As List(Of sp_getComm_SummSaleResult)
    Public Property SaleList() As List(Of sp_getComm_SummSaleResult)
        Get
            Return _SaleList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummSaleResult))
            _SaleList = value
        End Set
    End Property

    Private _TransferOrders As List(Of comm_transfer_order)
    Public Property TransferOrders() As List(Of comm_transfer_order)
        Get
            Return _TransferOrders
        End Get
        Set(ByVal value As List(Of comm_transfer_order))
            _TransferOrders = value
        End Set
    End Property
    Private _emp_id As String
    Public Property emp_id() As String
        Get
            Return _emp_id
        End Get
        Set(ByVal value As String)
            _emp_id = value
        End Set
    End Property

    Private _OperationAdjustAmount As List(Of comm_operation_adjust_amount)
    Public Property OperationAdjustAmount() As List(Of comm_operation_adjust_amount)
        Get
            Return _OperationAdjustAmount
        End Get
        Set(ByVal value As List(Of comm_operation_adjust_amount))
            _OperationAdjustAmount = value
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

    Private _PRatio As comm_group_practitioner
    Public Property PRatio() As comm_group_practitioner
        Get
            Return _PRatio
        End Get
        Set(ByVal value As comm_group_practitioner)
            _PRatio = value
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

    Private _GroupMembers As List(Of comm_group_member)
    Public Property GroupMembers() As List(Of comm_group_member)
        Get
            Return _GroupMembers
        End Get
        Set(ByVal value As List(Of comm_group_member))
            _GroupMembers = value
        End Set
    End Property
    Private _PractitionerRatios As List(Of comm_group_practitioner)
    Public Property PractitionerRatios() As List(Of comm_group_practitioner)
        Get
            Return _PractitionerRatios
        End Get
        Set(ByVal value As List(Of comm_group_practitioner))
            _PractitionerRatios = value
        End Set
    End Property

    Private _bonus As Integer
    Public Property bonus() As Integer
        Get
            Return _bonus
        End Get
        Set(ByVal value As Integer)
            _bonus = value
        End Set
    End Property
    Private _performance As Integer
    Public Property performance() As Integer
        Get
            Return _performance
        End Get
        Set(ByVal value As Integer)
            _performance = value
        End Set
    End Property

    Private Sub frm店經理業績獎金計算_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs) Handles Me.PreviewKeyDown

    End Sub


    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub


    Private Sub frm店經理業績獎金計算_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        'lblManagerName.Text = emp_name
        dsClinicMembers.Rows.Clear()
        dsClinicMembers.Rows.SetCount(1)
        Dim gr = grdMember.Rows(0)
        Dim dr As UltraDataRow = gr.ListObject
        dr.SetCellValue("emp_name", emp_name)
        dr.SetCellValue("net_perf", PRatio.NetPerformance)
        gr.Cells("net_perf").Appearance.FontData.Underline = Infragistics.Win.DefaultableBoolean.True
        gr.Cells("net_perf").Appearance.Cursor = Cursors.Hand

        dr.SetCellValue("ratio", PRatio.ratio)
        dr.SetCellValue("bonus", PRatio.bonus)


        'dr.GetChildRows("member").Clear()
        'dr.GetChildRows("member").SetCount(GroupMembers.Count)
        'For i As Integer = 0 To GroupMembers.Count - 1
        '    Dim grr = gr.ChildBands("member").Rows(i)
        '    Dim drr As UltraDataRow = grr.ListObject
        '    Dim dc As comm_group_member = GroupMembers(i)
        '    Dim empId As String = dc.emp_id
        '    Dim empName As String = dc.emp_name
        '    drr.SetCellValue("emp_name", empName)
        '    Dim lst = SaleList.Where(Function(p) p.emp_id = empId).ToList

        '    Dim amt_aft_ord = lst.Sum(Function(p) p.amt_aft_ord)
        '    Dim amt_aft_item = lst.Sum(Function(p) p.amt_aft_item)
        '    Dim amt_aft_adj = lst.Sum(Function(p) p.amt_aft_adj)

        '    drr.SetCellValue("amt_aft_ord", amt_aft_ord)
        '    drr.SetCellValue("amt_aft_item", amt_aft_item)
        '    drr.SetCellValue("amt_aft_adj", amt_aft_adj)

        '    Dim transfer_amount = TransferOrders.Where(Function(p) p.emp_id = empId).Sum(Function(p) p.amount)
        '    drr.SetCellValue("amt_aft_tsf", transfer_amount)

        '    Dim op_adj = OperationAdjustAmount.Where(Function(p) p.emp_id = empId).Sum(Function(p) p.op_adj_amount)
        '    drr.SetCellValue("op_adj", op_adj)

        '    Dim balance As Integer = amt_aft_item + amt_aft_adj - transfer_amount + op_adj
        '    drr.SetCellValue("balance", balance)

        '    grr.Update()
        'Next
        gr.Update()
        gr.ExpandAll()

        dsGroupRatios.Rows.Clear()
        dsGroupRatios.Rows.SetCount(PractitionerRatios.Count)
        Dim bonus As Integer = 0
        For i As Integer = 0 To PractitionerRatios.Count - 1
            gr = grdGroupRatio.Rows(i)
            dr = gr.ListObject
            Dim dc As comm_group_practitioner = PractitionerRatios(i)
            dr.SetCellValue("amount_level", dc.AmountLevelDisplay)
            dr.SetCellValue("ratio", dc.ratio)
            If PRatio IsNot Nothing Then
                bonus = PRatio.bonus
                Dim total_perf = PRatio.NetPerformance
                If PRatio.amount_level = dc.amount_level _
                     AndAlso PRatio.operator = dc.operator Then
                    dr.SetCellValue("performance", total_perf)
                    gr.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 224, 224)
                    dr.SetCellValue("bonus", bonus)
                End If
            End If
            gr.Update()
        Next
    End Sub

    Private Sub frm店經理業績獎金計算_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub grdGroupRatio_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdGroupRatio.DoubleClickCell

    End Sub

    Public Property AnesthesiaCostList As New List(Of sp_GetCommAnesthesiaCostResult)
    Private Sub grdMember_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdMember.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "net_perf"
                Dim lst = SaleList.Where(Function(p) p.emp_id = emp_id).ToList()
                Dim frm As New frm淨業績
                frm.SaleList = lst
                frm.AnesthesiaCostList = AnesthesiaCostList
                frm.TransferOrders = TransferOrders
                frm.OperationAdjustAmount = OperationAdjustAmount.Where(Function(p) p.emp_id = emp_id).ToList
                frm.emp_id = emp_id
                frm.emp_name = emp_name
                frm.comm_year = comm_year
                frm.comm_month = comm_month
                frm.WindowState = FormWindowState.Maximized
                frm.ShowDialog(Me)
        End Select
    End Sub
End Class