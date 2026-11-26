Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource
Namespace Selectors
    Public Class frmSelectSaleItems

        Enum enuSearchType
            All
            BodyItems
        End Enum

        Enum enuPriceMode
            Member
            Nonmember
            Staff
        End Enum

        Private _sale_type As String
        Public Property sale_type() As String
            Get
                Return _sale_type
            End Get
            Set(ByVal value As String)
                _sale_type = value
            End Set
        End Property

        Private _searchType As enuSearchType = enuSearchType.All
        Public Property SearchType() As enuSearchType
            Get
                Return _searchType
            End Get
            Set(ByVal value As enuSearchType)
                _searchType = value
            End Set
        End Property

        Private _priceMode As enuPriceMode = enuPriceMode.Member
        Public Property PriceMode() As enuPriceMode
            Get
                Return _priceMode
            End Get
            Set(ByVal value As enuPriceMode)
                _priceMode = value
            End Set
        End Property
        Private _orderobj As ord020_item
        Public Property orderObj() As ord020_item
            Get
                Return _orderobj
            End Get
            Set(ByVal value As ord020_item)
                _orderobj = value
            End Set
        End Property

        Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key
                Case "mnuClose"
                    Me.Close()
                Case "mnuConfirm"
                    UltraGrid1.UpdateMode = UpdateMode.OnCellChangeOrLostFocus
                    Dim intEmptyRealStock As Integer = 0
                    For Each dr As UltraGridRow In UltraGrid1.Rows
                        If dr.GetCellValue("real_stock") Is DBNull.Value Then
                            intEmptyRealStock += 1
                        End If
                    Next

                    If intEmptyRealStock > 0 Then
                        MessageBox.Show(String.Format("共 {0} 尚未設定實際庫存", intEmptyRealStock.ToString()), "系統提示", MessageBoxButtons.OK)
                        Exit Sub
                    End If


                    Dim invList As New List(Of inv_closed)
                    Dim invObj As inv_closed
                    Dim pkey As Guid = Guid.NewGuid

                    Dim rs As ReturnStatus = InvFactory.CreateClosedDate(pkey)
                    If rs.IsSuccess Then
                        Dim closed_date As String = rs.message
                        For Each item As UltraGridRow In UltraGrid1.Rows
                            invObj = New inv_closed
                            With invObj
                                .pkey = item.GetCellValue("pkey")
                                .pkey_closed_date = pkey
                                .prod_no = item.GetCellValue("prod_no")
                                .prod_name = item.GetCellValue("prod_name")
                                .prod_spec = item.GetCellValue("prod_spec")
                                .prod_unit = item.GetCellValue("prod_unit")
                                .qty_closed = item.GetCellValue("qty_closed")
                                .qty_add = item.GetCellValue("qty_add")
                                .qty_remove = item.GetCellValue("qty_remove")
                                .pkey_cat = item.GetCellValue("pkey_cat")
                                '.bias = item.GetCellValue("real_stock") - item.GetCellValue("in_stock")
                                .bias = item.GetCellValue("bias")
                                .real_stock = item.GetCellValue("real_stock")
                            End With
                            invList.Add(invObj)
                        Next

                        rs = InvFactory.InsertInv_Closed(invList)
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("盤點結算確認")
                            'Dim lst As List(Of LookupString) = cbxCloseDate.DataSource
                            'lst.Add(New LookupString With {.descr = closed_date, .code = pkey})
                            InitLoad()
                        Else
                            InvFactory.DeleteClosedDate(pkey)
                            Factory.ShowBalloonTip("新增盤點明細失敗", "新增失敗")
                        End If
                    Else
                        Factory.ShowBalloonTip("新增盤點日期失敗", "新增失敗")
                    End If
            End Select
        End Sub

        Private Sub frmInvAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            InitLoad()
        End Sub

        Sub InitLoad()
            '取得分類清單
            Dim qryCat = SupFactory.GetProdSubCategories()

            Dim lookupObj As New List(Of LookupString)
            For Each item In qryCat
                lookupObj.Add(New LookupString() With {.code = item.pkey_sub_cat, .descr = item.prod_sub_cat})
            Next
            lookupObj.Insert(0, New LookupString() With {.descr = "全部", .code = Guid.Empty})
            cbxCat.DataSource = lookupObj
            cbxCat.DisplayMember = "descr"
            cbxCat.ValueMember = "code"
            cbxCat.SelectedIndex = 0

            'invObj = InvFactory.GetInvRetrieving
            'LoadData()
        End Sub

        Private _SaleItemList As List(Of prod010)
        Public Property SaleItemList() As List(Of prod010)
            Get
                Return _SaleItemList
            End Get
            Set(ByVal value As List(Of prod010))
                _SaleItemList = value
            End Set
        End Property

        Sub LoadData()
            Dim prodName As String = txtProdName.Text
            Dim prodSpec As String = txtProdSpec.Text
            If SaleItemList Is Nothing Then
                SaleItemList = InvFactory.GetSaleItems
            End If
            Dim pkey As Guid = cbxCat.Value
            Dim qry = SaleItemList.Where(Function(p) (pkey = Guid.Empty OrElse (p.pkey_sub_cat.HasValue AndAlso p.pkey_sub_cat = pkey)) _
                                       AndAlso (String.IsNullOrEmpty(prodName) OrElse (p.prod_name & "").ToLower().Contains((prodName & "").ToLower())) _
                                       AndAlso (String.IsNullOrEmpty(prodSpec) OrElse (p.prod_spec & "").ToLower().Contains((prodSpec & "").ToLower())) _
                                                                              ).ToList

            UltraDataSource1.Rows.SetCount(qry.Count)

            For i As Integer = 0 To qry.Count - 1
                Dim gr = UltraGrid1.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = qry(i)
                dr.Tag = qry(i)
                With UltraDataSource1.Rows(i)
                    .SetCellValue("prod_no", qry(i).prod_no)
                    .SetCellValue("prod_name", qry(i).prod_name)
                    .SetCellValue("prod_spec", qry(i).prod_spec)
                    .SetCellValue("prod_unit", qry(i).prod_unit)

                    .SetCellValue("sale_price", qry(i).sale_price)
                    .SetCellValue("Sub_Cat", qry(i).prod_sub_cat)
                    .SetCellValue("Root_Cat", qry(i).root_name)
                    .SetCellValue("base_price", qry(i).base_sale_price)
                End With
                gr.Update()
            Next



        End Sub

        Private Sub cbxCat_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCat.ValueChanged
            LoadData()
        End Sub

        Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
            LoadData()
        End Sub

        Private Sub txtProdName_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProdName.KeyDown
            If e.KeyCode = Keys.Enter Then
                btnFind.PerformClick()
            End If
        End Sub

        Private Sub txtProdSpec_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProdSpec.KeyDown
            If e.KeyCode = Keys.Enter Then
                btnFind.PerformClick()
            End If
        End Sub

        Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.AfterCellUpdate
            Select Case e.Cell.Column.Key
                Case "qty_add", "qty_remove", "qty_shared"
                    If e.Cell.Value <= 0 Then
                        e.Cell.Activation = Activation.Disabled
                    Else
                        e.Cell.Activation = Activation.ActivateOnly
                    End If
            End Select

        End Sub

        Dim NoClaimWindow As Boolean = False
        Private _ProdObj As prod010
        Public Property ProdObj() As prod010
            Get
                Return _ProdObj
            End Get
            Set(ByVal value As prod010)
                _ProdObj = value
            End Set
        End Property

        Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.ClickCellButton
            Dim prod_no As String = e.Cell.Row.GetCellValue("prod_no")
            Select Case e.Cell.Column.Key
                Case "btnClaim"
                    ProdObj = e.Cell.Row.Tag
                    If NoClaimWindow = True Then
                        DialogResult = Windows.Forms.DialogResult.OK
                        Exit Sub
                    End If
                    Dim frm As New frmSelectClaimQty
                    frm.ProdObj = ProdObj
                    frm.sale_type = sale_type

                    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                        orderObj = frm.orderObj
                        DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        DialogResult = Windows.Forms.DialogResult.Cancel
                    End If
                    frm.Dispose()
            End Select
        End Sub


        Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) 
            Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.

        End Sub

        Public Sub New(NoClaimWin As Boolean)
            Me.New()
            NoClaimWindow = NoClaimWin
        End Sub

        Private Sub frmSelectSaleItems_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
            Select Case e.KeyCode
                Case Keys.Escape
                    Me.Close()
            End Select
        End Sub
    End Class
End Namespace