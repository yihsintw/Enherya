Imports BeautyDAL
Imports BeautyBase.Factory
Imports System.Text

Public Class CustFactory

    Private Shared _custObj As CustFactory

    Shared Function instance() As CustFactory
        If _custObj Is Nothing Then
            _custObj = New CustFactory
        End If
        Return _custObj
    End Function

    Function GetCustomer(ByVal cust_id As String) As customer
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim retVal As customer = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
        If retVal IsNot Nothing Then
            Dim orders = db.ord010s.Where(Function(p) p.cust_id = cust_id).ToList()
            retVal.OrderList = orders
        End If
        Return retVal
    End Function

    Function GetCustomerByCustID(ByVal custID As String) As customer
        Dim retVal As customer = GetCustomer(custID)
        Return retVal
    End Function

    Function GetCustomerByCustName(ByVal cust_name As String) As List(Of customer)
        Dim retVal As List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.customers.Where(Function(p) p.cust_name.Contains(cust_name)).ToList
        End Using
        Return retVal
    End Function

    Function GetCustomers() As List(Of customer)
        Dim db As New BeautyDCDataContext(ConnStr)
        Return db.customers.ToList()
        Dim aa As New customer 
    End Function

    Function GetCustCategories() As List(Of customer_category)
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim qry = db.customer_categories.OrderBy(Function(p) p.item).ToList()
        Dim num_type As String
        For Each item In qry
            num_type = item.cat_code
            Dim qryNumGen = num_gen.GetNumGenList().Where(Function(p) p.num_type = num_type).FirstOrDefault
            If qryNumGen IsNot Nothing Then
                item.num_format = qryNumGen.num_type
                item.num_length = qryNumGen.num_length
                item.prefix = qryNumGen.prefix
                item.next_num = qryNumGen.next_num
            End If
        Next
        Return qry
    End Function

    Function GetMaritalStatus() As List(Of sys_marital_status)
        Dim db As New BeautyDCDataContext(ConnStr)
        Return db.sys_marital_status.ToList()
    End Function

    Function GetInsuranceMethod() As List(Of sys_insurance_method)
        Dim db As New BeautyDCDataContext(ConnStr)
        Return db.sys_insurance_methods.ToList()
    End Function

    Function GetCustomerControlsLookup() As Dictionary(Of String, Object)
        Dim dic As New Dictionary(Of String, Object)
        Using db As New BeautyDCDataContext(ConnStr)
            dic.Add("bloodtype", db.sys_blood_types.ToList())
            dic.Add("gender", db.sys_genders.ToList())
            dic.Add("category", db.customer_categories.OrderBy(Function(p) p.cat_code).ToList())
            dic.Add("marital", db.sys_marital_status.ToList())
            dic.Add("insurancemethod", db.sys_insurance_methods.ToList())
            dic.Add("sources", db.customer_sources.ToList())
            dic.Add("reasons", db.customer_reasons.ToList())
        End Using
        Return dic
    End Function
    Function GetBloodTypes() As List(Of sys_blood_type)
        Dim db As New BeautyDCDataContext(ConnStr)
        Return db.sys_blood_types.ToList()
    End Function

    Function GetGenders() As List(Of sys_gender)
        Dim db As New BeautyDCDataContext(ConnStr)
        Return db.sys_genders.ToList()
    End Function

    Function InsertCustomer(ByVal custObj As customer) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim svrDate = Factory.ServerDateTime
        Try
            'If custObj.IsReferral AndAlso Not custObj.frequenter_date.HasValue Then
            '    custObj.is_frequenter = True
            '    custObj.frequenter_date = svrDate
            'End If
            db.customers.InsertOnSubmit(custObj)
            db.SubmitChanges()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function DeleteCustomer(ByVal cust_id As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            Dim custObj = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
            If custObj IsNot Nothing Then
                db.customers.DeleteOnSubmit(custObj)
                db.SubmitChanges()
                rs.IsSuccess = True
            Else
                rs.IsSuccess = False
                rs.message = "無此客戶編號"
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateCustomer(ByVal custObj As customer) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            Dim custID As String = custObj.cust_id
            If Not custObj.IsReferral.HasValue OrElse Not custObj.IsReferral.Value Then
                If Not OrderFactory.HasOrders(custID) Then
                    custObj.is_frequenter = False
                    custObj.frequenter_date = Nothing
                End If
            End If

            rs.Tag = custObj

            Dim origObj = db.customers.Where(Function(p) p.cust_id = custID).FirstOrDefault
            If origObj IsNot Nothing Then
                With origObj
                    .cust_cat_name = custObj.cust_cat_name
                    .cust_name = custObj.cust_name
                    .phone_home = custObj.phone_home
                    .phone_work = custObj.phone_work
                    .phone_mobile = custObj.phone_mobile
                    .birthday = custObj.birthday
                    .zip_code = custObj.zip_code
                    .address = custObj.address
                    .email = custObj.email
                    .national_id = custObj.national_id
                    .referee = custObj.referee
                    .referee_cust_id = custObj.referee_cust_id
                    .sex = custObj.sex
                    .init_treatment_date = custObj.init_treatment_date
                    .height = custObj.height
                    .weight = custObj.weight
                    .blood_type = custObj.blood_type
                    .med_allergic = custObj.med_allergic
                    .allergic_medicines = custObj.allergic_medicines
                    .serve_anxious_med = custObj.serve_anxious_med
                    .marital_status = custObj.marital_status
                    .children_boy = custObj.children_boy
                    .children_girl = custObj.children_girl
                    .insurance_type = custObj.insurance_type
                    .pp_disability = custObj.pp_disability
                    .pp_disability_expire = custObj.pp_disability_expire
                    .pp_veteran = custObj.pp_veteran
                    .pp_fu_insurance = custObj.pp_fu_insurance
                    .remark = custObj.remark
                    .img_id = custObj.img_id
                    .create_date = custObj.create_date
                    .create_id = custObj.create_id
                    .update_date = custObj.update_date
                    .update_id = custObj.update_id
                    .cat_code = custObj.cat_code
                    .source_from = custObj.source_from
                    .reason_absent = custObj.reason_absent

                    .source_from_other = custObj.source_from_other
                    .sleep_hour = custObj.sleep_hour
                    .sleep_status = custObj.sleep_status
                    .mc_days = custObj.mc_days
                    .mc_last_date = custObj.mc_last_date
                    .bowel_movement = custObj.bowel_movement
                    .urinate = custObj.urinate
                    .skin_disease1 = custObj.skin_disease1
                    .skin_disease2 = custObj.skin_disease2
                    .skin_disease3 = custObj.skin_disease3
                    .skin_disease4 = custObj.skin_disease4
                    .skin_disease5 = custObj.skin_disease5
                    .health_disease1 = custObj.health_disease1
                    .health_disease2 = custObj.health_disease2
                    .health_disease3 = custObj.health_disease3
                    .health_disease4 = custObj.health_disease4
                    .health_disease5 = custObj.health_disease5
                    .health_disease6 = custObj.health_disease6
                    .health_status_other = custObj.health_status_other

                    .improve_dehydrate = custObj.improve_dehydrate
                    .improve_wrinkle = custObj.improve_wrinkle
                    .improve_allergy = custObj.improve_allergy
                    .improve_pore = custObj.improve_pore
                    .improve_acne = custObj.improve_acne
                    .improve_pock = custObj.improve_pock
                    .improve_nevus = custObj.improve_nevus
                    .improve_spot = custObj.improve_spot
                    .improve_darkskin = custObj.improve_darkskin
                    .improve_others = custObj.improve_others
                    .nonorder_cat = custObj.nonorder_cat
                    .pkey_nonorder_cat = custObj.pkey_nonorder_cat
                    .special_guest = custObj.special_guest
                    If Not .special_guest.HasValue Then
                        .special_guest = False
                    End If
                    .special_sale_rate = custObj.special_sale_rate
                    If Not .special_sale_rate.HasValue Then
                        .special_sale_rate = 1
                    End If
                    .account_disabled = custObj.account_disabled

                    .PortraitContract = custObj.PortraitContract
                    .PortraitContractDescription = custObj.PortraitContractDescription

                    .IsReferral = custObj.IsReferral
                    .ReferCustomerID = custObj.ReferCustomerID
                    .ReferCustomerName = custObj.ReferCustomerName

                    .FromEditor = custObj.FromEditor
                    .FromEditorName = custObj.FromEditorName
                    .PortraitOperationName = custObj.PortraitOperationName

                    If custObj.IsReferral.HasValue AndAlso custObj.IsReferral.Value Then
                        .is_frequenter = custObj.is_frequenter
                        .frequenter_date = custObj.frequenter_date
                    Else
                        Dim orderList = CustFactory.instance.GetCustomerOrders(custID)
                        If orderList.Count = 0 Then
                            .is_frequenter = False
                            .frequenter_date = Nothing
                        Else
                            .is_frequenter = custObj.is_frequenter
                            .frequenter_date = custObj.frequenter_date
                            'Dim firstOrder = orderList.OrderBy(Function(p) p.create_date).FirstOrDefault
                            '.is_frequenter = True
                            '.frequenter_date = firstOrder.create_date.AddDays(OrderFactory.CustomerFrequenterDays)
                        End If
                    End If

                End With

                db.SubmitChanges()
                rs.IsSuccess = True
            Else
                rs.IsSuccess = False
                rs.message = "無此客戶資料"
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function GetCustomerByCriteria(ByVal strCustID As String, ByVal strCustName As String, ByVal strPID As String, ByVal strPhone As String, ByVal strPhoneType As String, ByVal strYearB As String, ByVal strMonthB As String, ByVal strDayB As String, Optional ByVal strCreateDate As String = "") As List(Of customer)
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim lst As New List(Of customer)
        Dim intYear As Integer
        Dim intMonth As Integer
        Dim intDay As Integer
        Dim strCreateYear As String = "", strCreateMonth As String = ""
        If Not String.IsNullOrEmpty(strCreateDate) Then
            strCreateYear = strCreateDate.Split("/")(0)
            strCreateMonth = strCreateDate.Split("/")(1)
        End If
        If Integer.TryParse(strYearB, intYear) Then
            intYear = intYear + 1911
        Else
            intYear = 0
        End If
        If Not Integer.TryParse(strMonthB, intMonth) Then
            intMonth = 0
        End If
        If Not Integer.TryParse(strDayB, intDay) Then
            intDay = 0
        End If

        strCustID = Factory.TrimToString(strCustID)
        strCustName = TrimToString(strCustName)
        strPID = TrimToString(strPID)
        strPhone = TrimToString(strPhone)

        Dim sb As New StringBuilder
        sb.Append(" SELECT * ")
        sb.Append(" , ISNULL((SELECT COUNT(*) FROM ord010 WHERE cust_id = customer.cust_id),0) As OrderCount ")
        sb.Append(" FROM customer ")
        sb.Append(" WHERE 1 = 1 ")
        If Not String.IsNullOrEmpty(strCustID) Then
            sb.Append(String.Format(" AND cust_id like '%{0}%' ", strCustID))
        End If
        If Not String.IsNullOrEmpty(strCustName) Then
            sb.Append(String.Format(" AND CONVERT(varchar, cust_name) like '%{0}%' ", strCustName))
        End If
        If Not String.IsNullOrEmpty(strPID) Then
            sb.Append(String.Format(" AND national_id like '%{0}%' ", strPID))
        End If
        If Not String.IsNullOrEmpty(strPhone) Then
            Select Case strPhoneType
                Case "M"
                    sb.Append(String.Format(" AND phone_mobile like '%{0}%' ", strPhone))
                Case "O"
                    sb.Append(String.Format(" AND phone_work like '%{0}%' ", strPhone))
                Case "H"
                    sb.Append(String.Format(" AND phone_home like '%{0}%' ", strPhone))
            End Select
        End If
        If intYear > 0 Then
            sb.Append(String.Format(" AND YEAR(birthday) = {0} ", intYear))
        End If
        If intMonth > 0 Then
            sb.Append(String.Format(" AND MONTH(birthday) = {0} ", intMonth))
        End If
        If intDay > 0 Then
            sb.Append(String.Format(" AND DAY(birthday) = {0} ", intDay))
        End If
        If Not String.IsNullOrEmpty(strCreateDate) Then
            sb.Append(String.Format(" AND YEAR(create_date) = {0} AND MONTH(create_date) = {1} ", strCreateYear, strCreateMonth))
        End If
        lst = SQLtoLinqCollection(Of customer)(sb.ToString()).OrderBy(Function(p) p.cust_id).ToList

        Return lst
    End Function

    Function GetCustomersByCategory(ByVal strCat As String) As List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.customers.Where(Function(p) strCat = "ALL" OrElse p.cat_code = strCat).ToList

            For Each item In retVal
                If item.birthday.HasValue Then
                    Dim syear As String = (Convert.ToDateTime(item.birthday).Year - 1911).ToString()
                    Dim sMonth As String = Convert.ToDateTime(item.birthday).Month.ToString().PadLeft(2, "0")
                    Dim sDay As String = Convert.ToDateTime(item.birthday).Day.ToString().PadLeft(2, "0")
                    item.sBirthday = String.Format("{0}/{1}/{2}", syear, sMonth, sDay)
                End If
            Next

            Return retVal
        End Using
    End Function

    Function GetCustomersBySourceFrom(ByVal strSource As String, ByVal other As String, ByVal not_order As Boolean) As List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            If String.IsNullOrEmpty(other) Then
                other = ""
            End If
            Dim retVal = db.customers.Where(Function(p) (strSource = "ALL" OrElse (strSource = "其他" AndAlso (String.IsNullOrEmpty(other) OrElse p.source_from_other.Contains(other))) OrElse (strSource <> "其他" AndAlso p.source_from = strSource)) _
                                                AndAlso (Not not_order OrElse (db.ord010s.Where(Function(pp) pp.cust_id = p.cust_id).Count = 0)) _
                                                ).ToList()
            Return retVal
        End Using
    End Function

    Function GetCustomersByUnTrans() As List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = (From cust In db.customers _
                         Where Not db.ord010s.Where(Function(p) p.cust_id = cust.cust_id).Any _
                         Select cust).ToList()

            Dim pkey_nonorder_cat As Guid
            Dim create_id As String
            Dim emps = db.empp010s.ToList
            Dim nonordercatList = db.customer_nonorder_cats.ToList
            For Each item In retVal
                pkey_nonorder_cat = Guid.Empty

                If item.pkey_nonorder_cat.HasValue Then
                    pkey_nonorder_cat = item.pkey_nonorder_cat
                End If

                If pkey_nonorder_cat <> Guid.Empty Then
                    Dim qryCat = nonordercatList.Where(Function(p) p.pkey_nonorder_cat = pkey_nonorder_cat).FirstOrDefault
                    If qryCat IsNot Nothing Then
                        item.nonorder_cat = qryCat.nonorder_cat
                    End If
                End If
                If item.birthday.HasValue Then
                    Dim syear As String = (Convert.ToDateTime(item.birthday).Year - 1911).ToString()
                    Dim sMonth As String = Convert.ToDateTime(item.birthday).Month.ToString().PadLeft(2, "0")
                    Dim sDay As String = Convert.ToDateTime(item.birthday).Day.ToString().PadLeft(2, "0")
                    item.sBirthday = String.Format("{0}/{1}/{2}", syear, sMonth, sDay)
                End If

                create_id = item.create_id
                If Not String.IsNullOrEmpty(create_id) Then
                    Dim qryEmp = emps.Where(Function(p) p.emp_id = create_id).FirstOrDefault
                    If qryEmp IsNot Nothing Then
                        item.create_name = qryEmp.emp_name
                    End If
                End If
            Next
            Return retVal
        End Using
    End Function

    Function GetCustomersByUnTransInSixMonth(intOrderYear As Integer? _
                                             , pkey_root As Guid?, master_no As String, item_no As String _
                                                                               , detail_no As String _
                                                                               , prod_no As String) As List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New System.Text.StringBuilder
            sb.Append(" SELECT cust.*  ")
            sb.Append(" , (SELECT TOP 1 create_date FROM ord010 WHERE cust_id = cust.cust_id ORDER BY create_date DESC) as last_order_date ")
            sb.Append(" , (SELECT TOP 1 order_num FROM ord010 WHERE cust_id = cust.cust_id ORDER BY create_date DESC) as last_order_num ")
            sb.Append(" FROM customer cust ")
            sb.Append(" WHERE not exists(select * from ord010 where cust_id = cust.cust_id and create_date >= DATEADD(M,-6,GetDate())) ")
            If intOrderYear.HasValue Then
                Dim svrDate = Factory.ServerDateTime
                Dim d = svrDate.AddYears(-intOrderYear)
                sb.Append(String.Format(" AND exists(select * from ord010 where cust_id = cust.cust_id and create_date >= DATEADD(Year,-{0},GetDate())) ", intOrderYear))
            End If
            sb.Append(" AND cust.frequenter_date IS NOT NULL ")

            sb.Append(" AND EXISTS( ")
            sb.Append(" SELECT * FROM ord010 ord  ")
            sb.Append(" WHERE cust_id = cust.cust_id ")
            If Not String.IsNullOrEmpty(prod_no) Then
                sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord020_items WHERE orderP_num = ord.order_num AND prod_no = '{0}') ", prod_no))
            End If
            If Not String.IsNullOrEmpty(detail_no) Then
                sb.Append(" AND EXISTS( ")
                sb.Append(" SELECT * FROM ord010_items WHERE orderH_num = ord.order_num ")
                sb.Append(String.Format(" AND heal_detail_no = '{0}' ", detail_no))
                sb.Append(" )")
            ElseIf Not String.IsNullOrEmpty(item_no) Then
                sb.Append(" AND EXISTS( ")
                sb.Append(" SELECT * FROM ord010_items itm ")
                sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
                sb.Append(" WHERE itm.orderH_num = ord.order_num ")
                sb.Append(String.Format(" AND dtl.heal_item_no  = '{0}' ", item_no))
                sb.Append(" )")
            ElseIf Not String.IsNullOrEmpty(master_no) Then
                sb.Append(" AND EXISTS( ")
                sb.Append(" SELECT * FROM ord010_items itm ")
                sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
                sb.Append(" JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no ")
                sb.Append(" WHERE itm.orderH_num = ord.order_num ")
                sb.Append(String.Format(" AND hitm.heal_no  = '{0}' ", master_no))
                sb.Append(" )")
            ElseIf pkey_root.HasValue Then
                sb.Append(" AND EXISTS( ")
                sb.Append(" SELECT * FROM ord010_items itm ")
                sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
                sb.Append(" JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no ")
                sb.Append(" JOIN heal_master mst ON mst.heal_no = hitm.heal_no ")
                sb.Append(" WHERE itm.orderH_num = ord.order_num ")
                sb.Append(String.Format(" AND mst.pkey_root  = '{0}' ", pkey_root.Value.ToString()))
                sb.Append(" )")
            End If
            sb.Append(" ) ")

            Dim retVal = SQLtoLinqCollection(Of customer)(sb.ToString())
            Dim cust_id As String = ""
            For Each item In retVal
                cust_id = item.cust_id
                If item.birthday.HasValue Then
                    Dim syear As String = (Convert.ToDateTime(item.birthday).Year - 1911).ToString()
                    Dim sMonth As String = Convert.ToDateTime(item.birthday).Month.ToString().PadLeft(2, "0")
                    Dim sDay As String = Convert.ToDateTime(item.birthday).Day.ToString().PadLeft(2, "0")
                    item.sBirthday = String.Format("{0}/{1}/{2}", syear, sMonth, sDay)
                End If
            Next
            Return retVal
        End Using
    End Function

    Function GetOldCustRecallOrders(cust_id As String, intOrderYear As Integer? _
                                             , pkey_root As Guid?, master_no As String, item_no As String _
                                                                               , detail_no As String _
                                                                               , prod_no As String) As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New System.Text.StringBuilder
            sb.Append(" SELECT ord.*  ")
            sb.Append(" ,emp.emp_name as create_name ")
            sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num), 0) as payment ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            sb.Append(String.Format(" WHERE ord.cust_id = '{0}' ", cust_id))
            Dim svrDate = Factory.ServerDateTime
            If intOrderYear.HasValue Then
                Dim d = svrDate.AddYears(-intOrderYear)
                sb.Append(String.Format(" AND ord.create_date >= DATEADD(Year,-{0},GetDate()) ", intOrderYear))
            End If

            If Not String.IsNullOrEmpty(prod_no) Then
                sb.Append(String.Format(" AND EXISTS(SELECT * FROM ord020_items WHERE orderP_num = ord.order_num AND prod_no = '{0}') ", prod_no))
            End If

            'If Not String.IsNullOrEmpty(detail_no) Then
            '    sb.Append(" AND EXISTS( ")
            '    sb.Append(" SELECT * FROM ord010_items WHERE orderH_num = ord.order_num ")
            '    sb.Append(String.Format(" AND heal_detail_no = '{0}' ", detail_no))
            '    sb.Append(" )")
            'ElseIf Not String.IsNullOrEmpty(item_no) Then
            '    sb.Append(" AND EXISTS( ")
            '    sb.Append(" SELECT * FROM ord010_items itm ")
            '    sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
            '    sb.Append(" WHERE itm.orderH_num = ord.order_num ")
            '    sb.Append(String.Format(" AND dtl.heal_item_no  = '{0}' ", item_no))
            '    sb.Append(" )")
            'ElseIf Not String.IsNullOrEmpty(master_no) Then
            '    sb.Append(" AND EXISTS( ")
            '    sb.Append(" SELECT * FROM ord010_items itm ")
            '    sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
            '    sb.Append(" JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no ")
            '    sb.Append(" WHERE itm.orderH_num = ord.order_num ")
            '    sb.Append(String.Format(" AND hitm.heal_no  = '{0}' ", master_no))
            '    sb.Append(" )")
            'ElseIf pkey_root.HasValue Then
            '    sb.Append(" AND EXISTS( ")
            '    sb.Append(" SELECT * FROM ord010_items itm ")
            '    sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
            '    sb.Append(" JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no ")
            '    sb.Append(" JOIN heal_master mst ON mst.heal_no = hitm.heal_no ")
            '    sb.Append(" WHERE itm.orderH_num = ord.order_num ")
            '    sb.Append(String.Format(" AND mst.pkey_root  = '{0}' ", pkey_root.Value.ToString()))
            '    sb.Append(" )")
            'End If

            Dim retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())

            Return retVal.OrderByDescending(Function(p) p.create_date).ToList()
        End Using
    End Function

    Function GetCustomersByBirthMonth(ByVal intBirthMonth As Integer) As List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT c.* ")
            sb.Append(" , (SELECT TOP 1 create_date FROM ord010 WHERE cust_id = c.cust_id ORDER BY create_date DESC) as last_order_date ")
            sb.Append(" , (SELECT TOP 1 order_num FROM ord010 WHERE cust_id = c.cust_id ORDER BY create_date DESC) as last_order_num ")
            sb.Append(" FROM customer c ")
            sb.Append(String.Format(" WHERE MONTH(c.birthday) = {0} ", intBirthMonth))
            Dim retVal = SQLtoLinqCollection(Of customer)(sb.ToString())
            For Each item In retVal
                If item.birthday.HasValue Then
                    Dim syear As String = (Convert.ToDateTime(item.birthday).Year - 1911).ToString()
                    Dim sMonth As String = Convert.ToDateTime(item.birthday).Month.ToString().PadLeft(2, "0")
                    Dim sDay As String = Convert.ToDateTime(item.birthday).Day.ToString().PadLeft(2, "0")
                    Select Case CI.Name.ToLower
                        Case "zh-tw"
                            item.sBirthday = String.Format("民國{0}年{1}月{2}日", syear, sMonth, sDay)
                        Case Else
                            item.sBirthday = item.birthday.Value.ToString("yyyy年MM月dd日")
                    End Select

                End If
            Next
            retVal.Sort(New BirthdayComp)
            Return retVal
        End Using
    End Function
    Class BirthdayComp
        Implements System.Collections.Generic.IComparer(Of customer)
        Public Function Compare(x As customer, y As customer) As Integer Implements IComparer(Of customer).Compare
            If x.birthday.HasValue AndAlso y.birthday.HasValue Then
                If x.birthday.Value.Month = y.birthday.Value.Month Then
                    If x.birthday.Value.Day = y.birthday.Value.Day Then
                        Return x.birthday.Value.Year - y.birthday.Value.Year
                    Else
                        Return x.birthday.Value.Day - y.birthday.Value.Day
                    End If
                Else
                    Return x.birthday.Value.Month - y.birthday.Value.Month
                End If
            Else
                Return 0
            End If
        End Function
    End Class

    Function GetCustomersByOrderDate(ByVal dateFrom As Date, ByVal dateEnd As Date) As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT ord.* ")
            sb.Append(" , payable_amount - ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num),0) as balance ")
            sb.Append(" , cust.cust_name ")
            sb.Append(" , emp.emp_name as create_name ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = ord.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            sb.Append(" WHERE 1 = 1 ")
            sb.Append(String.Format(" AND CONVERT(date,ord.create_date) >= '{0}' ", dateFrom.ToString("yyyy/MM/dd")))
            sb.Append(String.Format(" AND CONVERT(date, ord.create_date) <= '{0}' ", dateEnd.ToString("yyyy/MM/dd")))

            Dim retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())

            'Dim strName As String = ""
            'Dim intPayableAmount As Integer = 0
            'Dim intPaidAmount As Integer = 0
            'Dim ordNum As String
            'For Each item In retVal
            '    ordNum = item.order_num
            '    intPayableAmount = item.payable_amount
            '    intPaidAmount = 0
            '    Dim paidObj = (From p In db.ord010_payments Where p.order_num = ordNum Select p.amount)
            '    For Each amt In paidObj
            '        Try
            '            intPaidAmount += amt
            '        Catch ex As Exception
            '            Dim aasdf As String = ex.Message
            '        End Try
            '    Next

            '    item.balance = intPayableAmount - intPaidAmount
            '    strName = item.cust_id
            '    If Not String.IsNullOrEmpty(strName) Then
            '        Dim cust = db.customers.Where(Function(p) p.cust_id = strName).FirstOrDefault
            '        If cust IsNot Nothing Then
            '            item.cust_name = cust.cust_name
            '        End If
            '    End If
            '    strName = item.create_id
            '    If Not String.IsNullOrEmpty(strName) Then
            '        Dim emp = db.empp010s.Where(Function(p) p.emp_id = strName).FirstOrDefault
            '        If emp IsNot Nothing Then
            '            item.create_name = emp.emp_name
            '        End If
            '    End If
            'Next
            Return retVal
        End Using
    End Function

    Function GetCustomersByOrderAmount(ByVal startDate As Date, ByVal endDate As Date, ByVal startAmount As String, ByVal endAmount As String) As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim intStartAmount As Integer = 0, intEndAmount As Integer = 0
            If Not String.IsNullOrEmpty(startAmount) AndAlso IsNumeric(startAmount) Then
                intStartAmount = Convert.ToInt32(startAmount)
            End If

            If Not String.IsNullOrEmpty(endAmount) AndAlso IsNumeric(endAmount) Then
                intEndAmount = Convert.ToInt32(endAmount)
            End If
            Dim sb As New StringBuilder
            sb.Append(" SELECT ord.* ")
            sb.Append(" , payable_amount - ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num),0) as balance ")
            sb.Append(" , cust.cust_name ")
            sb.Append(" , emp.emp_name as create_name ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" LEFT JOIN customer cust ON cust.cust_id = ord.cust_id ")
            sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id ")
            sb.Append(" WHERE 1 = 1 ")
            If Not String.IsNullOrEmpty(startAmount) Then
                sb.Append(String.Format(" AND ord.payable_amount >= {0} ", startAmount))
            End If
            If Not String.IsNullOrEmpty(endAmount) Then
                sb.Append(String.Format(" AND ord.payable_amount <= {0} ", endAmount))
            End If
            If Not String.IsNullOrEmpty(startDate) Then

            End If
            sb.Append(String.Format(" AND CONVERT(date,ord.create_date) >= '{0}' ", startDate.ToString("yyyy/MM/dd")))
            sb.Append(String.Format(" AND CONVERT(date, ord.create_date) <= '{0}' ", endDate.ToString("yyyy/MM/dd")))




            Dim retVal = SQLtoLinqCollection(Of ord010)(sb.ToString())

            'db.ord010s.Where(Function(p) (String.IsNullOrEmpty(startAmount) OrElse p.payable_amount >= intStartAmount) _
            '                                                AndAlso (String.IsNullOrEmpty(endAmount) OrElse p.payable_amount <= intEndAmount) _
            '                                                AndAlso p.create_date >= startDate AndAlso p.create_date < endDate.AddDays(1) _
            '                                              ).ToList()
            'Dim strName As String = ""
            'Dim intPayableAmount As Integer = 0
            'Dim intPaidAmount As Integer = 0
            'Dim ordNum As String
            'For Each item In retVal
            '    ordNum = item.order_num
            '    intPayableAmount = item.payable_amount
            '    intPaidAmount = 0
            '    Dim paidObj = (From p In db.ord010_payments Where p.order_num = ordNum Select p.amount)
            '    For Each amt In paidObj
            '        Try
            '            intPaidAmount += amt
            '        Catch ex As Exception
            '            Dim aasdf As String = ex.Message
            '        End Try
            '    Next

            '    item.balance = intPayableAmount - intPaidAmount
            '    strName = item.cust_id
            '    If Not String.IsNullOrEmpty(strName) Then
            '        Dim cust = db.customers.Where(Function(p) p.cust_id = strName).FirstOrDefault
            '        If cust IsNot Nothing Then
            '            item.cust_name = cust.cust_name
            '        End If
            '    End If
            '    strName = item.create_id
            '    If Not String.IsNullOrEmpty(strName) Then
            '        Dim emp = db.empp010s.Where(Function(p) p.emp_id = strName).FirstOrDefault
            '        If emp IsNot Nothing Then
            '            item.create_name = emp.emp_name
            '        End If
            '    End If
            'Next
            Return retVal.OrderBy(Function(p) p.create_date).ToList()
        End Using
    End Function

    Function GetCustomersByCriteria(ByVal strCustID As String _
        , ByVal strCustName As String _
        , ByVal strBYear As String _
        , ByVal strBMonth As String _
        , ByVal strBDay As String _
        , ByVal strPhone As String _
        , ByVal strEmail As String _
        , ByVal strAddress As String,
                                    portraitContract As Boolean?,
                                    portraitContractDescription As String,
                                    accountDisabled As Boolean?) As List(Of customer)

        Dim db As New BeautyDCDataContext(ConnStr)
        Dim lst As New List(Of customer)
        Dim intYear As Integer = IIf(String.IsNullOrEmpty(strBYear), 0, strBYear)
        Dim intMonth As Integer = IIf(String.IsNullOrEmpty(strBMonth), 0, strBMonth)
        Dim intDay As Integer = IIf(String.IsNullOrEmpty(strBDay), 0, strBDay)
        'Dim strCreateYear As String = "", strCreateMonth As String = ""

        'If Not String.IsNullOrEmpty(strBirthday) Then
        '    Dim dte As New DateTime(strBirthday)

        'End If
        'If Integer.TryParse(strYearB, intYear) Then
        '    intYear = intYear + 1911
        'Else
        '    intYear = 0
        'End If
        'If Not Integer.TryParse(strMonthB, intMonth) Then
        '    intMonth = 0
        'End If
        'If Not Integer.TryParse(strDayB, intDay) Then
        '    intDay = 0
        'End If

        strCustID = Factory.TrimToString(strCustID)
        strCustName = TrimToString(strCustName)
        strPhone = TrimToString(strPhone)

        lst = db.customers.Where(Function(p) (String.IsNullOrEmpty(strCustID) OrElse p.cust_id.Contains(strCustID)) _
        AndAlso (String.IsNullOrEmpty(strCustName) OrElse p.cust_name.Contains(strCustName)) _
        AndAlso (String.IsNullOrEmpty(strPhone) OrElse p.phone_mobile.Contains(strPhone) OrElse p.phone_home.Contains(strPhone) OrElse p.phone_work.Contains(strPhone)) _
        AndAlso (
        (String.IsNullOrEmpty(strBYear) OrElse Convert.ToDateTime(p.birthday).Year = intYear) _
        AndAlso (String.IsNullOrEmpty(strBMonth) OrElse Convert.ToDateTime(p.birthday).Month = intMonth) _
        AndAlso (String.IsNullOrEmpty(strBDay) OrElse Convert.ToDateTime(p.birthday).Day = intDay)
        ) _
        AndAlso (String.IsNullOrEmpty(strEmail) OrElse p.email.ToUpper().Contains((strEmail & "").ToUpper())) _
        AndAlso (String.IsNullOrEmpty(strAddress) OrElse p.address.Contains(strAddress)) _
        AndAlso (Not portraitContract.Value OrElse (p.PortraitContract.HasValue AndAlso p.PortraitContract.Value)) _
        AndAlso (String.IsNullOrEmpty(portraitContractDescription) OrElse p.PortraitContractDescription.Contains(portraitContractDescription)) _
        AndAlso (Not accountDisabled.Value OrElse (p.account_disabled))
        ).ToList

        For Each item In lst
            If item.birthday.HasValue Then
                Dim syear As String = (Convert.ToDateTime(item.birthday).Year - 1911).ToString()
                Dim sMonth As String = Convert.ToDateTime(item.birthday).Month.ToString().PadLeft(2, "0")
                Dim sDay As String = Convert.ToDateTime(item.birthday).Day.ToString().PadLeft(2, "0")
                item.sBirthday = String.Format("{0}/{1}/{2}", syear, sMonth, sDay)
            End If
        Next
        Return lst
    End Function

    Function CheckExistingPID(ByVal strCustID As String, ByVal strPID As String) As Boolean
        Dim retVal As Boolean = False
        strPID = (strPID & "").ToUpper()
        strCustID = (strCustID & "").ToUpper()
        Using db As New BeautyDCDataContext(ConnStr)
            If String.IsNullOrEmpty(strCustID) Then
                If db.customers.Where(Function(p) (p.national_id & "").ToUpper() = strPID).ToList.Count > 0 Then
                    retVal = True
                End If
            Else
                If db.customers.Where(Function(p) Not (p.cust_id & "").ToUpper().Equals(strCustID) AndAlso (p.national_id & "").ToUpper() = strPID).ToList.Count > 0 Then
                    retVal = True
                End If
            End If

        End Using
        Return retVal
    End Function

    Function UpdateCategory(ByVal custItems As List(Of customer_category)) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.customer_categories
            If qry.Count > 0 Then
                Dim cat_code As String
                For Each item In qry
                    cat_code = item.cat_code
                    Dim catobj = custItems.Where(Function(p) p.cat_code = cat_code).FirstOrDefault
                    If catobj Is Nothing Then
                        Dim numObj = db.num_gens.Where(Function(p) p.num_type = cat_code).FirstOrDefault
                        If numObj IsNot Nothing Then
                            db.num_gens.DeleteOnSubmit(numObj)
                        End If
                    End If
                Next
                db.customer_categories.DeleteAllOnSubmit(qry)
                db.SubmitChanges()
            End If
            db.customer_categories.InsertAllOnSubmit(custItems)
            db.SubmitChanges()

            Dim num_type As String = ""
            For Each item In custItems
                If item.is_num_gen = True Then
                    num_type = item.cat_code
                    Dim qryNumGen = db.num_gens.Where(Function(p) p.num_type = num_type).FirstOrDefault
                    If qryNumGen Is Nothing Then
                        Dim numGenObj As New num_gen
                        numGenObj.num_type = num_type
                        numGenObj.next_num = item.next_num
                        numGenObj.num_format = item.num_format
                        numGenObj.Description = item.cust_cat_name
                        numGenObj.prefix = item.prefix
                        db.num_gens.InsertOnSubmit(numGenObj)
                    Else
                        qryNumGen.next_num = item.next_num
                        qryNumGen.num_format = item.num_format
                        qryNumGen.Description = item.cust_cat_name
                        qryNumGen.prefix = item.prefix
                    End If
                    db.SubmitChanges()
                End If
            Next

        End Using
        Return rs
    End Function

    Shared Function GetCustomerConsult(ByVal pkey As Guid) As customer_consult
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.customer_consults.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry IsNot Nothing Then
                If qry.cust_id IsNot Nothing Then
                    Dim cust = CustFactory.instance.GetCustomer(qry.cust_id)
                    If cust IsNot Nothing Then
                        qry.cust_name = cust.cust_name
                    End If
                End If
            End If
            Return qry
        End Using
    End Function

    Shared Function GetConsultSummary(ByVal cust_id As String, ByVal dd As Date, ByVal dir As Integer) As List(Of customer_consult)
        If dir = -1 Then
            dd = dd.AddDays(1)
        End If
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retval = db.customer_consults.Where(Function(p) p.cust_id = cust_id AndAlso _
                                                        ( _
                                                        (dir = 0 AndAlso p.create_date.Year = dd.Year AndAlso p.create_date.Month = dd.Month AndAlso p.create_date.Day = dd.Day) _
                                                        OrElse (dir = 1 AndAlso p.create_date >= dd) _
                                                        OrElse (dir = -1 AndAlso p.create_date < dd) _
                                                        ) _
                                                        ).ToList()
            For Each item In retval
                If item.cust_id IsNot Nothing Then
                    Dim obj = BeautyBase.CustFactory.instance.GetCustomer(cust_id)
                    If obj IsNot Nothing Then
                        item.cust_name = obj.cust_name
                    End If
                End If
            Next
            Return retval
        End Using
    End Function

    Function UpdateCustomerConsult(ByVal obj As customer_consult) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDAL.BeautyDCDataContext(ConnStr)
                Dim pkey As Guid = obj.pkey
                Dim qry = db.customer_consults.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If qry Is Nothing Then
                    db.customer_consults.InsertOnSubmit(obj)
                Else
                    With qry
                        .subject = obj.subject
                        .comment = obj.comment
                        .create_date = obj.create_date
                    End With
                End If
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
        End Try
        Return rs
    End Function

    Function DeleteCustomerConsult(ByVal pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDAL.BeautyDCDataContext(ConnStr)
                Dim qry = db.customer_consults.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    db.customer_consults.DeleteOnSubmit(qry)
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

    Public Function GetCustomerReason() As List(Of customer_reason)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.customer_reasons.ToList()
        End Using
    End Function

    Public Function GetCustomerSources() As List(Of customer_source)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.customer_sources.OrderBy(Function(p) p.item_no).ToList()
        End Using
    End Function

    Public Shared Function UpdateCustomerSource(ByVal sourceObj As List(Of customer_source)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sourceObj
                    pkey = item.pkey
                    Dim qry = db.customer_sources.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.customer_sources.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .source = item.source
                                If Not item.item_no.HasValue Then
                                    item.item_no = 1
                                End If
                                .item_no = item.item_no
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.customer_sources.InsertOnSubmit(item)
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

    Public Shared Function UpdateNewCustomerSource(ByVal sourceObj As List(Of NewCust_SourceFrom)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sourceObj
                    pkey = item.pkey
                    Dim qry = db.NewCust_SourceFroms.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.NewCust_SourceFroms.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .SourceFrom = item.SourceFrom
                                If Not item.ItemSort.HasValue Then
                                    item.ItemSort = 1
                                End If
                                .ItemSort = item.ItemSort
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.NewCust_SourceFroms.InsertOnSubmit(item)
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

    Public Shared Function UpdateCustomerReason(ByVal sourceObj As List(Of customer_reason)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sourceObj
                    pkey = item.pkey
                    Dim qry = db.customer_reasons.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.deleted Then
                            db.customer_reasons.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .reason = item.reason
                            End With
                        End If
                    Else
                        If item.deleted = False Then
                            db.customer_reasons.InsertOnSubmit(item)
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

    Shared Function UpdateCustAbsentReason(ByVal cust As customer) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim cust_id As String = cust.cust_id
        Dim strAbsentReason As String = cust.reason_absent
        Try
            Using db As New BeautyDAL.BeautyDCDataContext(ConnStr)
                Dim qry = db.customers.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.reason_absent = strAbsentReason
                    db.SubmitChanges()
                Else
                    Throw New Exception("查無客戶資料")
                End If

            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function GetNewCust(ByVal startDate As Date, ByVal endDate As Date, ByVal stype As Integer) As List(Of sp_newcust_searchResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.sp_newcust_search(startDate, endDate, stype).OrderByDescending(Function(p) p.sale_price).ToList()
            'Dim lst = db.customers.Where(Function(p) p.create_date.Year = startDate.Year AndAlso p.create_date.Month >= startDate.Month AndAlso p.create_date.Month <= endDate.Month _
            '                                 AndAlso db.ord010s.Where(Function(pp) pp.create_id = p.create_id).Count > 0).ToList()
            Return lst
        End Using
    End Function

    Public Function GetOldCustSaleStat(ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_get_OldCustSaleStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.sp_get_OldCustSaleStat(yr, mn).ToList()
            Return lst
        End Using
    End Function

    Public Function GetMonthlyNewSourceStat(ByVal yr As Integer, ByVal mn As Integer) As List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sbCust As New StringBuilder
            sbCust.Append(" SELECT cust.* FROM customer cust ")
            sbCust.Append(String.Format(" WHERE EXISTS(SELECT * FROM ord010 WHERE YEAR(create_date) = {0} AND MONTH(create_date) = {1} ", yr, mn))
            sbCust.Append(" AND cust_id = cust.cust_id ")
            sbCust.Append(" AND (cust.frequenter_date IS NULL OR create_date < cust.frequenter_date) ) ")
            Dim lst = Factory.SQLtoLinqCollection(Of customer)(sbCust.ToString())


            Dim sb As New System.Text.StringBuilder
            sb.Append(" DECLARE @yr int, @mon int ")
            sb.Append(" SET @yr = {0} ")
            sb.Append(" SET @mon = {1} ")
            sb.Append(" SELECT cust_id, SUM(order_amount) as order_amount, SUM(order_payment) as order_payment FROM ( ")
            sb.Append(" SELECT ord.cust_id, ord.order_num, sum(ISNULL(payable_amount,0)) order_amount  ")
            sb.Append(" , ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num AND YEAR(create_date) = @yr AND MONTH(create_date) = @mon) , 0) as order_payment ")
            sb.Append(" FROM ord010 ord ")
            sb.Append(" WHERE Year(ord.create_date) = @yr AND MONTH(ord.create_date) = @mon ")
            sb.Append(" GROUP BY ord.cust_id, ord.order_num ) T GROUP BY cust_id ")
            Dim qry = db.ExecuteQuery(Of CustMonthlyAmountPayment)(sb.ToString(), yr, mn).ToList()

            Dim cust_id As String = ""
            For Each item In lst
                cust_id = item.cust_id
                Dim cust = qry.Where(Function(p) p.cust_id = cust_id).FirstOrDefault
                If cust IsNot Nothing Then
                    item.monthlyOrderAmount = cust.order_amount
                    item.monthlyOrderPayment = cust.order_payment
                End If
            Next
            Return lst
        End Using
    End Function

    Public Function TransferCustomerCategory(ByVal cust_id As String, ByVal new_cat As String) As String
        Dim retVal As String = ""
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.sp_cust_change_cat(cust_id, new_cat, retVal)
            End Using
        Catch ex As Exception
            Factory.ShowBalloonTip(ex.Message, "資料轉換錯誤")
            retVal = ""
        End Try

        Return retVal
    End Function

    Public Function UpdateNonOrderReasonCategory(ByVal catObj As List(Of customer_nonorder_cat)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In catObj
                    pkey = item.pkey_nonorder_cat
                    Dim qry = db.customer_nonorder_cats.Where(Function(p) p.pkey_nonorder_cat = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        If item.RecordState = BaseBeauty.enuRecordState.Deleted Then
                            db.customer_nonorder_cats.DeleteOnSubmit(qry)
                        Else
                            With qry
                                .nonorder_cat = item.nonorder_cat
                            End With
                        End If
                    Else
                        If item.RecordState <> BaseBeauty.enuRecordState.Deleted Then
                            db.customer_nonorder_cats.InsertOnSubmit(item)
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

    Public Function GetNonOrderReasonCategory() As List(Of customer_nonorder_cat)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.customer_nonorder_cats.ToList()
            For Each item In retVal
                item.RecordState = BaseBeauty.enuRecordState.None
            Next
            Return retVal
        End Using
    End Function

    Function CheckExistCust(ByVal cust_id As String, ByVal cust_name As String) As Boolean
        Dim retval As Boolean = False
        Using db As New BeautyDCDataContext(ConnStr)
            If String.IsNullOrEmpty(cust_id) Then
                Dim qry = db.customers.Where(Function(p) p.cust_name = cust_name).FirstOrDefault
                If qry IsNot Nothing Then
                    retval = True
                Else
                    retval = False
                End If

            Else
                Dim qry1 = db.customers.Where(Function(p) p.cust_name = cust_name AndAlso p.cust_id <> cust_id).FirstOrDefault
                If qry1 IsNot Nothing Then
                    retval = True
                Else
                    retval = False
                End If
            End If

        End Using
        Return retval
    End Function

    Class CustMonthlyAmountPayment

        Private _cust_id As String
        Public Property cust_id() As String
            Get
                Return _cust_id
            End Get
            Set(ByVal value As String)
                _cust_id = value
            End Set
        End Property

        Private _order_amount As Integer
        Public Property order_amount() As Integer
            Get
                Return _order_amount
            End Get
            Set(ByVal value As Integer)
                _order_amount = value
            End Set
        End Property

        Private _order_payment As Integer
        Public Property order_payment() As Integer
            Get
                Return _order_payment
            End Get
            Set(ByVal value As Integer)
                _order_payment = value
            End Set
        End Property
    End Class

    Function Get客戶生日清單(bdate As Date?) As List(Of customer)
        Dim retVal As New List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            If bdate.HasValue Then
                Dim yr As Integer = bdate.Value.Year
                Dim mon As Integer = bdate.Value.Month
                retVal = db.customers.Where(Function(p) p.birthday.HasValue AndAlso p.birthday.Value.Year = yr AndAlso p.birthday.Value.Month = mon).ToList
            End If

        End Using
        Return retVal
    End Function

    Function GetNewCustSourceFrom() As List(Of NewCust_SourceFrom)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.NewCust_SourceFroms.OrderBy(Function(p) p.ItemSort).ToList
            Return lst
        End Using
    End Function

    Function GetNewCustInput(yr As Integer, mon As Integer, sourceFrom As String) As List(Of NewCust_SourceInput)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT * FROM NewCust_SourceInput ")
            sb.Append(String.Format(" WHERE yr = {0} ", yr))
            sb.Append(String.Format(" AND mon = {0} ", mon))
            If Not String.IsNullOrEmpty(sourceFrom) Then
                sb.Append(String.Format(" AND sourceFrom = '{0}' ", sourceFrom))
            End If
            Dim lst = SQLtoLinqCollection(Of NewCust_SourceInput)(sb.ToString())

            Return lst
        End Using
    End Function

    Function ExistsNewCustData(yr As Integer, mon As Integer, SourceFrom As String) As Boolean
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.NewCust_SourceInputs.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.SourceFrom = SourceFrom).ToList
            If lst.Count > 0 Then
                Return True
            Else
                Return False
            End If
        End Using
    End Function

    Function ImportNewCustSource(yr As Integer, mon As Integer, sourceFrom As String, lst As List(Of NewCust_SourceInput)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.NewCust_SourceInputs.Where(Function(p) p.yr = yr AndAlso p.mon = mon AndAlso p.SourceFrom = sourceFrom).ToList
                If qryOld.Count > 0 Then
                    db.NewCust_SourceInputs.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                db.NewCust_SourceInputs.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Function GetSimpleCustomers(custId As String, custName As String, phone As String, dob As Date?) As List(Of customer)
        Dim retVal As New List(Of customer)
        Dim strQry As New StringBuilder
        strQry.Append(" SELECT * FROM customer ")
        strQry.Append(" WHERE 1=1 ")
        If Not String.IsNullOrEmpty(custId) Then
            strQry.Append(String.Format(" AND cust_id = '{0}' ", custId))
        End If
        If Not String.IsNullOrEmpty(custName) Then
            strQry.Append(String.Format(" AND CONVERT(varchar,cust_name) like '%{0}%' ", custName))
        End If
        If Not String.IsNullOrEmpty(phone) Then
            strQry.Append(" AND ( ")
            strQry.Append(String.Format(" phone_mobile like '%{0}%' ", phone))
            strQry.Append(String.Format(" OR phone_work like '%{0}%' ", phone))
            strQry.Append(String.Format(" OR phone_home like '%{0}%' ", phone))
            strQry.Append(" ) ")
        End If
        If dob.HasValue Then
            strQry.Append(String.Format(" AND birthday = '{0}' ", dob.Value.ToString("yyyy/MM/dd")))
        End If

        retval = SQLtoLinqCollection(Of customer)(strQry.ToString())

        Return retVal
    End Function

    Public Function GetCustomerList(AccountDisabled As Boolean?) As List(Of customer)
        Dim retVal As New List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            If AccountDisabled.HasValue Then
                retVal = db.customers.Where(Function(p) p.account_disabled = AccountDisabled.Value).ToList
            Else
                retVal = db.customers.ToList
            End If

            For Each item In retVal
                item.cust_name = item.cust_name & ""
            Next
        End Using

        Return retVal.OrderBy(Function(p) p.cust_id).ToList()
    End Function

    Public Function GetCustomerListByCustomerNames(custNames As List(Of String)) As List(Of customer)
        Dim retVal As New List(Of customer)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.customers.Where(Function(p) custNames.Contains(p.cust_name)).ToList()
        End Using

        Return retVal.OrderBy(Function(p) p.cust_id).ToList()
    End Function

    Public Function GetIndexCustomerList() As List(Of IndexedCustomer)
        Dim retVal As New List(Of IndexedCustomer)
        Using db As New ImageDataClassesDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT tt.*, c.birthday FROM ( ")
            sb.Append(" SELECT a.str_val as cust_id, b.str_val as cust_name, COUNT(a.toc_id) file_count FROM img_prop_val a ")
            sb.Append(" LEFT JOIN img_prop_val b ON b.toc_id = a.toc_id AND b.prop_name = '客戶姓名' ")
            sb.Append(" JOIN img_toc t ON t.toc_id = a.toc_id ")
            sb.Append(" WHERE a.prop_name = '客戶編號' ")
            sb.Append(" AND ISNULL(t.is_deleted,0) = 0 ")
            sb.Append(" GROUP BY a.str_val, b.str_val ")
            sb.Append(" ) TT ")
            sb.Append(" LEFT JOIN customer c ON c.cust_id = tt.cust_id ")

            retVal = db.ExecuteQuery(Of IndexedCustomer)(sb.ToString()).ToList()

        End Using

        Return retVal.OrderBy(Function(p) p.cust_id).ToList()
    End Function

    Public Function GetCustomerOrders(custID As String) As List(Of ord010)
        Dim retVal As New List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.ord010s.Where(Function(p) p.cust_id = custID).ToList()
        End Using

        Return retVal
    End Function

    Public Function GetCustomersByEditorConditions(custName As String,
                                                   startDate As Date?, endDate As Date?) _
                                                   As List(Of customer)

        Dim retVal As New List(Of customer)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT c.*, ")
        sb.Append(" (SELECT MIN(StartDateTime) FROM appointments WHERE event_name = '新客諮詢' AND cust_id = c.cust_id) As NewCustomerInqueryDate ")
        sb.Append(" From customer c ")
        sb.Append(" Where 1 = 1 ")
        If Not String.IsNullOrEmpty(custName) Then
            sb.Append(String.Format(" And c.cust_name Like '%{0}%' ", custName))
        End If

        If startDate.HasValue Then
            sb.Append(String.Format(" AND CONVERT(date,c.create_date) >= '{0}' ", startDate.Value.ToString("MM/dd/yyyy")))
        End If

        If endDate.HasValue Then
            sb.Append(String.Format(" AND CONVERT(date,c.create_date) <= '{0}' ", endDate.Value.ToString("MM/dd/yyyy")))
        End If



        retVal = Factory.SQLtoLinqCollection(Of customer)(sb.ToString())

        Return retVal
    End Function

    Public Function UpdateFromEditor(custID As String, editorName As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim cust = db.customers.FirstOrDefault(Function(c) c.cust_id = custID)
                If cust IsNot Nothing Then
                    cust.FromEditor = True
                    cust.FromEditorName = editorName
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

    Public Function GetCustomerDistributionCustomer(dateFrom As Date, dateEnd As Date, createID As String, editorName As String, orderStatus As String) As List(Of sp_GetCustomerDistributionCustomerDateRangeResult)
        Dim retVal As New List(Of sp_GetCustomerDistributionCustomerDateRangeResult)
        Using db As New BeautyDCDataContext(ConnStr)

            retVal = db.sp_GetCustomerDistributionCustomerDateRange(dateFrom, dateEnd, createID, editorName, orderStatus).ToList()

        End Using
        Return retVal
    End Function

    Public Function ProcessLocalCustomerDistributionCustomerInput(tokenID As Guid, lst As List(Of CustomerDistributionCustomerInput)) As List(Of CustomerDistributionCustomerInput)
        Dim retVal As New List(Of CustomerDistributionCustomerInput)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CustomerDistributionCustomerInputs.InsertAllOnSubmit(lst)
            db.SubmitChanges()
            db.sp_ProcessCustomerDistributionCustomerInput(tokenID)
            db.SubmitChanges()
        End Using

        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CustomerDistributionCustomerInputs.Where(Function(p) p.TokenID = tokenID AndAlso p.CustID <> "").ToList()
        End Using
        'retVal = db.ExecuteQuery(Of CustomerDistributionCustomerInput)("SELECT * FROM CustomerDistributionCustomerInput WHERE TokenID = {0} AND ISNULL(CustID,'') <> '' ", tokenID).ToList()

        Return retVal
    End Function

    Public Function GetPortraitContractCustomersByHealNo(masterNo As String, itemNo As String, detailNo As String) As List(Of customer)
        Dim sb As New StringBuilder
        sb.Append(" DECLARE @MasterNo varchar(20),@ItemNo varchar(20),@DetailNo varchar(20) ")
        sb.Append(" SET @MasterNo = '{0}' ")
        sb.Append(" SET @ItemNo = '{1}' ")
        sb.Append(" SET @DetailNo = '{2}' ")
        sb.append(" Select c.*, ")
        sb.Append(" COALESCE(c.phone_mobile,c.phone_home,c.phone_work) as phone, ")
        sb.Append(" o.order_num,  ")
        sb.Append(" itm.full_name as item_name ")
        sb.Append(" FROM ord010 o ")
        sb.Append(" JOIN customer c ON c.cust_id = o.cust_id ")
        sb.Append(" JOIN ord010_items itm ON itm.orderH_num = o.order_num ")
        sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no ")
        sb.Append(" JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no ")
        sb.Append(" WHERE ISNULL(c.PortraitContract,0) = 1 ")
        sb.Append(" And 1 = Case When ISNULL(@detailNo,'') = '' THEN 1 ")
        sb.Append(" WHEN ISNULL(@detailNo,'') <> '' AND dtl.heal_detail_no = @DetailNo THEN 1 ")
        sb.Append(" ELSE 0 END ")
        sb.Append(" AND 1 = CASE WHEN ISNULL(@itemNo,'') = '' THEN 1 ")
        sb.Append(" WHEN ISNULL(@itemNo,'') <> '' AND dtl.heal_item_no = @itemNo THEN 1 ")
        sb.Append(" ELSE 0 END ")
        sb.Append(" AND 1 = CASE WHEN ISNULL(@masterNo,'') = '' THEN 1 ")
        sb.append(" WHEN ISNULL(@masterNo,'') <> '' AND hitm.heal_no = @masterNo THEN 1 ")
        sb.Append(" ELSE 0 END ")

        Dim retVal = Factory.SQLtoLinqCollection(Of customer)(String.Format(sb.ToString(), masterNo, itemNo, detailNo))
        Return retVal
    End Function

    Public Function UpdatePortraitOperationName(sender As List(Of customer)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    Dim custID = item.cust_id
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = db.customers.FirstOrDefault(Function(c) c.cust_id = custID)
                            If qry IsNot Nothing Then
                                qry.PortraitOperationName = item.PortraitOperationName
                            End If
                    End Select
                Next
                db.SubmitChanges()
            End Using

            For Each item In sender
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message

        End Try
        Return rs
    End Function

    Public Function UpdateCustomerServicePlans(sender As CustomerServicePlan) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            db.CustomerServicePlans.InsertOnSubmit(sender)
            db.SubmitChanges()
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function GetCustomerServicePlans(empID As String, serviceDate As Date) As List(Of CustomerServicePlan)
        Dim retVal As New List(Of CustomerServicePlan)
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            sb.Append(" SELECT * FROM CustomerServicePlan ")
            sb.Append(" WHERE 1=1 ")
            sb.Append(String.Format(" AND EmpID = '{0}' ", empID))
            sb.Append(String.Format(" AND ServiceDate = '{0}' ", serviceDate.ToString("yyyy/MM/dd")))
            'If Not String.IsNullOrEmpty(custID) Then
            '    sb.Append(String.Format(" AND CustID = '{0}' ", custID))
            'End If
            Dim a As New CustomerServicePlan
            retVal = db.ExecuteQuery(Of CustomerServicePlan)(sb.ToString()).ToList()
        Catch ex As Exception

        End Try

        Return retVal
    End Function

    Public Function GetCustomerServicePlans(empID As String, dateFrom As Date?, dateEnd As Date?, Optional custID As String = "") As List(Of CustomerServicePlan)
        Dim retVal As New List(Of CustomerServicePlan)
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()

            sb.Append(String.Format(" DECLARE @empID nvarchar(30) = '{0}' ", empID))
            sb.Append(" DECLARE @dateFrom DATE ")
            If dateFrom.HasValue Then
                sb.Append(String.Format(" SET @dateFrom = '{0}' ", dateFrom.Value.ToString("yyyy/MM/dd")))
            End If
            sb.Append(" DECLARE @dateEnd DATE ")
            If dateEnd.HasValue Then
                sb.Append(String.Format(" SET @dateEnd = '{0}' ", dateEnd.Value.ToString("yyyy/MM/dd")))
            End If

            sb.Append(" Select pkey,EmpID,EmpName,ServiceDateTime,ServiceDate,ServiceTime,CustID,CustName,ServicePurpose,ItemNo,ItemName,DoctorID,DoctorName,CheckIn,CreateUser,CreateDate, ")
            sb.Append(" Case WHEN EXISTS(SELECT * FROM record_item ri ")
            sb.Append(" Join record_order_item roi ON roi.record_id = ri.record_id ")
            sb.Append(" Join ord010_items itm ON itm.pkey = roi.item_id ")
            sb.Append(" Join ord010 ord ON ord.order_num = itm.orderH_num ")
            sb.Append(" WHERE ord.cust_id = sp.CustID ")
            sb.Append(" And ri.execute_date >= sp.ServiceDate ")
            sb.Append(" And itm.heal_detail_no Like sp.ItemNo + '%') AND sp.ServicePurpose = '消耗療程' ")
            sb.Append(" THEN '無療程記錄' ELSE '' END As Comment ")
            sb.Append(" From CustomerServicePlan sp ")
            sb.Append(" Where empID = @empID ")
            If dateFrom.HasValue AndAlso dateEnd.HasValue Then
                sb.Append(" And ServiceDate BETWEEN @dateFrom And @dateEnd ")
            End If
            If Not String.IsNullOrEmpty(custID) Then
                sb.Append(String.Format(" And CustID = '{0}' ", custID))
            End If
            sb.Append(" ORDER BY ServiceDateTime ")


            retVal = db.ExecuteQuery(Of CustomerServicePlan)(sb.ToString()).ToList()
        Catch ex As Exception

        End Try

        Return retVal
    End Function


    Public Function DeleteCustomerServicePlan(pkey As Guid) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim item = db.CustomerServicePlans.FirstOrDefault(Function(p) p.pkey = pkey)
            If item IsNot Nothing Then
                db.CustomerServicePlans.DeleteOnSubmit(item)
                db.SubmitChanges()
            End If
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function UpdateCustomerServicePlanCheckIn(sender As CustomerServicePlan) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim pkey = sender.pkey
            Dim sp = db.CustomerServicePlans.FirstOrDefault(Function(p) p.pkey = pkey)
            If sp IsNot Nothing Then
                sp.CheckIn = sender.CheckIn
                db.SubmitChanges()
            End If

        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function

    Public Function Update客戶銷毀(sender As List(Of sp_CustInfoRetQryResult)) As ReturnStatus
        Dim retVal As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            Dim qryCust = db.customers.ToList()
            For Each obj In sender
                If obj.IsModified Then
                    Dim cust_id = obj.cust_id
                    Dim cust = qryCust.FirstOrDefault(Function(f) f.cust_id = cust_id)
                    If cust IsNot Nothing Then
                        cust.doc_disposed = obj.doc_disposed
                        cust.doc_retained = obj.doc_retained
                        cust.doc_retained_reason = obj.doc_retained_reason
                        cust.doc_retained_user = obj.doc_retained_user
                        cust.doc_retained_date = obj.doc_retained_date
                    End If

                    obj.IsModified = False
                End If
            Next

            db.SubmitChanges()
            retVal.IsSuccess = True

        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try

        Return retVal
    End Function
End Class
