Imports BeautyBase
Imports BeautyDAL
Namespace Selectors
    Public Class frmSelectCustomer

        Private _furn_first As Boolean = False
        Public Property run_first() As Boolean
            Get
                Return _furn_first
            End Get
            Set(ByVal value As Boolean)
                _furn_first = value
            End Set
        End Property

        Enum enuTargetValue
            Customer
            Order_Num
            NewCustomer
        End Enum

        Private _targetValue As enuTargetValue = enuTargetValue.Customer
        Public Property targetValue() As enuTargetValue
            Get
                Return _targetValue
            End Get
            Set(ByVal value As enuTargetValue)
                _targetValue = value
            End Set
        End Property

        Private _returnCustomer As customer = Nothing
        Public Property returnCustomer() As customer
            Get
                Return _returnCustomer
            End Get
            Set(ByVal value As customer)
                _returnCustomer = value
            End Set
        End Property

        Private _orderItem As ord010_item
        Public Property orderItem() As ord010_item
            Get
                Return _orderItem
            End Get
            Set(ByVal value As ord010_item)
                _orderItem = value
            End Set
        End Property

        Private _orderHeader As ord010
        Public Property orderHeader() As ord010
            Get
                Return _orderHeader
            End Get
            Set(ByVal value As ord010)
                _orderHeader = value
            End Set
        End Property

        Private Sub frmSelectCustomer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
            pb.Hide()
            bwInitLoad = Nothing
            bwloading = Nothing
        End Sub

        Private Sub frmSelectCustomer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not bwInitLoad.IsBusy Then
                bwInitLoad.RunWorkerAsync()
            End If
            InitControls()
        End Sub

        Private _PhoneTypes As List(Of sys_phone_type)
        Public Property PhoneTypes() As List(Of sys_phone_type)
            Get
                Return _PhoneTypes
            End Get
            Set(ByVal value As List(Of sys_phone_type))
                _PhoneTypes = value
            End Set
        End Property

        Sub InitControls()
        End Sub

        Private _cstLst As List(Of customer)
        Public Property cstLst() As List(Of customer)
            Get
                Return _cstLst
            End Get
            Set(ByVal value As List(Of customer))
                _cstLst = value
            End Set
        End Property

        Private _customerLst As List(Of customer)
        Public Property customerLst() As List(Of customer)
            Get
                Return _customerLst
            End Get
            Set(ByVal value As List(Of customer))
                _customerLst = value
            End Set
        End Property

        Dim strCustID As String, strCustName As String, strPID As String, strPhone As String, strPhoneType As String
        Dim strYear As String, strMonth As String, strDay As String
        Dim pb As frmLoadingData = My.Forms.frmLoadingData
        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
            strYear = txtYear.Text
            strMonth = txtMonth.Text
            strDay = txtDay.Text
            strCustID = txtCustID.Text
            strCustName = txtCustName.Text
            strPID = txtPID.Text
            strPhone = txtPhone.Text
            strPhoneType = cbxPhoneType.SelectedValue

            If Not bwloading.IsBusy Then
                pb.ShowLoadingBar()
                bwloading.RunWorkerAsync()
            End If
            
        End Sub

        Private Sub cbxPhoneType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPhoneType.SelectedIndexChanged
            If cbxPhoneType.SelectedValue.GetType() Is GetType(Char) Then
                Select Case cbxPhoneType.SelectedValue
                    Case "M"
                        txtPhone.InputMask = "(9999)999-999"
                    Case "H", "O"
                        txtPhone.InputMask = "(99)9999-9999"
                End Select
            End If
        End Sub

        Private Sub txtCustID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustID.TextChanged, txtCustName.TextChanged, txtPID.TextChanged, txtPhone.TextChanged
            If String.IsNullOrEmpty(txtCustID.Text) AndAlso String.IsNullOrEmpty(txtCustName.Text) AndAlso String.IsNullOrEmpty(txtPID.Text) AndAlso String.IsNullOrEmpty(txtPhone.Text) Then
                btnSearch.Text = "列出全部"
            Else
                btnSearch.Text = "尋找客戶"
            End If

            If Not String.IsNullOrEmpty(txtCustName.Text) AndAlso targetValue <> enuTargetValue.Customer Then
                cust_name = txtCustName.Text
                'Dim isExist As Boolean = False
                'For i As Integer = 0 To CType(txtCustName.AutoCompleteCustomSource, AutoCompleteStringCollection).Count - 1
                '    If CType(txtCustName.AutoCompleteCustomSource, AutoCompleteStringCollection).Item(i).Contains(cust_name) Then
                '        isExist = True
                '        Exit For
                '    End If
                'Next
                btnNewCust.Visible = True

                'If isExist Then
                '    btnNewCust.Visible = False
                'Else
                '    btnNewCust.Visible = True
                'End If
            Else
                btnNewCust.Visible = False
                cust_name = String.Empty
            End If
        End Sub


        Private _cust_name As String
        Public Property cust_name() As String
            Get
                Return _cust_name
            End Get
            Set(ByVal value As String)
                _cust_name = value
            End Set
        End Property

        Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
            If lvCustomers.SelectedIndices.Count > 0 Then
                returnCustomer = customerLst(lvCustomers.SelectedIndices(0))
                If targetValue = enuTargetValue.Customer Then
                    DialogResult = Windows.Forms.DialogResult.OK
                Else
                    If grdOrder.ActiveRow IsNot Nothing AndAlso grdOrder.ActiveRow.Band.Key = "ord010" Then
                        orderHeader = grdOrder.ActiveRow.Tag
                    ElseIf grdOrder.ActiveRow IsNot Nothing AndAlso grdOrder.ActiveRow.Band.Key = "ord010_items" Then
                        orderItem = grdOrder.ActiveRow.Tag
                    End If

                    DialogResult = Windows.Forms.DialogResult.OK
                End If
            End If


        End Sub

        Private Sub lvCustomers_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvCustomers.DoubleClick
            If lvCustomers.SelectedIndices.Count > 0 Then
                'If targetValue = enuTargetValue.Customer Then
                '    btnSelect.PerformClick()
                'Else
                '    lvCustomers_SelectedIndexChanged(lvCustomers, Nothing)
                'End If
                btnSelect.PerformClick()
            End If
        End Sub

        Private Sub txtCustID_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustID.KeyDown, txtCustName.KeyDown, txtPID.KeyDown, txtPhone.KeyDown
            If e.KeyCode = Keys.Enter Then
                btnSearch.PerformClick()
            End If
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub lvCustomers_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles lvCustomers.KeyDown
            If e.KeyCode = Keys.Enter Then
                If lvCustomers.SelectedItems.Count > 0 Then
                    btnSelect.PerformClick()
                End If
            End If

        End Sub

        Private Sub frmSelectCustomer_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
            If e.KeyCode = Keys.Enter Then
                btnSelect.PerformClick()
            End If
        End Sub

        Private Sub lvCustomers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvCustomers.SelectedIndexChanged
            If lvCustomers.SelectedIndices.Count > 0 Then
                btnSelect.Text = "選取客戶"
                returnCustomer = customerLst(lvCustomers.SelectedIndices(0))
                If targetValue = enuTargetValue.Order_Num Then
                    btnSelect.Enabled = True

                    grdOrder.Rows.Band.Header.Caption = String.Format("客戶 {0}[{1}] - 未結案訂單", returnCustomer.cust_name, returnCustomer.cust_id)
                    Dim ord = OrderFactory.GetUnclosedOrdersByCustID(returnCustomer.cust_id)
                    dsOrders.Rows.SetCount(ord.Count)
                    For i As Integer = 0 To ord.Count - 1
                        grdOrder.Rows(i).Tag = ord(i)
                        dsOrders.Rows(i).Tag = ord(i)
                        dsOrders.Rows(i).SetCellValue("pkey", ord(i).pkey)
                        dsOrders.Rows(i).SetCellValue("order_num", ord(i).order_num)
                        dsOrders.Rows(i).SetCellValue("item_count", ord(i).item_count)
                        dsOrders.Rows(i).SetCellValue("payable_amount", ord(i).payable_amount)
                        dsOrders.Rows(i).SetCellValue("is_paidoff", ord(i).is_paidoff)
                        dsOrders.Rows(i).SetCellValue("balance", ord(i).balance)
                        dsOrders.Rows(i).SetCellValue("create_id", ord(i).create_id)
                        dsOrders.Rows(i).SetCellValue("create_name", ord(i).create_name)
                        dsOrders.Rows(i).SetCellValue("create_date", ord(i).create_date)
                    Next

                    ordSplitter.Collapsed = False
                Else
                    Me.Text = String.Format("選取客戶 - {0}", returnCustomer.cust_name)
                    btnSelect.Enabled = True
                    ordSplitter.Collapsed = True
                End If

            Else
                btnSelect.Enabled = False
            End If
        End Sub

        Private Sub grdOrder_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdOrder.BeforeRowExpanded
            Dim ord_pkey As Guid = e.Row.Cells("pkey").Value
            Dim ord_items = OrderFactory.GetOrderItemsByOrderPkey(ord_pkey)
            dsOrders.Rows(e.Row.Index).GetChildRows("ord010_items").SetCount(ord_items.Count)
            For i As Integer = 0 To ord_items.Count - 1
                With dsOrders.Rows(e.Row.Index)
                    grdOrder.Rows(e.Row.Index).ChildBands("ord010_items").Rows(i).Tag = ord_items(i)
                    .GetChildRows("ord010_items")(i).Tag = ord_items(i)
                    .GetChildRows("ord010_items")(i).SetCellValue("pkey", ord_items(i).pkey)
                    .GetChildRows("ord010_items")(i).SetCellValue("ord_pkey", ord_items(i).ord_pkey)
                    .GetChildRows("ord010_items")(i).SetCellValue("heal_detail_no", ord_items(i).heal_detail_no)
                    .GetChildRows("ord010_items")(i).SetCellValue("master_name", ord_items(i).master_name)
                    .GetChildRows("ord010_items")(i).SetCellValue("item_name", ord_items(i).item_name)
                    .GetChildRows("ord010_items")(i).SetCellValue("detail_name", ord_items(i).detail_name)
                    .GetChildRows("ord010_items")(i).SetCellValue("sale_count", ord_items(i).sale_count)
                    .GetChildRows("ord010_items")(i).SetCellValue("laser_count", ord_items(i).laser_count)
                    .GetChildRows("ord010_items")(i).SetCellValue("niddle_count", ord_items(i).niddle_count)
                    .GetChildRows("ord010_items")(i).SetCellValue("nursing_count", ord_items(i).nursing_count)
                End With

            Next
        End Sub

        Private Sub ordSplitter_CollapsedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ordSplitter.CollapsedChanged
            Dim origHeight As Integer = 525
            If ordSplitter.Collapsed Then
                Me.Height = origHeight - 250
            Else
                Me.Height = origHeight
                pnlOrd.Height = 250
            End If
            Me.StartPosition = FormStartPosition.CenterScreen
            Dim boundWidth As Integer = Screen.PrimaryScreen.Bounds.Width
            Dim boundHeight As Integer = Screen.PrimaryScreen.Bounds.Height
            Dim x As Integer = boundWidth - Me.Width
            Dim y As Integer = boundHeight - Me.Height
            Me.Location = New Point(x / 2, y / 2)
        End Sub

        Public Sub New()

            ' This call is required by the Windows Form Designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            'grdOrder.Height = 250
            ordSplitter.Collapsed = True
        End Sub

        Private Sub grdOrder_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdOrder.AfterRowActivate
            btnSelect.Text = "選取訂單號碼"
            'If grdOrder.ActiveRow.Band.Key = "ord010_items" Then
            '    btnSelect.Enabled = True
            'Else
            '    btnSelect.Enabled = False
            'End If
        End Sub

        Private Sub grdOrder_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdOrder.DoubleClickRow
            If e.Row.Band.Key = "ord010" Then
                e.Row.Expanded = Not e.Row.Expanded
            ElseIf e.Row.Band.Key = "ord010_items" Then
                btnSelect.PerformClick()
            End If
        End Sub


        Private Sub txtYear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYear.Click
            txtYear.SelectAll()
        End Sub

        Private Sub txtMonth_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMonth.Click
            txtMonth.SelectAll()
        End Sub

        Private Sub txtDay_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDay.Click
            txtDay.SelectAll()
        End Sub

        Private Sub btnNewCust_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewCust.Click
            cust_name = txtCustName.Text
            returnCustomer = Nothing
            targetValue = enuTargetValue.NewCustomer
            DialogResult = Windows.Forms.DialogResult.OK
        End Sub

        Public Function ShowWithDialog() As DialogResult
            Return Me.ShowDialog
        End Function

        Private Sub bwloading_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwloading.DoWork
            customerLst = CustFactory.instance.GetCustomerByCriteria(strCustID, strCustName, strPID, strPhone, strPhoneType, strYear, strMonth, strDay)
            
        End Sub

        Private Sub bwloading_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwloading.RunWorkerCompleted
            BeginInvoke(Sub()
                            Try
                                Dim lstItem As ListViewItem
                                lvCustomers.Items.Clear()
                                For Each item In customerLst
                                    lstItem = New ListViewItem
                                    lstItem.Text = item.cust_id
                                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.cust_name))
                                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.national_id))
                                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_mobile))
                                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_home))
                                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_work))

                                    If item.birthday IsNot Nothing Then
                                        If Convert.ToDateTime(item.birthday).Year = 1911 Then
                                            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).ToString("元旦/MM/dd")))
                                        Else
                                            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).AddYears(-1911).ToString("yy/MM/dd")))
                                        End If
                                    End If

                                    lvCustomers.Items.Add(lstItem)
                                Next
                                If customerLst.Count > 0 Then
                                    lvCustomers.Items(0).Selected = True
                                End If
                            Catch ex As Exception
                            Finally
                                pb.Hide()
                            End Try
                        End Sub)
        End Sub

        Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
            PhoneTypes = LookupFactory.GetPhoneTypes
            cstLst = CustFactory.instance.GetCustomers().ToList
        End Sub

        Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            cbxPhoneType.DataSource = PhoneTypes
                            cbxPhoneType.DisplayMember = "description"
                            cbxPhoneType.ValueMember = "phone_type"
                            cbxPhoneType.SelectedIndex = 0
                            LoadAutoCompletion()
                            txtCustID.Focus()

                            If targetValue = enuTargetValue.Order_Num Then
                                btnSelect.Text = "選取訂單號碼"
                            Else
                                btnSelect.Text = "選取客戶"
                            End If

                            If returnCustomer IsNot Nothing Then
                                txtCustID.Text = returnCustomer.cust_id
                                txtCustName.Text = returnCustomer.cust_name
                                btnSearch.PerformClick()
                            ElseIf run_first Then
                                btnSearch.PerformClick()
                            End If
                            btnSearch.Enabled = True
                        End Sub)
        End Sub

        Sub LoadAutoCompletion()
            Dim acscustID As New AutoCompleteStringCollection
            acscustID.AddRange((From cst In cstLst Select cst.cust_id).ToArray)
            txtCustID.AutoCompleteCustomSource = acscustID

            Dim acsCustName As New AutoCompleteStringCollection
            acsCustName.AddRange((From cst In cstLst Where (cst.cust_name & "") <> "" Select cst.cust_name).ToArray)
            txtCustName.AutoCompleteCustomSource = acsCustName

            Dim acsPID As New AutoCompleteStringCollection
            acsPID.AddRange((From cst In cstLst Where (cst.national_id & "") <> "" Select cst.national_id).ToArray)
            txtPID.AutoCompleteCustomSource = acsPID
        End Sub
    End Class
End Namespace