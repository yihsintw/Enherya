Imports Infragistics.Win.Misc
Imports BeautyBase.OrderFilterFactory

Public Class ucOrderFilter
    Public btnSaveSetting As UltraButton = Nothing
    Public WithEvents PreViewYM As ucYearMonth = Nothing
    Public preview_year As Integer, preview_month As Integer

    Private _FilterName As OrderFilter_Name
    Private _IsDataDirty As Boolean
    Public Property IsDataDirty() As Boolean
        Get
            Return _IsDataDirty
        End Get
        Set(ByVal value As Boolean)
            _IsDataDirty = value
        End Set
    End Property


    Private _DateType As enuDateType
    Public Property DateType() As enuDateType
        Get
            Return _DateType
        End Get
        Set(ByVal value As enuDateType)
            _DateType = value
        End Set
    End Property

    Private _PaymentTypes As List(Of sys_payment_type)
    Public Property PaymentTypes_Init() As List(Of sys_payment_type)
        Get
            Return _PaymentTypes
        End Get
        Set(ByVal value As List(Of sys_payment_type))
            _PaymentTypes = value
        End Set
    End Property

    Public Property FilterName() As OrderFilter_Name
        Get
            Return _FilterName
        End Get
        Set(ByVal value As OrderFilter_Name)
            _FilterName = value
        End Set
    End Property

    Private _FilterNameID As Guid
    Public Property FilterNameID() As Guid
        Get
            Return _FilterNameID
        End Get
        Set(ByVal value As Guid)
            _FilterNameID = value
        End Set
    End Property

    Sub New(sender As OrderFilter_Name)
        InitializeComponent()

        FilterName = sender

        FilterNameID = sender.FilterNameID
    End Sub

    Private Sub ucOrderFilter_Load(sender As Object, e As EventArgs) Handles Me.Load
        'FilterName.FilterNameID
        InitLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData()
    Sub InitLoad()
        btnSaveSetting.Enabled = False
        IsDataDirty = False

        If Not bwInitLoad.IsBusy Then
            preview_year = PreViewYM.Year
            preview_month = PreViewYM.Month

            pb.ShowLoadingBar(LangTo("表格初始化"))
            bwInitLoad.RunWorkerAsync()
        End If

        'UpdateGridLabelByDateType()
    End Sub

    Public Sub UpdateGridLabelByDateType()
        Dim labelName As String = ""
        Select Case DateType
            Case enuDateType.OrderDate
                labelName = "訌單日期"
                grdPreview_Receipt.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                'grdOrderNumber.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                grdPreview_HealItem.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                grdPreview_PaymentType.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                grdPreviewCustOrders.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName

            Case enuDateType.PaymentDate
                labelName = "收款日期"
                grdPreview_Receipt.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                'grdOrderNumber.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                grdPreview_HealItem.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                grdPreview_PaymentType.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
                grdPreviewCustOrders.DisplayLayout.Bands(0).Columns("order_date").Header.Caption = labelName
        End Select
    End Sub

    Private _ReceiptList As List(Of OrderFilter_Receipt)
    Public Property ReceiptList() As List(Of OrderFilter_Receipt)
        Get
            Return _ReceiptList
        End Get
        Set(ByVal value As List(Of OrderFilter_Receipt))
            _ReceiptList = value
        End Set
    End Property

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        PaymentTypes_Init = OrderFilterFactory.instance.GetPaymentTypes(FilterNameID)
        ReceiptList = OrderFilterFactory.instance.GetReceipts(FilterNameID)
        OrderNumberList = OrderFilterFactory.instance.getOrderNumbers(FilterNameID)
        HealItemList = OrderFilterFactory.instance.getHealItems(FilterNameID)
        CustIDList = OrderFilterFactory.instance.getCust_CustIDs(FilterNameID)
        Cust_HealItemList = OrderFilterFactory.instance.getCustHealItems(FilterNameID)
        Cust_PaymentTypeList = OrderFilterFactory.instance.GetCust_PaymentTypes(FilterNameID)
        Cust_ReceiptList = OrderFilterFactory.instance.GetCustReceipts(FilterNameID)
    End Sub

    Private _Cust_PaymentTypeList As List(Of OrderFilter_Cust_PaymentType) = New List(Of OrderFilter_Cust_PaymentType)()
    Public Property Cust_PaymentTypeList() As List(Of OrderFilter_Cust_PaymentType)
        Get
            Return _Cust_PaymentTypeList
        End Get
        Set(ByVal value As List(Of OrderFilter_Cust_PaymentType))
            _Cust_PaymentTypeList = value
        End Set
    End Property

    Private _Cust_ReceiptList As List(Of OrderFilter_Cust_Receipt) = New List(Of OrderFilter_Cust_Receipt)
    Public Property Cust_ReceiptList() As List(Of OrderFilter_Cust_Receipt)
        Get
            Return _Cust_ReceiptList
        End Get
        Set(ByVal value As List(Of OrderFilter_Cust_Receipt))
            _Cust_ReceiptList = value
        End Set
    End Property

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                        dsPaymentType.Rows.Clear()
                        dsPaymentType.Rows.SetCount(PaymentTypes_Init.Count)
                        For i As Integer = 0 To PaymentTypes_Init.Count - 1
                            Dim gr = grdPaymentType.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = PaymentTypes_Init(i)
                            dr.Tag = PaymentTypes_Init(i)
                            dr.SetCellValue("IsChecked", PaymentTypes_Init(i).IsChecked)
                            dr.SetCellValue("PaymentType", PaymentTypes_Init(i).description)
                            gr.Update()

                            AddHandler PaymentTypes_Init(i).PropertyChanged, AddressOf OnPropertyChanged_PaymentType
                        Next

                        dsReceipts.Rows.Clear()
                        dsReceipts.Rows.SetCount(ReceiptList.Count)
                        For i As Integer = 0 To ReceiptList.Count - 1
                            Dim gr = grdReceipt.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            Dim dc As OrderFilter_Receipt = ReceiptList(i)
                            gr.Tag = dc
                            dr.Tag = dc
                            dr.SetCellValue("IsChecked", dc.IsChecked)
                            dr.SetCellValue("ReceiptType", dc.Description)
                            gr.Update()
                        Next

                        'OrderNumber
                        LoadOrderNumbers()

                        'HealItem
                        LoadHealItems()

                        'Cust_CustID
                        LoadCustIDList()
                        'Cust_HealItem
                        LoadCust_HealItems()
                        'Cust_PaymentType
                        LoadCustPaymentType()
                        'Cust_Receipt
                        LoadCustReceipt()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadCustReceipt()
        dsCust_Receipt.Rows.Clear()
        dsCust_Receipt.Rows.SetCount(Cust_ReceiptList.Count)
        For i As Integer = 0 To Cust_ReceiptList.Count - 1
            Dim gr = grdCust_Receipt.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As OrderFilter_Cust_Receipt = Cust_ReceiptList(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("IsChecked", dc.IsChecked)
            dr.SetCellValue("ReceiptType", dc.Description)
            gr.Update()
        Next
    End Sub

    Sub LoadCustPaymentType()
        dsCust_PaymentType.Rows.Clear()
        dsCust_PaymentType.Rows.SetCount(Cust_PaymentTypeList.Count)
        For i As Integer = 0 To Cust_PaymentTypeList.Count - 1
            Dim gr = grdCust_PaymentType.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As OrderFilter_Cust_PaymentType = Cust_PaymentTypeList(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("IsChecked", dc.IsChecked)
            dr.SetCellValue("PaymentType", dc.Description)
            gr.Update()
            gr.Update()
        Next
    End Sub

    Sub OnPropertyChanged_PaymentType(sender As Object, e As System.ComponentModel.PropertyChangedEventArgs)
        btnSaveSetting.Enabled = True
        IsDataDirty = True
    End Sub

    Private Sub grdPaymentType_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdPaymentType.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                Dim dc As sys_payment_type = e.Cell.Row.Tag
                dc.IsChecked = e.Cell.Value
        End Select

        btnSaveSetting.Enabled = True
        IsDataDirty = True
    End Sub

    Private Sub grdPaymentType_BeforeRowLayoutItemResized(sender As Object, e As BeforeRowLayoutItemResizedEventArgs) Handles grdPaymentType.BeforeRowLayoutItemResized

    End Sub

    Private Sub grdPaymentType_CellChange(sender As Object, e As CellEventArgs) Handles grdPaymentType.CellChange
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                grdPaymentType.PerformAction(UltraGridAction.ExitEditMode)
                'Dim dc As sys_payment_type = e.Cell.Row.Tag
                'If Not String.IsNullOrEmpty(e.Cell.Text) Then
                '    dc.IsChecked = Convert.ToBoolean(e.Cell.Text)
                '    btnSaveSetting.Enabled = True
                'End If

        End Select
    End Sub

    Private _PaymentTypes_Update As List(Of OrderFilter_PaymentType)
    Public Property PaymentTypeList() As List(Of OrderFilter_PaymentType)
        Get
            Return _PaymentTypes_Update
        End Get
        Set(ByVal value As List(Of OrderFilter_PaymentType))
            _PaymentTypes_Update = value
        End Set
    End Property

    Dim CloseParentForm As Boolean = False
    Public Sub SaveSettings(_CloseParentForm As Boolean)
        CloseParentForm = _CloseParentForm
        If Not bwUpdate.IsBusy Then
            PaymentTypeList = New List(Of OrderFilter_PaymentType)
            For Each item In PaymentTypes_Init
                If Not item.IsChecked Then
                    Continue For
                End If
                Dim newItem As New OrderFilter_PaymentType
                With newItem
                    .PaymentID = Guid.NewGuid
                    .FilterNameID = FilterNameID
                    .payment_type = item.payment_type
                    PaymentTypeList.Add(newItem)
                End With

            Next
            pb.ShowLoadingBar("更新設定...")
            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = OrderFilterFactory.instance.UpdateOrderFilter(FilterNameID _
                                                               , PaymentTypeList _
                                                               , OrderNumberList _
                                                               , ReceiptList.Where(Function(p) p.IsChecked = True).ToList() _
                                                               , HealItemList _
                                                               , CustIDList _
                                                               , Cust_HealItemList _
                                                               , Cust_PaymentTypeList _
                                                               , Cust_ReceiptList _
                                                               )
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            IsDataDirty = False
                            btnSaveSetting.Enabled = False
                            Factory.ShowBalloonTip(LangTo("儲存設定完成"))
                            If CloseParentForm Then
                                ParentForm.Close()
                            End If
                        Else
                            MessageBox.Show(rs.message, LangTo("儲存失敗"), MessageBoxButtons.OK)
                        End If

                    End Sub)
    End Sub

    Sub UpdatePreviewInfo()
        'OrderNumber
        Dim ordercount As Integer = 0, preview_count As Integer = 0
        Dim sale_price As Integer = 0
        'Dim payment As Integer = 0
        Dim yr = PreViewYM.Year
        Dim mon = PreViewYM.Month
        Dim PreViewYrMon As String = String.Format("{0}/{1}", yr, mon.ToString().PadLeft(2, "0"))
        If OrderNumberList Is Nothing Then
            OrderNumberList = New List(Of OrderFilter_OrderNumber)
        End If
        ordercount = OrderNumberList.Count
        Dim lst = OrderNumberList.Where(Function(p) p.order_date.Year = yr AndAlso p.order_date.Month = mon).ToList()
        Dim ordernumber_count = lst.Count
        Dim ordernumber_sale_price = lst.Sum(Function(p) p.sale_price)
        Dim ordernumber_payment = lst.Sum(Function(p) p.payment)


        'Receipt
        Dim receipt_count = grdPreview_Receipt.Rows.Count
        Dim receipt_sale_price = grdPreview_Receipt.Rows.Sum(Function(p) p.Cells("sale_price").Value)
        Dim receipt_payment = grdPreview_Receipt.Rows.Sum(Function(p) p.Cells("payment").Value)

        'PaymentType
        Dim paymentType_count = grdPreview_PaymentType.Rows.Count
        Dim paymenttype_sale_price = grdPreview_PaymentType.Rows.Sum(Function(p) p.Cells("sale_price").Value)
        Dim paymenttype_payment = grdPreview_PaymentType.Rows.Sum(Function(p) p.Cells("payment").Value)

        'HealItem
        Dim healItem_count = grdPreview_HealItem.Rows.Count
        Dim healitem_sale_price = grdPreview_HealItem.Rows.Sum(Function(p) p.Cells("sale_price").Value)
        Dim healitem_payment = grdPreview_HealItem.Rows.Sum(Function(p) p.Cells("payment").Value)

        'Customer
        Dim customer_count = grdPreview_CustList.Rows.Count
        Dim customer_sale_price = grdPreviewCustOrders.Rows.Sum(Function(p) p.Cells("sale_price").Value)
        Dim customer_payment = grdPreviewCustOrders.Rows.Sum(Function(p) p.Cells("payment").Value)

        Dim cust_total_count = grdPreviewCustOrders.Rows.Count

        lblOrderNumberInfo.Text = String.Format("訂單筆數: {0} 預覽月份[{3}] - 筆數: {1:#,##0} 銷售: {2:#,##0}", ordercount, ordernumber_count, ordernumber_sale_price, PreViewYrMon)
        lblOrderRecepitsInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, receipt_count, receipt_sale_price, receipt_payment)
        lblPaymentTypeInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, paymentType_count, paymenttype_sale_price, paymenttype_payment)
        lblHealItemInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, healItem_count, healitem_sale_price, healitem_payment)
        lblCustomerInfo.Text = String.Format("客戶數: {4} 預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, cust_total_count, customer_sale_price, customer_payment, customer_count)

        'Select Case DateType
        '    Case enuDateType.OrderDate
        '        lblOrderNumberInfo.Text = String.Format("訂單筆數: {0} 預覽月份[{3}] - 筆數: {1:#,##0} 銷售: {2:#,##0}", ordercount, ordernumber_count, sale_price, PreViewYrMon)
        '        lblOrderRecepitsInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, receipt_count, sale_price, receipt_payment)
        '        lblPaymentTypeInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, paymentType_count, sale_price, paymenttype_payment)
        '        lblHealItemInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, healItem_count, sale_price, healitem_payment)
        '        lblCustomerInfo.Text = String.Format("客戶數: {4} 預覽月份[{0}] - 筆數: {1:#,##0} 銷售: {2:#,##0} 實收: {3:#,##0}", PreViewYrMon, cust_total_count, sale_price, customer_payment, customer_count)
        '    Case enuDateType.PaymentDate
        '        lblOrderNumberInfo.Text = String.Format("訂單筆數: {0}", ordercount)

        '        Dim qryReceipt = (From p In grdPreview_Receipt.Rows Select order_num = p.Cells("order_num").Value, price = p.Cells("sale_price").Value Distinct).ToList()
        '        Dim order_count = qryReceipt.Count
        '        sale_price = qryReceipt.Sum(Function(p) p.price)
        '        lblOrderRecepitsInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 訂單筆數: {3:#,##0} 銷售: {4:#,##0} 當月實收: {2:#,##0}", PreViewYrMon, receipt_count, receipt_payment, order_count, sale_price)

        '        Dim qryPaymentType = (From p In grdPreview_PaymentType.Rows Select order_num = p.Cells("order_num").Value, price = p.Cells("sale_price").Value Distinct).ToList()
        '        order_count = qryPaymentType.Count
        '        sale_price = qryPaymentType.Sum(Function(p) p.price)
        '        lblPaymentTypeInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 訂單筆數: {3:#,##0} 銷售: {4:#,##0} 當月實收: {2:#,##0}", PreViewYrMon, paymentType_count, paymenttype_payment, order_count, sale_price)

        '        Dim qryHealItem = (From p In grdPreview_HealItem.Rows Select order_num = p.Cells("order_num").Value, price = p.Cells("sale_price").Value Distinct).ToList()
        '        order_count = qryHealItem.Count
        '        sale_price = qryHealItem.Sum(Function(p) p.price)
        '        lblHealItemInfo.Text = String.Format("預覽月份[{0}] - 筆數: {1:#,##0} 訂單筆數: {3:#,##0} 銷售: {4:#,##0} 當月實收: {2:#,##0}", PreViewYrMon, healItem_count, healitem_payment, order_count, sale_price)

        '        Dim qryCustomer = (From p In grdPreviewCustOrders.Rows Select order_num = p.Cells("order_num").Value, price = p.Cells("sale_price").Value Distinct).ToList()
        '        order_count = qryCustomer.Count
        '        sale_price = qryCustomer.Sum(Function(p) p.price)
        '        lblCustomerInfo.Text = String.Format("客戶數: {5} 預覽月份[{0}] - 筆數: {1:#,##0} 訂單筆數: {3:#,##0} 銷售: {4:#,##0} 當月實收: {2:#,##0}", PreViewYrMon, cust_total_count, customer_payment, order_count, sale_price, customer_count)
        'End Select
    End Sub

    Private Sub grdOrderNumber_Paint(sender As Object, e As PaintEventArgs) Handles grdOrderNumber.Paint
        UpdatePreviewInfo()
        If grdOrderNumber.ActiveRow IsNot Nothing Then
            btnRemoveOrderNum.Enabled = True
        Else
            btnRemoveOrderNum.Enabled = False
        End If
    End Sub

    Private _OrderNumbers As List(Of OrderFilter_OrderNumber) = New List(Of OrderFilter_OrderNumber)
    Public Property OrderNumberList() As List(Of OrderFilter_OrderNumber)
        Get
            Return _OrderNumbers
        End Get
        Set(ByVal value As List(Of OrderFilter_OrderNumber))
            _OrderNumbers = value
        End Set
    End Property

    Private Sub btnAddOrderNum_Click(sender As Object, e As EventArgs) Handles btnAddOrderNum.Click
        Dim frm As New Selectors.frmSelectOrders()
        frm.FormMode = Selectors.frmSelectOrders.enuFormMode.SelectMode
        If OrderNumberList Is Nothing Then
            OrderNumberList = New List(Of OrderFilter_OrderNumber)
        End If
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim ord = frm.returnOrder
            Dim order_num = ord.order_num
            If OrderNumberList.Where(Function(p) p.order_num = order_num).Any Then
                MessageBox.Show(LangTo("訂單編號已經存在"), LangTo("系統警告"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newItem As New OrderFilter_OrderNumber
            newItem.OrderNumberID = Guid.NewGuid
            newItem.FilterNameID = FilterNameID
            newItem.order_num = ord.order_num
            newItem.cust_name = ord.cust_name
            newItem.sale_price = ord.payable_amount
            newItem.payment = ord.payment
            newItem.create_user = ord.create_name
            newItem.order_date = ord.create_date
            OrderNumberList.Add(newItem)
            btnSaveSetting.Enabled = True
            IsDataDirty = True
            LoadOrderNumbers()
        End If
    End Sub

    Sub LoadOrderNumbers()
        dsOrderNumber.Rows.Clear()
        dsOrderNumber.Rows.SetCount(OrderNumberList.Count)
        For i As Integer = 0 To OrderNumberList.Count - 1
            Dim gr = grdOrderNumber.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc = OrderNumberList(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("order_num", dc.order_num)
            dr.SetCellValue("cust_name", dc.cust_name)
            dr.SetCellValue("sale_price", dc.sale_price)
            dr.SetCellValue("payment", dc.payment)
            dr.SetCellValue("create_user", dc.create_user)
            dr.SetCellValue("order_date", dc.order_date.ToString("yyyy年MM月dd日"))

            gr.Update()
        Next
    End Sub

    Private Sub btnRemoveOrderNum_Click(sender As Object, e As EventArgs) Handles btnRemoveOrderNum.Click
        If grdOrderNumber.ActiveRow IsNot Nothing Then
            Dim dc = grdOrderNumber.ActiveRow.Tag
            OrderNumberList.Remove(dc)
            grdOrderNumber.ActiveRow.Delete(False)

            btnSaveSetting.Enabled = True
            IsDataDirty = True
        End If
    End Sub

    Private Sub PreViewYM_MonthSelectChangeCommented(sender As Object, e As EventArgs)
        UpdatePreviewInfo()
    End Sub

    Private Sub PreViewYM_YearValueChanged(sender As Object, e As EventArgs)
        UpdatePreviewInfo()
    End Sub

    Private Sub grdReceipt_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdReceipt.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                Dim dc As OrderFilter_Receipt = e.Cell.Row.Tag
                dc.IsChecked = e.Cell.Value
        End Select

        btnSaveSetting.Enabled = True
        IsDataDirty = True
    End Sub

    Private Sub grdReceipt_CellChange(sender As Object, e As CellEventArgs) Handles grdReceipt.CellChange
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                grdReceipt.PerformAction(UltraGridAction.ExitEditMode)
                'Dim dc As sys_payment_type = e.Cell.Row.Tag
                'If Not String.IsNullOrEmpty(e.Cell.Text) Then
                '    dc.IsChecked = Convert.ToBoolean(e.Cell.Text)
                '    btnSaveSetting.Enabled = True
                'End If

        End Select
    End Sub

    Private _HealItemList As List(Of OrderFilter_HealItem) = New List(Of OrderFilter_HealItem)
    Public Property HealItemList() As List(Of OrderFilter_HealItem)
        Get
            Return _HealItemList
        End Get
        Set(ByVal value As List(Of OrderFilter_HealItem))
            _HealItemList = value
        End Set
    End Property

    Private Sub btnAdd_HealItem_Click(sender As Object, e As EventArgs) Handles btnAddHealItem.Click
        Dim frm As New frm療程項目選單
        If frm.ShowDialog(Me) = DialogResult.OK Then
            'Dim healItem = frm.ReturnItem
            Dim healMaster = frm.HealMaster
            Dim healItem = frm.HealItem
            Dim healNo As String = frm.HealNo
            Dim healItemNo As String = frm.HealItemNo
            Dim hasRecordLog As String = frm.HasRecordLog
            Dim masterName As String = frm.MasterName
            Dim itemName As String = frm.ItemName
            Dim fullName As String = frm.FullName

            If HealItemList.Where(Function(p) p.heal_no = healNo AndAlso p.heal_item_no = healItemNo).Any Then
                MessageBox.Show(LangTo("療程項目已經存在"), LangTo("系統提示"), MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newItem As New OrderFilter_HealItem
            newItem.HealItemID = Guid.NewGuid
            newItem.FilterNameID = FilterNameID
            newItem.heal_no = healNo
            newItem.heal_item_no = healItemNo
            newItem.HasRecordLog = hasRecordLog
            newItem.master_name = masterName
            newItem.item_name = itemName
            newItem.full_name = fullName
            HealItemList.Add(newItem)

            btnSaveSetting.Enabled = True
            IsDataDirty = True

            LoadHealItems()
        End If
    End Sub

    Sub LoadHealItems()
        dsHealItem.Rows.Clear()
        Dim lst = HealItemList.OrderBy(Function(p) p.heal_item_no).ToList
        dsHealItem.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdHealItem.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As OrderFilter_HealItem = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            Dim healItemNo As String = dc.heal_item_no & ""
            If String.IsNullOrEmpty(healItemNo) Then
                healItemNo = dc.heal_no
            End If
            dr.SetCellValue("heal_item_no", healItemNo)
            dr.SetCellValue("full_name", dc.full_name)
            Dim hasRecordLog As String = dc.HasRecordLog & ""
            Select Case hasRecordLog
                Case "Y"
                    dr.SetCellValue("HasRecordLog", "有")
                Case "N"
                    dr.SetCellValue("HasRecordLog", "無")
                Case Else
                    dr.SetCellValue("HasRecordLog", "全")
            End Select
            gr.Update()
        Next
    End Sub

    Private Sub grdHealItem_Paint(sender As Object, e As PaintEventArgs) Handles grdHealItem.Paint
        If grdHealItem.ActiveRow IsNot Nothing Then
            btnRemoveHealItem.Enabled = True
        Else
            btnRemoveHealItem.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveHealItem_Click(sender As Object, e As EventArgs) Handles btnRemoveHealItem.Click
        If grdHealItem.ActiveRow IsNot Nothing Then
            Dim dc = grdHealItem.ActiveRow.Tag
            HealItemList.Remove(dc)
            grdHealItem.ActiveRow.Delete(False)
            btnSaveSetting.Enabled = True
            IsDataDirty = True
        End If
    End Sub

    Public Sub PreviewAllData()
        If Not bwPreviewAllData.IsBusy Then
            preview_year = PreViewYM.Year
            preview_month = PreViewYM.Month
            pb.ShowLoadingBar("預覽載入...")
            bwPreviewAllData.RunWorkerAsync()
        End If

    End Sub

    Private Sub btnPreviewReceipt_Click(sender As Object, e As EventArgs) Handles btnPreviewReceipt.Click
        If Not bwPreviewReceipt.IsBusy Then
            preview_year = PreViewYM.Year
            preview_month = PreViewYM.Month
            pb.ShowLoadingBar("預覽載入...")
            bwPreviewReceipt.RunWorkerAsync()
        End If
    End Sub


    Private Sub bwPreviewReceipt_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwPreviewReceipt.DoWork
        Dim HasSheetClaim = ReceiptList.Where(Function(p) p.ReceiptType = "SHEET" AndAlso p.IsChecked).Any
        Dim HasReceiptClaim = ReceiptList.Where(Function(p) p.ReceiptType = "RECEIPT" AndAlso p.IsChecked).Any
        Dim HasSpecialItem = ReceiptList.Where(Function(p) p.ReceiptType = "SPECIAL" AndAlso p.IsChecked).Any
        Dim HasSecretGarden = ReceiptList.Where(Function(p) p.ReceiptType = "SECRET" AndAlso p.IsChecked).Any
        e.Result = OrderFilterFactory.instance.GetPreviewReceipt(DateType, preview_year, preview_month, HasSpecialItem, HasSheetClaim, HasReceiptClaim, HasSecretGarden)

        'Select Case DateType
        '    Case enuDateType.OrderDate
        '        e.Result = OrderFilterFactory.instance.GetPreviewReceipt(preview_year, preview_month, HasSpecialItem, HasSheetClaim, HasReceiptClaim)
        '    Case enuDateType.PaymentDate
        '        e.Result = OrderFilterFactory.instance.GetPreviewReceipt_PaymentDate(preview_year, preview_month, HasSpecialItem, HasSheetClaim, HasReceiptClaim)
        'End Select

    End Sub

    Public Sub FormClosingClearingComponents()
        bwInitLoad = Nothing
        bwPreviewReceipt = Nothing
        bwUpdate = Nothing
        pb.Hide()
    End Sub

    Private Sub PreViewYM_MonthSelectChangeCommented1(sender As Object, e As EventArgs)
        preview_month = PreViewYM.Month
    End Sub

    Private Sub PreViewYM_YearValueChanged1(sender As Object, e As EventArgs)
        preview_year = PreViewYM.Year
    End Sub

    Private Sub bwPreviewReceipt_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwPreviewReceipt.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst = e.Result
                        LoadPreview_Receipt(lst)
                    End Sub)
    End Sub

    Sub LoadPreview_Receipt(sender As Object)
        Dim lst As List(Of v_OrderFilter_Receipt) = sender
        dsPreview_Receipt.Rows.Clear()
        dsPreview_Receipt.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdPreview_Receipt.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("order_num", dc.order_num)
            dr.SetCellValue("cust_name", dc.cust_name)
            dr.SetCellValue("order_date", dc.order_date.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("sale_price", dc.sale_price)
            dr.SetCellValue("payment", dc.payment)
            dr.SetCellValue("create_user", dc.create_user)

            dr.SetCellValue("HasSpecialItem", dc.HasSpecialItem)
            dr.SetCellValue("HasSheetClaim", dc.HasSheetClaim)
            dr.SetCellValue("HasReceiptClaim", dc.HasReceiptClaim)
            dr.SetCellValue("HasSecretGarden", dc.HasSecretGarden)
            gr.Update()
        Next

        'If sender.GetType() Is GetType(List(Of v_OrderFilter_Receipt)) Then
        '    Dim lst As List(Of v_OrderFilter_Receipt) = sender
        '    dsPreview_Receipt.Rows.Clear()
        '    dsPreview_Receipt.Rows.SetCount(lst.Count)
        '    For i As Integer = 0 To lst.Count - 1
        '        Dim gr = grdPreview_Receipt.Rows(i)
        '        Dim dr As UltraDataRow = gr.ListObject
        '        Dim dc = lst(i)
        '        gr.Tag = dc
        '        dr.Tag = dc
        '        dr.SetCellValue("order_num", dc.order_num)
        '        dr.SetCellValue("cust_name", dc.cust_name)
        '        dr.SetCellValue("order_date", dc.order_date.ToString("yyyy年MM月dd日"))
        '        dr.SetCellValue("sale_price", dc.sale_price)
        '        dr.SetCellValue("payment", dc.payment)
        '        dr.SetCellValue("create_user", dc.create_user)

        '        dr.SetCellValue("HasSpecialItem", dc.HasSpecialItem)
        '        dr.SetCellValue("HasSheetClaim", dc.HasSheetClaim)
        '        dr.SetCellValue("HasReceiptClaim", dc.HasReceiptClaim)
        '        gr.Update()
        '    Next
        'ElseIf sender.GetType() Is GetType(List(Of v_order_payment)) Then
        '    Dim lst As List(Of v_order_payment) = sender
        '    dsPreview_Receipt.Rows.Clear()
        '    dsPreview_Receipt.Rows.SetCount(lst.Count)
        '    For i As Integer = 0 To lst.Count - 1
        '        Dim gr = grdPreview_Receipt.Rows(i)
        '        Dim dr As UltraDataRow = gr.ListObject
        '        Dim dc = lst(i)
        '        gr.Tag = dc
        '        dr.Tag = dc
        '        dr.SetCellValue("order_num", dc.order_num)
        '        dr.SetCellValue("cust_name", dc.cust_name)
        '        dr.SetCellValue("order_date", dc.payment_date.Value.ToString("yyyy年MM月dd日"))
        '        dr.SetCellValue("sale_price", dc.sale_price)
        '        dr.SetCellValue("payment", dc.payment)
        '        dr.SetCellValue("create_user", dc.create_user)

        '        dr.SetCellValue("HasSpecialItem", dc.HasSpecialItem)
        '        dr.SetCellValue("HasSheetClaim", dc.HasSheetClaim)
        '        dr.SetCellValue("HasReceiptClaim", dc.HasReceiptClaim)
        '        gr.Update()
        '    Next
        'End If


        UpdatePreviewInfo()
    End Sub

    Private Sub grdOrderNumber_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdOrderNumber.InitializeLayout

    End Sub

    Private Sub btnPreviewPaymentType_Click(sender As Object, e As EventArgs) Handles btnPreviewPaymentType.Click
        If Not bwPreviewPaymentType.IsBusy Then
            preview_year = PreViewYM.Year
            preview_month = PreViewYM.Month
            pb.ShowLoadingBar("預覽載入...")
            bwPreviewPaymentType.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwPreviewPaymentType_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwPreviewPaymentType.DoWork
        e.Result = OrderFilterFactory.instance.GetPreviewPaymentTypes(DateType, preview_year, preview_month, PaymentTypes_Init)
    End Sub

    Private Sub bwPreviewPaymentType_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwPreviewPaymentType.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst = e.Result
                        LoadPreview_PaymentType(lst)
                    End Sub)
    End Sub

    Sub LoadPreview_PaymentType(sender As Object)
        Dim lst As List(Of v_order_list) = sender
        dsPreview_PaymentType.Rows.Clear()
        dsPreview_PaymentType.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdPreview_PaymentType.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("order_num", dc.order_num)
            dr.SetCellValue("cust_name", dc.cust_name)
            dr.SetCellValue("order_date", dc.order_date.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("sale_price", dc.sale_price)
            dr.SetCellValue("payment", dc.payment)
            dr.SetCellValue("create_user", dc.create_user)
            dr.SetCellValue("Comment", dc.Comment)
            gr.Update()
        Next

        UpdatePreviewInfo()
    End Sub

    Private Sub btnPreviewHealItem_Click(sender As Object, e As EventArgs) Handles btnPreviewHealItem.Click
        If Not bwPreviewHealItem.IsBusy Then
            preview_year = PreViewYM.Year
            preview_month = PreViewYM.Month
            pb.ShowLoadingBar("預覽載入...")
            bwPreviewHealItem.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwPreviewHealItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwPreviewHealItem.DoWork
        e.Result = OrderFilterFactory.instance.GetPreviewHealItems(DateType, preview_year, preview_month, HealItemList)

        'Select Case DateType
        '    Case enuDateType.OrderDate

        '    Case enuDateType.PaymentDate
        '        e.Result = OrderFilterFactory.instance.GetPreviewHealItems_PaymentType(preview_year, preview_month, HealItemList)
        'End Select

    End Sub

    Private Sub bwPreviewHealItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwPreviewHealItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst = e.Result
                        LoadPreview_HealItem(lst)
                    End Sub)
    End Sub

    Sub LoadPreview_HealItem(sender As Object)
        Dim lst As List(Of v_order_list) = CType(sender, List(Of v_order_list)).OrderBy(Function(p) p.order_date).ToList()
        dsPreview_HealItem.Rows.Clear()
        dsPreview_HealItem.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdPreview_HealItem.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("order_num", dc.order_num)
            dr.SetCellValue("cust_name", dc.cust_name)
            dr.SetCellValue("order_date", dc.order_date.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("sale_price", dc.sale_price)
            dr.SetCellValue("payment", dc.payment)
            dr.SetCellValue("create_user", dc.create_user)
            dr.SetCellValue("Comment", dc.Comment)
            gr.Update()
        Next

        UpdatePreviewInfo()
    End Sub

    Private Sub bwPreviewAllData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwPreviewAllData.DoWork
        Dim HasSheetClaim = ReceiptList.Where(Function(p) p.ReceiptType = "SHEET" AndAlso p.IsChecked).Any
        Dim HasReceiptClaim = ReceiptList.Where(Function(p) p.ReceiptType = "RECEIPT" AndAlso p.IsChecked).Any
        Dim HasSpecialItem = ReceiptList.Where(Function(p) p.ReceiptType = "SPECIAL" AndAlso p.IsChecked).Any
        Dim HasSecretGarden = ReceiptList.Where(Function(p) p.ReceiptType = "SECRET" AndAlso p.IsChecked).Any

        Dim previewReceipt = OrderFilterFactory.instance.GetPreviewReceipt(DateType, preview_year, preview_month, HasSpecialItem, HasSheetClaim, HasReceiptClaim, HasSecretGarden)
        Dim previewHealItem = OrderFilterFactory.instance.GetPreviewHealItems(DateType, preview_year, preview_month, HealItemList)
        Dim previewPaymentType = OrderFilterFactory.instance.GetPreviewPaymentTypes(DateType, preview_year, preview_month, PaymentTypes_Init)
        e.Result = New Object() {previewReceipt, previewHealItem, previewPaymentType}

    End Sub

    Private Sub bwPreviewAllData_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwPreviewAllData.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim objs As Object() = e.Result
                        LoadPreview_Receipt(objs(0))
                        LoadPreview_HealItem(objs(1))
                        LoadPreview_PaymentType(objs(2))
                        btnPreviewCustomer.PerformClick()
                        pb.Hide()
                    End Sub)
    End Sub

    Private _CustIdList As List(Of OrderFilter_Cust_CustID) = New List(Of OrderFilter_Cust_CustID)
    Public Property CustIDList() As List(Of OrderFilter_Cust_CustID)
        Get
            Return _CustIdList
        End Get
        Set(ByVal value As List(Of OrderFilter_Cust_CustID))
            _CustIdList = value
        End Set
    End Property

    Private Sub btnAddCust_CustID_Click(sender As Object, e As EventArgs) Handles btnAddCust_CustID.Click
        Dim frm As New frm客戶清單 ' Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                cust_id = cust.cust_id
                Dim newItem As New OrderFilter_Cust_CustID
                newItem.CustID = Guid.NewGuid
                newItem.FilterNameID = FilterNameID
                newItem.cust_id = cust.cust_id
                newItem.cust_name = cust.cust_name
                CustIDList.Add(newItem)
                btnSaveSetting.Enabled = True
                IsDataDirty = True

                LoadCustIDList()
            End If
        End If
    End Sub

    Sub LoadCustIDList()
        Dim lst = CustIDList.OrderBy(Function(p) p.cust_id).ToList()
        dsCust_CustID.Rows.Clear()
        dsCust_CustID.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdCust_CustID.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As OrderFilter_Cust_CustID = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            With dr
                .SetCellValue("cust_id", dc.cust_id)
                .SetCellValue("cust_name", dc.cust_name)
            End With
            gr.Update()
        Next
    End Sub

    Private Sub btnRemoveCust_CustID_Click(sender As Object, e As EventArgs) Handles btnRemoveCust_CustID.Click
        If grdCust_CustID.ActiveRow IsNot Nothing Then
            Dim dc As OrderFilter_Cust_CustID = grdCust_CustID.ActiveRow.Tag
            CustIDList.Remove(dc)
            grdCust_CustID.ActiveRow.Delete(False)

            btnSaveSetting.Enabled = True
            IsDataDirty = True
        End If
    End Sub

    Private Sub grdCust_CustID_Paint(sender As Object, e As PaintEventArgs) Handles grdCust_CustID.Paint
        If grdCust_CustID.ActiveRow IsNot Nothing Then
            btnRemoveCust_CustID.Enabled = True
        Else
            btnRemoveCust_CustID.Enabled = False
        End If
    End Sub

    Private Sub grdCust_HealItem_Paint(sender As Object, e As PaintEventArgs) Handles grdCust_HealItem.Paint
        If grdCust_HealItem.ActiveRow IsNot Nothing Then
            btnRemoveCust_HealItem.Enabled = True
        Else
            btnRemoveCust_HealItem.Enabled = False
        End If
    End Sub

    Private _Cust_HealItemList As List(Of OrderFilter_Cust_HealItem) = New List(Of OrderFilter_Cust_HealItem)
    Public Property Cust_HealItemList() As List(Of OrderFilter_Cust_HealItem)
        Get
            Return _Cust_HealItemList
        End Get
        Set(ByVal value As List(Of OrderFilter_Cust_HealItem))
            _Cust_HealItemList = value
        End Set
    End Property

    Private Sub btnAddCust_HealItem_Click(sender As Object, e As EventArgs) Handles btnAddCust_HealItem.Click
        Dim frm As New frm療程項目選單
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim healItem = frm.HealItem
            Dim healMaster = frm.HealMaster
            Dim healNo As String = frm.HealNo
            Dim masterName As String = frm.MasterName
            Dim healItemNo As String = frm.HealItemNo
            Dim itemName As String = frm.ItemName
            Dim fullName As String = frm.FullName
            If Cust_HealItemList.Where(Function(p) p.heal_no = healNo AndAlso p.heal_item_no = heal_item_no).Any Then
                MessageBox.Show(LangTo("療程項目已經存在"), LangTo("系統提示"), MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim newItem As New OrderFilter_Cust_HealItem
            newItem.HealItemID = Guid.NewGuid
            newItem.FilterNameID = FilterNameID
            newItem.heal_no = healNo
            newItem.heal_item_no = healItemNo
            newItem.master_name = masterName
            newItem.item_name = itemName
            newItem.full_name = fullName
            Cust_HealItemList.Add(newItem)

            btnSaveSetting.Enabled = True
            IsDataDirty = True

            LoadCust_HealItems()
        End If
    End Sub

    Sub LoadCust_HealItems()
        dsCust_HealItem.Rows.Clear()
        Dim lst = Cust_HealItemList.OrderBy(Function(p) p.heal_item_no).ToList
        dsCust_HealItem.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdCust_HealItem.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As OrderFilter_Cust_HealItem = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("heal_item_no", dc.heal_item_no)
            dr.SetCellValue("full_name", dc.full_name)
            gr.Update()
        Next
    End Sub

    Private Sub btnRemoveCust_HealItem_Click(sender As Object, e As EventArgs) Handles btnRemoveCust_HealItem.Click
        If grdCust_HealItem.ActiveRow IsNot Nothing Then
            Dim dc As OrderFilter_Cust_HealItem = grdCust_HealItem.ActiveRow.Tag
            Cust_HealItemList.Remove(dc)
            grdCust_HealItem.ActiveRow.Delete(False)

            btnSaveSetting.Enabled = True
            IsDataDirty = True
        End If
    End Sub

    Private Sub grdCust_PaymentType_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdCust_PaymentType.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                Dim dc As OrderFilter_Cust_PaymentType = e.Cell.Row.Tag
                dc.IsChecked = e.Cell.Value
        End Select

        btnSaveSetting.Enabled = True
        IsDataDirty = True
    End Sub

    Private Sub grdCust_PaymentType_CellChange(sender As Object, e As CellEventArgs) Handles grdCust_PaymentType.CellChange
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                CType(sender, UltraGrid).PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub grdCust_Receipt_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdCust_Receipt.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                Dim dc As OrderFilter_Cust_Receipt = e.Cell.Row.Tag
                dc.IsChecked = e.Cell.Value
        End Select

        btnSaveSetting.Enabled = True
        IsDataDirty = True
    End Sub

    Private Sub grdCust_Receipt_CellChange(sender As Object, e As CellEventArgs) Handles grdCust_Receipt.CellChange
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                CType(sender, UltraGrid).PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub btnPreviewCustomer_Click(sender As Object, e As EventArgs) Handles btnPreviewCustomer.Click
        If Not bwPreviewCustomer.IsBusy Then
            preview_year = PreViewYM.Year
            preview_month = PreViewYM.Month
            pb.ShowLoadingBar(LangTo("預覽載入..."))
            bwPreviewCustomer.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwPreviewCustomer_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwPreviewCustomer.DoWork
        e.Result = OrderFilterFactory.instance.GetPreviewCustomer(DateType, preview_year, preview_month, CustIDList, Cust_PaymentTypeList, Cust_ReceiptList, Cust_HealItemList)
    End Sub

    Private Sub bwPreviewCustomer_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwPreviewCustomer.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of customer) = e.Result
                        loadpreview_Customer(lst)
                        pb.Hide()
                    End Sub)
    End Sub


    Sub loadpreview_Customer(custList As List(Of customer))
        dsPreview_CustList.Rows.Clear()
        dsPreview_CustList.Rows.SetCount(custList.Count)
        For i As Integer = 0 To custList.Count - 1
            Dim gr = grdPreview_CustList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As customer = custList(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("cust_id", dc.cust_id)
            dr.SetCellValue("cust_name", dc.cust_name)
            gr.Update()
        Next

        If Not bwPreview_Cust_LoadOrder.IsBusy Then
            pb.ShowLoadingBar(LangTo("載入訂單中..."))
            bwPreview_Cust_LoadOrder.RunWorkerAsync(custList)
        End If

    End Sub

    Private Sub bwPreview_Cust_LoadOrder_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwPreview_Cust_LoadOrder.DoWork
        Dim custList As List(Of customer) = e.Argument
        e.Result = OrderFilterFactory.instance.GetPreviewCustOrdersByCustId(DateType, preview_year, preview_month, custList)
    End Sub

    Private Sub bwPreview_Cust_LoadOrder_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwPreview_Cust_LoadOrder.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim lst As List(Of v_order_list) = e.Result
                        LoadCust_Orders(lst)
                        UpdatePreviewInfo()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadCust_Orders(lst As List(Of v_order_list))
        dsPreviewCustDisplayOrders.Rows.Clear()
        dsPreviewCustDisplayOrders.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdPreviewCustOrders.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As v_order_list = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("order_num", dc.order_num)
            dr.SetCellValue("cust_name", dc.cust_name)
            dr.SetCellValue("sale_price", dc.sale_price)
            dr.SetCellValue("payment", dc.payment)
            dr.SetCellValue("create_user", dc.create_user)
            dr.SetCellValue("order_date", dc.order_date.ToString("yyyy年MM月dd日"))

            gr.Update()
        Next
    End Sub
End Class
