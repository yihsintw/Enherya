Imports BeautyDAL
Imports System.Drawing
Imports BeautyBase.Factory
Imports System.Text

Public Class Treatment

    Private Shared _treatObj As Treatment
    Public Shared Property treatObject() As Treatment
        Get
            If _treatObj Is Nothing Then
                _treatObj = New Treatment
            End If
            Return _treatObj
        End Get
        Set(ByVal value As Treatment)
            _treatObj = value
        End Set
    End Property


    Sub New()
        'Dim db As New BeautyDCDataContext

    End Sub

    Shared Function instance() As Treatment
        If treatObject Is Nothing Then
            treatObject = New Treatment
        End If
        Return treatObject
    End Function

    Function GetItemRoot(Optional ByVal pkey As Object = Nothing) As List(Of item_root)
        Dim retVal As List(Of item_root)
        Using db As New BeautyDCDataContext(ConnStr)
            If pkey = Guid.Empty Then
                retVal = db.item_roots.Where(Function(p) p.pkey_root <> Guid.Empty).ToList()
            Else
                retVal = db.item_roots.Where(Function(p) p.pkey_root = pkey).ToList()
            End If
            For Each item In retVal
                item.displayName = String.Format("{0}", item.item_name)
            Next

            'Dim item_no As Integer
        End Using

        Return retVal.OrderBy(Function(p) p.create_date).ToList()
    End Function

    Function GetItemRootByType(ByVal item_type As String) As List(Of item_root)
        Dim retVal As List(Of item_root)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.item_roots.Where(Function(p) p.item_type = item_type).ToList()
            For Each item In retVal
                item.displayName = String.Format("{0}", item.item_name)
            Next
        End Using

        Return retVal.OrderBy(Function(p) p.create_date).ToList()
    End Function

    Function GetHealMastersByRoot(ByVal pkey_root As Guid) As List(Of heal_master)
        Dim retVal As List(Of heal_master)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.heal_masters.Where(Function(p) p.pkey_root = pkey_root).ToList()
            'Dim item_no As Integer
            For Each item In retVal
                If Not String.IsNullOrEmpty(item.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(item.img_id)
                    If imgObj IsNot Nothing Then
                        item.image_content = imgObj.content_image
                    Else
                        item.img_id = ""
                    End If
                End If
            Next

        End Using

        Return retVal.OrderBy(Function(p) p.item_no).ToList()
    End Function

    Function GetHealMasters(Optional ByVal heal_no As String = "") As List(Of heal_master)
        Dim retVal As List(Of heal_master)
        Using db As New BeautyDCDataContext(ConnStr)
            If String.IsNullOrEmpty(heal_no) Then
                retVal = db.heal_masters.Where(Function(p) Not (p.is_deleted.HasValue AndAlso p.is_deleted = True)).ToList()
            Else
                retVal = db.heal_masters.Where(Function(p) p.heal_no = heal_no AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted = True)).ToList()
            End If
            'Dim item_no As Integer
            For Each item In retVal
                If Not String.IsNullOrEmpty(item.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(item.img_id)
                    If imgObj IsNot Nothing Then
                        item.image_content = imgObj.content_image
                    Else
                        item.img_id = ""
                    End If
                End If
                'item.item_name = LanguageTo(item.item_name)
            Next
        End Using

        Return retVal.OrderBy(Function(p) p.item_no).ToList()
    End Function

    Function GetHealMastersAll(is_deleted As Boolean?) As List(Of heal_master)
        Dim retVal As List(Of heal_master)
        Using db As New BeautyDCDataContext(ConnStr)
            If is_deleted.HasValue Then
                retVal = db.heal_masters.Where(Function(p) p.is_deleted.HasValue AndAlso p.is_deleted = is_deleted.Value).ToList()
            Else
                retVal = db.heal_masters.ToList()
            End If
            'Dim item_no As Integer
            For Each item In retVal
                If Not String.IsNullOrEmpty(item.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(item.img_id)
                    If imgObj IsNot Nothing Then
                        item.image_content = imgObj.content_image
                    Else
                        item.img_id = ""
                    End If
                End If
                'item.item_name = LanguageTo(item.item_name)
            Next
        End Using

        Return retVal.OrderBy(Function(p) p.item_no).ToList()
    End Function

    Function GetNewHealMastersAll() As List(Of heal_master)
        Dim retVal As List(Of heal_master)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT * FROM heal_master ")
            sb.Append(" WHERE 1 = 1 ")
            sb.Append(" AND ISNUMERIC(heal_no) = 1 ")

            retVal = db.ExecuteQuery(Of heal_master)(sb.ToString()).ToList()
            For Each item In retVal
                If Not String.IsNullOrEmpty(item.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(item.img_id)
                    If imgObj IsNot Nothing Then
                        item.image_content = imgObj.content_image
                    Else
                        item.img_id = ""
                    End If
                End If
                'item.item_name = LanguageTo(item.item_name)
                Dim aa = item.full_name
            Next
        End Using

        Return retVal.OrderBy(Function(p) p.item_no).ToList()
    End Function

    Function GetHealItem(ByVal heal_item_no As String) As heal_item
        Dim retVal As heal_item
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.heal_items.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
            If retVal Is Nothing Then
                Return Nothing
            End If
            retVal.item_no = retVal.heal_item_no.Split("-").Last
            'retVal.full_name = "" ' String.Format("{0}[{1}]", retVal.item_name, retVal.heal_item_no)

            If Not String.IsNullOrEmpty(retVal.img_id) Then
                Dim imgObj = image_repository.GetImage_Repository(retVal.img_id)
                If imgObj IsNot Nothing Then
                    retVal.image_content = imgObj.content_image
                End If
            End If
        End Using
        Return retVal
    End Function

    Function GetHealParts(is_deleted As Boolean?) As List(Of heal_part)
        Dim retVal As New List(Of heal_part)
        Using db As New BeautyDCDataContext(ConnStr)
            If is_deleted.HasValue Then
                retVal = db.heal_parts.Where(Function(p) p.is_deleted = is_deleted.Value).ToList
            Else
                retVal = db.heal_parts.ToList
            End If
        End Using
        Return retVal
    End Function

    Function GetHealItems(Optional ByVal heal_no As String = "", Optional is_deleted As Boolean? = False) As List(Of heal_item)
        Dim retVal As List(Of heal_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT * FROM heal_item ")
            sb.Append(" WHERE 1 = 1 ")
            If is_deleted.HasValue Then
                sb.Append(String.Format(" AND ISNULL(is_deleted, 0) = {0} ", IIf(is_deleted.Value, "1", "0")))
            End If
            If Not String.IsNullOrEmpty(heal_no) Then
                sb.Append(String.Format(" AND heal_no = '{0}' ", heal_no))
            End If
            retVal = SQLtoLinqCollection(Of heal_item)(sb.ToString())

            For Each item In retVal
                item.RecordState = BaseBeauty.enuRecordState.None
                item.item_no = item.heal_item_no.Split("-").Last
                'item.full_name = String.Format("{0}[{1}]", item.item_name, item.heal_item_no.Split("-").Last)
                If Not String.IsNullOrEmpty(item.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(item.img_id)
                    If imgObj IsNot Nothing Then
                        item.image_content = imgObj.content_image
                    Else
                        item.img_id = Nothing
                    End If
                End If
                If item.comm_cost Is Nothing Then
                    item.comm_cost = 0
                End If
                If Not item.anesthesia_cost.HasValue Then
                    item.anesthesia_cost = 0
                End If
                If item.comm_tsf_first Is Nothing Then
                    item.comm_tsf_first = 0
                End If
                If item.comm_tsf_next Is Nothing Then
                    item.comm_tsf_next = 0
                End If
                'item.item_name = LanguageTo(item.item_name)
            Next
        End Using
        Return (From pp In retVal Order By pp.item_no).ToList()
    End Function

    Function GetNewHealItems() As List(Of heal_item)
        Dim retVal As List(Of heal_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT * FROM heal_item ")
            sb.Append(" WHERE 1 = 1 ")
            sb.Append(" AND ISNUMERIC(LEFT(heal_item_no,2)) = 1 ")

            retVal = SQLtoLinqCollection(Of heal_item)(sb.ToString())

            For Each item In retVal
                item.RecordState = BaseBeauty.enuRecordState.None
                item.item_no = item.heal_item_no.Split("-").Last
                'item.full_name = String.Format("{0}[{1}]", item.item_name, item.heal_item_no.Split("-").Last)
                If Not String.IsNullOrEmpty(item.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(item.img_id)
                    If imgObj IsNot Nothing Then
                        item.image_content = imgObj.content_image
                    Else
                        item.img_id = Nothing
                    End If
                End If

                'item.item_name = LanguageTo(item.item_name)
            Next
        End Using
        Return (From pp In retVal Order By pp.item_no).ToList()
    End Function
    Function GetHealDetail(Optional ByVal heal_detail_no As String = "") As heal_detail
        Dim retVal As heal_detail
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
            If retVal IsNot Nothing Then
                retVal.item_no = retVal.heal_detail_no.Split("-").Last
                If retVal.heal_item IsNot Nothing Then
                    Dim itemNo As String = retVal.heal_item.heal_item_no
                    Dim itemName As String = retVal.heal_item.item_name
                    retVal.item_name = itemName
                    If retVal.heal_item.heal_master IsNot Nothing Then
                        Dim masterNo As String = retVal.heal_item.heal_master.heal_no
                        Dim masterName As String = retVal.heal_item.heal_master.item_name
                        retVal.master_name = masterName
                        retVal.qualified_full_name = String.Format("{0} [{1}/{2}/{3}]", heal_detail_no, masterName, itemName, retVal.detail_name)
                    Else
                        retVal.qualified_full_name = String.Format("{0} [{1}/{2}]", heal_detail_no, itemName, retVal.detail_name)
                    End If
                Else
                    retVal.qualified_full_name = retVal.full_name
                End If

                If Not String.IsNullOrEmpty(retVal.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(retVal.img_id)
                    If imgObj IsNot Nothing Then
                        retVal.image_content = imgObj.content_image
                    Else
                        retVal.img_id = ""
                    End If

                End If
                retVal.qty_str = retVal.qty & ""
                retVal.fee_str = retVal.fee & ""
                retVal.bonus_str = retVal.bonus & ""
            End If
        End Using
        Return retVal
    End Function

    Function GetHealDetails(Optional ByVal heal_item_no As String = "", Optional is_deleted As Boolean? = False) As List(Of heal_detail)
        Dim retVal As List(Of heal_detail)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT dtl.*, mst.heal_no, mst.item_name as master_name, mst.log_type, mst.event_combo ")
            sb.Append(" , itm.item_name FROM heal_detail dtl ")
            sb.Append(" JOIN heal_item itm ON itm.heal_item_no = dtl.heal_item_no ")
            sb.Append(" JOIN heal_master mst ON mst.heal_no = itm.heal_no ")
            sb.Append(" WHERE 1=1 ")
            If is_deleted.HasValue Then
                If is_deleted.Value Then
                    sb.Append(" AND ( ISNULL(itm.is_deleted, 0) = 1 ")
                    sb.Append(" OR ISNULL(dtl.is_deleted, 0) = 1) ")
                Else
                    sb.Append(" AND NOT ( ISNULL(itm.is_deleted, 0) = 1 ")
                    sb.Append(" OR ISNULL(dtl.is_deleted, 0) = 1) ")
                End If

            End If

            If Not String.IsNullOrEmpty(heal_item_no) Then
                sb.Append(String.Format(" AND dtl.heal_item_no = '{0}' ", heal_item_no))
            End If
            retVal = SQLtoLinqCollection(Of heal_detail)(sb.ToString())
            Dim eventComboList = db.heal_event_combos.ToList
            For Each item In retVal
                Dim heal_detail_no As String = item.heal_detail_no
                Dim event_combo_count = eventComboList.Where(Function(p) p.heal_detail_no = heal_detail_no).ToList.Count
                item.event_combo_count = event_combo_count

                item.item_no = item.heal_detail_no.Split("-").Last
                'item.full_name = String.Format("{0}[{1}]", item.detail_name, item.heal_detail_no.Split("-").Last)
                If Not String.IsNullOrEmpty(item.img_id) Then
                    Dim imgObj = image_repository.GetImage_Repository(item.img_id)
                    item.image_content = imgObj.content_image
                End If
                item.qty_str = item.qty & ""
                item.fee_str = item.fee & ""
                item.bonus_str = item.bonus & ""
                'item.detail_name = LanguageTo(item.detail_name)
            Next
        End Using
        Return (From pp In retVal Order By pp.item_no).ToList()
    End Function

    Function UpdateHealMaster(ByVal obj As heal_master) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim healObj = db.heal_masters.Where(Function(p) p.heal_no = obj.heal_no).FirstOrDefault
                If healObj IsNot Nothing Then
                    With healObj
                        .item_name = obj.item_name
                        .description = obj.description
                        .instruction = obj.instruction
                        .img_id = obj.img_id
                        .root_name = obj.root_name
                        .pkey_root = obj.pkey_root
                        .log_type = obj.log_type
                        .event_combo = obj.event_combo
                        .BusinessBonus = obj.BusinessBonus
                        .is_deleted = obj.is_deleted
                    End With
                    db.SubmitChanges()
                    obj.RecordState = BaseBeauty.enuRecordState.None
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function InsertHealMaster(ByVal obj As heal_master) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim heal_no As String = obj.heal_no
                If db.heal_masters.Where(Function(p) p.heal_no = heal_no).Any Then
                    Throw New Exception("重覆療程類別代碼")
                End If
                db.heal_masters.InsertOnSubmit(obj)
                db.SubmitChanges()
                obj.RecordState = BaseBeauty.enuRecordState.None
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Sub UpdateHealItem(ByVal obj As heal_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim healObj = db.heal_items.Where(Function(p) p.heal_item_no = obj.heal_item_no).FirstOrDefault
            If healObj IsNot Nothing Then
                With healObj
                    .item_name = obj.item_name
                    .description = obj.description
                    .instruction = obj.instruction
                    .img_id = obj.img_id
                    .therapy_class = obj.therapy_class
                    .is_deleted = obj.is_deleted
                End With
                db.SubmitChanges()
                obj.RecordState = BaseBeauty.enuRecordState.None
            End If
        End Using
    End Sub

    Function UpdateHealPart(ByVal obj As heal_part) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim heal_part_no As String = obj.heal_part_no
                Select Case obj.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = db.heal_parts.Where(Function(p) p.heal_part_no = heal_part_no).FirstOrDefault
                        If qry IsNot Nothing Then
                            Throw New Exception(String.Format("重覆療程部位代碼 [{0}]", heal_part_no))
                        End If
                        db.heal_parts.InsertOnSubmit(obj)
                        db.SubmitChanges()
                        obj.RecordState = BaseBeauty.enuRecordState.None
                    Case Else
                        Dim healObj = db.heal_parts.Where(Function(p) p.heal_part_no = heal_part_no).FirstOrDefault
                        If healObj IsNot Nothing Then
                            healObj.item_name = obj.item_name
                            healObj.is_deleted = obj.is_deleted
                            db.SubmitChanges()
                        Else
                            db.heal_parts.InsertOnSubmit(obj)
                            db.SubmitChanges()
                        End If
                End Select
                obj.RecordState = BaseBeauty.enuRecordState.None
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function InsertHealItem(ByVal obj As heal_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim heal_item_no As String = obj.heal_item_no
                If db.heal_items.Where(Function(p) p.heal_item_no = heal_item_no).Any Then
                    Throw New Exception(String.Format("重覆療程項目代碼 [{0}]", heal_item_no))
                End If
                db.heal_items.InsertOnSubmit(obj)
                db.SubmitChanges()
                obj.RecordState = BaseBeauty.enuRecordState.None
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateHealDetail(ByVal obj As heal_detail) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case obj.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim heal_detail_no As String = obj.heal_detail_no
                        If db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).Any Then
                            Throw New Exception(String.Format("重覆療程方式代碼 [{0}]", heal_detail_no))
                        End If
                        Dim qry = db.heal_details.Where(Function(p) p.heal_detail_no = obj.heal_detail_no).FirstOrDefault
                        If qry IsNot Nothing Then
                            db.heal_details.DeleteOnSubmit(qry)
                        End If
                        db.heal_details.InsertOnSubmit(obj)
                        db.SubmitChanges()
                        obj.RecordState = BaseBeauty.enuRecordState.None
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = db.heal_details.Where(Function(p) p.heal_detail_no = obj.heal_detail_no).FirstOrDefault
                        If qry IsNot Nothing Then
                            With qry
                                .detail_name = obj.detail_name
                                .qty = obj.qty
                                .fee = obj.fee
                                .bonus = obj.bonus
                                .description = obj.description
                                .instruction = obj.instruction
                                .img_id = obj.img_id
                                .pack_price = obj.pack_price
                                .pack_qty = obj.pack_qty
                                .unit_price = obj.unit_price
                                .volume_unit = obj.volume_unit
                                .volume = obj.volume
                                .standard_cost = obj.standard_cost
                                .base_pack_price = obj.base_pack_price
                                .base_unit_price = obj.base_unit_price
                                .is_deleted = obj.is_deleted
                                .full_name = obj.full_name
                                .unit = obj.unit
                                .use_unit = obj.use_unit
                                .use_qty = obj.use_qty
                                .RecordLogNotNeeded = obj.RecordLogNotNeeded
                                .StopUnitLessThanBasePrice = obj.StopUnitLessThanBasePrice
                            End With
                            db.SubmitChanges()
                            obj.RecordState = BaseBeauty.enuRecordState.None
                        End If
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim qry = db.heal_details.Where(Function(p) p.heal_detail_no = obj.heal_detail_no).FirstOrDefault
                        If qry IsNot Nothing Then
                            qry.is_deleted = True
                            db.SubmitChanges()
                        End If
                End Select
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    'Sub UpdateHealDetail(ByVal obj As heal_detail)
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        Dim healObj = db.heal_details.Where(Function(p) p.heal_detail_no = obj.heal_detail_no).FirstOrDefault
    '        If healObj IsNot Nothing Then
    '            With healObj
    '                .detail_name = obj.detail_name
    '                .fee = obj.fee
    '                .qty = obj.qty
    '                .bonus = obj.bonus
    '                .description = obj.description
    '                .instruction = obj.instruction
    '                .img_id = obj.img_id
    '                .unit_price = obj.unit_price
    '                .pack_qty = obj.pack_qty
    '                .pack_price = obj.pack_price
    '            End With
    '            db.SubmitChanges()
    '            obj.RecordState = BaseBeauty.enuRecordState.None
    '        End If
    '    End Using
    'End Sub

    Sub RemoveHealMaster(ByVal heal_no As String)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim healObj = db.heal_masters.Where(Function(p) p.heal_no = heal_no).FirstOrDefault()
            If healObj IsNot Nothing Then
                healObj.is_deleted = True
                db.SubmitChanges()
            End If
        End Using
    End Sub
    Sub RemoveHealItem(ByVal heal_item_no As String)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim healObj = db.heal_items.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
            If healObj IsNot Nothing Then
                healObj.is_deleted = True
                db.SubmitChanges()
            End If
        End Using
    End Sub

    Sub RemoveHealDetail(ByVal heal_detail_no As String)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim healObjs = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).ToList()
            If healObjs.Count > 0 Then
                db.heal_details.DeleteAllOnSubmit(healObjs)
                db.SubmitChanges()
            End If
        End Using
    End Sub

    Function GetTherapyCount(ByVal pkey As Guid) As Dictionary(Of String, Integer)
        Dim retVal As New Dictionary(Of String, Integer)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ord_item = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If ord_item IsNot Nothing Then
                If ord_item.therapy_laser IsNot Nothing AndAlso ord_item.therapy_laser.therapy_laser_items IsNot Nothing Then
                    retVal.Add("laser", ord_item.therapy_laser.therapy_laser_items.Where(Function(p) p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count)
                Else
                    retVal.Add("laser", 0)
                End If

                If ord_item.therapy_niddle IsNot Nothing AndAlso ord_item.therapy_niddle.therapy_niddle_items IsNot Nothing Then
                    retVal.Add("niddle", ord_item.therapy_niddle.therapy_niddle_items.Where(Function(p) p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count)
                Else
                    retVal.Add("niddle", 0)
                End If

                If ord_item.therapy_nursing IsNot Nothing AndAlso ord_item.therapy_nursing.therapy_nursing_items IsNot Nothing Then
                    retVal.Add("nursing", ord_item.therapy_nursing.therapy_nursing_items.Where(Function(p) p.is_complete IsNot Nothing AndAlso p.is_complete = True).ToList().Count)
                Else
                    retVal.Add("nursing", 0)
                End If

                retVal.Add("micro", db.therapy_micro_items.Where(Function(p) p.micro_pkey = pkey AndAlso p.is_complete IsNot Nothing AndAlso p.is_complete = True).Count)
                retVal.Add("operate", IIf(ord_item.is_closed <> Nothing AndAlso ord_item.is_closed = True, 1, 0))
                retVal.Add("disfat", IIf(ord_item.is_closed <> Nothing AndAlso ord_item.is_closed = True, 1, 0))
            End If
        End Using
        Return retVal
    End Function

    Function GetLaserHeader(ByVal pkey As Guid) As therapy_laser
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.therapy_lasers.Where(Function(p) p.pkey = pkey).FirstOrDefault

            If retVal IsNot Nothing Then
                Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If ordItem IsNot Nothing Then
                    retVal.order_num = ordItem.ord010.order_num
                    retVal.heal_detail_no = ordItem.heal_detail_no
                    If ordItem.ckey.HasValue Then
                        retVal.item_full_name = ordItem.detail_full_name
                    Else
                        retVal.item_full_name = ordItem.heal_detail.full_name
                    End If
                    retVal.cust_name = ordItem.ord010.cust_name
                    retVal.is_closed = ordItem.is_closed
                    If ordItem.closed_date.HasValue Then
                        retVal.closed_date = ordItem.closed_date
                    End If
                    retVal.closed_emp_id = ordItem.closed_emp_id
                    If Not String.IsNullOrEmpty(ordItem.closed_emp_id & "") Then
                        Dim emp = db.empp010s.Where(Function(p) p.emp_id = ordItem.closed_emp_id).FirstOrDefault
                        If emp IsNot Nothing Then
                            retVal.closed_emp_name = emp.emp_name
                        End If
                    End If
                End If
            Else
                retVal = CreateLaserHeader(pkey)
                If retVal IsNot Nothing Then
                    db.therapy_lasers.InsertOnSubmit(retVal)
                    db.SubmitChanges()
                End If
            End If
            Return retVal
        End Using
    End Function


    Function GetOperateHeader(ByVal pkey As Guid) As therapy_operate
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            Dim retVal = db.therapy_operates.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If retVal Is Nothing Then
                retVal = New therapy_operate
                retVal.pkey = pkey
                retVal.create_date = svrDate
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                db.therapy_operates.InsertOnSubmit(retVal)
                db.SubmitChanges()
                If ordItem IsNot Nothing Then
                    retVal.classes = ordItem.qty
                End If
            End If

            If ordItem IsNot Nothing Then
                retVal.order_num = ordItem.ord010.order_num
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = ordItem.heal_detail.full_name
                retVal.cust_name = ordItem.ord010.cust_name

                retVal.is_closed = ordItem.is_closed
                If ordItem.closed_date.HasValue Then
                    retVal.closed_date = ordItem.closed_date
                End If
                retVal.closed_emp_id = ordItem.closed_emp_id
                If Not String.IsNullOrEmpty(ordItem.closed_emp_id & "") Then
                    Dim emp = db.empp010s.Where(Function(p) p.emp_id = ordItem.closed_emp_id).FirstOrDefault
                    If emp IsNot Nothing Then
                        retVal.closed_emp_name = emp.emp_name
                    End If
                End If
            End If

            Return retVal
        End Using
    End Function

    Function GetMicroHeader(ByVal pkey As Guid) As therapy_micro
        Dim retVal As therapy_micro = Nothing
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_micros.Where(Function(p) p.pkey = pkey).FirstOrDefault
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If retVal Is Nothing Then
                retVal = New therapy_micro
                db.therapy_micros.InsertOnSubmit(retVal)
                retVal.pkey = pkey
                retVal.create_date = svrDate
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                retVal.operate_date = svrDate
                If ordItem IsNot Nothing Then
                    retVal.classes = ordItem.qty
                End If
                retVal.operate_hours = 3
                db.SubmitChanges()
            End If
            Dim heal_detail_no As String = ordItem.heal_detail_no
            If Not retVal.total_volume.HasValue Then
                Dim detailObj = Treatment.instance.GetHealDetail(heal_detail_no)
                If detailObj IsNot Nothing Then
                    If detailObj.volume.HasValue Then
                        retVal.total_volume = detailObj.volume.Value * ordItem.qty
                        retVal.volume_unit = detailObj.volume_unit
                    End If
                End If
            End If
            If ordItem IsNot Nothing Then
                retVal.order_num = ordItem.ord010.order_num
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = String.Format("{0}({1})", ordItem.detail_full_name, ordItem.heal_detail_no)
                retVal.cust_name = ordItem.ord010.cust_name

                retVal.is_closed = ordItem.is_closed
                If ordItem.closed_date.HasValue Then
                    retVal.closed_date = ordItem.closed_date
                End If
                retVal.closed_emp_id = ordItem.closed_emp_id
                If Not String.IsNullOrEmpty(ordItem.closed_emp_id & "") Then
                    Dim emp = db.empp010s.Where(Function(p) p.emp_id = ordItem.closed_emp_id).FirstOrDefault
                    If emp IsNot Nothing Then
                        retVal.closed_emp_name = emp.emp_name
                    End If
                End If
            End If
            Return retVal
        End Using
    End Function

    Function GetDisfatHeader(ByVal pkey As Guid) As therapy_disfat
        Dim retVal As therapy_disfat = Nothing
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_disfats.Where(Function(p) p.pkey = pkey).FirstOrDefault
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If retVal Is Nothing Then
                retVal = New therapy_disfat
                db.therapy_disfats.InsertOnSubmit(retVal)
                retVal.pkey = pkey
                retVal.create_date = svrDate
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                retVal.operate_date = svrDate
                If ordItem IsNot Nothing Then
                    retVal.classes = ordItem.qty
                End If
                retVal.operate_hours = 3
                db.SubmitChanges()
            End If

            If ordItem IsNot Nothing Then
                retVal.order_num = ordItem.ord010.order_num
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = ordItem.detail_full_name
                retVal.cust_name = ordItem.ord010.cust_name
                retVal.is_closed = ordItem.is_closed
                retVal.closed_emp_id = ordItem.closed_emp_id
                If ordItem.closed_date.HasValue Then
                    retVal.closed_date = ordItem.closed_date
                End If
                If Not String.IsNullOrEmpty(ordItem.closed_emp_id & "") Then
                    Dim emp = db.empp010s.Where(Function(p) p.emp_id = ordItem.closed_emp_id).FirstOrDefault
                    If Not emp IsNot Nothing Then
                        retVal.closed_emp_name = emp.emp_name
                    End If
                End If
            End If

            Return retVal
        End Using
    End Function

    Function GetMicroDoctors(ByVal pkey As Guid) As List(Of therapy_micro_doctor)
        Dim retVal As List(Of therapy_micro_doctor)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_micro_doctors.Where(Function(p) p.pkey_micro = pkey).ToList()
            Return retVal
        End Using
    End Function

    Function GetMicroAssistants(ByVal pkey As Guid) As List(Of therapy_micro_assistant)
        Dim retVal As List(Of therapy_micro_assistant)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_micro_assistants.Where(Function(p) p.pkey_micro = pkey).ToList()
            Return retVal
        End Using
    End Function

    Function GetDisfatDoctors(ByVal pkey As Guid) As List(Of therapy_disfat_doctor)
        Dim retVal As List(Of therapy_disfat_doctor)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_disfat_doctors.Where(Function(p) p.pkey_disfat = pkey).ToList()
            Return retVal
        End Using
    End Function

    Function GetDisfatAssistants(ByVal pkey As Guid) As List(Of therapy_disfat_assistant)
        Dim retVal As List(Of therapy_disfat_assistant)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_disfat_assistants.Where(Function(p) p.pkey_disfat = pkey).ToList()
            Return retVal
        End Using
    End Function

    Function GetMicroLogs(ByVal pkey As Guid) As List(Of therapy_micro_log)
        Dim retVal As List(Of therapy_micro_log)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_micro_logs.Where(Function(p) p.pkey_micro = pkey).ToList()
            Return retVal
        End Using
    End Function

    Function GetDisfatLogs(ByVal pkey As Guid) As List(Of therapy_disfat_log)
        Dim retVal As List(Of therapy_disfat_log)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_disfat_logs.Where(Function(p) p.pkey_disfat = pkey).ToList()
            Return retVal
        End Using
    End Function

    Function GetMicroLogMeasures(ByVal pkey_log As Guid) As List(Of therapy_micro_meaure)
        Dim retVal As List(Of therapy_micro_meaure)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_micro_meaures.Where(Function(p) p.pkey_log = pkey_log).ToList()
            Return retVal
        End Using
    End Function

    Function GetDisfatLogMeasures(ByVal pkey_log As Guid) As List(Of therapy_disfat_meaure)
        Dim retVal As List(Of therapy_disfat_meaure)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_disfat_meaures.Where(Function(p) p.pkey_log = pkey_log).ToList()
            Return retVal
        End Using
    End Function


    Function GetNiddleHeader(ByVal pkey As Guid) As therapy_niddle
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.therapy_niddles.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If retVal IsNot Nothing Then
                Dim ordItem = OrderFactory.GetOrderItemByItemPkey(pkey)
                If ordItem IsNot Nothing Then
                    retVal.order_num = ordItem.ord010.order_num
                    retVal.heal_detail_no = ordItem.heal_detail_no
                    retVal.item_full_name = ordItem.detail_full_name

                    retVal.cust_name = ordItem.ord010.cust_name
                    retVal.is_closed = ordItem.is_closed
                    If ordItem.closed_date.HasValue Then
                        retVal.closed_date = ordItem.closed_date
                    End If
                    retVal.closed_emp_id = ordItem.closed_emp_id
                    If Not String.IsNullOrEmpty(ordItem.closed_emp_id & "") Then
                        Dim emp = db.empp010s.Where(Function(p) p.emp_id = ordItem.closed_emp_id).FirstOrDefault
                        If emp IsNot Nothing Then
                            retVal.closed_emp_name = emp.emp_name
                        End If
                    End If
                End If
            Else
                retVal = CreateNiddleHeader(pkey)
                db.therapy_niddles.InsertOnSubmit(retVal)
                db.SubmitChanges()
            End If
            Return retVal
        End Using
    End Function

    Function GetNursingHeader(ByVal pkey As Guid) As therapy_nursing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.therapy_nursings.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If retVal IsNot Nothing Then
                Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                retVal.order_num = ordItem.ord010.order_num
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = ordItem.heal_detail.full_name
                retVal.cust_name = ordItem.ord010.cust_name
            End If
            Return retVal
        End Using
    End Function

    Function GetLaserTreatCount(ByVal pkey As Guid, ByVal pos_type As String) As List(Of TreatCount)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            Select Case pos_type
                Case "D"
                    sb.Append(" SELECT A.* ")
                    sb.Append(" , B.amount, B.perc , 0 total_amount ")
                    sb.Append(" FROM ( ")
                    sb.Append(" SELECT itm.doctor emp_id, emp.emp_name , COUNT(doctor) treat_count  ")
                    sb.Append(" from therapy_laser_items itm ")
                    sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id =  itm.doctor ")
                    sb.Append(" WHERE itm.laser_pkey = {0} ")
                    sb.Append(" GROUP BY itm.doctor, emp.emp_name  ")
                    sb.Append(" ) A ")
                    sb.Append(" LEFT JOIN (select conf.*, pos.position  from comm_operate_config   conf ")
                    sb.Append(" join sec_Position pos ON pos.position_id = conf.position_id  ")
                    sb.Append(" where conf.log_type = 'L' ")
                    sb.Append(" AND pos.position = '醫生' ")
                    sb.Append(" ) B ON B.emp_id = A.emp_id  ")
                Case "O"

                    sb.Append(" SELECT A.*, B.amount FROM ( ")
                    sb.Append(" SELECT itm.operator emp_id, emp.emp_name , COUNT(itm.operator) treat_count ")
                    sb.Append(" from therapy_laser_items itm ")
                    sb.Append(" LEFT JOIN empp010 emp ON emp.emp_id =  itm.operator ")
                    sb.Append(" WHERE itm.laser_pkey = {0} ")
                    sb.Append(" GROUP BY itm.operator, emp.emp_name  ")
                    sb.Append(" ) A ")
                    sb.Append(" LEFT JOIN (select top 1 amount from comm_operate_config   conf ")
                    sb.Append(" join sec_Position pos ON pos.position_id = conf.position_id  ")
                    sb.Append(" where conf.log_type = 'L' ")
                    sb.Append(" AND pos.position = '醫美師' ")
                    sb.Append(" ) B ON 1=1 ")
            End Select
            Dim retVal = db.ExecuteQuery(Of TreatCount)(sb.ToString(), pkey).ToList()
            Return retVal
        End Using
    End Function

    Function GetLaserItems(ByVal pkey As Guid) As List(Of therapy_laser_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT a.*, e1.emp_name as doctor_name, e2.emp_name as operator_name ")
            sb.Append(" , ISNULL((SELECT COUNT(*) FROM therapy_body_log WHERE pkey_log = a.pkey),0) as log_count ")
            sb.Append(" FROM therapy_laser_items a ")
            sb.Append(" LEFT JOIN empp010 e1 ON e1.emp_id = a.doctor ")
            sb.Append(" LEFT JOIN empp010 e2 ON e2.emp_id = a.operator ")
            sb.Append(String.Format(" WHERE a.laser_pkey = '{0}'  ", pkey))
            Dim items = SQLtoLinqCollection(Of therapy_laser_item)(sb.ToString())
            For Each item In items
                If Not item.is_complete.HasValue Then
                    item.is_complete = False
                End If
            Next
            Return items
        End Using
    End Function

    Function getCommentsAfterOperate(ByVal pkey_item As Guid) As List(Of therapy_after_comment)
        Dim retVal As List(Of therapy_after_comment)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.therapy_after_comments.Where(Function(p) p.pkey_item = pkey_item).ToList()
            For Each item In qry
                If Not String.IsNullOrEmpty(item.create_id) Then
                    Dim create_id = item.create_id
                    Dim emp = db.empp010s.Where(Function(p) p.emp_id = create_id).FirstOrDefault
                    If emp IsNot Nothing Then
                        item.create_name = emp.emp_name
                    End If
                End If
            Next
            retVal = qry.OrderByDescending(Function(p) p.create_date).ToList()
        End Using
        Return retVal
    End Function

    Function getComments(ByVal pkey As Guid) As List(Of therapy_operate_comment)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim items = db.therapy_operate_comments.Where(Function(p) p.pkey_operate = pkey).OrderBy(Function(p) p.create_date).ToList()
            Dim emp_id As String
            For Each item In items
                emp_id = item.create_id
                Dim empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If empObj IsNot Nothing Then
                    item.create_name = empObj.emp_name
                End If
            Next
            Return items
        End Using
    End Function

    Function GetOperateItems(ByVal pkey As Guid) As List(Of therapy_operate_log)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim items = db.therapy_operate_logs.Where(Function(p) p.pkey_operate = pkey).OrderBy(Function(p) p.operate_date).ToList()
            Dim emp_id As String
            For Each item In items
                emp_id = item.doctor
                Dim empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If empObj IsNot Nothing Then
                    item.doctor_name = empObj.emp_name
                End If
                emp_id = item.nurse
                empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If empObj IsNot Nothing Then
                    item.nurse_name = empObj.emp_name
                End If
                If Not String.IsNullOrEmpty(item.operate_item) Then
                    Dim detail_no As String = item.operate_item
                    Dim obj = db.heal_details.Where(Function(p) p.heal_detail_no = detail_no).FirstOrDefault()
                    If obj IsNot Nothing Then
                        item.operate_item_name = (obj.detail_name & "").Trim()
                    End If
                End If
            Next
            Return items
        End Using
    End Function

    Function GetOperateItem(ByVal pkey As Guid) As therapy_operate_log
        Using db As New BeautyDCDataContext(ConnStr)
            Dim item = db.therapy_operate_logs.Where(Function(p) p.pkey = pkey).FirstOrDefault
            Dim emp_id As String
            If item IsNot Nothing Then
                emp_id = item.doctor
                Dim empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If empObj IsNot Nothing Then
                    item.doctor_name = empObj.emp_name
                End If
                emp_id = item.nurse
                empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If empObj IsNot Nothing Then
                    item.nurse_name = empObj.emp_name
                End If
            End If
            Return item
        End Using
    End Function

    Function GetNiddleItems(ByVal pkey As Guid) As List(Of therapy_niddle_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT a.*, e1.emp_name as doctor_name, e2.emp_name as operator_name ")
            sb.Append(" , ISNULL((SELECT COUNT(*) FROM therapy_body_log WHERE pkey_log = a.pkey),0) as log_count ")
            sb.Append(" FROM therapy_niddle_items a ")
            sb.Append(" LEFT JOIN empp010 e1 ON e1.emp_id = a.doctor ")
            sb.Append(" LEFT JOIN empp010 e2 ON e2.emp_id = a.operator ")
            sb.Append(String.Format(" WHERE a.niddle_pkey = '{0}'  ", pkey))
            Dim items = SQLtoLinqCollection(Of therapy_niddle_item)(sb.ToString())
            For Each item In items
                If Not item.is_complete.HasValue Then
                    item.is_complete = False
                End If
            Next
            Return items
        End Using
    End Function

    Function GetMicroItems(ByVal pkey As Guid) As List(Of therapy_micro_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT a.*, e1.emp_name as doctor_name, e2.emp_name as operator_name , e3.emp_name as create_name ")
            sb.Append(" , ISNULL((SELECT COUNT(*) FROM therapy_body_log WHERE pkey_log = a.pkey),0) as log_count ")
            sb.Append(" FROM therapy_micro_items a ")
            sb.Append(" LEFT JOIN empp010 e1 ON e1.emp_id = a.doctor ")
            sb.Append(" LEFT JOIN empp010 e2 ON e2.emp_id = a.operator ")
            sb.Append(" LEFT JOIN empp010 e3 ON e3.emp_id = a.create_id ")
            sb.Append(String.Format(" WHERE a.micro_pkey = '{0}'  ", pkey))
            Dim items = SQLtoLinqCollection(Of therapy_micro_item)(sb.ToString())

            For Each item In items

                If Not item.total_vol.HasValue Then
                    item.total_vol = 0
                End If
                If Not item.after_vol.HasValue Then
                    item.after_vol = 0
                End If
                If Not item.is_complete.HasValue Then
                    item.is_complete = False
                End If

                If Not item.inject_count.HasValue Then
                    item.inject_count = 0
                End If
            Next
            Return items
        End Using
    End Function

    Function GetNursingItems(ByVal pkey As Guid) As List(Of therapy_nursing_item)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim items = (From p In db.therapy_nursing_items Where p.nursing_pkey = pkey Order By p.create_date Descending Select p).ToList()
            Dim emp_id As String
            Dim heal_item_no As String = ""

            For Each item In items
                emp_id = item.doctor
                Dim empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If empObj IsNot Nothing Then
                    item.doctor_name = empObj.emp_name
                End If
                emp_id = item.operator
                empObj = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                If empObj IsNot Nothing Then
                    item.operator_name = empObj.emp_name
                End If

                If Not String.IsNullOrEmpty(item.response) Then
                    heal_item_no = item.response
                    Dim qry = db.heal_items.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.response_name = Trim(qry.item_name & "")
                    End If
                End If
            Next
            Return items
        End Using
    End Function

    Function CreateLaserHeader(ByVal pkey As Guid) As therapy_laser
        Dim retVal As New therapy_laser
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If ordItem IsNot Nothing Then
                retVal.pkey = pkey

                retVal.order_num = ordItem.ord010.order_num
                retVal.classes = ordItem.sale_count
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = ordItem.detail_full_name
                retVal.cust_name = ordItem.ord010.cust_name
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                retVal.create_date = svrDate
            Else
                Return Nothing
            End If
            Return retVal
        End Using
    End Function

    Function CreateOperateHeader(ByVal pkey As Guid) As therapy_operate
        Dim retVal As New therapy_operate
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If ordItem IsNot Nothing Then
                retVal.pkey = pkey

                retVal.order_num = ordItem.ord010.order_num
                retVal.classes = ordItem.sale_count
                retVal.heal_detail_no = ordItem.detail_full_name
                retVal.item_full_name = ordItem.heal_detail.full_name
                retVal.cust_name = ordItem.ord010.cust_name
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                retVal.create_date = svrDate
            Else
                Return Nothing
            End If
            Return retVal
        End Using
    End Function

    Function CreateNursingHeader(ByVal pkey As Guid) As therapy_nursing
        Dim retVal As New therapy_nursing
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If ordItem IsNot Nothing Then
                retVal.pkey = pkey
                retVal.order_num = ordItem.ord010.order_num
                retVal.classes = ordItem.sale_count
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = ordItem.heal_detail.full_name
                retVal.cust_name = ordItem.ord010.cust_name
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                retVal.create_date = svrDate
            Else
                Return Nothing
            End If
            Return retVal
        End Using
    End Function

    Function CreateNiddleHeader(ByVal pkey As Guid) As therapy_niddle
        Dim retVal As New therapy_niddle
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If ordItem IsNot Nothing Then
                retVal.pkey = pkey
                retVal.order_num = ordItem.ord010.order_num
                retVal.classes = ordItem.sale_count
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = ordItem.detail_full_name
                retVal.cust_name = ordItem.ord010.cust_name
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                retVal.create_date = svrDate
            Else
                Return Nothing
            End If
            Return retVal
        End Using
    End Function

    Function CreateMicroHeader(ByVal pkey As Guid) As therapy_micro
        Dim retVal As New therapy_micro
        Dim svrDate = Factory.ServerDateTime
        Using db As New BeautyDCDataContext(ConnStr)
            Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If ordItem IsNot Nothing Then
                retVal.pkey = pkey
                retVal.order_num = ordItem.ord010.order_num
                retVal.classes = ordItem.sale_count
                retVal.heal_detail_no = ordItem.heal_detail_no
                retVal.item_full_name = ordItem.detail_full_name
                retVal.cust_name = ordItem.ord010.cust_name
                retVal.create_id = CurrentUser.instance.LoginInfo.emp_id
                retVal.create_date = svrDate
            Else
                Return Nothing
            End If
            Return retVal
        End Using
    End Function

    Function UpdateLaser(ByVal sender As therapy_laser) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_lasers.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_lasers.InsertOnSubmit(sender)
                Else
                    With obj
                        .classes = sender.classes
                        .laser_react = sender.laser_react
                        .comment_react = sender.comment_react
                        .sun_expose = sender.sun_expose
                        .skin_level = sender.skin_level
                        .other_diseases = sender.other_diseases
                        .comment_disease = sender.comment_disease
                        .other_therapy = sender.other_therapy
                        .comment_therapy = sender.comment_therapy
                        .skin_type = sender.skin_type
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .comment = sender.comment

                        Dim itemQuery = db.ord010_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                        If itemQuery IsNot Nothing Then
                            itemQuery.is_closed = sender.is_closed
                            itemQuery.closed_emp_id = sender.closed_emp_id
                            If sender.is_closed = True Then
                                itemQuery.therapy_status = "TC"
                                itemQuery.closed_date = sender.closed_date
                            Else
                                itemQuery.therapy_status = "TP"
                                itemQuery.closed_date = Nothing
                            End If
                        End If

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

    Function UpdateMicroHeader(ByVal sender As therapy_micro) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_micros.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_micros.InsertOnSubmit(sender)
                Else
                    With obj
                        .classes = sender.classes
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .operate_date = sender.operate_date
                        .flow_cc = sender.flow_cc
                        .total_anesthesia = sender.total_anesthesia
                        .total_joule = sender.total_joule
                        '.blood_pressure = sender.blood_pressure
                        '.pulse = sender.pulse
                        '.healthy_status = sender.healthy_status

                        .operate_hours = sender.operate_hours
                        .remarks = sender.remarks

                        Dim itemQry = db.ord010_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                        If itemQry IsNot Nothing Then
                            itemQry.is_closed = sender.is_closed
                            itemQry.closed_emp_id = sender.closed_emp_id
                            If sender.is_closed Then
                                itemQry.closed_date = sender.closed_date
                                itemQry.therapy_status = "TC"
                                itemQry.closed_emp_id = sender.closed_emp_id
                            Else
                                itemQry.closed_date = Nothing
                                itemQry.therapy_status = "TP"
                                itemQry.closed_emp_id = sender.closed_emp_id
                            End If
                            
                        End If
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

    Function UpdateDisfatHeader(ByVal sender As therapy_disfat) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_disfats.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_disfats.InsertOnSubmit(sender)
                Else
                    With obj
                        .classes = sender.classes
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .operate_date = sender.operate_date
                        .flow_cc = sender.flow_cc
                        .total_anesthesia = sender.total_anesthesia
                        .total_joule = sender.total_joule
                        '.blood_pressure = sender.blood_pressure
                        '.pulse = sender.pulse
                        '.healthy_status = sender.healthy_status
                        .operate_hours = sender.operate_hours
                        .remarks = sender.remarks
                        .anaesthesia_cost = sender.anaesthesia_cost

                        Dim itemQry = db.ord010_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                        If itemQry IsNot Nothing Then
                            itemQry.is_closed = sender.is_closed
                            If sender.is_closed Then
                                itemQry.therapy_status = "TC"
                                itemQry.closed_date = sender.closed_date
                                itemQry.closed_emp_id = sender.closed_emp_id
                                itemQry.closed_date = sender.closed_date
                            Else
                                itemQry.therapy_status = "TP"
                                itemQry.closed_date = Nothing
                                itemQry.closed_emp_id = sender.closed_emp_id
                            End If
                            itemQry.closed_emp_id = sender.closed_emp_id
                        End If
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

    Function UpdateMicroLog(ByVal sender As therapy_micro_log) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_micro_logs.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_micro_logs.InsertOnSubmit(sender)
                Else
                    With obj
                        .operate_status = sender.operate_status
                        .measure_date = sender.measure_date
                        .weight = sender.weight
                        .body_fat = sender.body_fat
                        .blood_pressure = sender.blood_pressure
                        .pulse = sender.pulse
                        .healthy_status = sender.healthy_status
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

    Function RemoveDeletedMicroLog(ByVal pkey_micro As Guid, ByVal lst As List(Of therapy_micro_log)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkeys As List(Of Guid) = lst.Select(Function(p) p.pkey).ToList()
            'Dim pkey As Guid
            Using db As New BeautyDCDataContext(ConnStr)
                Dim objs = db.therapy_micro_logs.Where(Function(p) p.pkey_micro = pkey_micro AndAlso Not pkeys.Contains(p.pkey)).ToList()
                If objs.Count > 0 Then
                    Dim pkey As Guid
                    For Each item In objs
                        pkey = item.pkey
                        Dim measurelst = db.therapy_micro_meaures.Where(Function(p) p.pkey_log = pkey).ToList
                        If measurelst.Count > 0 Then
                            db.therapy_micro_meaures.DeleteAllOnSubmit(measurelst)
                            db.SubmitChanges()
                        End If
                    Next
                    db.therapy_micro_logs.DeleteAllOnSubmit(objs)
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

    Function RemoveDeletedDisfatLog(ByVal pkey_disfat As Guid, ByVal lst As List(Of therapy_disfat_log)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkeys As List(Of Guid) = lst.Select(Function(p) p.pkey).ToList()
            Using db As New BeautyDCDataContext(ConnStr)
                Dim objs = db.therapy_disfat_logs.Where(Function(p) p.pkey_disfat = pkey_disfat AndAlso Not pkeys.Contains(p.pkey)).ToList()
                If objs.Count > 0 Then
                    Dim pkey As Guid
                    For Each item In objs
                        pkey = item.pkey
                        Dim measurelst = db.therapy_disfat_meaures.Where(Function(p) p.pkey_log = pkey).ToList
                        If measurelst.Count > 0 Then
                            db.therapy_disfat_meaures.DeleteAllOnSubmit(measurelst)
                            db.SubmitChanges()
                        End If
                    Next
                    db.therapy_disfat_logs.DeleteAllOnSubmit(objs)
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

    Function UpdateDisfatLog(ByVal sender As therapy_disfat_log) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_disfat_logs.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_disfat_logs.InsertOnSubmit(sender)
                Else
                    With obj
                        .operate_status = sender.operate_status
                        .measure_date = sender.measure_date
                        .weight = sender.weight
                        .body_fat = sender.body_fat
                        .blood_pressure = sender.blood_pressure
                        .pulse = sender.pulse
                        .healthy_status = sender.healthy_status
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

    Function ClearLogs(ByVal pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim logList = db.therapy_micro_logs.ToList()
                Dim pkey_log As Guid
                For Each item In logList
                    pkey_log = item.pkey
                    Dim measures = db.therapy_micro_meaures.Where(Function(p) p.pkey_log = pkey_log).ToList()
                    If measures.Count > 0 Then
                        db.therapy_micro_meaures.DeleteAllOnSubmit(measures)
                        db.SubmitChanges()
                    End If
                Next
                db.therapy_micro_logs.DeleteAllOnSubmit(logList)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateLogMeasure(ByVal sender As therapy_micro_meaure) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_micro_meaures.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_micro_meaures.InsertOnSubmit(sender)
                Else
                    With obj
                        .part = sender.part
                        .measure_loc = sender.measure_loc
                        .left_status = sender.left_status
                        .right_status = sender.right_status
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

    Function UpdateDisfatLogMeasure(ByVal sender As therapy_disfat_meaure) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_disfat_meaures.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_disfat_meaures.InsertOnSubmit(sender)
                Else
                    With obj
                        .part = sender.part
                        .measure_loc = sender.measure_loc
                        .left_status = sender.left_status
                        .right_status = sender.right_status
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

    Function UpdateMicroDoctors(ByVal pkey_micro As Guid, ByVal lst As List(Of therapy_micro_doctor)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_micro_doctors.Where(Function(p) p.pkey_micro = pkey_micro).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_micro_doctors.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                db.therapy_micro_doctors.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateMicroAssistants(ByVal pkey_micro As Guid, ByVal lst As List(Of therapy_micro_assistant)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_micro_assistants.Where(Function(p) p.pkey_micro = pkey_micro).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_micro_assistants.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                db.therapy_micro_assistants.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateDisfatDoctors(ByVal pkey_disfat As Guid, ByVal lst As List(Of therapy_disfat_doctor)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_disfat_doctors.Where(Function(p) p.pkey_disfat = pkey_disfat).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_disfat_doctors.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                db.therapy_disfat_doctors.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateDisfatAssistants(ByVal pkey_disfat As Guid, ByVal lst As List(Of therapy_disfat_assistant)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_disfat_assistants.Where(Function(p) p.pkey_disfat = pkey_disfat).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_disfat_assistants.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                db.therapy_disfat_assistants.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function UpdateOperateItems(ByVal pkey_operate As Guid, ByVal lst As List(Of therapy_operate_log)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_operate_logs.Where(Function(p) p.pkey_operate = pkey_operate).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_operate_logs.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                Dim newObj As New therapy_operate_log
                For Each item In lst
                    newObj = New therapy_operate_log
                    With newObj
                        .pkey = item.pkey
                        .pkey_operate = item.pkey_operate
                        .operate_date = item.operate_date
                        .operate_item = item.operate_item
                        .operate_description = item.operate_description
                        .operate_start_hour = item.operate_start_hour
                        .operate_start_minute = item.operate_start_minute
                        .operate_end_hour = item.operate_end_hour
                        .operate_end_minute = item.operate_end_minute
                        .doctor = item.doctor
                        .nurse = item.nurse
                    End With
                    db.therapy_operate_logs.InsertOnSubmit(newObj)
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

    Function UpdateOperateAssistants(ByVal pkey_log As Guid, ByVal lst As List(Of therapy_operate_assistant)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_operate_assistants.Where(Function(p) p.pkey_log = pkey_log).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_operate_assistants.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                Dim newObj As therapy_operate_assistant
                For Each item In lst
                    newObj = New therapy_operate_assistant
                    With newObj
                        .pkey = item.pkey
                        .pkey_log = item.pkey_log
                        .emp_id = item.emp_id
                        .emp_name = item.emp_name
                    End With
                    db.therapy_operate_assistants.InsertOnSubmit(newObj)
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

    Function UpdateOperateComments(ByVal pkey_operate As Guid, ByVal lst As List(Of therapy_operate_comment)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_operate_comments.Where(Function(p) p.pkey_operate = pkey_operate).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_operate_comments.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                Dim newObj As New therapy_operate_comment
                For Each item In lst
                    newObj = New therapy_operate_comment
                    With newObj
                        .pkey = item.pkey
                        .pkey_operate = item.pkey_operate
                        .comment = item.comment
                        .create_id = item.create_id
                        .create_date = item.create_date
                    End With
                    db.therapy_operate_comments.InsertOnSubmit(newObj)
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

    Function UpdateOperate(ByVal sender As therapy_operate) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_operates.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_operates.InsertOnSubmit(sender)
                Else
                    With obj
                        .classes = sender.classes
                        .create_id = sender.create_id
                        .create_date = sender.create_date

                        Dim itemObj = db.ord010_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                        If itemObj IsNot Nothing Then
                            itemObj.is_closed = sender.is_closed
                            itemObj.closed_emp_id = sender.closed_emp_id
                            itemObj.closed_date = sender.closed_date
                            If sender.is_closed Then
                                itemObj.therapy_status = "TC"
                            Else
                                itemObj.therapy_status = "TP"
                            End If
                        End If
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

    Function UpdateNiddle(ByVal sender As therapy_niddle) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_niddles.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_niddles.InsertOnSubmit(sender)
                Else
                    With obj
                        .classes = sender.classes
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .comment = sender.comment

                        Dim itemQuery = db.ord010_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                        If itemQuery IsNot Nothing Then
                            itemQuery.is_closed = sender.is_closed
                            itemQuery.closed_emp_id = sender.closed_emp_id
                            itemQuery.closed_date = sender.closed_date
                            If sender.is_closed = True Then
                                itemQuery.therapy_status = "TC"
                                itemQuery.closed_emp_id = sender.closed_emp_id
                                itemQuery.closed_date = sender.closed_date
                            Else
                                itemQuery.therapy_status = "TP"
                                itemQuery.closed_emp_id = sender.closed_emp_id
                                itemQuery.closed_date = Nothing
                            End If
                        End If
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

    Function UpdateNursing(ByVal sender As therapy_nursing) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_nursings.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_nursings.InsertOnSubmit(sender)
                Else
                    With obj
                        .classes = sender.classes
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .comment = sender.comment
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

    Function UpdateLaserItem(ByVal sender As therapy_laser_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_laser_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_laser_items.InsertOnSubmit(sender)
                Else
                    With obj
                        .heal_detail_no = sender.heal_detail_no
                        .energy = sender.energy
                        .response = sender.response
                        .comment = sender.comment
                        .doctor = sender.doctor
                        .operator = sender.operator
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .is_complete = sender.is_complete
                    End With
                End If

                Dim orditem_pkey As Guid = sender.laser_pkey
                Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                If ordItem IsNot Nothing Then
                    Dim cnt As Integer = ordItem.sale_count
                    Dim used_cnt As Integer = GetOrderItemUsedCount(orditem_pkey)
                    If used_cnt >= cnt Then
                        ordItem.is_closed = True
                        ordItem.therapy_status = "TC"
                    Else
                        If (sender.is_complete IsNot Nothing AndAlso sender.is_complete = True) _
                        OrElse used_cnt > 0 Then
                            ordItem.therapy_status = "TP"
                        Else
                            ordItem.therapy_status = "AC"
                        End If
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

    Function UpdateNiddleItem(ByVal sender As therapy_niddle_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_niddle_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_niddle_items.InsertOnSubmit(sender)
                Else
                    With obj
                        .heal_detail_no = sender.heal_detail_no
                        .prescription = sender.prescription
                        .comment = sender.comment
                        .doctor = sender.doctor
                        .operator = sender.operator
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .response = sender.response
                        .is_complete = sender.is_complete
                    End With
                End If

                Dim orditem_pkey As Guid = sender.niddle_pkey
                Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                If ordItem IsNot Nothing Then
                    Dim cnt As Integer = ordItem.sale_count
                    Dim used_cnt As Integer = GetOrderItemUsedCount(orditem_pkey)
                    If used_cnt >= cnt Then
                        ordItem.is_closed = True
                        ordItem.therapy_status = "TC"
                    Else
                        If (sender.is_complete IsNot Nothing AndAlso sender.is_complete = True) _
                        OrElse used_cnt > 0 Then
                            ordItem.therapy_status = "TP"
                        Else
                            ordItem.therapy_status = "AC"
                        End If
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

    Function UpdateMicroItem(ByVal sender As therapy_micro_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_micro_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_micro_items.InsertOnSubmit(sender)
                Else
                    With obj
                        .heal_detail_no = sender.heal_detail_no
                        .comment = sender.comment
                        .doctor = sender.doctor
                        .operator = sender.operator
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .inject_date = sender.inject_date
                        .inject_loc = sender.inject_loc
                        .total_vol = sender.total_vol
                        .after_vol = sender.after_vol
                        .unit = sender.unit
                        .is_complete = sender.is_complete
                        .inject_count = sender.inject_count
                    End With
                End If

                Dim orditem_pkey As Guid = sender.micro_pkey
                Dim ordItem = db.ord010_items.Where(Function(p) p.pkey = orditem_pkey).FirstOrDefault
                If ordItem IsNot Nothing Then
                    Dim cnt As Integer = ordItem.sale_count
                    Dim used_cnt As Integer = GetOrderItemUsedCount(orditem_pkey)
                    If used_cnt >= cnt Then
                        ordItem.is_closed = True
                        ordItem.therapy_status = "TC"
                    Else
                        If (sender.is_complete IsNot Nothing AndAlso sender.is_complete = True) _
                        OrElse used_cnt > 0 Then
                            ordItem.therapy_status = "TP"
                        Else
                            ordItem.therapy_status = "AC"
                        End If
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

    Function UpdateNursingItem(ByVal sender As therapy_nursing_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim obj = db.therapy_nursing_items.Where(Function(p) p.pkey = sender.pkey).FirstOrDefault
                If obj Is Nothing Then
                    db.therapy_nursing_items.InsertOnSubmit(sender)
                Else
                    With obj
                        .heal_detail_no = sender.heal_detail_no
                        .therapy_proc = sender.therapy_proc
                        .comment = sender.comment
                        .doctor = sender.doctor
                        .operator = sender.operator
                        .create_id = sender.create_id
                        .create_date = sender.create_date
                        .response = sender.response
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

    Enum enuTherapyType
        Laser
        Niddle
        Nursing
    End Enum

    Function DeleteTherapyMicroItem(ByVal pkey As Guid) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.therapy_micro_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    db.therapy_micro_items.DeleteOnSubmit(qry)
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


    Function DeleteTherapyItem(ByVal pkey As Guid, ByVal itemType As enuTherapyType) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case itemType
                    Case enuTherapyType.Laser
                        Dim obj = db.therapy_laser_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If obj IsNot Nothing Then
                            db.therapy_laser_items.DeleteOnSubmit(obj)
                            db.SubmitChanges()
                            rs.IsSuccess = True
                        Else
                            Throw New Exception("找不到項目")
                        End If
                    Case enuTherapyType.Niddle
                        Dim obj = db.therapy_niddle_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If obj IsNot Nothing Then
                            db.therapy_niddle_items.DeleteOnSubmit(obj)
                            db.SubmitChanges()
                            rs.IsSuccess = True
                        Else
                            Throw New Exception("找不到項目")
                        End If
                    Case enuTherapyType.Nursing
                        Dim obj = db.therapy_nursing_items.Where(Function(p) p.pkey = pkey).FirstOrDefault
                        If obj IsNot Nothing Then
                            db.therapy_nursing_items.DeleteOnSubmit(obj)
                            db.SubmitChanges()
                            rs.IsSuccess = True
                        Else
                            Throw New Exception("找不到項目")
                        End If
                End Select


            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function getTherapyRoot() As List(Of therapy_root)
        Dim retVal As List(Of therapy_root)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_roots.Where(Function(p) p.classid = 1).ToList()
        End Using
        Return retVal
    End Function

    Function GetLogType(ByVal heal_detail_no As String) As String
        Dim retVal As String = ""
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.heal_details.Where(Function(p) p.heal_detail_no = heal_detail_no).FirstOrDefault
            If qry IsNot Nothing Then
                If qry.heal_item IsNot Nothing Then
                    If qry.heal_item.heal_master IsNot Nothing Then
                        retVal = qry.heal_item.heal_master.log_type
                    End If
                End If
            End If
        End Using
        Return retVal
    End Function

    Function GetLogTypeDescr(ByVal log_type As String) As String
        Dim retVal As String = ""
        Select Case log_type
            Case "L"
                retVal = "電射"
            Case "N"
                retVal = "針療/護理"
            Case "M"
                retVal = "微整型"
            Case "D", "O"
                retVal = "溶脂/手術"
            Case Else
                retVal = "[無]"
        End Select
        Return retVal
    End Function

    Function UpdateCommentsAfterOperate(ByVal pkey_item As Guid, ByVal lst As List(Of therapy_after_comment)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_after_comments.Where(Function(p) p.pkey_item = pkey_item).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_after_comments.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                db.therapy_after_comments.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Function GetTherapyOperateAssistants(ByVal pkey_log As Guid) As List(Of therapy_operate_assistant)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.therapy_operate_assistants.Where(Function(p) p.pkey_log = pkey_log).ToList()
            Return retVal
        End Using
    End Function

    Function GetOrderItemUsedCount(ByVal orditem_pkey As Guid) As Integer
        Dim orditem = OrderFactory.GetOrderItemByItemPkey(orditem_pkey)
        If orditem IsNot Nothing Then
            Select Case orditem.log_type
                Case "L"
                    Return orditem.laser_count
                Case "N"
                    Return orditem.niddle_count
                Case "M"
                    Return orditem.micro_count
                Case "D"
                    Return orditem.disfat_count
                Case "O"
                    Return orditem.operate_count
                Case Else
                    Return 0
            End Select
        End If
    End Function

    Function GetLastTreatEmp(ByVal cust_id As String) As empp010
        Using db As New BeautyDCDataContext(ConnStr)
            Dim emp_id As String = ""
            If Not String.IsNullOrEmpty(cust_id) Then
                Dim lst = db.appointmentBs.Where(Function(p) p.event_name = "療程" _
                                                     AndAlso p.cust_id = cust_id _
                                                     AndAlso (From ep In db.sec_EmpInPositions Join pos In db.sec_Positions On pos.position_id Equals ep.position_id Where pos.position = "醫生" AndAlso ep.emp_id = p.emp_id).Any _
                                                     ).OrderByDescending(Function(p) p.CreateDate).ToList()
                If lst.Count > 0 Then
                    emp_id = lst(0).emp_id
                Else
                    lst = db.appointmentBs.Where(Function(p) p.event_name = "療程" _
                                                     AndAlso (From ep In db.sec_EmpInPositions Join pos In db.sec_Positions On pos.position_id Equals ep.position_id Where pos.position = "醫生" AndAlso ep.emp_id = p.emp_id).Any _
                                                     ).OrderByDescending(Function(p) p.CreateDate).ToList()
                    If lst.Count > 0 Then
                        emp_id = lst(0).emp_id
                    End If
                End If

            Else
                Dim lst = db.appointmentBs.Where(Function(p) p.event_name = "療程" _
                                                     AndAlso (From ep In db.sec_EmpInPositions Join pos In db.sec_Positions On pos.position_id Equals ep.position_id Where pos.position = "醫生" AndAlso ep.emp_id = p.emp_id).Any _
                                                     ).OrderByDescending(Function(p) p.CreateDate).ToList()
                If lst.Count > 0 Then
                    emp_id = lst(0).emp_id
                End If
            End If
            If Not String.IsNullOrEmpty(emp_id) Then
                Return db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
            Else
                Return Nothing
            End If
        End Using
    End Function

    Function GetProdCost_Cat() As List(Of therapy_prodcost_cat)
        Dim sb As New StringBuilder
        sb.Append(" SELECT cat.*, scat.prod_sub_cat, rt.item_name AS root_name FROM therapy_prodcost_cat cat ")
        sb.Append(" JOIN prod_sub_category scat ON scat.pkey_sub_cat = cat.pkey_sub_cat ")
        sb.Append(" LEFT JOIN item_root rt ON rt.pkey_root = scat.pkey_root ")
        Dim lst = SQLtoLinqCollection(Of therapy_prodcost_cat)(sb.ToString())
        Return lst
    End Function

    Function UpdateProdCost_Cat(ByVal lst As List(Of therapy_prodcost_cat)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                db.therapy_prodcost_cats.DeleteAllOnSubmit(db.therapy_prodcost_cats.ToList())
                db.SubmitChanges()
                db.therapy_prodcost_cats.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    ''' <summary>
    ''' 取得手術耗材項目
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function GetOperateCostProdItems(pkey_disfat As Guid) As List(Of therapy_disfat_cost)
        Dim lst As List(Of therapy_disfat_cost)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT cat.prod_sub_cat, cat.pkey_sub_cat ")
            sb.Append(" , prod.prod_no ")
            sb.Append(" , prod.prod_name ")
            sb.Append(" ,ISNULL(c.pkey, NewID()) as pkey, c.pkey_disfat,  ISNULL(c.qty, 0) as qty, c.comment  ")
            sb.Append(" FROM prod010 prod ")
            sb.Append(" JOIN therapy_prodcost_cat pc ON pc.pkey_sub_cat = prod.pkey_sub_cat ")
            sb.Append(" LEFT JOIN prod_sub_category cat ON cat.pkey_sub_cat = prod.pkey_sub_cat ")
            sb.Append(String.Format(" LEFT JOIN therapy_disfat_cost c ON c.prod_no = prod.prod_no AND c.pkey_disfat = '{0}' ", pkey_disfat.tostring))
            sb.Append(" WHERE ISNULL(prod.is_deleted, 0) = 0 ")
            lst = SQLtoLinqCollection(Of therapy_disfat_cost)(sb.ToString())
            For Each item In lst
                item.pkey_disfat = pkey_disfat
            Next
        End Using
        Return lst.OrderBy(Function(p) p.prod_sub_cat).ToList
    End Function

    Function GetOperateCostProdItemList() As List(Of prod010)
        Dim lst As List(Of prod010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT scat.prod_sub_cat ,prod.* ")
            sb.Append(" , CASE WHEN EXISTS(SELECT * FROM prod_record WHERE prod_no = prod.prod_no) THEN CONVERT(bit,1) ELSE CONVERT(bit,0) END As heal_record ")
            sb.Append(" FROM prod010 prod ")
            sb.Append(" JOIN prod_sub_category scat ON scat.pkey_sub_cat = prod.pkey_sub_cat  ")
            sb.Append(" WHERE EXISTS(SELECT * FROM therapy_prodcost_cat WHERE pkey_sub_cat = prod.pkey_sub_cat) ")
            lst = SQLtoLinqCollection(Of prod010)(sb.ToString())
            For Each item In lst
                item.record_state = enuRecordState.None
            Next
        End Using

        Return lst.OrderBy(Function(p) p.prod_no).ToList()
    End Function
    ''' <summary>
    ''' 更新手術耗材項目
    ''' </summary>
    ''' <param name="lst"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function UpdateOperateCostProdItems(ByVal lst As List(Of prod010)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim Objs = lst.Where(Function(p) p.record_state = enuRecordState.Modified).ToList
                Dim prodList = db.prod010s.ToList()
                Dim prod_no As String = ""
                For Each item In Objs
                    prod_no = item.prod_no
                    Dim qry = prodList.Where(Function(p) p.prod_no = item.prod_no).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.operate_cost = item.operate_cost
                    End If
                Next
                If Objs.Count > 0 Then
                    db.SubmitChanges()
                End If
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    ' ''' <summary>
    ' ''' 取得手術耗材成本
    ' ''' </summary>
    ' ''' <param name="pkey"></param>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    ''Function GetOperateCostList(ByVal pkey As Guid) As List(Of therapy_disfat_cost)

    'End Function

    Function Get醫美師操作記錄定義() As List(Of therapy_body_part)
        Dim retVal As List(Of therapy_body_part)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.therapy_body_parts.ToList
        End Using
        Return retVal
    End Function

    Function Get醫美師操作記錄(pkey_log As Guid) As List(Of therapy_body_log)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.therapy_body_logs.Where(Function(p) p.pkey_log = pkey_log).ToList
            Return retVal
        End Using
    End Function

    Function Update醫美師操作記錄(pkey_log As Guid, lst As List(Of therapy_body_part)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_body_logs.Where(Function(p) p.pkey_log = pkey_log).ToList()
                If qryOld.Count > 0 Then
                    db.therapy_body_logs.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                For Each item In lst
                    Dim obj As New therapy_body_log
                    obj.pkey = Guid.NewGuid
                    obj.pkey_log = pkey_log
                    obj.treat_type = item.treat_group
                    obj.treat_part = item.treat_part
                    obj.operate_count = item.operate_count
                    obj.create_id = CurrentUser.instance.LoginInfo.emp_id
                    obj.create_date = svrDate
                    db.therapy_body_logs.InsertOnSubmit(obj)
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

    Function Update操作耗材成本數量(pkey_disfat As Guid, lst As List(Of therapy_disfat_cost)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.therapy_disfat_costs.Where(Function(p) p.pkey_disfat = pkey_disfat).ToList
                If qryOld.Count > 0 Then
                    db.therapy_disfat_costs.DeleteAllOnSubmit(qryOld)
                    db.SubmitChanges()
                End If
                db.therapy_disfat_costs.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function GetNextHealItemNoByHealNo(heal_no As String) As Integer
        Dim retVal As Integer = 0
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.heal_items.Where(Function(p) p.heal_no = heal_no).ToList
            If lst.Count > 0 Then
                retVal = lst.Select(Function(p) Convert.ToInt32(p.heal_item_no.Split("-")(1))).ToList.Max + 1
            Else
                retVal = 1
            End If
        End Using
        Return retVal
    End Function

    Function GetEventComboList(Optional heal_detail_no As String = "") As List(Of heal_event_combo)
        Dim retVal As New List(Of heal_event_combo)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.heal_event_combos.Where(Function(p) heal_detail_no = "" OrElse p.heal_detail_no = heal_detail_no).ToList
            For Each item In retVal
                item.record_state = enuRecordState.None
            Next
        End Using
        Return retVal
    End Function

    Function UpdateEventComboList(lst As List(Of heal_event_combo)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.record_state
                        Case enuRecordState.Inserted, enuRecordState.Modified
                            Dim oldEvent = db.heal_event_combos.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If oldEvent IsNot Nothing Then
                                db.heal_event_combos.DeleteOnSubmit(oldEvent)
                            End If
                            db.heal_event_combos.InsertOnSubmit(item)
                        Case enuRecordState.Deleted
                            Dim oldEvent = db.heal_event_combos.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If oldEvent IsNot Nothing Then
                                db.heal_event_combos.DeleteOnSubmit(oldEvent)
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

    Function UpdateHealRecord(prod As prod010) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim prod_no As String = prod.prod_no
                Dim qryRecs = db.prod_records.Where(Function(p) p.prod_no = prod_no).ToList
                If prod.heal_record Then
                    If qryRecs.Count = 0 Then
                        Dim qryRec = New prod_record
                        db.prod_records.InsertOnSubmit(qryRec)
                        qryRec.pkey = Guid.NewGuid
                        qryRec.prod_no = prod.prod_no
                        qryRec.prod_name = prod.prod_name
                        qryRec.prod_spec = prod.prod_spec
                        qryRec.prod_unit = prod.prod_unit
                        qryRec.unit_price = prod.operate_cost
                    End If
                Else
                    If qryRecs.Count > 0 Then
                        db.prod_records.DeleteAllOnSubmit(qryRecs)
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

    Function GetPractitionerServices(Optional record_item_id As Integer? = Nothing) As List(Of practitioner_service)
        Dim retVal As New List(Of practitioner_service)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            If Not record_item_id.HasValue Then
                sb.Append(" SELECT ps.*, sp.position ")
                sb.Append(" FROM practitioner_service ps ")
                sb.Append(" LEFT JOIN sec_position sp ON sp.position_id = ps.position_id ")
                sb.Append(" WHERE is_deleted = 0 ")
                retVal = SQLtoLinqCollection(Of practitioner_service)(sb.ToString()).ToList()
            Else
                sb.Append(" SELECT ps.* ")
                sb.Append(" ,  rp.qty, sp.position  ")
                sb.Append(" FROM practitioner_service ps ")
                sb.Append(" LEFT JOIN sec_position sp ON sp.position_id = ps.position_id ")
                sb.Append(" LEFT JOIN record_item_practitioner_service rp ON rp.pkey_practitioner_service = ps.pkey ")
                sb.Append(" AND rp.record_item_id = " & record_item_id.ToString())
                sb.Append(" WHERE ps.is_deleted = 0 ")
                retVal = SQLtoLinqCollection(Of practitioner_service)(sb.ToString())
            End If
        End Using
        Return retVal
    End Function

    Function GetLinkedOrderItems(pkey_record_item_prod) As List(Of record_item_prod_ord_item)
        Dim retVal As New List(Of record_item_prod_ord_item)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.record_item_prod_ord_items.Where(Function(p) p.pkey_record_item_prod = pkey_record_item_prod).ToList
            For Each item In retVal
                item.RecordState = BaseBeauty.enuRecordState.None
            Next
        End Using

        Return retVal
    End Function

    Function UpdateLinkedOrderItems(lst As List(Of record_item_prod_ord_item)) As ReturnStatus
        Dim retVal As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Dim pkey As Guid = item.pkey

                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = db.record_item_prod_ord_items.FirstOrDefault(Function(p) p.pkey = pkey)
                            If qry Is Nothing Then
                                db.record_item_prod_ord_items.InsertOnSubmit(item)
                            End If

                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.record_item_prod_ord_items.FirstOrDefault(Function(p) p.pkey = pkey)
                            If qry IsNot Nothing Then
                                db.record_item_prod_ord_items.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()

                Dim delItems = lst.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList
                For Each item In delItems
                    lst.Remove(item)
                Next
            End Using

            retVal.IsSuccess = True
        Catch ex As Exception
            retVal.IsSuccess = False
            retVal.message = ex.Message
        End Try


        Return retVal
    End Function


    Function GetProdRecords(Optional record_item_id As Integer? = Nothing) As List(Of prod_record)
        Dim retVal As New List(Of prod_record)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder()
            If Not record_item_id.HasValue Then
                sb.Append(" SELECT ps.* ")
                sb.Append(" FROM prod_record ps ")
                sb.Append(" WHERE is_deleted = 0 ")
                retVal = db.ExecuteQuery(Of prod_record)(sb.ToString()).ToList()
            Else
                sb.Append(" SELECT ps.* ")
                sb.Append(" ,  rp.qty  ")
                sb.Append(" FROM prod_record ps ")
                sb.Append(" LEFT JOIN record_item_prod rp ON rp.pkey_prod_record = ps.pkey ")
                sb.Append(" AND rp.record_item_id = " & record_item_id.ToString())
                sb.Append(" WHERE ps.is_deleted = 0 ")
                retVal = SQLtoLinqCollection(Of prod_record)(sb.ToString())
            End If
        End Using
        Return retVal
    End Function

    Function UpdatePractitionerServices(sender As List(Of practitioner_service)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    Dim pkey = item.pkey
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            db.practitioner_services.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = db.practitioner_services.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                qry.service_name = item.service_name
                                qry.unit = item.unit
                                qry.unit_price = item.unit_price
                                qry.is_deleted = item.is_deleted
                                qry.position_id = item.position_id
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.practitioner_services.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                qry.is_deleted = True
                            End If
                    End Select
                Next
                db.SubmitChanges()
            End Using

            Dim delItems = sender.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
            For Each item In delItems
                sender.Remove(item)
            Next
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

    Function UpdateProdRecords(sender As List(Of prod_record)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    Dim pkey = item.pkey
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            db.prod_records.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = db.prod_records.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                qry.prod_no = item.prod_no
                                qry.prod_name = item.prod_name
                                qry.prod_unit = item.prod_unit
                                qry.prod_spec = item.prod_spec
                                qry.unit_price = item.unit_price
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.prod_records.Where(Function(p) p.pkey = pkey).FirstOrDefault()
                            If qry IsNot Nothing Then
                                qry.is_deleted = True
                            End If
                    End Select
                Next
                db.SubmitChanges()
            End Using

            Dim delItems = sender.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
            For Each item In delItems
                sender.Remove(item)
            Next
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

    Function GetProdRecords() As List(Of prod_record)
        Dim retVal As New List(Of prod_record)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.prod_records.Where(Function(p) p.is_deleted = False).ToList()
        End Using
        Return retVal
    End Function

    'Function GetPractitionerServices() As List(Of practitioner_service)
    '    Dim retVal As New List(Of practitioner_service)
    '    Using db As New BeautyDCDataContext(ConnStr)
    '        retVal = db.practitioner_services.ToList()
    '    End Using
    '    Return retVal
    'End Function

    Function UpdateRecordReviewStatus(record_id As Integer, is_reviewed As Boolean) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.records.Where(Function(p) p.record_id = record_id).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.is_reviewed = is_reviewed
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

    Function UpdateRecordReviewStatus(record_item_id As Integer, action As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.record_items.Where(Function(p) p.record_item_id = record_item_id).FirstOrDefault
                If qry IsNot Nothing Then
                    Dim is_reviewed As Boolean = False
                    Select Case action
                        Case "review"
                            is_reviewed = True
                        Case "cancel"
                            is_reviewed = False
                    End Select
                    qry.is_reviewed = is_reviewed
                    If is_reviewed Then
                        qry.review_user = CurrentUser.instance.LoginInfo.emp_name
                        qry.review_date = svrDate
                    Else
                        qry.review_user = Nothing
                        qry.review_date = Nothing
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

    Public Function GetDoctorOperations(emp_id As String, yr As Integer, mon As Integer) As List(Of sp_doctor_operationResult)
        Dim retVal As New List(Of sp_doctor_operationResult)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.sp_doctor_operation(emp_id, yr, mon).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Public Function GetTreatBalance(cust_id As String, order_num As String) As List(Of sp_treat_balanceResult)
        Dim retVal As New List(Of sp_treat_balanceResult)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.sp_treat_balance(cust_id, Nothing, Nothing, order_num).ToList()
            End Using
        Catch ex As Exception

        End Try
        Return retVal
    End Function

    Public Function UpdateDoctorOperations(sender As List(Of sp_doctor_operationResult)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    If item.IsModified Then
                        Dim record_item_id = item.RecordItemID
                        Dim qry = db.record_items.Where(Function(p) p.record_item_id = record_item_id).FirstOrDefault()
                        If qry IsNot Nothing Then
                            qry.doctor_count_part = item.doctor_count_part
                        End If
                    End If
                Next
                db.SubmitChanges()

                For Each item In sender
                    item.IsModified = False
                Next
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function
End Class
