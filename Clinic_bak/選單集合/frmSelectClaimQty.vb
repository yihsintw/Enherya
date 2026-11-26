Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinToolTip
Imports Infragistics.Win.UltraWinEditors
Namespace Selectors
    Public Class frmSelectClaimQty
        Private _ProdObj As prod010
        Public Property ProdObj() As prod010
            Get
                Return _ProdObj
            End Get
            Set(ByVal value As prod010)
                _ProdObj = value
            End Set
        End Property

        Private _sale_type As String
        Public Property sale_type() As String
            Get
                Return _sale_type
            End Get
            Set(ByVal value As String)
                _sale_type = value
            End Set
        End Property

        Enum enuFormMode
            Claim
            StockSearch
        End Enum
        Private _formMode As enuFormMode = enuFormMode.Claim
        Public Property FormMode() As enuFormMode
            Get
                Return _formMode
            End Get
            Set(ByVal value As enuFormMode)
                _formMode = value
            End Set
        End Property


        Private _orderObj As ord020_item
        Public Property orderObj() As ord020_item
            Get
                Return _orderObj
            End Get
            Set(ByVal value As ord020_item)
                _orderObj = value
            End Set
        End Property

        Private _dr As UltraGridRow
        Public Property gRow() As UltraGridRow
            Get
                Return _dr
            End Get
            Set(ByVal value As UltraGridRow)
                _dr = value
            End Set
        End Property

        Private Sub txtQty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQty.Click
            txtQty.SelectAll()
        End Sub

        Sub InitLaod()
            Me.Text = String.Format("{0} [{1}]", ProdObj.prod_name, ProdObj.prod_no)

            Dim SaleTypes = LookupFactory.GetSaleTypes
            Dim lst = SaleTypes.Where(Function(p) p.sale_type <> "B").ToList()
            cbxSaleType.DataSource = lst
            cbxSaleType.DisplayMember = "type_name"
            cbxSaleType.Value = "sale_type"
            cbxSaleType.Value = "S"

            orderObj = New ord020_item
            orderObj.pkey = Guid.NewGuid
            orderObj.prod_no = ProdObj.prod_no
            orderObj.prod_name = ProdObj.prod_name
            orderObj.prod_spec = ProdObj.prod_spec
            orderObj.prod_unit = ProdObj.prod_unit
            orderObj.qty = 1
            orderObj.defined_price = ProdObj.sale_price
            orderObj.unit_price = ProdObj.sale_price
            If Not ProdObj.base_sale_price.HasValue Then
                ProdObj.base_sale_price = 0
            End If
            orderObj.base_price = ProdObj.base_sale_price
            orderObj.unit_base_price = ProdObj.base_sale_price

            orderObj.system_price = ProdObj.sale_price * 1
            orderObj.sale_price = ProdObj.sale_price * 1
            orderObj.sale_base_price = ProdObj.base_sale_price * 1
            orderObj.sale_type = "S"
            orderObj.full_name = String.Format("{0}/{1}/{2}", ProdObj.root_name, ProdObj.prod_sub_cat, ProdObj.prod_name)
            orderObj.root_name = ProdObj.root_name
            orderObj.sub_cat_name = ProdObj.prod_sub_cat
        End Sub

        Private Sub frmClaimBox_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            InitLaod()

           
            txtProdNo.DataBindings.Add("Text", orderObj, "prod_no", True, DataSourceUpdateMode.OnPropertyChanged)
            txtProdName.DataBindings.Add("Text", orderObj, "prod_name", True, DataSourceUpdateMode.OnPropertyChanged)
            txtProdSpec.DataBindings.Add("Text", orderObj, "prod_spec", True, DataSourceUpdateMode.OnPropertyChanged)
            txtUnit.DataBindings.Add("Text", orderObj, "prod_unit", True, DataSourceUpdateMode.OnPropertyChanged)
            txtUnitPrice.DataBindings.Add("Text", orderObj, "unit_price", True, DataSourceUpdateMode.OnPropertyChanged)
            txtQty.DataBindings.Add("Text", orderObj, "qty", True, DataSourceUpdateMode.OnPropertyChanged)
            txtDefinedPrice.DataBindings.Add("Text", orderObj, "defined_price", True, DataSourceUpdateMode.OnPropertyChanged)
            txtBasePrice.DataBindings.Add("Text", orderObj, "unit_base_price", True, DataSourceUpdateMode.OnPropertyChanged)

            txtSaleBasePrice.DataBindings.Add("Text", orderObj, "base_price", True, DataSourceUpdateMode.OnPropertyChanged)
            txtSalePrice.DataBindings.Add("Text", orderObj, "sale_price", True, DataSourceUpdateMode.OnPropertyChanged)
            txtSystemPrice.DataBindings.Add("Text", orderObj, "system_price", True, DataSourceUpdateMode.OnPropertyChanged)

            txtComment.Text = ProdObj.comment

            cbxSaleType.DataBindings.Add("value", orderObj, "sale_type", True, DataSourceUpdateMode.OnPropertyChanged)
            UpdatePrices()

            If Not String.IsNullOrEmpty(sale_type) Then
                ' orderObj.sale_type = sale_type
                Select Case sale_type
                    Case "B"
                        cbxSaleType.ReadOnly = False
                        orderObj.unit_price = 0
                        orderObj.sale_price = 0
                        txtUnitPrice.ReadOnly = True
                        txtSalePrice.ReadOnly = True
                        orderObj.defined_price = 0
                        txtQty.Focus()
                        txtQty.SelectAll()
                End Select


            End If
            UpdatePrices()
        End Sub

        Sub AddCalFormula()
            Dim calcSettings As Infragistics.Win.UltraWinCalcManager.CalcSettings
            calcSettings = UltraCalcManager1.GetCalcSettings(txtUnitPrice)
            calcSettings.Alias = "SalePrice"
            calcSettings.PropertyName = "Text"

            calcSettings = UltraCalcManager1.GetCalcSettings(txtSaleBasePrice)
            calcSettings.Alias = "SaleTotalPrice"
            calcSettings.PropertyName = "Text"

            calcSettings = UltraCalcManager1.GetCalcSettings(txtQty)
            calcSettings.Alias = "Qty"
            calcSettings.PropertyName = "Text"

            calcSettings = UltraCalcManager1.GetCalcSettings(txtSalePrice)
            calcSettings.Alias = "DefinedPrice"
            calcSettings.PropertyName = "Text"
            'calcSettings.Formula = "[//SalePrice] * [//Qty]"
        End Sub

        Private Sub txtQty_Leave(sender As Object, e As EventArgs) Handles txtQty.Leave
            Dim intUnitPrice As Integer
            If Not Integer.TryParse(txtUnitPrice.Text, intUnitPrice) Then
                intUnitPrice = 0
            End If
            Dim intQty As Integer
            If Not Integer.TryParse(txtQty.Text, intQty) Then
                intQty = 0
            End If

            Dim intSalePrice As Integer = intUnitPrice * intQty
            orderObj.sale_price = intSalePrice
            orderObj.base_price = orderObj.unit_base_price * intQty
            orderObj.system_price = orderObj.defined_price * intQty
        End Sub

        Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
            Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Private Sub btnClaim_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClaim.Click
            'Select Case FormMode
            '    Case enuFormMode.Claim
            '        Dim inv As New Inv010
            '        inv.pkey = Guid.NewGuid
            '        inv.status = "R"
            '        inv.prod_no = gRow.GetCellValue("prod_no") & ""
            '        inv.prod_name = gRow.GetCellValue("prod_name") & ""
            '        inv.prod_spec = gRow.GetCellValue("prod_spec") & ""
            '        inv.prod_unit = gRow.GetCellValue("prod_unit") & ""
            '        inv.qty = txtQty.Text
            '        inv.create_date = DateTime.Now()
            '        inv.create_id = CurrentUser.instance.LoginInfo.emp_id

            '        inv.claim_type = cbxSaleType.Value
            '        inv.order_type = "S2" ' cbxOrderType.Value
            '    Case enuFormMode.StockSearch
            '        orderObj = New ord020_item
            '        orderObj.pkey = Guid.NewGuid
            '        orderObj.prod_no = gRow.Cells("prod_no").Text
            '        orderObj.prod_name = gRow.Cells("prod_name").Text
            '        orderObj.prod_spec = gRow.Cells("prod_spec").Text
            '        orderObj.prod_unit = gRow.Cells("prod_unit").Text
            '        orderObj.qty = txtQty.Text

            '        orderObj.sale_type = cbxSaleType.Value

            '        Dim unitPrice As Double

            '        Dim intDefinedPrice As Integer
            '        orderObj.defined_price = 0
            '        If Integer.TryParse(txtSalePrice.Text, intDefinedPrice) Then orderObj.defined_price = intDefinedPrice

            '        orderObj.unit_price = unitPrice
            '        orderObj.img_id = gRow.GetCellValue("img_id") & ""
            '        DialogResult = Windows.Forms.DialogResult.OK
            'End Select
            If orderObj.sale_type = "S" AndAlso orderObj.sale_price = 0 Then
                MessageBox.Show("此項貝銷售類型為[銷售],其銷售金額不得為 0")
                Exit Sub
            End If
            orderObj.discount = orderObj.system_price - orderObj.sale_price
            If orderObj.discount < 0 Then
                orderObj.discount = 0
            End If
            DialogResult = Windows.Forms.DialogResult.OK


        End Sub

        Private Sub btnImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim img_id As String = gRow.GetCellValue("img_id")

            Dim frm As New ViewImage()
            frm.ImageObj = image_repository.GetImage_Repository(img_id)
            frm.ShowDialog(Me)
        End Sub

        Private Sub cbxClaimType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxSaleType.ValueChanged
            'If cbxClaimType.Value = "銷售" Then
            '    cbxOrderType.Value = "S2"
            'Else
            '    cbxOrderType.Value = "N1"
            'End If
        End Sub

        Private Sub cbxSaleType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxSaleType.SelectionChangeCommitted
            UpdatePrices()
        End Sub

        Private Sub txtPriceStaff_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUnitPrice.Enter
            CType(sender, UltraTextEditor).Focus()
            CType(sender, UltraTextEditor).SelectAll()

        End Sub

        Sub UpdatePrices()
            Dim strSaleType As String = cbxSaleType.Value
            Select Case strSaleType
                Case "P", "F"
                    orderObj.unit_price = 0
                    orderObj.sale_price = 0
                    txtUnitPrice.ReadOnly = True
                    txtSalePrice.ReadOnly = True
                Case Else
                    orderObj.unit_price = orderObj.defined_price
                    orderObj.sale_price = orderObj.defined_price * orderObj.qty
                    txtUnitPrice.ReadOnly = False
                    txtSalePrice.ReadOnly = False
            End Select
        End Sub

        Private Sub txtUnitPrice_Leave(sender As Object, e As EventArgs) Handles txtUnitPrice.Leave
            Dim intUnitPrice As Integer
            If Not Integer.TryParse(txtUnitPrice.Text, intUnitPrice) Then
                intUnitPrice = 0
            End If
            Dim intQty As Integer
            If Not Integer.TryParse(txtQty.Text, intQty) Then
                intQty = 0
            End If

            Dim intSalePrice As Integer = intUnitPrice * intQty
            orderObj.sale_price = intSalePrice
            orderObj.base_price = orderObj.unit_base_price * intQty
            orderObj.system_price = orderObj.defined_price * intQty
        End Sub

        Private Sub txtUnitPrice_TextChanged(sender As Object, e As EventArgs) Handles txtUnitPrice.TextChanged
            
        End Sub

        Private Sub txtSalePrice_Leave(sender As Object, e As EventArgs) Handles txtSalePrice.Leave
            Dim intSalePrice As Integer
            If Not Integer.TryParse(txtSalePrice.Text, intSalePrice) Then
                intSalePrice = 0
            End If

            Dim intQty As Integer
            If Not Integer.TryParse(txtQty.Text, intQty) Then
                intQty = 0
            End If

            Dim intUnitPrice As Integer
            If intQty > 0 Then
                intUnitPrice = Math.Round(intSalePrice / intQty, 0)
            Else
                intUnitPrice = 0
            End If
            orderObj.unit_price = intUnitPrice
        End Sub

        Private Sub txtUnitPrice_ValueChanged(sender As Object, e As EventArgs) Handles txtUnitPrice.ValueChanged
            
        End Sub
    End Class

End Namespace