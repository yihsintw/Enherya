Imports BeautyDAL
Imports BeautyBase
Imports BeautyBase.Factory
Imports System.ComponentModel

Public Class ucViewHealDetail
    'Dim pbxImage As New ImageRepository.ucImageViewerOnly

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Sub UpdateScreen(ByVal dataobj As Object)
        If dataobj Is Nothing Then
            dataobj = New Object
        End If
        bsData.DataSource = dataobj
        lblItemName.DataBindings.Add("text", bsData, "detail_full_name")
        txtDescription.DataBindings.Add("text", bsData, "description")
        txtInstruction.DataBindings.Add("text", bsData, "instruction")
    End Sub

    Sub LoadData(ByVal dataobj As Object)
        txtUnit.DataBindings.Clear()

        txtDescription.DataBindings.Clear()
        txtInstruction.DataBindings.Clear()
        lblItemName.DataBindings.Clear()
        txtUnitPrice.DataBindings.Clear()
        txtPackPrice.DataBindings.Clear()
        txtBaseUnitPrice.DataBindings.Clear()
        txtBasePackPrice.DataBindings.Clear()

        bsData.DataSource = dataobj

        lblItemName.DataBindings.Add("text", bsData, "detail_full_name")
        txtDescription.DataBindings.Add("value", bsData, "description")
        txtInstruction.DataBindings.Add("value", bsData, "instruction")

        Dim special_rate As Double? = 1
        Dim unit_price As Integer? = CType(bsData.Current, heal_detail).unit_price
        CType(bsData.Current, heal_detail).revised_unit_price = unit_price
        If CurrentCustomer.instance.HasCustomerInfo Then
            If CurrentCustomer.instance.CustInfo.instance.special_guest Then
                special_rate = CurrentCustomer.instance.CustInfo.instance.special_sale_rate
                If Not special_rate.HasValue Then
                    special_rate = 1
                End If
            End If
        End If
        If unit_price.HasValue Then
            CType(bsData.Current, heal_detail).revised_unit_price = unit_price.Value * special_rate
        End If

        txtUnitPrice.DataBindings.Add("value", bsData, "revised_unit_price", True, DataSourceUpdateMode.OnValidation, 0)
        txtPackPrice.DataBindings.Add("value", bsData, "pack_price", True, DataSourceUpdateMode.OnValidation, 0)
        txtUnit.DataBindings.Add("value", bsData, "unit", True, DataSourceUpdateMode.OnPropertyChanged)
        txtBaseUnitPrice.DataBindings.Add("value", bsData, "base_unit_price", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        txtBasePackPrice.DataBindings.Add("value", bsData, "base_pack_price", True, DataSourceUpdateMode.OnPropertyChanged, 0)

        txtDiscount.Value = 0
        txtAdditionalItems.Value = String.Empty

        cboSaleType.Value = "S"
        cboSaleType.ReadOnly = False
        If bsData.Count > 0 Then
            If bsData(0).pack_price Is Nothing Then
                If cbxMethod.Value <> "S" Then
                    cbxMethod.Value = "S"
                Else
                    cbxMethod_ValueChanged(cbxMethod, New EventArgs)
                End If
            Else
                If cbxMethod.Value <> "P" Then
                    cbxMethod.Value = "P"
                Else
                    cbxMethod_ValueChanged(cbxMethod, New EventArgs)
                End If
            End If

            cboSaleType.ReadOnly = False
            If bsData(0).GetType() Is GetType(heal_detail) Then
                Dim itm As heal_detail = bsData(0)
                If itm.event_combo AndAlso itm.event_combo_count > 0 Then
                    cboSaleType.Value = "B"
                    cboSaleType.ReadOnly = True
                Else
                    cboSaleType.Value = "S"
                End If
            End If
        End If
        Dim detailData As heal_detail = CType(bsData.DataSource, BeautyDAL.heal_detail)
        lblItemName.Text = String.Format("{0}::{1}", detailData.full_name, detailData.heal_detail_no)
    End Sub
    Private Sub ucViewHealDetail_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'LoadInit()
    End Sub

    Public SaleMethods As List(Of sys_sale_method)
    Public SaleTypes As List(Of sys_sale_type)

    Sub LoadInit()
        'Dim lookuplst = BeautyBase.LookupFactory.GetSale_Methods
        'If lookuplst Is Nothing Then
        '    lookuplst = New Object
        'End If
        cbxMethod.DataSource = SaleMethods
        cbxMethod.DisplayMember = "method_description"
        cbxMethod.ValueMember = "method_code"

        ' Dim SaleTypes = LookupFactory.GetSaleTypes
        Dim lst = SaleTypes.ToList()
        If bsData IsNot Nothing AndAlso bsData.Count > 0 Then
            Dim itm As heal_detail = bsData(0)
            If Not itm.event_combo Then
                lst = lst.Where(Function(p) p.sale_type <> "B").ToList
            End If
        End If
        cboSaleType.DataSource = lst
        cboSaleType.DisplayMember = "type_name"
        cboSaleType.ValueMember = "sale_type"
        cboSaleType.Value = "S"
    End Sub

    Private Sub cbxMethod_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxMethod.ValueChanged
        If cbxMethod.SelectedIndex > -1 Then
            Dim dataObj As BeautyDAL.heal_detail = CType(bsData.DataSource, BeautyDAL.heal_detail)
            'Select Case cbxMethod.Value
            '    Case "P"
            '        If dataObj.pack_qty.HasValue Then
            '            txtUnitCount.Text = dataObj.pack_qty
            '        Else
            '            txtUnitCount.Text = 1
            '        End If
            '        txtUnitCount.ReadOnly = False
            '        txtUnitCount.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
            '    Case "S"
            '        txtUnitCount.Text = 1
            '        txtUnitCount.ReadOnly = True
            '        txtUnitCount.Appearance.BackColor = Drawing.Color.FromArgb(255, 225, 225, 225)
            'End Select
            If txtQty.Value <> 1 Then
                txtQty.Value = 1
            Else
                Recalculate()
            End If
        End If
    End Sub

    Sub Recalculate()
        Dim strMethod As String
        If cbxMethod.SelectedIndex > -1 Then
            strMethod = cbxMethod.Value
        Else
            strMethod = "P"
        End If
        Dim intQty As Integer, intUnitQty As Integer
        Integer.TryParse(txtQty.Value, intQty)
        Integer.TryParse(txtUnitCount.Text, intUnitQty)
        Dim intBaseUnitPrice As Integer = 0
        Integer.TryParse(txtBaseUnitPrice.Text, intBaseUnitPrice)
        Dim intBasePackPrice As Integer = 0
        Integer.TryParse(txtBasePackPrice.Text, intBasePackPrice)
        Dim intBasePrice As Integer = 0
        'Dim intSaleCount As Integer = 0
        'Integer.TryParse(txtUnit.Text, intSaleCount)
        'txtSaleCount.Text = intQty * intUnitQty
        Dim intDefinedPrice As Integer = 0
        Dim intUnitPrice As Integer, intPackPrice As Integer
        Integer.TryParse(txtUnitPrice.Text, intUnitPrice)
        Integer.TryParse(txtPackPrice.Text, intPackPrice)
        Select Case strMethod
            Case "P"
                intDefinedPrice = intPackPrice * intQty
                If intBasePackPrice > 0 Then
                    intBasePrice = intBasePackPrice * intQty
                Else
                    'intBasePackPrice = intBaseUnitPrice * intSaleCount
                End If

            Case "S"
                intDefinedPrice = intUnitPrice * intQty
                intBasePrice = intBaseUnitPrice * intQty
        End Select
        txtDefinedPrice.Text = intDefinedPrice
        txtDefinedPrice.Tag = intDefinedPrice

        Dim intDiscount As Integer
        Integer.TryParse(txtDiscount.Text, intDiscount)
        Dim saleType = cboSaleType.Value
        Select Case saleType
            Case "F", "P"
                intDiscount = intDefinedPrice
                txtDiscount.Text = intDiscount
        End Select
        Dim intSalePrice = intDefinedPrice - intDiscount
        txtSalePrice.Value = intSalePrice
        txtSalePrice.Tag = intSalePrice

        txtBasePrice.Text = intBasePrice
        txtBasePrice.Tag = intBasePackPrice
    End Sub

    Private Sub txtQty_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQty.ValueChanged
        Recalculate()
    End Sub

    Private Sub txtDiscount_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDiscount.ValueChanged
        Dim intDiscount As Integer
        Integer.TryParse(txtDiscount.Value, intDiscount)
        Dim intSalePrice As Integer
        Integer.TryParse(txtDefinedPrice.Value, intSalePrice)
        txtSalePrice.Value = intSalePrice - intDiscount
        txtSalePrice.Tag = txtSalePrice.Value
    End Sub

    Function GetCurrentInfo() As ord010_item
        Dim retVal As New ord010_item
        Dim strMethod As String = cbxMethod.Value
        Dim intQty As Integer
        Integer.TryParse(txtQty.Value, intQty)
        'Dim intSaleCount As Integer
        'Integer.TryParse(txtSaleCount.Value, intSaleCount)
        Dim intSalePrice As Integer
        Dim intDefinedPrice As Integer
        Dim intBasePrice As Integer
        Integer.TryParse(txtDefinedPrice.Value, intDefinedPrice)
        Integer.TryParse(txtSalePrice.Value, intSalePrice)
        Integer.TryParse(txtBasePrice.Value, intBasePrice)

        Dim intDiscount As Integer
        Integer.TryParse(txtDiscount.Value, intDiscount)

        retVal.pkey = Guid.NewGuid
        retVal.heal_detail_no = CType(bsData.DataSource, heal_detail).heal_detail_no
        retVal.detail_name = CType(bsData.DataSource, heal_detail).detail_name

        retVal.method_code = strMethod
        retVal.qty = intQty
        retVal.sale_count = intQty 'intSaleCount
        retVal.sale_type = cboSaleType.Value
        retVal.sale_type_name = cboSaleType.Text
        retVal.sale_price = intSalePrice
        retVal.base_price = intBasePrice
        retVal.discount = intDiscount
        retVal.defined_price = intDefinedPrice

        retVal.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
        retVal.create_date = DateTime.Now()
        retVal.sale_method = cbxMethod.Text
        retVal.method_code = cbxMethod.Value
        retVal.additional_items = txtAdditionalItems.Value
        Dim detail As heal_detail = bsData.Current
        If Not String.IsNullOrEmpty(detail.use_unit) Then
            retVal.use_unit = detail.use_unit
            If Not detail.use_qty.HasValue Then
                detail.use_qty = 1
            End If
            retVal.use_qty = detail.use_qty
        Else
            retVal.use_unit = detail.unit
            retVal.use_qty = 1
        End If
        retVal.total_use_qty = retVal.qty * retVal.use_qty

        Return retVal
    End Function

    Private Sub txtQty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQty.Click
        txtQty.SelectAll()
    End Sub

    Private Sub txtDiscount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDiscount.Click
        txtDiscount.SelectAll()
    End Sub

    Private Sub txtUnitPrice_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUnitPrice.ValueChanged
        Recalculate()
    End Sub

    Private Sub txtPackPrice_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPackPrice.ValueChanged
        Recalculate()
    End Sub

    Private Sub txtUnitCount_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUnitCount.ValueChanged
        Recalculate()
    End Sub

    Public Sub cboSaleType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboSaleType.SelectionChangeCommitted
        Select Case cboSaleType.Value
            Case "F", "P"
                txtSalePrice.Text = 0
                txtSalePrice.ReadOnly = True
                txtDiscount.ReadOnly = True
                txtSalePrice.Appearance.BackColor = Drawing.Color.FromArgb(255, 238, 238, 238)
                txtDiscount.Appearance.BackColor = Drawing.Color.FromArgb(255, 238, 238, 238)

                txtDiscount.Text = txtDefinedPrice.Text
                txtSalePrice.Text = 0
            Case Else
                txtSalePrice.ReadOnly = False
                txtDiscount.ReadOnly = False
                txtSalePrice.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                txtDiscount.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)

                txtDiscount.Text = 0
                txtSalePrice.Text = txtDefinedPrice.Text
        End Select
    End Sub

    Private Sub txtSalePrice_Leave(sender As Object, e As EventArgs) Handles txtSalePrice.Leave
        Dim sale_price As Integer = txtSalePrice.Value
        Dim defined_price As Integer = txtDefinedPrice.Value
        Dim discount = defined_price - sale_price
        txtDiscount.Text = discount
    End Sub

    Private Sub cboSaleType_BeforeDropDown(sender As Object, e As CancelEventArgs) Handles cboSaleType.BeforeDropDown

    End Sub

    Private Sub cboSaleType_AfterDropDown(sender As Object, e As EventArgs) Handles cboSaleType.AfterDropDown

    End Sub
End Class
