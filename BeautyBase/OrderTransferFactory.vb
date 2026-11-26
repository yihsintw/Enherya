Imports System.Text
Imports BeautyDAL
''' <summary>
''' 訂單委託操作管理
''' </summary>
Public Class OrderTransferFactory
    Dim InqConnStr As String
    Dim _db As BeautyDAL.BeautyDCDataContext
    Shared _instance As OrderTransferFactory = Nothing

    Public Function ConnStr() As String
        Dim _connStr As String = ""
        Dim StoreLoc As String = ""
        If RbdmsConfig.Config.Exists("StoreLoc") Then
            StoreLoc = RbdmsConfig.Config.GetItems("StoreLoc")
        Else
            StoreLoc = "Conn1A"
        End If
        Select Case StoreLoc.ToLower()
            Case "conn1"
                _connStr = RbdmsConfig.Config.GetItems("Conn1")
            Case "conn0"
                _connStr = RbdmsConfig.Config.GetItems("Conn0")
            Case Else
                _connStr = RbdmsConfig.Config.GetItems("Conn1A")
        End Select

        Return _connStr
    End Function

    Public Function GetConnStr(companyId As Integer) As String
        Dim retVal As String = ""
        Dim StoreLoc As String = ""
        If RbdmsConfig.Config.Exists("StoreLoc") Then
            StoreLoc = Trim(RbdmsConfig.Config.GetItems("StoreLoc") & "").ToLower()
        End If

        Select Case companyId
            Case 1
                If StoreLoc = "conn1" Then
                    retVal = RbdmsConfig.Config.GetItems("Conn1")
                Else
                    retVal = RbdmsConfig.Config.GetItems("Conn1A")
                End If
            Case 2
                If StoreLoc = "conn2" Then
                    retVal = RbdmsConfig.Config.GetItems("Conn2")
                Else
                    retVal = RbdmsConfig.Config.GetItems("Conn2A")
                End If
            Case 3
                If StoreLoc = "conn3" Then
                    retVal = RbdmsConfig.Config.GetItems("Conn3")
                Else
                    retVal = RbdmsConfig.Config.GetItems("Conn3A")
                End If
        End Select
        Return retVal
    End Function

    Sub InitDB()
        _db = New BeautyDCDataContext(ConnStr)
    End Sub

    Public Shared Function Instance() As OrderTransferFactory
        If _instance Is Nothing Then
            _instance = New OrderTransferFactory()
        End If
        '_instance.InitDB()
        Return _instance
    End Function

    Public Function GetOrderTransferSheet(fromOrToClinic As String,
                                          companyId As Integer,
                                          dateType As String,
                                          dateFrom As Date?,
                                          dateEnd As Date?,
                                          orderNum As String,
                                          custId As String
                                          ) As List(Of OrderTransferSheet)
        Dim retVal As New List(Of OrderTransferSheet)
        orderNum = Trim(orderNum & "").ToUpper()
        Using db As New BeautyDCDataContext(ConnStr)
            Select Case dateType
                Case "A"
                    '接受日期
                    Select Case fromOrToClinic
                        Case "F"
                            retVal = db.OrderTransferSheets.Where(Function(p) p.AcceptedDate.HasValue AndAlso
                                                                      p.AcceptedDate.Value.Date >= dateFrom AndAlso
                                                              p.AcceptedDate.Value.Date <= dateEnd AndAlso
                                                              p.FromTransfererId = companyId).ToList()
                        Case "T"
                            retVal = db.OrderTransferSheets.Where(Function(p) p.AcceptedDate.HasValue AndAlso
                                                                      p.AcceptedDate.Value.Date >= dateFrom AndAlso
                                                                      p.AcceptedDate.Value.Date <= dateEnd AndAlso
                                                                      p.ToTransfereeId = companyId).ToList()

                    End Select
                Case "T"
                    '委託日期
                    Select Case fromOrToClinic
                        Case "F"
                            retVal = db.OrderTransferSheets.Where(Function(p) p.CreateDate.Value.Date >= dateFrom AndAlso
                                                              p.CreateDate.Value.Date <= dateEnd AndAlso
                                                              p.FromTransfererId = companyId).ToList()
                        Case "T"
                            retVal = db.OrderTransferSheets.Where(Function(p) p.CreateDate.Value.Date >= dateFrom AndAlso
                                                              p.CreateDate.Value.Date <= dateEnd AndAlso
                                                              p.ToTransfereeId = companyId).ToList()
                    End Select
            End Select
            If Not String.IsNullOrEmpty(orderNum) Then
                retVal = retVal.Where(Function(p) p.OrderNum.Contains(orderNum)).ToList()
            End If

            If Not String.IsNullOrEmpty(custId) Then
                retVal = retVal.Where(Function(p) p.CustId = custId).ToList()
            End If
        End Using
        Return retVal
    End Function

    Public Function AddOrderTransferSheet(sender As OrderTransferSheet) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Dim orderNum As String = sender.OrderNum

            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.OrderTransferSheets.FirstOrDefault(Function(p) p.OrderNum = orderNum)
                If qry IsNot Nothing Then
                    db.OrderTransferSheets.DeleteOnSubmit(qry)
                    db.SubmitChanges()
                End If

                db.OrderTransferSheets.InsertOnSubmit(sender)
                db.SubmitChanges()
            End Using
            retVal = OrderFactory.UpdateOrderTransferStatusList(orderNum, True)
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function GetOrderItemsByOrderNum(companyId As Integer, orderNum As String) As List(Of ord010_item)
        Dim targetConnstr As String = GetConnStr(companyId)
        Dim retVal As List(Of ord010_item)
        Dim pkey As Guid
        Dim cust_id As String = ""
        Dim ordObj As ord010 = Nothing
        Dim intTotalPayment As Integer = 0
        Dim intOrd010Amount As Integer = 0
        Dim intOrd020Amount As Integer = 0
        Dim heal_item_no As String = ""

        Using db As New BeautyDCDataContext(targetConnstr)
            ordObj = db.ord010s.Where(Function(p) p.order_num = orderNum).FirstOrDefault
            If ordObj IsNot Nothing Then
                intTotalPayment = db.ord010_payments.Where(Function(p) p.order_num = orderNum).Select(Function(p) p.amount).ToList().Sum()
                intOrd010Amount = db.ord010_items.Where(Function(p) p.orderH_num = orderNum).Select(Function(p) p.sale_price).ToList().Sum()
                intOrd020Amount = db.ord020_items.Where(Function(p) p.orderP_num = orderNum).Select(Function(p) p.qty * p.unit_price).ToList().Sum()
            End If

            Dim sb As New StringBuilder
            sb.Append(" SELECT * FROM ( ")
            sb.Append(" SELECT itm.pkey, itm.ord_pkey, itm.heal_detail_no, itm.method_code ")
            sb.Append(" , itm.qty ")
            sb.Append(" , itm.sale_count ")
            sb.Append(" , CASE WHEN ISNULL(dtl.volume, 0) > 0 THEN dtl.volume * itm.qty ELSE itm.sale_count End As therapy_count ")
            sb.Append(" , itm.sale_price, itm.discount, itm.create_id, itm.create_date,itm.additional_items ")
            sb.Append(" , itm.is_closed, itm.closed_emp_id, itm.closed_date, itm.comm_tsf_count, itm.sale_type,st.type_name as sale_type_name, itm.ckey, itm.parent_ckey ")
            sb.Append(" , itm.original_sale_price, itm.original_discount , itm.combined_name , itm.therapy_status  ")
            sb.Append(" , ord.order_num  ")
            sb.Append(" , sm.method_description AS sale_method ")
            sb.Append(" , itm.full_name AS detail_full_name ")
            sb.Append(" , itm.full_name ")
            sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN 0 ELSE hitm.comm_tsf_first END AS comm_tsf_first ")
            sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN 0 ELSE hitm.comm_tsf_next END AS comm_tsf_next ")
            sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN NULL ELSE dtl.detail_name END AS detail_name ")
            sb.Append(" , itm.defined_price, base_price, ISNULL((SELECT SUM(sharing_payment) FROM ord_SharedPayment_Logs(NOLOCK) WHERE item_key=itm.pkey),0) as shared_payment ")
            sb.Append(" , itm.log_type ")
            sb.Append(" , itm.item_name ")
            sb.Append(" , hitm.heal_no ")
            sb.Append(" , hitm.heal_item_no  ")
            sb.Append(" , hitm.comm_cost  ")
            sb.Append(" , itm.master_name ")
            sb.Append(" ,(SELECT MAX(StartDateTime) FROM appointments(NOLOCK) WHERE orditem_pkey = itm.pkey) AS app_datetime ")
            sb.Append(" , CASE WHEN ISNULL(dtl.volume,0) > 0 THEN dtl.volume * itm.qty ELSE itm.sale_count END As therapy_volume ")
            sb.Append(" , itm.unit ")
            sb.Append(" , itm.parent_pkey, itm.event_price, itm.event_sale_price ")
            sb.Append(" FROM ord010_items(NOLOCK) itm ")
            sb.Append(" LEFT JOIN ord010(NOLOCK) ord ON ord.pkey = itm.ord_pkey  ")
            sb.Append(" LEFT JOIN sys_sale_method(NOLOCK) sm ON sm.method_code = itm.method_code ")
            sb.Append(" LEFT JOIN heal_detail(NOLOCK) dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_item(NOLOCK) hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
            sb.Append(" LEFT JOIN heal_master(NOLOCK) mst ON mst.heal_no = hitm.heal_no  ")
            sb.Append(" LEFT JOIN sys_sale_type(NOLOCK) st ON st.sale_type = itm.sale_type")
            sb.Append(String.Format(" WHERE ord.order_num = '{0}' AND itm.ckey IS NULL ", orderNum))
            sb.Append(" UNION ")
            sb.Append(" SELECT itm.pkey, itm.ord_pkey, itm.heal_detail_no, itm.method_code ")
            sb.Append(" , itm.qty ")
            sb.Append(" , itm.sale_count ")
            sb.Append(" , CASE WHEN ISNULL(dtl.volume, 0) >0 THEN dtl.volume * itm.qty ELSE itm.sale_count End As therapy_count ")
            sb.Append(" , itm.sale_price, itm.discount, itm.create_id, itm.create_date,itm.additional_items ")
            sb.Append(" , itm.is_closed, itm.closed_emp_id, itm.closed_date, itm.comm_tsf_count, itm.sale_type, st.type_name as sale_type_name, itm.ckey, itm.parent_ckey ")
            sb.Append(" , itm.original_sale_price, itm.original_discount , itm.combined_name , itm.therapy_status  ")
            sb.Append(" , ord.order_num  ")
            sb.Append(" , sm.method_description AS sale_method ")
            sb.Append(" , itm.combined_name AS detail_full_name ")
            sb.Append(" , itm.full_name ")
            sb.Append(" , 0 AS comm_tsf_first ")
            sb.Append(" , 0 AS comm_tsf_next ")
            sb.Append(" , NULL AS detail_name ")
            sb.Append(" , itm.defined_price, base_price, shared_payment ")
            sb.Append(" , itm.log_type ")
            sb.Append(" , itm.item_name ")
            sb.Append(" , itm.heal_detail_no ")
            sb.Append(" , '' AS heal_item_no  ")
            sb.Append(" , 0 comm_cost  ")
            sb.Append(" , itm.master_name ")
            sb.Append(" ,(SELECT MAX(StartDateTime) FROM appointments(NOLOCK) WHERE orditem_pkey = itm.pkey) AS app_datetime ")
            sb.Append(" , CASE WHEN ISNULL(dtl.volume,0) > 0 THEN dtl.volume * itm.qty ELSE itm.sale_count END As therapy_volume ")
            sb.Append(" , itm.unit ")
            sb.Append(" , itm.parent_pkey, itm.event_price, itm.event_sale_price ")
            sb.Append(" FROM ord010_items(NOLOCK) itm ")
            sb.Append(" LEFT JOIN ord010(NOLOCK) ord ON ord.pkey = itm.ord_pkey  ")
            sb.Append(" LEFT JOIN sys_sale_method(NOLOCK) sm ON sm.method_code = itm.method_code ")
            sb.Append(" LEFT JOIN heal_detail(NOLOCK) dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_master(NOLOCK) mst ON mst.heal_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN sys_sale_type(NOLOCK) st ON st.sale_type = itm.sale_type")
            sb.Append(String.Format(" WHERE ord.order_num = '{0}' AND itm.ckey IS NOT NULL ", orderNum))
            sb.Append(" ) T WHERE ckey IS NULL ")
            retVal = Factory.SQLtoLinqCollection(Of ord010_item)(sb.ToString(), targetConnstr, 180)

            Dim therapy_status As String = ""
            Dim therapy_status_descr As String = ""
            Dim qrySaleConfigs = db.comm_sale_configs.ToList()

            Dim RatioA As Double? = Nothing
            Dim RatioB As Double? = Nothing
            Dim SDs = db.comm_configs.Where(Function(p) p.comm_type.Contains("SD")).ToList
            Dim SD = SDs.Where(Function(p) p.comm_type = "SDA").FirstOrDefault
            If SD IsNot Nothing Then
                RatioA = SD.perc1.Value
            End If
            SD = SDs.Where(Function(p) p.comm_type = "SDB").FirstOrDefault
            If SD IsNot Nothing Then
                RatioB = SD.perc1.Value
            End If

            Dim operation_adjust_As = db.comm_operation_adjust_As.ToList()
            For Each item In retVal
                pkey = item.pkey

                If item.heal_detail_no.StartsWith("01") _
                    OrElse item.heal_detail_no.StartsWith("02") Then

                    item.RatioA = RatioA
                    item.RatioB = RatioB
                    item.OperationAdjustA = operation_adjust_As.Where(Function(p) p.pkey_ord_item = pkey).Any
                End If

                If item.ckey.HasValue Then
                    item.full_name = item.combined_name
                End If

                '讓療程實收金額
                Dim intSalePrice As Integer = IIf(item.sale_price.HasValue, item.sale_price, 0)
                Dim intSharedReceiving As Integer = 0
                If (Convert.ToDouble(intOrd010Amount) + Convert.ToDouble(intOrd020Amount)) > 0 Then
                    intSharedReceiving = Math.Round(Convert.ToDouble(intTotalPayment) * Convert.ToDouble(intSalePrice) / (Convert.ToDouble(intOrd010Amount) + Convert.ToDouble(intOrd020Amount)), 0)
                End If
                item.real_receiving = intSharedReceiving

                '業務獎金比率清單
                Dim qrySaleConfig = qrySaleConfigs.Where(Function(p) p.heal_item_no = heal_item_no).ToList()
                If qrySaleConfig.Count > 0 Then
                    Dim intMaxAmount = qrySaleConfig.Select(Function(p) p.ceil_amount).ToList().Max()
                    Dim intMinAmount = qrySaleConfig.Select(Function(p) p.floor_amount).ToList().Min()

                    Dim qualifiedCriteria = qrySaleConfig.Where(Function(p) p.floor_amount <= intSharedReceiving AndAlso intSharedReceiving <= p.ceil_amount).ToList()
                    If qualifiedCriteria.Count > 0 Then
                        item.comm_sale_perc = qualifiedCriteria.Select(Function(p) p.perc).ToList().Max()
                    Else
                        If intSharedReceiving > intMaxAmount Then
                            item.comm_sale_perc = qrySaleConfig.Where(Function(p) p.ceil_amount = intMaxAmount).Select(Function(p) p.perc).ToList().Max()
                        Else
                            item.comm_sale_perc = 0
                        End If
                    End If
                Else
                    item.comm_sale_perc = 0
                End If

            Next
        End Using
        Return retVal
    End Function

    Public Function GetProdOrderItems(companyId As Integer, ByVal orderNum As String) As List(Of ord020_item)
        Dim retVal As List(Of ord020_item)
        Dim targetConnstr As String = GetConnStr(companyId)
        Dim sb As New StringBuilder
        sb.Append("  SELECT p.*, ISNULL(s.type_name,'') as sale_type_name FROM ord020_items p ")
        sb.Append(" LEFT JOIN sys_sale_type s ON s.sale_type = p.sale_type ")
        sb.Append(String.Format(" WHERE p.orderP_num = '{0}' ", orderNum))
        retVal = Factory.SQLtoLinqCollection(Of ord020_item)(sb.ToString(), targetConnstr)
        Return retVal
    End Function

    Public Function GetOrderPaymentsByOrderNum(companyId As Integer, ByVal orderNum As String) As List(Of ord010_payment)
        Dim retVal As List(Of ord010_payment)
        Dim targetConnstr As String = GetConnStr(companyId)

        Dim sb As New StringBuilder
        sb.Append(" SELECT p.*, e.emp_name as create_name ")
        sb.Append(" , pt.description as payment_descr ")
        sb.Append(" , b.bank_name as bank_name ")
        sb.Append(" , CASE WHEN EXISTS(SELECT * FROM ord_SharedPayment WHERE pkey = p.pkey_SharedPayment) THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END As IsSharedPayment ")
        sb.Append(" FROM ord010_payment p ")
        sb.Append(" LEFT JOIN empp010 e ON e.emp_id = p.create_id ")
        sb.Append(" LEFT JOIN sys_payment_type pt ON pt.payment_type = p.payment_type ")
        sb.Append(" LEFT JOIN sys_banks b ON b.route_num = p.route_num  ")
        sb.Append(String.Format(" WHERE p.order_num = '{0}' ", orderNum))

        retVal = Factory.SQLtoLinqCollection(Of ord010_payment)(sb.ToString(), targetConnstr)

        For Each item In retVal
            If item.IsSharedPayment = False AndAlso item.pkey_SharedPayment.HasValue Then
                item.pkey_SharedPayment = Nothing
            End If

        Next

        Return retVal.OrderBy(Function(p) p.create_date).ToList
    End Function

    Public Function CreateTransferOrder(sheet As OrderTransferSheet,
                                        custId As String,
                                        custName As String,
                                        createUserId As String,
                                        createUserName As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim fromTransfererId As Integer = sheet.FromTransfererId
        Dim orderNumA As String = sheet.OrderNum

        Try
            Dim OrderItems = GetOrderItemsByOrderNum(fromTransfererId, orderNumA).OrderBy(Function(p) p.heal_detail_no).ToList
            Dim ProdItems = GetProdOrderItems(fromTransfererId, orderNumA).OrderBy(Function(p) p.prod_no).ToList
            Dim orderPayments = GetOrderPaymentsByOrderNum(fromTransfererId, orderNumA).OrderBy(Function(p) p.create_date).ToList
            Dim svrDate = Factory.ServerDateTime
            Dim orderHeader = New ord010

            Dim orderNum As String = ""
            Dim orderPkey As Guid = Guid.NewGuid
            orderHeader.pkey = orderPkey

            orderNum = Factory.GetNextNum("ORD")
            orderHeader.order_num = orderNum
            orderHeader.SalePrice = sheet.OrderPrice
            orderHeader.payable_amount = sheet.OrderPrice
            orderHeader.cust_id = custId
            orderHeader.cust_name = custName
            orderHeader.secret_garden = False
            orderHeader.is_closed = False
            orderHeader.create_date = svrDate
            orderHeader.create_id = createUserId
            orderHeader.create_name = createUserName
            orderHeader.is_active = True

            Dim payment = orderPayments.Sum(Function(p) p.amount).Value
            If orderHeader.payable_amount - payment <= 0 Then
                orderHeader.is_paidoff = True
            Else
                orderHeader.is_paidoff = False
            End If
            '未審核
            orderHeader.is_approved = False

            orderHeader.is_transferred = True
            orderHeader.transfer_store = sheet.FromTransfererName
            orderHeader.TransferFromOrderNum = sheet.OrderNum

            For Each item In OrderItems
                item.pkey = Guid.NewGuid
                item.ord_pkey = orderPkey
                item.order_num = orderNum
                item.orderH_num = orderNum
                item.shared_payment = 0
                item.RecordState = BaseBeauty.enuRecordState.Inserted
            Next
            For Each item In ProdItems
                item.pkey = Guid.NewGuid
                item.orderP_num = orderNum
                item.shared_payment = 0
                item.RecordState = BaseBeauty.enuRecordState.Inserted
            Next

            Dim NonAgencyList = orderPayments.Where(Function(p) Not p.payment_type.Contains("AGENCY")).ToList
            Dim newPaymentList As New List(Of ord010_payment)
            For Each item In NonAgencyList
                item.pkey = Guid.NewGuid
                item.order_num = orderNum
                item.record_state = enuRecordState.Inserted
                If item.payment_type = "CREDIT" Then
                    item.payment_type = "AGENCY-CC"
                Else
                    item.payment_type = "AGENCY"
                End If
                item.IsSharedPayment = False
                item.pkey_SharedPayment = Nothing

                newPaymentList.Add(item)
            Next

            rs = OrderFactory.UpdateOrder(orderHeader)
            If Not rs.IsSuccess Then
                Throw New Exception(rs.message)
            End If
            rs = OrderFactory.UpdateOrderItems(OrderItems)
            If Not rs.IsSuccess Then
                Throw New Exception("訂單明細(療程)更新失敗" & vbCrLf & rs.message)
            End If
            rs = OrderFactory.UpdateOrder020Items(ProdItems)
            If Not rs.IsSuccess Then
                Throw New Exception("訂單明細(產品)更新失敗" & vbCrLf & rs.message)
            End If
            rs = OrderFactory.UpdateOrderPayments(orderNum, newPaymentList)
            If Not rs.IsSuccess Then
                Throw New Exception("訂單收款更新失敗" & vbCrLf & rs.message)
            End If
            Dim commList As New List(Of ord010_commission)
            Dim comm As New ord010_commission
            With comm
                .pkey = Guid.NewGuid()
                .order_num = orderNum
                .bonus_type = "S"
                .emp_id = orderHeader.create_id
                .perc_general = 100
                .create_date = svrDate
                .create_id = createUserId
                Dim posList = Emp.GetPositionsByEmpID(orderHeader.create_id)
                If posList.Count > 0 Then
                    .position_id = posList(0).position_id
                    .position_name = posList(0).position
                End If
            End With
            commList.Add(comm)
            rs = OrderFactory.UpdateOrderCommission(orderNum, commList)

            Dim totalPayment = newPaymentList.Sum(Function(p) p.amount).Value
            If totalPayment >= orderHeader.payable_amount Then
                rs = OrderFactory.補足未分配收款(orderHeader.order_num, orderHeader.create_id)
                If Not rs.IsSuccess Then
                    Throw New Exception("補足未分配收款失敗:" & vbCrLf & rs.message)
                End If
            End If

            sheet.ToTransfereeOrderNum = orderHeader.order_num
            sheet.ToTransfereeOrderDate = orderHeader.create_date
            sheet.ToTransfereeOrderCreateUser = orderHeader.create_name
            sheet.Accepted = True
            sheet.AcceptedDate = svrDate
            sheet.AcceptedUser = CurrentUser.instance.LoginInfo.emp_name
            rs = UpdateOrderInfoBackToSheet(sheet)
            If Not rs.IsSuccess Then
                Throw New Exception("委託單更新失敗" & vbCrLf & rs.message)
            End If

            rs.IsSuccess = True
            rs.Tag = orderNum
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try

        Return rs
    End Function

    Public Function UpdateOrderInfoBackToSheet(sheet As OrderTransferSheet) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid = sheet.pkey
                Dim qry = db.OrderTransferSheets.FirstOrDefault(Function(p) p.pkey = pkey)
                If qry IsNot Nothing Then
                    qry.ToTransfereeOrderNum = sheet.ToTransfereeOrderNum
                    qry.ToTransfereeOrderDate = sheet.ToTransfereeOrderDate
                    qry.ToTransfereeOrderCreateUser = sheet.ToTransfereeOrderCreateUser
                    qry.Accepted = sheet.Accepted
                    qry.AcceptedDate = sheet.AcceptedDate
                    qry.AcceptedUser = sheet.AcceptedUser
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function InitOrderTransferSheet(sheet As OrderTransferSheet) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid = sheet.pkey
                Dim qry = db.OrderTransferSheets.FirstOrDefault(Function(p) p.pkey = pkey)
                If qry IsNot Nothing Then
                    qry.Accepted = False
                    qry.AcceptedDate = Nothing
                    qry.AcceptedUser = Nothing

                    qry.CancelRequest = False
                    qry.CancelRequestDateTime = Nothing
                    qry.CancelRequestUser = Nothing

                    qry.AcceptCancelRequest = False
                    qry.AcceptCancelRequestDateTime = Nothing
                    qry.AcceptCancelRequestUser = Nothing
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function GetOrd010_ItemsByOrderNum(companyId As Integer, ByVal order_num As String) As List(Of ord010_item)
        Dim retVal As List(Of ord010_item)
        Dim targetConnstr As String = GetConnStr(companyId)
        Dim sb As New StringBuilder
        sb.Append(String.Format("sp_GetOrd010_ItemsByOrderNum '{0}' ", order_num))
        retVal = Factory.SQLtoLinqCollection(Of ord010_item)(sb.ToString(), targetConnstr)

        Return retVal
    End Function

    Public Function Get療程記錄項目(companyId As Integer, ByVal order_num As String) As List(Of ord010_item)
        Dim retVal As New List(Of ord010_item)
        Dim lst As New List(Of ord010_item)
        Dim targetConnstr As String = GetConnStr(companyId)
        lst = GetOrd010_ItemsByOrderNum(companyId, order_num)

        Dim event_pkeys = lst.Where(Function(p) p.parent_pkey.HasValue).Select(Function(p) p.parent_pkey).Distinct()
        Dim mainList = lst.Where(Function(p) Not p.parent_pkey.HasValue AndAlso Not event_pkeys.Contains(p.pkey)).ToList()
        For i As Integer = 0 To mainList.Count - 1
            mainList(i).line_item = i + 1
        Next
        retVal.AddRange(mainList)
        For Each item In event_pkeys
            Dim parent_item = lst.Where(Function(p) p.pkey = item).FirstOrDefault
            Dim line_item = retVal.Count + 1
            If parent_item IsNot Nothing Then
                parent_item.line_item = line_item
                retVal.Add(parent_item)
            End If
            Dim childList = lst.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = item).ToList
            For Each child_item In childList
                child_item.parent_line_item = line_item
            Next
            retVal.AddRange(childList)
        Next
        Return retVal
    End Function

    Public Function OrderTransferSheetCancelRequest(OrderNum As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.OrderTransferSheets.FirstOrDefault(Function(p) p.OrderNum = OrderNum)
                Dim svrDate = Factory.ServerDateTime
                If qry IsNot Nothing Then
                    qry.CancelRequest = True
                    qry.CancelRequestDateTime = svrDate
                    qry.CancelRequestUser = CurrentUser.instance.LoginInfo.emp_name

                    db.SubmitChanges()
                End If
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function AcceptCancelRequest(OrderNum As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.OrderTransferSheets.FirstOrDefault(Function(p) p.OrderNum = OrderNum)
                Dim svrDate = Factory.ServerDateTime
                If qry IsNot Nothing Then
                    qry.AcceptCancelRequest = True
                    qry.AcceptCancelRequestDateTime = svrDate
                    qry.AcceptCancelRequestUser = CurrentUser.instance.LoginInfo.emp_name

                    db.SubmitChanges()
                End If
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Function DeleteTransferOrder(sheet As OrderTransferSheet) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid = sheet.pkey
                Dim qry = db.OrderTransferSheets.FirstOrDefault(Function(p) p.pkey = pkey)
                If qry IsNot Nothing Then
                    db.OrderTransferSheets.DeleteOnSubmit(qry)
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
End Class
