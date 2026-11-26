Imports BeautyBase.Factory
Imports BeautyDAL
Imports System.Text

Public Class LookupFactory
    Public Shared sys_ColorList As List(Of sys_color)

    Shared Function GetPhoneTypes() As List(Of sys_phone_type)
        Dim db As New BeautyDCDataContext(ConnStr)
        Return db.sys_phone_types.ToList()
    End Function
    Shared Sub LoadSysColors()
        Using db As New BeautyDCDataContext(ConnStr)
            sys_colorList = db.sys_colors.ToList()
        End Using
    End Sub

    Shared Function GetSchedulePositionType() As List(Of sec_Position)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim poslist() As String = {"醫美師", "護士", "諮詢師", "醫生"}
            Dim qry = Emp.GetAllPositions(poslist.ToList())
            For Each item In qry
                Select Case item.position
                    Case "醫美師"
                        item.tag = 1
                    Case "護士"
                        item.tag = 2
                    Case "諮詢師"
                        item.tag = 3
                    Case "醫生"
                        item.tag = 4
                    Case Else
                        item.tag = 0
                End Select
            Next
            Return qry.OrderBy(Function(p) p.tag).ToList()
        End Using
    End Function

    Shared Function GetAppointmentAssigned() As List(Of empp010)
        'Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.empp010s.Where(Function(p) p.sec_EmpInPositions.FirstOrDefault.position_id <= 3).ToList()
            Return qry
        End Using
    End Function

    Shared Function GetCheckOutStatus() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        retVal.Add(New LookupString With {.descr = "全部", .code = -1})
        retVal.Add(New LookupString With {.descr = "尚未處理", .code = 0})
        retVal.Add(New LookupString With {.descr = "已看診", .code = 1})
        Return retVal
    End Function

    Shared Function GetSale_Methods(Optional ByVal ignoreCP As Boolean = True) As List(Of sys_sale_method)
        Dim retVal As List(Of sys_sale_method)
        Using db As New BeautyDCDataContext(ConnStr)
            If ignoreCP Then
                retVal = db.sys_sale_methods.Where(Function(p) p.method_code <> "CP").ToList()
            Else
                retVal = db.sys_sale_methods.ToList()
            End If

            For Each item In retVal
                item.method_description = LanguageTo(item.method_description)
            Next
            Return retVal
        End Using
    End Function
    Shared SaleTypes As List(Of sys_sale_type) = Nothing
    Shared Function GetSaleTypes(Optional sale_type As String = "") As List(Of sys_sale_type)
        Dim retVal As List(Of sys_sale_type)
        Using db As New BeautyDCDataContext(ConnStr)
            If SaleTypes Is Nothing Then
                SaleTypes = db.sys_sale_types.OrderBy(Function(p) p.item_no).ToList
            End If
            If Not String.IsNullOrEmpty(sale_type) Then
                retVal = SaleTypes.Where(Function(p) p.sale_type = sale_type).OrderBy(Function(p) p.item_no).ToList
            Else
                retVal = SaleTypes
            End If

            For Each item In retVal
                item.type_name = LanguageTo(item.type_name)
            Next
            Return retVal
        End Using
    End Function

    Shared Function GetSaleType(Optional sale_type As String = "") As String
        Dim retVal As String
        Using db As New BeautyDCDataContext(ConnStr)
            If SaleTypes Is Nothing Then
                SaleTypes = db.sys_sale_types.OrderBy(Function(p) p.item_no).ToList
            End If
            retVal = SaleTypes.Where(Function(p) p.sale_type = sale_type).Select(Function(p) p.type_name).FirstOrDefault
            Return retVal
        End Using
    End Function


    Shared Function GetPaymentType() As List(Of sys_payment_type)
        Dim retVal As List(Of sys_payment_type)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sys_payment_types.ToList()
            Return retVal
        End Using
    End Function

    ''' <summary>
    ''' 取得付款狀態
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetOrderBalanceStatus() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        retVal.Add(New LookupString() With {.code = "A", .descr = "全部"})
        retVal.Add(New LookupString() With {.code = "P", .descr = "已付清"})
        retVal.Add(New LookupString() With {.code = "U", .descr = "未付清"})
        Return retVal
    End Function

    Shared Function GetOrderStatus() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        retVal.Add(New LookupString() With {.code = "A", .descr = "全部"})
        retVal.Add(New LookupString() With {.code = "C", .descr = "結案"})
        retVal.Add(New LookupString() With {.code = "U", .descr = "未結案"})
        retVal.Add(New LookupString() With {.code = "F", .descr = "強制結案"})
        Return retVal
    End Function

    Shared Function GetEmpList() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.empp010s.ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = IIf(Not String.IsNullOrEmpty(item.emp_code), String.Format("{0} [{1}]", item.emp_name, item.emp_code), item.emp_name), .code = item.emp_id})
            Next
            Return retLst
        End Using
    End Function

    Shared Function GetEmpListByPosName(ByVal strPos As String) As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = (From emp In db.empp010s _
                      Join ep In db.sec_EmpInPositions On ep.emp_id Equals emp.emp_id _
                      Join pos In db.sec_Positions On pos.position_id Equals ep.position_id _
                      Where pos.position = strPos _
                      Select emp).Distinct()

            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = IIf(Not String.IsNullOrEmpty(item.emp_code), String.Format("{0} [{1}]", item.emp_name, item.emp_code), item.emp_name), .code = item.emp_id})
            Next
            Return retLst
        End Using
    End Function

    ''' <summary>
    ''' 取得雷射儀器列表
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetLaserEquipment() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.heal_items.Where(Function(p) p.heal_no = "A000001").ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.item_name, .code = item.heal_item_no})
            Next
            Return retLst
        End Using
    End Function

    ''' <summary>
    ''' 取得護理療程
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetNursingProc() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim heal_nos() As String = {"A000003", "A000002", "A000004", "A000009"}
            Dim lst = db.heal_items.Where(Function(p) heal_nos.Contains(p.heal_no)).ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.item_name, .code = item.heal_item_no})
            Next
            Return retLst
        End Using
    End Function

    ''' <summary>
    ''' 取得美白針療程
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetNiddleProc() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim heal_nos() As String = {"A000008"}
            Dim lst = db.heal_items.Where(Function(p) heal_nos.Contains(p.heal_no)).ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.item_name, .code = item.heal_item_no})
            Next
            Return retLst
        End Using
    End Function

    ''' <summary>
    ''' 取得護理療程
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Shared Function GetNiddleNursingProc(ByVal ordItem As ord010_item) As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim heal_detail_no As String = ordItem.heal_detail_no
            Dim retLst As New List(Of LookupString)
            If ordItem.ckey.HasValue Then
                Dim ckey As Guid = ordItem.ckey
                Dim detail_nos = db.ord010_items.Where(Function(p) p.parent_ckey = ckey).Select(Function(p) p.heal_detail_no).ToList().Distinct()
                Dim lst = (From itm In db.heal_items _
                          Join dtl In db.heal_details On dtl.heal_item_no Equals itm.heal_item_no _
                          Where detail_nos.Contains(dtl.heal_detail_no) _
                          Select itm).ToList().Distinct()

                For Each item In lst
                    retLst.Add(New LookupString() With {.descr = item.item_name, .code = item.heal_item_no})
                Next
            Else
                Dim dtlObj = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
                If dtlObj IsNot Nothing Then
                    Dim heal_item_no As String = dtlObj.heal_item_no
                    Dim lst = db.heal_items.Where(Function(p) p.heal_item_no = heal_item_no).ToList()
                    For Each item In lst
                        retLst.Add(New LookupString() With {.descr = item.item_name, .code = item.heal_item_no})
                    Next
                End If
            End If
            Return retLst
        End Using
    End Function

    Shared Function GetMicroProc(ByVal ordItem As ord010_item) As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim heal_detail_no As String = ordItem.heal_detail_no
            Dim retLst As New List(Of LookupString)
            If ordItem.ckey.HasValue Then
                Dim ckey As Guid = ordItem.ckey
                Dim detail_nos = db.ord010_items.Where(Function(p) p.parent_ckey = ckey).Select(Function(p) p.heal_detail_no).ToList().Distinct()
                Dim lst = (From itm In db.heal_items _
                          Join dtl In db.heal_details On dtl.heal_item_no Equals itm.heal_item_no _
                          Where detail_nos.Contains(dtl.heal_detail_no) _
                          Select itm).ToList().Distinct()

                For Each item In lst
                    retLst.Add(New LookupString() With {.descr = item.item_name, .code = item.heal_item_no})
                Next
            Else
                Dim dtlObj = db.heal_details.Where(Function(p) p.heal_detail_no).FirstOrDefault
                If dtlObj IsNot Nothing Then
                    Dim heal_item_no As String = dtlObj.heal_item_no
                    Dim lst = db.heal_items.Where(Function(p) p.heal_item_no = heal_detail_no).ToList()
                    For Each item In lst
                        retLst.Add(New LookupString() With {.descr = item.item_name, .code = item.heal_item_no})
                    Next
                End If
            End If
            Return retLst
        End Using
    End Function

    Shared Function GetCompanyType() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.company_types.ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.company_type, .code = item.pkey_company_type})
            Next
            Return retLst
        End Using
    End Function
    Shared Function GetProdUnit() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.sys_units.ToList().OrderBy(Function(p) p.unit).ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.unit, .code = item.unit})
            Next
            Return retLst
        End Using
    End Function

    Shared Function GetProdType() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = (From p In db.prod_categories Where p.deleted = False Order By p.update_date Select p).ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.prod_cat, .code = item.pkey_cat})
            Next
            Return retLst
        End Using
    End Function

    Shared Function GetProdSubCategory() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = (From p In db.prod_sub_categories Where p.deleted = False Order By p.update_date Select p).ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.prod_sub_cat, .code = item.pkey_sub_cat})
            Next
            Return retLst
        End Using
    End Function

    Shared Function GetProdSubCategory(ByVal pkey_root As Guid) As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = (From p In db.prod_sub_categories Where p.deleted = False And p.pkey_root = pkey_root Order By p.update_date Select p).ToList()
            Dim retLst As New List(Of LookupString)
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.prod_sub_cat, .code = item.pkey_sub_cat})
            Next
            Return retLst
        End Using
    End Function

    Shared Function GetTherapyClass() As List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.therapy_classes.ToList()
            Dim retLst As New List(Of LookupString)
            Dim root_class As String = ""
            For Each item In lst
                retLst.Add(New LookupString() With {.descr = item.therapy_class, .code = item.therapy_class})
            Next
            Return retLst
        End Using
    End Function

    Shared Function GetCC_Vol() As List(Of LookupString)
        Dim lst As New List(Of LookupString)
        For i As Integer = 1 To 100
            lst.Add(New LookupString() With {.code = i, .descr = String.Format("{0}", i)})
        Next
        Return lst
    End Function

    Shared Function GetHealMasterImageCount() As List(Of LookupString)
        Dim lst As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT itm.heal_no as descr , COUNT(itm.heal_no) as code ")
            sb.Append(" FROM customer_images cus ")
            sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = cus.heal_detail_no  ")
            sb.Append(" JOIN heal_item itm ON itm.heal_item_no = dtl.heal_item_no ")
            sb.Append(" WHERE ISNULL(cus.is_model,0) = 1 ")
            sb.Append(" AND ISNULL(cus.order_num,'') <> '' ")
            sb.Append(" GROUP BY itm.heal_no ")
            lst = db.ExecuteQuery(Of LookupString)(sb.ToString()).ToList()
        End Using
        Return lst
    End Function

    Shared Function GetHealItemImageCount() As List(Of LookupString)
        Dim lst As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT itm.heal_item_no as descr , COUNT(itm.heal_no) as code ")
            sb.Append(" FROM customer_images cus ")
            sb.Append(" JOIN heal_detail dtl ON dtl.heal_detail_no = cus.heal_detail_no  ")
            sb.Append(" JOIN heal_item itm ON itm.heal_item_no = dtl.heal_item_no ")
            sb.Append(" WHERE ISNULL(cus.is_model,0) = 1 ")
            sb.Append(" AND ISNULL(cus.order_num,'') <> '' ")
            sb.Append(" GROUP BY itm.heal_item_no ")
            lst = db.ExecuteQuery(Of LookupString)(sb.ToString()).ToList()
        End Using
        Return lst
    End Function

    Shared Function GetHealDetailImageCount() As List(Of LookupString)
        Dim lst As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT heal_detail_no as descr, COUNT(heal_detail_no) as code ")
            sb.Append(" FROM customer_images ")
            sb.Append(" WHERE ISNULL(heal_detail_no,'') <> '' ")
            sb.Append(" AND ISNULL(is_model,0) = 1 ")
            sb.Append(" AND ISNULL(order_num,'') <> '' ")
            sb.Append(" GROUP BY heal_detail_no ")
            lst = db.ExecuteQuery(Of LookupString)(sb.ToString()).ToList()
        End Using
        Return lst
    End Function
    Shared Function GetMedTypes() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.sys_med_types.ToList()
            For Each item In lst
                retVal.Add(New LookupString() With {.descr = item.med_type, .code = item.med_type})
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetVolumeUnits() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.sys_volume_units.ToList()
            For Each item In lst
                retVal.Add(New LookupString() With {.descr = item.unit, .code = item.unit})
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetTransferredStores() As List(Of LookupString)
        Dim retVal As New List(Of LookupString)
        retVal.Add(New LookupString With {.descr = "無", .code = ""})
        retVal.Add(New LookupString With {.descr = "台北松江店", .code = "台北松江店"})
        retVal.Add(New LookupString With {.descr = "高雄中華店", .code = "高雄中華店"})
        retVal.Add(New LookupString With {.descr = "台南健康店", .code = "台南健康店"})
        Return retVal
    End Function
End Class
