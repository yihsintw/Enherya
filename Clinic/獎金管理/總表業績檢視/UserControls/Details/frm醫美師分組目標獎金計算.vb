Public Class frm醫美師分組目標獎金計算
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

    Private _Groups As List(Of comm_group)
    Public Property Groups() As List(Of comm_group)
        Get
            Return _Groups
        End Get
        Set(ByVal value As List(Of comm_group))
            _Groups = value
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
        dsClinicMembers.Rows.SetCount(Groups.Count)
        Dim group_count = Groups.Count
        Dim group_ratio As Double = 0
        Dim target_perf As Integer = 0
        Dim personal_target_perf As Integer = 0
        Select Case group_count
            Case 2
                target_perf = 400
                group_ratio = 0.3
                personal_target_perf = 50
            Case 3
                target_perf = 300
                group_ratio = 0.3
                personal_target_perf = 50
        End Select
        grdMember.Rows.Band.Columns("group_bonus").Header.Caption = String.Format("整組獎金({0}%)", group_ratio)
        grdMember.Rows.Band.Columns("winner_count").Header.Caption = String.Format("達{0}萬人數", personal_target_perf)
        group_ratio = group_ratio / 100
        personal_target_perf = personal_target_perf * 10000
        target_perf = target_perf * 10000

        For i As Integer = 0 To Groups.Count - 1
            Dim gr = grdMember.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim grp As comm_group = Groups(i)
            Dim pkey_group = grp.pkey_group

            gr.Tag = grp
            dr.Tag = grp
            Dim consultantGroup = GroupMembers.Where(Function(p) p.pkey_group = pkey_group).ToList()
            dr.SetCellValue("group_name", grp.group_name)
            Dim 分組收款分配分攤後 As Integer = Get分組收款分配(consultantGroup)
            dr.SetCellValue("amt_aft_ord", 分組收款分配分攤後)

            dr.SetCellValue("target_perf", target_perf)

            Dim 分組認列業績 As Integer = Get分組認列業績(consultantGroup)
            dr.SetCellValue("net_perf", 分組認列業績)

            Dim bonus As Integer = 0
            If 分組收款分配分攤後 >= target_perf Then
                bonus = Math.Round(分組認列業績 * group_ratio, 0)
                dr.SetCellValue("group_bonus", bonus)
            Else
                dr.SetCellValue("group_bonus", bonus)
            End If

            Dim winners = Get分組達標人員(consultantGroup, personal_target_perf)
            dr.SetCellValue("winner_count", winners.Count)
            dr.SetCellValue("winner", String.Join("/", winners.Select(Function(p) p.descr).ToList()))

            Dim person_bonus As Integer = 0
            If winners.Count > 0 Then
                person_bonus = Math.Round(bonus / winners.Count, 0)
            End If
            dr.SetCellValue("bonus", person_bonus)

            dr.GetChildRows("member").Clear()
            dr.GetChildRows("member").SetCount(consultantGroup.Count)
            For j As Integer = 0 To consultantGroup.Count - 1
                Dim mem = consultantGroup(j)
                Dim empName As String = String.Format("{0}({1})", mem.emp_name, mem.position)
                Dim empId As String = mem.emp_id
                Dim grr = gr.ChildBands("member").Rows(j)
                Dim drr As UltraDataRow = grr.ListObject
                drr.SetCellValue("emp_name", empName)
                Dim amt_aft_ord = SaleList.Where(Function(p) p.emp_id = empId).Sum(Function(p) p.amt_aft_ord)
                Dim amt_aft_item = SaleList.Where(Function(p) p.emp_id = empId).Sum(Function(p) p.amt_aft_item)
                drr.SetCellValue("amt_aft_ord", amt_aft_ord)
                drr.SetCellValue("amt_aft_item", amt_aft_item)
                Dim is_goal As Boolean = False
                If amt_aft_ord >= personal_target_perf AndAlso mem.position.Contains("醫美師") Then
                    is_goal = True
                End If
                drr.SetCellValue("is_goal", is_goal)
                grr.Update()
            Next
            gr.ExpandAll()
            gr.Update()
        Next
    End Sub

    Function Get分組達標人員(Consultantgroup As List(Of comm_group_member), target_perf As Integer) As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        For Each item In Consultantgroup
            Dim emp_id As String = item.emp_id
            Dim shared_payment = SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
            If shared_payment >= target_perf _
                 AndAlso item.position.Contains("醫美師") Then
                retVal.Add(New LookupString With {.code = item.emp_id, .descr = item.emp_name})
            End If
        Next
        Return retVal
    End Function

    Function Get分組認列業績(lst As List(Of comm_group_member)) As Integer
        Dim retVal As Integer = 0
        For Each item In lst
            Dim emp_id As String = item.emp_id
            retVal += SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_item)
        Next
        Return retVal
    End Function

    Function Get分組收款分配(lst As List(Of comm_group_member)) As Integer
        Dim retVal As Integer = 0
        For Each item In lst
            Dim emp_id As String = item.emp_id
            retVal += SaleList.Where(Function(p) p.emp_id = emp_id).Sum(Function(p) p.amt_aft_ord)
        Next
        Return retVal
    End Function
    Private Sub frm店經理業績獎金計算_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub grdGroupRatio_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs)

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