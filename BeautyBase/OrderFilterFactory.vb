Imports BeautyDAL
Imports BeautyBase.Factory
Imports System.Text
Imports cogcc

Public Class OrderFilterFactory
    Implements IDisposable

    Public Enum enuDateType
        OrderDate
        PaymentDate
    End Enum

    Shared _instance As OrderFilterFactory
    Dim db As OrderFilterClassesDataContext
    Public Shared Function instance() As OrderFilterFactory
        If _instance Is Nothing Then
            _instance = New OrderFilterFactory
        End If
        Return _instance
    End Function

    Sub New()
        db = New OrderFilterClassesDataContext(ConnStr)
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: dispose managed state (managed objects).
                If db IsNot Nothing Then
                    db.Dispose()
                End If
            End If

            ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
            ' TODO: set large fields to null.
            db = Nothing
            _instance = Nothing
        End If
        Me.disposedValue = True
    End Sub

    ' TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
    'Protected Overrides Sub Finalize()
    '    ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
    '    Dispose(False)
    '    MyBase.Finalize()
    'End Sub

    ' This code added by Visual Basic to correctly implement the disposable pattern.
    Public Sub Dispose() Implements IDisposable.Dispose
        ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

    Public Function GetFilterNameList() As List(Of OrderFilter_Name)
        Return db.OrderFilter_Names.ToList()
    End Function

    Function EixstsFilterName(sender As OrderFilter_Name) As Boolean
        Dim FilterName As String = Trim(sender.FilterName & "").ToUpper()
        Dim NameID = sender.FilterNameID

        Dim retVal = db.OrderFilter_Names.Where(Function(p) p.FilterName = FilterName AndAlso p.FilterNameID <> NameID).Any
        Return retVal
    End Function
    Public Function UpdateFilterName(sender As OrderFilter_Name) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Select Case sender.RecordState
                Case BaseBeauty.enuRecordState.Inserted
                    If EixstsFilterName(sender) Then
                        Throw New Exception(LanguageTo("相同名稱已存在"))
                    End If
                    Dim qry = db.OrderFilter_Names.Where(Function(p) p.FilterNameID = sender.FilterNameID).FirstOrDefault
                    If qry IsNot Nothing Then
                        Throw New Exception("FilterNameID已存在")
                    End If
                    db.OrderFilter_Names.InsertOnSubmit(sender)
                    db.SubmitChanges()
                Case BaseBeauty.enuRecordState.Modified
                    If EixstsFilterName(sender) Then
                        Throw New Exception(LanguageTo("相同名稱已存在"))
                    End If

                    Dim qry = db.OrderFilter_Names.Where(Function(p) p.FilterNameID = sender.FilterNameID).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.FilterName = sender.FilterName
                        qry.FilterDescription = sender.FilterDescription
                        qry.UpdateUser = sender.UpdateUser
                        qry.UpdateDate = sender.UpdateDate
                        qry.ActionDate = sender.ActionDate
                        qry.ActionUser = sender.ActionUser
                        db.SubmitChanges()
                        db.SubmitChanges()
                    Else
                        Throw New Exception("找不到FilterNameID")
                    End If

                Case BaseBeauty.enuRecordState.Deleted
                    Dim qry = db.OrderFilter_Names.Where(Function(p) p.FilterNameID = sender.FilterNameID).FirstOrDefault
                    If qry IsNot Nothing Then
                        db.OrderFilter_Names.DeleteOnSubmit(qry)
                        db.SubmitChanges()
                    End If
            End Select
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function GetPaymentTypes(FilterNameID As Guid) As List(Of sys_payment_type)
        Dim sb As New StringBuilder
        sb.Append(" SELECT p.* ")
        sb.Append(" , CASE WHEN pt.PaymentID IS NOT NULL THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END as IsChecked ")
        sb.Append(" FROM sys_payment_type p ")
        sb.Append(String.Format(" LEFT JOIN OrderFilter_PaymentType pt ON pt.payment_type = p.payment_type aND FilterNameID = '{0}' ", FilterNameID))
        Dim retVal = SQLtoLinqCollection(Of sys_payment_type)(sb.ToString())
        Return retVal
    End Function

    Function GetCust_PaymentTypes(FilterNameID As Guid) As List(Of OrderFilter_Cust_PaymentType)
        Dim sb As New StringBuilder
        sb.Append(" SELECT ISNULL(pt.PaymentID, NewID()) As PaymentID, ISNULL(pt.FilterNameID,'{0}') As FilterNameID ")
        sb.Append(" ,p.payment_type, p.Description ")
        sb.Append(" , CASE WHEN pt.PaymentID IS NOT NULL THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END as IsChecked  ")
        sb.Append(" FROM sys_payment_type p  ")
        sb.Append(" LEFT JOIN OrderFilter_Cust_PaymentType pt ON pt.payment_type = p.payment_type AND FilterNameID = '{0}' ")
        Dim retVal = SQLtoLinqCollection(Of OrderFilter_Cust_PaymentType)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal
    End Function

    Function GetReceipts(FilterNameID As Guid) As List(Of OrderFilter_Receipt)

        Dim sb As New StringBuilder
        sb.Append(" SELECT T.*, ISNULL(R.ReceiptID, NewID()) ReceiptID, ISNULL(R.FilterNameID,'{0}') FilterNameID ")
        sb.Append(" , CASE WHEN R.ReceiptID IS NOT NULL THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END IsChecked ")
        sb.Append(" FROM sys_receipt_type T ")
        sb.Append(" LEFT JOIN OrderFilter_Receipt R ON R.ReceiptType = T.ReceiptType AND R.FilterNameID = '{0}'  ")
        sb.Append(" ORDER BY CASE WHEN T.ReceiptType = 'SECRET' THEN 99 ELSE 10 END ")
        Dim retVal = SQLtoLinqCollection(Of OrderFilter_Receipt)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal
    End Function

    Function GetCustReceipts(FilterNameID As Guid) As List(Of OrderFilter_Cust_Receipt)

        Dim sb As New StringBuilder
        sb.Append(" SELECT T.*, ISNULL(R.ReceiptID, NewID()) ReceiptID, ISNULL(R.FilterNameID,'{0}') FilterNameID ")
        sb.Append(" , CASE WHEN R.ReceiptID IS NOT NULL THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END IsChecked ")
        sb.Append(" FROM sys_receipt_type T ")
        sb.Append(" LEFT JOIN OrderFilter_Cust_Receipt R ON R.ReceiptType = T.ReceiptType AND R.FilterNameID = '{0}'  ")
        sb.Append(" ORDER BY CASE WHEN T.ReceiptType = 'SECRET' THEN 99 ELSE 10 END")

        Dim retVal = SQLtoLinqCollection(Of OrderFilter_Cust_Receipt)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal
    End Function


    Function getOrderNumbers(FilterNameID As Guid) As List(Of OrderFilter_OrderNumber)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT o.*, c.cust_name, ord.payable_amount As sale_price ")
        sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num),0) As payment ")
        sb.Append(" , ord.create_date As order_date  ")
        sb.Append(" , emp.emp_name As create_user ")
        sb.Append(" from OrderFilter_OrderNumber o ")
        sb.Append(" LEFT JOIN ord010 ord ON ord.order_num = o.order_num ")
        sb.Append(" LEFT JOIN customer c ON c.cust_id = ord.cust_id ")
        sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id  ")
        sb.Append(" WHERE o.FilterNameID = '{0}' ")

        Dim retVal = SQLtoLinqCollection(Of OrderFilter_OrderNumber)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Function getOrderNumbers_PaymentDate(FilterNameID As Guid, yr As Integer, mn As Integer) As List(Of OrderFilter_OrderNumber)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT o.*, c.cust_name, ord.payable_amount As sale_price ")
        sb.Append(String.Format(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num AND YEAR(create_date) = {0} AND MONTH(create_date) = {1} ),0) As payment ", yr, mn))
        sb.Append(" , ord.create_date As order_date  ")
        sb.Append(" , emp.emp_name As create_user ")
        sb.Append(" from OrderFilter_OrderNumber o ")
        sb.Append(" LEFT JOIN ord010 ord ON ord.order_num = o.order_num ")
        sb.Append(" LEFT JOIN customer c ON c.cust_id = ord.cust_id ")
        sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id  ")
        sb.Append(" WHERE o.FilterNameID = '{0}' ")

        Dim retVal = SQLtoLinqCollection(Of OrderFilter_OrderNumber)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Function getHealItems(FilterNameID As Guid) As List(Of OrderFilter_HealItem)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT h.*, itm.item_name, m.item_name As master_name, RTRIM(ISNULL(m.item_name,'')) + '/' + RTRIM(ISNULL(itm.item_name,'')) As full_name FROM OrderFilter_HealItem h ")
        sb.Append(" LEFT JOIN heal_item itm ON itm.heal_item_no = h.heal_item_no ")
        sb.Append(" LEFT JOIN heal_master m ON m.heal_no = h.heal_no ")
        sb.Append(" WHERE h.FilterNameID = '{0}' ")
        Dim retVal = SQLtoLinqCollection(Of OrderFilter_HealItem)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal
    End Function

    Function getCustHealItems(FilterNameID As Guid) As List(Of OrderFilter_Cust_HealItem)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT h.*, itm.item_name, m.item_name As master_name, RTRIM(ISNULL(m.item_name,'')) + '/' + RTRIM(ISNULL(itm.item_name,'')) As full_name ")
        sb.Append(" FROM OrderFilter_Cust_HealItem h ")
        sb.Append(" LEFT JOIN heal_item itm ON itm.heal_item_no = h.heal_item_no ")
        sb.Append(" LEFT JOIN heal_master m ON m.heal_no = h.heal_no ")
        sb.Append(" WHERE h.FilterNameID = '{0}' ")
        Dim retVal = SQLtoLinqCollection(Of OrderFilter_Cust_HealItem)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal
    End Function

    Function getCust_CustIDs(FilterNameID As Guid) As List(Of OrderFilter_Cust_CustID)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT c1.*, c2.cust_name FROM OrderFilter_Cust_CustID c1 ")
        sb.Append(" LEFT JOIN customer c2 ON c2.cust_id = c1.cust_id ")
        sb.Append(" WHERE c1.FilterNameID = '{0}' ")
        Dim retVal = SQLtoLinqCollection(Of OrderFilter_Cust_CustID)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal
    End Function


    Function UpdateOrderFilter(FilterNameID As Guid, paymentTypeList As List(Of OrderFilter_PaymentType) _
                               , orderNumberList As List(Of OrderFilter_OrderNumber) _
                               , receiptList As List(Of OrderFilter_Receipt) _
                               , healItemList As List(Of OrderFilter_HealItem) _
                               , custIDList As List(Of OrderFilter_Cust_CustID) _
                               , custHealItemList As List(Of OrderFilter_Cust_HealItem) _
                               , custPaymentTypeList As List(Of OrderFilter_Cust_PaymentType) _
                               , custReceiptList As List(Of OrderFilter_Cust_Receipt)
                               ) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim server_time As DateTime = Factory.ServerDateTime
        If db.Connection.State = ConnectionState.Open Then
            db.Connection.Close()
        End If
        db.Connection.Open()
        db.Transaction = db.Connection.BeginTransaction
        Try
            Dim qryFilterName = db.OrderFilter_Names.Where(Function(p) p.FilterNameID = FilterNameID).FirstOrDefault()
            If qryFilterName IsNot Nothing Then
                qryFilterName.ActionUser = CurrentUser.instance.LoginInfo.emp_name
                qryFilterName.ActionDate = server_time
            End If

            Dim qryPaymentTypes = db.OrderFilter_PaymentTypes.Where(Function(p) p.FilterNameID = FilterNameID).ToList()
            db.OrderFilter_PaymentTypes.DeleteAllOnSubmit(qryPaymentTypes)
            For Each item In paymentTypeList
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_PaymentTypes.InsertAllOnSubmit(paymentTypeList)

            db.OrderFilter_OrderNumbers.DeleteAllOnSubmit(db.OrderFilter_OrderNumbers.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            For Each item In orderNumberList
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_OrderNumbers.InsertAllOnSubmit(orderNumberList)

            db.OrderFilter_Receipts.DeleteAllOnSubmit(db.OrderFilter_Receipts.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            For Each item In receiptList
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_Receipts.InsertAllOnSubmit(receiptList)

            db.OrderFilter_HealItems.DeleteAllOnSubmit(db.OrderFilter_HealItems.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            For Each item In healItemList
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_HealItems.InsertAllOnSubmit(healItemList)

            'Cust_CustID
            db.OrderFilter_Cust_CustIDs.DeleteAllOnSubmit(db.OrderFilter_Cust_CustIDs.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            For Each item In custIDList
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_Cust_CustIDs.InsertAllOnSubmit(custIDList)
            'Cust_HealItem
            db.OrderFilter_Cust_HealItems.DeleteAllOnSubmit(db.OrderFilter_Cust_HealItems.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            For Each item In custHealItemList
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_Cust_HealItems.InsertAllOnSubmit(custHealItemList)
            'Cust_PyamentType
            db.OrderFilter_Cust_PaymentTypes.DeleteAllOnSubmit(db.OrderFilter_Cust_PaymentTypes.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            Dim qryCustPaymentType = custPaymentTypeList.Where(Function(p) p.IsChecked).ToList()
            For Each item In qryCustPaymentType
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_Cust_PaymentTypes.InsertAllOnSubmit(qryCustPaymentType)

            'Cust_Receipt
            db.OrderFilter_Cust_Receipts.DeleteAllOnSubmit(db.OrderFilter_Cust_Receipts.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            Dim qryCustReceipt = custReceiptList.Where(Function(p) p.IsChecked).ToList()
            For Each item In qryCustReceipt
                item.FilterNameID = FilterNameID
            Next
            db.OrderFilter_Cust_Receipts.InsertAllOnSubmit(qryCustReceipt)

            db.SubmitChanges()

            db.Transaction.Commit()
            rs.IsSuccess = True
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If db.Connection IsNot Nothing AndAlso db.Connection.State <> ConnectionState.Closed Then
                db.Connection.Close()
            End If
        End Try
        Return rs
    End Function

    Public Function GetPreviewReceipt(dateType As enuDateType, yr As Integer, mon As Integer, HasSpecialItem As Boolean, HasSheetClaim As Boolean, HasReceiptClaim As Boolean, HasSecretGarden As Boolean) As List(Of v_OrderFilter_Receipt)
        Dim retVal As New List(Of v_OrderFilter_Receipt)
        Select Case dateType
            Case enuDateType.OrderDate
                retVal = db.v_OrderFilter_Receipts.Where(Function(p) p.order_date.Year = yr AndAlso p.order_date.Month = mon).ToList()

            Case enuDateType.PaymentDate
                Dim dbM As New BeautyDCDataContext(db.Connection.ConnectionString)
                Dim order_numbers = dbM.ord010_payments.Where(Function(p) p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).Select(Function(p) p.order_num).Distinct().ToList()
                retVal = db.v_OrderFilter_Receipts.Where(Function(p) order_numbers.Contains(p.order_num)).ToList()

        End Select

        retVal = retVal.Where(Function(p) (HasSpecialItem AndAlso p.HasSpecialItem.HasValue AndAlso p.HasSpecialItem.Value = HasSpecialItem) _
                                   OrElse (HasSheetClaim AndAlso p.HasSheetClaim.HasValue AndAlso p.HasSheetClaim.Value = HasSheetClaim) _
                                   OrElse (HasReceiptClaim AndAlso p.HasReceiptClaim.HasValue AndAlso p.HasReceiptClaim.Value = HasReceiptClaim) _
                                   OrElse (HasSecretGarden AndAlso p.HasSecretGarden = HasSecretGarden)
                                   ).ToList()

        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Public Function GetPreviewReceipt_PaymentDate(yr As Integer, mon As Integer, HasSpecialItem As Boolean, HasSheetClaim As Boolean, HasReceiptClaim As Boolean) As List(Of v_order_payment)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT ord.* ")
        sb.Append(" , CASE WHEN EXISTS(SELECT * FROM ord020_items itm ")
        sb.Append(" JOIN prod010 prod ON prod.prod_no = itm.prod_no WHERE itm.orderP_num = ord.order_num ")
        sb.Append(" AND ISNULL(prod.special_item,0) = 1) THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END As HasSpecialItem ")
        sb.Append(" , CASE WHEN EXISTS(SELECT * FROM ord_receipt_log l WHERE l.order_num = ord.order_num AND l.log_type = 'SHEET') THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END As HasSheetClaim ")
        sb.Append(" , CASE WHEN EXISTS(SELECT * FROM ord_receipt_log l WHERE l.order_num = ord.order_num AND l.log_type = 'RECEIPT') THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END As HasReceiptClaim ")
        sb.Append(" FROM v_order_payment ord ")
        sb.Append(String.Format(" WHERE YEAR(ord.payment_date) = {0} AND MONTH(ord.payment_date) = {1} ", yr, mon))

        Dim lst = SQLtoLinqCollection(Of v_order_payment)(sb.ToString())

        lst = lst.Where(Function(p) (HasSpecialItem AndAlso p.HasSpecialItem = HasSpecialItem) _
                            OrElse (HasSheetClaim AndAlso p.HasSheetClaim = HasSheetClaim) _
                            OrElse (HasReceiptClaim AndAlso p.HasReceiptClaim = HasReceiptClaim)).ToList()

        Return lst.OrderBy(Function(p) p.payment_date).ToList()
    End Function

    Public Function GetPreviewPaymentTypes(DateType As enuDateType, yr As Integer, mon As Integer, params As List(Of sys_payment_type)) As List(Of v_order_list)
        Dim lst As New List(Of v_order_list)
        Dim dbM As New BeautyDCDataContext(ConnStr)
        Dim order_nums As New List(Of String)
        Select Case DateType
            Case enuDateType.OrderDate
                lst = db.v_order_lists.Where(Function(p) p.order_date.Year = yr AndAlso p.order_date.Month = mon).ToList()
                order_nums = lst.Select(Function(p) p.order_num).ToList()
            Case enuDateType.PaymentDate
                order_nums = dbM.ord010_payments.Where(Function(p) p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).Select(Function(p) p.order_num).Distinct().ToList()
                lst = db.v_order_lists.Where(Function(p) order_nums.Contains(p.order_num)).ToList()
        End Select

        Dim payment_types = params.Where(Function(p) p.IsChecked).Select(Function(p) p.payment_type).ToList()
        Dim payment_list As List(Of ord010_payment) = Nothing
        Select Case DateType
            Case enuDateType.PaymentDate
                payment_list = dbM.ord010_payments.Where(Function(p) order_nums.Contains(p.order_num) AndAlso payment_types.Contains(p.payment_type) AndAlso p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).ToList()
            Case Else
                payment_list = dbM.ord010_payments.Where(Function(p) order_nums.Contains(p.order_num) AndAlso payment_types.Contains(p.payment_type)).ToList()
        End Select

        For Each item In payment_list
            Dim payment_type = item.payment_type
            Dim qry = params.Where(Function(p) p.payment_type = payment_type).FirstOrDefault
            If qry IsNot Nothing Then
                item.payment_descr = qry.description
            End If
        Next
        Dim orders_payment = payment_list.Select(Function(p) p.order_num).Distinct()
        Dim retVal = lst.Where(Function(p) orders_payment.Contains(p.order_num)).ToList()
        For Each item In retVal
            Dim num = item.order_num
            Dim cmts = payment_list.Where(Function(p) p.order_num = num).Select(Function(p) p.payment_descr).ToList().Distinct()
            item.Comment = String.Join(",", cmts.ToArray())
        Next

        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Public Function GetPreviewPaymentTypes_PaymentDate(yr As Integer, mon As Integer, params As List(Of sys_payment_type)) As List(Of v_order_payment)

        'Dim order_nums = lst.Select(Function(p) p.order_num).ToList()
        Dim payment_types = params.Where(Function(p) p.IsChecked).Select(Function(p) p.payment_type).ToList()
        Dim lst = db.v_order_payments.Where(Function(p) p.payment_date.Value.Year = yr AndAlso p.payment_date.Value.Month = mon AndAlso payment_types.Contains(p.payment_type)).ToList()
        'Dim dbM As New BeautyDCDataContext(ConnStr)
        'Dim payment_list = dbM.ord010_payments.Where(Function(p) order_nums.Contains(p.order_num) AndAlso payment_types.Contains(p.payment_type)).ToList()
        'For Each item In payment_list
        '    Dim payment_type = item.payment_type
        '    Dim qry = params.Where(Function(p) p.payment_type = payment_type).FirstOrDefault
        '    If qry IsNot Nothing Then
        '        item.payment_descr = qry.description
        '    End If
        'Next

        'Dim orders_payment = payment_list.Select(Function(p) p.order_num).Distinct()
        Dim retVal = lst.OrderBy(Function(p) p.payment_date).ToList()
        For Each item In retVal
            item.comment = item.payment_type_descr
        Next

        Return retVal
    End Function

    Public Function GetPreviewHealItems(dateType As enuDateType, yr As Integer, mon As Integer, params As List(Of OrderFilter_HealItem)) As List(Of v_order_list)
        Dim lst As New List(Of v_ord010_item)
        Dim dbM As New BeautyDCDataContext(ConnStr)
        Dim order_nums = New List(Of String)
        Dim qryItems As List(Of ord010_item)

        Dim heal_item_nos = params.Where(Function(p) Not String.IsNullOrEmpty(p.heal_item_no)).Select(Function(p) p.heal_item_no).ToList()
        Dim heal_nos = params.Where(Function(p) String.IsNullOrEmpty(p.heal_item_no)).Select(Function(p) p.heal_no).ToList()

        Select Case dateType
            Case enuDateType.OrderDate
                lst = dbM.v_ord010_items.Where(Function(p) p.OrderDate.Year = yr AndAlso p.OrderDate.Month = mon).ToList()
                order_nums = lst.Select(Function(p) p.order_num).ToList()
                'Dim existsOrderNumbers = lst.Select(Function(p) p.order_num).ToList()
            Case enuDateType.PaymentDate
                order_nums = dbM.ord010_payments.Where(Function(p) p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).Select(Function(p) p.order_num).Distinct().ToList()
                lst = dbM.v_ord010_items.Where(Function(p) order_nums.Contains(p.order_num)).ToList()
        End Select

        Dim lst1 = (From l In lst
                    Where params.Where(Function(p) (
                                (Not String.IsNullOrEmpty(p.heal_item_no) AndAlso p.heal_item_no = l.heal_item_no) _
                                OrElse (String.IsNullOrEmpty(p.heal_item_no) AndAlso p.heal_no = l.heal_no)
                                ) AndAlso
                                (
                                 (p.HasRecordLog = "Y" AndAlso l.HasRecordLog.HasValue AndAlso l.HasRecordLog.Value) _
                                OrElse (p.HasRecordLog = "N" AndAlso l.HasRecordLog.HasValue AndAlso l.HasRecordLog.Value = False) _
                                OrElse (p.HasRecordLog = "")
                                )
                                ).Any _
                           AndAlso order_nums.Contains(l.order_num)
                                ).ToList()


        Dim pkeys = lst1.Select(Function(p) p.pkey).Distinct().ToList()
        Dim orderNums = lst1.Select(Function(p) p.order_num).Distinct().ToList()
        Dim retVal = db.v_order_lists.Where(Function(p) orderNums.Contains(p.order_num)).ToList()

        For Each item In retVal
            Dim pkey = item.pkey
            Dim itm = lst.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If itm IsNot Nothing Then
                'Dim heal_item_no = item.item.heal_item_no
                'Dim qry = params.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault()
                'Dim fullName As String = String.Format("{0}/{1}", itm.master_name, itm.item_name)
                'item.full_name = fullName
            End If
        Next

        For Each item In retVal
            Dim num = item.order_num
            Dim cmts = lst1.Where(Function(p) p.orderH_num = num).Select(Function(p) String.Format("{0}/{1}", p.master_name, p.item_name)).ToList().Distinct()
            item.Comment = String.Join(",", cmts.ToArray())
        Next

        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Public Function GetPreviewHealItems_PaymentType(yr As Integer, mon As Integer, params As List(Of OrderFilter_HealItem)) As List(Of v_order_payment)
        Dim lst = db.v_order_payments.Where(Function(p) p.payment_date.Value.Year = yr AndAlso p.payment_date.Value.Month = mon).ToList()


        Dim dbM As New BeautyDCDataContext(ConnStr)

        Dim heal_item_nos = params.Select(Function(p) p.heal_item_no).ToList()
        Dim order_nums = lst.Select(Function(p) p.order_num).ToList()
        Dim sb As New StringBuilder()
        sb.Append(" SELECT itm.*, dtl.heal_item_no FROM ord010_items itm ")
        sb.Append(" JOIN ord010 ord ON ord.order_num = itm.orderH_num ")
        sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
        sb.Append(" WHERE EXISTS(SELECT * FROM ord010_payment WHERE order_num = ord.order_num AND YEAR(create_date) = {0} AND MONTH(create_date) = {1} ) ")
        Dim qryItems = SQLtoLinqCollection(Of ord010_item)(String.Format(sb.ToString(), yr, mon)) ' db.ExecuteQuery(Of ord010_item)(sb.ToString(), yr, mon).ToList

        Dim item_list = qryItems.Where(Function(p) heal_item_nos.Contains(p.heal_item_no)).ToList()
        Dim num_list = item_list.Select(Function(p) p.orderH_num).Distinct()
        Dim retVal = lst.Where(Function(p) num_list.Contains(p.order_num)).ToList()

        For Each item In item_list
            Dim heal_item_no = item.heal_item_no
            Dim qry = params.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault()
            If qry IsNot Nothing Then
                item.full_name = qry.full_name
            End If
        Next

        For Each item In retVal
            Dim num = item.order_num
            Dim cmts = item_list.Where(Function(p) p.orderH_num = num).Select(Function(p) p.full_name).ToList().Distinct()
            item.comment = String.Join(",", cmts.ToArray())
        Next

        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Public Function GetOrderFilterDisplayList(FilterNameID As Guid, DateType As enuDateType, ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_OrderFilter_DisplayResult)
        Dim strDateType As String = ""
        Select Case DateType
            Case enuDateType.OrderDate
                strDateType = "O"
            Case enuDateType.PaymentDate
                strDateType = "P"
        End Select
        Dim retVAl = db.sp_OrderFilter_Display(FilterNameID, yr, mn, strDateType).ToList()

        Return retVAl.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Public Function GetOrderFilterDisplayPaymentList(FilterNameID As Guid, ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_OrderFilter_Display_PaymentResult)

        Dim retVAl = db.sp_OrderFilter_Display_Payment(FilterNameID, yr, mn).ToList()

        Return retVAl.OrderBy(Function(p) p.order_date).ToList()
    End Function


    Public Function ExistsFilterName(FilterNameID As Guid) As Boolean
        Dim retVal As Boolean = True
        retVal = db.OrderFilter_Names.Where(Function(p) p.FilterNameID = FilterNameID).Any
        Return retVal
    End Function

    Function getExceptionList(FilterNameID As Guid) As List(Of OrderFilter_Exception)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT o.*, c.cust_name, ord.payable_amount As sale_price ")
        sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num),0) As payment ")
        sb.Append(" , ord.create_date As order_date  ")
        sb.Append(" , emp.emp_name As create_user ")
        sb.Append(" from OrderFilter_Exception o ")
        sb.Append(" LEFT JOIN ord010 ord ON ord.order_num = o.order_num ")
        sb.Append(" LEFT JOIN customer c ON c.cust_id = ord.cust_id ")
        sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id  ")
        sb.Append(" WHERE o.FilterNameID = '{0}' ")

        Dim retVal = SQLtoLinqCollection(Of OrderFilter_Exception)(String.Format(sb.ToString(), FilterNameID.ToString()))
        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Public Function UpdateOrderFilterException(FilterNameID As Guid, lst As List(Of OrderFilter_Exception)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            db.OrderFilter_Exceptions.DeleteAllOnSubmit(db.OrderFilter_Exceptions.Where(Function(p) p.FilterNameID = FilterNameID).ToList())
            db.OrderFilter_Exceptions.InsertAllOnSubmit(lst)
            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message

        End Try
        Return rs
    End Function

    Public Function GetPreviewCustomer(DateType As enuDateType _
                                       , yr As Integer, mon As Integer _
                                       , custList As List(Of OrderFilter_Cust_CustID) _
                                       , paymentType As List(Of OrderFilter_Cust_PaymentType) _
                                       , receiptList As List(Of OrderFilter_Cust_Receipt) _
                                       , healItemList As List(Of OrderFilter_Cust_HealItem)) As List(Of customer)

        Dim customerList As New List(Of customer)
        For Each item In custList
            customerList.Add(New customer() With {.cust_id = item.cust_id, .cust_name = item.cust_name})
        Next
        Dim sysPaymentType As New List(Of sys_payment_type)
        For Each item In paymentType.Where(Function(p) p.IsChecked).ToList()
            sysPaymentType.Add(New sys_payment_type() With {.IsChecked = True, .payment_type = item.payment_type, .description = item.Description})
        Next
        Dim ptList = GetPreviewPaymentTypes(DateType, yr, mon, sysPaymentType)
        For Each item In ptList.Select(Function(p) New customer() With {.cust_id = p.cust_id, .cust_name = p.cust_name}).ToList().Distinct()
            If Not customerList.Where(Function(p) p.cust_id = item.cust_id).Any Then
                customerList.Add(item)
            End If
        Next

        Dim healItems As New List(Of OrderFilter_HealItem)
        For Each item In healItemList
            healItems.Add(New OrderFilter_HealItem() With {.heal_no = item.heal_no, .heal_item_no = item.heal_item_no})
        Next
        Dim hiList = GetPreviewHealItems(DateType, yr, mon, healItems)
        For Each item In hiList.Select(Function(p) New customer() With {.cust_id = p.cust_id, .cust_name = p.cust_name}).ToList().Distinct()
            If Not customerList.Where(Function(p) p.cust_id = item.cust_id).Any Then
                customerList.Add(item)
            End If
        Next

        Dim HasSpecialItem As Boolean, HasSheetClaim As Boolean, HasReceiptCliam As Boolean, HasSecretGarden As Boolean
        HasSpecialItem = receiptList.Where(Function(p) p.ReceiptType = "SPECIAL" AndAlso p.IsChecked).Any
        HasSheetClaim = receiptList.Where(Function(p) p.ReceiptType = "SHEET" AndAlso p.IsChecked).Any
        HasReceiptCliam = receiptList.Where(Function(p) p.ReceiptType = "RECEIPT" AndAlso p.IsChecked).Any
        HasSecretGarden = receiptList.Where(Function(p) p.ReceiptType = "SECRET" AndAlso p.IsChecked).Any

        Dim rptList = GetPreviewReceipt(DateType, yr, mon, HasSpecialItem, HasSheetClaim, HasReceiptCliam, HasSecretGarden)
        For Each item In rptList.Select(Function(p) New customer() With {.cust_id = p.cust_id, .cust_name = p.cust_name}).ToList().Distinct()
            If Not customerList.Where(Function(p) p.cust_id = item.cust_id).Any Then
                customerList.Add(item)
            End If
        Next


        Return customerList.OrderBy(Function(p) p.cust_id).ToList()
    End Function

    Public Function GetPreviewCustOrdersByCustId(DateType As enuDateType, yr As Integer, mon As Integer, lst As List(Of customer)) As List(Of v_order_list)
        Dim retVal As New List(Of v_order_list)
        Dim cust_IDs = lst.Select(Function(p) p.cust_id).ToList()
        Select Case DateType
            Case enuDateType.OrderDate
                retVal = db.v_order_lists.Where(Function(p) p.order_date.Year = yr AndAlso p.order_date.Month = mon AndAlso cust_IDs.Contains(p.cust_id)).ToList()
            Case enuDateType.PaymentDate
                Dim dbM As New BeautyDCDataContext(ConnStr)
                Dim order_nums = dbM.ord010_payments.Where(Function(p) p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).Select(Function(p) p.order_num).Distinct().ToList()
                retVal = db.v_order_lists.Where(Function(p) order_nums.Contains(p.order_num) AndAlso cust_IDs.Contains(p.cust_id)).ToList()
        End Select

        Return retVal.OrderBy(Function(p) p.order_date).ToList()
    End Function

    Public Function AddzzOrd010PaymentList(sender As List(Of zzOrd010Payment)) As ReturnStatus

        Dim rs As New ReturnStatus
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim existingPkeys = db.zzOrd010Payments.Select(Function(p) p.pkey).ToList()
            db.zzOrd010Payments.InsertAllOnSubmit(sender.Where(Function(p) Not existingPkeys.Contains(p.pkey)))

            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs

    End Function

    Function AddzzOrdSharedPaymentList(sender As List(Of zzOrdSharedPayment))
        Dim rs As New ReturnStatus
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim existingPkeys = db.zzOrdSharedPayments.Select(Function(p) p.pkey).ToList()
            db.zzOrdSharedPayments.InsertAllOnSubmit(sender.Where(Function(p) Not existingPkeys.Contains(p.pkey)))

            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function AddzzOrdSharedPaymentLogList(sender As List(Of zzOrdSharedPaymentLog))
        Dim rs As New ReturnStatus
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim existingPkeys = db.zzOrdSharedPaymentLogs.Select(Function(p) p.pkey).ToList()
            db.zzOrdSharedPaymentLogs.InsertAllOnSubmit(sender.Where(Function(p) Not existingPkeys.Contains(p.pkey)))

            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function AddzzReviewFilterExceptionSelectList(sender As List(Of zzReviewFilterExceptionSelect))
        Dim rs As New ReturnStatus
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim existingPkeys = db.zzReviewFilterExceptionSelects.Select(Function(p) p.Pkey).ToList()
            db.zzReviewFilterExceptionSelects.InsertAllOnSubmit(sender.Where(Function(p) Not existingPkeys.Contains(p.Pkey)))

            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function AddReviewFilterList(sender As List(Of ReviewFilter))
        Dim rs As New ReturnStatus
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim existingPkeys = db.ReviewFilters.Select(Function(p) p.Pkey).ToList()
            db.ReviewFilters.InsertAllOnSubmit(sender.Where(Function(p) Not existingPkeys.Contains(p.Pkey)))

            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function AddReviewFilterImportList(sender As List(Of ReviewFilterImport))
        Dim rs As New ReturnStatus
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim existingPkeys = db.ReviewFilterImports.Select(Function(p) p.Pkey).ToList()
            db.ReviewFilterImports.InsertAllOnSubmit(sender.Where(Function(p) Not existingPkeys.Contains(p.Pkey)))

            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function AddReviewFilterExceptionList(sender As List(Of ReviewFilterException))
        Dim rs As New ReturnStatus
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim existingPkeys = db.ReviewFilterExceptions.Select(Function(p) p.Pkey).ToList()
            db.ReviewFilterExceptions.InsertAllOnSubmit(sender.Where(Function(p) Not existingPkeys.Contains(p.Pkey)))

            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
End Class
