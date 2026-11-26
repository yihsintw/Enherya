Imports BeautyBase.Factory
Imports BeautyBase
Imports BeautyDAL
Imports System.Text

Public Class InvFactory
    Shared _instance As InvFactory
    Shared Function instance() As InvFactory
        If _instance Is Nothing Then
            _instance = New InvFactory
        End If
        Return _instance
    End Function
    Public Shared Function GetAuditClosedDate() As List(Of inv_closed_date)
        Using db As New BeautyDCDataContext(ConnStr)
            Return (From dte In db.inv_closed_dates Order By dte.closed_date Descending Select dte).ToList
        End Using
    End Function

    'Public Shared Function GetClosedDate(pkey_closed_date As Guid) As inv_closed_date
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        Dim retVal = db.inv_closed_dates.Where(Function(p) p.pkey_closed_date = pkey_closed_date).FirstOrDefault
    '        Return retVal
    '    End Using
    'End Function

    Public Shared Function GetClosedDate(yr As Integer, mon As Integer) As inv_closed_date
        Dim retVal As inv_closed_date = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            'Dim sb As New StringBuilder
            'sb.Append(" SELECT * FROM ( ")
            'sb.Append(" SELECT A.* FROM inv_closed_date A ")
            'sb.Append(" JOIN ( ")
            'sb.Append(" select YEAR(closed_date) yr, MONTH(closed_date) mon, MAX(closed_date) as closed_date  ")
            'sb.Append(" from inv_closed_date ")
            'sb.Append(" GROUP BY YEAR(closed_date), MONTH(closed_date)) B ON YEAR(A.closed_date) = B.yr AND MONTH(A.closed_date) = B.mon AND A.closed_date = B.closed_date ")
            'sb.Append(" ) T ")
            'sb.Append(String.Format(" WHERE YEAR(closed_date) = {0} AND MONTH(closed_date) = {1} ", yr, mon))
            retVal = db.inv_closed_dates.Where(Function(p) p.yr = yr AndAlso p.mon = mon).OrderByDescending(Function(p) p.closed_date).FirstOrDefault
            'Dim lst = SQLtoLinqCollection(Of inv_closed_date)(sb.ToString())
            'If lst.Count > 0 Then
            '    retVal = lst(0)
            'End If
            Return retVal
        End Using
    End Function


    Public Shared Function GetInvList(ByVal pkey As Guid) As List(Of sp_get_inv_listResult)
        Dim retVal As List(Of sp_get_inv_listResult)
        Using db As New BeautyDCDataContext(ConnStr)
            If pkey = Guid.Empty Then
                retVal = db.sp_get_inv_list(Nothing).ToList()
            Else
                retVal = db.sp_get_inv_list(pkey).ToList()
            End If
        End Using

        'Dim comp As New Comparison(Of sp_get_inv_listResult)(AddressOf prodComp)
        'retVal.Sort(comp)
        Return retVal.OrderBy(Function(p) p.prod_no).OrderByDescending(Function(p) p.prod_no.Length).ToList
    End Function

    Public Shared Function GetInvList_v1(yr As Integer, mon As Integer) As List(Of sp_get_inv_list_v1Result)
        Dim retVal As List(Of sp_get_inv_list_v1Result)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_get_inv_list_v1(yr, mon).ToList
        End Using
        Return retVal.OrderBy(Function(p) p.prod_no).OrderByDescending(Function(p) p.prod_no.Length).ToList
    End Function

    Public Shared Function Get庫存盤點更新清單(yr As Integer, mon As Integer) As List(Of sp_get_inv_updatelistResult)
        Dim retVal As List(Of sp_get_inv_updatelistResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_get_inv_updatelist(yr, mon).ToList()
        End Using

        Return retVal.OrderBy(Function(p) p.prod_no).OrderByDescending(Function(p) p.prod_no.Length).ToList
    End Function

    Public Shared Function GetInvList(ByVal yr As Integer, mon As Integer) As List(Of sp_get_inv_list_newResult)
        Dim retVal As New List(Of sp_get_inv_list_newResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_get_inv_list_new(yr, mon).ToList()
        End Using

        Return retVal.OrderBy(Function(p) p.prod_no).ToList
    End Function

    Shared Function ComparisonProdSorting(ByVal x As sp_get_inv_retrievingResult, ByVal y As sp_get_inv_retrievingResult) As Boolean
        Dim xNo As String, yNo As String
        If x.prod_no.Split("-").Count > 1 Then
            xNo = x.prod_no.Split("-")(0).PadLeft(20, "0")
        Else
            xNo = x.prod_no.PadLeft(20, "0")
        End If

        If y.prod_no.Split("-").Count > 1 Then
            yNo = y.prod_no.Split("-")(0).PadLeft(20, "0")
        Else
            yNo = y.prod_no.PadLeft(20, "0")
        End If
        Return IIf(x.prod_no.Length <> y.prod_no.Length, x.prod_no.Length > y.prod_no.Length, xNo < yNo)
    End Function

    Shared Function prodComp(ByVal x As sp_get_inv_listResult, ByVal y As sp_get_inv_listResult) As Boolean
        Dim xNo As String, yNo As String
        If x.prod_no.Split("-").Count > 1 Then
            xNo = x.prod_no.Split("-")(0).PadLeft(20, "0")
        Else
            xNo = x.prod_no.PadLeft(20, "0")
        End If

        If y.prod_no.Split("-").Count > 1 Then
            yNo = y.prod_no.Split("-")(0).PadLeft(20, "0")
        Else
            yNo = y.prod_no.PadLeft(20, "0")
        End If
        If xNo = yNo Then
            If x.prod_no.Split("-").Count > 1 AndAlso y.prod_no.Split("-").Count > 1 Then
                xNo = x.prod_no.Split("-")(1).PadLeft(20, "0")
                yNo = y.prod_no.Split("-")(1).PadLeft(20, "0")
                Return xNo < yNo
            End If
            Return xNo < yNo
        Else
            Return xNo < yNo
        End If
    End Function

    Public Shared Function GetInvRetrieving(Optional ByVal prod_no As String = Nothing) As List(Of sp_get_inv_retrievingResult)
        Dim retVal As List(Of sp_get_inv_retrievingResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_get_inv_retrieving(prod_no).ToList()

            Dim comp As New Comparison(Of sp_get_inv_retrievingResult)(AddressOf ComparisonProdSorting)
            retVal.Sort(comp)
        End Using
        Return retVal
    End Function

    Public Shared Function GetSaleItems() As List(Of BeautyDAL.prod010)
        Dim retVal As New List(Of BeautyDAL.prod010)
        Dim sb As New StringBuilder
        sb.Append(" SELECT r.item_name as root_name, scat.prod_sub_cat,p.* FROM prod010 p ")
        sb.Append(" LEFT JOIN prod_sub_category scat ON scat.pkey_sub_cat = p.pkey_sub_cat ")
        sb.Append(" LEFT JOIN item_root r ON r.pkey_root = p.pkey_root ")
        sb.Append(" WHERE ISNULL(p.sale_item, 0) = 1 ")
        sb.Append(" AND ISNULL(p.is_deleted,0) = 0  ")
        sb.Append(" Order By p.prod_no  ")
        retVal = SQLtoLinqCollection(Of prod010)(sb.ToString())

        Return retVal '.OrderBy(Function(p) p.prod_no)
    End Function

    Public Shared Function GetProdSaleStat(ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_get_prod_sale_statResult)
        Dim retVal As List(Of sp_get_prod_sale_statResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_get_prod_sale_stat(yr, mn).ToList()
        End Using

        Dim comp As New Comparison(Of sp_get_prod_sale_statResult)(AddressOf prodSaleComp)
        retVal.Sort(comp)

        Return retVal
    End Function

    Shared Function prodSaleComp(ByVal x As sp_get_prod_sale_statResult, ByVal y As sp_get_prod_sale_statResult) As Boolean
        Dim xNo As String, yNo As String
        If x.prod_no.Split("-").Count > 1 Then
            xNo = x.prod_no.Split("-")(0).PadLeft(20, "0")
        Else
            xNo = x.prod_no.PadLeft(20, "0")
        End If

        If y.prod_no.Split("-").Count > 1 Then
            yNo = y.prod_no.Split("-")(0).PadLeft(20, "0")
        Else
            yNo = y.prod_no.PadLeft(20, "0")
        End If
        If xNo.Length = yNo.Length Then
            Return xNo < yNo
        Else
            Return xNo.Length > yNo.Length
        End If
    End Function

    Public Shared Function CreateClosedDate(ByVal pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim invClosdDate As New inv_closed_date
                invClosdDate.pkey_closed_date = pkey
                invClosdDate.closed_date = svrDate
                db.inv_closed_dates.InsertOnSubmit(invClosdDate)
                db.SubmitChanges()
                rs.message = invClosdDate.closed_date
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function InsertInv_Closed(ByVal lst As List(Of inv_closed)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.inv_closeds.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function DeleteClosedDate(ByVal pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryItems = db.inv_closeds.Where(Function(p) p.pkey_closed_date = pkey).ToList
                If qryItems.Count > 0 Then
                    db.inv_closeds.DeleteAllOnSubmit(qryItems)
                    db.SubmitChanges()
                End If
                Dim qry = db.inv_closed_dates.Where(Function(p) p.pkey_closed_date = pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    db.inv_closed_dates.DeleteOnSubmit(qry)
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
    ''' 領料
    ''' </summary>
    ''' <param name="inv"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function RetrieveItems(ByVal inv As Inv010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.Inv010s.InsertOnSubmit(inv)
                db.SubmitChanges()
            End Using

            Dim svrDate = Factory.ServerDateTime
            Dim yr = svrDate.Year
            Dim mon = svrDate.Month

            RemoveExpiredQty(yr, mon, inv.prod_no, inv.qty, "非訂單領貨")
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function AddSharedItems(ByVal inv As inv_shared_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.inv_shared_items.InsertOnSubmit(inv)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function DeleteInv010(pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryPublic = db.inv_shared_items.Where(Function(p) p.pkey_inv = pkey).ToList
                If qryPublic.Count > 0 Then
                    db.inv_shared_items.DeleteAllOnSubmit(qryPublic)
                End If
                Dim qry = db.Inv010s.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                If qry IsNot Nothing Then
                    db.Inv010s.DeleteOnSubmit(qry)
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

    Public Shared Function DeleteInv010s(lst As List(Of sp_get_inv_claim_detail_082313Result), Optional comment As String = "") As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkeys = lst.Select(Function(p) p.pkey).ToList
                Dim qryPublic = db.inv_shared_items.Where(Function(p) pkeys.Contains(p.pkey_inv)).ToList
                If qryPublic.Count > 0 Then
                    db.inv_shared_items.DeleteAllOnSubmit(qryPublic)
                End If
                Dim qry = db.Inv010s.Where(Function(p) pkeys.Contains(p.pkey)).ToList
                If qry.Count > 0 Then
                    db.Inv010s.DeleteAllOnSubmit(qry)
                End If

                For Each item In lst
                    ReturnExpiredItem(item.prod_no, item.qty, comment)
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

    Public Shared Function DeleteInv010(ByVal inv As Inv010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid = inv.pkey
                Dim qry = db.Inv010s.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    db.Inv010s.DeleteOnSubmit(qry)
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
    ''' 取得最後結算日
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetLastClosedDate() As Object
        Using db As New BeautyDCDataContext(ConnStr)
            If (From inv In db.inv_closed_dates Select inv.closed_date).Count > 0 Then
                Return (From inv In db.inv_closed_dates Select inv.closed_date).Max
            Else
                Return Nothing
            End If
        End Using
    End Function

    ''' <summary>
    ''' '依產品代碼取得收貨明細
    ''' </summary>
    ''' <param name="prod_no"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetReceivingDetailSinceLastClosed(ByVal prod_no As String, yr As Integer, mon As Integer) As List(Of sp_get_inv_receiving_detail_082313Result)
        Dim retVal As List(Of sp_get_inv_receiving_detail_082313Result)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_get_inv_receiving_detail_082313(prod_no, yr, mon).ToList
        End Using
        Return retVal
    End Function

    Public Shared Function GetClaimDetailSinceLastClosed(ByVal prod_no As String, yr As Integer, mon As Integer) As List(Of sp_get_inv_claim_detail_082313Result)
        Dim retVal As List(Of sp_get_inv_claim_detail_082313Result)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_get_inv_claim_detail_082313(prod_no, yr, mon).ToList
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 取得公用產品明細
    ''' </summary>
    ''' <param name="prod_no"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetSharedDetail(ByVal prod_no As String) As List(Of inv_shared_item)
        Dim retVal As List(Of inv_shared_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.inv_shared_items.Where(Function(p) p.prod_no = prod_no AndAlso p.is_closed = False).ToList
            Dim create_id As String
            For Each item In retVal
                create_id = item.create_id
                If Not String.IsNullOrEmpty(create_id) Then
                    Dim qryEmp = db.empp010s.Where(Function(p) p.emp_id = create_id).FirstOrDefault
                    If qryEmp IsNot Nothing Then
                        item.create_name = qryEmp.emp_name
                    End If
                End If
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateSharedQty(ByVal invObj As inv_shared_item) As ReturnStatus
        Dim prod_no As String = invObj.prod_no
        Dim intQty As Integer = invObj.qty
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.inv_shared_items.Where(Function(p) p.prod_no = prod_no AndAlso p.is_closed = False)
                If qry.Count > 0 Then
                    For Each item In qry
                        item.is_closed = True
                        item.closed_date = svrDate
                        item.closed_id = CurrentUser.instance.LoginInfo.emp_id
                    Next
                    db.SubmitChanges()
                    If intQty > 0 Then
                        db.inv_shared_items.InsertOnSubmit(invObj)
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

    Public Shared Function AddInvOrderClaim(sender As inv_orderclaim, Optional comment As String = "") As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = ServerDateTime()

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.Connection.Open()
                db.Transaction = db.Connection.BeginTransaction

                db.inv_orderclaims.InsertOnSubmit(sender)
                db.SubmitChanges()

                Dim NewInv As New Inv010
                With sender
                    NewInv.pkey = Guid.NewGuid
                    NewInv.claim_no = sender.claim_no
                    NewInv.prod_no = .prod_no
                    NewInv.prod_name = .prod_name
                    NewInv.prod_unit = .prod_unit
                    NewInv.status = "R"
                    NewInv.order_num = .order_num
                    NewInv.pkey_orditem = .pkey_orditem
                    NewInv.qty = .qty_claim
                    NewInv.create_date = svrDate
                    NewInv.create_id = .claim_id
                    db.Inv010s.InsertOnSubmit(NewInv)
                End With
                db.SubmitChanges()
                db.Transaction.Commit()
                db.Connection.Close()
            End Using

            Dim yr = svrDate.Year
            Dim mon = svrDate.Month
            RemoveExpiredQty(yr, mon, sender.prod_no, sender.qty_claim, comment)
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function AddInv010(sender As Inv010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.Inv010s.InsertOnSubmit(sender)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message

        End Try
        Return rs
    End Function

    Public Shared Function GetInvOrdClaimItems(order_num As String, pkey_orditem As Guid, prod_no As String) As List(Of Inv010)
        Dim retVal As New List(Of Inv010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT inv.*, emp.emp_name as create_name FROM inv010 inv ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = inv.create_id ")
            sb.Append(String.Format(" WHERE order_num = '{0}' ", order_num))
            sb.Append(" AND status = 'R' ")
            sb.Append(String.Format(" AND 1 = CASE WHEN pkey_orditem IS NOT NULL AND pkey_orditem = '{0}' THEN 1 ", pkey_orditem.ToString()))
            sb.Append(String.Format(" WHEN pkey_orditem IS NULL AND prod_no = '{0}' THEN 1 ELSE 0 END ", prod_no))

            retVal = SQLtoLinqCollection(Of Inv010)(sb.ToString())

            Return retVal
        End Using
    End Function

    Public Shared Function DeleteInvOrderClaimItem(claim_no As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.inv_orderclaims.Where(Function(p) p.claim_no = claim_no).FirstOrDefault
                If qry IsNot Nothing Then
                    db.inv_orderclaims.DeleteOnSubmit(qry)
                End If
                Dim qryInv = db.Inv010s.Where(Function(p) p.claim_no = claim_no).ToList
                If qryInv.Count > 0 Then
                    db.Inv010s.DeleteAllOnSubmit(qryInv)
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

    Public Shared Function DeleteInv010ForOrderClaimItem(pkey As Guid, Optional comment As String = "") As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryInv = db.Inv010s.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If qryInv IsNot Nothing Then
                    If qryInv.claim_no.HasValue Then
                        Dim claim_no = qryInv.claim_no
                        Dim qryClaim = db.inv_orderclaims.Where(Function(p) p.claim_no = claim_no).FirstOrDefault()
                        If qryClaim IsNot Nothing Then
                            db.inv_orderclaims.DeleteOnSubmit(qryClaim)
                        End If
                    End If
                    db.Inv010s.DeleteOnSubmit(qryInv)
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

    Public Shared Function GetInvOrderClaimList(OrderNum As String, CustName As String, ClaimName As String, ProdNo As String, ProdName As String) As List(Of sp_get_inv_orderclaimResult)
        Dim retVal As New List(Of sp_get_inv_orderclaimResult)
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.sp_get_inv_orderclaim(OrderNum, CustName, ClaimName, ProdNo, ProdName).ToList
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return retVal.OrderByDescending(Function(p) p.claim_date).ToList
    End Function

    Public Shared Function Get調貨確認單(form_type As String, status As String) As List(Of inv_coord_sheet)
        Dim retVal As New List(Of inv_coord_sheet)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT a.*, b.company_name as FromCompanyName, c.company_name as ToCompanyName FROM inv_coord_sheet a ")
            sb.Append(" LEFT JOIN company_branch b ON b.company_id = a.from_company_id ")
            sb.Append(" LEFT JOIN company_branch c ON c.company_id = a.to_company_id ")
            sb.Append(" WHERE 1=1 ")

            Select Case form_type
                Case "SHIP"
                    sb.Append(" AND sheet_type = 'SHIP' ")
                Case "REC"
                    sb.Append(" AND sheet_type = 'REC' ")
            End Select

            If Not String.IsNullOrEmpty(status) Then
                Select Case status
                    Case "U"
                        sb.Append(" AND ISNULL(is_completed,0) = 0 ")
                    Case "C"
                        sb.Append(" AND ISNULL(is_completed,0) = 1 ")
                End Select
            End If
            retVal = SQLtoLinqCollection(Of inv_coord_sheet)(sb.ToString())
        End Using
        Return retVal
    End Function

    Shared Function Get調貨明細(pkey_coord As Integer) As List(Of inv_coord_sheet_item)
        Dim retVal As New List(Of inv_coord_sheet_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" select a.*, b.prod_name As ProdName, b.prod_spec As ProdSpec, b.prod_unit As ProdUnit from inv_coord_sheet_item a ")
            sb.Append(" LEFT JOIN prod010 b ON b.prod_no = a.prod_no ")
            sb.Append(String.Format(" WHERE a.pkey_coord = '{0}' ", pkey_coord))
            retVal = SQLtoLinqCollection(Of inv_coord_sheet_item)(sb.ToString())
            Return retVal
        End Using
    End Function

    Public Shared Function GetInvClosedDate(yr As Integer, mon As Integer) As BeautyDAL.inv_closed_date
        Dim retVal As BeautyDAL.inv_closed_date
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.inv_closed_dates.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault
            Return retVal
        End Using
    End Function

    Public Shared Function GetInvClosedDate(pkey_closed_date As Guid) As BeautyDAL.inv_closed_date
        Dim retVal As BeautyDAL.inv_closed_date
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.inv_closed_dates.Where(Function(p) p.pkey_closed_date = pkey_closed_date).FirstOrDefault
            Return retVal
        End Using
    End Function

    Public Shared Function Get月結月份() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT top 10 * FROM ( ")
            sb.Append(" SELECT A.pkey_closed_date, YEAR(A.closed_date) yr, MONTH(A.closed_date) mon, A.closed_date FROM inv_closed_date A ")
            sb.Append(" JOIN ( ")
            sb.Append(" select YEAR(closed_date) yr, MONTH(closed_date) mon, MAX(closed_date) as closed_date  ")
            sb.Append(" from inv_closed_date ")
            sb.Append(" WHERE closed_date IS NOT NULL ")
            sb.Append(" GROUP BY YEAR(closed_date), MONTH(closed_date)) B ON YEAR(A.closed_date) = B.yr AND MONTH(A.closed_date) = B.mon AND A.closed_date = B.closed_date ")
            sb.Append(" ) T ")
            sb.Append(" ORDER BY yr desc, mon desc ")

            Dim lst = SQLtoLinqCollection(Of inv_closed_date)(sb.ToString()).ToList
            For Each item In lst
                Dim obj = New LookupString With {.code = String.Format("{0}{1}", item.yr, item.mon.ToString().PadLeft(2, "0")), .descr = String.Format("{0} 年 {1} 月", item.yr, item.mon.Value.ToString().PadLeft(2, "0"))}
                obj.Tag = item
                retVal.Add(obj)
            Next

            Dim svrDate As Date = ServerDateTime()
            retVal.Insert(0, New LookupString With {.descr = String.Format("{0} 年 {1} 月", svrDate.Year, svrDate.Month.ToString().PadLeft(2, "0")), .code = svrDate.ToString("yyyyMM")})
        End Using
        Return retVal
    End Function

    Public Shared Function Update庫存暫存數量(yr As Integer, mon As Integer, lst As List(Of sp_get_inv_updatelistResult)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryClosedDate = db.inv_closed_dates.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault
                If qryClosedDate IsNot Nothing Then
                    qryClosedDate.tempsave_date = svrDate
                Else
                    qryClosedDate = New inv_closed_date
                    qryClosedDate.pkey_closed_date = Guid.NewGuid

                    qryClosedDate.tempsave_date = svrDate
                    qryClosedDate.update_date = qryClosedDate.tempsave_date
                    qryClosedDate.yr = yr
                    qryClosedDate.mon = mon
                    db.inv_closed_dates.InsertOnSubmit(qryClosedDate)
                End If

                Dim qryOld = db.inv_closed_audits.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                If qryOld.Count > 0 Then
                    db.inv_closed_audits.DeleteAllOnSubmit(qryOld)
                End If
                For Each item In lst
                    Dim newObj As New inv_closed_audit
                    newObj.pkey = Guid.NewGuid
                    newObj.yr = yr
                    newObj.mon = mon
                    newObj.prod_no = item.prod_no
                    newObj.prod_name = item.prod_name
                    newObj.qty_temp = item.real_stock
                    db.inv_closed_audits.InsertOnSubmit(newObj)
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

    Shared Function UpdateInvClosedRealQty(yr As Integer, mon As Integer, lst As List(Of sp_get_inv_updatelistResult), AuditDate As Date) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim closedDate As Nullable(Of Date) = Nothing
                Dim qryClosedDate = db.inv_closed_dates.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault
                Dim pkey_closed_date As Nullable(Of Guid)

                If qryClosedDate IsNot Nothing Then
                    If qryClosedDate.closed_date.HasValue Then
                        closedDate = qryClosedDate.closed_date
                    End If
                    pkey_closed_date = qryClosedDate.pkey_closed_date

                    qryClosedDate.audit_date = AuditDate
                    qryClosedDate.update_date = svrDate
                    qryClosedDate.audit_user = CurrentUser.instance.LoginInfo.emp_id
                Else
                    Dim newInvClosedDate As New inv_closed_date
                    newInvClosedDate.pkey_closed_date = Guid.NewGuid
                    newInvClosedDate.yr = yr
                    newInvClosedDate.mon = mon
                    newInvClosedDate.audit_date = AuditDate
                    newInvClosedDate.audit_user = CurrentUser.instance.LoginInfo.emp_id
                    newInvClosedDate.update_date = svrDate
                    db.inv_closed_dates.InsertOnSubmit(newInvClosedDate)
                End If

                Dim sb As New StringBuilder

                Dim qry = db.inv_closeds.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                Dim prod_no As String = ""
                For Each item In lst
                    If closedDate.HasValue Then
                        prod_no = item.prod_no
                        Dim real_qty As Integer = 0
                        If Not item.real_stock.HasValue Then
                            item.real_stock = 0
                        End If

                        If AuditDate < closedDate Then
                            sb.Clear()
                            sb.Append(" SELECT * FROM inv010 ")
                            sb.Append(" WHERE prod_no = {0} ")
                            sb.Append(" AND CONVERT(date,create_date) > {1} ")
                            sb.Append(" AND CONVERT(date, create_date) <= {2} ")
                            Dim qryInv = db.ExecuteQuery(Of Inv010)(sb.ToString(), prod_no, AuditDate, closedDate).ToList()
                            Dim BiasQty As Integer = 0

                            For Each Inv In qryInv
                                Select Case Inv.status
                                    Case "A"
                                        BiasQty = BiasQty + Inv.qty
                                    Case "R"
                                        BiasQty = BiasQty - Inv.qty
                                End Select
                            Next

                            item.real_stock = item.real_stock + BiasQty
                        ElseIf AuditDate > closedDate Then
                            'Dim qryInv = db.Inv010s.Where(Function(p) prod_no = prod_no AndAlso p.create_date.Date > closedDate AndAlso p.create_date.Date <= AuditDate).ToList()
                            sb.Clear()
                            sb.Append(" SELECT * FROM inv010 ")
                            sb.Append(" WHERE prod_no = {0} ")
                            sb.Append(" AND CONVERT(date,create_date) > {1} ")
                            sb.Append(" AND CONVERT(date, create_date) <= {2} ")
                            Dim qryInv = db.ExecuteQuery(Of Inv010)(sb.ToString(), prod_no, closedDate, AuditDate).ToList()

                            Dim BiasQty As Integer = 0
                            For Each Inv In qryInv
                                Select Case Inv.status
                                    Case "A"
                                        BiasQty = BiasQty - Inv.qty
                                    Case "R"
                                        BiasQty = BiasQty + Inv.qty
                                End Select
                            Next

                            If item.real_stock.HasValue Then
                                item.real_stock = item.real_stock + BiasQty
                            Else
                                item.real_stock = item.qty_instock
                            End If
                        End If

                        Dim qryProd = qry.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
                        If qryProd IsNot Nothing Then
                            If item.real_stock.HasValue Then
                                qryProd.real_stock = item.real_stock
                            End If
                        Else
                            Dim newInvClosed As New inv_closed
                            newInvClosed.pkey = Guid.NewGuid
                            newInvClosed.pkey_closed_date = pkey_closed_date
                            newInvClosed.yr = yr
                            newInvClosed.mon = mon
                            newInvClosed.prod_no = item.prod_no
                            newInvClosed.prod_name = item.prod_name
                            newInvClosed.prod_spec = item.prod_spec
                            newInvClosed.prod_unit = item.prod_unit
                            newInvClosed.qty_closed = item.qty_closed
                            newInvClosed.qty_add = item.qty_add
                            newInvClosed.qty_remove = item.qty_remove
                            newInvClosed.qty_instock = item.qty_instock
                            If item.real_stock.HasValue Then
                                newInvClosed.real_stock = item.real_stock
                            End If
                            db.inv_closeds.InsertOnSubmit(newInvClosed)
                        End If
                    End If

                    Dim qryAud = db.inv_closed_audits.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.prod_no = item.prod_no).FirstOrDefault()
                    If qryAud IsNot Nothing Then
                        qryAud.qty_audit = item.real_stock
                    Else
                        Dim newAud As New inv_closed_audit
                        newAud.pkey = Guid.NewGuid
                        newAud.yr = yr
                        newAud.mon = mon
                        newAud.prod_no = item.prod_no
                        newAud.prod_name = item.prod_name
                        newAud.qty_audit = item.real_stock
                        db.inv_closed_audits.InsertOnSubmit(newAud)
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

    Function 確認調貨數量(sender As inv_coord_sheet) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim svrDate = Factory.ServerDateTime
        Try
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Dim pkey = sender.pkey
            Dim timeiPkeyCoord As Integer
            Dim qry = db.inv_coord_sheets.Where(Function(p) p.pkey = pkey).FirstOrDefault
            Dim comp = Factory.GetCompanyProfile()
            Dim companyId As Integer = comp.store_id
            Dim strComment As String = ""
            Dim invCoordExpireds As List(Of inv_coord_expired) = Nothing

            If qry IsNot Nothing Then
                timeiPkeyCoord = qry.timei_pkey_coord
                '確認收/出貨
                qry.is_completed = True
                qry.completed_date = svrDate
                Select Case qry.sheet_type
                    Case "REC"
                        qry.delivery_date = svrDate
                        Select Case sender.from_company_id
                            Case 1
                                strComment = "調貨: 台北"
                            Case 2
                                strComment = "調貨: 高雄"
                            Case 3
                                strComment = "調貨: 台南"
                            Case 101
                                strComment = "調貨: 媛緹美"
                        End Select
                        invCoordExpireds = GetExpiredList_Coord(pkey)
                    Case "SHIP"
                        qry.shipping_date = svrDate

                        Select Case sender.to_company_id
                            Case 1
                                strComment = "調貨: 台北"
                            Case 2
                                strComment = "調貨: 高雄"
                            Case 3
                                strComment = "調貨: 台南"
                            Case 101
                                strComment = "調貨: 媛緹美"
                        End Select
                End Select
                qry.update_date = svrDate
                qry.update_name = CurrentUser.instance.LoginInfo.emp_name

                '加入庫存中
                Dim itemList = InvFactory.instance.Getinv_coord_sheet_items(pkey)
                For Each item In itemList
                    If Not item.unit_price.HasValue Then
                        item.unit_price = 0
                    End If
                    Dim unitPrice As Integer = item.unit_price
                    Dim qty As Integer = item.qty
                    Dim pkeyItem = item.pkey
                    Dim qryInv = db.Inv010s.Where(Function(p) p.pkey_coord_item = pkeyItem).FirstOrDefault
                    Dim pkeyInv As Guid = Nothing
                    If qryInv Is Nothing Then
                        qryInv = New Inv010
                        db.Inv010s.InsertOnSubmit(qryInv)
                        Select Case sender.sheet_type
                            Case "SHIP"
                                qryInv.status = "R"
                            Case "REC"
                                qryInv.status = "A"
                                qryInv.unit_price = unitPrice
                                qryInv.receiving_cost = unitPrice * qty
                        End Select
                        qryInv.pkey = Guid.NewGuid
                        qryInv.prod_no = item.prod_no
                        qryInv.pkey_coord = sender.pkey
                        qryInv.pkey_coord_item = item.pkey
                        qryInv.create_id = CurrentUser.instance.LoginInfo.emp_id
                        qryInv.create_name = CurrentUser.instance.LoginInfo.emp_name
                    End If
                    qryInv.qty = qty

                    pkeyInv = qryInv.pkey
                    qryInv.create_date = svrDate
                    qryInv.prod_name = item.ProdName
                    qryInv.prod_spec = item.ProdSpec
                    qryInv.prod_unit = item.ProdUnit
                    qryInv.comment = strComment

                    Dim user_name As String = CurrentUser.instance.LoginInfo.emp_name

                    Dim yr As Integer = svrDate.Year
                    Dim mon As Integer = svrDate.Month
                    Dim InvExp = db.inv_expireds.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.prod_no = item.prod_no).ToList()
                    Select Case sender.sheet_type
                        Case "REC"
                            Dim exp_List = invCoordExpireds.Where(Function(p) p.pkey_item = pkeyItem).ToList
                            For Each exp In exp_List
                                Dim InvExpired As New inv010_expired
                                InvExpired.pkey = Guid.NewGuid
                                InvExpired.pkey_inv = pkeyInv
                                InvExpired.yr = exp.yr
                                InvExpired.mon = exp.mon
                                InvExpired.qty = exp.qty
                                InvExpired.prod_no = exp.prod_no
                                InvExpired.prod_name = exp.prod_name
                                InvExpired.comment = strComment
                                db.inv010_expireds.InsertOnSubmit(InvExpired)

                                Dim exp_log As New inv_expired_log
                                exp_log.pkey = Guid.NewGuid
                                db.inv_expired_logs.InsertOnSubmit(exp_log)
                                exp_log.yr = yr
                                exp_log.mon = mon
                                exp_log.prod_no = exp.prod_no
                                exp_log.prod_name = exp.prod_name
                                exp_log.exp_yr = exp.yr
                                exp_log.exp_mon = exp.mon
                                exp_log.qty = exp.qty
                                exp_log.status = "A"
                                exp_log.comment = "調貨:" & item.timei_pkey_coord
                                exp_log.create_user = user_name
                                exp_log.create_date = svrDate

                                Dim qryExp = InvExp.Where(Function(p) p.exp_yr = exp.yr AndAlso p.exp_mon = exp.mon).FirstOrDefault
                                If qryExp IsNot Nothing Then
                                    qryExp.qty = qryExp.qty + exp.qty
                                    qryExp.update_user = user_name
                                    qryExp.update_date = svrDate
                                    qryExp.record_state = enuRecordState.Modified
                                Else
                                    Dim newInvExp As New inv_expired
                                    newInvExp.pkey = Guid.NewGuid
                                    db.inv_expireds.InsertOnSubmit(newInvExp)
                                    newInvExp.yr = yr
                                    newInvExp.mon = mon
                                    newInvExp.prod_no = exp.prod_no
                                    newInvExp.prod_name = exp.prod_name
                                    newInvExp.exp_yr = exp.yr
                                    newInvExp.exp_mon = exp.mon
                                    newInvExp.qty = exp.qty
                                    newInvExp.record_state = enuRecordState.Inserted
                                    newInvExp.update_user = user_name
                                    newInvExp.update_date = svrDate
                                End If
                            Next
                        Case "SHIP"
                            RemoveExpiredQty(yr, mon, item.prod_no, item.qty)
                    End Select
                Next
                db.SubmitChanges()

                '更新回多點系統
                Dim db_T As New TimeiDataClassesDataContext(ConnStr_Timei)
                Dim coord_t = db_T.T_Inv_coords.Where(Function(p) p.pkey = timeiPkeyCoord).FirstOrDefault
                If coord_t IsNot Nothing Then
                    Select Case sender.sheet_type
                        Case "SHIP"
                            coord_t.shipping_date = qry.shipping_date
                            coord_t.shipper = CurrentUser.instance.LoginInfo.emp_name
                        Case "REC"
                            coord_t.delivery_date = qry.delivery_date
                            coord_t.receiver = CurrentUser.instance.LoginInfo.emp_name
                    End Select

                    If coord_t.shipping_date.HasValue AndAlso coord_t.delivery_date.HasValue Then
                        coord_t.is_closed = True
                    Else
                        coord_t.is_closed = False
                    End If

                End If

                db_T.SubmitChanges()
            End If
            db.Transaction.Commit()
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            If db IsNot Nothing Then
                db.Dispose()
                db = Nothing
            End If
        End Try
        Return rs
    End Function

    Shared Function RemoveExpiredQty(yr As Integer, mon As Integer, prod_no As String, qty_remove As Integer, Optional comment As String = "") As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = Factory.ServerDateTime
            Dim user_name As String = CurrentUser.instance.LoginInfo.emp_name
            Using db As New BeautyDCDataContext(ConnStr)
                Dim lst = db.inv_expireds.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.prod_no = prod_no).OrderBy(Function(p) p.exp_mon).OrderBy(Function(p) p.exp_yr).ToList
                For Each exp In lst
                    Dim exp_log As inv_expired_log = Nothing
                    If qty_remove > exp.qty Then
                        exp_log = New inv_expired_log
                        exp_log.pkey = Guid.NewGuid
                        db.inv_expired_logs.InsertOnSubmit(exp_log)
                        exp_log.yr = yr
                        exp_log.mon = mon
                        exp_log.prod_no = exp.prod_no
                        exp_log.prod_name = exp.prod_name
                        exp_log.exp_yr = exp.exp_yr
                        exp_log.exp_mon = exp.exp_mon
                        exp_log.qty = exp.qty
                        exp_log.status = "R"
                        exp_log.comment = comment
                        exp_log.create_user = user_name
                        exp_log.create_date = svrDate

                        db.inv_expireds.DeleteOnSubmit(exp)
                        qty_remove = qty_remove - exp.qty
                    Else
                        exp_log = New inv_expired_log
                        db.inv_expired_logs.InsertOnSubmit(exp_log)
                        exp_log.pkey = Guid.NewGuid
                        exp_log.yr = yr
                        exp_log.mon = mon
                        exp_log.prod_no = exp.prod_no
                        exp_log.prod_name = exp.prod_name
                        exp_log.exp_yr = exp.exp_yr
                        exp_log.exp_mon = exp.exp_mon
                        exp_log.status = "R"
                        exp_log.comment = comment
                        exp_log.create_user = user_name
                        exp_log.create_date = svrDate

                        If qty_remove = exp.qty Then
                            exp_log.qty = exp.qty
                            db.inv_expireds.DeleteOnSubmit(exp)
                        Else
                            exp_log.qty = qty_remove
                            exp.qty = exp.qty - qty_remove
                        End If
                        Exit For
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

    Function Getinv_coord_sheet_items(pkey_coord As Integer) As List(Of inv_coord_sheet_item)
        Dim retVal As New List(Of inv_coord_sheet_item)
        Dim sb As New StringBuilder
        sb.Append(" SELECT a.*, b.prod_name As ProdName, b.prod_spec As ProdSpec, b.prod_unit As ProdUnit from inv_coord_sheet_item a ")
        sb.Append(" JOIN prod010 b ON b.prod_no = a.prod_no ")
        sb.Append(String.Format(" WHERE pkey_coord = {0} ", pkey_coord))
        retVal = SQLtoLinqCollection(Of inv_coord_sheet_item)(sb.ToString())
        Return retVal
    End Function

    Function CheckOrderItemIsClaimed(pkey As Guid) As Boolean
        Dim retVal As Boolean = False
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.Inv010s.Where(Function(p) p.pkey_orditem = pkey).FirstOrDefault()
                If qry IsNot Nothing Then
                    retVal = True
                End If
            End Using
        Catch ex As Exception
            retVal = False
        End Try
        Return retVal
    End Function

    Function update變更盤點庫存(yr As Integer, mon As Integer, lst As List(Of sp_get_inv_updatelistResult)) As BeautyBase.ReturnStatus
        Dim rs As New ReturnStatus
        Dim sb As New StringBuilder
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryDate = db.inv_closed_dates.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault()
                Dim auditDate As Date?
                Dim endOfMonth As Date = New Date(yr, mon, 1).AddMonths(1).AddDays(-1)
                If qryDate IsNot Nothing Then
                    auditDate = qryDate.audit_date.Value.Date
                End If

                If auditDate.HasValue Then
                    sb.Clear()
                    Dim invList As New List(Of Inv010)
                    If auditDate < endOfMonth Then
                        sb.Append(" SELECT * FROM inv010 ")
                        sb.Append(" WHERE CONVERT(date,create_date) > {0} ")
                        sb.Append(" AND CONVERT(date, create_date) <= {1} ")
                        invList = db.ExecuteQuery(Of Inv010)(sb.ToString(), auditDate, endOfMonth).ToList
                    ElseIf auditDate > endOfMonth Then
                        sb.Append(" SELECT * FROM inv010 ")
                        sb.Append(" WHERE CONVERT(date,create_date) > {0} ")
                        sb.Append(" AND CONVERT(date, create_date) <= {1} ")
                        invList = db.ExecuteQuery(Of Inv010)(sb.ToString(), endOfMonth, auditDate).ToList
                    End If

                    Dim qryAudit = db.inv_closed_audits.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                    Dim qryClosed = db.inv_closeds.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                    For Each item In lst
                        Dim qtyAdd As Integer = 0, qtyRemove As Integer = 0
                        Dim prod_no = item.prod_no
                        Dim qry = qryAudit.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
                        If qry IsNot Nothing Then
                            If qry.qty_audit <> item.real_stock Then
                                qry.qty_audit = item.real_stock
                                Dim qryChanges = invList.Where(Function(p) p.prod_no = prod_no).ToList
                                Dim qryInv = qryClosed.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
                                If qryInv IsNot Nothing Then
                                    Dim qtyBias As Integer = 0
                                    For Each obj In qryChanges
                                        Select Case obj.status & ""
                                            Case "A"
                                                qtyAdd += obj.qty
                                            Case "R"
                                                qtyRemove += obj.qty
                                        End Select
                                    Next

                                    If auditDate < endOfMonth Then
                                        qtyBias = qtyAdd - qtyRemove
                                    ElseIf auditDate > endOfMonth Then
                                        qtyBias = qtyRemove - qtyAdd
                                    End If
                                    qryInv.real_stock = item.real_stock + qtyBias
                                End If
                            End If
                        End If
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

    Shared Function Check是否已領貨(order_num As String) As Boolean
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.Inv010s.Where(Function(p) p.order_num = order_num).ToList
            If lst.Count > 0 Then
                Return True
            Else
                Return False
            End If
        End Using
    End Function

    Function HasInvClosedAudit(yr As Integer, mon As Integer) As Boolean
        Dim retVal As Boolean = True
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.inv_closed_dates.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault
            If qry IsNot Nothing Then
                If Not qry.audit_date.HasValue Then
                    retVal = False
                End If
            Else
                retVal = False
            End If
        End Using

        Return retVal
    End Function

    Function GetInvUpdStartDate() As Integer?
        Dim intVal As Integer?
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.sys_configs.Where(Function(p) p.name = "IUSD").FirstOrDefault
            If qry IsNot Nothing Then
                intVal = qry.intVal
            End If
        End Using
        Return intVal
    End Function

    Function GetExpiredList_Coord(coord_no As Integer) As List(Of inv_coord_expired)
        Dim retVal As New List(Of inv_coord_expired)
        Dim sb As New StringBuilder
        sb.Append(" SELECT exp.* FROM inv_coord_expired exp ")
        sb.Append(" JOIN inv_coord_sheet_item itm ON itm.pkey = exp.pkey_item ")
        sb.Append(" JOIN inv_coord_sheet coord ON coord.pkey = itm.pkey_coord ")
        sb.Append(String.Format(" WHERE coord.pkey = '{0}' ", coord_no))
        retVal = SQLtoLinqCollection(Of inv_coord_expired)(sb.ToString())
        Return retVal
    End Function

    Function UpdateCoordExpiredList(ByRef lst As List(Of inv_coord_expired)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.inv_coord_expireds.Where(Function(p) p.pkey = item.pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                db.inv_coord_expireds.DeleteOnSubmit(qry)
                            End If
                        Case Else
                            Dim qry = db.inv_coord_expireds.Where(Function(p) p.pkey = item.pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                db.inv_coord_expireds.DeleteOnSubmit(qry)
                            End If
                            db.inv_coord_expireds.InsertOnSubmit(item)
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
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try


        Return rs
    End Function

    Function GetExpList(yr As Integer, mon As Integer, prod_no As String) As List(Of inv_expired)
        Dim retVal As New List(Of inv_expired)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.inv_expireds.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.prod_no = prod_no).ToList
        End Using
        Return retVal.OrderBy(Function(p) p.mon).OrderBy(Function(p) p.yr).ToList()
    End Function

    Function UpdateInvExpired(lst As List(Of inv_expired)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrdate = Factory.ServerDateTime
            Dim user_name As String = CurrentUser.instance.LoginInfo.emp_name
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.record_state
                        Case enuRecordState.Deleted
                            Dim pkey = item.pkey
                            Dim qry = db.inv_expireds.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                db.inv_expireds.DeleteOnSubmit(qry)
                            End If
                        Case enuRecordState.Inserted
                            item.update_user = user_name
                            item.update_date = svrdate
                            db.inv_expireds.InsertOnSubmit(item)
                        Case enuRecordState.Modified
                            Dim pkey = item.pkey
                            Dim qry = db.inv_expireds.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                qry.qty = item.qty
                                qry.update_date = svrdate
                                qry.update_user = user_name
                            Else
                                db.inv_expireds.InsertOnSubmit(item)
                            End If
                    End Select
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

    Shared Function ReturnExpiredItem(prod_no As String, qty As Integer, Optional comment As String = "") As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = Factory.ServerDateTime
            Dim yr = svrDate.Year
            Dim mon = svrDate.Month
            Dim user_name = CurrentUser.instance.LoginInfo.emp_name
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.inv_expireds.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.prod_no = prod_no).OrderBy(Function(p) p.exp_mon).OrderBy(Function(p) p.yr).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.qty = qry.qty + qty

                    Dim newLog As New inv_expired_log
                    newLog.pkey = Guid.NewGuid
                    db.inv_expired_logs.InsertOnSubmit(newLog)
                    newLog.yr = yr
                    newLog.mon = mon
                    newLog.status = "A"
                    newLog.prod_no = qry.prod_no
                    newLog.prod_name = qry.prod_name
                    newLog.qty = qty
                    newLog.exp_yr = qry.exp_yr
                    newLog.exp_mon = qry.exp_mon
                    newLog.create_user = user_name
                    newLog.create_date = svrDate
                    newLog.comment = comment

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

    Function GetInvExpiredLogs(yr As Integer, mon As Integer, prod_no As String) As List(Of inv_expired_log)
        Dim retVal As New List(Of inv_expired_log)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.inv_expired_logs.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.prod_no = prod_no).OrderByDescending(Function(p) p.create_date).ToList
        End Using
        Return retVal
    End Function

    Function UpdatePreviousInventory(yr As Integer, mon As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim lastDate As Date = New Date(yr, mon, 1).AddMonths(1).AddDays(-1)
            Dim svrDate = Factory.ServerDateTime
            Dim user_name As String = CurrentUser.instance.LoginInfo.emp_name
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.inv_closed_dates.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault()
                If qry IsNot Nothing Then
                    If Not qry.audit_date.HasValue Then
                        Dim sb As New StringBuilder
                        sb.Append(" UPDATE inv_closed ")
                        sb.Append(" SET real_stock = qty_instock ")
                        sb.Append(" WHERE yr = {0} ")
                        sb.Append(" AND mon = {1} ")

                        db.ExecuteCommand(sb.ToString(), yr, mon)

                        qry.audit_date = lastDate
                        qry.audit_user = "系統調整-" & user_name
                        qry.update_date = svrDate
                    End If
                Else
                    Dim newInvClosedDate As New inv_closed_date
                    newInvClosedDate.pkey_closed_date = Guid.NewGuid
                    db.inv_closed_dates.InsertOnSubmit(newInvClosedDate)
                    newInvClosedDate.closed_date = lastDate
                    newInvClosedDate.yr = yr
                    newInvClosedDate.mon = mon
                    newInvClosedDate.update_date = svrDate
                    newInvClosedDate.audit_date = lastDate
                    newInvClosedDate.audit_user = "系統調整-" & user_name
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

    Function GenerateComputerCloseInventory(yr As Integer, mon As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.sp_inv_monthly_close(yr, mon)
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    ''' <summary>
    ''' 取得庫存品有效期資訊
    ''' </summary>
    ''' <param name="prodNo"></param>
    ''' <returns></returns>
    Function GetInvBatchItem(Optional prodNo As String = Nothing) As List(Of InvBatchItem)
        Dim retVal As List(Of InvBatchItem)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT a.*, p.prod_name As ProdName FROM InvBatchItem a ")
        sb.Append(" JOIN prod010 p ON p.prod_no = a.ProdNo ")

        Using db As New BeautyDCDataContext(ConnStr)
            If Not String.IsNullOrEmpty(prodNo) Then
                sb.Append(String.Format(" WHERE a.ProdNo = '{0}' ", prodNo))
                retVal = Factory.SQLtoLinqCollection(Of InvBatchItem)(sb.ToString())
            End If
            retVal = Factory.SQLtoLinqCollection(Of InvBatchItem)(sb.ToString())
        End Using
        Return retVal
    End Function

    Function UpdateBatchItem(sender As InvBatchItem, Optional action As String = Nothing) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim prodNo As String = sender.ProdNo
            Dim batchNo As String = sender.BatchNo
            Using db As New BeautyDCDataContext(ConnStr)
                If sender.RecordState = BaseBeauty.enuRecordState.Inserted Then
                    Dim qry = db.InvBatchItems.FirstOrDefault(Function(p) p.ProdNo = prodNo AndAlso p.BatchNo = batchNo)
                    If qry IsNot Nothing Then
                        db.InvBatchItems.DeleteOnSubmit(qry)
                    End If
                    db.InvBatchItems.InsertOnSubmit(sender)

                    Dim newHist As New InvBatchItemActivity
                    newHist.Pkey = Guid.NewGuid
                    newHist.ProdNo = sender.ProdNo
                    newHist.Action = action
                    newHist.BatchNo = sender.BatchNo
                    newHist.ExpirationDate = sender.ExpirationDate
                    newHist.Qty = sender.Qty
                    newHist.CreateUser = sender.CreateUser
                    newHist.CreateDate = sender.CreateDate
                    db.InvBatchItemActivities.InsertOnSubmit(newHist)
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Function UpdateBatchItemQty(sender As InvBatchItem, newQty As Integer) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim prodNo As String = sender.ProdNo
            Dim batchNo As String = sender.BatchNo
            Using db As New BeautyDCDataContext(ConnStr)
                If sender.RecordState = BaseBeauty.enuRecordState.Modified Then
                    Dim qry = db.InvBatchItems.FirstOrDefault(Function(p) p.ProdNo = prodNo AndAlso p.BatchNo = batchNo)

                    Dim userName As String = CurrentUser.instance.LoginInfo.emp_name
                    Dim svrDate = Factory.ServerDateTime
                    qry.Qty = newQty
                    qry.UpdateUser = userName
                    qry.UpdateDate = svrDate

                    Dim newHist As New InvBatchItemActivity
                    newHist.Pkey = Guid.NewGuid
                    newHist.ProdNo = sender.ProdNo
                    newHist.Action = "變更庫存量"
                    newHist.BatchNo = sender.BatchNo
                    newHist.OriginalBatchNo = sender.BatchNo
                    newHist.ExpirationDate = sender.ExpirationDate
                    newHist.OriginalExpirationDate = sender.ExpirationDate
                    newHist.Qty = newQty
                    newHist.OriginalQty = sender.Qty
                    newHist.CreateUser = userName
                    newHist.CreateDate = svrDate
                    db.InvBatchItemActivities.InsertOnSubmit(newHist)
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function


    Function UpdateBatchItemExpirationDate(sender As InvBatchItem, newExpDate As Date) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim prodNo As String = sender.ProdNo
            Dim batchNo As String = sender.BatchNo
            Using db As New BeautyDCDataContext(ConnStr)
                If sender.RecordState = BaseBeauty.enuRecordState.Modified Then
                    Dim qry = db.InvBatchItems.FirstOrDefault(Function(p) p.ProdNo = prodNo AndAlso p.BatchNo = batchNo)

                    Dim userName As String = CurrentUser.instance.LoginInfo.emp_name
                    Dim svrDate = Factory.ServerDateTime
                    qry.ExpirationDate = newExpDate
                    qry.UpdateUser = userName
                    qry.UpdateDate = svrDate

                    Dim newHist As New InvBatchItemActivity
                    newHist.Pkey = Guid.NewGuid
                    newHist.ProdNo = sender.ProdNo
                    newHist.Action = "變更有效期"
                    newHist.BatchNo = sender.BatchNo
                    newHist.OriginalBatchNo = sender.BatchNo
                    newHist.ExpirationDate = newExpDate
                    newHist.OriginalExpirationDate = sender.ExpirationDate
                    newHist.Qty = sender.Qty
                    newHist.OriginalQty = sender.Qty
                    newHist.CreateUser = userName
                    newHist.CreateDate = svrDate
                    db.InvBatchItemActivities.InsertOnSubmit(newHist)
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Function UpdateBatchItemBatchNo(sender As InvBatchItem, newBatchNo As String) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim prodNo As String = sender.ProdNo
            Dim batchNo As String = sender.BatchNo
            Using db As New BeautyDCDataContext(ConnStr)
                If sender.RecordState = BaseBeauty.enuRecordState.Modified Then
                    Dim userName As String = CurrentUser.instance.LoginInfo.emp_name
                    Dim svrDate = Factory.ServerDateTime

                    Dim qry = db.InvBatchItems.FirstOrDefault(Function(p) p.ProdNo = prodNo AndAlso p.BatchNo = batchNo)

                    Dim newBatch = db.InvBatchItems.FirstOrDefault(Function(p) p.ProdNo = prodNo AndAlso p.BatchNo = newBatchNo)
                    If newBatch Is Nothing Then
                        newBatch = New InvBatchItem
                        newBatch.ProdNo = qry.ProdNo
                        newBatch.BatchNo = newBatchNo
                        newBatch.ProdName = qry.ProdName
                        newBatch.ExpirationDate = qry.ExpirationDate
                        newBatch.Qty = qry.Qty
                        newBatch.CreateDate = qry.CreateDate
                        newBatch.CreateUser = qry.CreateUser
                        newBatch.UpdateUser = userName
                        newBatch.UpdateDate = svrDate

                        db.InvBatchItems.InsertOnSubmit(newBatch)
                    Else
                        Dim currentQty = qry.Qty
                        newBatch.Qty += currentQty
                        newBatch.UpdateUser = userName
                        newBatch.UpdateDate = svrDate
                    End If
                    db.InvBatchItems.DeleteOnSubmit(qry)

                    Dim newHist As New InvBatchItemActivity
                    newHist.Pkey = Guid.NewGuid
                    newHist.ProdNo = sender.ProdNo
                    newHist.Action = "變更批號標籤"
                    newHist.BatchNo = newBatchNo
                    newHist.OriginalBatchNo = sender.BatchNo
                    newHist.ExpirationDate = sender.ExpirationDate
                    newHist.OriginalExpirationDate = sender.ExpirationDate
                    newHist.Qty = sender.Qty
                    newHist.OriginalQty = sender.Qty
                    newHist.CreateUser = userName
                    newHist.CreateDate = svrDate
                    db.InvBatchItemActivities.InsertOnSubmit(newHist)
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Function GetBatchItem(prodNo As String, batchNo As String) As InvBatchItem
        Dim retVal As New InvBatchItem
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.InvBatchItems.FirstOrDefault(Function(p) p.ProdNo = prodNo AndAlso p.BatchNo = batchNo)
        End Using
        Return retVal
    End Function

    Function GetBatchItem(batchNo As String) As InvBatchItem
        Dim retVal As New InvBatchItem
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.InvBatchItems.FirstOrDefault(Function(p) p.BatchNo = batchNo)
        End Using
        Return retVal
    End Function
End Class