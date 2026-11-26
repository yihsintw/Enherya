Public Class frm遞延加項明細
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
    Private _comm_month As Integer
    Public Property comm_month() As Integer
        Get
            Return _comm_month
        End Get
        Set(ByVal value As Integer)
            _comm_month = value
        End Set
    End Property
    Private _saleList As List(Of sp_getComm_SummSaleResult)
    Public Property SaleList() As List(Of sp_getComm_SummSaleResult)
        Get
            Return _saleList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummSaleResult))
            _saleList = value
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
    Private _OperationAdjustAmount As List(Of comm_operation_adjust_amount)
    Public Property OperationAdjustAmount() As List(Of comm_operation_adjust_amount)
        Get
            Return _OperationAdjustAmount
        End Get
        Set(ByVal value As List(Of comm_operation_adjust_amount))
            _OperationAdjustAmount = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub
    Private _CashList As List(Of sp_getComm_SummCashResult)
    Public Property CashList() As List(Of sp_getComm_SummCashResult)
        Get
            Return _CashList
        End Get
        Set(ByVal value As List(Of sp_getComm_SummCashResult))
            _CashList = value
        End Set
    End Property

    Public Property EmpName As String

    Public Property RecordItemList As List(Of sp_GetRecordItemsResult)

    Private Sub frm淨業績_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Sub LoadData()
        lblEmpName.Text = EmpName
        dsBonus.Rows.Clear()
        dsBonus.Rows.SetCount(RecordItemList.Count)

        For i As Integer = 0 To RecordItemList.Count - 1
            Dim dc As sp_GetRecordItemsResult = RecordItemList(i)

            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            dr.SetCellValue("OrderNum", dc.OrderNum)
            dr.SetCellValue("heal_detail_no", dc.heal_detail_no)
            dr.SetCellValue("ItemName", dc.ItemName)

            dr.SetCellValue("TotalUseQty", dc.TotalUseQty)
            dr.SetCellValue("TotalUsedQty", dc.TotalUsedQty)
            dr.SetCellValue("MonthUsedQty", dc.MonthUsedQty)
            dr.SetCellValue("UnitBonus", dc.UnitBonus)
            dr.SetCellValue("MonthPlusBonus", dc.MonthPlusBonus)

            dr.SetCellValue("OriginalEmpName", dc.OriginalEmpName)

            dr.SetCellValue("ReportYear", dc.ReportYear)
            dr.SetCellValue("ReportMonth", dc.ReportMonth)

            gr.Update()
        Next

    End Sub

    Private Sub frm淨業績_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class