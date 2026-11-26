Imports BeautyBase.Factory
Imports BeautyDAL
Imports cogcc
Imports System.Data.Entity
Imports System.Text

Public Class OrderFactory
    Private Const _customerFrequenterDays As Integer = 10

    Public Shared CurrentFormMode As enuFormMode

    Public Shared Function ResetFirstOrder(orderNum As String) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.sp_ResetFirstOrder(orderNum)
            End Using
            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Shared Function HasOrders(custID As String) As Boolean
        Dim retVal As Boolean = False
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010s.Any(Function(p) p.cust_id = custID)
        End Using
        Return retVal
    End Function


    Public Shared ReadOnly Property CustomerFrequenterDays As Integer
        Get
            Return _customerFrequenterDays
        End Get
    End Property

    Shared Function UpdateOrder(ByVal ord As ord010, Optional db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim order_num As String = ""
        Dim cust_id As String = ord.cust_id
        If db Is Nothing Then
            db = New BeautyDCDataContext(ConnStr)
        End If

        Dim svrDate = Factory.ServerDateTime
        order_num = ord.order_num
        Try
            Dim obj = db.ord010s.Where(Function(p) p.pkey = ord.pkey).FirstOrDefault
            If obj Is Nothing Then
                db.ord010s.InsertOnSubmit(ord)
                Dim qryC = db.ord010_commissions.Where(Function(p) p.order_num = ord.order_num AndAlso p.bonus_type = "S" AndAlso p.emp_id = ord.create_id).FirstOrDefault
                If qryC Is Nothing Then
                    Dim newC As New ord010_commission
                    '預設訂單分享
                    newC.pkey = Guid.NewGuid
                    db.ord010_commissions.InsertOnSubmit(newC)
                    newC.bonus_type = "S"
                    newC.emp_id = ord.create_id
                    newC.emp_name = ord.create_name
                    newC.perc_general = 100
                    newC.order_num = ord.order_num
                    newC.create_id = CurrentUser.instance.LoginInfo.emp_id
                    newC.create_date = svrDate
                    '收現獎金
                    Dim qryCC = db.comm_configs.Where(Function(p) p.comm_type = "C").FirstOrDefault
                    Dim perc_cash As Double = 0
                    If qryCC IsNot Nothing Then
                        perc_cash = qryCC.perc1
                    End If
                    newC = New ord010_commission
                    newC.pkey = Guid.NewGuid
                    db.ord010_commissions.InsertOnSubmit(newC)
                    newC.bonus_type = "C"
                    newC.emp_id = ord.create_id
                    newC.emp_name = ord.create_name
                    newC.perc_general = 100
                    newC.perc_cash = perc_cash
                    newC.order_num = ord.order_num
                    newC.create_id = CurrentUser.instance.LoginInfo.emp_id
                    newC.create_date = svrDate
                End If
            Else
                If ord.is_active = False Then
                    ord.secret_garden = ord.secret_garden
                    LogFactory.LogOrderShadowTable(ord.order_num, LogFactory.enuAction.DELETE, "訂單修改")

                    Dim qryC = db.ord010_commissions.Where(Function(p) p.order_num = ord.order_num).ToList
                    If qryC.Count > 0 Then
                        db.ord010_commissions.DeleteAllOnSubmit(qryC)
                    End If

                    Dim qryL = db.ord_SharedPayment_Logs.Where(Function(p) p.order_num = ord.order_num).ToList
                    If qryL.Count > 0 Then
                        db.ord_SharedPayment_Logs.DeleteAllOnSubmit(qryL)
                    End If
                    Dim qryS = db.ord_SharedPayments.Where(Function(p) p.order_num = ord.order_num).ToList
                    If qryS.Count > 0 Then
                        db.ord_SharedPayments.DeleteAllOnSubmit(qryS)
                    End If

                    Dim qryInv = db.Inv010s.Where(Function(p) p.order_num = ord.order_num).ToList()
                    If qryInv.Count > 0 Then
                        db.Inv010s.DeleteAllOnSubmit(qryInv)
                    End If

                    Dim qryPayments = db.ord010_payments.Where(Function(p) p.order_num = ord.order_num).ToList()
                    If qryPayments.Count > 0 Then
                        db.ord010_payments.DeleteAllOnSubmit(qryPayments)
                    End If

                    Dim qryItems = db.ord010_items.Where(Function(p) p.ord_pkey = ord.pkey).ToList()
                    If qryItems.Count > 0 Then
                        db.ord010_items.DeleteAllOnSubmit(qryItems)
                    End If

                    Dim qryProds = db.ord020_items.Where(Function(p) p.orderP_num = ord.order_num).ToList()
                    If qryProds.Count > 0 Then
                        db.ord020_items.DeleteAllOnSubmit(qryProds)
                    End If

                    Dim qryOrd = db.ord010s.Where(Function(p) p.pkey = ord.pkey).FirstOrDefault
                    If qryOrd IsNot Nothing Then
                        db.ord010s.DeleteOnSubmit(qryOrd)
                    End If
                    db.SubmitChanges()
                Else
                    With obj
                        .order_num = ord.order_num
                        .cust_id = ord.cust_id
                        .photoshot_compare = ord.photoshot_compare
                        .phone_afterservice = ord.phone_afterservice
                        .comment_noservice = ord.comment_noservice
                        .create_id = ord.create_id
                        .create_date = ord.create_date
                        .is_paidoff = ord.is_paidoff
                        .is_closed = ord.is_closed
                        .payable_amount = ord.payable_amount
                        .memo = ord.memo
                        .is_active = ord.is_active
                        .before_therapy = ord.before_therapy
                        .after_therapy = ord.after_therapy
                        .is_approved = ord.is_approved
                        .comm_type = ord.comm_type
                        .commission = ord.commission
                        .perc_comm = ord.perc_comm
                        .is_force_closed = ord.is_force_closed
                        .force_closed_emp_id = ord.force_closed_emp_id
                        .force_closed_date = ord.force_closed_date
                        .force_unclosed_date = ord.force_unclosed_date
                        .force_unclosed_emp_id = ord.force_unclosed_emp_id
                        .closed_date = ord.closed_date
                        .closed_emp_id = ord.closed_emp_id
                        .auditor = ord.auditor
                        .is_transferred = ord.is_transferred
                        .transfer_store = ord.transfer_store
                        .deposit = ord.deposit
                        .lead_days = ord.lead_days
                        .phone_afterservice = ord.phone_afterservice
                        .comment_noservice = ord.comment_noservice
                        .update_id = ord.update_id
                        .update_date = ord.update_date
                        .audit_date = ord.audit_date
                        .secret_garden = ord.secret_garden
                    End With
                End If
            End If

            If ord.payable_amount.HasValue AndAlso ord.payable_amount.Value > 0 Then
                Dim cust = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                If cust IsNot Nothing Then
                    If Not cust.frequenter_date.HasValue Then
                        Dim firstOrder = db.ord010s.Where(Function(o) o.cust_id = cust_id AndAlso
                                                              o.order_num <> ord.order_num AndAlso
                                                              o.create_date < ord.create_date AndAlso
                                                              o.payable_amount > 0).OrderBy(Function(o) o.create_date).FirstOrDefault
                        If firstOrder IsNot Nothing Then
                            cust.frequenter_date = firstOrder.create_date.AddDays(CustomerFrequenterDays)
                            cust.is_frequenter = True
                        Else
                            cust.frequenter_date = ord.create_date.AddDays(CustomerFrequenterDays)
                            cust.is_frequenter = True
                        End If

                    End If
                End If
            End If

            db.SubmitChanges()

            eDocFactory.instance.UpdateOrderPortraitRight(ord)

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function PR_GetOrderItemsByOrderNum(orderNum As String) As List(Of sp_PR_GetOrderItemsByOrderNumResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.sp_PR_GetOrderItemsByOrderNum(orderNum).ToList()
        End Using
    End Function

    ''' <summary>
    ''' 變更付款審核狀態
    ''' </summary>
    ''' <param name="order_num"></param>
    ''' <param name="is_reviewed"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function ChangePaymentReviewStatus(ByVal order_num As String, ByVal is_reviewed As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010_payments.Where(Function(p) p.is_reviewed = False AndAlso p.order_num = order_num).ToList()
                If qry.Count > 0 Then
                    For Each item In qry
                        item.review_date = svrDate
                        item.is_reviewed = is_reviewed
                    Next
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

    ''' <summary>
    ''' 變更付款入帳確認狀態
    ''' </summary>
    ''' <param name="order_num"></param>
    ''' <param name="is_approved">確認入帳</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function ChangePaymentApprovedStatus(ByVal order_num As String, ByVal is_approved As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010_payments.Where(Function(p) p.order_num = order_num).ToList()
                If qry.Count > 0 Then
                    For Each item In qry
                        item.is_approved = is_approved
                    Next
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

    Shared Function UpdateOrder020(ByVal ord As ord020) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim obj = db.ord020s.Where(Function(p) p.pkey = ord.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.ord020s.InsertOnSubmit(ord)
                Else
                    With obj
                        .orderP_num = ord.orderP_num
                        .cust_id = ord.cust_id
                        .cust_name = ord.cust_name
                        .comment = ord.comment
                        .create_date = ord.create_date
                        .create_id = ord.create_id
                        .is_claimed = ord.is_claimed
                        .is_closed = ord.is_closed
                        .is_paidoff = ord.is_paidoff
                        .payment_type = ord.payment_type
                        .phone_home = ord.phone_home
                        .phone_mobile = ord.phone_mobile
                        .phone_work = ord.phone_work
                        .sale_price = ord.sale_price
                        .update_date = ord.update_date
                        '.update_id = ord.update_id
                        .price_type = ord.price_type
                    End With
                End If
                db.SubmitChanges()
                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function UpdateOrder020Item(ByVal itm As ord020_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.ord020_items.Where(Function(p) p.pkey = itm.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.ord020_items.InsertOnSubmit(itm)
                Else
                    With obj
                        .orderP_num = itm.orderP_num
                        .prod_no = itm.prod_no
                        .prod_name = itm.prod_name
                        .prod_spec = itm.prod_spec
                        .prod_unit = itm.prod_unit
                        .qty = itm.qty
                        .unit_price = itm.unit_price
                    End With
                End If
                db.SubmitChanges()
                rs.IsSuccess = True
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateOrder020Items(ByVal orderP_num As String, ByRef itms As List(Of ord020_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)

                Dim invObj As Inv010 = Nothing
                Dim pkeyItem As Guid
                Dim pkeyClaimed As Guid
                For Each item In itms
                    pkeyItem = item.pkey
                    If item.pkey_claimed.HasValue Then
                        pkeyClaimed = item.pkey_claimed
                    End If
                    Dim qry = db.ord020_items.Where(Function(p) p.pkey = pkeyItem).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.is_deleted Then
                            db.ord020_items.DeleteOnSubmit(qry)
                            If item.pkey_claimed.HasValue Then
                                '從庫存移除
                                Dim pkey_claimed As Guid = item.pkey_claimed
                                Dim qryInv = db.Inv010s.Where(Function(p) p.pkey = pkey_claimed).FirstOrDefault
                                If qryInv IsNot Nothing Then
                                    db.Inv010s.DeleteOnSubmit(qryInv)
                                End If
                            End If
                        Else
                            With qry
                                .qty = item.qty
                                .unit_price = item.unit_price
                                .is_claimed = item.is_claimed
                                '.pkey_claimed = item.pkey_claimed
                            End With
                            If Not item.pkey_claimed.HasValue Then
                                '加入庫存
                                invObj = New Inv010
                                invObj.pkey = Guid.NewGuid
                                invObj.status = "R"
                                invObj.claim_type = "銷售"
                                invObj.prod_no = item.prod_no
                                invObj.prod_name = item.prod_name
                                invObj.prod_spec = item.prod_spec
                                invObj.prod_unit = item.prod_unit
                                invObj.qty = item.qty
                                invObj.create_date = svrDate
                                invObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                invObj.order_type = "S2"
                                invObj.order_num = item.orderP_num
                                InvFactory.RetrieveItems(invObj)

                                item.pkey_claimed = invObj.pkey
                                qry.pkey_claimed = invObj.pkey
                            End If
                        End If
                    Else
                        If item.is_deleted Then
                            If item.pkey_claimed.HasValue Then
                                '從庫存移除
                                Dim qryInv = db.Inv010s.Where(Function(p) p.pkey = pkeyClaimed).FirstOrDefault

                                If qryInv IsNot Nothing Then
                                    db.Inv010s.DeleteOnSubmit(qryInv)
                                End If
                            End If
                        Else
                            db.ord020_items.InsertOnSubmit(item)
                            If Not item.pkey_claimed.HasValue Then
                                '加入庫存
                                invObj = New Inv010
                                invObj.pkey = Guid.NewGuid
                                invObj.status = "R"
                                invObj.claim_type = "銷售"
                                invObj.prod_no = item.prod_no
                                invObj.prod_name = item.prod_name
                                invObj.prod_spec = item.prod_spec
                                invObj.prod_unit = item.prod_unit
                                invObj.qty = item.qty
                                invObj.create_date = svrDate
                                invObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                                invObj.order_type = "S2"
                                invObj.order_num = item.orderP_num
                                InvFactory.RetrieveItems(invObj)

                                item.pkey_claimed = invObj.pkey
                            End If
                        End If
                    End If

                    'If item.is_claimed Then
                    '    invObj = New Inv010
                    '    invObj.pkey = Guid.NewGuid
                    '    invObj.status = "R"
                    '    invObj.claim_type = "銷售"
                    '    invObj.prod_no = item.prod_no
                    '    invObj.prod_name = item.prod_name
                    '    invObj.prod_spec = item.prod_spec
                    '    invObj.prod_unit = item.prod_unit
                    '    invObj.qty = item.qty
                    '    invObj.create_date = DateTime.Now
                    '    invObj.create_id = CurrentUser.instance.LoginInfo.emp_id
                    '    invObj.order_type = "S2"
                    '    invObj.order_num = item.orderP_num
                    '    InvFactory.RetrieveItems(invObj)
                    'End If
                Next
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.StackTrace
        End Try
        Return rs
    End Function

    Shared Function UpdateOrder020Items(ByRef ItemList As List(Of ord020_item), Optional db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            If db Is Nothing Then
                db = New BeautyDCDataContext(ConnStr)
            End If

            Dim invObj As Inv010 = Nothing
            Dim pkeyItem As Guid
            For Each item In ItemList
                pkeyItem = item.pkey
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.ord020_items.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.ord020_items.DeleteOnSubmit(qry)
                        End If
                        db.ord020_items.InsertOnSubmit(item)
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.ord020_items.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            Dim logList = db.ord_SharedPayment_Logs.Where(Function(p) p.item_key = item.pkey).ToList
                            If logList.Count > 0 Then
                                db.ord_SharedPayment_Logs.DeleteAllOnSubmit(logList)
                            End If
                            db.ord020_items.DeleteOnSubmit(qry)
                        End If
                End Select
            Next
            db.SubmitChanges()

            Dim delItems = ItemList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
            For Each item In delItems
                ItemList.Remove(item)
            Next
            For Each item In ItemList
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.StackTrace
        End Try
        Return rs
    End Function

    Public Shared Function GetHealItemsByOrderNum(order_num As String) As List(Of ord010_item)
        Dim retVal As New List(Of ord010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010_items.Where(Function(p) p.orderH_num = order_num).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function GetProdItemsByOrderNum(order_num As String) As List(Of ord020_item)
        Dim retVal As New List(Of ord020_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord020_items.Where(Function(p) p.orderP_num = order_num).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetOrderByOrderNum(ByVal ordno As String) As ord010
        Using db As New BeautyDCDataContext(ConnStr)
            'Dim retVal = db.ord010s.Where(Function(p) p.order_num = ordno).FirstOrDefault
            ordno = (ordno & "").Trim()
            Dim sb As New StringBuilder
            sb.Append(" SELECT ord.*, cust.cust_name, emp.emp_name AS create_name ")
            sb.Append(" ,(SELECT ISNULL(SUM(amount),0) amount FROM ord010_payment WHERE order_num = ord.order_num) AS payment ")
            sb.Append(" , ( ")
            sb.Append(" ISNULL((SELECT SUM(ISNULL(base_price,0)) FROM ord010_items WHERE ord_pkey = ord.pkey),0) + ISNULL((SELECT SUM(ISNULL(base_price,0)) FROM ord020_items WHERE orderP_num = ord.order_num),0) ")
            sb.Append(" ) as total_base_price ")
            sb.Append(" , cust.national_id as cust_national_id ")
            sb.Append(" , cust.sex as cust_gender ")
            sb.Append(" , cust.birthday as cust_dob ")

            sb.Append(" , (SELECT SUM(defined_price) FROM ord010_items WHERE orderH_num = ord.order_num AND parent_pkey IS NULL) As DefinedPrice ")
            sb.Append(" , (SELECT SUM(sale_price) FROM ord010_items WHERE orderH_num = ord.order_num AND parent_pkey IS NULL) As SalePrice ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = ord.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            If (ordno & "").Trim().Contains("E") Then
                sb.Append(" WHERE order_num = '" & ordno & "'")
            Else
                sb.Append(" WHERE order_num like '%" & ordno & "%'")
            End If

            Dim retval = SQLtoLinqInstance(Of ord010)(sb.ToString())
            'Dim cust_id As String
            If retval IsNot Nothing Then
                If Not retval.payable_amount.HasValue Then
                    retval.payable_amount = 0
                End If
                retval.balance = retval.payable_amount - retval.payment
            End If

            eDocFactory.instance.LoadOrderPortraitRight(retval)

            Return retval
        End Using
    End Function



    'Shared Function GetOrdersByOrderNum(ByVal ordno As String) As List(Of ord010)
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        ordno = Trim(ordno & "")
    '        Dim retVal As List(Of ord010)
    '        Dim sb As New StringBuilder()
    '        sb.Append(" SELECT o.* FROM ord010 o ")
    '        sb.Append(" LEFT JOIN customer c ON c.cust_id = o.cust_id ")
    '        sb.Append(" WHERE o.order_num like '%" & ordno & "%' ")
    '        retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())
    '        Return retVal
    '    End Using
    'End Function

    Shared Function GetOrdersByOrderNum(ByVal ordno As String) As List(Of ord010)
        Dim retVal As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT ord.*, cust.cust_name, emp.emp_name AS create_name ")
            sb.Append(" ,(SELECT ISNULL(SUM(amount),0) amount FROM ord010_payment WHERE order_num = ord.order_num) AS payment ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = ord.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            sb.Append(" WHERE order_num like '%" & ordno & "%'")
            retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())
            'Dim cust_id As String
            For Each item In retVal
                item.balance = item.payable_amount - item.payment
            Next
            Return retVal
        End Using
    End Function

    Shared Function GetOrders(ByVal order_num As String, ByVal cust_id As String, ByVal cust_name As String, ByVal startDate As String, ByVal endDate As String, ByVal ordStatus As String, ByVal confirmStatus As String) As List(Of ord010)
        Dim retVal As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            'sb.Append(" DECLARE @order_num varchar(20) ")
            'sb.Append(" DECLARE @cust_id varchar(30) ")
            'sb.Append(" DECLARE @cust_name varchar(30) ")
            'sb.Append(" DECLARE @startDate date ")
            'sb.Append(" DECLARE @endDate date ")
            'If Not String.IsNullOrEmpty(order_num) Then
            '    sb.Append(" SET @order_num = '" & order_num & "'")
            'End If
            'If Not String.IsNullOrEmpty(cust_id) Then
            '    sb.Append(" SET @cust_id = '" & cust_id & "'")
            'End If
            'If Not String.IsNullOrEmpty(cust_name) Then
            '    sb.Append(" SET @cust_name = '" & cust_name & "'")
            'End If
            'If Not String.IsNullOrEmpty(startDate) Then
            '    sb.Append(" SET @startDate = '" & Convert.ToDateTime(startDate).ToString("yyyy/MM/dd") & "'")
            'End If
            'If Not String.IsNullOrEmpty(endDate) Then
            '    sb.Append(" SET @endDate = '" & Convert.ToDateTime(endDate).ToString("yyyy/MM/dd") & "'")
            'End If

            sb.Append(" SELECT ord.*, cust.cust_name, emp.emp_name as create_name ")
            sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num),0) As payment ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = ord.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            sb.Append(" WHERE 1=1 ")
            If Not String.IsNullOrEmpty(order_num) Then
                sb.Append(String.Format(" AND order_num like '%{0}%' ", order_num))
            ElseIf Not String.IsNullOrEmpty(cust_id) Then
                sb.Append(String.Format(" AND ord.cust_id LIKE '%{0}%' ", cust_id))
            ElseIf Not String.IsNullOrEmpty(cust_name) Then
                sb.Append(String.Format(" AND CONVERT(varchar,cust.cust_name) LIKE '%{0}%' ", cust_name))
            Else
                If Not String.IsNullOrEmpty(startDate) AndAlso Not String.IsNullOrEmpty(endDate) Then
                    sb.Append(String.Format(" AND CONVERT(date, ord.create_date) BETWEEN '{0}' AND '{1}' ", startDate, endDate))
                ElseIf Not String.IsNullOrEmpty(startDate) Then
                    sb.Append(String.Format(" AND CONVERT(date, ord.create_date) >= '{0}' ", startDate))
                ElseIf Not String.IsNullOrEmpty(endDate) Then
                    sb.Append(String.Format(" AND CONVERT(date, ord.create_date) <= '{0}' ", endDate))
                End If
                Select Case ordStatus
                    Case "U"
                        sb.Append(" AND ISNULL(ord.is_closed,0) = 0 ")
                    Case "C"
                        sb.Append(" AND ISNULL(ord.is_closed,0) = 1 ")
                End Select

                Select Case confirmStatus
                    Case "U"
                        sb.Append(" AND ISNULL(ord.is_approved,0) = 0 ")
                    Case "C"
                        sb.Append(" AND ISNULL(ord.is_approved,0) = 1 ")
                End Select
            End If

            'retVal = db.ExecuteQuery(Of ord010)(sb.ToString()).ToList
            'For Each item In retVal
            '    If item.customer IsNot Nothing Then
            '        item.cust_name = item.customer.cust_name
            '    End If
            'Next
            retVal = Factory.SQLtoLinqCollection(Of ord010)(sb.ToString())


        End Using
        Return retVal.OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Function GetOrderAgreementReport(ByVal ordno As String) As v_rpt_OrderAgreement
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.v_rpt_OrderAgreements.Where(Function(p) p.order_num = ordno).FirstOrDefault
            Return retVal
        End Using
    End Function

    Shared Function GetOrderItemByItemPkey(ByVal pkey As Guid) As ord010_item
        Using db As New BeautyDCDataContext(ConnStr)
            Dim item = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            Dim heal_detail_no As String
            If item IsNot Nothing Then
                If item.ord010 IsNot Nothing Then
                    item.order_num = item.ord010.order_num
                End If

                heal_detail_no = item.heal_detail_no
                If Not String.IsNullOrEmpty(item.heal_detail_no) Then
                    If item.ckey.HasValue Then
                        item.detail_full_name = item.combined_name
                        item.detail_name = item.combined_name
                        'Dim mstObj = (From mst In db.heal_masters _
                        '             Join itm In db.heal_items On itm.heal_no Equals mst.heal_no _
                        '             Where itm.heal_item_no = heal_detail_no _
                        '             Select mst).FirstOrDefault

                        Dim mstObj = db.heal_masters.Where(Function(p) p.heal_no = heal_detail_no).FirstOrDefault
                        If mstObj IsNot Nothing Then
                            item.log_type = mstObj.log_type
                        End If
                    Else
                        item.detail_full_name = item.full_name ' String.Format("{0}({1})", item.full_name, item.heal_detail_no)
                        'Dim detailObj = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                        'If detailObj IsNot Nothing Then
                        '    item.detail_name = detailObj.detail_name
                        '    If detailObj.heal_item IsNot Nothing Then
                        '        item.item_name = detailObj.heal_item.item_name
                        '        If detailObj.heal_item.heal_master IsNot Nothing Then
                        '            item.master_name = detailObj.heal_item.heal_master.item_name
                        '            item.detail_full_name = String.Format("{0}/{1}/{2}", item.master_name, item.item_name, item.detail_name)
                        '            item.log_type = detailObj.heal_item.heal_master.log_type
                        '        End If
                        '    End If
                        'End If
                    End If
                    item.sale_method = item.sys_sale_method.method_description
                End If
                item.laser_count = db.therapy_laser_items.Where(Function(p) p.laser_pkey = item.pkey AndAlso p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count
                item.niddle_count = db.therapy_niddle_items.Where(Function(p) p.niddle_pkey = item.pkey AndAlso p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count
                item.micro_count = db.therapy_micro_items.Where(Function(p) p.micro_pkey = item.pkey AndAlso p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count
                item.operate_count = db.ord010_items.Where(Function(p) p.pkey = pkey AndAlso p.is_closed <> Nothing AndAlso p.is_closed = True).ToList().Count
                item.disfat_count = db.ord010_items.Where(Function(p) p.pkey = pkey AndAlso p.is_closed <> Nothing AndAlso p.is_closed = True).ToList().Count
            End If

            Return item
        End Using
    End Function

    Shared Function GetOrderItemByHealDetailNo(ByVal order_num As String, ByVal heal_detail_no As String) As ord010_item
        Using db As New BeautyDCDataContext(ConnStr)
            Dim item = (From itm In db.ord010_items
                        Join ord In db.ord010s On ord.pkey Equals itm.ord_pkey
                        Where ord.order_num = order_num AndAlso itm.heal_detail_no = heal_detail_no
                        Select itm).FirstOrDefault


            If item IsNot Nothing Then

                heal_detail_no = item.heal_detail_no
                If Not String.IsNullOrEmpty(item.heal_detail_no) Then
                    Dim detailObj = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                    If detailObj IsNot Nothing Then
                        item.detail_name = detailObj.detail_name
                        If detailObj.heal_item IsNot Nothing Then
                            item.item_name = detailObj.heal_item.item_name
                            If detailObj.heal_item.heal_master IsNot Nothing Then
                                item.master_name = detailObj.heal_item.heal_master.item_name
                            End If
                        End If
                        item.sale_method = item.sys_sale_method.method_description
                    End If
                End If

                item.laser_count = db.therapy_laser_items.Where(Function(p) p.laser_pkey = item.pkey AndAlso p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count
                item.niddle_count = db.therapy_niddle_items.Where(Function(p) p.niddle_pkey = item.pkey AndAlso p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count
                item.micro_count = db.therapy_micro_items.Where(Function(p) p.pkey = item.pkey AndAlso p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count
                item.operate_count = db.ord010_items.Where(Function(p) p.pkey = item.pkey AndAlso p.is_closed <> Nothing AndAlso p.is_closed = True).ToList().Count
                item.disfat_count = db.ord010_items.Where(Function(p) p.pkey = item.pkey AndAlso p.is_closed <> Nothing AndAlso p.is_closed = True).ToList().Count
            End If


            Return item
        End Using
    End Function

    Shared Function UpdateOrderItemsTsfCount(ByVal itemLst As List(Of ord010_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try


            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid
                For Each item In itemLst
                    pkey = item.pkey
                    Dim qry = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.comm_tsf_count = item.comm_tsf_count
                    End If
                Next
                db.SubmitChanges()
                rs.IsSuccess = True
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateOrderItems(ByRef itemLst As List(Of ord010_item), Optional db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus
        If db Is Nothing Then
            db = New BeautyDCDataContext(ConnStr)
        End If
        Try
            If itemLst.Count > 0 Then
                For Each item In itemLst
                    Dim pkey = item.pkey
                    Dim parent_pkey = item.parent_pkey
                    Dim sale_type = item.sale_type

                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = db.ord010_items.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.ord010_items.DeleteOnSubmit(qry)
                            End If
                            db.ord010_items.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.ord010_items.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                Dim oldLogs = db.ord_SharedPayment_Logs.Where(Function(p) p.item_key = item.pkey).ToList()
                                If oldLogs.Count > 0 Then
                                    db.ord_SharedPayment_Logs.DeleteAllOnSubmit(oldLogs)
                                End If
                                db.ord010_items.DeleteOnSubmit(qry)

                                '判斷活動套組主表,然後移除子項目 2024.12.05
                                If db.ord010_items.Any(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = pkey) Then
                                    Dim lst10 = db.ord010_items.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = pkey).ToList()
                                    If lst10.Count > 0 Then
                                        db.ord010_items.DeleteAllOnSubmit(lst10)
                                    End If
                                End If
                                If db.ord020_items.Any(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = pkey) Then
                                    Dim lst20 = db.ord020_items.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = pkey).ToList()
                                    If lst20.Count > 0 Then
                                        db.ord020_items.DeleteAllOnSubmit(lst20)
                                    End If
                                End If

                                'If sale_type = "B" AndAlso Not parent_pkey.HasValue Then
                                '    Dim lst10 = db.ord010_items.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = pkey).ToList()
                                '    If lst10.Count > 0 Then
                                '        db.ord010_items.DeleteAllOnSubmit(lst10)
                                '    End If
                                '    Dim lst20 = db.ord020_items.Where(Function(p) p.parent_pkey.HasValue AndAlso p.parent_pkey = pkey).ToList()
                                '    If lst20.Count > 0 Then
                                '        db.ord020_items.DeleteAllOnSubmit(lst20)
                                '    End If
                                'End If
                            End If
                    End Select
                Next
                db.SubmitChanges()
            End If

            Dim delItems = itemLst.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList

            For Each item In delItems
                itemLst.Remove(item)
            Next
            For Each itm In itemLst
                itm.RecordState = BaseBeauty.enuRecordState.None
            Next

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    'Shared Function UpdateOrderPayments(ByVal paymentLst As List(Of ord010_payment)) As ReturnStatus
    '    Dim rs As New ReturnStatus
    '    Dim order_num As String = ""
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        Try
    '            Dim sb As New StringBuilder
    '            Dim is_payment_changed As Boolean = True
    '            Dim pkey As Guid
    '            For Each item In paymentLst
    '                order_num = item.order_num
    '                pkey = item.pkey
    '                Select Case item.record_state
    '                    Case enuRecordState.Inserted
    '                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
    '                        If qry IsNot Nothing Then
    '                            db.ord010_payments.DeleteOnSubmit(qry)
    '                        End If
    '                        db.ord010_payments.InsertOnSubmit(item)
    '                        is_payment_changed = True

    '                        'With item
    '                        '    'db.sp_update_ord010_payment("I" _
    '                        '    '                            , .pkey _
    '                        '    '                            , .order_num, .payment_type, .amount, .create_id, .create_date, .invoice_type _
    '                        '    '                            , .invoice_no, .is_approved, .approved_date, .approved_emp_id _
    '                        '    '                            , .accounting_date, .unapproved_date, .unapproved_emp_id, .is_reviewed, .route_num)
    '                        'End With

    '                        'With item
    '                        '    db.ExecuteCommand(sb.ToString(), .pkey _
    '                        '                      , .order_num & "" _
    '                        '                      , .payment_type & "" _
    '                        '                      , .amount _
    '                        '                      , .create_id & "" _
    '                        '                      , .create_date & "" _
    '                        '                      , .invoice_type & "" _
    '                        '                      , .invoice_no & "" _
    '                        '                      , .is_approved _
    '                        '                      , .approved_date & "" _
    '                        '                      , .approved_emp_id & "" _
    '                        '                      , .accounting_date & "" _
    '                        '                      , IIf(.unapproved_date.HasValue, .unapproved_date, DBNull.Value) _
    '                        '                      , .unapproved_emp_id & "")

    '                        'End With


    '                        is_payment_changed = True

    '                    Case enuRecordState.Deleted

    '                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
    '                        If qry IsNot Nothing Then
    '                            db.ord010_payments.DeleteOnSubmit(qry)
    '                            is_payment_changed = True
    '                        End If
    '                End Select
    '            Next

    '            Dim DelItems = paymentLst.Where(Function(p) p.record_state = enuRecordState.Deleted).ToList
    '            For Each item In DelItems
    '                paymentLst.Remove(item)
    '            Next
    '            For Each item In paymentLst
    '                item.record_state = enuRecordState.None
    '            Next

    '            If is_payment_changed = True Then
    '                Dim qryOrd = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
    '                If qryOrd IsNot Nothing Then
    '                    qryOrd.is_approved = False
    '                End If
    '            End If
    '            db.SubmitChanges()
    '            rs.IsSuccess = True
    '        Catch ex As Exception
    '            rs.IsSuccess = False
    '            rs.message = "[*] " & ex.Message
    '        End Try
    '    End Using
    '    Return rs
    'End Function

    'Shared Function UpdateOrderPayments(ByVal order_num As String, ByVal paymentLst As List(Of ord010_payment)) As ReturnStatus
    '    Dim rs As New ReturnStatus
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        Try
    '            Dim sb As New StringBuilder
    '            Dim is_payment_changed As Boolean = True
    '            Dim pkey As Guid
    '            For Each item In paymentLst
    '                pkey = item.pkey
    '                Select Case item.record_state
    '                    Case enuRecordState.Inserted
    '                        With item
    '                            'db.sp_update_ord010_payment("I" _
    '                            '                            , .pkey _
    '                            '                            , .order_num, .payment_type, .amount, .create_id, .create_date, .invoice_type _
    '                            '                            , .invoice_no, .is_approved, .approved_date, .approved_emp_id _
    '                            '                            , .accounting_date, .unapproved_date, .unapproved_emp_id, .is_reviewed, .route_num)
    '                        End With

    '                        'With item
    '                        '    db.ExecuteCommand(sb.ToString(), .pkey _
    '                        '                      , .order_num & "" _
    '                        '                      , .payment_type & "" _
    '                        '                      , .amount _
    '                        '                      , .create_id & "" _
    '                        '                      , .create_date & "" _
    '                        '                      , .invoice_type & "" _
    '                        '                      , .invoice_no & "" _
    '                        '                      , .is_approved _
    '                        '                      , .approved_date & "" _
    '                        '                      , .approved_emp_id & "" _
    '                        '                      , .accounting_date & "" _
    '                        '                      , IIf(.unapproved_date.HasValue, .unapproved_date, DBNull.Value) _
    '                        '                      , .unapproved_emp_id & "")

    '                        'End With


    '                        is_payment_changed = True

    '                    Case enuRecordState.Modified
    '                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
    '                        If qry IsNot Nothing Then
    '                            With item
    '                                'db.sp_update_ord010_payment("U" _
    '                                '                           , .pkey _
    '                                '                           , .order_num, .payment_type, .amount, .create_id, .create_date, .invoice_type _
    '                                '                           , .invoice_no, .is_approved, .approved_date, .approved_emp_id _
    '                                '                           , .accounting_date, .unapproved_date, .unapproved_emp_id, .is_reviewed, .route_num)
    '                            End With
    '                            is_payment_changed = True
    '                        End If
    '                    Case enuRecordState.Deleted

    '                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
    '                        If qry IsNot Nothing Then
    '                            db.ord010_payments.DeleteOnSubmit(qry)
    '                            db.SubmitChanges()
    '                            is_payment_changed = True
    '                        End If
    '                End Select
    '            Next
    '            If is_payment_changed = True Then
    '                Dim qryOrd = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
    '                If qryOrd IsNot Nothing Then
    '                    qryOrd.is_approved = False
    '                    db.SubmitChanges()
    '                End If
    '            End If
    '            rs.IsSuccess = True
    '        Catch ex As Exception
    '            rs.IsSuccess = False
    '            rs.message = "[*] " & ex.Message
    '        End Try
    '    End Using
    '    Return rs
    'End Function

    Shared Function UpdateOrderPayments(order_num As String, ByVal paymentLst As List(Of ord010_payment), Optional db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus
        If db Is Nothing Then
            db = New BeautyDCDataContext(ConnStr)
        End If

        Try
            Dim ordObj As ord010 = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault

            Dim sb As New StringBuilder
            Dim is_payment_changed As Boolean = False
            Dim pkey As Guid
            'Dim order_num As String = ""
            'Dim TotalPayable As Integer = ordObj.payable_amount
            'Dim TotalPayment As Integer = paymentLst.Where(Function(p) p.record_state <> enuRecordState.Deleted).Select(Function(p) p.amount).ToList.Sum()
            Dim HasDeletedPayment As Boolean = False
            For Each item In paymentLst
                'order_num = item.order_num
                pkey = item.pkey
                Select Case item.record_state
                    Case enuRecordState.Inserted
                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.ord010_payments.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If

                        db.ord010_payments.InsertOnSubmit(item)
                        is_payment_changed = True

                        If item.payment_type = "REFUND" Then
                            Dim ref = db.ord010_referrals.FirstOrDefault(Function(p) p.order_num = order_num)
                            If ref IsNot Nothing AndAlso ref.is_issued Then
                                If ref.is_complained = False Then
                                    ref.is_complained = True
                                    ref.complained_date = item.create_date
                                End If
                            End If
                        End If
                        db.SubmitChanges()

                    Case enuRecordState.Modified
                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            With qry
                                .payment_type = item.payment_type
                                If Not item.amount.HasValue Then
                                    item.amount = 0
                                End If
                                .amount = item.amount
                                .invoice_no = item.invoice_no
                                .invoice_type = item.invoice_type
                                .is_approved = item.is_approved
                                If item.approved_date.HasValue Then
                                    .approved_date = item.approved_date
                                End If

                                .approved_emp_id = item.approved_emp_id
                                If item.accounting_date.HasValue Then
                                    .accounting_date = item.accounting_date
                                End If
                                If item.unapproved_date.HasValue Then
                                    .unapproved_date = item.unapproved_date
                                End If

                                .unapproved_emp_id = item.unapproved_emp_id

                                .is_reviewed = item.is_reviewed
                                .route_num = item.route_num
                                .refund_type = item.refund_type
                                .create_receipt = item.create_receipt

                                If item.payment_type = "REFUND" Then
                                    Dim ref = db.ord010_referrals.FirstOrDefault(Function(p) p.order_num = order_num)
                                    If ref IsNot Nothing AndAlso ref.is_issued Then
                                        If ref.is_complained = False Then
                                            ref.is_complained = True
                                            ref.complained_date = item.create_date
                                        End If
                                    End If
                                End If
                            End With
                            db.SubmitChanges()
                            is_payment_changed = True
                        End If
                    Case enuRecordState.Deleted
                        If item.pkey_SharedPayment.HasValue Then
                            Dim qrySP = db.ord_SharedPayment_Logs.Where(Function(p) p.pkey_shared_payment = item.pkey_SharedPayment).ToList
                            If qrySP.Count > 0 Then
                                db.ord_SharedPayment_Logs.DeleteAllOnSubmit(qrySP)
                            End If
                            Dim qryS = db.ord_SharedPayments.Where(Function(p) p.pkey = item.pkey_SharedPayment).FirstOrDefault
                            If qryS IsNot Nothing Then
                                db.ord_SharedPayments.DeleteOnSubmit(qryS)
                            End If
                            db.SubmitChanges()
                        End If

                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.ord010_payments.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                            HasDeletedPayment = True
                            is_payment_changed = True
                        End If
                End Select
            Next

            Dim DelItems = paymentLst.Where(Function(p) p.record_state = enuRecordState.Deleted).ToList
            For Each item In DelItems
                paymentLst.Remove(item)
            Next

            If paymentLst.Where(Function(p) p.payment_type = "REFUND" AndAlso p.record_state <> enuRecordState.None).Any Then
                '判斷如果訂單為新客訂單,而且有退款, 如果退款超過90%,重設舊客生效日
                CheckRefundAndUpdateFrequentorDate(order_num)

                '判斷如果訂單有轉介, 而且是退款, 如果己發放轉介獎金, 則標示為客訴轉介
                Dim ref = db.ord010_referrals.FirstOrDefault(Function(p) p.order_num = order_num)
                If ref IsNot Nothing AndAlso ref.is_issued Then
                    ref.is_complained = True
                    db.SubmitChanges()
                End If
            End If

            For Each item In paymentLst
                item.record_state = enuRecordState.None
            Next

            If is_payment_changed = True Then
                Dim qryOrd = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                If qryOrd IsNot Nothing Then
                    qryOrd.is_approved = False
                End If
            End If

            db.SubmitChanges()

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = "[*] " & ex.Message
        End Try

        Return rs
    End Function

    ''' <summary>
    ''' 判斷如果訂單為新客訂單,而且有回款, 如果退款超過90%,重設舊客生效日
    ''' </summary>
    ''' <param name="orderNum">Order Number</param>
    Public Shared Sub CheckRefundAndUpdateFrequentorDate(orderNum As String)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim payList = db.ord010_payments.Where(Function(p) p.order_num = orderNum).ToList()
                If payList.Where(Function(p) p.payment_type = "REFUND").Any Then
                    Dim ord = db.ord010s.FirstOrDefault(Function(p) p.order_num = orderNum)
                    If Not ord.payable_amount.HasValue Then
                        ord.payable_amount = 0
                    End If
                    Dim salePrice = ord.payable_amount.Value
                    Dim custId = ord.cust_id
                    Dim cust = db.customers.FirstOrDefault(Function(p) p.cust_id = custId)
                    Dim frequenterDate = cust.frequenter_date
                    If frequenterDate.HasValue Then
                        'Dim restFrequenterDate As Boolean = False
                        If ord.create_date.Date < frequenterDate.Value.Date Then
                            Dim totalPayment = payList.Sum(Function(p) p.amount)
                            Dim totalRefund = payList.Where(Function(p) p.payment_type = "REFUND").ToList().Sum(Function(p) p.amount)
                            If totalRefund < 0 Then
                                totalRefund = -totalRefund
                            End If
                            If salePrice > 0 Then
                                If Convert.ToDouble(totalRefund) / salePrice >= 0.9 Then
                                    Dim firstOrder As ord010 = Nothing
                                    Dim orderList = db.ord010s.Where(Function(p) p.cust_id = custId AndAlso p.order_num <> orderNum AndAlso p.payable_amount.HasValue AndAlso p.payable_amount > 0).OrderBy(Function(p) p.create_date).ToList()
                                    For Each item In orderList
                                        salePrice = item.payable_amount.Value
                                        Dim firstOrderNum = item.order_num
                                        totalPayment = db.ord010_payments.Where(Function(p) p.order_num = firstOrderNum).Sum(Function(p) p.amount)
                                        If Convert.ToDouble(totalPayment) / salePrice >= 0.1 Then
                                            firstOrder = item
                                            Exit For
                                        End If
                                    Next

                                    If firstOrder IsNot Nothing Then
                                        cust.frequenter_date = firstOrder.create_date.AddDays(CustomerFrequenterDays)
                                    Else
                                        cust.is_frequenter = False
                                        cust.frequenter_date = Nothing
                                    End If
                                    db.SubmitChanges()
                                End If
                            End If
                        End If
                    End If
                End If
            End Using
        Catch ex As Exception

        End Try

    End Sub


    Shared Function UpdateOrderPayment(ByVal sender As ord010_payment) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim order_num As String = sender.order_num
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim sb As New StringBuilder
                Dim is_payment_changed As Boolean = True
                Dim pkey As Guid
                Dim item = sender

                pkey = item.pkey
                Select Case item.record_state
                    Case enuRecordState.Inserted
                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.ord010_payments.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If

                        db.ord010_payments.InsertOnSubmit(item)
                        is_payment_changed = True
                    Case enuRecordState.Modified
                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            With qry
                                .payment_type = item.payment_type
                                If Not item.amount.HasValue Then
                                    item.amount = 0
                                End If
                                .amount = item.amount
                                .invoice_no = item.invoice_no
                                .invoice_type = item.invoice_type
                                .is_approved = item.is_approved
                                If item.approved_date.HasValue Then
                                    .approved_date = item.approved_date
                                End If

                                .approved_emp_id = item.approved_emp_id
                                If item.accounting_date.HasValue Then
                                    .accounting_date = item.accounting_date
                                End If
                                If item.unapproved_date.HasValue Then
                                    .unapproved_date = item.unapproved_date
                                End If

                                .unapproved_emp_id = item.unapproved_emp_id
                                .is_reviewed = item.is_reviewed
                                .route_num = item.route_num
                                .refund_type = item.refund_type
                            End With
                            db.SubmitChanges()
                            is_payment_changed = True
                        End If
                    Case enuRecordState.Deleted

                        Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.ord010_payments.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                            is_payment_changed = True
                        End If
                End Select

                If is_payment_changed = True Then
                    Dim qryOrd = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                    If qryOrd IsNot Nothing Then
                        qryOrd.is_approved = False
                        db.SubmitChanges()
                    End If
                End If
                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = "[*] " & ex.Message
            End Try
        End Using
        Return rs
    End Function

    'Shared Function UpdateOrderPayments(ByVal order_num As String, ByVal paymentLst As List(Of ord010_payment)) As ReturnStatus
    '    Dim rs As New ReturnStatus
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        Try
    '            db.ExecuteCommand("DELETE FROM ord010_payment WHERE order_num={0} ", order_num)
    '            'Dim obj As ord010_payment
    '            For Each item In paymentLst
    '                Dim strSQL As String = ""
    '                strSQL = "INSERT INTO ord010_payment "
    '                strSQL &= " (pkey, order_num, payment_type, amount, create_id, create_date, invoice_type, invoice_no) "
    '                strSQL &= " VALUES({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}) "

    '                If String.IsNullOrEmpty((item.invoice_type & "")) Then item.invoice_type = ""
    '                If String.IsNullOrEmpty((item.invoice_no & "")) Then item.invoice_no = ""
    '                db.ExecuteCommand(strSQL, item.pkey, item.order_num, item.payment_type, item.amount, item.create_id, item.create_date, item.invoice_type, item.invoice_no)
    '                'obj = New ord010_payment
    '                'With obj
    '                '    .pkey = item.pkey
    '                '    .order_num = item.order_num
    '                '    .payment_type = item.payment_type
    '                '    .amount = item.amount
    '                '    .create_id = item.create_id
    '                '    .create_date = item.create_date
    '                'End With
    '                'db.ord010_payments.InsertOnSubmit(obj)

    '                db.SubmitChanges()
    '            Next
    '            rs.IsSuccess = True
    '        Catch ex As Exception
    '            rs.IsSuccess = False
    '            rs.message = "[*] " & ex.Message
    '        End Try
    '    End Using
    '    Return rs
    'End Function

    Shared Function UpdateOrd020Payments(ByVal obj As ord020_payment) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim oldObj = db.ord020_payments.Where(Function(p) p.pkey = obj.pkey).FirstOrDefault

                If oldObj IsNot Nothing Then
                    db.ord020_payments.DeleteOnSubmit(oldObj)
                    db.SubmitChanges()
                End If
                Dim newObj As New ord020_payment
                With newObj
                    .pkey = obj.pkey
                    .orderP_num = obj.orderP_num
                    .payment_type = obj.payment_type
                    .amount = obj.amount
                    .create_id = obj.create_id
                    .create_date = obj.create_date
                    .invoice_type = obj.invoice_type
                    .invoice_no = obj.invoice_no
                End With
                db.ord020_payments.InsertOnSubmit(newObj)

                db.SubmitChanges()

                'For Each item In paymentLst
                '    Dim strSQL As String = ""
                '    strSQL = "INSERT INTO ord010_payment "
                '    strSQL &= " (pkey, order_num, payment_type, amount, create_id, create_date, invoice_type, invoice_no) "
                '    strSQL &= " VALUES({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}) "

                '    If String.IsNullOrEmpty((item.invoice_type & "")) Then item.invoice_type = ""
                '    If String.IsNullOrEmpty((item.invoice_no & "")) Then item.invoice_no = ""
                '    'db.ExecuteCommand(strSQL, item.pkey, item.order_num, item.payment_type, item.amount, item.create_id, item.create_date, item.invoice_type, item.invoice_no)
                '    obj = New ord010_payment
                '    With obj
                '        .pkey = item.pkey
                '        .order_num = item.order_num
                '        .payment_type = item.payment_type
                '        .amount = item.amount
                '        .create_id = item.create_id
                '        .create_date = item.create_date
                '    End With
                '    db.ord010_payments.InsertOnSubmit(obj)

                '    db.SubmitChanges()
                'Next
                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = "[*] " & ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function DeleteOrderPayment(ByVal payment As ord010_payment) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                Dim qry = db.ord010_payments.Where(Function(p) p.pkey = payment.pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    Dim strSQL As String = "DELETE FROM ord010_payment WHERE pkey =  {0}"
                    db.ExecuteCommand(strSQL, payment.pkey)
                    Dim qryOrd = db.ord010s.Where(Function(p) p.order_num = payment.order_num).FirstOrDefault
                    If qryOrd IsNot Nothing Then
                        qryOrd.is_approved = False
                    End If
                    db.SubmitChanges()
                End If
                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Shared Function GetPaymentByOrderNum(ByVal ordno As String) As List(Of ord010_payment)
        Dim retval As New List(Of ord010_payment)
        Using db As New BeautyDCDataContext(ConnStr)

            retval = db.ord010_payments.Where(Function(p) p.order_num = ordno).ToList()
            Dim route_num As String
            Dim payment_type As String = ""
            Dim create_id As String = ""
            Dim PaymentTypes = db.sys_payment_types.ToList
            Dim Banks = db.sys_banks.ToList
            Dim EmpList = db.empp010s.ToList
            For Each item In retval
                route_num = item.route_num & ""
                payment_type = item.payment_type & ""
                create_id = item.create_id & ""
                If Not String.IsNullOrEmpty(route_num) Then
                    Dim qry = Banks.Where(Function(p) p.route_num = route_num).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.bank_name = Trim(qry.bank_name & "")
                    End If
                End If

                If Not String.IsNullOrEmpty(payment_type) Then
                    Dim obj = PaymentTypes.Where(Function(p) p.payment_type = payment_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.payment_descr = obj.description
                    End If
                End If
                If Not String.IsNullOrEmpty(item.refund_type) Then
                    Dim obj = PaymentTypes.Where(Function(p) p.payment_type = item.refund_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.refund_type_name = obj.description
                    End If
                End If

                If Not String.IsNullOrEmpty(create_id) Then
                    Dim qry = EmpList.Where(Function(p) p.emp_id = create_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
            Next
        End Using
        Return retval
    End Function

    Shared Function GetPaymentByOrderNum(ByVal ordno As String, rpt_year As Integer, rpt_month As Integer, ex_cash As Boolean) As List(Of ord010_payment)
        Dim retval As New List(Of ord010_payment)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ord = OrderFactory.GetOrderByOrderNum(ordno)
            If ord Is Nothing Then
                Return retval
            End If
            Dim cust_name As String = ord.cust_name
            Dim cust_id As String = ord.cust_id
            Dim lst = db.ord010_payments.Where(Function(p) p.order_num = ordno AndAlso p.payment_type <> "agency" AndAlso p.create_date.Value.Year = rpt_year AndAlso p.create_date.Value.Month = rpt_month).ToList()
            If ex_cash Then
                lst = lst.Where(Function(p) Not (p.payment_type = "CASH" OrElse p.refund_type = "CASH")).ToList()
            End If
            Dim payment_type As String = ""
            Dim create_id As String = ""
            Dim PaymentTypes = db.sys_payment_types.ToList
            Dim Banks = db.sys_banks.ToList
            Dim EmpList = db.empp010s.ToList
            For Each item In lst
                payment_type = item.payment_type & ""
                create_id = item.create_id & ""
                If Not String.IsNullOrEmpty(payment_type) Then
                    Dim obj = PaymentTypes.Where(Function(p) p.payment_type = payment_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.payment_descr = obj.description
                    End If
                End If
                If Not String.IsNullOrEmpty(item.refund_type) Then
                    Dim obj = PaymentTypes.Where(Function(p) p.payment_type = item.refund_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.refund_type_name = obj.description
                    End If
                End If

                If Not String.IsNullOrEmpty(create_id) Then
                    Dim qry = EmpList.Where(Function(p) p.emp_id = create_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
            Next
            Dim payment_dates = lst.Select(Function(p) p.create_date.Value.Date).Distinct().ToList()
            Dim strSQL As String = "exec sp_gen_newnum 'RCPT'"
            For Each item In payment_dates
                Dim pays = lst.Where(Function(p) p.create_date.Value.Date = item).ToList
                Dim pay As New ord010_payment
                pay.pkey = pays.FirstOrDefault.pkey
                pay.create_date = item
                Dim amount = pays.Sum(Function(p) p.amount)
                If amount <= 0 Then
                    Continue For
                End If
                pay.amount = amount
                pay.item_count = pays.Count
                pay.order_num = ordno
                pay.cust_name = cust_name
                pay.cust_id = cust_id
                pay.create_id = pays(0).create_id
                pay.create_name = String.Join("/", pays.Select(Function(p) p.create_name).ToList().ToArray)
                pay.rpt_year = rpt_year
                pay.rpt_month = rpt_month
                pay.ex_cash = ex_cash
                pay.payment_descr = pays(0).payment_descr
                pay.create_receipt = True
                '取得收據編號
                Dim receipt_number As String = pays(0).receipt_number & ""
                If String.IsNullOrEmpty(receipt_number) Then
                    Dim rns = db.ExecuteQuery(Of String)(strSQL).ToList()
                    receipt_number = rns(0)
                End If
                '相同日期, 更新收據編號
                For Each item1 In pays
                    Dim pkey = item1.pkey
                    Dim qryPay = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qryPay IsNot Nothing Then
                        qryPay.create_receipt = True
                        qryPay.receipt_number = receipt_number
                    End If
                Next
                pay.receipt_number = receipt_number
                retval.Add(pay)
            Next
            db.SubmitChanges()
        End Using
        Return retval
    End Function

    Shared Function GetCashPaymentsByOrderNum(ByVal ordno As String, rpt_year As Integer, rpt_month As Integer) As List(Of ord010_payment)
        Dim retval As New List(Of ord010_payment)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ord = OrderFactory.GetOrderByOrderNum(ordno)
            If ord Is Nothing Then
                Return retval
            End If
            Dim cust_name As String = ord.cust_name
            Dim cust_id As String = ord.cust_id
            Dim lst = db.ord010_payments.Where(Function(p) p.order_num = ordno AndAlso p.payment_type <> "agency" AndAlso p.create_date.Value.Year = rpt_year AndAlso p.create_date.Value.Month = rpt_month).ToList()
            lst = lst.Where(Function(p) (p.payment_type = "CASH" OrElse p.refund_type = "CASH")).ToList()

            Dim payment_type As String = ""
            Dim create_id As String = ""
            Dim PaymentTypes = db.sys_payment_types.ToList
            Dim Banks = db.sys_banks.ToList
            Dim EmpList = db.empp010s.ToList
            For Each item In lst
                payment_type = item.payment_type & ""
                create_id = item.create_id & ""
                If Not String.IsNullOrEmpty(payment_type) Then
                    Dim obj = PaymentTypes.Where(Function(p) p.payment_type = payment_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.payment_descr = obj.description
                    End If
                End If
                If Not String.IsNullOrEmpty(item.refund_type) Then
                    Dim obj = PaymentTypes.Where(Function(p) p.payment_type = item.refund_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.refund_type_name = obj.description
                    End If
                End If

                If Not String.IsNullOrEmpty(create_id) Then
                    Dim qry = EmpList.Where(Function(p) p.emp_id = create_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
            Next
            Dim payment_dates = lst.Select(Function(p) p.create_date.Value.Date).Distinct().ToList()
            Dim strSQL As String = "exec sp_gen_newnum 'RCPT'"
            For Each item In payment_dates
                Dim pays = lst.Where(Function(p) p.create_date.Value.Date = item).ToList
                Dim pay As New ord010_payment
                pay.pkey = pays.FirstOrDefault.pkey
                pay.create_date = item
                Dim amount = pays.Sum(Function(p) p.amount)
                If amount <= 0 Then
                    Continue For
                End If
                pay.amount = amount
                pay.item_count = pays.Count
                pay.order_num = ordno
                pay.cust_name = cust_name
                pay.cust_id = cust_id
                pay.create_id = pays(0).create_id
                pay.create_name = String.Join("/", pays.Select(Function(p) p.create_name).ToList().ToArray)
                pay.rpt_year = rpt_year
                pay.rpt_month = rpt_month
                pay.ex_cash = True
                pay.payment_descr = pays(0).payment_descr
                pay.create_receipt = True
                '取得收據編號
                Dim receipt_number As String = pays(0).receipt_number & ""
                If String.IsNullOrEmpty(receipt_number) Then
                    Dim rns = db.ExecuteQuery(Of String)(strSQL).ToList()
                    receipt_number = rns(0)
                End If
                '相同日期, 更新收據編號
                For Each item1 In pays
                    Dim pkey = item1.pkey
                    Dim qryPay = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qryPay IsNot Nothing Then
                        qryPay.create_receipt = True
                        qryPay.receipt_number = receipt_number
                    End If
                Next
                pay.receipt_number = receipt_number
                retval.Add(pay)
            Next
            db.SubmitChanges()
        End Using
        Return retval
    End Function
    Shared Function PaymentTypeConvert(ByVal sender As String) As String
        Dim retVal As String = ""
        Select Case (sender & "").ToUpper().Trim()
            Case "CASH"
                retVal = "現金"
            Case "CREDIT"
                retVal = "信用卡"
            Case "CHECK"
                retVal = "支票"
            Case "REMIT"
                retVal = "匯款"
        End Select
        Return retVal
    End Function

    Shared Function GetProdPaymentByOrderNum(ByVal ordno As String) As List(Of ord020_payment)
        Dim retval As New List(Of ord020_payment)
        Using db As New BeautyDCDataContext(ConnStr)
            retval = db.ord020_payments.Where(Function(p) p.orderP_num = ordno).ToList()
        End Using
        Return retval
    End Function

    Shared Function SearchOrders(onlyHasUsedBalance As Boolean, ByVal ordno As String,
                                 custId As String,
                                 ByVal cust_name As String,
                                 ByVal orderStatus As String, ByVal balanceStatus As String, Optional ByVal emp_name As String = "", Optional ByVal paymentDate As Object = "", Optional ByVal paymentDate2 As Object = "", Optional orderDate As Object = "") As List(Of ord010)
        Dim retVal As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder

            sb.Append(" DECLARE @ordno varchar(30), @cust_name varchar(30) ")
            sb.Append(" DECLARE @orderStatus varchar(10), @balanceStatus varchar(10) ")
            sb.Append(" DECLARE @emp_name varchar(20) ")
            sb.Append(" DECLARE @payment_date date,@payment_date2 date ")
            sb.Append(" SET @ordno = '{0}' ")
            sb.Append(" SET @cust_name = '{1}' ")
            sb.Append(" SET @orderStatus = '{2}' ")
            sb.Append(" SET @balanceStatus = '{3}' ")
            sb.Append(" SET @emp_name = '{4}' ")
            sb.Append(" SET @payment_date = '{5}' ")
            sb.Append(" SET @payment_date2 = '{6}' ")


            sb.Append(" SELECT o.*, cust.cust_name, emp.emp_name AS create_name ")
            sb.Append(" , (SELECT count(*) FROM ord010_items(NOLOCK) WHERE ord_pkey = o.pkey) AS item_count ")
            sb.Append(" , ISNULL((select SUM(amount) from ord010_payment(NOLOCK) where order_num = o.order_num),0) As payment ")
            sb.Append(" , dbo.fnOrderExecStatus(o.order_num) As ExecStatus ")
            sb.Append(" FROM ord010(NOLOCK) o ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = o.create_id ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = o.cust_id ")
            sb.Append(" WHERE 1 = 1 ")

            If Not String.IsNullOrEmpty(ordno) Then
                sb.Append(" AND o.order_num LIKE '%'+ @ordno +'%' ")
            ElseIf Not String.IsNullOrEmpty(cust_name) Then
                If Not String.IsNullOrEmpty(custId) Then
                    sb.Append(String.Format(" AND cust.cust_id = '{0}' ", custId))
                Else
                    sb.Append(" AND CONVERT(varchar,cust.cust_name) like '%' + @cust_name + '%' ")
                End If

            Else
                Select Case orderStatus
                    Case "F"
                        sb.Append(" AND ISNULL(o.is_force_closed,0) = 1 ")
                    Case "C"
                        sb.Append(" AND ISNULL(o.is_closed,0) = 1 AND ISNULL(o.is_force_closed,0) = 0 ")
                    Case "U"
                        sb.Append(" AND ISNULL(o.is_closed,0) = 0 ")
                End Select

                Select Case balanceStatus
                    Case "U"
                        sb.Append(" AND ISNULL((SELECT sum(amount) FROM ord010_payment(NOLOCK) p WHERE p.order_num = o.order_num), 0) < o.payable_amount ")
                    Case "P"
                        sb.Append(" AND ISNULL((SELECT sum(amount) FROM ord010_payment(NOLOCK) p WHERE p.order_num = o.order_num), 0) >= o.payable_amount ")
                End Select
                If Not String.IsNullOrEmpty(emp_name) Then
                    sb.Append(" AND CONVERT(varchar,emp.emp_name) LIKE '%' + @emp_name + '%' ")
                End If

                If Not String.IsNullOrEmpty(paymentDate) AndAlso Not String.IsNullOrEmpty(paymentDate2) Then
                    sb.Append(" AND EXISTS(SELECT * FROM ord010_payment(NOLOCK) WHERE order_num = o.order_num AND CONVERT(date,create_date) BETWEEN @payment_date AND @payment_date2) ")
                ElseIf Not String.IsNullOrEmpty(paymentDate) AndAlso String.IsNullOrEmpty(paymentDate2) Then
                    sb.Append(" AND EXISTS(SELECT * FROM ord010_payment(NOLOCK) WHERE order_num = o.order_num AND @payment_date <= CONVERT(date,create_date)) ")
                ElseIf String.IsNullOrEmpty(paymentDate) AndAlso Not String.IsNullOrEmpty(paymentDate2) Then
                    sb.Append(" AND EXISTS(SELECT * FROM ord010_payment(NOLOCK) WHERE order_num = o.order_num AND CONVERT(date,create_date) <= @payment_date2) ")
                End If

                orderDate = orderDate & ""
                If Not String.IsNullOrEmpty(orderDate) Then
                    Dim ordDate As Date = Convert.ToDateTime(orderDate)
                    Dim ordDateFrom As Date = New Date(ordDate.Year, ordDate.Month, 1)
                    Dim ordDateEnd As Date = ordDateFrom.AddMonths(1).AddDays(-1)
                    If onlyHasUsedBalance Then
                        sb.Append(String.Format(" AND CONVERT(date,o.create_date) BETWEEN '{0}' AND '{1}' ", ordDateFrom.ToString("yyyy/MM/dd"), ordDateEnd.ToString("yyyy/MM/dd")))
                    Else
                        sb.Append(String.Format(" AND CONVERT(date,o.create_date) = '{0}' ", Convert.ToDateTime(orderDate).ToString("yyyy/MM/dd")))
                    End If

                End If
            End If

            ordno &= ""
            cust_name &= ""
            orderStatus &= ""
            balanceStatus &= ""
            paymentDate &= ""
            paymentDate2 &= ""

            retVal = SQLtoLinqCollection(Of ord010)(String.Format(sb.ToString(), ordno, cust_name, orderStatus, balanceStatus, emp_name, paymentDate, paymentDate2))

            For Each item In retVal
                If Not item.is_paidoff.HasValue Then
                    item.is_paidoff = False
                End If
                If Not item.is_closed.HasValue Then
                    item.is_closed = False
                End If
            Next
        End Using
        Return retVal.OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Function SearchDeletedOrders(searchType As String,
                                        Optional orderDateFrom As Date? = Nothing,
                                        Optional orderDateEnd As Date? = Nothing,
                                        Optional custId As String = "",
                                        Optional custName As String = "",
                                        Optional empName As String = "") As List(Of sha_ord010)
        Dim retVal As List(Of sha_ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder

            'sb.Append(" DECLARE @ordno varchar(30), @cust_name varchar(30) ")
            'sb.Append(" DECLARE @orderStatus varchar(10), @balanceStatus varchar(10) ")
            'sb.Append(" DECLARE @emp_name varchar(20) ")
            'sb.Append(" DECLARE @payment_date date,@payment_date2 date ")
            'sb.Append(" SET @ordno = '{0}' ")
            'sb.Append(" SET @cust_name = '{1}' ")
            'sb.Append(" SET @orderStatus = '{2}' ")
            'sb.Append(" SET @balanceStatus = '{3}' ")
            'sb.Append(" SET @emp_name = '{4}' ")
            'sb.Append(" SET @payment_date = '{5}' ")
            'sb.Append(" SET @payment_date2 = '{6}' ")


            sb.Append(" SELECT o.*, cust.cust_name, emp.emp_name AS create_name ")
            sb.Append(" , (SELECT count(*) FROM sha_ord010_items(NOLOCK) WHERE ord_pkey = o.pkey) AS item_count ")
            sb.Append(" , ISNULL((select SUM(amount) from sha_ord010_payment(NOLOCK) where order_num = o.order_num),0) As payment ")
            sb.Append(" , emp1.emp_name as action_name ")
            sb.Append(" FROM sha_ord010(NOLOCK) o ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = o.create_id ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = o.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp1 ON emp1.emp_id = o.action_id ")
            sb.Append(" WHERE 1 = 1 ")
            sb.Append(" AND  action = 'DELETE' ")
            Select Case searchType
                Case "O"
                    If orderDateFrom.HasValue AndAlso orderDateEnd.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date,o.create_date) BETWEEN '{0}' AND '{1}' ", orderDateFrom.Value.ToString("yyyy/MM/dd"), orderDateEnd.Value.ToString("yyyy/MM/dd")))
                    ElseIf orderDateFrom.HasValue AndAlso Not orderDateEnd.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date,o.create_date) >= '{0}' ", orderDateFrom.Value.ToString("yyyy/MM/dd")))
                    ElseIf Not orderDateFrom.HasValue AndAlso orderDateEnd.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date,o.create_date) <= '{0}' ", orderDateEnd.Value.ToString("yyyy/MM/dd")))
                    End If
                Case "D"
                    If orderDateFrom.HasValue AndAlso orderDateEnd.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date,o.action_date) BETWEEN '{0}' AND '{1}' ", orderDateFrom.Value.ToString("yyyy/MM/dd"), orderDateEnd.Value.ToString("yyyy/MM/dd")))
                    ElseIf orderDateFrom.HasValue AndAlso Not orderDateEnd.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date,o.action_date) >= '{0}' ", orderDateFrom.Value.ToString("yyyy/MM/dd")))
                    ElseIf Not orderDateFrom.HasValue AndAlso orderDateEnd.HasValue Then
                        sb.Append(String.Format(" AND CONVERT(date,o.action_date    ) <= '{0}' ", orderDateEnd.Value.ToString("yyyy/MM/dd")))
                    End If
            End Select


            If Not String.IsNullOrEmpty(custName) Then
                If Not String.IsNullOrEmpty(custId) Then
                    sb.Append(String.Format(" AND cust.cust_id = '{0}' ", custId))
                Else
                    sb.Append(" AND CONVERT(varchar,cust.cust_name) like '%' + @cust_name + '%' ")
                End If
            End If

            If Not String.IsNullOrEmpty(empName) Then
                sb.Append(" AND CONVERT(varchar,emp.emp_name) LIKE '%' + @emp_name + '%' ")
            End If


            retVal = SQLtoLinqCollection(Of sha_ord010)(sb.ToString())

            For Each item In retVal
                If Not item.is_paidoff.HasValue Then
                    item.is_paidoff = False
                End If
                If Not item.is_closed.HasValue Then
                    item.is_closed = False
                End If
            Next
        End Using
        Return retVal.OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Function SearchOrders(ByVal ordno As String,
                                 ByVal cust_name As String,
                                 ByVal orderStatus As String, ByVal balanceStatus As String,
                                 dateFrom As Date, dateEnd As Date) As List(Of ord010)
        Dim retVal As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder

            sb.Append(" DECLARE @ordno varchar(30), @cust_name varchar(30) ")
            sb.Append(" DECLARE @orderStatus varchar(10), @balanceStatus varchar(10) ")
            sb.Append(" DECLARE @emp_name varchar(20) ")
            sb.Append(" DECLARE @payment_date date,@payment_date2 date ")
            sb.Append(" SET @ordno = '{0}' ")
            sb.Append(" SET @cust_name = '{1}' ")
            sb.Append(" SET @orderStatus = '{2}' ")
            sb.Append(" SET @balanceStatus = '{3}' ")

            sb.Append(" SELECT o.*, cust.cust_name, emp.emp_name AS create_name ")
            sb.Append(" , (SELECT count(*) FROM ord010_items(NOLOCK) WHERE ord_pkey = o.pkey) AS item_count ")
            sb.Append(" , ISNULL((select SUM(amount) from ord010_payment(NOLOCK) where order_num = o.order_num),0) As payment ")
            sb.Append(" FROM ord010(NOLOCK) o ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = o.create_id ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = o.cust_id ")
            sb.Append(" WHERE 1 = 1 ")

            If Not String.IsNullOrEmpty(ordno) Then
                sb.Append(" AND o.order_num LIKE '%'+ @ordno +'%' ")
            ElseIf Not String.IsNullOrEmpty(cust_name) Then
                sb.Append(" AND CONVERT(varchar,cust.cust_name) like '%' + @cust_name + '%' ")
            Else
                Select Case orderStatus
                    Case "F"
                        sb.Append(" AND ISNULL(o.is_force_closed,0) = 1 ")
                    Case "C"
                        sb.Append(" AND ISNULL(o.is_closed,0) = 1 AND ISNULL(o.is_force_closed,0) = 0 ")
                    Case "U"
                        sb.Append(" AND ISNULL(o.is_closed,0) = 0 ")
                End Select

                Select Case balanceStatus
                    Case "U"
                        sb.Append(" AND ISNULL((SELECT sum(amount) FROM ord010_payment(NOLOCK) p WHERE p.order_num = o.order_num), 0) < o.payable_amount ")
                    Case "P"
                        sb.Append(" AND ISNULL((SELECT sum(amount) FROM ord010_payment(NOLOCK) p WHERE p.order_num = o.order_num), 0) >= o.payable_amount ")
                End Select

                sb.Append(String.Format(" AND CONVERT(date,o.create_date) BETWEEN '{0}' AND '{1}'", dateFrom.ToString("MM/dd/yyyy"), dateEnd.ToString("MM/dd/yyyy")))
            End If


            ordno &= ""
            cust_name &= ""
            orderStatus &= ""
            balanceStatus &= ""

            retVal = SQLtoLinqCollection(Of ord010)(String.Format(sb.ToString(), ordno, cust_name, orderStatus, balanceStatus))

            For Each item In retVal
                If Not item.is_paidoff.HasValue Then
                    item.is_paidoff = False
                End If
                If Not item.is_closed.HasValue Then
                    item.is_closed = False
                End If
                item.balance = item.payable_amount - item.payment
            Next
        End Using
        Return retVal.OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Function Get療程記錄查詢清單(order_num As String, OrderDateFrom As Date?, OrderDateEnd As Date?, CustId As String, strOperator As String, TreatDateFrom As Date?, TreatDateEnd As Date?, heal_no As String, heal_item_no As String, heal_detail_no As String) As List(Of sp_GetTreatHistoryResult)
        '{order_num, order_date_from, order_date_end, cust_id, strOperator, treat_date_from, treat_date_end})
        Dim retval As List(Of sp_GetTreatHistoryResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retval = db.sp_GetTreatHistory(order_num, CustId, OrderDateFrom, OrderDateEnd, TreatDateFrom, TreatDateEnd, strOperator, heal_no, heal_item_no, heal_detail_no).ToList
            For Each item In retval
                item.log_type = item.log_type & ""
                Dim arr = item.log_type.Split("/")
                For i As Integer = 0 To arr.Count - 1
                    arr(i) = Treatment.instance.GetLogTypeDescr(arr(i))
                Next
                item.log_type = String.Join("/", arr)
            Next
        End Using
        Return retval
    End Function

    Shared Function SearchOrdersNew(ByVal ordno As String, ByVal cust_id As String, ByVal cust_name As String, ByVal orderStatus As String, ByVal therapyStatus As String, ByVal app_datetime As String, ByVal app_datetime_end As String, create_name As String, strOperator As String) As List(Of ord010)
        Dim retVal As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            ordno = IIf(ordno Is Nothing, "", ordno)
            cust_name = (cust_name & "").Trim()
            cust_id = (cust_id & "").Trim()
            orderStatus = IIf(orderStatus Is Nothing, "", orderStatus)
            therapyStatus = IIf(therapyStatus Is Nothing, "全部", therapyStatus)
            If app_datetime Is Nothing Then app_datetime = ""
            If app_datetime_end Is Nothing Then app_datetime_end = ""

            Dim sb As New StringBuilder

            sb.Append(" DECLARE @ordno varchar(30), @cust_name varchar(30) ")
            sb.Append(" DECLARE @orderStatus varchar(10), @therapyStatus varchar(10) ")
            sb.Append(" DECLARE @cust_id varchar(30) ")
            sb.Append(" DECLARE @app_date date ")
            sb.Append(String.Format(" SET @ordno = '{0}' ", ordno))
            sb.Append(String.Format(" SET @cust_name = '{0}' ", cust_name))
            sb.Append(String.Format(" SET @cust_id = '{0}' ", cust_id))
            sb.Append(String.Format(" SET @orderStatus = '{0}' ", orderStatus))
            sb.Append(String.Format(" SET @therapyStatus = '{0}' ", therapyStatus))

            sb.Append(" SELECT o.pkey, o.order_num, o.cust_id,photoshot_compare ")
            sb.Append(" ,ISNULL(phone_afterservice,0) AS phone_afterservice , o.comment_noservice, o.payable_amount, o.memo, o.create_id, o.create_date ")
            sb.Append(" ,ISNULL(is_paidoff,0) AS is_paidoff, ISNULL(is_closed, 0) AS is_closed,is_active,before_therapy,after_therapy,is_approved,comm_type,perc_comm,commission,auditor,is_force_closed,force_closed_emp_id,force_closed_date,force_unclosed_emp_id,force_unclosed_date,closed_date,closed_emp_id ")
            sb.Append(" , (SELECT COUNT(*) FROM ord010_items WHERE ord_pkey = o.pkey) AS item_count ")
            sb.Append(" , c.cust_name, emp.emp_name AS create_name ")
            sb.Append(" FROM ord010 o ")
            sb.Append(" LEFT JOIN customer c ON c.cust_id = o.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = o.create_id ")
            sb.Append(" WHERE 1 = 1 ")

            If Not String.IsNullOrEmpty(ordno) Then
                sb.Append(" AND o.order_num like '%' + @ordno + '%' ")
            ElseIf Not String.IsNullOrEmpty(cust_id) Then
                sb.Append(" AND c.cust_id like '%' + @cust_id + '%' ")
            ElseIf Not String.IsNullOrEmpty(cust_name) Then
                sb.Append(" AND CONVERT(varchar,c.cust_name) like '%' + @cust_name + '%' ")
            Else
                If Not String.IsNullOrEmpty(orderStatus) AndAlso orderStatus <> "A" Then
                    Select Case orderStatus
                        Case "F"
                            sb.Append(" AND ISNULL(o.is_force_closed,0) = 1 ")
                        Case "C"
                            sb.Append(" AND ISNULL(o.is_closed,0) = 1 AND ISNULL(o.is_force_closed,0) = 0 ")
                        Case "U"
                            sb.Append(" AND ISNULL(o.is_closed,0) = 0 ")
                    End Select
                End If
                Select Case therapyStatus
                    Case "療程未預約"
                        sb.Append(" AND EXISTS(SELECT * FROM ord010_items WHERE ord_pkey = o.pkey AND therapy_status = 'TU') ")
                        'sb.Append(" AND NOT EXISTS(SELECT * FROM appointments WHERE orditem_pkey IN (SELECT pkey FROM ord010_items WHERE ord_pkey =o.pkey)) ")
                    Case "療程已預約"
                        sb.Append(" AND EXISTS(SELECT * FROM ord010_items WHERE ord_pkey = o.pkey AND therapy_status = 'TA') ")
                        'sb.Append(" AND EXISTS(SELECT * FROM appointments WHERE ISNULL(SignIn,0) = 0 AND orditem_pkey IN (SELECT pkey FROM ord010_items WHERE ord_pkey =o.pkey)) ")
                    Case "療程結案"
                        sb.Append(" AND EXISTS(SELECT * FROM ord010_items WHERE ord_pkey = o.pkey AND therapy_status = 'TC') ")
                        'sb.Append(" SELECT * FROM ord010_items WHERE ISNULL(is_closed, 0) = 1 AND ord_pkey = o.pkey) ")
                    Case "療程進行中"
                        sb.Append(" AND EXISTS(SELECT * FROM ord010_items WHERE ord_pkey = o.pkey AND therapy_status = 'TP') ")
                    Case "預約已確認"
                        sb.Append(" AND EXISTS(SELECT * FROM ord010_items WHERE ord_pkey = o.pkey AND therapy_status = 'AC') ")
                End Select

                If Not String.IsNullOrEmpty(app_datetime) AndAlso Not String.IsNullOrEmpty(app_datetime_end) Then
                    'sb.Append(" AND (SELECT MAX(CONVERT(date,StartDateTime)) from appointments WHERE order_num = o.order_num) BETWEEN '" & app_datetime & "' AND '" & app_datetime_end & "' ")
                    sb.Append(" AND CONVERT(date, o.create_date) BETWEEN '" & app_datetime & "' AND '" & app_datetime_end & "' ")
                ElseIf Not String.IsNullOrEmpty(app_datetime) AndAlso String.IsNullOrEmpty(app_datetime_end) Then
                    'sb.Append(" AND (SELECT MAX(CONVERT(date,StartDateTime)) from appointments WHERE order_num = o.order_num) >= '" & app_datetime & "' ")
                    sb.Append(" AND CONVERT(date, o.create_date) >= '" & app_datetime & "' ")
                ElseIf Not String.IsNullOrEmpty(app_datetime_end) AndAlso String.IsNullOrEmpty(app_datetime) Then
                    'sb.Append(" AND (SELECT MAX(CONVERT(date,StartDateTime)) from appointments WHERE order_num = o.order_num) <= '" & app_datetime_end & "' ")
                    sb.Append(" AND CONVERT(date, o.create_date)  <= '" & app_datetime_end & "' ")
                End If

                If Not String.IsNullOrEmpty(create_name) Then
                    sb.Append(" AND EXISTS(SELECT * FROM appointments AA JOIN empp010 BB ON BB.emp_id = AA.CreateId WHERE AA.order_num = o.order_num AND BB.emp_name like '%" & create_name & "%' ) ")
                End If
                If Not String.IsNullOrEmpty(strOperator) Then
                    sb.Append(" AND EXISTS(SELECT * FROM appointments AA JOIN empp010 BB ON BB.emp_id = AA.emp_id WHERE AA.order_num = o.order_num AND BB.emp_name like '%" & strOperator & "%' ) ")
                End If
            End If

            retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())
            Dim ord_pkey As Guid
            Dim log_descr As String = ""

            Dim order_nums = retVal.Select(Function(p) p.order_num).ToList
            Dim lst1 = db.ord010_items.Where(Function(p) order_nums.Contains(p.orderH_num)).ToList
            For Each order_num In order_nums
                Dim ord = retVal.Where(Function(p) p.order_num = order_num).FirstOrDefault
                If ord.log_types Is Nothing Then
                    ord.log_types = New List(Of String)
                End If
                ord_pkey = ord.pkey
                Dim lst = lst1.Where(Function(p) p.orderH_num = order_num).Select(Function(p) p.log_type).ToList().Distinct
                For Each itm In lst
                    Select Case itm
                        Case "L"
                            log_descr = "雷射"
                        Case "N"
                            log_descr = "針理"
                        Case "M"
                            log_descr = "微整"
                        Case "D", "O"
                            log_descr = "術溶"
                    End Select
                    If Not ord.log_types.Contains(log_descr) Then
                        ord.log_types.Add(log_descr)
                    End If
                Next
            Next
        End Using

        Return retVal.OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Function SearchTreatmentRecord(ByVal orderNum As String _
                                          , ByVal custID As String _
                                          , ByVal record_user As String _
                                          , ByVal dateType As String _
                                          , ByVal dateFrom As Date? _
                                          , ByVal dateEnd As Date?) As List(Of ord010)
        Dim retVal As List(Of ord010)
        Dim sb As New StringBuilder
        sb.Append(" sp_SearchTreatmentRecord ")
        orderNum &= ""
        sb.Append(String.Format(" @orderNum='{0}', ", orderNum))
        custID &= ""
        sb.Append(String.Format(" @custID='{0}', ", custID))
        record_user &= ""
        sb.Append(String.Format(" @record_user='{0}', ", record_user))
        dateType &= ""
        sb.Append(String.Format(" @dateType='{0}', ", dateType))
        If dateFrom.HasValue AndAlso dateEnd.HasValue Then
            sb.Append(String.Format(" @dateFrom='{0}', ", dateFrom.Value.ToString("yyyy/MM/dd")))
            sb.Append(String.Format(" @dateEnd='{0}' ", dateEnd.Value.ToString("yyyy/MM/dd")))
        Else
            sb.Append(" @dateFrom=null, ")
            sb.Append(" @dateEnd=null ")
        End If
        retVal = SQLtoLinqCollection(Of ord010)(sb.ToString(), "", 180)

        'Using db As New BeautyDCDataContext(ConnStr)
        '    orderNum = IIf(orderNum Is Nothing, "", orderNum)
        '    custID = (custID & "").Trim()

        '    Dim sb As New StringBuilder

        '    sb.Append(" DECLARE @ordno varchar(30), @cust_name varchar(30) ")
        '    sb.Append(" DECLARE @orderStatus varchar(10), @therapyStatus varchar(10) ")
        '    sb.Append(" DECLARE @cust_id varchar(30) ")
        '    sb.Append(" DECLARE @app_date date ")
        '    sb.Append(String.Format(" SET @ordno = '{0}' ", orderNum))
        '    sb.Append(String.Format(" SET @cust_id = '{0}' ", custID))

        '    sb.Append(" SELECT o.pkey, o.order_num, o.cust_id,photoshot_compare ")
        '    sb.Append(" ,ISNULL(phone_afterservice,0) AS phone_afterservice , o.comment_noservice, o.payable_amount, o.memo, o.create_id, o.create_date ")
        '    sb.Append(" ,ISNULL(is_paidoff,0) AS is_paidoff, ISNULL(is_closed, 0) AS is_closed,is_active,before_therapy,after_therapy,is_approved,comm_type,perc_comm,commission,auditor,is_force_closed,force_closed_emp_id,force_closed_date,force_unclosed_emp_id,force_unclosed_date,closed_date,closed_emp_id ")
        '    sb.Append(" , (SELECT COUNT(*) FROM ord010_items WHERE ord_pkey = o.pkey) AS item_count ")
        '    sb.Append(" , c.cust_name, emp.emp_name AS create_name ")
        '    sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = o.order_num ),0) As payment ")
        '    sb.Append(" , (SELECT MAX(create_date) FROM ord010_payment WHERE order_num = o.order_num ) As max_date ")
        '    sb.Append(" , (SELECT MIN(create_date) FROM ord010_payment WHERE order_num = o.order_num ) As min_date ")
        '    sb.Append(", ISNULL((SELECT SUM(sharing_payment) FROM ord_SharedPayment_Logs WHERE order_num = o.order_num), 0) as shared_payment")
        '    sb.Append(" FROM ord010 o ")
        '    sb.Append(" LEFT JOIN customer c ON c.cust_id = o.cust_id ")
        '    sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = o.create_id ")
        '    sb.Append(" WHERE 1 = 1 ")

        '    If Not String.IsNullOrEmpty(orderNum) Then
        '        sb.Append(" AND o.order_num like '%' + @ordno + '%' ")
        '    Else
        '        If Not String.IsNullOrEmpty(custID) Then
        '            sb.Append(" AND c.cust_id = @cust_id  ")
        '        End If
        '        If Not String.IsNullOrEmpty(record_user) Then
        '            sb.Append(" AND EXISTS(SELECT * FROM record_item ri ")
        '            'sb.Append(" JOIN record r ON r.record_id = ri.record_id ")
        '            sb.Append(" JOIN record_order_item oo ON oo.record_id = ri.record_id ")
        '            sb.Append(" WHERE oo.order_num = o.order_num ")
        '            sb.Append(String.Format(" And ri.create_user = '{0}' )  ", record_user))
        '        End If
        '        Select Case dateType
        '            Case "O"
        '                If dateFrom.HasValue AndAlso dateEnd.HasValue Then
        '                    sb.Append(String.Format(" AND CONVERT(date, o.create_date) BETWEEN '{0}' AND '{1}' ", dateFrom.Value.ToString("MM/dd/yyyy"), dateEnd.Value.ToString("MM/dd/yyyy")))
        '                ElseIf dateFrom.HasValue AndAlso Not dateEnd.HasValue Then
        '                    'sb.Append(" AND (SELECT MAX(CONVERT(date,StartDateTime)) from appointments WHERE order_num = o.order_num) >= '" & app_datetime & "' ")
        '                    sb.Append(String.Format(" AND CONVERT(date, o.create_date) >= '{0}' ", dateFrom.Value.ToString("MM/dd/yyyy")))
        '                ElseIf dateEnd.HasValue AndAlso Not dateFrom.HasValue Then
        '                    sb.Append(String.Format(" AND CONVERT(date, o.create_date)  <= '{0}' ", dateEnd.Value.ToString("MM/dd/yyyy")))
        '                End If
        '            Case "P"
        '                If dateFrom.HasValue AndAlso dateEnd.HasValue Then
        '                    sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord010_payment WHERE order_num = o.order_num AND CONVERT(date, create_date) BETWEEN '{0}' AND '{1}' )      ", dateFrom.Value.ToString("MM/dd/yyyy"), dateEnd.Value.ToString("MM/dd/yyyy")))
        '                ElseIf dateFrom.HasValue AndAlso Not dateEnd.HasValue Then
        '                    'sb.Append(" AND (SELECT MAX(CONVERT(date,StartDateTime)) from appointments WHERE order_num = o.order_num) >= '" & app_datetime & "' ")
        '                    sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord010_payment WHERE order_num = o.order_num AND CONVERT(date, create_date) >= '{0}' )  ", dateFrom.Value.ToString("MM/dd/yyyy")))
        '                ElseIf dateEnd.HasValue AndAlso Not dateFrom.HasValue Then
        '                    sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord010_payment WHERE order_num = o.order_num AND CONVERT(date, o.create_date)  <= '{0}' ) ", dateEnd.Value.ToString("MM/dd/yyyy")))
        '                End If
        '            Case "R"
        '                If dateFrom.HasValue AndAlso dateEnd.HasValue Then
        '                    sb.Append(" AND EXISTS(SELECT * FROM record_item ri ")
        '                    sb.Append(" JOIN record r ON r.record_id = ri.record_id ")
        '                    sb.Append(" JOIN record_order_item oo ON oo.record_id = r.record_id ")
        '                    sb.Append(" WHERE oo.order_num = o.order_num ")
        '                    sb.Append(String.Format(" AND CONVERT(date, ri.create_time) BETWEEN '{0}' AND '{1}' ", dateFrom.Value.ToString("yyyy/MM/dd"), dateEnd.Value.ToString("yyyy/MM/dd")))
        '                    sb.Append(" )  ")
        '                    'ElseIf dateFrom.HasValue AndAlso Not dateEnd.HasValue Then
        '                    '    'sb.Append(" And (SELECT MAX(CONVERT(date,StartDateTime)) from appointments WHERE order_num = o.order_num) >= '" & app_datetime & "' ")
        '                    '    sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord010_payment WHERE order_num = o.order_num AND CONVERT(date, create_date) >= '{0}' )  ", dateFrom.Value.ToString("MM/dd/yyyy")))
        '                    'ElseIf dateEnd.HasValue AndAlso Not dateFrom.HasValue Then
        '                    '    sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord010_payment WHERE order_num = o.order_num AND CONVERT(date, o.create_date)  <= '{0}' ) ", dateEnd.Value.ToString("MM/dd/yyyy")))
        '                End If
        '            Case "E"
        '                If dateFrom.HasValue AndAlso dateEnd.HasValue Then
        '                    sb.Append(" AND EXISTS(SELECT * FROM record_item ri ")
        '                    sb.Append(" JOIN record r ON r.record_id = ri.record_id ")
        '                    sb.Append(" JOIN record_order_item oo ON oo.record_id = r.record_id ")
        '                    sb.Append(" WHERE oo.order_num = o.order_num ")
        '                    sb.Append(String.Format(" AND CONVERT(date, ri.execute_date) BETWEEN '{0}' AND '{1}' ", dateFrom.Value.ToString("yyyy/MM/dd"), dateEnd.Value.ToString("yyyy/MM/dd")))
        '                    sb.Append(" )  ")
        '                End If
        '        End Select

        '    End If

        '    retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())

        '    For Each item In retVal
        '        Dim order_num As String = item.order_num
        '        item.balance = item.payable_amount - item.payment
        '        Dim min_date = item.min_date
        '        Dim max_date = item.max_date
        '        If min_date.HasValue AndAlso max_date.HasValue Then
        '            If max_date.Value <> min_date.Value Then
        '                item.date_range = String.Format("{0}-{1}", min_date.Value.ToString("yyyy/MM/dd"), max_date.Value.ToString("yyyy/MM/dd"))
        '            Else
        '                item.date_range = max_date.Value.ToString("yyyy/MM/dd")
        '            End If
        '        End If

        '        Dim itemList = GetOrd010_ItemsByOrderNum(order_num)
        '        Dim therapy_statuses As New List(Of String)
        '        Dim record_statuses As New List(Of String)
        '        Dim completed_count = itemList.Where(Function(p) p.therapy_status = LanguageTo("已完成")).Count()
        '        Dim pending_count = itemList.Where(Function(p) p.therapy_status = LanguageTo("未進行")).Count()
        '        Dim progress_count = itemList.Where(Function(p) p.therapy_status = LanguageTo("進行中")).Count()
        '        If completed_count > 0 Then
        '            therapy_statuses.Add(String.Format("{0}[{1}]", LanguageTo("已完成"), completed_count))
        '        End If
        '        If pending_count > 0 Then
        '            therapy_statuses.Add(String.Format("{0}[{1}]", LanguageTo("未進行"), pending_count))
        '        End If
        '        If progress_count > 0 Then
        '            therapy_statuses.Add(String.Format("{0}[{1}]", LanguageTo("進行中"), progress_count))
        '        End If

        '        Dim waiting_count As Integer = 0
        '        Dim reviewed_count As Integer = 0
        '        reviewed_count = itemList.Where(Function(p) p.record_status = LanguageTo("已審核")).Count()
        '        waiting_count = itemList.Where(Function(p) p.record_status = LanguageTo("待審核")).Count()
        '        progress_count = itemList.Where(Function(p) p.record_status = LanguageTo("進行中")).Count()
        '        Dim waitrecord_count = itemList.Where(Function(p) p.record_status = LanguageTo("待記錄")).Count()
        '        Dim null_count = itemList.Where(Function(p) p.record_status = LanguageTo("Null")).Count()
        '        If reviewed_count > 0 Then
        '            record_statuses.Add(String.Format("{0}[{1}]", LanguageTo("已審核"), reviewed_count))
        '        End If
        '        If waiting_count > 0 Then
        '            record_statuses.Add(String.Format("{0}[{1}]", LanguageTo("待審核"), waiting_count))
        '        End If
        '        If waitrecord_count > 0 Then
        '            record_statuses.Add(String.Format("{0}[{1}]", LanguageTo("待記錄"), waitrecord_count))
        '        End If
        '        If progress_count > 0 Then
        '            record_statuses.Add(String.Format("{0}[{1}]", LanguageTo("進行中"), progress_count))
        '        End If
        '        If null_count > 0 Then
        '            record_statuses.Add(String.Format("{0}[{1}]", LanguageTo("Null"), null_count))
        '        End If

        '        If therapy_statuses.Count > 0 Then
        '            item.therapy_status = String.Join(",", therapy_statuses.ToArray)
        '        End If
        '        If record_statuses.Count > 0 Then
        '            item.record_status = String.Join(",", record_statuses.ToArray)
        '        End If
        '    Next
        'End Using

        Return retVal.OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Function OrdComp(ByVal x As ord010, ByVal y As ord010) As Boolean
        Return x.order_num < y.order_num
    End Function

    Shared Function ValidateOrderNumber(ByVal orderNum As String) As ReturnStatus
        Dim retVal As New ReturnStatus() With {.IsSuccess = True, .message = ""}
        Using db As New BeautyDCDataContext(ConnStr)
            Dim obj = db.ord010s.Include(Function(ord) ord.customer).FirstOrDefault(Function(p) p.order_num = orderNum)
            If obj IsNot Nothing Then
                If obj.customer IsNot Nothing Then
                    obj.cust_name = obj.customer.cust_name
                End If
                retVal.Tag = obj
                retVal.IsSuccess = True
            Else
                retVal.IsSuccess = False
                retVal.message = $"- 訂單編號 {orderNum} 不存在"
            End If
        End Using
        Return retVal
    End Function

    Shared Function SearchProdOrders(ByVal ordno As String, ByVal cust_name As String, ByVal orderStatus As String, ByVal balanceStatus As String) As List(Of ord020)
        Dim retVal As List(Of ord020)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord020s.Where(Function(p) (String.IsNullOrEmpty(ordno) OrElse p.orderP_num.Contains(ordno)) _
                                          AndAlso (String.IsNullOrEmpty(cust_name) OrElse p.cust_name.Contains(cust_name)) _
                                          AndAlso (orderStatus = "A" OrElse (orderStatus = "C" AndAlso p.is_closed) OrElse (orderStatus = "U" AndAlso p.is_closed = False)) _
                                          AndAlso (balanceStatus = "A" OrElse (balanceStatus = "P" AndAlso p.is_paidoff) OrElse (balanceStatus = "U" AndAlso p.is_paidoff = False))
                                          ).OrderByDescending(Function(pp) pp.create_date).ToList

            For Each item In retVal
                If item.is_claimed = True Then
                    item.claim_status = True
                Else
                    item.claim_status = False
                End If
                If item.is_paidoff = Nothing Then
                    item.is_paidoff = False
                End If
                If item.is_closed = Nothing Then
                    item.is_closed = False
                End If
                If item.is_claimed = Nothing Then
                    item.is_claimed = False
                End If
                If item.sale_price Is Nothing Then
                    item.sale_price = 0
                End If
                If Not String.IsNullOrEmpty(item.update_id & "") Then
                    Dim update_id As String = item.update_id
                    Dim obj = db.empp010s.Where(Function(p) p.emp_id = update_id).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.update_name = obj.emp_name
                        item.emp_code = Trim(obj.emp_code & "")
                    End If
                End If


            Next
        End Using
        Return retVal
    End Function

    Shared Function GetOrderItemsByOrd010(ByVal pkey_root As Guid, ByVal master_no As String, ByVal item_no As String, part_no As String, ByVal detail_no As String) As List(Of sp_GetCustOrd010ItemsResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sp_GetCustOrd010Items(IIf(pkey_root = Guid.Empty, Nothing, pkey_root) _
                                      , IIf(String.IsNullOrEmpty(master_no), Nothing, master_no) _
                                      , IIf(String.IsNullOrEmpty(item_no), Nothing, item_no) _
                                      , IIf(String.IsNullOrEmpty(part_no), Nothing, part_no) _
                                      , IIf(String.IsNullOrEmpty(detail_no), Nothing, detail_no)).ToList()

            If Not String.IsNullOrEmpty(part_no) Then
                'retVal = retVal.Where(Function(p) p.)
            End If
            Return (From ret In retVal Order By ret.item_id, ret.item_qty Descending Select ret).ToList()

        End Using
    End Function

    Shared Function GetOrderItemsByCustID(ByVal cust_id As String, ByVal startDate As Date, ByVal endDate As Date) As List(Of sp_cust_saleitemsResult)
        Using db As New BeautyDCDataContext(ConnStr)

            Return db.sp_cust_saleitems(cust_id, startDate, endDate).ToList()
        End Using
    End Function

    Shared Function GetOrdersByCustID(ByVal cust_id As String, ByVal startDate As Date, ByVal endDate As Date) As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            sb.Append(" SELECT ord.* ")
            sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num AND YEAR(create_date) = YEAR(ord.create_date) AND MONTH(create_date) = MONTH(ord.create_date)), 0) as payment ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(String.Format(" WHERE cust_id = '{0}' ", cust_id))
            sb.Append(String.Format(" AND CONVERT(date, create_date) BETWEEN '{0}' AND '{1}' ", startDate.ToString("yyyy/MM/dd"), endDate.ToString("yyyy/MM/dd")))

            Dim retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())
            Return retVal
        End Using
    End Function

    Shared Function GetOrderItemsByOrd020(ByVal prod_no As String) As List(Of sp_GetCustOrd020ItemsResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sp_GetCustOrd020Items(IIf(String.IsNullOrEmpty(prod_no), Nothing, prod_no)).ToList()

            Return (From ret In retVal Order By ret.item_id, ret.item_qty Descending Select ret).ToList()
        End Using
    End Function

    Shared Function GetOrderItemsByOrd020(ByVal intYr As Integer, ByVal intMon As Integer, ByVal prod_no As String) As List(Of ord020_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = From ord In db.ord010s
                         Join itm In db.ord020_items On itm.orderP_num Equals ord.order_num
                         Where itm.prod_no = prod_no AndAlso ord.create_date.Year = intYr AndAlso ord.create_date.Month = intMon
                         Order By itm.prod_no
                         Select itm

            Dim order_num As String
            For Each item In retVal
                order_num = item.orderP_num
                order_num = item.orderP_num
                Dim ordHeader = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                If ordHeader IsNot Nothing Then
                    item.order_date = ordHeader.create_date
                End If

                Dim strCustName = (From ord In db.ord010s
                                   Join cust In db.customers On cust.cust_id Equals ord.cust_id
                                   Where ord.order_num = order_num
                                   Select cust.cust_name).FirstOrDefault

                item.cust_name = strCustName
            Next
            Return retVal.ToList()
        End Using
    End Function

    Shared Function GetOrderItemsByTrackingOperateDates(ByVal days As Integer) As List(Of sp_track_operate_custResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sp_track_operate_cust(days).ToList()
            Return (From ret In retVal Order By ret.operate_date Select ret).ToList()
        End Using
    End Function

    Shared Function GetReportOrderItemsByOrderNum(ByVal order_num As String) As List(Of ord010_item)
        Dim retVal As List(Of ord010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            'Dim masterno As String, itemno As String
            Dim cust_id As String = ""
            Dim sb As New StringBuilder
            sb.Append(" SELECT AA.* ")
            sb.Append(" , CASE WHEN parent_ckey IS NOT NULL THEN '' ELSE sale_descr END sale_method ")
            'sb.Append(" , detail_full_name  ")
            sb.Append(" , ISNULL((SELECT BusinessBonus FROM heal_master WHERE heal_no = LEFT(AA.heal_detail_no,2)), 0) As BusinessBonus  ")
            sb.Append(" FROM ( ")
            sb.Append(" SELECT itm.pkey,itm.ord_pkey,itm.heal_detail_no,itm.method_code,itm.qty,itm.sale_count,itm.sale_price,itm.discount,itm.create_id ")
            sb.Append(" ,itm.create_date,itm.additional_items,itm.is_closed,itm.closed_emp_id,itm.closed_date,itm.comm_tsf_count,st.type_name As sale_type,ckey ")
            sb.Append(" ,itm.parent_ckey,itm.original_sale_price,itm.original_discount,itm.combined_name,itm.therapy_status ")
            sb.Append(" ,CASE WHEN itm.defined_price IS NOT NULL THEN itm.defined_price ")
            sb.Append(" WHEN itm.defined_price IS NULL AND itm.method_code = 'S' THEN itm.qty * ISNULL(dtl.unit_price, 0) ")
            sb.Append(" WHEN itm.defined_price IS NULL AND itm.method_code = 'P' THEN itm.qty * ISNULL(dtl.pack_price, 0) ")
            sb.Append(" ELSE 0 END defined_price ")

            sb.Append(" , CASE WHEN itm.ckey IS NULL AND itm.parent_ckey IS NULL THEN 0  ")
            sb.Append(" ELSE 1 END grp ")
            sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN itm.ckey ELSE itm.parent_ckey END [!grp2] ")
            sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN itm.combined_name  ")
            sb.Append(" ELSE ISNULL(itm.full_name,'')  END AS detail_full_name ")
            sb.Append(" , sm.method_description AS sale_descr ")
            sb.Append(" , CASE WHEN itm.ckey IS NULL THEN 1 ELSE 0 END AS is_count")
            sb.Append(" , itm.parent_pkey, itm.unit ")
            sb.Append(" FROM ord010_items itm ")
            sb.Append(" JOIN ord010 ord ON ord.pkey = itm.ord_pkey ")
            sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN sys_sale_type st ON st.sale_type = itm.sale_type ")
            'sb.Append(" LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no ")
            'sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = hitm.heal_no  ")
            sb.Append(" LEFT JOIN sys_sale_method sm ON sm.method_code = itm.method_code  ")
            sb.Append(" WHERE ord.order_num = '" & order_num & "' ")
            sb.Append(" ) AA ")
            sb.Append(" WHERE ckey IS NULL ")
            sb.Append(" ORDER BY grp, [!grp2], ckey DESC, parent_ckey, parent_pkey,heal_detail_no ")
            retVal = SQLtoLinqCollection(Of ord010_item)(sb.ToString())

        End Using
        Return retVal
    End Function
    Shared Function GetBrieftOrderItemsByOrderPkey(ByVal pkey_ord As Guid) As List(Of ord010_item)
        Dim retVal As List(Of ord010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            'retVal = db.ord010_items.Where(Function(p) p.ord_pkey = pkey_ord).OrderBy(Function(p) p.heal_detail_no).ToList
            Dim sb As New StringBuilder
            sb.Append(" SELECT itm.*, sm.method_description as sale_method, st.type_name as sale_type_name ")
            sb.Append(" FROM ord010_items itm ")
            sb.Append(" LEFT JOIN sys_sale_method sm ON sm.method_code = itm.method_code ")
            sb.Append(" LEFT JOIN sys_sale_type st ON st.sale_type = itm.sale_type ")
            sb.Append(String.Format(" WHERE itm.ord_pkey = '{0}' ", pkey_ord.ToString()))

            retVal = SQLtoLinqCollection(Of ord010_item)(sb.ToString())
        End Using
        Return retVal
    End Function

    Shared Function GetOrderItemsByOrderNumber(ByVal order_num As String) As List(Of ord010_item)
        Dim retVal As New List(Of ord010_item)

        Dim db As New BeautyDCDataContext(ConnStr)
        Dim ord = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
        If ord IsNot Nothing Then
            retVal = OrderFactory.GetOrderItemsByOrderPkey(ord.pkey)
        End If
        Return retVal
    End Function

    Shared Function GetOrderItemsByOrderPkey(ByVal pkey_ord As Guid) As List(Of ord010_item)
        Dim retVal As List(Of ord010_item)
        Dim pkey As Guid
        Dim cust_id As String = ""
        Dim order_num As String = ""
        Dim ordObj As ord010 = Nothing
        Dim intTotalPayment As Integer = 0
        Dim intOrd010Amount As Integer = 0
        Dim intOrd020Amount As Integer = 0
        Dim heal_item_no As String = ""

        Using db As New BeautyDCDataContext(ConnStr)
            ordObj = db.ord010s.Where(Function(p) p.pkey = pkey_ord).FirstOrDefault
            If ordObj IsNot Nothing Then
                order_num = ordObj.order_num
                intTotalPayment = db.ord010_payments.Where(Function(p) p.order_num = order_num).Select(Function(p) p.amount).ToList().Sum()
                intOrd010Amount = db.ord010_items.Where(Function(p) p.ord_pkey = pkey_ord).Select(Function(p) p.sale_price).ToList().Sum()
                intOrd020Amount = db.ord020_items.Where(Function(p) p.orderP_num = order_num).Select(Function(p) p.qty * p.unit_price).ToList().Sum()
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
            sb.Append(" , ISNULL((SELECT COUNT(*) FROM record_item ri ")
            sb.Append(" JOIN record_order_item roi ON roi.record_id = ri.record_id ")
            sb.Append(" WHERE roi.item_id = itm.pkey),0) As record_count ")
            sb.Append(" , dbo.fnTreatItemBalance(itm.pkey) As used_balance ")
            sb.Append(" , dbo.fnTreatItemBalanceQty(itm.pkey) As used_balance_qty ")
            sb.Append(" FROM ord010_items(NOLOCK) itm ")
            sb.Append(" LEFT JOIN ord010(NOLOCK) ord ON ord.pkey = itm.ord_pkey  ")
            sb.Append(" LEFT JOIN sys_sale_method(NOLOCK) sm ON sm.method_code = itm.method_code ")
            sb.Append(" LEFT JOIN heal_detail(NOLOCK) dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_item(NOLOCK) hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
            sb.Append(" LEFT JOIN heal_master(NOLOCK) mst ON mst.heal_no = hitm.heal_no  ")
            sb.Append(" LEFT JOIN sys_sale_type(NOLOCK) st ON st.sale_type = itm.sale_type")
            sb.Append(String.Format(" WHERE ord.pkey = '{0}' AND itm.ckey IS NULL ", pkey_ord.ToString()))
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
            sb.Append(" , ISNULL((SELECT COUNT(*) FROM record_item ri ")
            sb.Append(" JOIN record_order_item roi ON roi.record_id = ri.record_id ")
            sb.Append(" WHERE roi.item_id = itm.pkey),0) As record_count ")
            sb.Append(" , dbo.fnTreatItemBalance(itm.pkey) As used_balance ")
            sb.Append(" , dbo.fnTreatItemBalanceQty(itm.pkey) As used_balance_qty ")
            sb.Append(" FROM ord010_items(NOLOCK) itm ")
            sb.Append(" LEFT JOIN ord010(NOLOCK) ord ON ord.pkey = itm.ord_pkey  ")
            sb.Append(" LEFT JOIN sys_sale_method(NOLOCK) sm On sm.method_code = itm.method_code ")
            sb.Append(" LEFT JOIN heal_detail(NOLOCK) dtl On dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_master(NOLOCK) mst On mst.heal_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN sys_sale_type(NOLOCK) st On st.sale_type = itm.sale_type")
            sb.Append(String.Format(" WHERE ord.pkey = '{0}' AND itm.ckey IS NOT NULL ", pkey_ord.ToString()))
            sb.Append(" ) T WHERE ckey IS NULL ")
            retVal = SQLtoLinqCollection(Of ord010_item)(sb.ToString(), "", 180)

            Dim therapy_status As String = ""
            Dim therapy_status_descr As String = ""
            Dim qrySaleConfigs = db.comm_sale_configs.ToList()

            'Dim cust_imgs = db.customer_images.Where(Function(p) p.cust_id = cust_id AndAlso p.order_num = order_num).ToList()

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

                If Not item.shared_payment.HasValue Then
                    item.shared_payment = 0
                End If
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetDeletedOrderItemsByOrderPkey(ByVal pkey_ord As Guid) As List(Of sha_ord010_item)
        Dim retVal As List(Of sha_ord010_item)
        Dim pkey As Guid
        Dim cust_id As String = ""
        Dim order_num As String = ""
        Dim ordObj As sha_ord010 = Nothing
        Dim intTotalPayment As Integer = 0
        Dim intOrd010Amount As Integer = 0
        Dim intOrd020Amount As Integer = 0
        Dim heal_item_no As String = ""

        Using db As New BeautyDCDataContext(ConnStr)
            ordObj = db.sha_ord010s.Where(Function(p) p.pkey = pkey_ord).FirstOrDefault
            If ordObj IsNot Nothing Then
                order_num = ordObj.order_num
                intTotalPayment = db.sha_ord010_payments.Where(Function(p) p.order_num = order_num).Select(Function(p) p.amount).ToList().Sum()
                intOrd010Amount = db.sha_ord010_items.Where(Function(p) p.ord_pkey = pkey_ord).Select(Function(p) p.sale_price).ToList().Sum()
                intOrd020Amount = db.sha_ord020_items.Where(Function(p) p.orderP_num = order_num).Select(Function(p) p.qty * p.unit_price).ToList().Sum()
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
            sb.Append(" , ISNULL((SELECT COUNT(*) FROM record_item ri ")
            sb.Append(" JOIN record_order_item roi ON roi.record_id = ri.record_id ")
            sb.Append(" WHERE roi.item_id = itm.pkey),0) As record_count ")
            sb.Append(" FROM ord010_items(NOLOCK) itm ")
            sb.Append(" LEFT JOIN ord010(NOLOCK) ord ON ord.pkey = itm.ord_pkey  ")
            sb.Append(" LEFT JOIN sys_sale_method(NOLOCK) sm ON sm.method_code = itm.method_code ")
            sb.Append(" LEFT JOIN heal_detail(NOLOCK) dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_item(NOLOCK) hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
            sb.Append(" LEFT JOIN heal_master(NOLOCK) mst ON mst.heal_no = hitm.heal_no  ")
            sb.Append(" LEFT JOIN sys_sale_type(NOLOCK) st ON st.sale_type = itm.sale_type")
            sb.Append(String.Format(" WHERE ord.pkey = '{0}' AND itm.ckey IS NULL ", pkey_ord.ToString()))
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
            sb.Append(" , ISNULL((SELECT COUNT(*) FROM record_item ri ")
            sb.Append(" JOIN record_order_item roi ON roi.record_id = ri.record_id ")
            sb.Append(" WHERE roi.item_id = itm.pkey),0) As record_count ")
            sb.Append(" FROM ord010_items(NOLOCK) itm ")
            sb.Append(" LEFT JOIN ord010(NOLOCK) ord ON ord.pkey = itm.ord_pkey  ")
            sb.Append(" LEFT JOIN sys_sale_method(NOLOCK) sm On sm.method_code = itm.method_code ")
            sb.Append(" LEFT JOIN heal_detail(NOLOCK) dtl On dtl.heal_detail_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN heal_master(NOLOCK) mst On mst.heal_no = itm.heal_detail_no  ")
            sb.Append(" LEFT JOIN sys_sale_type(NOLOCK) st On st.sale_type = itm.sale_type")
            sb.Append(String.Format(" WHERE ord.pkey = '{0}' AND itm.ckey IS NOT NULL ", pkey_ord.ToString()))
            sb.Append(" ) T WHERE ckey IS NULL ")
            'retVal = SQLtoLinqCollection(Of sha_ord010_item)(sb.ToString(), "", 180)
            retVal = db.sha_ord010_items.Where(Function(p) p.action = "DELETE" AndAlso p.ord_pkey = pkey_ord).ToList()

            'Dim therapy_status As String = ""
            'Dim therapy_status_descr As String = ""
            'Dim qrySaleConfigs = db.comm_sale_configs.ToList()

            ''Dim cust_imgs = db.customer_images.Where(Function(p) p.cust_id = cust_id AndAlso p.order_num = order_num).ToList()

            'Dim RatioA As Double? = Nothing
            'Dim RatioB As Double? = Nothing
            'Dim SDs = db.comm_configs.Where(Function(p) p.comm_type.Contains("SD")).ToList
            'Dim SD = SDs.Where(Function(p) p.comm_type = "SDA").FirstOrDefault
            'If SD IsNot Nothing Then
            '    RatioA = SD.perc1.Value
            'End If
            'SD = SDs.Where(Function(p) p.comm_type = "SDB").FirstOrDefault
            'If SD IsNot Nothing Then
            '    RatioB = SD.perc1.Value
            'End If

            'Dim operation_adjust_As = db.comm_operation_adjust_As.ToList()
            'For Each item In retVal
            '    pkey = item.pkey

            '    If item.heal_detail_no.StartsWith("01") _
            '        OrElse item.heal_detail_no.StartsWith("02") Then

            '        item.RatioA = RatioA
            '        item.RatioB = RatioB
            '        item.OperationAdjustA = operation_adjust_As.Where(Function(p) p.pkey_ord_item = pkey).Any
            '    End If

            '    If item.ckey.HasValue Then
            '        item.full_name = item.combined_name
            '    End If

            '    '讓療程實收金額
            '    Dim intSalePrice As Integer = IIf(item.sale_price.HasValue, item.sale_price, 0)
            '    Dim intSharedReceiving As Integer = 0
            '    If (Convert.ToDouble(intOrd010Amount) + Convert.ToDouble(intOrd020Amount)) > 0 Then
            '        intSharedReceiving = Math.Round(Convert.ToDouble(intTotalPayment) * Convert.ToDouble(intSalePrice) / (Convert.ToDouble(intOrd010Amount) + Convert.ToDouble(intOrd020Amount)), 0)
            '    End If
            '    item.real_receiving = intSharedReceiving

            '    '業務獎金比率清單
            '    Dim qrySaleConfig = qrySaleConfigs.Where(Function(p) p.heal_item_no = heal_item_no).ToList()
            '    If qrySaleConfig.Count > 0 Then
            '        Dim intMaxAmount = qrySaleConfig.Select(Function(p) p.ceil_amount).ToList().Max()
            '        Dim intMinAmount = qrySaleConfig.Select(Function(p) p.floor_amount).ToList().Min()

            '        Dim qualifiedCriteria = qrySaleConfig.Where(Function(p) p.floor_amount <= intSharedReceiving AndAlso intSharedReceiving <= p.ceil_amount).ToList()
            '        If qualifiedCriteria.Count > 0 Then
            '            item.comm_sale_perc = qualifiedCriteria.Select(Function(p) p.perc).ToList().Max()
            '        Else
            '            If intSharedReceiving > intMaxAmount Then
            '                item.comm_sale_perc = qrySaleConfig.Where(Function(p) p.ceil_amount = intMaxAmount).Select(Function(p) p.perc).ToList().Max()
            '            Else
            '                item.comm_sale_perc = 0
            '            End If
            '        End If
            '    Else
            '        item.comm_sale_perc = 0
            '    End If

            '    If Not item.shared_payment.HasValue Then
            '        item.shared_payment = 0
            '    End If
            'Next
        End Using
        Return retVal
    End Function

    Shared Function GetOrd010_ItemsByOrderNum(ByVal order_num As String, Optional recordLogNotNeeded As Boolean = False) As List(Of ord010_item)
        Dim retVal As List(Of ord010_item)
        Dim sb As New StringBuilder
        If recordLogNotNeeded Then
            sb.Append(String.Format("sp_GetOrd010_ItemsByOrderNum_V1 '{0}', 1 ", order_num))
        Else
            sb.Append(String.Format("sp_GetOrd010_ItemsByOrderNum_V1 '{0}', 0 ", order_num))
        End If

        retVal = SQLtoLinqCollection(Of ord010_item)(sb.ToString())

        'Using db As New BeautyDCDataContext(ConnStr)
        '    sb.Append(" SELECT DISTINCT T.* ")
        '    sb.Append(" , CASE WHEN EXISTS(SELECT * FROM record_item WHERE record_id = ro.record_id AND is_reviewed=0) THEN CONVERT(bit,0) ELSE CONVERT(bit,1) END as record_reviewed ")
        '    sb.Append(" FROM ( ")
        '    sb.Append(" SELECT itm.pkey, itm.ord_pkey, itm.heal_detail_no, itm.method_code ")
        '    sb.Append(" , itm.qty ")
        '    sb.Append(" , itm.sale_count ")
        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume, 0) > 0 THEN dtl.volume * itm.qty ELSE itm.sale_count End As therapy_count ")
        '    sb.Append(" , itm.sale_price, itm.discount, itm.create_id, itm.create_date,itm.additional_items ")
        '    sb.Append(" , itm.is_closed, itm.closed_emp_id, itm.closed_date, itm.comm_tsf_count, itm.sale_type,st.type_name as sale_type_name, itm.ckey, itm.parent_ckey ")
        '    sb.Append(" , itm.original_sale_price, itm.original_discount , itm.combined_name , itm.therapy_status  ")
        '    sb.Append(" , ord.order_num  ")
        '    sb.Append(" , sm.method_description AS sale_method ")
        '    sb.Append(" , itm.full_name AS detail_full_name ")
        '    sb.Append(" , itm.full_name ")
        '    sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN 0 ELSE hitm.comm_tsf_first END AS comm_tsf_first ")
        '    sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN 0 ELSE hitm.comm_tsf_next END AS comm_tsf_next ")
        '    sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN NULL ELSE dtl.detail_name END AS detail_name ")
        '    sb.Append(" , itm.defined_price, base_price, ISNULL((SELECT SUM(sharing_payment) FROM ord_SharedPayment_Logs WHERE item_key=itm.pkey),0) as shared_payment ")
        '    sb.Append(" , itm.log_type ")
        '    sb.Append(" , itm.item_name ")
        '    sb.Append(" , hitm.heal_no ")
        '    sb.Append(" , hitm.heal_item_no  ")
        '    sb.Append(" , hitm.comm_cost  ")
        '    sb.Append(" , itm.master_name ")
        '    sb.Append(" , itm.unit ")
        '    sb.Append(" , oi.record_id ")
        '    'sb.Append(" , r.update_date ")
        '    sb.Append(" , ISNULL((SELECT COUNT(*) FROM record_item WHERE record_id = oi.record_id),0) As record_count ")
        '    sb.Append(" , itm.use_unit ")
        '    sb.Append(" , itm.use_qty ")
        '    sb.Append(" , itm.total_use_qty ")
        '    sb.Append(" FROM ord010_items itm ")
        '    sb.Append(" LEFT JOIN ord010 ord ON ord.pkey = itm.ord_pkey  ")
        '    sb.Append(" LEFT JOIN sys_sale_method sm ON sm.method_code = itm.method_code ")
        '    sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
        '    sb.Append(" LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
        '    sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = hitm.heal_no  ")
        '    sb.Append(" LEFT JOIN sys_sale_type st ON st.sale_type = itm.sale_type")
        '    sb.Append(" LEFT JOIN record_order_item oi ON oi.item_id = itm.pkey ")
        '    'sb.Append(" LEFT JOIN record r ON r.record_id = oi.record_id ")
        '    sb.Append(String.Format(" WHERE ord.order_num = '{0}' AND itm.ckey IS NULL ", order_num))
        '    sb.Append(" AND itm.heal_detail_no IS NOT NULL ")
        '    sb.Append(" UNION ")
        '    sb.Append(" SELECT itm.pkey, itm.ord_pkey, itm.heal_detail_no, itm.method_code ")
        '    sb.Append(" , itm.qty ")
        '    sb.Append(" , itm.sale_count ")
        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume, 0) >0 THEN dtl.volume * itm.qty ELSE itm.sale_count End As therapy_count ")
        '    sb.Append(" , itm.sale_price, itm.discount, itm.create_id, itm.create_date,itm.additional_items ")
        '    sb.Append(" , itm.is_closed, itm.closed_emp_id, itm.closed_date, itm.comm_tsf_count, itm.sale_type, st.type_name as sale_type_name, itm.ckey, itm.parent_ckey ")
        '    sb.Append(" , itm.original_sale_price, itm.original_discount , itm.combined_name , itm.therapy_status  ")
        '    sb.Append(" , ord.order_num  ")
        '    sb.Append(" , sm.method_description AS sale_method ")
        '    sb.Append(" , itm.combined_name AS detail_full_name ")
        '    sb.Append(" , itm.full_name ")
        '    sb.Append(" , 0 AS comm_tsf_first ")
        '    sb.Append(" , 0 AS comm_tsf_next ")
        '    sb.Append(" , NULL AS detail_name ")
        '    sb.Append(" , itm.defined_price, base_price, shared_payment ")
        '    sb.Append(" , itm.log_type ")
        '    sb.Append(" , itm.item_name ")
        '    sb.Append(" , itm.heal_detail_no ")
        '    sb.Append(" , '' AS heal_item_no  ")
        '    sb.Append(" , 0 comm_cost  ")
        '    sb.Append(" , itm.master_name ")
        '    sb.Append(" , itm.unit ")
        '    sb.Append(" , oi.record_id ")
        '    'sb.Append(" , r.update_date ")
        '    sb.Append(" , ISNULL((SELECT COUNT(*) FROM record_item WHERE record_id = oi.record_id),0) As record_count ")
        '    sb.Append(" , itm.use_unit ")
        '    sb.Append(" , itm.use_qty ")
        '    sb.Append(" , itm.total_use_qty ")
        '    sb.Append(" FROM ord010_items itm ")
        '    sb.Append(" LEFT JOIN ord010 ord ON ord.pkey = itm.ord_pkey  ")
        '    sb.Append(" LEFT JOIN sys_sale_method sm ON sm.method_code = itm.method_code ")
        '    sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
        '    sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = itm.heal_detail_no  ")
        '    sb.Append(" LEFT JOIN sys_sale_type st ON st.sale_type = itm.sale_type")
        '    sb.Append(" LEFT JOIN record_order_item oi ON oi.item_id = itm.pkey ")
        '    'sb.Append(" LEFT JOIN record r ON r.record_id = oi.record_id ")
        '    sb.Append(String.Format(" WHERE ord.order_num = '{0}' AND itm.ckey IS NOT NULL ", order_num.ToString()))
        '    sb.Append(" AND itm.heal_detail_no IS NOT NULL ")
        '    sb.Append(" ) T ")
        '    sb.Append(" LEFT JOIN record_order_item ro ON ro.item_id = T.pkey ")
        '    sb.Append(" WHERE ckey IS NULL ")

        '    retVal = SQLtoLinqCollection(Of ord010_item)(sb.ToString())
        '    Dim pkey As Guid

        '    Dim therapy_status As String = ""

        '    Dim RatioA As Double? = Nothing
        '    Dim RatioB As Double? = Nothing
        '    Dim SDs = db.comm_configs.Where(Function(p) p.comm_type.Contains("SD")).ToList
        '    Dim SD = SDs.Where(Function(p) p.comm_type = "SDA").FirstOrDefault
        '    If SD IsNot Nothing Then
        '        RatioA = SD.perc1.Value
        '    End If
        '    SD = SDs.Where(Function(p) p.comm_type = "SDB").FirstOrDefault
        '    If SD IsNot Nothing Then
        '        RatioB = SD.perc1.Value
        '    End If

        '    Dim recordOrderItems = db.record_order_items.Where(Function(p) p.order_num = order_num).ToList
        '    Dim detailList = db.heal_details.ToList()
        '    For Each item In retVal
        '        pkey = item.pkey
        '        If Not item.use_qty.HasValue Then
        '            item.use_qty = 1
        '        End If
        '        Dim rec_item = recordOrderItems.Where(Function(p) p.item_id = pkey).FirstOrDefault
        '        Dim total_use_qty = item.use_qty * item.qty
        '        Dim used_qty As Double = 0
        '        If rec_item IsNot Nothing Then
        '            If rec_item.record IsNot Nothing Then
        '                used_qty = rec_item.record.record_items.Where(Function(p) p.qty.HasValue).Sum(Function(p) p.qty.Value)
        '            End If
        '        End If
        '        item.therapy_used_qty = used_qty
        '        Dim balance = Convert.ToDecimal(total_use_qty - used_qty)
        '        item.therapy_balance = balance

        '        If item.record_count = 0 Then
        '            therapy_status = LanguageTo("未進行")
        '        ElseIf balance = 0 Then
        '            therapy_status = LanguageTo("已完成")
        '        ElseIf used_qty > 0 AndAlso used_qty < total_use_qty Then
        '            therapy_status = LanguageTo("進行中")
        '        End If
        '        item.therapy_status = therapy_status

        '        Dim heal_detail_no As String = item.heal_detail_no

        '        If item.ckey.HasValue Then
        '            item.full_name = item.combined_name
        '        End If

        '        If String.IsNullOrEmpty(item.use_unit) Then
        '            Dim detail = detailList.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
        '            If detail IsNot Nothing Then
        '                If Not String.IsNullOrEmpty(detail.use_unit) Then
        '                    item.use_unit = detail.use_unit
        '                    item.use_qty = detail.use_qty
        '                    If Not item.use_qty.HasValue Then
        '                        item.use_qty = 1
        '                    End If
        '                Else
        '                    item.use_unit = detail.unit
        '                    item.use_qty = 1
        '                End If
        '                item.total_use_qty = item.qty * item.use_qty
        '            End If
        '        End If

        '        Dim sale_types As String() = {"F", "P", "R"}
        '        If item.therapy_status = "已完成" AndAlso item.record_reviewed Then
        '            item.record_status = LanguageTo("已審核")
        '        Else
        '            If (item.shared_payment.HasValue AndAlso item.shared_payment.Value > 0) _
        '                OrElse (item.sale_price = 0 AndAlso sale_types.Contains(item.sale_type)) Then
        '                If item.record_count = 0 Then
        '                    item.record_status = LanguageTo("待記錄")
        '                Else
        '                    If item.record_reviewed = False Then
        '                        item.record_status = LanguageTo("待審核")
        '                    Else
        '                        item.record_status = LanguageTo("待記錄")
        '                        'item.record_status = LanguageTo("進行中")
        '                    End If
        '                End If
        '            Else
        '                item.record_status = "Null"
        '            End If
        '        End If
        '    Next
        'End Using
        Return retVal
    End Function

    Shared Function Get療程記錄項目(ByVal order_num As String) As List(Of ord010_item)
        Dim retVal As New List(Of ord010_item)
        Dim lst As New List(Of ord010_item)
        lst = GetOrd010_ItemsByOrderNum(order_num, True)

        Dim event_pkeys = lst.Where(Function(p) p.parent_pkey.HasValue).Select(Function(p) p.parent_pkey).Distinct()
        Dim mainList = lst.Where(Function(p) Not p.parent_pkey.HasValue AndAlso Not event_pkeys.Contains(p.pkey)).ToList()

        Dim recordOrderItems = SQLtoLinqCollection(Of record_order_item)(String.Format("SElect * FROM record_order_item WHERE order_num = '{0}' ", order_num))
        For Each item In lst
            Dim pkey = item.pkey
            Dim recOrdItem = recordOrderItems.FirstOrDefault(Function(p) p.item_id = pkey)
            If recOrdItem IsNot Nothing Then
                item.record_item_id = recOrdItem.record_item_id
            End If
        Next

        For i As Integer = 0 To mainList.Count - 1
            mainList(i).line_item = i + 10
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

    Shared Function Get療程記錄項目ByOrdItemKey(ordItemKey As Guid) As ord010_item
        Dim retVal As New ord010_item

        Dim item = OrderFactory.GetOrderItemByItemPkey(ordItemKey)
        If item IsNot Nothing Then
            Dim order_num = item.orderH_num
            Dim lst As New List(Of ord010_item)
            lst = GetOrd010_ItemsByOrderNum(order_num)
            retVal = lst.FirstOrDefault(Function(p) p.pkey = ordItemKey)
        End If

        Return retVal
    End Function

    Shared Function GetOrderItemsByOrderPkeyBrief(ByVal pkey_ord As Guid) As List(Of ord010_item)
        Dim retVal As List(Of ord010_item)
        Dim sb As New StringBuilder
        sb.Append(String.Format("sp_GetOrderItemsByOrderPkey '{0}' ", pkey_ord.ToString()))
        retVal = SQLtoLinqCollection(Of ord010_item)(sb.ToString())

        'Using db As New BeautyDCDataContext(ConnStr)
        '    'retVal = db.ord010_items.Where(Function(p) p.ord_pkey = pkey_ord).OrderBy(Function(p) p.heal_detail_no).ToList
        '    Dim sb As New StringBuilder
        '    sb.Append(" SELECT itm.pkey, itm.ord_pkey, itm.heal_detail_no, itm.method_code ")
        '    sb.Append(" , itm.qty ")
        '    sb.Append(" , itm.sale_count ")
        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume, 0) > 0 THEN dtl.volume * itm.qty ELSE itm.sale_count End As therapy_count ")
        '    sb.Append(" , itm.sale_price, itm.discount, itm.create_id, itm.create_date,itm.additional_items ")
        '    sb.Append(" , itm.is_closed, itm.closed_emp_id, itm.closed_date, itm.comm_tsf_count, itm.sale_type,st.type_name as sale_type_name, itm.ckey, itm.parent_ckey ")
        '    sb.Append(" , itm.original_sale_price, itm.original_discount , itm.combined_name , itm.therapy_status  ")
        '    sb.Append(" , ord.order_num  ")
        '    sb.Append(" , sm.method_description AS sale_method ")
        '    sb.Append(" , itm.full_name + ' (' + itm.heal_detail_no + ')' AS detail_full_name ")
        '    sb.Append(" , itm.full_name ")
        '    'sb.Append(" , mst.log_type  ")
        '    sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN 0 ELSE hitm.comm_tsf_first END AS comm_tsf_first ")
        '    sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN 0 ELSE hitm.comm_tsf_next END AS comm_tsf_next ")
        '    sb.Append(" , CASE WHEN itm.ckey IS NOT NULL THEN NULL ELSE dtl.detail_name END AS detail_name ")
        '    sb.Append(" , itm.defined_price, base_price, shared_payment ")
        '    sb.Append(" , itm.log_type ")
        '    sb.Append(" , itm.item_name ")
        '    sb.Append(" , hitm.heal_no ")
        '    sb.Append(" , hitm.heal_item_no  ")
        '    sb.Append(" , hitm.comm_cost  ")
        '    sb.Append(" , itm.master_name ")
        '    sb.Append(" , (SELECT COUNT(*) FROM therapy_laser_items WHERE laser_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) AS laser_count ")
        '    sb.Append(" , (SELECT COUNT(*) FROM therapy_niddle_items WHERE niddle_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) AS niddle_count ")
        '    'sb.Append(" , (SELECT COUNT(*) FROM therapy_micro_items WHERE micro_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) AS micro_count ")

        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume,0) >0 THEN ")
        '    sb.Append(" (SELECT SUM(ISNULL(total_vol, 0)) FROM therapy_micro_items WHERE micro_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) ")
        '    sb.Append(" ELSE (SELECT COUNT(*) FROM therapy_micro_items WHERE micro_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) END AS micro_count ")

        '    sb.Append(" , CASE WHEN ISNULL(itm.is_closed,0) = 1 THEN 1 ELSE 0 END operate_count ")
        '    sb.Append(" , CASE WHEN ISNULL(itm.is_closed,0) = 1 THEN 1 ELSE 0 END disfat_count ")
        '    sb.Append(" ,(SELECT MAX(StartDateTime) FROM appointments WHERE orditem_pkey = itm.pkey) AS app_datetime ")
        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume,0) > 0 THEN dtl.volume * itm.qty ELSE itm.sale_count END As therapy_volume ")

        '    sb.Append(" , CASE WHEN itm.log_type = 'L' THEN (SELECT top 1 COALESCE(doctor,operator) FROM therapy_laser_items WHERE laser_pkey = itm.pkey AND ISNULL(is_complete,0)=1 ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'N' THEN (SELECT top 1 COALESCE(doctor,operator) FROM therapy_niddle_items WHERE niddle_pkey = itm.pkey AND ISNULL(is_complete,0)=1 ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'M' THEN (SELECT top 1 COALESCE(doctor,operator) FROM therapy_micro_items WHERE micro_pkey = itm.pkey AND ISNULL(is_complete,0)=1 ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'O' THEN (SELECT TOP 1 emp_name FROM therapy_disfat_doctors WHERE pkey_disfat = itm.pkey)  ")
        '    sb.Append(" ELSE '' END as operator_name ")

        '    sb.Append(" , CASE WHEN itm.log_type = 'L' THEN (SELECT top 1 create_date FROM therapy_laser_items WHERE laser_pkey = itm.pkey ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'N' THEN (SELECT top 1 create_date FROM therapy_niddle_items WHERE niddle_pkey = itm.pkey ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'M' THEN (SELECT top 1 create_date FROM therapy_micro_items WHERE micro_pkey = itm.pkey ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'O' THEN (SELECT  operate_date FROM therapy_disfat WHERE pkey = itm.pkey)  ")
        '    sb.Append(" ELSE null END as operate_date ")

        '    sb.Append(" FROM ord010_items itm ")
        '    sb.Append(" LEFT JOIN ord010 ord ON ord.pkey = itm.ord_pkey  ")
        '    sb.Append(" LEFT JOIN sys_sale_method sm ON sm.method_code = itm.method_code ")
        '    sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
        '    sb.Append(" LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
        '    sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = hitm.heal_no  ")
        '    sb.Append(" LEFT JOIN sys_sale_type st ON st.sale_type = itm.sale_type")
        '    sb.Append(String.Format(" WHERE ord.pkey = '{0}' AND itm.ckey IS NULL ", pkey_ord.ToString()))
        '    sb.Append(" UNION ")
        '    sb.Append(" SELECT itm.pkey, itm.ord_pkey, itm.heal_detail_no, itm.method_code ")
        '    sb.Append(" , itm.qty ")
        '    sb.Append(" , itm.sale_count ")
        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume, 0) >0 THEN dtl.volume * itm.qty ELSE itm.sale_count End As therapy_count ")
        '    sb.Append(" , itm.sale_price, itm.discount, itm.create_id, itm.create_date,itm.additional_items ")
        '    sb.Append(" , itm.is_closed, itm.closed_emp_id, itm.closed_date, itm.comm_tsf_count, itm.sale_type, st.type_name as sale_type_name, itm.ckey, itm.parent_ckey ")
        '    sb.Append(" , itm.original_sale_price, itm.original_discount , itm.combined_name , itm.therapy_status  ")
        '    sb.Append(" , ord.order_num  ")
        '    sb.Append(" , sm.method_description AS sale_method ")
        '    sb.Append(" , itm.combined_name AS detail_full_name ")
        '    sb.Append(" , itm.full_name ")
        '    sb.Append(" , 0 AS comm_tsf_first ")
        '    sb.Append(" , 0 AS comm_tsf_next ")
        '    sb.Append(" , NULL AS detail_name ")
        '    sb.Append(" , itm.defined_price, base_price, shared_payment ")
        '    sb.Append(" , itm.log_type ")
        '    sb.Append(" , itm.item_name ")
        '    sb.Append(" , itm.heal_detail_no ")
        '    sb.Append(" , '' AS heal_item_no  ")
        '    sb.Append(" , 0 comm_cost  ")
        '    sb.Append(" , itm.master_name ")
        '    sb.Append(" , (SELECT COUNT(*) FROM therapy_laser_items WHERE laser_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) AS laser_count ")
        '    sb.Append(" , (SELECT COUNT(*) FROM therapy_niddle_items WHERE niddle_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) AS niddle_count ")
        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume,0) >0 THEN ")
        '    sb.Append(" (SELECT SUM(ISNULL(total_vol, 0)) FROM therapy_micro_items WHERE micro_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) ")
        '    sb.Append(" ELSE (SELECT COUNT(*) FROM therapy_micro_items WHERE micro_pkey = itm.pkey AND ISNULL(is_complete,0) = 1) END AS micro_count ")
        '    sb.Append(" , CASE WHEN ISNULL(itm.is_closed,0) = 1 THEN 1 ELSE 0 END operate_count ")
        '    sb.Append(" , CASE WHEN ISNULL(itm.is_closed,0) = 1 THEN 1 ELSE 0 END disfat_count ")
        '    sb.Append(" ,(SELECT MAX(StartDateTime) FROM appointments WHERE orditem_pkey = itm.pkey) AS app_datetime ")
        '    sb.Append(" , CASE WHEN ISNULL(dtl.volume,0) > 0 THEN dtl.volume * itm.qty ELSE itm.sale_count END As therapy_volume ")

        '    sb.Append(" , CASE WHEN itm.log_type = 'L' THEN (SELECT top 1 COALESCE(doctor,operator) FROM therapy_laser_items WHERE laser_pkey = itm.pkey AND ISNULL(is_complete,0)=1 ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'N' THEN (SELECT top 1 COALESCE(doctor,operator) FROM therapy_niddle_items WHERE niddle_pkey = itm.pkey AND ISNULL(is_complete,0)=1 ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'M' THEN (SELECT top 1 COALESCE(doctor,operator) FROM therapy_micro_items WHERE micro_pkey = itm.pkey AND ISNULL(is_complete,0)=1 ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'O' THEN (SELECT TOP 1 emp_name FROM therapy_disfat_doctors WHERE pkey_disfat = itm.pkey)  ")
        '    sb.Append(" ELSE '' END as operator_name ")

        '    sb.Append(" , CASE WHEN itm.log_type = 'L' THEN (SELECT top 1 create_date FROM therapy_laser_items WHERE laser_pkey = itm.pkey ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'N' THEN (SELECT top 1 create_date FROM therapy_niddle_items WHERE niddle_pkey = itm.pkey ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'M' THEN (SELECT top 1 create_date FROM therapy_micro_items WHERE micro_pkey = itm.pkey ORDER BY create_date DESC)  ")
        '    sb.Append(" WHEN itm.log_type = 'O' THEN (SELECT  operate_date FROM therapy_disfat WHERE pkey = itm.pkey)  ")
        '    sb.Append(" ELSE null END as operate_date ")

        '    sb.Append(" FROM ord010_items itm ")
        '    sb.Append(" LEFT JOIN ord010 ord ON ord.pkey = itm.ord_pkey  ")
        '    sb.Append(" LEFT JOIN sys_sale_method sm ON sm.method_code = itm.method_code ")
        '    sb.Append(" LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no  ")
        '    'sb.Append(" LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no  ")
        '    sb.Append(" LEFT JOIN heal_master mst ON mst.heal_no = itm.heal_detail_no  ")
        '    sb.Append(" LEFT JOIN sys_sale_type st ON st.sale_type = itm.sale_type")
        '    sb.Append(String.Format(" WHERE ord.pkey = '{0}' AND itm.ckey IS NOT NULL ", pkey_ord.ToString()))

        '    retVal = SQLtoLinqCollection(Of ord010_item)(sb.ToString())
        '    'Dim masterno As String, itemno As String
        '    'Dim heal_detail_no As String
        '    Dim pkey As Guid
        '    Dim cust_id As String = ""
        '    Dim order_num As String = ""

        '    Dim ordObj = db.ord010s.Where(Function(p) p.pkey = pkey_ord).FirstOrDefault
        '    Dim intTotalPayment As Integer = 0
        '    Dim intOrd010Amount As Integer = 0
        '    Dim intOrd020Amount As Integer = 0
        '    Dim heal_item_no As String = ""
        '    If ordObj IsNot Nothing Then
        '        order_num = ordObj.order_num

        '        intTotalPayment = db.ord010_payments.Where(Function(p) p.order_num = order_num).Select(Function(p) p.amount).ToList().Sum()
        '        intOrd010Amount = db.ord010_items.Where(Function(p) p.ord_pkey = pkey_ord).Select(Function(p) p.sale_price).ToList().Sum()
        '        intOrd020Amount = db.ord020_items.Where(Function(p) p.orderP_num = order_num).Select(Function(p) p.qty * p.unit_price).ToList().Sum()
        '    End If

        '    'Dim therapy_status As String = ""
        '    'Dim therapy_status_descr As String = ""
        '    'Dim qrySaleConfigs = db.comm_sale_configs.ToList()
        '    'Dim cust_imgs = db.customer_images.Where(Function(p) p.cust_id = cust_id AndAlso p.order_num = order_num).ToList()
        '    Dim empList = db.empp010s.ToList
        '    For Each item In retVal
        '        Dim emp_id As String = item.operator_name
        '        Dim emp = empList.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
        '        If emp IsNot Nothing Then
        '            item.operator_name = emp.emp_name
        '        End If
        '        pkey = item.pkey
        '        Select Case item.log_type
        '            Case "L"
        '                item.therapy_balance = item.therapy_count - item.laser_count
        '            Case "N"
        '                item.therapy_balance = item.therapy_count - item.niddle_count
        '            Case "M"
        '                item.therapy_balance = item.therapy_count - item.micro_count
        '            Case "D", "O"
        '                item.therapy_balance = item.therapy_count - item.disfat_count
        '        End Select
        '        If item.ckey.HasValue Then
        '            item.full_name = item.combined_name
        '        End If
        '    Next
        'End Using
        Return retVal
    End Function

    Shared Function GetTherapyStatusDescription(ByVal therapy_status As String) As String
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.sys_therapy_status.Where(Function(p) p.therapy_status = therapy_status).FirstOrDefault
            If qry IsNot Nothing Then
                Return qry.description
            Else
                Return ""
            End If
        End Using
    End Function

    Shared Sub GetTherapyStatus(ByRef item As ord010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ord_pkey As Guid, log_type As String
            ord_pkey = item.pkey
            log_type = item.log_type
            Dim sale_count As Integer = item.sale_count
            Dim retVal As String = ""
            Dim therapy_status As String = item.therapy_status & ""
            If String.IsNullOrEmpty(therapy_status) Then
                Dim lst = db.appointmentBs.Where(Function(p) p.orditem_pkey = ord_pkey).ToList()
                If item.is_closed Then
                    item.therapy_status = "TC"
                ElseIf lst.Count = 0 Then
                    item.therapy_status = "TU"

                ElseIf lst.Count > 0 AndAlso lst.Where(Function(p) p.SignIn.HasValue AndAlso p.SignIn = True).ToList().Count = 0 Then
                    item.therapy_status = "TA"
                Else

                    Dim cnt As Integer = 0
                    Select Case log_type
                        Case "L"
                            cnt = item.laser_count
                        Case "D", "O"
                            item.therapy_status = "TP"
                        Case "M"
                            cnt = item.micro_count ' db.therapy_micro_items.Where(Function(p) p.micro_pkey = ord_pkey).ToList().Count
                        Case "N"
                            cnt = item.niddle_count ' db.therapy_niddle_items.Where(Function(p) p.niddle_pkey = ord_pkey).ToList().Count
                    End Select

                    If cnt > 0 Then
                        item.therapy_status = "TP"
                    Else
                        item.therapy_status = "AC"
                    End If
                End If
            End If

            therapy_status = item.therapy_status & ""
            item.therapy_status_descr = OrderFactory.GetTherapyStatusDescription(therapy_status)
        End Using

    End Sub

    Shared Function GetBriefProdOrderItems(ByVal orderP_num As String) As List(Of ord020_item)
        Dim retVal As List(Of ord020_item)
        Dim sb As New StringBuilder
        sb.Append(" SELECT itm.*, st.type_name As sale_type_name ")
        sb.Append(" FROM ord020_items itm ")
        sb.Append(" LEFT JOIN sys_sale_type st ON st.sale_type = itm.sale_type ")
        sb.Append(String.Format(" WHERE itm.orderp_num = '{0}' ", orderP_num))

        retVal = SQLtoLinqCollection(Of ord020_item)(sb.ToString())
        Return retVal
    End Function

    Shared Function GetProdOrderItems_Simple(ByVal orderP_num As String) As List(Of ord020_item)
        Dim retVal As List(Of ord020_item)
        Dim sb As New StringBuilder
        sb.Append("  SELECT p.*, ISNULL(s.type_name,'') as sale_type_name FROM ord020_items p ")
        sb.Append(" LEFT JOIN sys_sale_type s ON s.sale_type = p.sale_type ")
        sb.Append(String.Format(" WHERE p.orderP_num = '{0}' ", orderP_num))
        retVal = SQLtoLinqCollection(Of ord020_item)(sb.ToString())
        For Each item In retVal
            If Not item.shared_payment.HasValue Then
                item.shared_payment = 0
            End If
        Next
        Return retVal
    End Function

    Shared Function GetDeletedProdOrderItems_Simple(ByVal orderP_num As String) As List(Of sha_ord020_item)
        Dim retVal As List(Of sha_ord020_item)
        Dim sb As New StringBuilder
        sb.Append("  SELECT p.*, ISNULL(s.type_name,'') as sale_type_name FROM sha_ord020_items p ")
        sb.Append(" LEFT JOIN sys_sale_type s ON s.sale_type = p.sale_type ")
        sb.Append(String.Format(" WHERE action = 'DELETE' AND p.orderP_num = '{0}' ", orderP_num))
        retVal = SQLtoLinqCollection(Of sha_ord020_item)(sb.ToString())
        For Each item In retVal
            If Not item.shared_payment.HasValue Then
                item.shared_payment = 0
            End If
        Next
        Return retVal
    End Function

    Shared Function GetProdOrderItems(ByVal orderP_num As String) As List(Of ord020_item)
        Dim retVal As List(Of ord020_item)
        Dim sb As New StringBuilder
        sb.Append(String.Format(" sp_GetProdOrderItems '{0}' ", orderP_num))
        retVal = SQLtoLinqCollection(Of ord020_item)(sb.ToString())

        'Using db As New BeautyDCDataContext(ConnStr)
        '    Dim SalePrice As Integer = 0
        '    Dim qryOrd = GetOrderByOrderNum(orderP_num)
        '    Dim payment As Integer = 0
        '    Dim perc As Decimal
        '    If qryOrd IsNot Nothing Then
        '        SalePrice = qryOrd.payable_amount
        '        payment = qryOrd.payment
        '        If SalePrice > 0 Then
        '            perc = Math.Round(payment / SalePrice, 2)
        '        Else
        '            perc = 0
        '        End If
        '    End If

        '    Dim qryInvClosedDate = db.inv_closed_dates.OrderByDescending(Function(p) p.closed_date).FirstOrDefault
        '    Dim pkey_closed_date As Guid = Guid.Empty
        '    Dim closed_date As Nullable(Of Date)
        '    If qryInvClosedDate IsNot Nothing Then
        '        pkey_closed_date = qryInvClosedDate.pkey_closed_date
        '        closed_date = qryInvClosedDate.closed_date
        '    End If

        '    Dim sb As New StringBuilder
        '    sb.Append(" SELECT itm.pkey,itm.orderP_num,itm.prod_no,itm.prod_name,itm.prod_spec,itm.prod_unit ")
        '    sb.Append(" ,ISNULL(itm.qty, 0) AS qty,ISNULL(itm.unit_price, 0) AS unit_price ")
        '    sb.Append(" ,itm.is_claimed,itm.pkey_claimed,itm.price_type,itm.sale_type ")
        '    sb.Append(" , itm.sale_price ")
        '    sb.Append(" , itm.defined_price, itm.base_price, ISNULL((SELECT SUM(sharing_payment) FROM ord_SharedPayment_Logs WHERE item_key=itm.pkey),0) as shared_payment ")
        '    sb.Append(" , prod.img_id   ")
        '    sb.Append(" , ISNULL(s.type_name,'') as sale_type_name ")
        '    sb.Append(String.Format(" , ISNULL((SELECT SUM(qty) FROM inv010 WHERE status = 'R' AND order_num = '{0}' ", orderP_num))
        '    sb.Append(" AND (1 = CASE WHEN pkey_orditem IS NOT NULL AND pkey_orditem = itm.pkey THEN 1 ")
        '    sb.Append(" WHEN pkey_orditem IS NULL AND prod_no = itm.prod_no THEN 1 ELSE 0 END) ")
        '    sb.Append(" ),0) as qty_claimed ")
        '    sb.Append(" , itm.full_name ")
        '    sb.Append(" ,itm.parent_pkey ")
        '    sb.Append(" , itm.event_price, itm.event_sale_price ")
        '    sb.Append(" FROM ord020_items itm ")
        '    sb.Append(" LEFT JOIN prod010 prod ON prod.prod_no = itm.prod_no  ")
        '    sb.Append(" LEFT JOIN sys_sale_type s ON s.sale_type = itm.sale_type ")
        '    sb.Append(String.Format(" WHERE itm.orderP_num = '{0}' ", orderP_num))

        '    retVal = SQLtoLinqCollection(Of ord020_item)(sb.ToString())
        '    If retVal.Count > 0 Then
        '        Dim svrdate = Factory.ServerDateTime
        '        Dim hasAudit As Boolean? = False
        '        Dim closedInst = InvFactory.GetClosedDate(svrdate.Year, svrdate.Month)
        '        If closedInst IsNot Nothing Then
        '            hasAudit = closedInst.audit_date.HasValue
        '        End If
        '        Dim qryInv = InvFactory.GetInvList_v1(svrdate.Year, svrdate.Month)
        '        Dim shared_payment As Integer = 0
        '        Dim total_shared_payment = retVal.Where(Function(p) p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum()
        '        Dim total_unshared_sale_price = retVal.Where(Function(p) Not p.shared_payment.HasValue).Select(Function(p) p.sale_price).ToList().Sum
        '        For Each item In retVal
        '            Dim sale_type = item.sale_type
        '            If item.parent_pkey.HasValue Then
        '                If Not item.event_sale_price.HasValue Then
        '                    item.event_sale_price = 0
        '                End If
        '                item.sale_price = item.event_sale_price
        '            End If
        '            Dim prod_no As String = item.prod_no
        '            Dim InvObj = qryInv.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
        '            If Not item.shared_payment.HasValue Then
        '                item.shared_payment = 0
        '            End If
        '            shared_payment = item.shared_payment
        '            Dim sale_types As String() = {"F", "P", "R"}
        '            If item.sale_price > 0 Then
        '                perc = Math.Round(Convert.ToDecimal(shared_payment / item.sale_price), 2)
        '            Else
        '                If sale_types.Contains(sale_type) Then
        '                    perc = 1
        '                Else
        '                    perc = 0
        '                End If
        '            End If

        '            If InvObj IsNot Nothing Then
        '                If Not InvObj.qty_add.HasValue Then
        '                    InvObj.qty_add = 0
        '                End If
        '                item.qty_add = InvObj.qty_add
        '                If Not InvObj.qty_remove.HasValue Then
        '                    InvObj.qty_remove = 0
        '                End If
        '                item.qty_remove = InvObj.qty_remove
        '                If hasAudit Then
        '                    item.qty_stock = InvObj.real_stock
        '                Else
        '                    item.qty_stock = InvObj.qty_instock
        '                End If
        '            End If
        '            item.qty_acceptable = Math.Floor(Convert.ToDecimal(perc * item.qty))
        '            '如非正常銷貨, 允許不收款分配領貨
        '            If item.sale_type <> "S" Then
        '                item.qty_acceptable = item.qty
        '            End If
        '            item.qty_balance = item.qty_acceptable - item.qty_claimed
        '        Next
        '    End If
        'End Using
        Return retVal
    End Function

    Shared Function GetProdOrder(ByVal orderP_num As String) As ord020
        Dim retVal As ord020
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord020s.Where(Function(p) p.orderP_num = orderP_num).FirstOrDefault
            If retVal IsNot Nothing Then
                Dim update_id As String = retVal.update_id & ""
                If Not String.IsNullOrEmpty(update_id) Then
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = update_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        retVal.update_name = qry.emp_name
                    End If
                End If
            End If
        End Using
        Return retVal
    End Function

    Shared Function GetOrderPaymentsByOrderNum(ByVal orderno As String, Optional db As BeautyDCDataContext = Nothing) As List(Of ord010_payment)
        Dim retVal As List(Of ord010_payment)

        Dim sb As New StringBuilder
        sb.Append(" SELECT p.*, e.emp_name as create_name ")
        sb.Append(" , pt.description as payment_descr ")
        sb.Append(" , b.bank_name as bank_name ")
        sb.Append(" , CASE WHEN EXISTS(SELECT * FROM ord_SharedPayment WHERE pkey = p.pkey_SharedPayment) THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END As IsSharedPayment ")
        sb.Append(" FROM ord010_payment p ")
        sb.Append(" LEFT JOIN empp010 e ON e.emp_id = p.create_id ")
        sb.Append(" LEFT JOIN sys_payment_type pt ON pt.payment_type = p.payment_type ")
        sb.Append(" LEFT JOIN sys_banks b ON b.route_num = p.route_num  ")
        sb.Append(String.Format(" WHERE p.order_num = '{0}' ", orderno))

        If db Is Nothing Then
            db = New BeautyDCDataContext(ConnStr)
            retVal = SQLtoLinqCollection(Of ord010_payment)(sb.ToString())
        Else
            retVal = SQLtoLinqCollection(Of ord010_payment)(sb.ToString(), db.Connection, db.Transaction)
        End If

        For Each item In retVal
            If item.IsSharedPayment = False AndAlso item.pkey_SharedPayment.HasValue Then
                item.pkey_SharedPayment = Nothing
            End If

        Next

        Return retVal.OrderBy(Function(p) p.create_date).ToList
    End Function

    Shared Function GetDeletedOrderPaymentsByOrderNum(ByVal orderno As String, Optional db As BeautyDCDataContext = Nothing) As List(Of sha_ord010_payment)
        Dim retVal As List(Of sha_ord010_payment)

        Dim sb As New StringBuilder
        sb.Append(" SELECT p.*, e.emp_name as create_name ")
        sb.Append(" , pt.description as payment_descr ")
        sb.Append(" , b.bank_name as bank_name ")
        sb.Append(" , CASE WHEN EXISTS(SELECT * FROM ord_SharedPayment WHERE pkey = p.pkey_SharedPayment) THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END As IsSharedPayment ")
        sb.Append(" FROM sha_ord010_payment p ")
        sb.Append(" LEFT JOIN empp010 e ON e.emp_id = p.create_id ")
        sb.Append(" LEFT JOIN sys_payment_type pt ON pt.payment_type = p.payment_type ")
        sb.Append(" LEFT JOIN sys_banks b ON b.route_num = p.route_num  ")
        sb.Append(String.Format(" WHERE action = 'DELETE' AND p.order_num = '{0}' ", orderno))

        If db Is Nothing Then
            db = New BeautyDCDataContext(ConnStr)
            retVal = SQLtoLinqCollection(Of sha_ord010_payment)(sb.ToString())
        Else
            retVal = SQLtoLinqCollection(Of sha_ord010_payment)(sb.ToString(), db.Connection, db.Transaction)
        End If

        For Each item In retVal
            If item.IsSharedPayment = False AndAlso item.pkey_SharedPayment.HasValue Then
                item.pkey_SharedPayment = Nothing
            End If

        Next

        Return retVal.OrderBy(Function(p) p.create_date).ToList
    End Function

    Shared Function GetOrderPaymentsByAccountingDate(ByVal dte As Date, is_transferred As Boolean) As List(Of ord010_payment)
        Dim retVal As List(Of ord010_payment)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010_payments.Where(Function(p) p.accounting_date = dte).ToList
            'Dim masterno As String, itemno As String
            Dim payment_type As String
            Dim route_num As String
            Dim payment_types = db.sys_payment_types.ToList
            For Each item In retVal
                If item.ord010 IsNot Nothing Then
                    Dim ord = GetOrderByOrderNum(item.order_num)
                    If ord IsNot Nothing Then
                        item.cust_name = ord.cust_name
                        If Not ord.is_transferred.HasValue Then
                            ord.is_transferred = False
                        End If
                        item.is_transferred = ord.is_transferred
                    End If
                End If
                If item.empp010 IsNot Nothing Then
                    item.create_name = item.empp010.emp_name
                End If
                payment_type = item.payment_type & ""
                If Not String.IsNullOrEmpty(payment_type) Then
                    Dim obj = payment_types.Where(Function(p) p.payment_type = payment_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.payment_descr = obj.description
                    End If
                End If
                Dim refund_type = item.refund_type
                If Not String.IsNullOrEmpty(refund_type) Then
                    Dim obj = payment_types.Where(Function(p) p.payment_type = refund_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.refund_type_name = obj.description
                    End If
                End If
                route_num = item.route_num & ""
                If Not String.IsNullOrEmpty(route_num) Then
                    Dim qrybank = db.sys_banks.Where(Function(p) p.route_num = route_num).FirstOrDefault
                    If qrybank IsNot Nothing Then
                        item.bank_name = Trim(qrybank.bank_name & "")
                    End If
                End If
            Next
        End Using
        Return retVal.Where(Function(p) p.is_transferred = is_transferred).OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Function GetOrderPaymentsByCreateDate(ByVal dte As Date, is_transferred As Boolean) As List(Of ord010_payment)
        Dim retVal As List(Of ord010_payment)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010_payments.Where(Function(p) p.create_date = dte).ToList
            'Dim masterno As String, itemno As String
            Dim payment_type As String
            Dim route_num As String
            Dim payment_types = db.sys_payment_types.ToList
            Dim empList = db.empp010s.ToList()
            For Each item In retVal
                Dim order_create_name As String = ""
                Dim order_num As String = item.order_num
                Dim ord = GetOrderByOrderNum(order_num)
                If ord IsNot Nothing Then
                    item.cust_name = ord.cust_name
                    If Not ord.is_transferred.HasValue Then
                        ord.is_transferred = False
                    End If
                    item.is_transferred = ord.is_transferred
                    item.order_create_name = ord.create_name
                End If
                Dim create_id As String = item.create_id
                Dim qryCreatId = empList.Where(Function(p) p.emp_id = create_id).FirstOrDefault
                If qryCreatId IsNot Nothing Then
                    item.create_name = qryCreatId.emp_name
                End If
                payment_type = item.payment_type & ""
                If Not String.IsNullOrEmpty(payment_type) Then
                    Dim obj = payment_types.Where(Function(p) p.payment_type = payment_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.payment_descr = obj.description
                    End If
                End If
                Dim refund_type As String = item.refund_type
                If Not String.IsNullOrEmpty(refund_type) Then
                    Dim obj = payment_types.Where(Function(p) p.payment_type = refund_type).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.refund_type_name = obj.description
                    End If
                End If
                route_num = item.route_num & ""
                If Not String.IsNullOrEmpty(route_num) Then
                    Dim qrybank = db.sys_banks.Where(Function(p) p.route_num = route_num).FirstOrDefault
                    If qrybank IsNot Nothing Then
                        item.bank_name = Trim(qrybank.bank_name & "")
                    End If
                End If
            Next
        End Using
        Return retVal.Where(Function(p) p.is_transferred = is_transferred).OrderBy(Function(p) p.order_num).ToList()
    End Function

    Shared Sub GetOrderBalance(ByVal orderno As String, ByRef intPayment As Integer, ByRef intBalance As Integer)
        Using db As New BeautyDCDataContext(ConnStr)

            Dim intPayable As Integer = 0
            Dim qry = db.ord010s.Where(Function(p) p.order_num = orderno).FirstOrDefault
            If qry IsNot Nothing Then
                intPayable = qry.payable_amount
            End If
            Dim strSQL As String = "SELECT ISNULL(SUM(amount),0) amount FROM ord010_payment WHERE order_num = {0}"
            intPayment = db.ExecuteQuery(Of Integer)(strSQL, orderno).FirstOrDefault
            intBalance = intPayable - intPayment
        End Using
    End Sub

    Shared Function GetOrderBalance(ByVal orderno As String) As Integer
        Using db As New BeautyDCDataContext(ConnStr)

            Dim intPayable As Integer = 0
            Dim qry = db.ord010s.Where(Function(p) p.order_num = orderno).FirstOrDefault
            If qry IsNot Nothing Then
                intPayable = qry.payable_amount
            End If
            Dim strSQL As String = "SELECT ISNULL(SUM(amount),0) amount FROM ord010_payment WHERE order_num = {0}"
            Dim intPayment As Integer = db.ExecuteQuery(Of Integer)(strSQL, orderno).FirstOrDefault
            Dim intBalance As Integer = intPayable - intPayment
            Return intBalance
        End Using
    End Function

    Shared Function GetConsultSheet(ByVal pkey As Guid)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.ord010_consults.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If retVal IsNot Nothing Then
                If retVal.customer IsNot Nothing Then
                    retVal.cust_name = retVal.customer.cust_name
                End If
                If retVal.empp010 IsNot Nothing Then
                    retVal.create_name = retVal.empp010.emp_name
                End If
            End If
            Return retVal
        End Using
    End Function
    Shared Function UpdateConsultSeet(ByVal sheet As ord010_consult) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.ord010_consults.Where(Function(p) p.pkey = sheet.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.ord010_consults.InsertOnSubmit(sheet)
                Else
                    With obj
                        .order_num = sheet.order_num
                        .heal_detail_no = sheet.heal_detail_no
                        .create_id = sheet.create_id
                        .consult_content = sheet.consult_content
                        .create_date = sheet.create_date
                        .cust_id = sheet.cust_id
                    End With
                End If
                db.SubmitChanges()
                rs.IsSuccess = True
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function GetConsultSummary(ByVal ordno As String) As List(Of v_consult_summary)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retval = db.v_consult_summaries.Where(Function(p) p.order_num = ordno).ToList
            For Each item In retval
                If item.heal_detail IsNot Nothing Then
                    item.detail_name = item.heal_detail.detail_name
                    If item.heal_detail.heal_item IsNot Nothing Then
                        item.item_name = item.heal_detail.heal_item.item_name
                        If item.heal_detail.heal_item.heal_master IsNot Nothing Then
                            item.master_name = item.heal_detail.heal_item.heal_master.item_name
                        End If
                    End If
                End If
            Next
            Return retval
        End Using
    End Function

    Shared Function GetConsultDetails(ByVal ordno As String, ByVal detail_no As String) As List(Of ord010_consult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.ord010_consults.Where(Function(p) p.order_num = ordno AndAlso p.heal_detail_no = detail_no).ToList()
            For Each item In retVal
                If item.empp010 IsNot Nothing Then
                    item.create_name = item.empp010.emp_name
                End If
            Next
            Return retVal
        End Using
    End Function

    Shared Function DeleteConsultSheet(ByVal pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.ord010_consults.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If obj IsNot Nothing Then
                    db.ord010_consults.DeleteOnSubmit(obj)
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

    Shared Function GetUnclosedOrdersByCustID(ByVal cust_id As String) As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.ord010s.Where(Function(p) p.cust_id = cust_id AndAlso (p.is_closed Is Nothing OrElse p.is_closed = False)).ToList
            For Each item In retVal
                If item.customer IsNot Nothing Then
                    item.cust_name = item.customer.cust_name
                End If

                If item.empp010 IsNot Nothing Then
                    item.create_name = item.empp010.emp_name
                End If
                Dim intPayment As Integer
                GetOrderBalance(item.order_num, intPayment, item.balance)
                item.item_count = item.ord010_items.Count
            Next
            Return retVal
        End Using
    End Function

    Shared Function UpdateOrderStatus(ByVal order_num As String, ByVal status As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Dim ord_pkey As Guid
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                If qry IsNot Nothing Then
                    ord_pkey = qry.pkey
                    qry.is_closed = status
                    If status Then
                        qry.closed_date = svrDate
                        qry.closed_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        Dim cust_id As String = qry.cust_id
                        Dim cust = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                        If cust IsNot Nothing Then
                            If Not cust.init_treatment_date.HasValue Then
                                cust.init_treatment_date = svrDate
                            End If
                        End If

                        Dim ordItems = db.ord010_items.Where(Function(p) p.ord_pkey = ord_pkey).ToList
                        For Each item In ordItems
                            item.is_closed = True
                            item.therapy_status = "TC"
                        Next
                    End If
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = True
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateOrderForceClose(ByVal order_num As String, ByVal force_closed As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Dim ord_pkey As Guid
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                If qry IsNot Nothing Then
                    ord_pkey = qry.pkey
                    If force_closed Then
                        qry.is_force_closed = True
                        qry.force_closed_date = svrDate
                        qry.force_closed_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        qry.is_closed = True
                        qry.closed_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        qry.closed_date = svrDate

                        Dim cust_id As String = qry.cust_id
                        Dim cust = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                        If cust IsNot Nothing Then
                            If Not cust.init_treatment_date.HasValue Then
                                cust.init_treatment_date = svrDate
                            End If
                        End If

                        Dim ordItems = db.ord010_items.Where(Function(p) p.ord_pkey = ord_pkey).ToList()
                        For Each item In ordItems
                            item.is_closed = True
                            item.therapy_status = "TC"
                        Next
                    Else
                        qry.is_force_closed = False
                        qry.force_unclosed_date = svrDate
                        qry.force_unclosed_emp_id = CurrentUser.instance.LoginInfo.emp_id
                        qry.is_closed = False
                    End If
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

    Shared Function UpdateOrderUnClose(ByVal sender As ord010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim order_num As String = sender.order_num
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.is_closed = sender.is_closed
                    qry.closed_date = sender.closed_date
                    qry.closed_emp_id = sender.closed_emp_id

                    qry.is_force_closed = sender.is_force_closed
                    qry.force_closed_date = sender.force_closed_date
                    qry.force_closed_emp_id = sender.force_closed_emp_id

                    qry.force_unclosed_date = sender.force_unclosed_date
                    qry.force_unclosed_emp_id = sender.force_unclosed_emp_id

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

    Shared Function DeleteOrder020(ByVal orderP_num As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry020 = db.ord020_items.Where(Function(p) p.orderP_num = orderP_num)
                If qry020.Count > 0 Then
                    db.ord020_items.DeleteAllOnSubmit(qry020)
                    db.SubmitChanges()
                End If

                Dim qry = db.ord020s.Where(Function(p) p.orderP_num = orderP_num)
                If qry.Count > 0 Then
                    db.ord020s.DeleteAllOnSubmit(qry)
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

    Shared Function GetRS_ProdList(ByVal order_no As String, ByVal order_status As String, ByVal balance_status As String, ByVal cust_name As String) As List(Of rssp_GetProdListResult)
        Dim retVal As New List(Of rssp_GetProdListResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.rssp_GetProdList(order_no, order_status, balance_status, cust_name).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetReceivableByCriteria(ByVal order_no As String, ByVal cust_name As String, ByVal confirmStatus As String, ByVal paidType As String, DateFrom As Nullable(Of Date), DateEnd As Nullable(Of Date) _
                                            , is_transferred As Boolean?) As List(Of sp_get_receivableResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim dtpDateFrom As Object = Nothing
            Dim dtpDateEnd As Object = Nothing
            If DateFrom.HasValue Then
                dtpDateFrom = DateFrom.Value
            End If
            If DateEnd.HasValue Then
                dtpDateEnd = DateEnd.Value
            End If
            Dim lst = db.sp_get_receivable(order_no, cust_name, confirmStatus, paidType, dtpDateFrom,
                                               dtpDateEnd, IIf(is_transferred.HasValue, is_transferred, Nothing)).ToList
            Return lst
        End Using
    End Function

    Shared Function UpdatePaymentConfirm(ByVal pkey As Guid, ByVal isConfirm As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim strSQL As String = "UPDATE dbo.ord010_payment SET is_approved = {0} WHERE pkey = {1}"
                db.ExecuteCommand(strSQL, isConfirm, pkey)

                'Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                'If qry IsNot Nothing Then
                '    qry.is_approved = isConfirm
                '    db.SubmitChanges()
                'End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdatePaymentConfirm(ByVal sender As sp_get_receivableResult) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid = sender.pkey
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010_payments.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault()
                If qry IsNot Nothing Then
                    With sender
                        qry.is_approved = .is_approved
                        qry.approved_date = .approved_date
                        qry.approved_emp_id = .approved_emp_id
                        qry.unapproved_date = .unapproved_date
                        qry.unapproved_emp_id = .unapproved_emp_id
                        qry.accounting_date = .accounting_date
                    End With
                    db.SubmitChanges()
                End If
                'Dim strSQL As String = "UPDATE dbo.ord010_payment SET is_approved = {0} WHERE pkey = {1}"

                ''db.ExecuteCommand(strSQL, isConfirm, pkey)
                'Dim fn As New cogcc.functions(db.Connection.ConnectionString)
                'Dim sb As New StringBuilder
                'With sender
                '    sb.Append(" UPDATE ord010_payment ")
                '    sb.Append(" SET is_approved = " & IIf(.is_approved <> Nothing AndAlso .is_approved, "1 ", "0 "))
                '    If .approved_date.HasValue Then
                '        sb.Append(" , approved_date = '" & .approved_date.Value.ToString("yyyy/MM/dd") & "' ")
                '    End If
                '    If .approved_emp_id IsNot Nothing Then
                '        sb.Append(" , approved_emp_id = '" & .approved_emp_id & "' ")
                '    End If
                '    If .unapproved_date.HasValue Then
                '        sb.Append(" , unapproved_date = '" & .unapproved_date.Value.ToString("yyyy/MM/dd") & "' ")
                '    End If
                '    If .unapproved_emp_id IsNot Nothing Then
                '        sb.Append(" , unapproved_emp_id = '" & .unapproved_emp_id & "' ")
                '    End If
                '    If .accounting_date.HasValue Then
                '        sb.Append(" , accounting_date = '" & .accounting_date.Value.ToString("yyyy/MM/dd") & "' ")
                '    Else
                '        sb.Append(" , accounting_date = null ")
                '    End If
                '    sb.Append(" WHERE pkey = {0} ")
                '    db.ExecuteCommand(sb.ToString(), .pkey)
                'End With

            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function GetAuditOrders(ByVal order_num As String, ByVal confirmStatus As String, ByVal cust_name As String, date_type As String, dateFrom As Date, dateEnd As Date) As List(Of ord010)
        Dim retVal As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            If order_num Is Nothing Then
                order_num = ""
            End If
            If confirmStatus Is Nothing Then
                confirmStatus = ""
            End If

            Dim sb As New StringBuilder
            sb.Append(" DECLARE @order_num varchar(20), @confirmStatus varchar(10), @cust_name varchar(30)  ")
            sb.Append(String.Format(" SET @order_num = '{0}' ", order_num))
            sb.Append(String.Format(" SET @confirmStatus = '{0}' ", confirmStatus))
            sb.Append(String.Format(" SET @cust_name = '{0}' ", cust_name))
            sb.Append(" SELECT ord.* ")
            sb.Append(" , cust.cust_name, emp.emp_name AS create_name, emp1.emp_name AS auditor ")
            sb.Append(" ,(SELECT MAX(create_date) latest_payment_date FROM ord010_payment WHERE order_num = ord.order_num) AS latest_payment_date ")

            sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num), 0) As payment ")
            sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type = 'CREDIT'  ), 0) As credit_amount ")
            sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type <> 'CREDIT'  ), 0) As cash_amount ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = ord.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            sb.Append(" LEFT JOIN empp010 emp1 ON emp.emp_id = ord.auditor ")


            sb.Append(" WHERE 1=1")
            If Not String.IsNullOrEmpty(order_num) Then
                sb.Append(" AND ord.order_num like '%' + @order_num + '%' ")
            Else
                If Not String.IsNullOrEmpty(cust_name) Then
                    sb.Append(" AND CONVERT(varchar,cust.cust_name) like '%' + @cust_name + '%' ")
                End If
                If Not String.IsNullOrEmpty(confirmStatus) Then
                    Select Case confirmStatus
                        Case "C"
                            sb.Append(" AND ISNULL(ord.is_approved,0) = 1 ")
                        Case "U"
                            sb.Append(" AND ISNULL(ord.is_approved,0) = 0 ")
                    End Select
                End If

                Select Case date_type
                    Case "P"
                        sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord010_payment WHERE order_num = ord.order_num AND CONVERT(date,create_date) BETWEEN '{0}' AND '{1}') ", dateFrom.ToString("yyyy/MM/dd"), dateEnd.ToString("yyyy/MM/dd")))
                    Case "O"
                        sb.Append(String.Format(" AND CONVERT(date,ord.create_date) BETWEEN '{0}' AND '{1}' ", dateFrom.ToString("yyyy/MM/dd"), dateEnd.ToString("yyyy/MM/dd")))
                End Select
            End If
            retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())
            For Each item In retVal
                If item.payable_amount - item.payment <= 0 Then
                    item.is_paidoff = True
                Else
                    item.is_paidoff = False
                End If
                Dim orderNum = item.order_num
                sb.Clear()
                sb.Append(" SELECT e.emp_name FROM ord010_commission c ")
                sb.Append(" JOIN empp010 e ON e.emp_id = c.emp_id ")
                sb.Append(" WHERE c.order_num = {0} ")
                sb.Append(" AND bonus_type = 'S' ")
                Dim lst = db.ExecuteQuery(Of String)(sb.ToString(), orderNum).ToList
                item.ord_shared_user = String.Join("/", lst)
            Next
        End Using
        Return retVal.OrderByDescending(Function(p) p.create_date).ToList
    End Function

    Shared Function UpdateOrderCommission(ByVal order_num As String, ByVal list As List(Of ord010_commission)) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                db.Connection.Open()
                db.Transaction = db.Connection.BeginTransaction
                Dim qry = db.ord010_commissions.Where(Function(p) p.order_num = order_num).ToList()
                If qry.Count > 0 Then
                    db.ord010_commissions.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.ord010_commissions.InsertAllOnSubmit(list)
                db.SubmitChanges()
                db.Transaction.Commit()
                rs.IsSuccess = True
            Catch ex As Exception
                db.Transaction.Rollback()
                rs.IsSuccess = False
                rs.message = ex.Message
            Finally
                If db.Connection.State = ConnectionState.Open Then
                    db.Connection.Close()
                End If
            End Try
        End Using

        Return rs
    End Function

    Shared Function GetOrd010Commission(ByVal order_num As String, Optional ByVal bonus_type As String = "") As List(Of ord010_commission)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.ord010_commissions.Where(Function(p) p.order_num = order_num _
                                                         AndAlso (String.IsNullOrEmpty(bonus_type) OrElse p.bonus_type = bonus_type)).ToList()
            Dim str As String = ""
            For Each item In retVal
                str = item.emp_id
                If Not String.IsNullOrEmpty(str) Then
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = str).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.emp_name = qry.emp_name
                    End If
                End If
                str = item.create_id
                If Not String.IsNullOrEmpty(str) Then
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = str).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.create_name = qry.emp_name
                    End If
                End If
                If item.position_id.HasValue Then
                    Dim pos_id As Integer = item.position_id
                    Dim posObj = db.sec_Positions.Where(Function(p) p.position_id = pos_id).FirstOrDefault
                    If posObj IsNot Nothing Then
                        item.position_name = posObj.position
                    End If
                End If
            Next
            Return retVal
        End Using
    End Function

    Public Shared Function GetOrdTotalSalePrice(ByVal startDate As Date, ByVal endDate As Date) As Integer
        Using db As New BeautyDCDataContext(ConnStr)
            Dim intTotal = db.ord010s.Where(Function(p) p.create_date.Year = startDate.Year AndAlso p.create_date.Month >= startDate.Month AndAlso p.create_date.Month <= endDate.Month).Select(Function(p) p.payable_amount).Sum()

            'Dim lst = db.customers.Where(Function(p) p.create_date.Year = startDate.Year AndAlso p.create_date.Month >= startDate.Month AndAlso p.create_date.Month <= endDate.Month _
            '                                 AndAlso db.ord010s.Where(Function(pp) pp.create_id = p.create_id).Count > 0).ToList()
            Return IIf(intTotal.HasValue, intTotal, 0)
        End Using
    End Function

    Public Shared Function GetOrderMonthActualReceiving(ByVal yr As Integer, ByVal mon As Integer) As Integer
        Using db As New BeautyDCDataContext(ConnStr)
            Dim actualReceiving As Integer = db.ord010_payments.Where(Function(p) p.create_date.HasValue AndAlso p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).Select(Function(p) p.amount).ToList().Sum()
            Return actualReceiving
        End Using
    End Function

    Public Shared Function GetOrderMonthOldCustActualReceiving(ByVal yr As Integer, ByVal mon As Integer) As Integer
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT SUM(amount) amount FROM ord010_payment p ")
            sb.Append(" JOIN ord010 ord ON ord.order_num = p.order_num ")
            sb.Append(" JOIN customer cust ON cust.cust_id = ord.cust_id ")
            sb.Append(" WHERE Year(p.create_date) = {0} And Month(p.create_date) = {1} ")
            sb.Append(" AND cust.init_treatment_date IS NOT NULL ")
            Dim lst = db.ExecuteQuery(Of Integer)(sb.ToString(), yr, mon).ToList()
            If lst.Count > 0 Then
                Return lst(0)
            Else
                Return 0
            End If
        End Using
    End Function

    Public Shared Function monthlyOrderAmountByCustID(ByVal cust_id As String, ByVal yr As Integer, ByVal mn As Integer) As Integer
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.ord010s.Where(Function(p) p.cust_id = cust_id AndAlso p.create_date.Year = yr AndAlso p.create_date.Month = mn).Select(Function(p) p.payable_amount).ToList().Sum()
        End Using
    End Function

    Public Shared Function monthlyOrderPaymentByCustID(ByVal cust_id As String, ByVal yr As Integer, ByVal mn As Integer) As Integer
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = From ord In db.ord010s
                         Join p In db.ord010_payments On p.order_num Equals ord.order_num
                         Where ord.cust_id = cust_id AndAlso p.create_date.HasValue AndAlso p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mn
                         Select p.amount

            Return retVal.ToList().Sum()
        End Using
    End Function
    ''' <summary>
    ''' 取得入帳查詢資料
    ''' </summary>
    ''' <param name="yr"></param>
    ''' <param name="mn"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetFinAccSearch(ByVal yr As Integer, ByVal mn As Integer, is_transferred As Boolean?) As List(Of sp_fin_GetAccSearchResult)
        Dim retVal As List(Of sp_fin_GetAccSearchResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_fin_GetAccSearch(yr, mn, is_transferred).ToList()
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 取得實收查詢資料
    ''' </summary>
    ''' <param name="yr"></param>
    ''' <param name="mn"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetFinActualSearch(ByVal yr As Integer, ByVal mn As Integer, is_transferred As Boolean?) As List(Of sp_fin_GetActualSearchResult)
        Dim retVal As List(Of sp_fin_GetActualSearchResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_fin_GetActualSearch(yr, mn, is_transferred).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetLatestOrdersByCustID(ByVal cust_id As String) As List(Of ord010)
        Dim retVal As New List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT ord.*, c.cust_name, emp.emp_name AS create_name FROM ord010 ord ")
            sb.Append(" JOIN ( ")
            sb.Append(" SELECT ord.cust_id, MAX(CONVERT(date,ord.create_date)) ord_date ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" GROUP BY ord.cust_id) cust ON cust.cust_id = ord.cust_id AND cust.ord_date = CONVERT(date,ord.create_date) ")
            sb.Append(" LEFT JOIN customer c ON c.cust_id = ord.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            sb.Append(String.Format(" WHERE ord.cust_id = '{0}' ", cust_id))
            retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())

            Dim ord_pkey As Guid
            For Each ord In retVal
                ord_pkey = ord.pkey
                If ord.doctors Is Nothing Then
                    ord.doctors = New List(Of empp010)
                End If
                Dim itemList = GetOrderItemsByOrderPkey(ord_pkey)
                Dim emp_id As String = ""
                For Each orditem In itemList
                    Dim drs = GetDoctorsByOrdItem(orditem)
                    Dim orditem_pkey As Guid = orditem.pkey
                    Select Case orditem.log_type
                        Case "L"
                            Dim qry = db.therapy_laser_items.Where(Function(p) p.laser_pkey = orditem_pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                emp_id = qry.doctor
                                If Not String.IsNullOrEmpty(emp_id) Then
                                    If Not ord.doctors.Where(Function(p) p.emp_id = emp_id).Any Then
                                        Dim emp = BeautyBase.Emp.GetEmpByEmpID(emp_id)
                                        If emp IsNot Nothing Then
                                            ord.doctors.Add(emp)
                                        End If
                                    End If
                                End If
                            End If
                        Case "N"
                            Dim qry = db.therapy_niddle_items.Where(Function(p) p.niddle_pkey = orditem_pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                emp_id = qry.doctor
                                If Not String.IsNullOrEmpty(emp_id) Then
                                    If Not ord.doctors.Where(Function(p) p.emp_id = emp_id).Any Then
                                        Dim emp = BeautyBase.Emp.GetEmpByEmpID(emp_id)
                                        If emp IsNot Nothing Then
                                            ord.doctors.Add(emp)
                                        End If
                                    End If
                                End If
                            End If
                        Case "M"
                            Dim qry = db.therapy_micro_items.Where(Function(p) p.micro_pkey = orditem_pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                emp_id = qry.doctor
                                If Not String.IsNullOrEmpty(emp_id) Then
                                    If Not ord.doctors.Where(Function(p) p.emp_id = emp_id).Any Then
                                        Dim emp = BeautyBase.Emp.GetEmpByEmpID(emp_id)
                                        If emp IsNot Nothing Then
                                            ord.doctors.Add(emp)
                                        End If
                                    End If
                                End If
                            End If
                        Case "D", "O"
                            Dim qry = db.therapy_disfat_doctors.Where(Function(p) p.pkey_disfat = orditem_pkey).Select(Function(p) p.emp_id).ToList.Distinct()
                            If qry.Count > 0 Then
                                For Each emp_id In qry
                                    If Not ord.doctors.Where(Function(p) p.emp_id = emp_id).Any Then
                                        Dim emp = BeautyBase.Emp.GetEmpByEmpID(emp_id)
                                        If emp IsNot Nothing Then
                                            ord.doctors.Add(emp)
                                        End If
                                    End If
                                Next
                            End If
                    End Select

                Next
            Next

        End Using
        Return retVal
    End Function

    Shared Function GetDoctorsByOrdItem(ByVal orditem As ord010_item) As List(Of empp010)
        Dim retVal As New List(Of empp010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            Select Case orditem.log_type
                Case "L"
                    sb.Append(" select DISTINCT b.* from therapy_laser_items a JOIN empp010 b ON b.emp_id = a.doctor WHERE a.laser_pkey = {0} ")
                Case "N"
                    sb.Append(" select DISTINCT b.* from therapy_niddle_items a JOIN empp010 b ON b.emp_id = a.doctor WHERE a.niddle_pkey = {0} ")
                Case "M"
                    sb.Append(" select DISTINCT b.* from therapy_micro_items a JOIN empp010 b ON b.emp_id = a.doctor WHERE a.micro_pkey = {0} ")
                Case "D", "O"
                    sb.Append(" SELECT DISTINCT b.* FROM therapy_disfat_doctors  a JOIN empp010 b ON b.emp_id = a.emp_id WHERE a.pkey_disfat = {0} ")
            End Select
            If Not String.IsNullOrEmpty(sb.ToString()) Then
                retVal = db.ExecuteQuery(Of empp010)(sb.ToString(), orditem.pkey).ToList
            End If
        End Using
        Return retVal
    End Function

    Shared Function RemoveCombinedItems(ckey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim lst = db.ord010_items.Where(Function(p) p.parent_ckey = ckey).ToList
                For Each item In lst
                    item.parent_ckey = Nothing
                Next
                Dim clst = db.ord010_items.Where(Function(p) p.ckey = ckey).FirstOrDefault
                If clst IsNot Nothing Then
                    db.ord010_items.DeleteOnSubmit(clst)
                End If
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function UpdateSharedPayments(order_num As String, HealItems As List(Of ord010_item), BodyItems As List(Of ord020_item), Payments As List(Of ord010_payment), SharedPayments As List(Of ord_SharedPayment), SharedPaymentLogs As List(Of ord_SharedPayment_Log)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            rs.IsSuccess = True
            Using db As New BeautyDCDataContext(ConnStr)
                db.ord_SharedPayments.InsertAllOnSubmit(SharedPayments)
                db.ord_SharedPayment_Logs.InsertAllOnSubmit(SharedPaymentLogs)

                '收款分配不需變更審核狀態 on 2/22/2014
                'Dim ordObj = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                'If ordObj IsNot Nothing Then
                '    ordObj.is_approved = False
                'End If

                For Each item In Payments
                    Dim pkey As Guid = item.pkey
                    Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.IsSharedPayment = item.IsSharedPayment
                        qry.pkey_SharedPayment = item.pkey_SharedPayment
                    End If
                Next

                For Each item In HealItems
                    Dim pkey As Guid = item.pkey
                    Dim qry = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.sharing_payment = item.sharing_payment
                        qry.shared_payment = item.shared_payment
                    End If
                Next

                For Each item In BodyItems
                    Dim pkey As Guid = item.pkey
                    Dim qry = db.ord020_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.sharing_payment = item.sharing_payment
                        qry.shared_payment = item.shared_payment
                    End If
                Next

                db.SubmitChanges()

                'Dim NewSharedPayment As New ord_SharedPayment
                'db.ord_SharedPayments.InsertOnSubmit(NewSharedPayment)
                'NewSharedPayment.pkey = Guid.NewGuid
                'Dim pkey_shared_payment As Guid = NewSharedPayment.pkey
                'NewSharedPayment.order_num = OrdHeader.order_num
                'NewSharedPayment.sale_price = OrdHeader.payable_amount
                'NewSharedPayment.payment = OrdHeader.payment
                'Dim HealSharedPayment = HealItems.Select(Function(p) p.shared_payment).ToList.Sum()
                'Dim ProdSharedPayment = ProdItems.Select(Function(p) p.shared_payment).ToList.Sum()
                'NewSharedPayment.heal_shared_payment = HealSharedPayment
                'NewSharedPayment.prod_shared_payment = ProdSharedPayment
                'NewSharedPayment.create_date = DateTime.Now
                'NewSharedPayment.create_name = CurrentUser.instance.LoginInfo.emp_name


                'For Each item In HealItems
                '    Dim pkey As Guid = item.pkey
                '    Dim qry = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                '    If qry IsNot Nothing Then
                '        If Not item.shared_payment.HasValue Then
                '            item.shared_payment = 0
                '        End If
                '        qry.shared_payment = item.shared_payment

                '        Dim newLog As New ord_SharedPayment_Log
                '        db.ord_SharedPayment_Logs.InsertOnSubmit(newLog)
                '        newLog.pkey = Guid.NewGuid
                '        newLog.pkey_shared_payment = pkey_shared_payment
                '        newLog.item_type = "H"
                '        newLog.order_num = OrdHeader.order_num
                '        newLog.item_key = item.pkey
                '        newLog.prod_no = item.heal_detail_no
                '        newLog.prod_name = item.full_name
                '        newLog.sale_price = item.sale_price
                '        newLog.shared_payment = item.shared_payment
                '        newLog.sharing_payment = item.sharing_payment
                '        newLog.create_date = DateTime.Now
                '        newLog.create_name = CurrentUser.instance.LoginInfo.emp_name
                '    End If

                'Next

                'For Each item In ProdItems
                '    Dim pkey As Guid = item.pkey
                '    Dim qry = db.ord020_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                '    If qry IsNot Nothing Then
                '        If Not item.shared_payment.HasValue Then
                '            item.shared_payment = 0
                '        End If
                '        qry.shared_payment = item.shared_payment

                '        Dim newLog As New ord_SharedPayment_Log
                '        db.ord_SharedPayment_Logs.InsertOnSubmit(newLog)
                '        newLog.pkey = Guid.NewGuid
                '        newLog.pkey_shared_payment = pkey_shared_payment
                '        newLog.item_type = "P"
                '        newLog.order_num = OrdHeader.order_num
                '        newLog.item_key = item.pkey
                '        newLog.prod_no = item.prod_no
                '        newLog.prod_name = item.full_name
                '        newLog.sale_price = item.sale_price
                '        newLog.shared_payment = item.shared_payment
                '        newLog.sharing_payment = item.sharing_payment
                '        newLog.create_date = DateTime.Now
                '        newLog.create_name = CurrentUser.instance.LoginInfo.emp_name
                '    End If
                'Next
                'db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function Get收款分配歷史記錄(order_num As String) As List(Of ord_SharedPayment)
        Dim retVal As List(Of ord_SharedPayment)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord_SharedPayments.Where(Function(p) p.order_num = order_num).ToList
        End Using
        Return retVal.OrderBy(Function(p) p.create_date).ToList
    End Function
    Shared Function Delete收款分配歷史記錄(order_num As String, pkey_shared_payment As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim logs = db.ord_SharedPayment_Logs.Where(Function(p) p.pkey_shared_payment = pkey_shared_payment).ToList
                If logs.Count > 0 Then
                    db.ord_SharedPayment_Logs.DeleteAllOnSubmit(logs)
                End If
                Dim SharedPayment = db.ord_SharedPayments.Where(Function(p) p.pkey = pkey_shared_payment).FirstOrDefault
                If SharedPayment IsNot Nothing Then
                    db.ord_SharedPayments.DeleteOnSubmit(SharedPayment)
                End If

                Dim QtySharedPaymentPayment = db.ord_SharedPayment_OrdPayments.Where(Function(p) p.pkey_shared_payment = pkey_shared_payment).ToList
                If QtySharedPaymentPayment.Count > 0 Then
                    db.ord_SharedPayment_OrdPayments.DeleteAllOnSubmit(QtySharedPaymentPayment)
                End If

                Dim paymentList = db.ord010_payments.Where(Function(p) p.pkey_SharedPayment.HasValue AndAlso p.pkey_SharedPayment = pkey_shared_payment).ToList()
                For Each p In paymentList
                    p.pkey_SharedPayment = Nothing
                    p.IsSharedPayment = False
                    'p.is_reviewed = False
                Next
                db.SubmitChanges()

                If Not String.IsNullOrEmpty(order_num) Then
                    Dim ord = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                    If ord IsNot Nothing Then
                        Dim ord_pkey = ord.pkey
                        Dim qryItems = db.ord010_items.Where(Function(p) p.ord_pkey = ord_pkey).ToList
                        For Each item In qryItems
                            Dim item_pkey = item.pkey
                            Dim total_shared_payment = db.ord_SharedPayment_Logs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment).ToList.Sum()
                            item.shared_payment = total_shared_payment
                        Next
                        Dim qryBodys = db.ord020_items.Where(Function(p) p.orderP_num = order_num).ToList
                        For Each item In qryBodys
                            Dim item_pkey = item.pkey
                            Dim total_shared_payment = db.ord_SharedPayment_Logs.Where(Function(p) p.item_key = item_pkey).Select(Function(p) p.sharing_payment).ToList.Sum()
                            item.shared_payment = total_shared_payment
                        Next
                        db.SubmitChanges()
                    End If
                End If

                '收款分配無需變動審核狀態 on 2/22/2014
                'Dim ordObj = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                'If ordObj IsNot Nothing Then
                '    ordObj.is_approved = False
                'End If

                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function 補足未分配收款(order_num As String, Optional emp_id As String = "", Optional db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus

        If String.IsNullOrEmpty(emp_id) Then
            emp_id = CurrentUser.instance.LoginInfo.emp_id
        End If
        If db Is Nothing Then
            db = New BeautyDCDataContext(ConnStr)
        End If
        Try
            db.sp_CleanUnsharedPayment(order_num, emp_id)

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function GetOrd010_Referral(order_num As String) As ord010_referral
        Dim retVal As ord010_referral = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010_referrals.Where(Function(p) p.order_num = order_num).FirstOrDefault
        End Using
        Return retVal
    End Function

    Shared Function GetOrd010_ReferralRelatedTo(order_num As String) As String
        Dim retVal As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ord = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
            If ord IsNot Nothing Then
                Dim cust_id = ord.cust_id
                Dim sb As New StringBuilder
                sb.Append(" SELECT DISTINCT a.referral_name FROM ord010_referral a ")
                sb.Append(" JOIN ord010 b ON B.order_num = a.order_num ")
                sb.Append(" WHERE b.cust_id = {0} ")
                sb.Append(" AND b.order_num <> {1} ")
                Dim referral_names = db.ExecuteQuery(Of String)(sb.ToString(), cust_id, order_num).ToList()
                If referral_names.Count > 0 Then
                    retVal = String.Join("/", referral_names)
                End If
            End If
        End Using
        Return retVal
    End Function

    Shared Function GetOrd010_ReferralEmpRelatedTo(order_num As String) As empp010
        Dim retVal As empp010 = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ord = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
            If ord IsNot Nothing Then
                Dim cust_id = ord.cust_id
                Dim sb As New StringBuilder
                sb.Append(" SELECT top 1 e.* FROM ord010_referral a ")
                sb.Append(" JOIN ord010 b ON B.order_num = a.order_num ")
                sb.Append(" JOIN empp010 e ON e.emp_id = a.referral_id ")
                sb.Append(" WHERE b.cust_id = {0} ")
                sb.Append(" AND b.order_num <> {1} ")
                sb.Append(" ORDER BY b.create_date ")
                Dim emps = db.ExecuteQuery(Of empp010)(sb.ToString(), cust_id, order_num).ToList()
                If emps.Count > 0 Then
                    retVal = emps(0)
                End If
            End If
        End Using
        Return retVal
    End Function


    Shared Function UpdateOrd010_Referral(order_num As String, referral As ord010_referral) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim svr_date = Factory.ServerDateTime
                If referral IsNot Nothing Then
                    referral.create_user = CurrentUser.instance.LoginInfo.emp_name
                    referral.create_date = svr_date


                    '是否為新客
                    Dim IsNewCustomerOrder As Boolean = False
                    Dim lst = db.ExecuteQuery(Of Boolean)(String.Format("SELECT dbo.fnNewCustomerOrder('{0}')", order_num)).ToList()
                    IsNewCustomerOrder = lst.FirstOrDefault

                    'Dim ord = db.ord010s.FirstOrDefault(Function(p) p.order_num = order_num)
                    'If ord IsNot Nothing Then
                    '    Dim custID = ord.cust_id
                    '    Dim initOrd = db.ord010s.Where(Function(p) p.cust_id = custID).OrderBy(Function(p) p.create_date).FirstOrDefault
                    '    If initOrd IsNot Nothing Then
                    '        Dim initialOrderNum = initOrd.order_num
                    '        If initialOrderNum = order_num Then
                    '            isInitialOrder = True
                    '        End If
                    '    End If
                    'End If
                    referral.init_referral = IsNewCustomerOrder

                    Dim qry = db.ord010_referrals.Where(Function(p) p.order_num = order_num).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.referral_id = referral.referral_id
                        qry.referral_name = referral.referral_name
                        qry.referral_rate = referral.referral_rate
                        qry.init_referral = referral.init_referral
                    Else
                        db.ord010_referrals.InsertOnSubmit(referral)
                    End If
                    db.SubmitChanges()
                Else
                    Dim qry = db.ord010_referrals.Where(Function(p) p.order_num = order_num).FirstOrDefault
                    If qry IsNot Nothing Then
                        db.ord010_referrals.DeleteOnSubmit(qry)
                        db.SubmitChanges()
                    End If
                End If
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try


        Return rs
    End Function

    Shared Function GetPaymentByMonth(order_num As String, yr As Integer, mon As Integer) As List(Of ord010_payment)
        Dim retval As New List(Of ord010_payment)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" select p.*, pt.description as payment_descr, emp.emp_name as create_name ")
            sb.Append(" from ord010_payment p ")
            sb.Append(" LEFT JOIN sys_payment_type pt ON pt.payment_type = p.payment_type ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = p.create_id ")
            sb.Append(String.Format(" WHERE Year(p.create_date) = {0} ", yr))
            sb.Append(String.Format(" AND MONTH(p.create_date) = {0} ", mon))
            sb.Append(String.Format(" AND p.order_num = '{0}' ", order_num))
            retval = SQLtoLinqCollection(Of ord010_payment)(sb.ToString())
        End Using

        Return retval.OrderBy(Function(p) p.create_date).ToList
    End Function

    Shared Function Get訂單未收款分配項目(order_num As String, emp_id As String) As List(Of sp_GetUnSharedPaymentResult)
        Dim retVal As New List(Of sp_GetUnSharedPaymentResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_GetUnSharedPayment(order_num, emp_id).ToList
        End Using
        Return retVal
    End Function

    Shared Function Get未分配收款(yr As Integer?, mon As Integer?, Optional emp_id As String = "") As List(Of ord010_payment)
        Dim retVal As New List(Of ord010_payment)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SEleCT p.*, c.cust_name, pt.description as payment_descr FROM ord010_payment p ")
            sb.Append(" JOIN ord010 o ON o.order_num = p.order_num ")
            sb.Append(" LEFT JOIN customer c ON c.cust_id = o.cust_id ")
            sb.Append(" LEFT JOIN sys_payment_type pt ON pt.payment_type = p.payment_type ")
            sb.Append(" WHERE 1=1 ")
            If yr.HasValue Then
                sb.Append(String.Format(" AND Year(p.create_date) = {0} ", yr))
                sb.Append(String.Format(" AND Month(p.create_date) = {0} ", mon))
            Else
                Dim svrdate = Factory.ServerDateTime
                Dim currDate = New Date(svrdate.Year, svrdate.Month, 1)
                sb.Append(String.Format(" AND CONVERT(date,p.create_date) < '{0}' ", currDate.ToString("yyyy/MM/dd")))
            End If
            sb.Append(" AND ISNULL(p.IsSharedPayment,0) = 0 ")
            If Not String.IsNullOrEmpty(emp_id) Then
                sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord010_commission WHERE bonus_type = 'S' AND order_num = o.order_num AND emp_id = '{0}' ) ", emp_id))
            End If
            retVal = SQLtoLinqCollection(Of ord010_payment)(sb.ToString())
            If yr.HasValue Then
                retVal = retVal.OrderBy(Function(p) p.create_date).ToList
            Else
                retVal = retVal.OrderByDescending(Function(p) p.create_date).ToList
            End If
        End Using

        Return retVal
    End Function

    Shared Function GetOrdSharedPaymentLogs(pkey_shared As Guid) As List(Of ord_SharedPayment_Log)
        Dim retVal As New List(Of ord_SharedPayment_Log)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.ord_SharedPayment_Logs.Where(Function(p) p.pkey_shared_payment = pkey_shared).OrderBy(Function(p) p.prod_no).OrderBy(Function(p) p.item_type).ToList()
            End Using

        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Public Shared Function GetExistOrdersByCustId(cust_id As String) As List(Of ord010)
        Dim retVal As New List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010s.Where(Function(p) p.cust_id = cust_id).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetOrderReceiptLogs(rec_type As String) As List(Of ord_receipt_log)
        Dim retVal As New List(Of ord_receipt_log)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord_receipt_logs.Where(Function(p) p.log_type = rec_type).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateOrderReceiptLogs(lst As List(Of ord_receipt_log)) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.record_state
                        Case enuRecordState.Inserted
                            Dim pkey = item.pkey
                            Dim qry = db.ord_receipt_logs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.ord_receipt_logs.DeleteOnSubmit(qry)
                            End If
                            db.ord_receipt_logs.InsertOnSubmit(item)
                        Case enuRecordState.Deleted
                            Dim pkey = item.pkey
                            Dim qry = db.ord_receipt_logs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.ord_receipt_logs.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()
            End Using
            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try
        Return retVal
    End Function

    Shared Function UpdateOrderCreateReceiptStatus(pkey_payment As Guid, update_value As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010_payments.Where(Function(p) p.pkey = pkey_payment).FirstOrDefault
                If qry IsNot Nothing Then
                    Dim order_num As String = qry.order_num
                    Dim create_date = qry.create_date.Value.Date
                    Dim lst = db.ord010_payments.Where(Function(p) p.order_num = order_num AndAlso p.create_date.Value.Date = create_date).ToList()
                    Dim receipt_number As String = ""
                    If update_value Then
                        Dim qryP = lst.Where(Function(p) p.receipt_number & "" <> "").FirstOrDefault
                        If qryP IsNot Nothing Then
                            receipt_number = qryP.receipt_number
                        End If

                        If String.IsNullOrEmpty(receipt_number) Then
                            Dim strSQL As String = "exec sp_gen_newnum 'RCPT'"
                            receipt_number = db.ExecuteQuery(Of String)(strSQL).ToList()(0)
                        End If
                    Else
                        receipt_number = Nothing
                    End If
                    For Each item In lst
                        item.receipt_number = receipt_number
                        If Not String.IsNullOrEmpty(receipt_number) Then
                            item.create_receipt = True
                        Else
                            item.create_receipt = False
                        End If
                    Next
                    db.SubmitChanges()
                    rs.message = receipt_number
                Else
                    Throw New Exception(LanguageTo("找不到收款項目主索引值"))
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function UpdateOrderFilterExCash(FilterNameID As Guid, order_num As String, val As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New OrderFilterClassesDataContext(ConnStr)
                Dim qry = db.OrderFilter_ExCashes.Where(Function(p) p.FilterNameID = FilterNameID AndAlso p.order_num = order_num).FirstOrDefault
                If val Then
                    If qry Is Nothing Then
                        qry = New OrderFilter_ExCash
                        qry.ExCashID = Guid.NewGuid
                        qry.FilterNameID = FilterNameID
                        qry.order_num = order_num
                        db.OrderFilter_ExCashes.InsertOnSubmit(qry)
                        db.SubmitChanges()
                    End If
                Else
                    If qry IsNot Nothing Then
                        db.OrderFilter_ExCashes.DeleteOnSubmit(qry)
                        db.SubmitChanges()
                    End If
                End If
                rs.IsSuccess = True
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function GetPaymentCashByYrMon(order_num As String, yr As Integer, mon As Integer) As Integer
        Dim retVal As Integer = 0
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.ord010_payments.Where(Function(p) p.order_num = order_num AndAlso (p.payment_type = "CASH" OrElse p.refund_type = "CASH") AndAlso p.create_date.Value.Year = yr AndAlso p.create_date.Value.Month = mon).ToList().Sum(Function(p) p.amount)
            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Public Shared Function 療程記錄_新增組合(lst As List(Of ord010_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            Dim svrDate = Factory.ServerDateTime
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Dim order_num = lst(0).orderH_num
            Dim pkey_order_item = lst(0).pkey
            Dim newRec As record = Nothing
            Dim qry = db.record_order_items.Where(Function(p) p.order_num = order_num AndAlso p.item_id = pkey_order_item).FirstOrDefault
            If qry IsNot Nothing Then
                newRec = qry.record
                If String.IsNullOrEmpty(newRec.order_num) Then
                    newRec.order_num = order_num
                End If
            End If

            If newRec Is Nothing Then
                newRec = New record
                newRec.create_date = svrDate
                newRec.create_user = CurrentUser.instance.LoginInfo.emp_name
                newRec.update_date = svrDate
                newRec.update_user = CurrentUser.instance.LoginInfo.emp_name
                newRec.order_num = order_num
                db.records.InsertOnSubmit(newRec)
                db.SubmitChanges()
            End If

            Dim record_id = newRec.record_id
            For Each item In lst
                Dim item_id = item.pkey
                Dim newRecordOrderItem As New record_order_item
                newRecordOrderItem.record_item_id = Guid.NewGuid
                newRecordOrderItem.record_id = record_id
                newRecordOrderItem.item_id = item.pkey
                newRecordOrderItem.order_num = item.orderH_num
                db.record_order_items.InsertOnSubmit(newRecordOrderItem)
            Next
            db.SubmitChanges()
            db.Transaction.Commit()
            rs.Tag = record_id
            rs.IsSuccess = True
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            db.Connection.Close()
            db.Connection.Dispose()
            db = Nothing
        End Try
        Return rs
    End Function

    Public Shared Function 療程記錄_修改組合(record_id As Integer, lst As List(Of ord010_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            Dim svrDate = Factory.ServerDateTime
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction
            Dim rec = db.records.FirstOrDefault(Function(p) p.record_id = record_id)
            If rec IsNot Nothing Then
                If lst.Count > 0 Then
                    Dim item = lst(0)
                    Dim totalUseQty = item.qty * item.use_qty
                    If rec.use_unit <> item.use_unit OrElse rec.total_use_qty <> totalUseQty Then
                        rec.use_unit = item.use_unit
                        rec.total_use_qty = totalUseQty
                        rec.update_date = DateTime.Now
                        rec.update_user = CurrentUser.instance.LoginInfo.emp_name
                        db.SubmitChanges()
                    End If
                End If



            End If
            Dim qry = db.record_order_items.Where(Function(p) p.record_id.HasValue AndAlso p.record_id.Value = record_id).ToList()
            If qry.Count > 0 Then
                db.record_order_items.DeleteAllOnSubmit(qry)
                db.SubmitChanges()
            End If
            For Each item In lst
                Dim item_id = item.pkey
                Dim newRecordOrderItem As New record_order_item
                newRecordOrderItem.record_item_id = Guid.NewGuid
                newRecordOrderItem.record_id = record_id
                newRecordOrderItem.item_id = item_id
                newRecordOrderItem.order_num = item.orderH_num
                db.record_order_items.InsertOnSubmit(newRecordOrderItem)
            Next
            Dim qryR = db.records.Where(Function(p) p.record_id = record_id).FirstOrDefault
            If qryR IsNot Nothing Then
                If lst.Count = 0 Then
                    db.records.DeleteOnSubmit(qryR)
                Else
                    qryR.update_date = svrDate
                    qryR.update_user = CurrentUser.instance.LoginInfo.emp_name
                End If
            End If

            db.SubmitChanges()
            db.Transaction.Commit()
            rs.IsSuccess = True
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Connection.Dispose()
            db.Dispose()
            db = Nothing
        End Try
        Return rs
    End Function

    Public Shared Function Load療程記錄表(record_id As Integer?, item_id As Guid?) As record
        Dim retVal As record = Nothing
        Dim svrDate = Factory.ServerDateTime

        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            If record_id.HasValue Then
                retVal = db.records.Where(Function(p) p.record_id = record_id.Value).FirstOrDefault
                Dim rec_items = Load療程記錄訂單項目(record_id)
                Dim available_use_qty = rec_items.Min(Function(p) p.available_use_qty)

                If retVal IsNot Nothing Then
                    retVal.available_use_qty = available_use_qty

                    If item_id.HasValue Then
                        Dim ord_item = db.ord010_items.Where(Function(p) p.pkey = item_id).FirstOrDefault
                        If ord_item IsNot Nothing Then
                            If String.IsNullOrEmpty(retVal.order_num) Then
                                retVal.order_num = ord_item.orderH_num
                            End If
                            If Not retVal.total_use_qty.HasValue Then
                                Dim use_unit = ord_item.use_unit
                                If ord_item.use_qty.HasValue Then
                                    retVal.use_unit = use_unit
                                    If ord_item.total_use_qty.HasValue Then
                                        retVal.total_use_qty = ord_item.total_use_qty
                                    Else
                                        retVal.total_use_qty = ord_item.qty * ord_item.use_qty
                                    End If
                                Else
                                    Dim heal_detail_no = ord_item.heal_detail_no
                                    Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                                    If Not String.IsNullOrEmpty(detail.use_unit) Then
                                        retVal.use_unit = detail.use_unit
                                    Else
                                        retVal.use_unit = detail.unit
                                    End If

                                    If Not detail.use_qty.HasValue Then
                                        detail.use_qty = 1
                                    End If
                                    retVal.total_use_qty = detail.use_qty * ord_item.qty
                                End If
                            End If

                            db.SubmitChanges()
                        End If
                    End If
                End If

            Else
                Dim order_num As String = ""
                Dim ord_item As ord010_item = Nothing
                If item_id.HasValue Then
                    ord_item = db.ord010_items.Where(Function(p) p.pkey = item_id).FirstOrDefault
                End If
                If ord_item IsNot Nothing Then
                    order_num = ord_item.orderH_num
                    Dim qry = db.record_order_items.Where(Function(p) p.order_num = order_num AndAlso p.item_id = item_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        retVal = qry.record
                    End If

                End If

                If retVal Is Nothing Then
                    retVal = New record
                    retVal.create_user = CurrentUser.instance.LoginInfo.emp_name
                    retVal.create_date = svrDate
                    retVal.update_user = CurrentUser.instance.LoginInfo.emp_name
                    retVal.update_date = svrDate
                    If Not String.IsNullOrEmpty(order_num) Then
                        retVal.order_num = order_num
                    End If
                    db.records.InsertOnSubmit(retVal)
                End If

                If String.IsNullOrEmpty(retVal.order_num) _
                    AndAlso Not String.IsNullOrEmpty(order_num) Then
                    retVal.order_num = order_num
                End If

                If ord_item IsNot Nothing Then
                    Dim use_unit = ord_item.use_unit
                    If ord_item.use_qty.HasValue Then
                        retVal.use_unit = use_unit
                        If ord_item.total_use_qty.HasValue Then
                            retVal.total_use_qty = ord_item.total_use_qty
                        Else
                            retVal.total_use_qty = ord_item.use_qty * ord_item.qty
                        End If
                    Else
                        Dim heal_detail_no = ord_item.heal_detail_no
                        Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                        If detail IsNot Nothing Then
                            If Not String.IsNullOrEmpty(detail.use_unit) Then
                                retVal.use_unit = detail.use_unit
                            Else
                                retVal.use_unit = detail.unit
                            End If

                            If Not detail.use_qty.HasValue Then
                                detail.use_qty = 1
                            End If
                            retVal.total_use_qty = detail.use_qty * ord_item.qty
                        Else
                            If Not ord_item.use_qty.HasValue Then
                                ord_item.use_unit = ord_item.unit
                                ord_item.use_qty = 1
                            End If
                            retVal.use_unit = ord_item.use_unit
                            retVal.total_use_qty = ord_item.use_qty.Value * ord_item.qty
                        End If
                    End If
                    retVal.available_use_qty = retVal.total_use_qty
                    If ord_item.sale_price > 0 Then
                        Dim available_use_qty As Double = retVal.total_use_qty * ord_item.shared_payment / ord_item.sale_price
                        retVal.available_use_qty = Math.Round(available_use_qty, 1)
                    End If
                End If

                db.SubmitChanges()
                record_id = retVal.record_id

                If item_id.HasValue Then
                    Dim newRecItem As New record_order_item
                    newRecItem.record_item_id = Guid.NewGuid
                    newRecItem.record_id = record_id
                    newRecItem.item_id = item_id
                    If Not String.IsNullOrEmpty(order_num) Then
                        newRecItem.order_num = order_num
                    End If
                    db.record_order_items.InsertOnSubmit(newRecItem)
                    db.SubmitChanges()
                End If
            End If
            If String.IsNullOrEmpty(retVal.use_unit) Then
                Dim ord_item = db.ord010_items.Where(Function(p) p.pkey = item_id).FirstOrDefault
                Dim heal_detail_no = ord_item.heal_detail_no
                Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                If detail IsNot Nothing Then
                    If Not String.IsNullOrEmpty(detail.use_unit) Then
                        retVal.use_unit = detail.use_unit
                    Else
                        retVal.use_unit = detail.unit
                    End If
                    db.SubmitChanges()
                End If
            End If
            db.Transaction.Commit()

            Dim used_qty = db.record_items.Where(Function(p) p.record_id = record_id.Value).Sum(Function(p) p.qty)
            If Not used_qty.HasValue Then
                used_qty = 0
            End If

            retVal.used_qty = used_qty
        Catch ex As Exception
            db.Transaction.Rollback()
            Throw ex
        Finally
            db.Connection.Close()
            db.Connection.Dispose()
            db = Nothing
        End Try


        Return retVal
    End Function

    Public Shared Function Load療程記錄表(record_id As Integer?, ord_item As ord010_item) As record
        Dim retVal As record = Nothing
        Dim item_id As Guid? = Nothing
        Dim order_num As String = ""
        If ord_item IsNot Nothing Then
            item_id = ord_item.pkey
            order_num = ord_item.orderH_num
        End If
        Dim svrDate = Factory.ServerDateTime

        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            If record_id.HasValue Then
                retVal = db.records.Where(Function(p) p.record_id = record_id.Value).FirstOrDefault
                Dim rec_items = Load療程記錄訂單項目(record_id)
                Dim available_use_qty = rec_items.Min(Function(p) p.available_use_qty)

                If retVal IsNot Nothing Then
                    retVal.available_use_qty = available_use_qty

                    If ord_item IsNot Nothing Then
                        If ord_item IsNot Nothing Then
                            If String.IsNullOrEmpty(retVal.order_num) Then
                                retVal.order_num = ord_item.orderH_num
                            End If
                            If Not retVal.total_use_qty.HasValue Then
                                Dim use_unit = ord_item.use_unit
                                If ord_item.use_qty.HasValue Then
                                    retVal.use_unit = use_unit
                                    If ord_item.total_use_qty.HasValue Then
                                        retVal.total_use_qty = ord_item.total_use_qty
                                    Else
                                        retVal.total_use_qty = ord_item.qty * ord_item.use_qty
                                    End If
                                Else
                                    Dim heal_detail_no = ord_item.heal_detail_no
                                    Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                                    If Not String.IsNullOrEmpty(detail.use_unit) Then
                                        retVal.use_unit = detail.use_unit
                                    Else
                                        retVal.use_unit = detail.unit
                                    End If

                                    If Not detail.use_qty.HasValue Then
                                        detail.use_qty = 1
                                    End If
                                    retVal.total_use_qty = detail.use_qty * ord_item.qty
                                End If
                            End If

                            db.SubmitChanges()
                        End If
                    End If
                End If

            Else
                If ord_item IsNot Nothing Then
                    Dim qry = db.record_order_items.Where(Function(p) p.order_num = order_num AndAlso p.item_id = item_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        retVal = qry.record
                    End If

                End If

                If retVal Is Nothing Then
                    retVal = New record
                    retVal.create_user = CurrentUser.instance.LoginInfo.emp_name
                    retVal.create_date = svrDate
                    retVal.update_user = CurrentUser.instance.LoginInfo.emp_name
                    retVal.update_date = svrDate
                    If Not String.IsNullOrEmpty(order_num) Then
                        retVal.order_num = order_num
                    End If
                    db.records.InsertOnSubmit(retVal)
                End If

                If String.IsNullOrEmpty(retVal.order_num) _
                    AndAlso Not String.IsNullOrEmpty(order_num) Then
                    retVal.order_num = order_num
                End If

                If ord_item IsNot Nothing Then
                    Dim use_unit = ord_item.use_unit
                    If ord_item.use_qty.HasValue Then
                        retVal.use_unit = use_unit
                        If ord_item.total_use_qty.HasValue Then
                            retVal.total_use_qty = ord_item.total_use_qty
                        Else
                            retVal.total_use_qty = ord_item.use_qty * ord_item.qty
                        End If
                    Else
                        Dim heal_detail_no = ord_item.heal_detail_no
                        Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                        If detail IsNot Nothing Then
                            If Not String.IsNullOrEmpty(detail.use_unit) Then
                                retVal.use_unit = detail.use_unit
                            Else
                                retVal.use_unit = detail.unit
                            End If

                            If Not detail.use_qty.HasValue Then
                                detail.use_qty = 1
                            End If
                            retVal.total_use_qty = detail.use_qty * ord_item.qty
                        Else
                            If Not ord_item.use_qty.HasValue Then
                                ord_item.use_unit = ord_item.unit
                                ord_item.use_qty = 1
                            End If
                            retVal.use_unit = ord_item.use_unit
                            retVal.total_use_qty = ord_item.use_qty.Value * ord_item.qty
                        End If
                    End If

                    retVal.available_use_qty = ord_item.available_use_qty
                    'retVal.available_use_qty = retVal.total_use_qty
                    'If ord_item.sale_price > 0 Then
                    '    Dim available_use_qty As Double = retVal.total_use_qty * ord_item.shared_payment / ord_item.sale_price
                    '    retVal.available_use_qty = Math.Round(available_use_qty, 1)
                    'End If

                End If

                db.SubmitChanges()
                record_id = retVal.record_id

                If item_id.HasValue Then
                    Dim newRecItem As New record_order_item
                    newRecItem.record_item_id = Guid.NewGuid
                    newRecItem.record_id = record_id
                    newRecItem.item_id = item_id
                    If Not String.IsNullOrEmpty(order_num) Then
                        newRecItem.order_num = order_num
                    End If
                    db.record_order_items.InsertOnSubmit(newRecItem)
                    db.SubmitChanges()
                End If
            End If
            If String.IsNullOrEmpty(retVal.use_unit) Then
                If ord_item IsNot Nothing Then
                    Dim heal_detail_no = ord_item.heal_detail_no
                    Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                    If detail IsNot Nothing Then
                        If Not String.IsNullOrEmpty(detail.use_unit) Then
                            retVal.use_unit = detail.use_unit
                        Else
                            retVal.use_unit = detail.unit
                        End If
                        db.SubmitChanges()
                    End If
                End If
            End If
            db.Transaction.Commit()

            Dim used_qty = db.record_items.Where(Function(p) p.record_id = record_id.Value).Sum(Function(p) p.qty)
            If Not used_qty.HasValue Then
                used_qty = 0
            End If

            retVal.used_qty = used_qty
        Catch ex As Exception
            db.Transaction.Rollback()
            Throw ex
        Finally
            db.Connection.Close()
            db.Connection.Dispose()
            db = Nothing
        End Try


        Return retVal
    End Function

    Public Shared Function Load療程記錄表(record_id As Integer) As record
        Dim retVal As record = Nothing
        Dim svrDate = Factory.ServerDateTime
        Dim order_num As String = ""
        Dim rec_items = Load療程記錄訂單項目(record_id)
        Using db As New BeautyDCDataContext(ConnStr)

            retVal = db.records.Where(Function(p) p.record_id = record_id).FirstOrDefault

            If Not retVal.total_use_qty.HasValue Then
                Dim rec_ord = db.record_order_items.Where(Function(p) p.record_id = record_id).FirstOrDefault
                Dim item_id As Guid? = Nothing

                If rec_ord IsNot Nothing Then
                    item_id = rec_ord.item_id
                End If
                If item_id.HasValue Then
                    Dim ord_item = db.ord010_items.Where(Function(p) p.pkey = item_id).FirstOrDefault
                    If ord_item IsNot Nothing Then
                        Dim use_unit = ord_item.use_unit
                        If ord_item.use_qty.HasValue Then
                            retVal.use_unit = use_unit
                            If ord_item.total_use_qty.HasValue Then
                                retVal.total_use_qty = ord_item.total_use_qty
                            Else
                                retVal.total_use_qty = ord_item.qty * ord_item.use_qty
                            End If
                        Else
                            Dim heal_detail_no = ord_item.heal_detail_no
                            Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                            If Not String.IsNullOrEmpty(detail.use_unit) Then
                                retVal.use_unit = detail.use_unit
                            Else
                                retVal.use_unit = detail.unit
                            End If

                            If Not detail.use_qty.HasValue Then
                                detail.use_qty = 1
                            End If
                            retVal.total_use_qty = detail.use_qty * ord_item.qty
                        End If

                        If String.IsNullOrEmpty(retVal.use_unit) Then
                            Dim heal_detail_no = ord_item.heal_detail_no
                            Dim detail = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                            If Not String.IsNullOrEmpty(detail.use_unit) Then
                                retVal.use_unit = detail.use_unit
                            Else
                                retVal.use_unit = detail.unit
                            End If
                            db.SubmitChanges()
                        End If


                    End If
                End If
            End If

            Dim available_use_qty = rec_items.Min(Function(p) p.available_use_qty)
            retVal.available_use_qty = available_use_qty
            Dim used_qty = db.record_items.Where(Function(p) p.record_id = record_id).Sum(Function(p) p.qty)
            If Not used_qty.HasValue Then
                used_qty = 0
            End If
            retVal.used_qty = used_qty

        End Using
        Return retVal
    End Function

    Public Shared Function Load療程記錄項目(record_id As Integer) As List(Of record_item)
        Dim retVal As New List(Of record_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.record_items.Where(Function(p) p.record_id = record_id).OrderByDescending(Function(f) f.record_item_id).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function Load療程記錄訂單項目(record_id As Integer) As List(Of ord010_item)
        Dim retVal As New List(Of ord010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            sb.Append("SELECT itm.*, CONVERT(bit, ISNULL(hu.is_decimal,0)) as use_unit_decimal, ")
            sb.Append(" ISNULL((select sum(sharing_payment) as shared_payment from ord_SharedPayment_Logs ")
            sb.Append(" where item_key = itm.pkey),0) as total_shared_payment ")
            sb.Append(" , roi.record_item_id ")
            sb.Append(" FROM ord010_items itm ")
            sb.Append(" JOIN record_order_item roi ON roi.item_id = itm.pkey ")
            sb.Append(" LEFT JOIN heal_unit hu ON hu.unit = itm.use_unit ")
            sb.Append(" WHERE roi.record_id = {0} ")
            retVal = SQLtoLinqCollection(Of ord010_item)(String.Format(sb.ToString(), record_id))
            For Each item In retVal
                item.shared_payment = item.total_shared_payment
                Dim sale_price As Integer = item.sale_price
                If item.parent_pkey.HasValue Then
                    If Not item.event_sale_price.HasValue Then
                        item.event_sale_price = 0
                    End If
                    sale_price = item.event_sale_price
                End If
                If Not item.total_use_qty.HasValue Then
                    If Not item.use_qty.HasValue Then
                        item.use_qty = 1
                    End If
                    item.total_use_qty = item.qty * item.use_qty
                End If
                item.available_use_qty = item.total_use_qty
                If sale_price > 0 Then
                    Dim available_use_qty As Double = item.total_use_qty * item.shared_payment / sale_price
                    item.available_use_qty = Math.Round(available_use_qty, 1)
                End If
                If Not item.use_unit_decimal Then
                    item.available_use_qty = Math.Floor(item.available_use_qty)
                End If

                item.record_id = record_id
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function Get療程記記單(record_id As Integer, record_item_id As Integer?) As record_item
        Dim RecItem As New record_item
        Using db As New BeautyDCDataContext(ConnStr)
            Dim svrDate = Factory.ServerDateTime
            Dim user_name = CurrentUser.instance.LoginInfo.emp_name
            If Not record_item_id.HasValue Then
                Dim rec = OrderFactory.Load療程記錄表(record_id)
                Dim total_qty = rec.total_use_qty
                Dim total_used_qty = db.record_items.Where(Function(p) p.record_id = record_id).ToList().Sum(Function(p) p.qty)
                Dim available_use_qty = rec.available_use_qty
                Dim balance = Convert.ToDecimal(available_use_qty - total_used_qty)

                RecItem = New record_item
                RecItem.total_hours = 1
                RecItem.total_minutes = 0
                RecItem.doctor_total_hours = 1
                RecItem.doctor_total_minutes = 0
                RecItem.execute_date = svrDate
                'RecItem.execute_time = DateTime.Now.ToString("hh:mm")
                'If CType(DateTime.Now.ToString("HH"), Integer) >= 12 Then
                '    RecItem.time_period = "PM"
                'Else
                '    RecItem.time_period = "AM"
                'End If

                'RecItem.execute_time_end = DateTime.Now.AddHours(1).ToString("hh:mm")
                'If CType(DateTime.Now.AddHours(1).ToString("HH"), Integer) >= 12 Then
                '    RecItem.time_period_end = "PM"
                'Else
                '    RecItem.time_period_end = "AM"
                'End If

                RecItem.execute_time = ""
                RecItem.time_period = ""
                RecItem.execute_time_end = ""
                RecItem.time_period_end = ""

                RecItem.doctor_execute_time_from = RecItem.execute_time
                RecItem.doctor_execute_time_end = RecItem.execute_time_end
                RecItem.doctor_time_period_from = RecItem.time_period
                RecItem.doctor_time_period_end = RecItem.time_period_end

                RecItem.record_id = record_id
                RecItem.create_user = user_name
                RecItem.create_time = svrDate
                RecItem.update_user = user_name
                RecItem.update_date = svrDate
                RecItem.qty = balance
                RecItem.record_state = enuRecordState.Inserted
                'db.record_items.InsertOnSubmit(RecItem)

                'Dim qryR = db.records.Where(Function(p) p.record_id = record_id).FirstOrDefault
                'If qryR IsNot Nothing Then
                '    qryR.update_user = user_name
                '    qryR.update_date = svrDate
                'End If

                'db.SubmitChanges()
            Else
                RecItem = db.record_items.Where(Function(p) p.record_item_id = record_item_id.Value).FirstOrDefault
                'Dim rec = OrderFactory.Load療程記錄表(record_id)
                If String.IsNullOrEmpty(RecItem.execute_time_end) Then
                    Dim StartDate As Date? = RecItem.execute_date
                    Dim StartTime = RecItem.execute_time

                    If StartDate.HasValue Then
                        If Not String.IsNullOrEmpty(StartTime) Then
                            Dim hr = StartTime.Split(":")(0)
                            Dim mn = StartTime.Split(":")(1)
                            Dim StartDateTime As New DateTime(StartDate.Value.Year, StartDate.Value.Month, StartDate.Value.Day, hr, mn, 0)
                            RecItem.execute_time_end = StartDateTime.AddHours(1).ToString("hh:mm")
                            If CType(svrDate.AddHours(1).ToString("HH"), Integer) >= 12 Then
                                RecItem.time_period_end = "PM"
                            Else
                                RecItem.time_period_end = "AM"
                            End If
                        End If
                    End If
                End If

                If String.IsNullOrEmpty(RecItem.doctor_execute_time_from) Then
                    RecItem.doctor_execute_time_from = RecItem.execute_time
                    RecItem.doctor_time_period_from = RecItem.time_period
                End If

                If String.IsNullOrEmpty(RecItem.doctor_execute_time_end) Then
                    RecItem.doctor_execute_time_end = RecItem.execute_time_end
                    RecItem.doctor_time_period_end = RecItem.time_period_end
                End If

                If Not RecItem.doctor_total_hours.HasValue Then
                    RecItem.doctor_total_hours = RecItem.total_hours
                    RecItem.doctor_total_minutes = RecItem.total_minutes
                End If

            End If

        End Using
        Return RecItem
    End Function

    Public Shared Function Delete療程記記單(record_item_id As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim user_name As String = CurrentUser.instance.LoginInfo.emp_name
                Dim svr_date = Factory.ServerDateTime

                Dim qry = db.record_items.Where(Function(p) p.record_item_id = record_item_id).FirstOrDefault
                Dim record_id As Integer?
                If qry IsNot Nothing Then
                    record_id = qry.record_id
                    db.record_items.DeleteOnSubmit(qry)
                End If
                If record_id.HasValue Then
                    Dim qryR = db.records.Where(Function(p) p.record_id = record_id).FirstOrDefault()
                    If qryR IsNot Nothing Then
                        qryR.update_user = user_name
                        qryR.update_date = svr_date
                    End If
                End If
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function GetHealUnit() As List(Of heal_unit)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.heal_units.OrderBy(Function(p) p.unit).ToList()
        End Using
    End Function

    Public Shared Function GetVolumeUnit() As List(Of sys_volume_unit)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.sys_volume_units.OrderBy(Function(p) p.unit).ToList()
        End Using
    End Function

    Public Shared Function UpdateHealUnit(ByVal unitObj As List(Of heal_unit)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In unitObj
                    pkey = item.pkey_unit
                    Dim qry = db.heal_units.Where(Function(p) p.pkey_unit = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.heal_units.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .unit = item.unit
                                .is_decimal = item.is_decimal
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.heal_units.InsertOnSubmit(item)
                        End If
                    End If
                Next
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function UpdateVolumeUnit(ByVal unitObj As List(Of sys_volume_unit)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In unitObj
                    pkey = item.pkey_unit
                    Dim qry = db.sys_volume_units.Where(Function(p) p.pkey_unit = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.sys_volume_units.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .unit = item.unit
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.sys_volume_units.InsertOnSubmit(item)
                        End If
                    End If
                Next
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function UpdateRecordItemProd(sender As record_item, prodList As List(Of record_item_prod)
                                            ) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = Factory.ServerDateTime

            Using db As New BeautyDCDataContext(ConnStr)
                Dim record_item_id As Integer = sender.record_item_id

                'Select Case sender.record_state
                '    Case enuRecordState.Inserted

                '        Dim dcs = Factory.GetDataColumns(ConnStr, "record_item")
                '        'Dim newItem = Factory.CloneProperties(Of record_item)(dcs, sender)
                '        db.record_items.InsertOnSubmit(sender)
                '        db.SubmitChanges()
                '        record_item_id = sender.record_item_id

                '        'rs.Tag = newItem
                '    Case Else
                '        record_item_id = sender.record_item_id
                '        Dim qry = db.record_items.Where(Function(p) p.record_item_id = record_item_id).FirstOrDefault()
                '        If qry IsNot Nothing Then
                '            With qry
                '                .update_date = svrDate
                '                .update_user = CurrentUser.instance.LoginInfo.emp_name

                '                .execute_date = sender.execute_date
                '                .execute_time = sender.execute_time
                '                .time_period = sender.time_period
                '                .execute_time_end = sender.execute_time_end
                '                .time_period_end = sender.time_period_end

                '                .doctor_execute_time_from = sender.doctor_execute_time_from
                '                .doctor_time_period_from = sender.doctor_time_period_from
                '                .doctor_execute_time_end = sender.doctor_execute_time_end
                '                .doctor_time_period_end = sender.doctor_time_period_end


                '                .total_hours = sender.total_hours
                '                .total_minutes = sender.total_minutes
                '                .doctor_total_hours = sender.doctor_total_hours
                '                .doctor_total_minutes = sender.doctor_total_minutes

                '                .qty = sender.qty

                '                .comment = sender.comment
                '                .doctor_bonus_perc = sender.doctor_bonus_perc
                '                .doctor_bonus_unit = sender.doctor_bonus_unit
                '                .doctor_bonus_part = sender.doctor_bonus_part
                '                .doctor_bonus_single = sender.doctor_bonus_single

                '                .doctor_perc = sender.doctor_perc
                '                .doctor_unit = sender.doctor_unit
                '                .doctor_unit_volume = sender.doctor_unit_volume
                '                .doctor_count_part = sender.doctor_count_part
                '                .doctor_count_single = sender.doctor_count_single
                '                .anesthesia_cost = sender.anesthesia_cost
                '                .exam_fee = sender.exam_fee

                '                .doctor_actual_qty = sender.doctor_actual_qty
                '                .doctor_actual_unit = sender.doctor_actual_unit
                '            End With
                '        Else
                '            db.record_items.InsertOnSubmit(sender)
                '        End If
                'End Select
                'sender.record_state = enuRecordState.None

                Dim PR = Treatment.instance.GetProdRecords
                For Each item In prodList
                    Dim pkey = item.pkey
                    Dim prod_name As String = item.prod_name
                    Dim prod_spec As String = item.prod_spec
                    Dim prod_unit As String = item.prod_unit

                    If Not item.record_item_id.HasValue Then
                        item.record_item_id = record_item_id
                    End If

                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qryOld = db.record_item_prods.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qryOld IsNot Nothing Then
                                db.record_item_prods.DeleteOnSubmit(qryOld)
                                db.SubmitChanges()
                            End If
                        Case BaseBeauty.enuRecordState.Inserted
                            If item.record_item_id.HasValue Then
                                Dim qry = PR.Where(Function(p) p.prod_name = prod_name _
                                                   AndAlso p.prod_spec = prod_spec _
                                                   AndAlso p.prod_unit = prod_unit).FirstOrDefault
                                If qry IsNot Nothing Then
                                    item.unit_price = qry.unit_price
                                End If
                                db.record_item_prods.InsertOnSubmit(item)
                                db.SubmitChanges()
                                item.RecordState = BaseBeauty.enuRecordState.None
                            End If

                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = PR.Where(Function(p) p.prod_name = prod_name _
                                                   AndAlso p.prod_spec = prod_spec _
                                                   AndAlso p.prod_unit = prod_unit).FirstOrDefault
                            If qry IsNot Nothing Then
                                item.unit_price = qry.unit_price
                            End If

                            Dim qryOld = db.record_item_prods.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qryOld IsNot Nothing Then
                                qryOld.qty = item.qty
                                qryOld.unit_price = item.unit_price
                                db.SubmitChanges()
                            End If

                            item.RecordState = BaseBeauty.enuRecordState.None
                    End Select
                Next

                Dim delItems = prodList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
                For Each item In delItems
                    prodList.Remove(item)
                Next
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function UpdateRecordItem(sender As record_item _
                                            , doctorList As List(Of record_item_doctor) _
                                            , nurseList As List(Of record_item_nurse) _
                                            , practitionerList As List(Of record_item_practitioner) _
                                            , anesthetistList As List(Of record_item_anesthetist) _
                                            , practitionerServices As List(Of record_item_practitioner_service) _
                                            , prodList As List(Of record_item_prod)
                                            ) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim record_item_id As Integer
        Dim svrDate = Factory.ServerDateTime
        Try
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Select Case sender.record_state
                Case enuRecordState.Inserted

                    Dim dcs = Factory.GetDataColumns(ConnStr, "record_item")
                    Dim newItem = Factory.CloneProperties(Of record_item)(dcs, sender)
                    db.record_items.InsertOnSubmit(newItem)
                    db.SubmitChanges()
                    record_item_id = newItem.record_item_id
                    rs.Tag = newItem
                Case Else
                    record_item_id = sender.record_item_id
                    Dim qry = db.record_items.Where(Function(p) p.record_item_id = record_item_id).FirstOrDefault()
                    If qry IsNot Nothing Then
                        With qry
                            .update_date = svrDate
                            .update_user = CurrentUser.instance.LoginInfo.emp_name

                            .execute_date = sender.execute_date
                            .execute_time = sender.execute_time
                            .time_period = sender.time_period
                            .execute_time_end = sender.execute_time_end
                            .time_period_end = sender.time_period_end

                            .doctor_execute_time_from = sender.doctor_execute_time_from
                            .doctor_time_period_from = sender.doctor_time_period_from
                            .doctor_execute_time_end = sender.doctor_execute_time_end
                            .doctor_time_period_end = sender.doctor_time_period_end


                            .total_hours = sender.total_hours
                            .total_minutes = sender.total_minutes
                            .doctor_total_hours = sender.doctor_total_hours
                            .doctor_total_minutes = sender.doctor_total_minutes

                            .anesth_execute_time_from = sender.anesth_execute_time_from
                            .anesth_time_period_from = sender.anesth_time_period_from
                            .anesth_execute_time_end = sender.anesth_execute_time_end
                            .anesth_time_period_end = sender.anesth_time_period_end
                            .anesth_total_hours = sender.anesth_total_hours
                            .anesth_total_minutes = sender.anesth_total_minutes


                            .qty = sender.qty

                            .comment = sender.comment
                            .doctor_bonus_perc = sender.doctor_bonus_perc
                            .doctor_bonus_unit = sender.doctor_bonus_unit
                            .doctor_bonus_part = sender.doctor_bonus_part
                            .doctor_bonus_single = sender.doctor_bonus_single

                            .doctor_perc = sender.doctor_perc
                            .doctor_unit = sender.doctor_unit
                            .doctor_unit_volume = sender.doctor_unit_volume
                            .doctor_count_part = sender.doctor_count_part
                            .doctor_count_single = sender.doctor_count_single
                            .anesthesia_cost = sender.anesthesia_cost
                            .exam_fee = sender.exam_fee

                            .doctor_actual_qty = sender.doctor_actual_qty
                            .doctor_actual_unit = sender.doctor_actual_unit
                        End With
                    Else
                        db.record_items.InsertOnSubmit(sender)
                    End If
            End Select

            For Each item In doctorList
                Dim item_id = item.doctor_item_id
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qryOld = db.record_item_doctors.Where(Function(p) p.doctor_item_id = item_id).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.record_item_doctors.DeleteOnSubmit(qryOld)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Inserted
                        item.record_item_id = record_item_id
                        db.record_item_doctors.InsertOnSubmit(item)
                End Select
            Next
            For Each item In nurseList
                Dim item_id = item.nurse_item_id
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qryOld = db.record_item_nurses.Where(Function(p) p.nurse_item_id = item_id).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.record_item_nurses.DeleteOnSubmit(qryOld)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Inserted
                        item.record_item_id = record_item_id
                        db.record_item_nurses.InsertOnSubmit(item)
                End Select
            Next
            For Each item In practitionerList
                Dim item_id = item.practitioner_item_id
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qryOld = db.record_item_practitioners.Where(Function(p) p.practitioner_item_id = item_id).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.record_item_practitioners.DeleteOnSubmit(qryOld)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Inserted
                        item.record_item_id = record_item_id
                        db.record_item_practitioners.InsertOnSubmit(item)
                End Select
            Next
            For Each item In anesthetistList
                Dim item_id = item.anesthetist_item_id
                item.record_item_id = record_item_id
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qryOld = db.record_item_anesthetists.Where(Function(p) p.anesthetist_item_id = item_id).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.record_item_anesthetists.DeleteOnSubmit(qryOld)
                        End If
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qryOld = db.record_item_anesthetists.Where(Function(p) p.anesthetist_item_id = item_id).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.record_item_anesthetists.DeleteOnSubmit(qryOld)
                            db.SubmitChanges()
                        End If
                        db.record_item_anesthetists.InsertOnSubmit(item)
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qryOld = db.record_item_anesthetists.Where(Function(p) p.anesthetist_item_id = item_id).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            qryOld.cost = item.cost
                        Else
                            db.record_item_anesthetists.InsertOnSubmit(item)
                        End If
                End Select
            Next
            db.SubmitChanges()

            Dim PR = Treatment.instance.GetProdRecords
            For Each item In prodList
                Dim pkey = item.pkey
                Dim prod_name As String = item.prod_name
                Dim prod_spec As String = item.prod_spec
                Dim prod_unit As String = item.prod_unit

                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qryOld = db.record_item_prods.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.record_item_prods.DeleteOnSubmit(qryOld)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = PR.Where(Function(p) p.prod_name = prod_name _
                                               AndAlso p.prod_spec = prod_spec _
                                               AndAlso p.prod_unit = prod_unit).FirstOrDefault
                        If qry IsNot Nothing Then
                            item.unit_price = qry.unit_price
                        End If
                        item.record_item_id = record_item_id
                        db.record_item_prods.InsertOnSubmit(item)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = PR.Where(Function(p) p.prod_name = prod_name _
                                               AndAlso p.prod_spec = prod_spec _
                                               AndAlso p.prod_unit = prod_unit).FirstOrDefault
                        If qry IsNot Nothing Then
                            item.unit_price = qry.unit_price
                        End If

                        Dim qryOld = db.record_item_prods.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            qryOld.qty = item.qty
                            qryOld.unit_price = item.unit_price
                            db.SubmitChanges()
                        End If
                End Select
            Next

            Dim PS = Treatment.instance.GetPractitionerServices
            For Each item In practitionerServices
                Dim pkey = item.pkey
                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qryOld = db.record_item_practitioner_services.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.record_item_practitioner_services.DeleteOnSubmit(qryOld)
                            db.SubmitChanges()
                        End If
                    Case BaseBeauty.enuRecordState.Inserted
                        item.record_item_id = record_item_id
                        Dim qry = PS.Where(Function(p) p.service_name = item.service_name).FirstOrDefault
                        If qry IsNot Nothing Then
                            item.unit_price = qry.unit_price
                        End If

                        db.record_item_practitioner_services.InsertOnSubmit(item)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = PS.Where(Function(p) p.service_name = item.service_name).FirstOrDefault
                        If qry IsNot Nothing Then
                            item.unit_price = qry.unit_price
                        End If

                        Dim qryOld = db.record_item_practitioner_services.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            qryOld.qty = item.qty
                            qryOld.unit_price = item.unit_price
                            qryOld.position = item.position
                            qryOld.position_id = item.position_id
                            db.SubmitChanges()
                        End If
                End Select
            Next

            db.SubmitChanges()

            db.Transaction.Commit()

            Dim delItems = doctorList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
            For Each item In delItems
                doctorList.Remove(item)
            Next
            For Each item In doctorList
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            Dim delNurseItems = nurseList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
            For Each item In delNurseItems
                nurseList.Remove(item)
            Next
            For Each item In nurseList
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            Dim delPractitionerItems = practitionerList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
            For Each item In delPractitionerItems
                practitionerList.Remove(item)
            Next
            For Each item In practitionerList
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            Dim delAnesthetistItems = anesthetistList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
            For Each item In delAnesthetistItems
                anesthetistList.Remove(item)
            Next
            For Each item In anesthetistList
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            Dim delProdItems = prodList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
            For Each item In delProdItems
                prodList.Remove(item)
            Next
            For Each item In prodList
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            Dim delPractitionerServices = practitionerServices.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
            For Each item In delPractitionerServices
                practitionerServices.Remove(item)
            Next
            For Each item In practitionerServices
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            rs.IsSuccess = True
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If db IsNot Nothing Then
                If db.Connection.State = ConnectionState.Open Then
                    db.Connection.Close()
                End If
                db.Dispose()
            End If
        End Try

        Return rs
    End Function

    Public Shared Function GetRecordItemDoctors(record_item_id As Integer) As List(Of record_item_doctor)
        Dim retVal As New List(Of record_item_doctor)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.record_item_doctors.Where(Function(p) p.record_item_id = record_item_id).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function GetRecordItemNurses(record_item_id As Integer) As List(Of record_item_nurse)
        Dim retVal As New List(Of record_item_nurse)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.record_item_nurses.Where(Function(p) p.record_item_id = record_item_id).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function GetRecordItemPractitioners(record_item_id As Integer) As List(Of record_item_practitioner)
        Dim retVal As New List(Of record_item_practitioner)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.record_item_practitioners.Where(Function(p) p.record_item_id = record_item_id).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function GetRecordItemAnesthetists(record_item_id As Integer) As List(Of record_item_anesthetist)
        Dim retVal As New List(Of record_item_anesthetist)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.record_item_anesthetists.Where(Function(p) p.record_item_id = record_item_id).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function GetRecordItemProdList(record_item_id As Integer) As List(Of record_item_prod)
        Dim retVal As New List(Of record_item_prod)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT p.pkey, p.record_item_id ")
            sb.Append(" , COALESCE(r.prod_no,p.prod_no) As prod_no ")
            sb.Append(" , COALESCE(r.prod_name, p.prod_name) As prod_name ")
            sb.Append(" , COALESCE(r.prod_spec,p.prod_spec) As prod_spec ")
            sb.Append(" , p.qty ")
            sb.Append(" , COALESCE(r.prod_unit, p.prod_unit) As prod_unit ")
            sb.Append(" , COALESCE(r.unit_price,p.unit_price) As unit_price ")
            sb.Append(" , p.pkey_prod_record ")
            sb.Append(" , (SELECT COUNT(*) FROM record_item_prod_ord_item WHERE pkey_record_item_prod = p.pkey) as linked_item_count")
            sb.Append(" FROM record_item_prod p ")
            sb.Append(" LEFT JOIN prod_record r ON r.pkey = p.pkey_prod_record ")
            sb.Append(String.Format(" WHERE p.record_item_id = {0} ", record_item_id))

            retVal = SQLtoLinqCollection(Of record_item_prod)(sb.ToString())
            'retVal = db.ExecuteQuery(Of record_item_prod)(sb.ToString(), record_item_id).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function GetRecordItemPractitionerServices(record_item_id As Integer) As List(Of record_item_practitioner_service)
        Dim retVal As New List(Of record_item_practitioner_service)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            sb.Append(" SELECT rps.pkey ")
            sb.Append(" , rps.record_item_id ")
            sb.Append(" , COALESCE(ps.service_name, rps.service_name) As service_name ")
            sb.Append(" , COALESCE(ps.unit,rps.unit) As unit ")
            sb.Append(" , rps.qty ")
            sb.Append(" , COALESCE(ps.unit_price, rps.unit_price) As unit_price ")
            sb.Append(" , rps.pkey_practitioner_service ")
            sb.Append(" , rps.position_id ")
            sb.Append(" , sp.position ")
            sb.Append(" FROM record_item_practitioner_service rps ")
            sb.Append(" LEFT JOIN sec_position sp ON sp.position_id = rps.position_id ")
            sb.Append(" LEFT JOIN practitioner_service ps ON ps.pkey = rps.pkey_practitioner_service ")
            sb.Append(String.Format(" WHERE rps.record_item_id = {0} ", record_item_id))
            retVal = SQLtoLinqCollection(Of record_item_practitioner_service)(sb.ToString()).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateSummaryReferralAmount(yr As Integer, mon As Integer, saleList As List(Of sp_getComm_SummSaleResult), lst As List(Of comm_transfer_amount), enableSummReferral As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Dim qryOrd = db.comm_transfer_orders.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
            If qryOrd.Count > 0 Then
                db.comm_transfer_orders.DeleteAllOnSubmit(qryOrd)
                db.SubmitChanges()
            End If

            Dim tranOrders As New List(Of comm_transfer_order)
            For Each item In saleList
                Dim newOrd As New comm_transfer_order
                tranOrders.Add(newOrd)
                With newOrd
                    .yr = yr
                    .mon = mon
                    .order_num = item.order_num
                    .payment_date = item.payment_date
                    .payment = item.payment
                    .emp_id = item.referral_id
                    .emp_name = item.referral_name
                    .amount = item.referral_amount_update
                    .create_date = svrDate
                    .create_user = CurrentUser.instance.LoginInfo.emp_name
                End With
            Next
            db.comm_transfer_orders.InsertAllOnSubmit(tranOrders)
            db.SubmitChanges()

            Dim qryMonth = db.comm_transfer_months.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault
            If qryMonth IsNot Nothing Then
                qryMonth.enabled = enableSummReferral
            Else
                qryMonth = New comm_transfer_month
                qryMonth.yr = yr
                qryMonth.mon = mon
                qryMonth.enabled = enableSummReferral
                qryMonth.create_date = svrDate
                qryMonth.create_name = CurrentUser.instance.LoginInfo.emp_name
                db.comm_transfer_months.InsertOnSubmit(qryMonth)
            End If
            db.SubmitChanges()

            Dim qry = db.comm_transfer_amounts.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
            If qry.Count > 0 Then
                db.comm_transfer_amounts.DeleteAllOnSubmit(qry)
                db.SubmitChanges()
            End If

            db.comm_transfer_amounts.InsertAllOnSubmit(lst)
            db.SubmitChanges()

            db.Transaction.Commit()
            rs.IsSuccess = True

        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Dispose()
        End Try
        Return rs
    End Function

    Public Shared Function UpdateCommTransferOrders(yr As Integer, mon As Integer, saleList As List(Of comm_transfer_order)) As ReturnStatus
        Dim rs As New ReturnStatus

        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Dim qryOrd = db.comm_transfer_orders.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
            If qryOrd.Count > 0 Then
                db.comm_transfer_orders.DeleteAllOnSubmit(qryOrd)
                db.SubmitChanges()
            End If

            db.comm_transfer_orders.InsertAllOnSubmit(saleList)
            db.SubmitChanges()

            db.Transaction.Commit()
            rs.IsSuccess = True

        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Dispose()
        End Try
        Return rs
    End Function

    Shared Function ConvertExecuteTime(exec_date As Date, exec_time As String) As Date
        Dim intYr = exec_date.Year
        Dim intMn = exec_date.Month
        Dim intD = exec_date.Day
        Dim arr = exec_time.Split(":")
        Dim intHr As Integer = arr(0)
        Dim intMin As Integer = arr(1)
        If intMin < 15 Then
            intMin = 0
        ElseIf intMin >= 15 AndAlso intMin < 45 Then
            intMin = 30
        ElseIf intMin >= 45 Then
            intMin = 0
            If intHr >= 23 Then
                Dim exec_date1 = exec_date.AddDays(1)
                intYr = exec_date1.Year
                intMn = exec_date1.Month
                intD = exec_date1.Day
                intHr = 0
            Else
                intHr += 1
            End If
        End If
        Dim retVal = New Date(intYr, intMn, intD, intHr, intMin, 0)
        Return retVal
    End Function

    Shared Function GetExecuteHours(execute_date As Date, time_start As String, time_end As String) As Double
        Dim retVal As Double
        Dim session_start As Date
        Dim session_end As Date
        Dim total_minutes As Double
        Try
            session_start = ConvertExecuteTime(execute_date, time_start)
            session_end = ConvertExecuteTime(execute_date, time_end)
            total_minutes = session_end.Subtract(session_start).TotalMinutes
            retVal = total_minutes / 60
        Catch ex As Exception
            Throw ex
        End Try

        Return retVal
    End Function

    Shared Function GetStat_NurseHour(yr As Integer, mon As Integer, Optional is_review As Boolean? = Nothing) As List(Of sp_Stat_NurseHourResult)
        Dim retVal As New List(Of sp_Stat_NurseHourResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_NurseHour(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed.HasValue AndAlso p.is_reviewed.Value = is_review.Value).ToList()
            End If
        End Using
        For Each item In retVal
            Dim exec_date As Date? = Nothing
            Dim time_start As String = ""
            Dim time_end As String = ""
            Try
                exec_date = item.execute_date
                time_start = item.execute_time
                time_end = item.execute_time_end

                If String.IsNullOrEmpty(time_start) OrElse String.IsNullOrEmpty(time_end) Then
                    item.service_hours = 0
                Else
                    If exec_date.HasValue Then
                        item.service_hours = GetExecuteHours(exec_date.Value, time_start, time_end)
                    Else
                        item.service_hours = 0
                    End If

                End If
            Catch ex As Exception
                Throw ex
            End Try
        Next
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetState_NurseService(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_Stat_NurseServiceResult)
        Dim retVal As New List(Of sp_Stat_NurseServiceResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_NurseService(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using

        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetState_PractitionerService(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_Stat_PractitionerServiceResult)
        Dim retVal As New List(Of sp_Stat_PractitionerServiceResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_PractitionerService(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetDoctorCommissions(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_doctor_commissionResult)
        Dim retVal As New List(Of sp_doctor_commissionResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_doctor_commission(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetDoctorOrderItem(yr As Integer, mon As Integer) As List(Of sp_doctor_Record_OrderItem_TempResult)
        Dim retVal As New List(Of sp_doctor_Record_OrderItem_TempResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sql As String = String.Format("exec sp_doctor_Record_OrderItem {0},{1}", yr, mon)
            retVal = SQLtoLinqCollection(Of sp_doctor_Record_OrderItem_TempResult)(sql, ConnStr, 120).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetDoctorCommTable() As List(Of comm_operate_config)
        Dim retVal As New List(Of comm_operate_config)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_operate_configs.Where(Function(p) p.position_id = 1).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetDoctorCreditCostTable(order_num As String) As List(Of sp_doctor_credit_costResult)
        Dim retVal As New List(Of sp_doctor_credit_costResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_doctor_credit_cost(order_num).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetState_Operation(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_Stat_OperationResult)
        Dim retVal As New List(Of sp_Stat_OperationResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_Operation(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetRedoStat(yr As Integer?, mon As Integer?, doctor_id As String) As List(Of sp_RedoStatResult)
        Dim retVal As New List(Of sp_RedoStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_RedoStat(yr, mon, doctor_id).ToList()
        End Using
        Return retVal.OrderBy(Function(p) p.ord_date).ToList()
    End Function

    Shared Function GetState_Laser(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_Stat_LaserResult)
        Dim retVal As New List(Of sp_Stat_LaserResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_Laser(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetState_RockBath(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_Stat_RockBathResult)
        Dim retVal As New List(Of sp_Stat_RockBathResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_RockBath(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetState_Prod(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_Stat_ProdResult)
        Dim retVal As New List(Of sp_Stat_ProdResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_Prod(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetStat_BonusSharedPayment(yr As Integer, mon As Integer) As List(Of sp_Stat_BonusSharedPaymentResult)
        Dim retVal As New List(Of sp_Stat_BonusSharedPaymentResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_BonusSharedPayment(yr, mon).ToList()
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetState_AnesthesiaCost(yr As Integer, mon As Integer) As List(Of sp_Stat_AnesthsiaResult)
        Dim retVal As New List(Of sp_Stat_AnesthsiaResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_Anesthsia(yr, mon).ToList()
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetAnesthesiaCostProcess(yr As Integer, mon As Integer) As List(Of sp_AnesthsiaCostProcessResult)
        Dim retVal As New List(Of sp_AnesthsiaCostProcessResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_AnesthsiaCostProcess(yr, mon).ToList()
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function UpdateAnesthesiaCostProcess(sender As sp_AnesthsiaCostProcessResult) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey = sender.anesthetist_item_id
                If pkey.HasValue Then
                    Dim qry = db.record_item_anesthetists.FirstOrDefault(Function(f) f.anesthetist_item_id = pkey)
                    If qry IsNot Nothing Then
                        qry.adj_cost = sender.adj_cost
                        qry.is_adjusted = sender.is_adjusted
                        qry.adj_user = sender.adj_user
                        qry.adj_date = sender.adj_date
                        db.SubmitChanges()
                    End If
                End If

            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Shared Sub UpdateCompanySummaryAnesthesia(yr As Integer, mon As Integer)
        Dim retVal As New List(Of sp_CompanySummaryAnesthsiaResult)
        Dim userName As String = CurrentUser.instance.LoginInfo.emp_name
        Using db As New BeautyDCDataContext(ConnStr)
            db.sp_CompanySummaryAnesthsia(yr, mon, userName)
        End Using
    End Sub

    Public Shared Sub UpdateeCommpanySummarySurgery(reportYear As Integer, reportMonth As Integer)
        Dim lst = GeteCommpanySummarySurgery(reportYear, reportMonth)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.CompanySummarySurgeries.Where(Function(p) p.ReportYear = reportYear AndAlso p.ReportMonth = reportMonth).ToList()
            If qry.Count > 0 Then
                db.CompanySummarySurgeries.DeleteAllOnSubmit(qry)
                db.SubmitChanges()
            End If
            db.CompanySummarySurgeries.InsertAllOnSubmit(lst)
            db.SubmitChanges()
        End Using
    End Sub

    Public Shared Function GeteCommpanySummarySurgery(reportYear As Integer, reportMonth As Integer) As List(Of CompanySummarySurgery)
        Dim summaryList As New List(Of CompanySummarySurgery)
        Dim BonusRate As Double = 0.004
        Dim Bonus As Integer = 0
        Dim NurseBoardList As New List(Of comm_NurseBoard)
        Dim BoardWeighList As New List(Of comm_NurseBoardWeigh)
        Dim BonusList As New List(Of sp_Stat_BonusSharedPaymentResult)
        Dim anesthesiaList As New List(Of sp_Stat_AnesthsiaResult)
        Dim NurseHours As List(Of sp_Stat_NurseHourResult)

        NurseBoardList = CommFactory.GetNurseBoardList()
        BoardWeighList = CommFactory.GetNurseBoardWeighList()
        BonusList = OrderFactory.GetStat_BonusSharedPayment(reportYear, reportMonth)
        anesthesiaList = OrderFactory.GetState_AnesthesiaCost(reportYear, reportMonth)
        NurseHours = OrderFactory.GetStat_NurseHour(reportYear, reportMonth)

        Dim sharedPayment1 As Integer = BonusList.Sum(Function(p) p.shared_payment).Value
        Dim aneCost1 As Integer = anesthesiaList.Sum(Function(p) p.anesthesia_cost).Value
        Dim PerfAmt1 As Integer = sharedPayment1 - aneCost1

        Bonus = Math.Round(PerfAmt1 * BonusRate, 0)

        Dim nurses = NurseHours.Select(Function(p) p.nurse_id).Distinct().ToList()
        Dim clinicWeighRate As Double = 0
        Dim clinicTotalServiceHours = NurseHours.Sum(Function(p) p.service_hours)

        '所有權重總時數
        Dim totalWeighHour As Double = 0
        For i As Integer = 0 To nurses.Count - 1
            Dim nurseID As String = nurses(i)
            Dim nurseName As String = ""
            Dim lst1 = NurseHours.Where(Function(p) p.nurse_id = nurseID).ToList()
            nurseName = lst1.FirstOrDefault.nurse_name

            Dim summ As New CompanySummarySurgery
            summaryList.Add(summ)
            summ.Pkey = Guid.NewGuid
            summ.ReportYear = reportYear
            summ.ReportMonth = reportMonth
            summ.EmpID = nurseID
            summ.EmpName = nurseName
            summ.CreateDate = Date.Now()
            summ.CreateUser = CurrentUser.instance.LoginInfo.emp_name

            Dim hours1 = NurseHours.Where(Function(p) p.nurse_id = nurseID).OrderBy(Function(p) p.execute_date).ToList
            Dim nurseTotalServiceHours1 = hours1.Sum(Function(p) p.service_hours)

            summ.ServiceHours = nurseTotalServiceHours1

            Dim totalBonus As Integer = 0
            Dim weighRate As Double = 0
            Dim totalNurseWeighRate As Double = 0

            Dim totalBoardMonths As Integer = 0
            Dim bonusDate As Date = New Date(reportYear, reportMonth, 1).AddMonths(1).AddDays(-1)
            Dim serviceHours As Double = nurseTotalServiceHours1

            Dim nurseBoard = NurseBoardList.FirstOrDefault(Function(p) p.EmpID = nurseID)
            If nurseBoard IsNot Nothing Then
                totalBoardMonths = GetBoardTotalMonths(bonusDate, nurseBoard.BoardYear, nurseBoard.BoardMonth)
            End If

            summ.BoardMonths = totalBoardMonths

            Dim nurseWeighRate As Double = 0
            Dim bWeighRate = BoardWeighList.Where(Function(p) p.WeighOperator = "未達" AndAlso totalBoardMonths < p.BoardYear).OrderBy(Function(p) p.BoardYear).FirstOrDefault
            If bWeighRate IsNot Nothing Then
                nurseWeighRate = bWeighRate.WeighRate
            Else
                bWeighRate = BoardWeighList.Where(Function(p) p.WeighOperator = "超過" AndAlso totalBoardMonths >= p.BoardYear).OrderBy(Function(p) p.BoardYear).FirstOrDefault
                If bWeighRate IsNot Nothing Then
                    nurseWeighRate = bWeighRate.WeighRate
                End If
            End If
            summ.WeighRate = nurseWeighRate
            totalNurseWeighRate = totalNurseWeighRate + nurseWeighRate

            '累加權重總時數
            totalWeighHour = totalWeighHour + nurseTotalServiceHours1 * nurseWeighRate
        Next

        For Each summ In summaryList
            Dim nurseServiceHour As Double = summ.ServiceHours
            Dim nurseWeighRate = summ.WeighRate
            Dim nurseWeighHour = nurseServiceHour * nurseWeighRate

            Dim nurseBonus As Integer = 0
            If totalWeighHour > 0 Then
                nurseBonus = Bonus * (nurseWeighHour / totalWeighHour)
            End If
            summ.Bonus = nurseBonus

            If Not nurseWeighRate.HasValue Then
                nurseWeighRate = 0
            End If
            Dim comment As String = ""
            comment = String.Format("{4} = {0} x ({3} x {1}) / {2}",
                                                              Bonus.ToString("#,##0"),
                                                              nurseWeighRate.Value.ToString("#,##0.0#"),
                                                              totalWeighHour.ToString("#,##0.0#"),
                                                              nurseServiceHour.ToString("#,##0.0#"),
                                                              nurseBonus.ToString("#,##0"))

            summ.Memo = comment
        Next

        Return summaryList
    End Function

    Shared Function GetBoardTotalMonths(svrDate As DateTime, boardYear As Integer, boardMonth As Integer) As Integer
        Dim totalMonths As Integer = 0

        If boardYear = svrDate.Year Then
            totalMonths = svrDate.Month - boardMonth
        Else
            totalMonths = svrDate.Month - 1
            totalMonths = totalMonths + (svrDate.Year - boardYear - 1) * 12 + (12 - boardMonth + 1)

        End If
        Return totalMonths
    End Function


    Shared Function GetState_ExamFee(yr As Integer, mon As Integer) As List(Of sp_Stat_ExamFeeResult)
        Dim retVal As New List(Of sp_Stat_ExamFeeResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_ExamFee(yr, mon).ToList()
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function GetState_Minor(yr As Integer, mon As Integer, is_review As Boolean?) As List(Of sp_Stat_MinorResult)
        Dim retVal As New List(Of sp_Stat_MinorResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_Stat_Minor(yr, mon).ToList()
            If is_review.HasValue Then
                retVal = retVal.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
            End If
        End Using
        Return retVal.OrderBy(Function(p) p.execute_date).ToList()
    End Function

    Shared Function Get療程項目一致性檢查(date_from As Date, date_end As Date, create_name As String) As List(Of sp_record_validationResult)
        Dim retVal As New List(Of sp_record_validationResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 90
            retVal = db.sp_record_validation(date_from, date_end, create_name).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetRecordExceptionNames() As List(Of record_exception_name)
        Dim retVal As New List(Of record_exception_name)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.record_exception_names.Where(Function(p) p.is_enabled).ToList
        End Using

        Return retVal
    End Function

    Public Shared Function GetRecordExceptionItems(Optional except_name As String = "") As List(Of record_exception_item)
        Dim retVal As New List(Of record_exception_item)

        Dim sb As New StringBuilder
        sb.Append(" SELECT itm.*, n.except_descr FROM record_exception_item itm ")
        sb.Append(" JOIN record_exception_name n ON n.except_name = itm.except_name ")

        If Not String.IsNullOrEmpty(except_name) Then
            sb.Append(String.Format(" WHERE itm.except_name = '{0}' ", except_name))
        End If

        retVal = SQLtoLinqCollection(Of record_exception_item)(sb.ToString())
        Return retVal
    End Function

    Public Shared Function UpdateRecordExceptionItems(lst As List(Of record_exception_item)) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            db.record_exception_items.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim pkey = item.pkey
                            Dim qry = db.record_exception_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.record_exception_items.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()
                Dim delItems = lst.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
                For Each item In delItems
                    lst.Remove(item)
                Next
                For Each item In lst
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next
            End Using
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try


        Return rs
    End Function

    Public Shared Function GetOrdersForApp(cust_id As String, emp_id As String, start_date As Date) As List(Of String)
        Dim retVal As New List(Of String)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010s.Where(Function(p) p.cust_id = cust_id AndAlso p.create_id = emp_id AndAlso p.create_date >= start_date).Select(Function(p) p.order_num).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function ImportReviewFilter(lst As List(Of ReviewFilterImport)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim bKey = lst.FirstOrDefault.Bkey
            Using db As New BeautyDCDataContext(ConnStr)
                db.ReviewFilterImports.InsertAllOnSubmit(lst)
                db.SubmitChanges()
                Dim retVal = db.sp_ImportReviewFilter(bKey).ToList()
                rs.Tag = retVal.OrderBy(Function(p) p.RowNum).ToList()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function UpdateReviewFilter(bKey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim sb As New StringBuilder()
        Try
            Dim batchNo As String = ""
            Dim userName As String = CurrentUser.instance.LoginInfo.emp_name
            sb.Append(" INSERT INTO ReviewFilter ")
            sb.Append(" SELECT NewId() Pkey, PaymentDate, OrderNum, Amount, CustName, ")
            sb.Append(" {0} BatchNo, {1} UserName, GetDate() ImportDate  ")
            sb.Append(" FROM ReviewFilterImport rf ")
            sb.Append(" WHERE NOT EXISTS(SELECT * FROM ReviewFilter ")
            sb.Append(" WHERE PaymentDate = rf.PaymentDate ")
            sb.Append(" AND OrderNum = rf.OrderNum ")
            sb.Append(" And Amount = rf.Amount) ")
            sb.Append(" AND Bkey = {0} ")

            Dim totalImported As Integer
            Dim totalAdded As Integer = 0
            Dim totalExisted As Integer = 0
            Using db As New BeautyDCDataContext(ConnStr)
                db.ExecuteCommand(sb.ToString(), bKey, userName)
                totalImported = db.ReviewFilterImports.Where(Function(p) p.Bkey = bKey).Count
                totalAdded = db.ReviewFilters.Where(Function(p) p.Bkey = bKey).Count
                totalExisted = totalImported - totalAdded
            End Using
            rs.IsSuccess = True
            Dim msg As String = String.Format("共匯入 {0}筆 資料" & vbCrLf & "{1}筆 新增/ {2}筆 己存在", totalImported, totalAdded, totalExisted)
            rs.Tag = msg
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function GetReviewFilters(orderNum As String, importDate As String) As List(Of ReviewFilter)
        Dim retVal As New List(Of ReviewFilter)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            'sb.Append(" SELECT * FROM ReviewFilter ")
            sb.Append(" SELECT RF.*, p.create_date As PayDate, p.order_num FROM ReviewFilter RF ")
            sb.Append(" LEFT JOIn ord010_payment p ON p.order_num LIKE '%' + RF.OrderNum ")
            sb.Append(" AND RIGHT(CONVERT(varchar, create_date,112),4) = RF.PaymentDate ")
            sb.Append(" AND p.payment_type = 'CASH' ")
            sb.Append(" AND p.amount = RF.Amount ")

            sb.Append(" WHERE 1=1 ")
            If Not String.IsNullOrEmpty(orderNum) Then
                sb.Append(String.Format(" AND RF.OrderNum like '%{0}%' ", orderNum))
            Else
                If Not String.IsNullOrEmpty(importDate) Then
                    sb.Append(String.Format(" AND LEFT(CONVERT(varchar,ImportDate,112),6) = '{0}' ", importDate))
                End If
            End If
            retVal = Factory.SQLtoLinqCollection(Of ReviewFilter)(sb.ToString())
        End Using
        Return retVal
    End Function

    Public Shared Function GetReviewFilterException() As List(Of ReviewFilterException)
        Dim retVal As New List(Of ReviewFilterException)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            sb.Append(" SELECT RF.*, p.create_date As PayDate, p.order_num FROM ReviewFilterException RF ")
            sb.Append(" LEFT JOIN ord010_payment p ON p.order_num LIKE '%' + RF.OrderNum ")
            sb.Append(" AND RIGHT(CONVERT(varchar, create_date,112),4) = RF.PaymentDate ")
            sb.Append(" AND p.payment_type = 'CASH' ")
            sb.Append(" AND p.amount = RF.Amount ")

            sb.Append(" WHERE 1=1 ")

            retVal = Factory.SQLtoLinqCollection(Of ReviewFilterException)(sb.ToString())
        End Using
        Return retVal
    End Function

    Public Shared Function DeleteReviewFilters(lst As List(Of Guid)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim delItems = db.ReviewFilters.Where(Function(p) lst.Contains(p.Pkey)).ToList()
                If delItems.Count > 0 Then
                    db.ReviewFilters.DeleteAllOnSubmit(delItems)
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

    Public Shared Function Get己刪除收款項目(searchType As String,
                                      yr As Integer?,
                                      mon As Integer?,
                                      orderNum As String) As List(Of sp_DelPaySearchResult)
        Dim lst As New List(Of sp_DelPaySearchResult)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                lst = db.sp_DelPaySearch(searchType, yr, mon, orderNum).ToList
            End Using
        Catch ex As Exception
            Throw New Exception("Get己刪除收款項目(): " & ex.Message)
        End Try

        Return lst
    End Function

    Public Shared Function RestoreDelPay(lst As List(Of zzOrd010PaymentSelect), moveToException As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkeySelect As Guid? = Nothing
                If lst IsNot Nothing Then
                    pkeySelect = Guid.NewGuid
                    For Each item In lst
                        item.PkeySelect = pkeySelect
                    Next
                    db.zzOrd010PaymentSelects.InsertAllOnSubmit(lst)
                    db.SubmitChanges()
                End If

                db.sp_RestoreOrderPay(pkeySelect, moveToException)
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function ExecDelPay() As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.sp_FilterOrderPay()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function DeleteReviewFilterException(lst As List(Of Guid)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ReviewFilterExceptions.Where(Function(p) lst.Contains(p.Pkey)).ToList
                db.ReviewFilterExceptions.DeleteAllOnSubmit(qry)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try


        Return rs
    End Function

    Public Shared Function ApplySelectedException(lst As List(Of zzReviewFilterExceptionSelect), moveBackFilter As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkeySelect As Guid = Guid.NewGuid()
                For Each item In lst
                    item.PkeySelect = pkeySelect
                Next

                db.zzReviewFilterExceptionSelects.InsertAllOnSubmit(lst)
                db.SubmitChanges()

                db.sp_FilterOrderPayException(pkeySelect, moveBackFilter)
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs

    End Function

    Public Shared Function GetLowerBasePriceOrderList(yr As Integer, mon As Integer) As List(Of v_SalePriceLowerBase)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.v_SalePriceLowerBases.Where(Function(p) p.create_date.Year = yr AndAlso p.create_date.Month = mon AndAlso p.payable_amount < p.base_price).ToList()
            Return retVal
        End Using
    End Function

    Shared Function Get未手術訂單檢視(period As Integer, masterNo As String, itemNo As String, empID As String) As List(Of sp_GetOpNotStartedReviewResult)
        Dim retVal As New List(Of sp_GetOpNotStartedReviewResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 90
            retVal = db.sp_GetOpNotStartedReview(period, masterNo, itemNo, empID).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function ValidateRefundItems(itemList As List(Of ord010_item), paymentList As List(Of ord010_payment)) As ReturnStatus
        Dim retval As New ReturnStatus With {.IsSuccess = True}

        Dim payment = paymentList.Where(Function(p) p.record_state <> enuRecordState.Deleted).ToList()
        Dim totalPayment = payment.Sum(Function(p) p.amount)
        Dim refundItems = payment.Where(Function(p) p.payment_type = "REFUND").ToList()
        If refundItems.Count > 0 Then
            Dim refundAmount As Integer = refundItems.Sum(Function(p) p.amount)
            Dim totalUsedCredit As Integer = 0

            For Each item In itemList
                Dim sharedPayment = item.shared_payment
                Dim available_use_qty = item.available_use_qty
                Dim therapy_used_qty = item.therapy_used_qty
                Dim therapy_balance = item.therapy_balance
                If available_use_qty > 0 Then
                    totalUsedCredit = totalUsedCredit + (sharedPayment * therapy_used_qty / available_use_qty)
                End If
            Next
            If totalPayment < totalUsedCredit Then
                If Not CurrentUser.instance.LoginInfo.HasPosition("會計") AndAlso
                        Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                    retval.IsSuccess = False
                    retval.message = "退款金額大過目前訂單可退款金額" & vbCrLf & "請洽會計室協助退款項"
                End If
            End If

        End If


        Return retval
    End Function

    Public Shared Function Get委託訂單List(orderNum As String, custID As String, orderDate As Boolean, Optional dateFrom As Date? = Nothing, Optional dateEnd As Date? = Nothing) As List(Of ord010)
        Dim ret As New List(Of ord010)
        Try
            Dim sb As New StringBuilder()
            sb.Append(" SELECT * FROM ord010 ")
            sb.Append(" WHERE 1=1 ")
            sb.Append(" AND ISNULL(TransferOut, 0) = 1 ")
            If Not String.IsNullOrEmpty(orderNum) Then
                sb.Append(String.Format(" AND order_num = '{0}' ", orderNum))
            End If
            If Not String.IsNullOrEmpty(custID) Then
                sb.Append(String.Format(" AND cust_id = '{0}' ", custID))
            End If
            If orderDate = True Then
                sb.Append(String.Format(" AND CONVERT(date,create_date) BETWEEN '{0}' AND '{1}' ", dateFrom.Value.ToString("MM/dd/yyyy"), dateEnd.Value.ToString("MM/dd/yyyy")))
            End If

            Using db As New BeautyDCDataContext(ConnStr)
                ret = db.ExecuteQuery(Of ord010)(sb.ToString()).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return ret
    End Function

    Public Shared Function UpdateOrderTransferStatusList(orderNum As String, isTransferred As Boolean) As ReturnStatus
        Dim ret As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.ord010s.FirstOrDefault(Function(p) p.order_num = orderNum)
                If qry IsNot Nothing Then
                    qry.is_transferred = isTransferred
                End If
                db.SubmitChanges()
            End Using

            ret.IsSuccess = True
        Catch ex As Exception
            ret.IsSuccess = False
            ret.message = ex.Message
        End Try
        Return ret
    End Function

    Shared Function Check是否已收款(order_num As String) As Boolean
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.ord010_payments.Where(Function(p) Not p.payment_type.Contains("AGENCY") AndAlso
                                                   p.order_num = order_num).ToList
            If lst.Count > 0 Then
                Return True
            Else
                Return False
            End If
        End Using
    End Function
    Shared Function GetConsultItems(yr As Integer, mon As Integer) As List(Of CustomerDailyInqueryItem)
        Dim retVal As New List(Of CustomerDailyInqueryItem)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.appointmentBs.Where(Function(p) p.StartDateTime.Value.Year = yr AndAlso p.StartDateTime.Value.Month = mon AndAlso p.event_name = "新客諮詢").Select(Function(p) p.event_descr).Distinct()
            For Each item In lst
                Dim eventDescr = item
                'If String.IsNullOrEmpty(eventDescr) Then
                '    eventDescr = "其他"
                'End If
                Dim ins As New CustomerDailyInqueryItem
                ins.ItemName = eventDescr
                ins.SortBy = 0
                retVal.Add(ins)
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetOnlineEditors() As List(Of AppointmentOnlineEditor)
        Dim retVal As List(Of AppointmentOnlineEditor)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.AppointmentOnlineEditors.ToList()
        End Using
        Return retVal
    End Function

    Shared Function IsOnlineEditor(emp_id As String) As Boolean
        Dim retVal As Boolean
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.AppointmentOnlineEditors.Where(Function(f) f.EmpId = emp_id).Any
        End Using
        Return retVal
    End Function


End Class
