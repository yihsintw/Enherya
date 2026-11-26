Imports BeautyBase.Factory
Imports BeautyDAL
Imports System.Text

Public Class SupFactory
    Public Shared Function UpdateSupplier(ByVal supObj As sup010) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim strSupNo As String = supObj.sup_no
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.sup010s.Where(Function(p) p.sup_no = strSupNo).FirstOrDefault
                If qry Is Nothing Then
                    supObj.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                    supObj.create_date = svrDate
                    db.sup010s.InsertOnSubmit(supObj)
                Else
                    With qry
                        .company_name = supObj.company_name
                        .company_type = supObj.company_type
                        .zip_code = supObj.zip_code
                        .address = supObj.address
                        .phone1 = supObj.phone1
                        .phone1_ext = supObj.phone1_ext
                        .phone2_ext = supObj.phone2_ext
                        .phone_fax = supObj.phone_fax
                        .contact = supObj.contact
                        .contact_phone_work = supObj.contact_phone_work
                        .contact_phone_work_ext = supObj.contact_phone_work_ext
                        .contact_phone_mobile = supObj.contact_phone_mobile
                        .contact_email = supObj.contact_email
                        .comment = supObj.comment
                        .update_date = svrDate
                        .update_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                        .pkey_company_type = supObj.pkey_company_type
                    End With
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

    Public Shared Function UpdateProduct(ByVal prodObj As prod010, Optional ByRef db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim strProdNo As String = prodObj.prod_no
        Dim svrDate = ServerDateTime()

        Try
            If db Is Nothing Then
                db = New BeautyDCDataContext(ConnStr)
            End If

            Dim qry = db.prod010s.Where(Function(p) p.prod_no = strProdNo).FirstOrDefault
            If qry Is Nothing Then
                prodObj.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                prodObj.create_date = svrDate
                db.prod010s.InsertOnSubmit(prodObj)
            Else
                With qry
                    .prod_name = prodObj.prod_name
                    .prod_spec = prodObj.prod_spec
                    .prod_unit = prodObj.prod_unit
                    .sale_price = prodObj.sale_price
                    .comment = prodObj.comment
                    .create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                    .create_date = svrDate
                    .pkey_cat = prodObj.pkey_cat
                    .pkey_sub_cat = prodObj.pkey_sub_cat
                    .img_id = prodObj.img_id
                    .price_staff = prodObj.price_staff
                    .price_non = prodObj.price_non
                    .pkey_root = prodObj.pkey_root
                    .safe_stock = prodObj.safe_stock
                    If Not prodObj.sale_item.HasValue Then
                        prodObj.sale_item = False
                    End If
                    .sale_item = prodObj.sale_item
                    If Not prodObj.critical_item.HasValue Then
                        prodObj.critical_item = False
                    End If
                    .critical_item = prodObj.critical_item
                    .special_item = prodObj.special_item
                    .base_sale_price = prodObj.base_sale_price

                End With
            End If
            db.SubmitChanges()

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function UpdateProdSup(ByVal prodSup As prod_sup, ByRef Optional db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim pkey As Guid = prodSup.pkey
        Try
            If db Is Nothing Then
                db = New BeautyDCDataContext(ConnStr)
            End If
            Dim svrDate = ServerDateTime()
            Dim qry = db.prod_sups.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry Is Nothing Then
                prodSup.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                prodSup.create_date = svrDate
                prodSup.update_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                prodSup.update_date = svrDate
                db.prod_sups.InsertOnSubmit(prodSup)
            Else
                With qry
                    .sup_prod_no = prodSup.sup_prod_no
                    .sup_price = prodSup.sup_price
                    .comment = prodSup.comment
                    .update_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                    .update_date = svrDate
                End With
            End If
            db.SubmitChanges()

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function GetSuppliers(ByVal supName As String, Optional ByVal supNo As String = "") As List(Of sup010)
        Dim retVal As List(Of sup010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sup010s.Where(Function(p) (
                                          String.IsNullOrEmpty(supName) OrElse p.company_name.Contains(supName)) _
                                          AndAlso (String.IsNullOrEmpty(supNo) OrElse p.sup_no = supNo)
                                          ).ToList()

            For Each item In retVal
                item.phone1Full = (item.phone1 & "") & IIf(Trim(item.phone1_ext & "") = "", "", " x" & Trim(item.phone1_ext & ""))
                item.phone2Full = (item.phone2 & "") & IIf(Trim(item.phone2_ext & "") = "", "", " x" & Trim(item.phone2_ext & ""))
                item.contactPhoneWorkFull = (item.contact_phone_work & "") & IIf(Trim(item.contact_phone_work_ext & "") = "", "", " x" & Trim(item.contact_phone_work_ext & ""))
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function GetSuppliersByProdInfo(ByVal pkey_company_type As Guid, ByVal supName As String, Optional ByVal supNo As String = "", Optional ByVal pkey_root As Object = Nothing, Optional ByVal prodNo As String = "", Optional ByVal prodName As String = "") As List(Of sup010)
        Dim retVal As List(Of sup010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New System.Text.StringBuilder
            sb.Append(" DECLARE @supname varchar(50) ")
            sb.Append(" DECLARE @supNo varchar(50) ")
            sb.Append(" DECLARE @pkey_root uniqueidentifier ")
            sb.Append(" DECLARE @prodNo varchar(50) ")
            sb.Append(" DECLARE @prodName varchar(50) ")
            sb.Append(" SET @supname = {0} ")
            sb.Append(" SET @supNo = {1} ")
            sb.Append(" SET @pkey_root = {2} ")
            sb.Append(" SET @prodNo = {3} ")
            sb.Append(" SET @prodName = {4} ")
            sb.Append(" DECLARE @pkey_company_type uniqueidentifier ")
            sb.Append(" SET @pkey_company_type = {5} ")

            sb.Append(" SELECT DISTINCT sup.* FROM sup010 sup ")
            sb.Append(" LEFT JOIN prod_sup ps ON ps.sup_no = sup.sup_no ")
            sb.Append(" LEFT JOIN prod010 prod ON prod.prod_no = ps.prod_no ")
            sb.Append(" LEFT JOIN company_type ct ON ct.pkey_company_type = sup.pkey_company_type ")
            sb.Append(" WHERE (ISNULL(@supname,'') = '' OR sup.company_name like '%' + @supname + '%') ")
            sb.Append(" AND (ISNULL(@supNo,'') = '' OR sup.sup_no = @supNo) ")
            If pkey_root <> Guid.Empty Then
                sb.Append(" AND  prod.pkey_root = @pkey_root ")
            End If
            sb.Append(" AND (ISNULL(@prodNo,'') = '' OR prod.prod_no = @prodNo) ")
            sb.Append(" AND (ISNULL(@prodName,'') = '' OR prod.prod_name like '%' + @prodName + '%') ")
            If pkey_company_type <> Guid.Empty Then
                sb.Append(" AND ct.pkey_company_type = @pkey_company_type ")
            End If

            retVal = db.ExecuteQuery(Of sup010)(sb.ToString(), supName, supNo, pkey_root, prodNo, prodName, pkey_company_type).ToList()
            'retVal = (From sup In db.sup010s _
            '          Join prodSup In db.prod_sups On prodSup.sup_no Equals sup.sup_no _
            '          Join prod In db.prod010s On prod.prod_no Equals prodSup.prod_no _
            '          Where (String.IsNullOrEmpty(supName) OrElse sup.company_name.Contains(supName)) _
            '          AndAlso (String.IsNullOrEmpty(supNo) OrElse sup.sup_no = supNo) _
            '          AndAlso (pkey_root = Guid.Empty OrElse prod.pkey_root = pkey_root) _
            '          AndAlso (String.IsNullOrEmpty(prodNo) OrElse prod.prod_no = prodNo) _
            '          AndAlso (String.IsNullOrEmpty(prodName) OrElse prod.prod_name.Contains(prodName)) _
            '          Select sup).Distinct().ToList()

            For Each item In retVal
                item.phone1Full = (item.phone1 & "") & IIf(Trim(item.phone1_ext & "") = "", "", " x" & Trim(item.phone1_ext & ""))
                item.phone2Full = (item.phone2 & "") & IIf(Trim(item.phone2_ext & "") = "", "", " x" & Trim(item.phone2_ext & ""))
                item.contactPhoneWorkFull = (item.contact_phone_work & "") & IIf(Trim(item.contact_phone_work_ext & "") = "", "", " x" & Trim(item.contact_phone_work_ext & ""))
            Next
        End Using
        Return retVal.OrderBy(Function(p) p.sup_no).ToList()
    End Function

    ''' <summary>
    ''' 取得物料清單
    ''' </summary>
    ''' <param name="strProdNo"></param>
    ''' <param name="strProdName"></param>
    ''' <param name="strSpec"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetProdList(ByVal strProdNo As String, ByVal strProdName As String, ByVal strSpec As String) As List(Of prod010)
        Dim retVal As List(Of prod010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT r.item_name as root_name ")
            sb.Append(" , cat.prod_sub_cat ")
            sb.Append(" , p.* FROM prod010 p ")
            sb.Append(" LEFT JOIN prod_sub_category cat ON cat.pkey_sub_cat = p.pkey_sub_cat ")
            sb.Append(" LEFT JOIN item_root r ON r.pkey_root = cat.pkey_root ")
            sb.Append(" WHERE 1=1 ")
            sb.Append(" AND ISNULL(p.is_deleted,0) = 0 ")
            If Not String.IsNullOrEmpty(strProdNo) Then
                sb.Append(" AND p.prod_no like '%" & strProdNo & "%' ")
            End If
            If Not String.IsNullOrEmpty(strProdName) Then
                sb.Append(" AND p.prod_name like '%" & strProdName & "%' ")
            End If
            If Not String.IsNullOrEmpty(strSpec) Then
                sb.Append(" AND p.prod_spec like '%" & strSpec & "%' ")
            End If
            retVal = SQLtoLinqCollection(Of prod010)(sb.ToString())
            'retVal = SQLtoLinqCollectionByDataTable(Of prod010)(sb.ToString())

            'For Each item In retVal
            '    If item.prod_no.Split("-").Count > 0 Then
            '        item.prefix = item.prod_no.Split("-")(0).PadLeft(20, "0")
            '    Else
            '        item.prefix = item.prod_no.PadLeft(20, "0")
            '    End If
            'Next
        End Using
        Return retVal.OrderBy(Function(p) p.prod_no).OrderByDescending(Function(p) p.prod_no.Length).ToList ' p.prefix).ToList()
    End Function
    Public Shared Function GetProdListByCatRoot(ByVal pkey_root As Guid) As List(Of prod010)
        Dim retVal As List(Of prod010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.prod010s.Where(Function(p) p.pkey_root = pkey_root).ToList
            Return retVal
        End Using
    End Function

    Public Shared Function GetProdListBySubCat(ByVal pkey_sub_cat As Guid) As List(Of prod010)
        Dim retVal As List(Of prod010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.prod010s.Where(Function(p) p.pkey_sub_cat = pkey_sub_cat).ToList
            Return retVal
        End Using
    End Function

    Public Shared Function GetProdListBySupplier(ByVal sup_no As String, ByVal strProdNo As String, ByVal strProdName As String, ByVal strSpec As String) As List(Of v_prod_sup)
        Dim retVal As List(Of v_prod_sup)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.v_prod_sups.Where(Function(p) _
                                              (String.IsNullOrEmpty(sup_no) OrElse p.sup_no = sup_no) _
                                              AndAlso (strProdNo = "" OrElse p.prod_no = strProdNo) _
                                              AndAlso (strProdName = "" OrElse p.prod_name.Contains(strProdName)) _
                                              AndAlso (strSpec = "" OrElse p.prod_spec.Contains(strSpec))
                                              ).ToList

            Dim prod_no As String
            Dim rootList = db.item_roots.ToList
            Dim prodList = db.prod010s.ToList
            Dim catList = db.prod_sub_categories.ToList
            For Each item In retVal
                prod_no = item.prod_no
                Dim qry = (From prod In prodList
                           Join cat_root In rootList On cat_root.pkey_root Equals prod.pkey_root
                           Where prod.prod_no = prod_no
                           Select cat_root.item_name).FirstOrDefault

                If qry IsNot Nothing Then
                    item.cat_root = Trim(qry & "")
                End If

                Dim qry1 = (From prod In prodList
                            Join cat_sub In catList On cat_sub.pkey_sub_cat Equals prod.pkey_sub_cat
                            Where prod.prod_no = prod_no
                            Select cat_sub.prod_sub_cat).FirstOrDefault

                If qry1 IsNot Nothing Then
                    item.cat_sub = Trim(qry1 & "")
                End If
            Next
        End Using
        Return retVal.OrderBy(Function(p) p.prod_no).ToList()
    End Function

    Public Shared Function GetProdSupByProdNo(ByVal strProdNo As String, Optional ByRef db As BeautyDCDataContext = Nothing) As List(Of prod_sup)
        Dim retVal As List(Of prod_sup)
        If db Is Nothing Then
            db = New BeautyDCDataContext(ConnStr)
        End If

        retVal = db.prod_sups.Where(Function(p) p.prod_no = strProdNo).OrderBy(Function(p) p.sup_no).ToList()
        For Each item In retVal
            If item.sup010 IsNot Nothing Then
                item.sup_name = item.sup010.company_name
            End If

            If item.empp010 IsNot Nothing Then
                item.update_name = item.empp010.emp_name
            End If
        Next

        Return retVal
    End Function

    Public Shared Function GetBodyProd() As List(Of prod010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT p.* ")
            sb.Append(" , RTRIM(r.item_name) +'/'+ RTRIM(cat.prod_sub_cat) as prod_sub_cat ")
            sb.Append(" FROM prod010 p ")
            sb.Append(" LEFT JOIN prod_sub_category cat ON cat.pkey_sub_cat = p.pkey_sub_cat ")
            sb.Append(" LEFT JOIN item_root r ON r.pkey_root = cat.pkey_root ")
            sb.Append(" WHERE r.item_type = 'P' ")
            Dim retVal = SQLtoLinqCollection(Of prod010)(sb.ToString())
            Return retVal
        End Using
    End Function

    Public Shared Function GetProdSupBySupNo(ByVal strSupNo As String) As List(Of prod_sup)
        Dim retVal As List(Of prod_sup)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.prod_sups.Where(Function(p) p.sup_no = strSupNo).ToList()
            For Each item In retVal
                If item.sup010 IsNot Nothing Then
                    item.sup_name = item.sup010.company_name
                End If

                If item.empp010 IsNot Nothing Then
                    item.update_name = item.empp010.emp_name
                End If
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function GetSupplier(ByVal sup_no As String) As sup010
        Dim retVal As sup010
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sup010s.Where(Function(p) p.sup_no = sup_no).FirstOrDefault
        End Using
        Return retVal
    End Function

    Public Shared Function DeleteSupplier(ByVal sup_no As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.sup010s.Where(Function(p) p.sup_no = sup_no).FirstOrDefault
                If qry IsNot Nothing Then
                    db.sup010s.DeleteOnSubmit(qry)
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

    Public Shared Function DeleteProduct(ByVal prod_no As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.prod010s.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
                If qry IsNot Nothing Then
                    db.prod010s.DeleteOnSubmit(qry)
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

    Public Shared Function DeleteProdSup(ByVal pkey As Guid, ByRef Optional db As BeautyDCDataContext = Nothing) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            If db Is Nothing Then
                db = New BeautyDCDataContext(ConnStr)
            End If

            Dim qry = db.prod_sups.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry IsNot Nothing Then
                db.prod_sups.DeleteOnSubmit(qry)
                db.SubmitChanges()
            End If

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function GetPOSList(ByVal pos_no As String, ByVal sup_name As String, ByVal prod_name As String, ByVal pos_status As Integer, from_timei As Boolean) As List(Of pos010)
        Dim retVal As List(Of pos010)
        Using db As New BeautyDCDataContext(ConnStr)

            Dim sb As New StringBuilder
            sb.Append(" SELECT pos.*, sup.company_name as sup_name FROM pos010 pos ")
            sb.Append(" LEFT JOIN sup010 sup ON sup.sup_no = pos.sup_no ")
            'sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = pos.update_id ")
            sb.Append(" WHERE 1 = 1 ")
            If Not String.IsNullOrEmpty(pos_no) Then
                sb.Append(String.Format(" AND pos.pos_no like '%{0}%' ", pos_no))
            Else
                If Not String.IsNullOrEmpty(sup_name) Then
                    sb.Append(String.Format(" AND ISNULL(sup.company_name,'') like '%{0}%' ", sup_name))
                End If
                If Not String.IsNullOrEmpty(prod_name) Then
                    sb.Append(String.Format(" AND EXISTS(SELECT * FROM pos010_items WHERE pos_no = pos.pos_no AND prod_name like '%{0}%') ", prod_name))
                End If
                Select Case pos_status
                    Case 0
                        sb.Append(" AND ISNULL(pos.is_closed,0) = 0 ")
                    Case 1
                        sb.Append(" AND ISNULL(pos.is_closed,0) = 1 ")
                End Select
                If from_timei = True Then
                    sb.Append(" AND ISNULL(pos.from_timei, 0) = 1 ")
                End If

            End If

            retVal = SQLtoLinqCollection(Of pos010)(sb.ToString())
            For Each item In retVal
                item.contact_phone_full = item.contact_phone & IIf(String.IsNullOrEmpty(item.contact_phone_ext), "", " x" & item.contact_phone_ext)
            Next
        End Using

        'Dim comp As New Comparison(Of pos010)(AddressOf PosListComp)
        'retVal.Sort(comp)
        Return retVal.OrderByDescending(Function(p) p.create_date).ToList
    End Function

    Shared Function PosListComp(ByVal x As pos010, ByVal y As pos010) As Boolean
        Dim xNo As String, yNo As String
        If x.pos_no.Split("-").Count > 1 Then
            xNo = x.pos_no.Split("-")(0).PadLeft(20, "0")
        Else
            xNo = x.pos_no.PadLeft(20, "0")
        End If

        If y.pos_no.Split("-").Count > 1 Then
            yNo = y.pos_no.Split("-")(0).PadLeft(20, "0")
        Else
            yNo = y.pos_no.PadLeft(20, "0")
        End If
        Return xNo < yNo
    End Function

    ''' <summary>
    ''' 取得採購單明細
    ''' </summary>
    ''' <param name="pos_no">採購單號</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetPOS_Items(ByVal pos_no As String) As List(Of pos010_item)
        Dim retVal As List(Of pos010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT p.* ")
            sb.Append(" , ISNULL((SELECT SUM(qty) FROM inv010 WHERE pkey_pos_item = p.pkey AND status = 'A'),0) as rec_qty ")
            'sb.Append(" , ISNULL((SELECT SUM(qty) FROM rec010_items WHERE pkey_pos010_items = p.pkey),0) as rec_qty ")
            sb.Append(" FROM pos010_items p ")
            sb.Append(String.Format(" WHERE p.pos_no = '{0}' ", pos_no))
            retVal = SQLtoLinqCollection(Of pos010_item)(sb.ToString())
        End Using
        Dim comp As New Comparison(Of pos010_item)(AddressOf PosItemListComp)
        retVal.Sort(comp)
        Return retVal
    End Function

    Shared Function PosItemListComp(ByVal x As pos010_item, ByVal y As pos010_item) As Boolean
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
        Return xNo < yNo
    End Function

    ''' <summary>
    ''' 取得採購單明細及收貸餘量
    ''' </summary>
    ''' <param name="pos_no">採購單號</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetPOS_Rec_Items(ByVal pos_no As String) As List(Of v_pos_rec_item)
        Dim retVal As List(Of v_pos_rec_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.v_pos_rec_items.Where(Function(p) p.pos_no = pos_no).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetPOS(ByVal pos_no As String) As pos010
        Dim retVal As pos010
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.pos010s.Where(Function(p) p.pos_no = pos_no).FirstOrDefault

            If retVal IsNot Nothing Then
                If retVal.empp010 IsNot Nothing Then
                    retVal.update_name = retVal.empp010.emp_name
                End If

                If retVal.sup010 IsNot Nothing Then
                    retVal.sup_name = retVal.sup010.company_name
                End If
            End If
        End Using
        Return retVal
    End Function

    Public Shared Function GetPOSbySupNo(ByVal sup_no As String, Optional ByVal is_closed As Boolean = False) As List(Of pos010)
        Dim retVal As List(Of pos010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.pos010s.Where(Function(p) p.sup_no = sup_no AndAlso (p.is_closed = Nothing OrElse p.is_closed = is_closed)).ToList
            If retVal.Count > 0 Then
                For Each item In retVal
                    If item.empp010 IsNot Nothing Then
                        item.update_name = item.empp010.emp_name
                    End If

                    If item.sup010 IsNot Nothing Then
                        item.sup_name = item.sup010.company_name
                    End If

                    If item.pos010_items IsNot Nothing Then
                        item.item_count = item.pos010_items.Count
                    End If
                Next
            End If
        End Using
        Return retVal
    End Function

    Public Shared Function UpdatePOS(ByVal posObj As pos010) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim strPOSNo As String = posObj.pos_no
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim svrdate = Factory.ServerDateTime
                Dim qry = db.pos010s.Where(Function(p) p.pos_no = strPOSNo).FirstOrDefault
                If qry Is Nothing Then
                    posObj.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                    posObj.create_name = BeautyBase.CurrentUser.instance.LoginInfo.emp_name
                    posObj.create_date = svrdate
                    db.pos010s.InsertOnSubmit(posObj)
                Else
                    With qry
                        .sup_no = posObj.sup_no
                        .contact = posObj.contact
                        .contact_phone = posObj.contact_phone
                        .contact_phone_ext = posObj.contact_phone_ext
                        .contact_email = posObj.contact_email
                        .req_date = posObj.req_date
                        .purchase_price = posObj.purchase_price
                        .comment = posObj.comment
                        .update_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                        .update_name = BeautyBase.CurrentUser.instance.LoginInfo.emp_name
                        .update_date = svrdate
                        .is_closed = posObj.is_closed
                        .closed_date = posObj.closed_date
                    End With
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

    Public Shared Function UpdatePOS_Items(ByVal itemObjs As List(Of pos010_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                If itemObjs.Count > 0 Then
                    Dim strPOSNo As String = itemObjs(0).pos_no
                    Dim qry = db.pos010_items.Where(Function(p) p.pos_no = strPOSNo)
                    If qry.Count > 0 Then
                        db.pos010_items.DeleteAllOnSubmit(qry)
                        db.SubmitChanges()
                    End If
                    Dim newItem As pos010_item
                    For Each item In itemObjs
                        newItem = New pos010_item
                        With newItem
                            .pkey = item.pkey
                            .pos_no = item.pos_no
                            .sup_prod_no = item.sup_prod_no
                            .prod_no = item.prod_no
                            .prod_name = item.prod_name
                            .prod_spec = item.prod_spec
                            .prod_unit = item.prod_unit
                            .unit_price = item.unit_price
                            .qty = item.qty
                            .sub_total = item.sub_total
                            .create_date = item.create_date
                            .create_id = item.create_id
                            .update_id = item.update_id
                            .update_date = item.update_date
                            If Not item.discount.HasValue Then
                                item.discount = 0
                            End If
                            If Not item.pos_price.HasValue Then
                                item.pos_price = 0
                            End If

                            .discount = item.discount
                            .pos_price = item.pos_price
                        End With
                        db.pos010_items.InsertOnSubmit(newItem)
                    Next
                    If itemObjs.Count > 0 Then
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

    Public Shared Function DeletePOS(ByVal pos_no As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.pos010_items.Where(Function(p) p.pos_no = pos_no)
                If qry.Count > 0 Then
                    db.pos010_items.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                Dim qry1 = db.pos010s.Where(Function(p) p.pos_no = pos_no).FirstOrDefault
                If qry1 IsNot Nothing Then
                    db.pos010s.DeleteOnSubmit(qry1)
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

    Public Shared Function UpdateRec010(ByVal rec As rec010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim svrDate = ServerDateTime()
            Dim rec_no As String = rec.rec_no
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.rec010s.Where(Function(p) p.rec_no = rec_no).FirstOrDefault
                If qry Is Nothing Then
                    rec.create_date = svrDate
                    db.rec010s.InsertOnSubmit(rec)
                    db.SubmitChanges()
                Else
                    With qry
                        .sup_no = rec.sup_no
                        .sup_name = rec.sup_name
                        .rec_date = rec.rec_date
                        .receiver_id = rec.receiver_id
                        .comment = rec.comment
                        .create_id = rec.create_id
                        .create_date = rec.create_date
                        .is_closed = rec.is_closed
                    End With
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

    Public Shared Function UpdateRecItems(rec_no As String, ByVal recItems As List(Of rec010_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                If recItems.Count > 0 Then
                    rec_no = recItems(0).rec_no
                    db.rec010_items.DeleteAllOnSubmit(db.rec010_items.Where(Function(p) p.rec_no = rec_no))
                    db.SubmitChanges()

                    db.rec010_items.InsertAllOnSubmit(recItems)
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

    Shared Function UpdateExpiredList(lst As List(Of rec010_item_expired)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.rec010_item_expireds.Where(Function(p) p.pkey = item.pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                db.rec010_item_expireds.DeleteOnSubmit(qry)
                            End If
                        Case Else
                            Dim qry = db.rec010_item_expireds.Where(Function(p) p.pkey = item.pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                db.rec010_item_expireds.DeleteOnSubmit(qry)
                            End If
                            db.rec010_item_expireds.InsertOnSubmit(item)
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

    Public Shared Function GetRec(ByVal rec_no As String) As rec010
        Dim retVal As rec010
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.rec010s.Where(Function(p) p.rec_no = rec_no).FirstOrDefault
            If retVal IsNot Nothing Then
                Dim sup_no As String = ""
                If Not String.IsNullOrEmpty(retVal.sup_no & "") Then
                    sup_no = retVal.sup_no
                    Dim obj = db.sup010s.Where(Function(p) p.sup_no = sup_no).FirstOrDefault
                    If obj IsNot Nothing Then
                        retVal.sup_name = obj.company_name
                    End If
                End If
                If Not String.IsNullOrEmpty(retVal.receiver_id & "") Then
                    Dim rec_id As String = retVal.receiver_id
                    Dim obj = db.empp010s.Where(Function(p) p.emp_id = rec_id).FirstOrDefault
                    If obj IsNot Nothing Then
                        retVal.receiver_name = obj.emp_name
                    End If
                End If
            End If
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 取得收貨明細
    ''' </summary>
    ''' <param name="rec_no"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetRec_ItemsByRecNo(ByVal rec_no As String) As List(Of rec010_item)
        Dim retVal As List(Of rec010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.rec010_items.Where(Function(p) p.rec_no = rec_no).ToList()
        End Using
        Dim comp As New Comparison(Of rec010_item)(AddressOf Rec010ListComp)
        retVal.Sort(comp)
        Return retVal
    End Function

    Shared Function Rec010ListComp(ByVal x As rec010_item, ByVal y As rec010_item) As Boolean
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
        Return xNo < yNo
    End Function

    ''' <summary>
    ''' 依採購單取得收貨明細
    ''' </summary>
    ''' <param name="pos_no"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetRec_ItemsByPosNo(ByVal pos_no As String) As List(Of rec010_item)
        Dim retVal As List(Of rec010_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.rec010_items.Where(Function(p) p.pos_no = pos_no).ToList()
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 判斷收貨單項目是否符合採購單數量
    ''' </summary>
    ''' <param name="pos_no"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function MatchRecPosItems(ByVal pos_no As String) As Boolean
        Dim retVal As Boolean = False
        Using db As New BeautyDCDataContext(ConnStr)
            If db.v_Match_Rec_POS_Items.Where(Function(p) p.pos_no = pos_no).ToList().Count = 0 Then
                retVal = True
            End If
        End Using
        Return retVal
    End Function

    ''' <summary>
    ''' 更新採購單結案狀態
    ''' </summary>
    ''' <param name="pos_no"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function UpdatePOS_Status(ByVal pos_no As String, ByVal isClosed As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = ServerDateTime()

        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.pos010s.Where(Function(p) p.pos_no = pos_no).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.is_closed = isClosed
                    If isClosed Then
                        qry.closed_date = svrDate
                    Else
                        qry.closed_date = Nothing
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

    ''' <summary>
    ''' 將收貨料號加入Inv010
    ''' </summary>
    ''' <param name="recItems"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function AddRecItemsToInv010(ByVal recItems As List(Of rec010_item), ExpiredList As List(Of rec010_item_expired)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = ServerDateTime()
        Dim createDate As DateTime = svrDate
        Dim db As New BeautyDCDataContext(ConnStr)
        db.Connection.Open()
        db.Transaction = db.Connection.BeginTransaction
        Try
            Dim inv As Inv010
            Dim invItems As New List(Of Inv010)
            Dim pos_no As String = "", prod_no As String = ""
            Dim user_name As String = CurrentUser.instance.LoginInfo.emp_name
            For Each item In recItems
                Dim pkey_rec_item As Guid = item.pkey
                pos_no = item.pos_no & ""
                prod_no = item.prod_no & ""
                inv = New Inv010
                Dim pkey_inv As Guid = Guid.NewGuid
                inv.pkey = pkey_inv
                inv.status = "A"
                inv.pos_no = pos_no
                inv.pkey_pos_item = item.pkey_pos010_items
                inv.pkey_rec_items = pkey_rec_item
                inv.prod_no = item.prod_no
                inv.prod_name = item.prod_name
                inv.prod_spec = item.prod_spec
                inv.prod_unit = item.prod_unit
                inv.qty = item.qty
                inv.create_date = createDate
                inv.create_id = CurrentUser.instance.LoginInfo.emp_id
                Dim qryPos = db.pos010s.Where(Function(p) p.pos_no = pos_no).FirstOrDefault
                If qryPos IsNot Nothing Then
                    If qryPos.from_timei = True Then
                        inv.pos_no_timei = qryPos.sup_order_no
                    End If
                End If
                Dim qryItem = db.pos010_items.Where(Function(p) p.pkey = item.pkey_pos010_items).FirstOrDefault
                If qryItem IsNot Nothing Then
                    If Not qryItem.unit_price.HasValue Then
                        qryItem.unit_price = 0
                    End If
                    If Not qryItem.discount.HasValue Then
                        qryItem.discount = 0
                    End If
                    If Not qryItem.pos_price.HasValue Then
                        qryItem.pos_price = 0
                    End If
                    inv.unit_price = qryItem.unit_price
                    inv.receiving_cost = qryItem.pos_price
                End If
                'inv.unit_price = item.

                Dim yr As Integer = svrDate.Year
                Dim mon As Integer = svrDate.Month

                Dim exp_List = ExpiredList.Where(Function(p) p.pkey_rec_item = pkey_rec_item).ToList
                Dim invExp = db.inv_expireds.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.prod_no = item.prod_no).ToList()
                For Each exp In exp_List
                    Dim InvExpired As New inv010_expired
                    InvExpired.pkey = Guid.NewGuid
                    InvExpired.pkey_inv = pkey_inv
                    InvExpired.yr = exp.yr
                    InvExpired.mon = exp.mon
                    InvExpired.qty = exp.qty
                    InvExpired.prod_no = exp.prod_no
                    InvExpired.prod_name = exp.prod_name
                    InvExpired.comment = "收貨"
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
                    exp_log.comment = "收貨:" & item.rec_no
                    exp_log.create_user = user_name
                    exp_log.create_date = svrDate

                    Dim qryExp = invExp.Where(Function(p) p.exp_yr = exp.yr AndAlso p.exp_mon = exp.mon).FirstOrDefault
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

                invItems.Add(inv)
            Next
            db.Inv010s.InsertAllOnSubmit(invItems)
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
                db.Connection.Dispose()
                db.Dispose()
            End If
        End Try
        Return rs
    End Function

    'Public Shared Function DeleteReceiving(ByVal rec_no As String) As ReturnStatus
    '    Dim rs As New ReturnStatus
    '    Try
    '        Using db As New BeautyDCDataContext
    '            Dim qry = db.rec010s.Where(Function(p) p.rec_no = rec_no).FirstOrDefault
    '            If qry IsNot Nothing Then
    '                db.rec010s.DeleteOnSubmit(qry)
    '                db.SubmitChanges()
    '            End If
    '        End Using
    '        rs.IsSuccess = True
    '    Catch ex As Exception
    '        rs.IsSuccess = False
    '        rs.message = ex.Message
    '    End Try
    '    Return rs
    'End Function

    ''' <summary>
    ''' 收貨單查詢
    ''' </summary>
    ''' <param name="rec_no"></param>
    ''' <param name="sup_no"></param>
    ''' <param name="prod_name"></param>
    ''' <param name="status"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetReceiving(ByVal rec_no As String, ByVal sup_no As String, ByVal prod_name As String, ByVal status As Integer, pos_no As String) As List(Of rec010)
        Dim retVal As List(Of rec010)

        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT r.* ")
            sb.Append(" , s.company_name as sup_name  ")
            sb.Append(" , e1.emp_name as receiver_name ")
            sb.Append(" , e2.emp_name as create_name ")
            sb.Append(" , ISNULL((SELECT count(*) FROM rec010_items WHERE rec_no = r.rec_no), 0) As item_count ")
            sb.Append(" FROM rec010 r ")
            sb.Append(" LEFT JOIN sup010 s ON s.sup_no = r.sup_no ")
            sb.Append(" LEFT JOIN empp010 e1 ON e1.emp_id = r.receiver_id ")
            sb.Append(" LEFT JOIN empp010 e2 ON e2.emp_id = r.create_id ")
            sb.Append(" WHERE 1=1 ")
            If Not String.IsNullOrEmpty(rec_no) Then
                sb.Append(String.Format(" AND r.rec_no like '%{0}%' ", rec_no))
            ElseIf Not String.IsNullOrEmpty(pos_no) Then
                sb.Append(String.Format(" AND EXISTS(sELECT * FROM rec010_items WHERE rec_no = r.rec_no AND pos_no like '%{0}%') ", pos_no))
            Else
                If Not String.IsNullOrEmpty(sup_no) Then
                    sb.Append(String.Format(" AND r.sup_no like '%{0}%' ", sup_no))
                End If
                If Not String.IsNullOrEmpty(prod_name) Then
                    sb.Append(String.Format(" AND EXISTS(SELECT * FROM rec010_items WHERE rec_no = r.rec_no AND prod_name like '%{0}%') ", prod_name))
                End If
                Select Case status
                    Case 1
                        sb.Append(" AND ISNULL(r.is_closed,0) = 1 ")
                    Case 0
                        sb.Append(" AND ISNULL(r.is_closed,0) = 0 ")
                End Select
            End If
            retVal = SQLtoLinqCollection(Of rec010)(sb.ToString())


        End Using
        Return retVal.OrderByDescending(Function(p) p.rec_date).ToList
    End Function

    Public Shared Function DeleteRec(ByVal rec_no As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.rec010_items.Where(Function(p) p.rec_no = rec_no)
                If qry.Count > 0 Then
                    For Each item In qry
                        Dim qryInv = db.Inv010s.Where(Function(p) p.pkey_rec_items = item.pkey).ToList
                        If qryInv.Count > 0 Then
                            db.Inv010s.DeleteAllOnSubmit(qryInv)
                        End If
                    Next
                    Dim posObjs = (From pos In qry Select pos.pos_no).Distinct
                    Dim qryPOS = db.pos010s.Where(Function(p) posObjs.Contains(p.pos_no))
                    For Each posObj In qryPOS
                        posObj.is_closed = False
                    Next
                    db.rec010_items.DeleteAllOnSubmit(qry)
                End If
                Dim qry1 = db.rec010s.Where(Function(p) p.rec_no = rec_no).FirstOrDefault
                If qry1 IsNot Nothing Then
                    db.rec010s.DeleteOnSubmit(qry1)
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

    Public Shared Function GetProdCategory() As List(Of prod_category)
        Using db As New BeautyDCDataContext(ConnStr)
            Return (From p In db.prod_categories Where p.deleted = False Order By p.update_date Select p).ToList()
        End Using
    End Function

    Public Shared Function GetProdRootCategory(Optional ByVal item_type As String = "") As List(Of item_root)
        Using db As New BeautyDCDataContext(ConnStr)
            Return (From p In db.item_roots Where item_type = "" OrElse p.item_type = item_type Order By p.item_name Select p).ToList()
        End Using
    End Function

    Public Shared Function GetProdSubCategories(Optional ByVal pkey As Object = Nothing) As List(Of prod_sub_category)
        Dim retVal As List(Of prod_sub_category)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim pkey_root As Guid = Guid.Empty
            Dim sb As New StringBuilder
            sb.Append(" SELECT cat.*, rt.item_name AS root_name FROM prod_sub_category cat ")
            sb.Append(" LEFT JOIN item_root rt ON rt.pkey_root = cat.pkey_root  ")
            sb.Append(" WHERE ISNULL(cat.deleted, 0) = 0 ")
            If pkey IsNot Nothing Then
                sb.Append(" AND cat.pkey_root = '" & pkey.ToString() & "' ")
            End If

            sb.Append(" ORDER BY cat.update_date ")

            retVal = SQLtoLinqCollection(Of prod_sub_category)(sb.ToString())
            'retVal = (From p In db.prod_sub_categories Where (pkey_root = Guid.Empty OrElse p.pkey_root = pkey_root) AndAlso p.deleted = False Order By p.update_date Select p).ToList()
        End Using
        Return retVal.OrderBy(Function(p) p.update_date).ToList()
    End Function

    Public Shared Function GetProdSubCategory(ByVal pkey_sub_cat As Guid) As prod_sub_category
        Dim retVal As prod_sub_category
        Using db As New BeautyDCDataContext(ConnStr)
            Dim pkey_root As Guid = Guid.Empty
            retVal = db.prod_sub_categories.Where(Function(p) p.pkey_sub_cat = pkey_sub_cat).FirstOrDefault
        End Using
        Return retVal
    End Function

    Public Shared Function GetSupCategory() As List(Of company_type)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.company_types.ToList()
            For Each item In qry
                item.is_deleted = False
            Next
            Return qry
        End Using
    End Function

    Public Shared Function UpdateProdCategory(ByVal catObj As List(Of prod_category)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In catObj
                    pkey = item.pkey_cat
                    Dim qry = db.prod_categories.Where(Function(p) p.pkey_cat = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.prod_categories.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .prod_cat = item.prod_cat
                                .deleted = item.deleted
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.prod_categories.InsertOnSubmit(item)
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

    Public Shared Function UpdateProdRoot(ByVal catObj As List(Of item_root)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In catObj
                    pkey = item.pkey_root
                    Dim qry = db.item_roots.Where(Function(p) p.pkey_root = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.item_roots.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .item_name = item.item_name
                                .description = item.description
                                .deleted = item.deleted
                                .prefix = item.prefix
                                .next_num = item.next_num
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.item_roots.InsertOnSubmit(item)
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

    Public Shared Function UpdateProdSubCategory(ByVal catObj As List(Of prod_sub_category)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In catObj
                    pkey = item.pkey_sub_cat
                    Dim qry = db.prod_sub_categories.Where(Function(p) p.pkey_sub_cat = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.prod_sub_categories.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .prod_sub_cat = item.prod_sub_cat
                                .pkey_root = item.pkey_root
                                .deleted = item.deleted
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.prod_sub_categories.InsertOnSubmit(item)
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

    Public Shared Function UpdateSupCategory(ByVal catObj As List(Of company_type)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In catObj
                    pkey = item.pkey_company_type
                    Dim qry = db.company_types.Where(Function(p) p.pkey_company_type = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.is_deleted Then
                            db.company_types.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .company_type = item.company_type
                                .is_deleted = item.is_deleted
                            End With
                        End If
                    Else
                        If item.is_deleted = False Then
                            db.company_types.InsertOnSubmit(item)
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

    Public Shared Function GetProdUnit() As List(Of sys_unit)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.sys_units.OrderBy(Function(p) p.unit).ToList()
        End Using
    End Function

    Public Shared Function UpdateProdUnit(ByVal unitObj As List(Of sys_unit)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In unitObj
                    pkey = item.pkey_unit
                    Dim qry = db.sys_units.Where(Function(p) p.pkey_unit = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.sys_units.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .unit = item.unit
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.sys_units.InsertOnSubmit(item)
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

    Public Shared Function GetLastPurchasePrice(ByVal prod_no As String) As Integer
        Dim retVal As Integer = 0
        Using db As New BeautyDCDataContext(ConnStr)
            Dim posItem = db.pos010_items.Where(Function(p) p.prod_no = prod_no).OrderByDescending(Function(p) p.create_date).FirstOrDefault
            If posItem IsNot Nothing Then
                If Not posItem.unit_price.HasValue Then
                    posItem.unit_price = 0
                End If
                If Not posItem.qty.HasValue Then
                    posItem.qty = 0
                End If
                retVal = posItem.unit_price * posItem.qty
            End If
        End Using
        Return retVal
    End Function

    Shared Function GetProd010ByProdNo(ByVal prod_no As String) As prod010
        Dim retVal As prod010
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.prod010s.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
            If retVal.prod_sub_category IsNot Nothing Then
                retVal.prod_sub_cat = retVal.prod_sub_category.prod_sub_cat
            End If
        End Using
        Return retVal
    End Function

    Shared Function UpdateProdMemo(sender As prod010_memo) As ReturnStatus
        Dim rs As New ReturnStatus
        rs.IsSuccess = True
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.prod010_memos.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If qry Is Nothing Then
                    db.prod010_memos.InsertOnSubmit(sender)
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function DeleteProdMemo(pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        rs.IsSuccess = True
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.prod010_memos.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    db.prod010_memos.DeleteOnSubmit(qry)
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function GetProdMemos(prod_no As String) As List(Of prod010_memo)
        Dim retval As New List(Of prod010_memo)
        Using db As New BeautyDCDataContext(ConnStr)
            retval = db.prod010_memos.Where(Function(p) p.prod_no = prod_no).ToList
        End Using
        retval = retval.OrderByDescending(Function(p) p.create_date).ToList
        Return retval
    End Function

    Shared Function GetNextProdNo(Optional UpdateNum As Boolean = False) As String
        Dim retVal As String = ""
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.num_gens.Where(Function(p) p.num_type = "PROD").FirstOrDefault
                If qry IsNot Nothing Then
                    Dim prefix As String = Trim(qry.prefix & "").ToUpper
                    Dim nextNum As Integer = qry.next_num
                    Dim num_format As String = qry.num_format
                    Dim totalLen As Integer = num_format.Length
                    Dim FilledNum As String = nextNum.ToString().PadLeft(totalLen - prefix.Length, "0")
                    retVal = String.Format("{0}{1}", prefix, FilledNum)
                    If UpdateNum = True Then
                        qry.next_num = nextNum + 1
                        db.SubmitChanges()
                    End If
                End If
            End Using
        Catch ex As Exception
            Throw New Exception("產生產品代碼錯誤. 原因:" & ex.Message)
        End Try
        Return retVal
    End Function

    Shared Function GetNextProdNo(pkey_root As Guid) As String
        Dim retVal As String = ""
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.item_roots.Where(Function(p) p.pkey_root = pkey_root).FirstOrDefault
                If qry IsNot Nothing Then
                    Dim prefix = qry.prefix
                    Dim next_num = qry.next_num
                    retVal = String.Format("{0}{1}", prefix, next_num.ToString().PadLeft(10 - prefix.Length, "0"))
                    next_num = next_num + 1
                    qry.next_num = next_num
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            Throw New Exception("產生產品代碼錯誤. 原因:" & ex.Message)
        End Try
        Return retVal
    End Function

    Shared Function GetLastProdNoByItemRoot(pkey_root As Guid, prefix As String) As String
        Dim retVal As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.prod010s.Where(Function(p) p.pkey_root = pkey_root).Select(Function(p) p.prod_no).ToList()
            If lst.Count > 0 Then
                retVal = lst.Max
            End If
        End Using
        Return retVal
    End Function

    Shared Function Update收貨完成回覆系統(RecItems As List(Of rec010_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim db_t As New TimeiDataClassesDataContext(ConnStr_Timei)
            Dim company_id As Integer
            company_id = SysInfo.CompanyInfo.store_id
            Dim db As New BeautyDCDataContext(ConnStr)
            For Each item In RecItems
                Dim prod_no As String = item.prod_no
                Dim pkey_RecItem = item.pkey
                Dim pkey_PosItem = item.pkey_pos010_items
                Dim T_PosNo As String = ""
                Dim BranchPosNo As String = item.pos_no

                Dim prodObj As prod010 = db.prod010s.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
                Dim pos_item As pos010_item = db.pos010_items.Where(Function(p) p.pkey = pkey_PosItem).FirstOrDefault

                If prodObj Is Nothing Then
                    Continue For
                ElseIf prodObj IsNot Nothing AndAlso Not prodObj.need_unify Then
                    Continue For
                ElseIf pos_item IsNot Nothing AndAlso pos_item.rec_notified = True Then
                    Continue For
                End If

                Dim pos As pos010 = db.pos010s.Where(Function(p) p.pos_no = BranchPosNo).FirstOrDefault
                If pos IsNot Nothing Then
                    T_PosNo = pos.sup_order_no & ""
                End If

                Dim pkey_inv As Nullable(Of Guid)
                Dim inv As Inv010 = db.Inv010s.Where(Function(p) p.pkey_rec_items.HasValue AndAlso p.pkey_rec_items = pkey_RecItem).FirstOrDefault
                If inv IsNot Nothing Then
                    pkey_inv = inv.pkey
                End If

                Dim oldInv = db_t.T_Inv010s.Where(Function(p) p.pkey_rec_items = pkey_RecItem).FirstOrDefault
                If oldInv IsNot Nothing Then
                    Continue For
                End If
                Dim svrDate = ServerDateTime()
                Dim newInv As New T_Inv010
                newInv.pkey = Guid.NewGuid
                newInv.status = "A"
                newInv.company_id = company_id
                newInv.pkey_rec_items = pkey_RecItem
                newInv.pos_no = BranchPosNo
                newInv.pos_no_timei = T_PosNo
                newInv.prod_no = item.prod_no
                newInv.prod_name = item.prod_name
                newInv.prod_spec = item.prod_spec
                newInv.prod_unit = item.prod_unit
                newInv.qty = item.qty
                newInv.create_date = svrDate
                newInv.create_id = CurrentUser.instance.LoginInfo.emp_id
                If Not pos_item.unit_price.HasValue Then
                    pos_item.unit_price = 0
                End If
                newInv.unit_price = pos_item.unit_price
                If Not pos_item.pos_price.HasValue Then
                    pos_item.pos_price = 0
                End If
                newInv.receiving_cost = pos_item.pos_price
                If pkey_inv.HasValue Then
                    newInv.pkey_branch_inv = pkey_inv
                End If
                db_t.T_Inv010s.InsertOnSubmit(newInv)
                pos_item.rec_notified = True
            Next
            db_t.SubmitChanges()
            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Shared Function GetProdItemRoots() As List(Of item_root)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.item_roots.Where(Function(p) p.item_type = "P" AndAlso p.deleted = False).ToList
        End Using
    End Function

    Shared Function GetProdCats() As List(Of prod_sub_category)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.prod_sub_categories.Where(Function(p) p.deleted = False).ToList
        End Using
    End Function

    Shared Function GetProdList() As List(Of prod010)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.prod010s.Where(Function(p) Not (p.is_deleted.HasValue AndAlso p.is_deleted = True)).ToList
        End Using
    End Function

    Shared Function GetRecByPosNo(pos_no As String) As rec010
        Dim retVal As rec010 = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim itemObj = db.rec010_items.Where(Function(p) p.pos_no = pos_no).FirstOrDefault
            If itemObj IsNot Nothing Then
                retVal = itemObj.rec010
            End If
        End Using
        Return retVal
    End Function

    Function 確認是否回報多點系統(recItems As List(Of rec010_item)) As Boolean
        Dim retVal As Boolean = False
        Using db As New BeautyDCDataContext(ConnStr)
            For Each item In recItems
                Dim prod_no = item.prod_no
                Dim qry = db.prod010s.Where(Function(p) p.prod_no = prod_no).FirstOrDefault
                If qry IsNot Nothing Then
                    If qry.need_unify = True Then
                        retVal = True
                        Exit For
                    End If
                End If
            Next
        End Using
        Return retVal
    End Function

    Shared _instance As SupFactory
    Public Shared Function instance() As SupFactory
        If _instance Is Nothing Then
            _instance = New SupFactory
        End If
        Return _instance
    End Function

    Function Check收貨項目是否沒填入採購金額(RecItems As List(Of rec010_item)) As String
        Dim retVal As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            For Each item In RecItems
                Dim pkey_PosItem = item.pkey_pos010_items
                Dim qry = db.pos010_items.Where(Function(p) p.pkey = pkey_PosItem).FirstOrDefault
                If qry IsNot Nothing AndAlso (Not qry.pos_price.HasValue OrElse qry.pos_price.Value = 0) Then
                    If String.IsNullOrEmpty(retVal) Then
                        retVal = String.Format("採購單:{0}, 項目:{1}", qry.pos_no, qry.prod_name)
                    Else
                        retVal &= vbCrLf & String.Format("採購單:{0}, 項目:{1}", qry.pos_no, qry.prod_name)
                    End If
                End If
            Next
        End Using
        If Not String.IsNullOrEmpty(retVal) Then
            retVal = "如下採購項目未填入採購金額" & vbCrLf & vbCrLf & retVal
            retVal &= vbCrLf & vbCrLf & "採購金額需有 [採購單價格設定] 權限的人員至 [採購單修改] 處填入"
        End If

        Return retVal
    End Function

    Function Check調貨單是否已出貨(sheet As inv_coord_sheet) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim pkey As Integer = sheet.timei_pkey_coord
        Dim company_name As String = sheet.FromCompanyName
        Using db As New TimeiDataClassesDataContext(ConnStr_Timei)
            Dim qry = db.T_Inv_coords.Where(Function(p) p.pkey = pkey).FirstOrDefault()
            If qry Is Nothing Then
                rs.IsSuccess = False
                rs.message = "調貨單已經被撤消" & "此為無效的調貨單"
            Else
                If qry.shipping_date.HasValue Then
                    rs.IsSuccess = True
                Else
                    rs.IsSuccess = False
                    rs.message = String.Format("[{0}]尚未出貨, 不允許先作收貨確認", company_name) & vbCrLf & "請先聯絡出貨分店先作調貨單出貨確認, 方可進行收貨確認"
                End If
            End If
        End Using
        Return rs
    End Function

    Function Check調貨單是否已收貨(sheet As inv_coord_sheet) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim pkey As Integer = sheet.timei_pkey_coord
        Dim company_name As String = sheet.ToCompanyName
        Using db As New TimeiDataClassesDataContext(ConnStr_Timei)
            Dim qry = db.T_Inv_coords.Where(Function(p) p.pkey = pkey).FirstOrDefault()
            If qry Is Nothing Then
                rs.IsSuccess = False
                rs.message = "調貨單已經被撤消" & "此為無效的調貨單"
            Else
                If qry.delivery_date.HasValue Then
                    rs.IsSuccess = True
                Else
                    rs.IsSuccess = False
                End If
            End If
        End Using
        Return rs
    End Function

    Function Validate調貨單出貨數量已足夠(pkey As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            Dim yr As Integer = svrDate.Year
            Dim mon As Integer = svrDate.Month
            Dim prev_yr As Integer = svrDate.AddMonths(-1).Year
            Dim prev_mon As Integer = svrDate.AddMonths(-1).Month


            sb.Append(" SELECT Distinct T.prod_no FROM ( ")
            sb.Append(" SELECT b.*  ")
            sb.Append(" , ISNULL(CASE WHEN cd.audit_date IS NOT NULL THEN inv.real_stock ELSE inv.qty_instock END, 0) As qty_start ")
            sb.Append(String.Format(" , ISNULL((SELECT SUM(qty) FROM inv010 WHERE prod_no = b.prod_no AND status = 'A' AND YEAR(create_date) = {0} AND MONTH(create_date) = {1} ), 0) As qty_add ", yr, mon))
            sb.Append(String.Format(" , ISNULL((SELECT SUM(qty) FROM inv010 WHERE prod_no = b.prod_no AND status = 'R' AND YEAR(create_date) = {0} AND MONTH(create_date) = {1} ), 0) As qty_remove ", yr, mon))
            sb.Append(" FROM inv_coord_sheet a ")
            sb.Append(" JOIN inv_coord_sheet_item b ON b.pkey_coord  = a.pkey ")
            sb.Append(String.Format(" LEFT JOIN inv_closed inv ON inv.prod_no = b.prod_no AND inv.yr = {0} AND inv.mon={1} ", prev_yr, prev_mon))
            sb.Append(String.Format(" LEFT JOIN inv_closed_date cd ON cd.yr = {0} AND cd.mon = {1} ", prev_yr, prev_mon))
            sb.Append(String.Format(" WHERE a.pkey = {0} ", pkey))
            sb.Append(" ) T ")
            sb.Append(" WHERE (qty_start + qty_add - qty_remove) <= 0 ")

            Dim lst = db.ExecuteQuery(Of String)(sb.ToString()).ToList
            If lst.Count > 0 Then
                rs.IsSuccess = False
                rs.message = String.Join(",", lst) & " 目前無庫存, 無法確認出貨"
            Else
                rs.IsSuccess = True
            End If
        End Using

        Return rs
    End Function

    Public Function Get採購單價維護清單(yr As Integer, mon As Integer, status As String) As List(Of pos010)
        Dim retval As New List(Of pos010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT p.* ")
            sb.Append(" , CASE WHEN NOT EXISTS(SELECT * FROM pos010_items WHERE pos_no = p.pos_no AND ISNULL(pos_price,0) = 0 AND is_free = 0) THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END as priced ")
            sb.Append(" , s.company_name as sup_name ")
            sb.Append(" , (SELECT COUNT(*) FROM pos010_items WHERE pos_no = p.pos_no) as item_count ")
            sb.Append(" FROM pos010 p ")
            sb.Append(" LEFT JOIN sup010 s ON s.sup_no = p.sup_no ")
            sb.Append(String.Format(" WHERE Year(p.create_date) = {0} ", yr))
            sb.Append(String.Format(" AND MONTH(p.create_date) = {0} ", mon))
            retval = SQLtoLinqCollection(Of pos010)(sb.ToString())

            If Not String.IsNullOrEmpty(status) Then
                Select Case status
                    Case "U"
                        retval = retval.Where(Function(p) p.priced = False).ToList
                    Case "F"
                        retval = retval.Where(Function(p) p.priced = True).ToList
                End Select
            End If

        End Using

        Return retval
    End Function

    Public Function Update採購單價維護(posList As List(Of pos010), itemList As List(Of pos010_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pos_no As String = ""
                For Each item In posList
                    pos_no = item.pos_no
                    Dim qryPos = db.pos010s.Where(Function(p) p.pos_no = pos_no).FirstOrDefault()
                    If qryPos IsNot Nothing Then
                        If Not item.purchase_price.HasValue Then
                            item.purchase_price = 0
                        End If
                        qryPos.purchase_price = item.purchase_price
                    End If
                Next
                'db.SubmitChanges()
                Dim pkey As Guid
                For Each item In itemList
                    pkey = item.pkey
                    Dim qryItem = db.pos010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                    If qryItem IsNot Nothing Then
                        If Not item.unit_price.HasValue Then
                            item.unit_price = 0
                        End If
                        If Not item.pos_price.HasValue Then
                            item.pos_price = 0
                        End If
                        qryItem.is_free = item.is_free
                        qryItem.unit_price = item.unit_price
                        qryItem.pos_price = item.pos_price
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

    Function test() As Integer
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.pos010s.Where(Function(p) p.pos_no.Contains("823")).FirstOrDefault
            qry.purchase_price = 3000
            db.SubmitChanges()
            Return qry.purchase_price
        End Using
    End Function

    Shared Function GetExpiredList(rec_no As String) As List(Of rec010_item_expired)
        Dim retVal As New List(Of rec010_item_expired)
        Dim sb As New StringBuilder
        sb.Append(" SELECT exp.* FROM rec010_item_expired exp ")
        sb.Append(" JOIN rec010_items itm ON itm.pkey = exp.pkey_rec_item ")
        sb.Append(" JOIN rec010 rec ON rec.rec_no = itm.rec_no ")
        sb.Append(String.Format(" WHERE rec.rec_no = '{0}' ", rec_no))
        retVal = SQLtoLinqCollection(Of rec010_item_expired)(sb.ToString())
        Return retVal
    End Function

    Shared Function Check是否已設定有效期(pkey_coord As Integer) As Boolean
        Dim retVal As Boolean = True
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT itm.* FROM inv_coord_sheet s ")
            sb.Append(" JOIN inv_coord_sheet_item itm on itm.pkey_coord = s.pkey ")
            sb.Append(" LEFT JOIN ( ")
            sb.Append(" SELECT pkey_item, SUM(qty) as qty FROM inv_coord_expired  ")
            sb.Append(" GROUP BY pkey_item ) e ON e.pkey_item = itm.pkey ")
            sb.Append(" WHERE itm.qty <> ISNULL(e.qty, 0) ")
            sb.Append(" AND s.pkey = " & pkey_coord)
            Dim qry = SQLtoLinqCollection(Of inv_coord_sheet_item)(sb.ToString())
            If qry.Count > 0 Then
                retVal = False
            End If
        End Using

        Return retVal
    End Function
End Class


