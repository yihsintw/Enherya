Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinToolTip
Imports Infragistics.Win.UltraWinEditors

Public Class frmClaimBox
    Enum enuPriceMode
        Member
        Nonmember
        Staff
        PR
    End Enum

    Private _priceMode As enuPriceMode = enuPriceMode.Member
    Public Property PriceMode() As enuPriceMode
        Get
            Return _priceMode
        End Get
        Set(ByVal value As enuPriceMode)
            _priceMode = value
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

    Private Sub frmClaimBox_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim dc As sp_get_inv_list_v1Result = gRow.Tag
        Me.Text = String.Format("領貨單 [{0}]", gRow.GetCellValue("prod_no"))
        txtProdNo.Text = dc.prod_no ' gRow.GetCellValue("prod_no")
        txtProdName.Text = dc.prod_name ' gRow.GetCellValue("prod_name") & ""
        txtProdSpec.Text = dc.prod_spec ' gRow.GetCellValue("prod_spec") & ""
        txtUnit.Text = dc.prod_unit ' gRow.GetCellValue("prod_unit") & ""
        txtInStock.Text = dc.qty_instock '.qty_stock ' gRow.Cells("qty_closed").Value

        txtQty.Text = 1
        'cbxClaimType.Value = "S"

        'If PriceMode = enuPriceMode.Staff Then
        '    pnlStaffPrice.Visible = True
        'Else
        '    pnlStaffPrice.Visible = False
        'End If


        txtComment.Text = gRow.GetCellValue("comment") & ""

        orderObj = Nothing
        If Not String.IsNullOrEmpty(gRow.GetCellValue("img_id") & "") Then
            btnImage.Visible = True
        Else
            btnImage.Visible = False
        End If

        UltraToolTipManager1.SetUltraToolTip(btnImage, New UltraToolTipInfo With {.ToolTipText = "檢示產品圖示"})

        'Dim intSalePrice As Integer = 0, intPriceNon As Integer = 0, intPriceStaff As Integer = 0
        'Dim intQty As Integer = 1
        'Integer.TryParse(gRow.GetCellValue("sale_price"), intSalePrice)
        'Integer.TryParse(gRow.GetCellValue("price_non"), intPriceNon)
        'Integer.TryParse(gRow.GetCellValue("price_staff"), intPriceStaff)

        'Select Case PriceMode
        '    Case enuPriceMode.Member
        '        txtSaleTotalPrice.Text = intQty * intSalePrice
        '    Case enuPriceMode.Nonmember
        '        txtSaleTotalPrice.Text = intQty * intPriceNon
        '    Case enuPriceMode.Staff
        '        txtSaleTotalPrice.Text = intQty * intPriceStaff
        '    Case Else
        'End Select

        UpdatePrices()
        AddCalFormula()
    End Sub

    Sub AddCalFormula()
        Dim calcSettings As Infragistics.Win.UltraWinCalcManager.CalcSettings
        calcSettings = UltraCalcManager1.GetCalcSettings(txtQty)
        calcSettings.Alias = "Qty"
        calcSettings.PropertyName = "Text"

    End Sub

    Private Sub txtQty_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQty.ValueChanged
        Dim qty As Integer
        If Integer.TryParse(txtQty.Text, qty) Then
            Dim in_stock As Integer = gRow.GetCellValue("in_stock")
            If qty > in_stock Then
                txtQty.Value = 1
                MessageBox.Show(String.Format("領出數量[{0}] 不可大於目前庫存數量 [{1}]", qty.ToString(), in_stock.ToString()), "系統提示")
                Exit Sub
            End If
        End If
        UpdatePrices()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnClaim_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClaim.Click
        Select Case FormMode
            Case enuFormMode.Claim
                Dim instock As Integer = txtInStock.Text
                Dim intQty As Integer
                If Not Integer.TryParse(txtQty.Text, intQty) Then
                    MessageBox.Show("必須填寫數值", "系統提示", MessageBoxButtons.OK)
                    txtQty.Focus()
                    Exit Sub
                ElseIf intQty > instock Then
                    MessageBox.Show(String.Format("目前領取數量[{0}] 不得超過電腦庫存[{1}]", intQty, instock), "系統提示", MessageBoxButtons.OK)
                    txtQty.Focus()
                    Exit Sub
                End If

                Dim inv As New Inv010
                inv.pkey = Guid.NewGuid
                inv.status = "R"
                inv.prod_no = gRow.GetCellValue("prod_no") & ""
                inv.prod_name = gRow.GetCellValue("prod_name") & ""
                inv.prod_spec = gRow.GetCellValue("prod_spec") & ""
                inv.prod_unit = gRow.GetCellValue("prod_unit") & ""
                inv.qty = intQty
                inv.create_date = DateTime.Now()
                inv.create_id = CurrentUser.instance.LoginInfo.emp_id
                inv.comment = "(領貨:保養品/消耗品) " & txtMemo.Text & ""
                inv.claim_type = "" 'cbxClaimType.Value
                inv.order_type = "S2" ' cbxOrderType.Value

                Dim rs As ReturnStatus = InvFactory.RetrieveItems(inv)
                If rs.IsSuccess Then
                    'If chkShared.Checked Then
                    '    Dim invShared As New inv_shared_item
                    '    invShared.pkey = Guid.NewGuid
                    '    invShared.prod_no = inv.prod_no
                    '    invShared.prod_name = inv.prod_name
                    '    invShared.prod_spec = inv.prod_spec
                    '    invShared.prod_unit = inv.prod_unit
                    '    invShared.qty = inv.qty
                    '    invShared.is_closed = False
                    '    invShared.create_date = DateTime.Now()
                    '    invShared.create_id = CurrentUser.instance.LoginInfo.emp_id
                    '    invShared.pkey_inv = inv.pkey
                    '    invShared.comment = "領料"
                    '    rs = InvFactory.AddSharedItems(invShared)
                    '    If Not rs.IsSuccess Then
                    '        InvFactory.DeleteInv010(inv)
                    '        Factory.ShowBalloonTip("新增公用產品存取失敗" & vbCrLf & "原因:" & rs.message, "新增公用產品失敗")
                    '        Exit Sub
                    '    End If
                    'End If
                    Factory.ShowBalloonTip(String.Format("{0} [{1}] 已領出" & vbCrLf & "領出數量: {2}", inv.prod_name, inv.prod_no, inv.qty))
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                Else
                    Factory.ShowBalloonTip("領料存取失敗" & vbCrLf & "原因:" & rs.message, "更新失敗")
                End If
            Case enuFormMode.StockSearch
                orderObj = New ord020_item
                orderObj.pkey = Guid.NewGuid
                orderObj.prod_no = gRow.Cells("prod_no").Text
                orderObj.prod_name = gRow.Cells("prod_name").Text
                orderObj.prod_spec = gRow.Cells("prod_spec").Text
                orderObj.prod_unit = gRow.Cells("prod_unit").Text
                orderObj.qty = txtQty.Text

                'orderObj.sale_type = cbxClaimType.Value

                'Dim intDefinedPrice As Integer
                orderObj.defined_price = 0

                orderObj.img_id = gRow.GetCellValue("img_id") & ""
                DialogResult = Windows.Forms.DialogResult.OK
        End Select


    End Sub

    Private Sub btnImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImage.Click
        Dim img_id As String = gRow.GetCellValue("img_id")

        Dim frm As New ViewImage()
        frm.ImageObj = image_repository.GetImage_Repository(img_id)
        frm.ShowDialog(Me)
    End Sub

    Private Sub cbxClaimType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If cbxClaimType.Value = "銷售" Then
        '    cbxOrderType.Value = "S2"
        'Else
        '    cbxOrderType.Value = "N1"
        'End If
    End Sub

    Private Sub cbxClaimType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        UpdatePrices()
    End Sub

    Private Sub txtPriceStaff_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CType(sender, UltraTextEditor).Focus()
        CType(sender, UltraTextEditor).SelectAll()

    End Sub

    Private Sub cbxPriceType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        UpdatePrices()
    End Sub

    Sub UpdatePrices()
        Dim intSalePrice As Integer = 0, intPriceNon As Integer = 0, intPriceStaff As Integer = 0
        Dim intQty As Integer
        Integer.TryParse(txtQty.Text, intQty)
    End Sub

    Private Sub txtSalePrice_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        UpdatePrices()
    End Sub

    Private Sub txtPriceNon_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        UpdatePrices()
    End Sub

    Private Sub txtPriceStaff_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        UpdatePrices()
    End Sub
End Class