Imports BeautyBase.Factory

Namespace Selectors
    Public Class frmOrderListSelectors

        Private _order_list As List(Of ord010)
        Public Property OrderList() As List(Of ord010)
            Get
                Return _order_list
            End Get
            Set(ByVal value As List(Of ord010))
                _order_list = value
            End Set
        End Property

        Private Sub frmOrderListSelectors_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LoadGrid()
        End Sub

        Sub LoadGrid()
            If OrderList Is Nothing Then
                OrderList = New List(Of ord010)
            End If

            dsOrder.Rows.SetCount(OrderList.Count)
            For i As Integer = 0 To OrderList.Count - 1
                Dim gr As UltraGridRow = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = OrderList(i)
                dr.Tag = OrderList(i)

                gr.Cells("order_num").Value = OrderList(i).order_num
                gr.Cells("order_date").Value = OrderList(i).create_date.ToString("yyyy/MM/dd")
                gr.Cells("cust_name").Value = OrderList(i).cust_name
                gr.Cells("create_name").Value = OrderList(i).create_name
                gr.Update()
            Next
        End Sub

        Private _ReturnOrder As ord010
        Public Property ReturnOrder() As ord010
            Get
                Return _ReturnOrder
            End Get
            Set(ByVal value As ord010)
                _ReturnOrder = value
            End Set
        End Property

        Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
            ReturnOrder = e.Row.Tag
            DialogResult = Windows.Forms.DialogResult.OK
        End Sub
    End Class
End Namespace