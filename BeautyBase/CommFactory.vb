Imports BeautyBase.Factory
Imports BeautyBase
Imports BeautyDAL
Imports System.Transactions
Imports System.Text
Imports cogcc
Imports System.Data.Common.EntitySql

Public Class CommFactory

    Public Shared Function GetCommAnesthCostList() As List(Of comm_AnesthCost)
        Dim ret As New List(Of comm_AnesthCost)
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                ret = db.comm_AnesthCosts.ToList()

            End Using

        Catch ex As Exception

        End Try

        Return ret
    End Function
    Public Shared Function UpdateAnesthCost(sender As comm_AnesthCost) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey = sender.Pkey
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.comm_AnesthCosts.FirstOrDefault(Function(f) f.Pkey = pkey)
                If qry IsNot Nothing Then
                    qry.DoctorCost = sender.DoctorCost
                    qry.NurseCost = sender.NurseCost
                    db.SubmitChanges()
                    sender.RecordState = BaseBeauty.enuRecordState.None
                End If
            End Using

            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function GetCommRatioWeights() As List(Of comm_ratio_weight)
        Dim lst As New List(Of BeautyDAL.comm_ratio_weight)
        Using db As New BeautyDCDataContext(ConnStr)
            lst = db.comm_ratio_weights.ToList()
        End Using
        Return lst.OrderByDescending(Function(f) New Date(f.comm_year, f.comm_month, 1)).ToList()
    End Function

    Public Shared Function UpdateCommRatioWeights(lst As List(Of comm_ratio_weight)) As ReturnStatus
        Dim rs As New ReturnStatus
        Using db As New BeautyDCDataContext(ConnStr)
            Try
                For Each item In lst
                    Dim pkey = item.pkey
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim obj = db.comm_ratio_weights.FirstOrDefault(Function(p) p.pkey = pkey)
                            If obj IsNot Nothing Then
                                db.comm_ratio_weights.DeleteOnSubmit(obj)
                                db.SubmitChanges()
                            End If
                            db.comm_ratio_weights.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Modified
                            Dim obj = db.comm_ratio_weights.FirstOrDefault(Function(p) p.pkey = pkey)
                            If obj IsNot Nothing Then
                                obj.ratio_sale = item.ratio_sale
                                obj.ratio_execute = item.ratio_execute
                                obj.update_user = item.update_user
                                obj.update_date = item.update_date

                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim obj = db.comm_ratio_weights.FirstOrDefault(Function(p) p.pkey = pkey)
                            If obj IsNot Nothing Then
                                db.comm_ratio_weights.DeleteOnSubmit(obj)
                            End If
                    End Select
                Next
                db.SubmitChanges()

                rs.IsSuccess = True
            Catch ex As Exception
                rs.IsSuccess = False
                rs.message = ex.Message
            End Try
        End Using
        Return rs
    End Function

    Public Shared Function GetComm_Calcs() As List(Of comm_calc)
        Dim lst As New List(Of BeautyDAL.comm_calc)
        Using db As New BeautyDCDataContext(ConnStr)
            lst = db.comm_calcs.ToList()
            Dim pos_id As Integer
            For Each item In lst
                item.deleted = False
                If item.position_id.HasValue Then
                    pos_id = item.position_id
                    Dim obj = db.sec_Positions.Where(Function(p) p.position_id = pos_id).FirstOrDefault
                    If obj IsNot Nothing Then
                        item.position = obj.position
                    End If
                End If
            Next
        End Using
        Return lst
    End Function

    Public Shared Function UpdateComm_Calcs(ByVal lst As List(Of BeautyDAL.comm_calc)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkeyItem As Guid
                For Each item In lst
                    pkeyItem = item.pkey
                    If item.deleted Then
                        Dim obj = db.comm_calcs.Where(Function(p) p.pkey = pkeyItem).FirstOrDefault
                        If obj IsNot Nothing Then
                            db.comm_calcs.DeleteOnSubmit(obj)
                        End If
                    Else
                        Dim obj = db.comm_calcs.Where(Function(p) p.pkey = pkeyItem).FirstOrDefault
                        If obj IsNot Nothing Then
                            obj.min_sale = item.min_sale
                            obj.pct = item.pct
                        Else
                            Dim newObj As New BeautyDAL.comm_calc
                            With newObj
                                .pkey = item.pkey
                                .position_id = item.position_id
                                .ctype = item.ctype
                                .min_sale = item.min_sale
                                .pct = item.pct
                            End With
                            db.comm_calcs.InsertOnSubmit(newObj)
                        End If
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
    Public Shared Function GetCommBonusConfigs() As List(Of comm_sale_bonus_config)
        Dim retVal As List(Of comm_sale_bonus_config)
        Using db As New BeautyDCDataContext(ConnStr)

            Dim sb As New StringBuilder
            sb.Append(" select * from comm_sale_bonus_config ")
            sb.Append(" where position_id = (SELECT top 1 position_id FROM sec_position WHERE position='醫美師') ")
            retVal = SQLtoLinqCollection(Of comm_sale_bonus_config)(sb.ToString())
        End Using
        Return retVal.OrderBy(Function(p) p.floor_amount).ToList
    End Function

    Public Shared Function GetCommConfigs() As List(Of comm_config)
        Dim retVal As New List(Of comm_config)
        Using txn As New Transactions.TransactionScope(Transactions.TransactionScopeOption.Required, New TransactionOptions With {.IsolationLevel = IsolationLevel.ReadUncommitted})
            Using db As New BeautyDCDataContext(ConnStr)
                retVal = db.comm_configs.ToList()
                Dim pos_id As Integer
                For Each item In retVal
                    If item.position_id.HasValue Then
                        pos_id = item.position_id
                        Dim qry = db.sec_Positions.Where(Function(p) p.position_id = pos_id).FirstOrDefault
                        If qry IsNot Nothing Then
                            item.position = qry.position
                        End If
                    End If
                Next
            End Using
        End Using

        Return retVal
    End Function

    Public Shared Function GetCommOperateConfig() As List(Of comm_operate_config)
        Dim retVal As New List(Of comm_operate_config)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_operate_configs.ToList()
            Dim pos_id As Integer, emp_id As String
            For Each item In retVal
                If item.position_id IsNot Nothing Then
                    pos_id = item.position_id
                    Dim qry = db.sec_Positions.Where(Function(p) p.position_id = pos_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.position = qry.position
                    End If
                End If
                If Not String.IsNullOrEmpty(item.emp_id) Then
                    emp_id = item.emp_id
                    Dim qry = db.empp010s.Where(Function(p) p.emp_id = emp_id).FirstOrDefault
                    If qry IsNot Nothing Then
                        item.emp_name = qry.emp_name
                    End If
                End If
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateCommConfig(ByVal commConfig) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid
                pkey = commConfig.pkey
                Dim qry = db.comm_configs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                If qry IsNot Nothing Then
                    qry.comm_type = commConfig.comm_type
                    qry.position_id = commConfig.position_id
                    qry.perc1 = commConfig.perc1
                    qry.perc2 = commConfig.perc2
                    qry.amount = commConfig.amount
                Else
                    db.comm_configs.InsertOnSubmit(commConfig)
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


    Public Shared Function UpdateCommOperateConfig(ByVal lst As List(Of comm_config)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.comm_configs.Where(Function(p) p.comm_type = "O").ToList()
                If qry.Count > 0 Then
                    db.comm_configs.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.comm_configs.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function GetOperateConfigByEmp(ByVal pos_id As Integer, ByVal emp_id As String) As List(Of comm_operate_config)
        Dim retVal As List(Of comm_operate_config)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_operate_configs.Where(Function(p) p.position_id = pos_id AndAlso p.emp_id = emp_id).ToList()
            Dim strEmpID As String, log_type As String
            For Each item In retVal
                strEmpID = item.emp_id
                log_type = item.log_type
                If Not String.IsNullOrEmpty(strEmpID) Then
                    Dim qryEmp = db.empp010s.Where(Function(p) p.emp_id = strEmpID).FirstOrDefault()
                    If qryEmp IsNot Nothing Then
                        item.emp_name = qryEmp.emp_name
                    End If
                End If
                If Not String.IsNullOrEmpty(log_type) Then
                    Select Case log_type
                        Case "L"
                            item.log_type_name = "雷射"
                        Case "N"
                            item.log_type_name = "針/理療"
                        Case "M"
                            item.log_type_name = "微整"
                        Case "D"
                            item.log_type_name = "溶脂"
                        Case "O"
                            item.log_type_name = "手術"
                    End Select
                End If
            Next
            Return retVal
        End Using
    End Function

    Public Shared Function GetOperateConfigs() As List(Of comm_operate_config)
        Dim retVal As List(Of comm_operate_config)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim strEmpID As String = "", log_type As String = ""
            Dim opConf As comm_operate_config = Nothing
            Dim pos_id As Integer = Nothing, pos_name As String = ""

            retVal = db.comm_operate_configs.ToList()
            Dim posObj = db.sec_Positions.Where(Function(p) p.position = "醫美師").FirstOrDefault
            If posObj IsNot Nothing Then
                pos_id = posObj.position_id
                pos_name = posObj.position

                For i As Integer = 1 To 5
                    Select Case i
                        Case 1
                            log_type = "L"
                        Case 2
                            log_type = "N"
                        Case 3
                            log_type = "M"
                        Case 4
                            log_type = "D"
                        Case 5
                            log_type = "O"
                    End Select

                    Dim obj = retVal.Where(Function(p) p.position_id = pos_id AndAlso p.log_type = log_type).FirstOrDefault
                    If obj Is Nothing Then
                        opConf = New comm_operate_config
                        retVal.Add(opConf)
                        opConf.pkey = Guid.NewGuid
                        opConf.position_id = pos_id
                        opConf.position = pos_name
                        opConf.amount = 0
                        opConf.perc = 0
                        opConf.log_type = log_type
                    End If
                Next
            End If

            posObj = db.sec_Positions.Where(Function(p) p.position = "護士").FirstOrDefault
            If posObj IsNot Nothing Then
                pos_id = posObj.position_id
                pos_name = posObj.position
                If retVal.Where(Function(p) p.position_id = pos_id).Count = 0 Then
                    opConf = New comm_operate_config
                    retVal.Add(opConf)
                    opConf.pkey = Guid.NewGuid
                    opConf.position_id = pos_id
                    opConf.position = pos_name
                    opConf.amount = 0
                    opConf.perc = 0
                    opConf.log_type = "F"
                End If
            End If

            posObj = db.sec_Positions.Where(Function(p) p.position = "醫生").FirstOrDefault
            If posObj IsNot Nothing Then
                pos_id = posObj.position_id
                pos_name = posObj.position

                Dim docList = (From emp In db.empp010s
                               Join ep In db.sec_EmpInPositions On ep.emp_id Equals emp.emp_id
                               Join pos In db.sec_Positions On pos.position_id Equals ep.position_id
                               Where pos.position_id = pos_id
                               Select emp).ToList()

                Dim emp_id As String = "", emp_name As String = ""
                Dim log_type_name As String = ""
                For Each item In docList
                    emp_id = item.emp_id
                    emp_name = item.emp_name

                    For i As Integer = 1 To 5
                        Select Case i
                            Case 1
                                log_type = "L"
                            Case 2
                                log_type = "N"
                            Case 3
                                log_type = "M"
                            Case 4
                                log_type = "D"
                            Case 5
                                log_type = "O"
                        End Select

                        If retVal.Where(Function(p) p.position_id = pos_id AndAlso p.emp_id = emp_id AndAlso p.log_type = log_type).Count = 0 Then
                            opConf = New comm_operate_config
                            retVal.Add(opConf)
                            opConf.pkey = Guid.NewGuid
                            opConf.log_type = log_type
                            opConf.position_id = pos_id
                            opConf.position = pos_name
                            opConf.emp_id = emp_id
                            opConf.emp_name = emp_name
                            opConf.perc = 0
                            opConf.amount = 0
                        End If

                    Next
                Next

            End If

            For Each item In retVal
                strEmpID = item.emp_id
                log_type = item.log_type
                If Not String.IsNullOrEmpty(strEmpID) Then
                    Dim qryEmp = db.empp010s.Where(Function(p) p.emp_id = strEmpID).FirstOrDefault()
                    If qryEmp IsNot Nothing Then
                        item.emp_name = qryEmp.emp_name
                    End If
                End If
                If Not String.IsNullOrEmpty(log_type) Then
                    Select Case log_type
                        Case "L"
                            item.log_type_name = "雷射"
                        Case "N"
                            item.log_type_name = "針/理療"
                        Case "M"
                            item.log_type_name = "微整"
                        Case "D"
                            item.log_type_name = "溶脂"
                        Case "O"
                            item.log_type_name = "手術"
                        Case "F"
                            item.log_type_name = "跟診"
                    End Select
                End If
            Next
            Return retVal
        End Using
    End Function

    Public Shared Function Get麻醉成本() As List(Of comm_anaesth_cost)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.comm_anaesth_costs.OrderBy(Function(p) p.hour).ToListWithNoLock
        End Using
    End Function

    Public Shared Function Get麻醉成本計算啟動狀態() As sys_config
        Using db As New BeautyDCDataContext(ConnStr)
            Dim config = db.sys_configs.FirstOrDefault(Function(f) f.name = "ANESTH_CAL")
            If config Is Nothing Then
                config = New sys_config()
                config.name = "ANESTH_CAL"
                config.description = "麻醉師成本計算20241025"
                config.intVal = 0
                db.sys_configs.InsertOnSubmit(config)
                db.SubmitChanges()
            End If
            Return config
        End Using
    End Function

    Public Shared Function Update麻醉成本計算啟動狀態(sender As sys_config) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim config = db.sys_configs.FirstOrDefault(Function(f) f.name = "ANESTH_CAL")
                If config Is Nothing Then
                    config = New sys_config()
                    config.name = "ANESTH_CAL"
                    config.description = "麻醉師成本計算20241025"

                    db.sys_configs.InsertOnSubmit(config)

                End If
                config.intVal = sender.intVal
                db.SubmitChanges()

            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function Get麻醉費率表() As List(Of comm_AnesthCost)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.comm_AnesthCosts.OrderBy(Function(p) p.Hour).ToListWithNoLock
        End Using
    End Function


    Public Shared Function GetOperateConfigs_ex() As List(Of comm_operate_config)
        Dim retVal As List(Of comm_operate_config)
        Dim heal_item_no As String = ""
        Dim heal_no As String = ""
        Using txn As New Transactions.TransactionScope(Transactions.TransactionScopeOption.Required, New TransactionOptions With {.IsolationLevel = IsolationLevel.ReadUncommitted})


            Using db As New BeautyDCDataContext(ConnStr)
                Dim strEmpID As String = "", log_type As String = ""
                Dim opConf As comm_operate_config = Nothing
                Dim pos_id As Integer = Nothing, pos_name As String = ""
                Dim EmpList = db.empp010s.Where(Function(p) p.account_disabled = False).ToList

                retVal = db.comm_operate_configs.ToList()
                Dim posList = db.sec_Positions.ToList

                For Each item In retVal
                    item.record_state = enuRecordState.None
                Next

                Dim posObj = posList.Where(Function(p) p.position = "醫美師").FirstOrDefault
                Dim HealItemList = db.heal_items.Where(Function(p) Not (p.is_deleted.HasValue AndAlso p.is_deleted = True)).ToList()
                If posObj IsNot Nothing Then
                    pos_id = posObj.position_id
                    pos_name = posObj.position
                    heal_item_no = ""
                    heal_no = ""

                    For Each item In HealItemList
                        heal_item_no = item.heal_item_no
                        heal_no = item.heal_no
                        Dim obj = retVal.Where(Function(p) p.position_id = pos_id AndAlso p.heal_item_no = heal_item_no).FirstOrDefault
                        If obj Is Nothing Then
                            opConf = New comm_operate_config
                            opConf.record_state = enuRecordState.Inserted

                            retVal.Add(opConf)
                            opConf.pkey = Guid.NewGuid
                            opConf.position_id = pos_id
                            opConf.position = pos_name
                            opConf.amount = 0
                            opConf.perc = 0
                            opConf.heal_item_no = heal_item_no
                            opConf.heal_no = heal_no
                        End If
                    Next

                End If

                posObj = posList.Where(Function(p) p.position = "護士").FirstOrDefault
                If posObj IsNot Nothing Then
                    pos_id = posObj.position_id
                    pos_name = posObj.position
                    If retVal.Where(Function(p) p.position_id = pos_id).Count = 0 Then
                        opConf = New comm_operate_config
                        opConf.record_state = enuRecordState.Inserted

                        retVal.Add(opConf)
                        opConf.pkey = Guid.NewGuid
                        opConf.position_id = pos_id
                        opConf.position = pos_name
                        opConf.amount = 0
                        opConf.perc = 0
                        opConf.log_type = "F"
                    End If
                End If

                posObj = posList.Where(Function(p) p.position = "醫生").FirstOrDefault
                If posObj IsNot Nothing Then
                    pos_id = posObj.position_id
                    pos_name = posObj.position

                    Dim docList = (From emp In db.empp010s
                                   Join ep In db.sec_EmpInPositions On ep.emp_id Equals emp.emp_id
                                   Join pos In db.sec_Positions On pos.position_id Equals ep.position_id
                                   Where pos.position_id = pos_id
                                   Select emp).ToList()

                    Dim emp_id As String = "", emp_name As String = ""
                    Dim log_type_name As String = ""
                    heal_item_no = ""
                    heal_no = ""
                    For Each item In docList
                        emp_id = item.emp_id
                        emp_name = item.emp_name

                        For Each itm In db.heal_items.ToList()
                            heal_item_no = itm.heal_item_no
                            heal_no = itm.heal_no
                            If retVal.Where(Function(p) p.position_id = pos_id AndAlso p.emp_id = emp_id AndAlso p.heal_item_no = heal_item_no).Count = 0 Then
                                opConf = New comm_operate_config
                                opConf.record_state = enuRecordState.Inserted

                                retVal.Add(opConf)
                                opConf.pkey = Guid.NewGuid
                                'opConf.log_type = log_type

                                opConf.position_id = pos_id
                                opConf.position = pos_name
                                opConf.emp_id = emp_id
                                opConf.emp_name = emp_name
                                opConf.perc = 0
                                opConf.amount = 0

                                opConf.heal_item_no = heal_item_no
                                opConf.heal_no = heal_no
                            End If
                        Next

                    Next

                End If



                For Each item In retVal
                    strEmpID = item.emp_id
                    heal_item_no = item.heal_item_no
                    heal_no = item.heal_no
                    If Not String.IsNullOrEmpty(strEmpID) Then
                        Dim qryEmp = EmpList.Where(Function(p) p.emp_id = strEmpID).FirstOrDefault
                        If qryEmp IsNot Nothing Then
                            item.emp_name = qryEmp.emp_name
                        End If
                    End If
                    If Not String.IsNullOrEmpty(heal_item_no) Then
                        Dim qryItem = HealItemList.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
                        If qryItem IsNot Nothing Then
                            item.item_name = qryItem.full_name
                            item.heal_no = qryItem.heal_no
                        End If
                    End If
                    If String.IsNullOrEmpty(item.med_unit & "") Then
                        item.med_unit = "cc"
                    End If
                    If item.unit_bonus Is Nothing Then
                        item.unit_bonus = 0
                    End If
                    If Not item.parts_bonus.HasValue Then
                        item.parts_bonus = 0
                    End If
                    If Not item.single_bonus.HasValue Then
                        item.single_bonus = 0
                    End If
                Next

                retVal = retVal.Where(Function(p) EmpList.Where(Function(pp) pp.emp_id = p.emp_id).Any OrElse p.emp_id + "" = "").ToList
            End Using

        End Using

        Return retVal
    End Function

    Public Shared Function GetCommSaleConfigs() As List(Of comm_sale_config)
        Dim retVal As New List(Of comm_sale_config)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_sale_configs.ToList()
            For Each item In retVal
                If item.floor_amount Is Nothing Then
                    item.floor_amount = 0
                End If
                If item.ceil_amount Is Nothing Then
                    item.ceil_amount = 0
                End If
                If item.perc Is Nothing Then
                    item.perc = 0
                End If
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function GetCommSaleBonusConfigs(Optional ByVal btype As String = "") As List(Of comm_sale_bonus_config)
        Dim retVal As New List(Of comm_sale_bonus_config)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_sale_bonus_configs.Where(Function(p) btype = "" OrElse p.btype = btype).ToList()
            For Each item In retVal
                If item.floor_amount Is Nothing Then
                    item.floor_amount = 0
                End If
                If item.ceil_amount Is Nothing Then
                    item.ceil_amount = 0
                End If
                If item.perc Is Nothing Then
                    item.perc = 0
                End If
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateOperateConfigs(ByVal lst As List(Of comm_operate_config)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey As Guid
                Dim qryLst = db.comm_operate_configs.ToList '.Where(Function(p) p.pkey = pkey).FirstOrDefault
                For Each item In lst
                    pkey = item.pkey
                    Select Case item.record_state
                        Case enuRecordState.Inserted
                            db.comm_operate_configs.InsertOnSubmit(item)
                        Case enuRecordState.Modified
                            Dim qry = qryLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                qry.position_id = item.position_id
                                qry.log_type = item.log_type
                                qry.emp_id = item.emp_id
                                qry.amount = item.amount
                                qry.perc = item.perc
                                qry.heal_item_no = item.heal_item_no
                                qry.med_unit = item.med_unit
                                qry.unit_bonus = item.unit_bonus
                                qry.single_bonus = item.single_bonus
                                qry.parts_bonus = item.parts_bonus
                            End If
                        Case enuRecordState.Deleted
                            Dim qry = qryLst.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.comm_operate_configs.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try
        Return rs
    End Function

    Public Shared Function UpdateHealItems(ByVal lst As List(Of heal_item)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim heal_item_no As String = ""
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryList = db.heal_items.ToList
                For Each item In lst
                    heal_item_no = item.heal_item_no
                    Dim obj = qryList.Where(Function(p) p.heal_item_no = heal_item_no).FirstOrDefault
                    If obj IsNot Nothing Then
                        obj.comm_cost = item.comm_cost
                        obj.comm_tsf_first = item.comm_tsf_first
                        obj.comm_tsf_next = item.comm_tsf_next
                        obj.anesthesia_cost = item.anesthesia_cost
                    End If
                Next
                If lst.Count > 0 Then
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try
        Return rs
    End Function

    Public Shared Function UpdateProdSubCat(ByVal lst As List(Of prod_sub_category)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim pkey_sub_cat As Guid = Guid.Empty
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryList = db.prod_sub_categories.ToList
                For Each item In lst
                    pkey_sub_cat = item.pkey_sub_cat
                    Dim obj = qryList.Where(Function(p) p.pkey_sub_cat = pkey_sub_cat).FirstOrDefault
                    If obj IsNot Nothing Then
                        obj.comm_tsf_first = item.comm_tsf_first
                        obj.comm_tsf_next = item.comm_tsf_next
                    End If
                Next
                If lst.Count > 0 Then
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try
        Return rs
    End Function

    Public Shared Function UpdateSaleConfigs(ByVal lst As List(Of comm_sale_config)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Dim heal_item_no As String = ""
            Dim qry = db.comm_sale_configs.ToList()
            If qry.Count > 0 Then
                db.comm_sale_configs.DeleteAllOnSubmit(qry)
                db.SubmitChanges()
            End If
            Dim newobj As comm_sale_config
            Dim newLst As New List(Of comm_sale_config)
            For Each item In lst
                newobj = New comm_sale_config
                newLst.Add(newobj)
                With newobj
                    .pkey = item.pkey
                    .heal_item_no = item.heal_item_no
                    .floor_amount = item.floor_amount
                    .ceil_amount = item.ceil_amount
                    .perc = item.perc
                    .position_id = item.position_id
                    .pkey_sub_cat = item.pkey_sub_cat
                End With
            Next
            If newLst.Count > 0 Then
                db.comm_sale_configs.InsertAllOnSubmit(newLst)
                db.SubmitChanges()
            End If

            db.Transaction.Commit()
            rs.IsSuccess = True
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.message = ex.Message
            rs.IsSuccess = False
        Finally
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Connection.Dispose()
            db.Dispose()
        End Try
        Return rs
    End Function

    Public Shared Function UpdateSaleBonusConfigs(ByVal lst As List(Of comm_sale_bonus_config)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.comm_sale_bonus_configs.ToList()
                If qry.Count > 0 Then
                    db.comm_sale_bonus_configs.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                Dim newobj As comm_sale_bonus_config
                Dim newLst As New List(Of comm_sale_bonus_config)
                For Each item In lst
                    newobj = New comm_sale_bonus_config
                    newLst.Add(newobj)
                    With newobj
                        .pkey = item.pkey
                        .floor_amount = item.floor_amount
                        .ceil_amount = item.ceil_amount
                        .perc = item.perc
                        .position_id = item.position_id
                        .btype = item.btype
                    End With
                Next
                If newLst.Count > 0 Then
                    db.comm_sale_bonus_configs.InsertAllOnSubmit(newLst)
                    db.SubmitChanges()
                End If
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.message = ex.Message
            rs.IsSuccess = False
        End Try
        Return rs
    End Function


    Shared Function GetCommCash(ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_getComm_CashBonusResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sp_getComm_CashBonus(emp_id, yr, mon).ToList()
            Return retVal
        End Using
    End Function

    Shared Function GetCommSummCash(ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_getComm_SummCashResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sp_getComm_SummCash(yr, mon).ToList()
            Return retVal
        End Using
    End Function

    Shared Function GetCommOperate(ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer) As OperateBonusFactory
        Dim retVal As New OperateBonusFactory
        Using db As New BeautyDCDataContext(ConnStr)
            retVal.nurseBonusList = db.sp_getComm_OperateNurseBonus(emp_id, yr, mon).ToList()
            retVal.beautyBonusList = db.sp_getComm_OperateBeautyBonus(emp_id, yr, mon).ToList()
            retVal.doctorBonusList = db.sp_getComm_OperateDoctorBonus(emp_id, yr, mon).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetCommCriticalItems(item_no As Integer, ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_getComm_CriticalItemsResult)
        Dim retVal As List(Of sp_getComm_CriticalItemsResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_getComm_CriticalItems(item_no, emp_id, yr, mon).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetCommSummCriticalItems(item_no As Integer, ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_getComm_SummCriticalItemsResult)
        Dim retVal As List(Of sp_getComm_SummCriticalItemsResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_getComm_SummCriticalItems(item_no, yr, mon).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetCommSummTransferAmountList(ByVal yr As Integer, ByVal mon As Integer) As List(Of comm_transfer_amount)
        Dim retVal As List(Of comm_transfer_amount)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 60
            retVal = db.comm_transfer_amounts.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetCommSummTransferOrderList(ByVal yr As Integer, ByVal mon As Integer) As List(Of comm_transfer_order)
        Dim retVal As List(Of comm_transfer_order)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_transfer_orders.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetCommSummTransferMonth(ByVal yr As Integer, ByVal mon As Integer) As comm_transfer_month
        Dim retVal As comm_transfer_month
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_transfer_months.Where(Function(p) p.yr = yr AndAlso p.mon = mon).FirstOrDefault
        End Using
        Return retVal
    End Function

    Shared Function GetManagerList() As List(Of comm_manager)
        Dim retVal As List(Of comm_manager)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_managers.ToList
        End Using
        Return retVal
    End Function

    Shared Function GetConsultantList() As List(Of comm_consultant)
        Dim retVal As List(Of comm_consultant)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_consultants.ToList
        End Using
        Return retVal
    End Function

    Shared Function GetReferralBonusList(ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_GetReferralBonusListResult)
        Dim retVal As List(Of sp_GetReferralBonusListResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 180
            retVal = db.sp_GetReferralBonusList(yr, mon).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetReferralComplaintList(ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_GetReferralComplaintListResult)
        Dim retVal As List(Of sp_GetReferralComplaintListResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_GetReferralComplaintList(yr, mon).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetCommSharedBonusList() As List(Of comm_SharedBonus)
        Dim retVal As List(Of comm_SharedBonus)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_SharedBonus.Where(Function(p) p.Completed = False).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetRecordItemList(yr As Integer, mon As Integer) As List(Of sp_GetRecordItemsResult)
        Dim retVal As List(Of sp_GetRecordItemsResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_GetRecordItems(yr, mon).ToList()
        End Using
        Return retVal
    End Function


    Shared Function GetManagerBonusRate() As comm_config
        Dim retVal As comm_config
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_configs.FirstOrDefault(Function(f) f.comm_type = "MgrWR")
        End Using
        Return retVal
    End Function

    Shared Function GetCommSummSaleList(ByVal yr As Integer, ByVal mon As Integer, Optional byPass As Boolean = False) As List(Of sp_getComm_SummSaleResult)
        Dim retVal As List(Of sp_getComm_SummSaleResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 120
            retVal = db.sp_getComm_SummSale(yr, mon, byPass).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetCommSummSaleWeightsList(ByVal yr As Integer, ByVal mon As Integer, Optional byPass As Boolean = False) As List(Of sp_getComm_SummSaleWResult)
        Dim retVal As List(Of sp_getComm_SummSaleWResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 120
            retVal = db.sp_getComm_SummSaleW(yr, mon, byPass).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetClinicMembers() As List(Of comm_group_special_member)
        Dim retVal As List(Of comm_group_special_member)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_special_members.ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetEventCompletedRates(reportYear As Integer, reportMonth As Integer) As List(Of comm_EventCompleted)
        Dim retVal As List(Of comm_EventCompleted)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_EventCompleteds.Where(Function(p) p.ReportYear = reportYear AndAlso p.ReportMonth = reportMonth).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetTransferOrders(yr As Integer, mon As Integer) As List(Of comm_transfer_order)
        Dim retVal As List(Of comm_transfer_order)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_transfer_orders.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetOperationAdjustAmount(yr As Integer, mon As Integer) As List(Of comm_operation_adjust_amount)
        Dim retVal As List(Of comm_operation_adjust_amount)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_operation_adjust_amounts.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetManagerBonusList() As List(Of comm_group_manager)
        Dim retVal As List(Of comm_group_manager) = GetCommGroupManagers()
        Return retVal
    End Function

    Shared Function GetGroupMembers() As List(Of comm_group_member)
        Dim retVal As List(Of comm_group_member)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_members.ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetGroupRatios() As List(Of comm_group_number_ratio)
        Dim retVal As List(Of comm_group_number_ratio)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim group_num = db.comm_groups.ToList.Count
            retVal = db.comm_group_number_ratios.Where(Function(p) p.group_num = group_num).ToList
        End Using
        Return retVal
    End Function

    Shared Function GetPractitionerRatios() As List(Of comm_group_practitioner)
        Dim retVal As List(Of comm_group_practitioner)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_practitioners.OrderBy(Function(p) p.amount_level).OrderBy(Function(p) p.operator).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetGroups() As List(Of comm_group)
        Dim retVal As List(Of comm_group)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_groups.ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetCommSale(ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_getComm_SaleBonusResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sp_getComm_SaleBonus(emp_id, yr, mon).ToList()
            Return retVal
        End Using
    End Function

    Shared Function GetAllCommConfigs() As List(Of comm_config)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.comm_configs.ToList
            Return retVal
        End Using
    End Function

    Shared Function GetCommSale_v1(ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer, Optional bolTrial As Boolean = False) As List(Of sp_getComm_SaleBonus_v1Result)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 180
            Dim retVal = db.sp_getComm_SaleBonus_v1(emp_id, yr, mon, bolTrial).ToList()
            Return retVal
        End Using
    End Function

    ''' <summary>
    ''' 銷售績效+執行績效(權重)
    ''' </summary>
    ''' <param name="emp_id"></param>
    ''' <param name="yr"></param>
    ''' <param name="mon"></param>
    ''' <param name="bolTrial"></param>
    ''' <returns></returns>
    Shared Function GetCommSale_v2(ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer, Optional bolTrial As Boolean = False) As List(Of sp_getComm_SaleBonus_v2Result)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 180
            Dim retVal = db.sp_getComm_SaleBonus_v2(emp_id, yr, mon, bolTrial).ToList()
            Return retVal
        End Using
    End Function

    Shared Function GetNewCreatedCustomers(ByVal yr As Integer, ByVal mon As Integer) As List(Of rssp_VP_MonthlyNewCreatedCustStatResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 180
            Dim retVal = db.rssp_VP_MonthlyNewCreatedCustStat(yr, mon).ToList()
            Return retVal
        End Using
    End Function

    Shared Function GetOperationAdjustAmounts(ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer) As List(Of comm_operation_adjust_amount)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.comm_operation_adjust_amounts.Where(Function(p) p.emp_id = emp_id AndAlso p.yr = yr AndAlso p.mon = mon).ToList
            Return retVal
        End Using
    End Function

    Shared Function GetCommTransfer(ByVal emp_id As String, ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_getComm_TransferBonus_v1Result)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 90
            Dim retVal = db.sp_getComm_TransferBonus_v1(emp_id, yr, mon).ToList()
            Return retVal
        End Using
    End Function

    Shared Function GetCommSummTransfer(ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_getComm_SummTransferResult)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.sp_getComm_SummTransfer(yr, mon).ToList()
            Return retVal
        End Using
    End Function

    Shared Function GetCommTransferOrders(ByVal cust_id As String) As List(Of ord010)
        Dim retVal As List(Of ord010)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = (From ord In db.ord010s
                      Join comm In db.ord010_commissions On comm.order_num Equals ord.order_num
                      Where ord.cust_id = cust_id Select ord).ToList()
        End Using

        Return retVal
    End Function

    ''' <summary>
    ''' 取得業績實收金額獎金百分比
    ''' </summary>
    ''' <param name="ptype">產品類型</param>
    ''' <param name="prod_no">產品代碼</param>
    ''' <param name="amount">實收金額</param>
    ''' <returns>獎金比率</returns>
    ''' <remarks></remarks>
    Shared Function GetSalePerc(ByVal position_id As Integer, ByVal ptype As String, ByVal prod_no As String, ByVal amount As Integer) As Double
        Dim retVal As Double = 0
        Using db As New BeautyDCDataContext(ConnStr)
            Select Case ptype
                Case "H"
                    '療程項目
                    Dim detailObj = Treatment.instance.GetHealDetail(prod_no)
                    If detailObj IsNot Nothing Then
                        Dim heal_item_no As String = detailObj.heal_item_no
                        Dim qry = db.comm_sale_configs.Where(Function(p) p.position_id = position_id AndAlso p.heal_item_no = heal_item_no AndAlso p.floor_amount.HasValue AndAlso p.ceil_amount.HasValue AndAlso p.floor_amount <= amount AndAlso amount <= p.ceil_amount).ToList()
                        If qry.Count > 0 Then
                            retVal = qry(0).perc
                        Else
                            qry = db.comm_sale_configs.Where(Function(p) p.position_id = position_id AndAlso p.heal_item_no = heal_item_no AndAlso p.floor_amount.HasValue AndAlso Not p.ceil_amount.HasValue AndAlso p.floor_amount <= amount).ToList()
                            If qry.Count > 0 Then
                                retVal = qry(0).perc
                            Else
                                qry = db.comm_sale_configs.Where(Function(p) p.position_id = position_id AndAlso p.heal_item_no = heal_item_no AndAlso Not p.floor_amount.HasValue AndAlso p.ceil_amount.HasValue AndAlso amount <= p.ceil_amount).ToList()
                                If qry.Count > 0 Then
                                    retVal = qry(0).perc
                                Else
                                    retVal = 0
                                End If

                            End If

                        End If
                    End If
                Case "P"
                    '保耗品項目
                    Dim prodObj = SupFactory.GetProd010ByProdNo(prod_no)
                    If prodObj IsNot Nothing Then
                        If prodObj.pkey_sub_cat.HasValue Then
                            Dim pkey_sub_cat As Guid = prodObj.pkey_sub_cat
                            Dim qry = db.comm_sale_configs.Where(Function(p) p.position_id = position_id AndAlso p.pkey_sub_cat = pkey_sub_cat AndAlso p.floor_amount.HasValue AndAlso p.ceil_amount.HasValue AndAlso p.floor_amount <= amount AndAlso amount <= p.ceil_amount).ToList
                            If qry.Count > 0 Then
                                retVal = qry(0).perc
                            Else
                                qry = db.comm_sale_configs.Where(Function(p) p.position_id = position_id AndAlso p.pkey_sub_cat = pkey_sub_cat AndAlso p.floor_amount.HasValue AndAlso Not p.ceil_amount.HasValue AndAlso p.floor_amount <= amount).ToList
                                If qry.Count > 0 Then
                                    retVal = qry(0).perc
                                Else
                                    qry = db.comm_sale_configs.Where(Function(p) p.position_id = position_id AndAlso p.pkey_sub_cat = pkey_sub_cat AndAlso Not p.floor_amount.HasValue AndAlso p.ceil_amount.HasValue AndAlso amount <= p.ceil_amount).ToList
                                    If qry.Count > 0 Then
                                        retVal = qry(0).perc
                                    Else
                                        retVal = 0
                                    End If
                                End If
                            End If
                        End If
                    End If
            End Select
        End Using
        Return retVal
    End Function

    Shared Function GetSaleBonusPerc(ByVal position_id As Integer, ByVal btype As String, ByVal bonus As Integer) As Double
        Dim perc As Double = 0
        Using db As New BeautyDCDataContext(ConnStr)
            Dim qry = db.comm_sale_bonus_configs.Where(Function(p) p.position_id = position_id AndAlso p.btype = btype AndAlso p.floor_amount <= bonus AndAlso bonus <= p.ceil_amount).OrderByDescending(Function(p) p.ceil_amount).ToList()
            If qry.Count > 0 Then
                If qry(0).perc.HasValue Then
                    perc = Math.Round(Convert.ToDouble(qry(0).perc / 100), 4)
                End If

            End If
        End Using
        Return perc
    End Function

    Shared Function Update麻醉成本(lst As List(Of comm_anaesth_cost)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            rs.IsSuccess = True
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryList = db.comm_anaesth_costs.ToList
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = qryList.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.comm_anaesth_costs.DeleteOnSubmit(qry)
                            End If
                            db.comm_anaesth_costs.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = qryList.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.comm_anaesth_costs.DeleteOnSubmit(qry)
                            End If
                    End Select
                Next
                db.SubmitChanges()

            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function Get經理獎金參數設定() As comm_config
        Dim retVal As comm_config
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_configs.FirstOrDefault(Function(c) c.comm_type = "MgrWR")
        End Using
        Return retVal
    End Function

    Shared Function Save經理獎金參數設定(frequenterWeigh As Double, referralRate As Double, newCustomerDays As Integer) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.comm_configs.FirstOrDefault(Function(c) c.comm_type = "MgrWR")
                If qry IsNot Nothing Then
                    qry.perc1 = frequenterWeigh
                    qry.perc2 = referralRate
                    qry.amount = newCustomerDays
                Else
                    qry = New comm_config
                    qry.pkey = Guid.NewGuid
                    qry.comm_type = "MgrWR"
                    qry.perc1 = frequenterWeigh
                    qry.perc2 = referralRate
                    qry.amount = newCustomerDays
                    db.comm_configs.InsertOnSubmit(qry)
                End If
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = True
            rs.message = ex.Message
        End Try
        Return rs
    End Function


    Shared Function Get轉介獎金例外() As List(Of comm_referral_exception)
        Dim retVal As List(Of comm_referral_exception) = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            'sb.Append(" SELECT A.*, B.emp_name, c.item_name, D.emp_name As create_name ")
            'sb.Append(" FROM comm_referral_exception A ")
            'sb.Append(" JOIN empp010 B ON B.emp_id = A.emp_id ")
            'sb.Append(" JOIN heal_master C ON c.heal_no = A.heal_no ")
            'sb.Append(" JOIN empp010 D ON D.emp_id = A.create_id ")
            'sb.Append(" WHERE ISNULL(B.account_disabled,0) = 0 ")

            sb.Append(" SELECT emp.emp_name, emp.emp_id, mst.heal_no, mst.item_name ")
            sb.Append(" , ISNULL(exc.perc,0) perc, exc.create_id, ISNULL(exc.create_date,GetDate()) create_date , 'H' As stype, ISNULL(emp1.emp_name,'Sys') As create_name ")
            sb.Append(" FROM empp010 emp ")
            sb.Append(" JOIN heal_master mst ON ISNULL(mst.is_deleted, 0) = 0 ")
            sb.Append(" JOIN comm_referral_exception exc ON exc.emp_id = emp.emp_id AND exc.heal_no = mst.heal_no ")
            sb.Append(" LEFT JOIN empp010 emp1 ON emp1.emp_id = exc.create_id ")
            sb.Append(" WHERE EXISTS(SELECT * FROM sec_EmpInPosition ep ")
            sb.Append(" JOIN sec_position p ON p.position_id = ep.position_id WHERE ep.emp_id = emp.emp_id AND p.position = '醫生') ")
            sb.Append(" AND ISNULL(emp.account_disabled,0) = 0 ")

            retVal = SQLtoLinqCollection(Of comm_referral_exception)(sb.ToString())
            Return retVal
        End Using
    End Function

    Shared Function Get外部人員轉介清單() As List(Of ord010_ReferralRate)
        Dim retVal As List(Of ord010_ReferralRate) = Nothing
        Dim sb As New StringBuilder

        sb.Append(" Select ref.*, ")
        sb.Append("(SELECT COUNT(*) FROM ord010_referral WHERE referral_name = ref.ReferralUserName) As ReferralCount ")
        sb.Append(" From ord010_ReferralRate ref ")
        sb.Append(" Where ISNULL(ReferralUserID,'') = '' ")

        retVal = SQLtoLinqCollection(Of ord010_ReferralRate)(sb.ToString())

        Return retVal.OrderByDescending(Function(p) p.ReferralCount).ToList()
    End Function

    Shared Function Update總表轉介轉金設定(lstMonth As List(Of comm_transfer_month), lst As List(Of comm_transfer_amount)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Dim qryList = db.comm_transfer_months.ToList
            For Each item In lstMonth
                Dim yr = item.yr
                Dim mon = item.mon

                Select Case item.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        Dim qry = qryList.Where(Function(p) p.mon = item.mon AndAlso p.yr = item.yr).FirstOrDefault
                        If qry Is Nothing Then
                            db.comm_transfer_months.InsertOnSubmit(item)
                        End If
                    Case BaseBeauty.enuRecordState.Modified
                        Dim qry = qryList.Where(Function(p) p.mon = item.mon AndAlso p.yr = item.yr).FirstOrDefault
                        If qry IsNot Nothing Then
                            qry.enabled = item.enabled
                        End If
                    Case BaseBeauty.enuRecordState.Deleted


                        Dim qry = qryList.Where(Function(p) p.mon = item.mon AndAlso p.yr = item.yr).FirstOrDefault
                        If qry IsNot Nothing Then
                            Dim ordList = db.comm_transfer_orders.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                            If ordList.Count > 0 Then
                                db.comm_transfer_orders.DeleteAllOnSubmit(ordList)
                                db.SubmitChanges()
                            End If
                            'Dim amountList = db.comm_transfer_amounts.Where(Function(p) p.yr = yr AndAlso p.mon = mon).ToList
                            'If amountList.Count > 0 Then
                            '    db.comm_transfer_amounts.DeleteAllOnSubmit(amountList)
                            '    db.SubmitChanges()
                            'End If

                            db.comm_transfer_months.DeleteOnSubmit(qry)
                            db.SubmitChanges()
                        End If
                End Select
            Next
            db.SubmitChanges()
            Dim qryList1 = db.comm_transfer_amounts.ToList
            For Each item In lst
                If item.is_deleted OrElse item.RecordState = BaseBeauty.enuRecordState.Deleted Then
                    Dim qryOld = qryList1.Where(Function(p) p.pkey = item.pkey).FirstOrDefault()
                    If qryOld IsNot Nothing Then
                        db.comm_transfer_amounts.DeleteOnSubmit(qryOld)
                    End If
                Else
                    Dim qryOld = qryList1.Where(Function(p) p.pkey = item.pkey).FirstOrDefault()
                    If qryOld Is Nothing Then
                        db.comm_transfer_amounts.InsertOnSubmit(item)
                    Else
                        If item.RecordState = BaseBeauty.enuRecordState.Modified Then
                            qryOld.amount = item.amount
                            qryOld.update_name = CurrentUser.instance.LoginInfo.emp_name
                            qryOld.update_date = svrDate
                        End If
                    End If

                End If
            Next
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

    Shared Function Update轉介獎金例外設定(lst As List(Of comm_referral_exception)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            rs.IsSuccess = True
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryOld = db.comm_referral_exceptions.ToList
                If qryOld.Count > 0 Then
                    db.comm_referral_exceptions.DeleteAllOnSubmit(qryOld)
                End If
                If lst.Count > 0 Then
                    db.comm_referral_exceptions.InsertAllOnSubmit(lst)
                End If
                db.SubmitChanges()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function Update外部人員轉介清單(lst As List(Of ord010_ReferralRate)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            rs.IsSuccess = True
            Using db As New BeautyDCDataContext(ConnStr)

                For Each item In lst
                    Dim pkey = item.Pkey
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            db.ord010_ReferralRates.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.ord010_ReferralRates.FirstOrDefault(Function(p) p.Pkey = pkey)
                            If qry IsNot Nothing Then
                                db.ord010_ReferralRates.DeleteOnSubmit(qry)

                            End If
                        Case Else

                    End Select
                Next
                db.SubmitChanges()

            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function Get獎金檢視權限() As List(Of comm_permission)
        Dim retVal As New List(Of comm_permission)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" select a.*, b.emp_name as audit_emp_name from comm_permission a ")
            sb.Append(" join empp010 b on b.emp_id = a.audit_emp_id ")
            sb.Append(" WHERE IsNULL(b.account_disabled, 0) = 0 ")
            retVal = SQLtoLinqCollection(Of comm_permission)(sb.ToString())
        End Using
        Return retVal
    End Function

    Shared Function Get獎金檢視權限(emp_id As String) As List(Of comm_permission)
        Dim retVal As New List(Of comm_permission)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim lst = db.empp010s.Where(Function(p) Not p.account_disabled).ToList()
            If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                For Each em In lst
                    Dim perm As New comm_permission
                    perm.pkey = Guid.NewGuid
                    perm.emp_id = emp_id
                    perm.audit_emp_id = em.emp_id
                    perm.audit_emp_name = em.emp_name
                    retVal.Add(perm)
                Next
            Else
                retVal = db.comm_permissions.Where(Function(p) p.emp_id = emp_id).ToList
                retVal = retVal.Where(Function(p) lst.Where(Function(pp) pp.emp_id = p.audit_emp_id).Any).ToList()
            End If

        End Using
        Return retVal
    End Function

    Shared Function GetCommSaleBonusConfigs() As List(Of comm_sale_bonus_config)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retVal = db.comm_sale_bonus_configs.ToList
            Return retVal
        End Using
    End Function

    Shared Function Update獎金檢視權限(lst As List(Of comm_permission)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            rs.IsSuccess = True
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.comm_permissions.ToList
                db.comm_permissions.DeleteAllOnSubmit(qry)
                db.comm_permissions.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Shared Function Get重要銷售項目_Heal() As List(Of comm_critical_item_H)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retval = db.comm_critical_item_Hs.ToList
            Return retval
        End Using
    End Function

    Shared Function Get重要銷售項目_Prod() As List(Of comm_critical_item_P)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim retval = db.comm_critical_item_Ps.ToList
            Return retval
        End Using
    End Function
    Shared Function Update重要銷售項目(HealItems As List(Of comm_critical_item_H), ProdItems As List(Of comm_critical_item_P)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In HealItems
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = db.comm_critical_item_Hs.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry Is Nothing Then
                                db.comm_critical_item_Hs.InsertOnSubmit(item)
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.comm_critical_item_Hs.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.comm_critical_item_Hs.DeleteOnSubmit(qry)
                            End If
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = db.comm_critical_item_Hs.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                If Not item.perc.HasValue Then
                                    item.perc = 0
                                End If
                                qry.perc = item.perc
                            End If
                    End Select
                Next

                For Each item In ProdItems
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = db.comm_critical_item_Ps.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry Is Nothing Then
                                db.comm_critical_item_Ps.InsertOnSubmit(item)
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.comm_critical_item_Ps.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.comm_critical_item_Ps.DeleteOnSubmit(qry)
                            End If
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = db.comm_critical_item_Ps.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                If Not item.perc.HasValue Then
                                    item.perc = 0
                                End If
                                qry.perc = item.perc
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

    Shared Function GetTransferAmountList() As List(Of comm_transfer_amount)
        Dim retVal As List(Of comm_transfer_amount)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_transfer_amounts.ToList
            For Each item In retVal
                item.RecordState = BaseBeauty.enuRecordState.None
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetTransferMonthList() As List(Of comm_transfer_month)
        Dim retVal As List(Of comm_transfer_month)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_transfer_months.ToList
            For Each item In retVal
                item.RecordState = BaseBeauty.enuRecordState.None
            Next
        End Using
        Return retVal
    End Function

    Shared Function GetManagers() As List(Of comm_manager)
        Dim retval As List(Of comm_manager)
        Using db As New BeautyDCDataContext(ConnStr)
            retval = db.comm_managers.ToList
        End Using
        Return retval
    End Function

    Shared Function GetSummConsultants() As List(Of comm_consultant)
        Dim retval As List(Of comm_consultant)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" Select ISNULL(c.pkey, NewId()) As pkey ")
            sb.Append(" , e.emp_id, e.emp_name ")
            sb.Append(" , ISNULL(c.perc, 0) As perc ")
            sb.Append(" , ISNULL(c.create_user, 'sys') as create_user, ISNULL(c.create_date, GetDate()) as create_date ")
            sb.Append(" FROM empp010 e ")
            sb.Append(" JOIN sec_EmpInPosition ep ON ep.emp_id = e.emp_id  ")
            sb.Append(" JOIN sec_Position p ON p.position_id = ep.position_id ")
            sb.Append(" LEFT JOIN comm_consultant c ON c.emp_id = e.emp_id ")
            sb.Append(" WHERE p.position = '諮詢師' ")
            sb.Append(" AND e.account_disabled = 0 ")
            retval = SQLtoLinqCollection(Of comm_consultant)(sb.ToString())

            For Each item In retval
                If item.create_user = "sys" Then
                    item.create_user = CurrentUser.instance.LoginInfo.emp_name
                    item.RecordState = BaseBeauty.enuRecordState.Inserted
                Else
                    item.RecordState = BaseBeauty.enuRecordState.None
                End If
            Next
        End Using
        Return retval
    End Function

    Shared Function Update經理人員(lst As List(Of comm_manager)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try

            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = db.comm_managers.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry Is Nothing Then
                                db.comm_managers.InsertOnSubmit(item)
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = db.comm_managers.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.comm_managers.DeleteOnSubmit(qry)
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

    Shared Function Update諮詢師(lst As List(Of comm_consultant)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qryList = db.comm_consultants.ToList
                For Each item In lst
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = qryList.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry Is Nothing Then
                                db.comm_consultants.InsertOnSubmit(item)
                            End If
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = qryList.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                qry.perc = item.perc
                            Else
                                db.comm_consultants.InsertOnSubmit(item)
                            End If
                        Case BaseBeauty.enuRecordState.Deleted
                            Dim qry = qryList.Where(Function(p) p.pkey = item.pkey).FirstOrDefault
                            If qry IsNot Nothing Then
                                db.comm_consultants.DeleteOnSubmit(qry)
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

    Shared Function Get保養品百分比() As List(Of prod010)
        Dim retVal As New List(Of prod010)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim sb As New StringBuilder
            sb.Append(" SELECT prod.*, ir.item_name as root_name, cat.prod_sub_cat ")
            sb.Append(" FROM prod010 prod ")
            sb.Append(" LEFT JOIN prod_sub_category cat ON cat.pkey_sub_cat = prod.pkey_sub_cat ")
            sb.Append(" LEFT JOIN item_root ir ON ir.pkey_root = cat.pkey_root ")
            sb.Append(" WHERE ISNULL(prod.sale_item, 0) = 1 ")
            sb.Append(" AND ISNULL(prod.is_deleted,0) = 0 ")
            sb.Append(" ORDER BY LEN(prod.prod_no) DESC, prod.prod_no ")

            retVal = SQLtoLinqCollection(Of prod010)(sb.ToString())
            For Each item In retVal
                If Not item.perc_consult.HasValue Then
                    item.perc_consult = 0
                End If
                If Not item.perc_medicare.HasValue Then
                    item.perc_medicare = 0
                End If
                If Not item.perc_tsf_init.HasValue Then
                    item.perc_tsf_init = 0
                End If
                If Not item.perc_tsf_next.HasValue Then
                    item.perc_tsf_next = 0
                End If
            Next
        End Using
        Return retVal
    End Function

    Shared Function Update保養品百分比(lst As List(Of prod010)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim prodList = db.prod010s.Where(Function(p) Not (p.is_deleted.HasValue AndAlso p.is_deleted = True)).ToList
                For Each item In lst
                    Dim qry = prodList.Where(Function(p) p.prod_no = item.prod_no).FirstOrDefault
                    If qry IsNot Nothing Then
                        qry.perc_tsf_init = item.perc_tsf_init
                        qry.perc_tsf_next = item.perc_tsf_next
                        qry.perc_consult = item.perc_consult
                        qry.perc_medicare = item.perc_medicare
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

    Shared Function GetSpecialDoctorRatio() As List(Of comm_config)
        Dim lst As New List(Of comm_config)
        Using db As New BeautyDCDataContext(ConnStr)
            Dim comm_types As String() = {"SDA", "SDB"}
            lst = db.comm_configs.Where(Function(p) comm_types.Contains(p.comm_type)).ToList
        End Using
        Return lst
    End Function

    Shared Function UpdateSpecialDoctorRatio(lst As List(Of comm_config)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Dim pkey = item.pkey
                    Dim qry = db.comm_configs.Where(Function(p) p.pkey = pkey).FirstOrDefault
                    If qry IsNot Nothing Then
                        db.comm_configs.DeleteOnSubmit(qry)
                    End If
                    db.comm_configs.InsertOnSubmit(item)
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

    Public Shared Function UpdateOperationAdjustA(sender As ord010_item) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim pkey_ord_item = sender.pkey
                Dim master_name As String = sender.master_name
                Dim item_name As String = sender.item_name
                Dim part_name As String = sender.part_name
                Dim detail_name As String = sender.detail_name
                Dim heal_detail_no As String = sender.heal_detail_no
                Dim ratioA As Double = 100

                If sender.OperationAdjustA Then
                    Dim qrySDA = db.comm_configs.Where(Function(p) p.comm_type = "SDA").FirstOrDefault
                    If qrySDA IsNot Nothing Then
                        ratioA = qrySDA.perc1.Value
                    End If
                    Dim opAs = db.comm_operation_adjust_As.Where(Function(p) p.pkey_ord_item = pkey_ord_item).ToList()
                    If opAs.Count > 0 Then
                        db.comm_operation_adjust_As.DeleteAllOnSubmit(opAs)
                    End If
                    Dim opA = New comm_operation_adjust_A
                    db.comm_operation_adjust_As.InsertOnSubmit(opA)
                    With opA
                        .pkey_ord_item = pkey_ord_item
                        .master_name = master_name
                        .item_name = item_name
                        .part_name = part_name
                        .detail_name = detail_name
                        .heal_detail_no = heal_detail_no
                        .create_name = CurrentUser.instance.LoginInfo.emp_name
                        .create_date = svrDate
                        .ratio = ratioA
                    End With
                    db.SubmitChanges()
                Else
                    Dim opAs = db.comm_operation_adjust_As.Where(Function(p) p.pkey_ord_item = pkey_ord_item).ToList()
                    If opAs.Count > 0 Then
                        db.comm_operation_adjust_As.DeleteAllOnSubmit(opAs)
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

    Public Shared Function GetOperationAdjustVersions() As List(Of comm_operation_adjust_ratio)
        Dim retVal As New List(Of comm_operation_adjust_ratio)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_operation_adjust_ratios.ToList()
            For Each item In retVal
                item.record_state = enuRecordState.None
            Next
        End Using

        Return retVal.OrderByDescending(Function(p) p.mon).OrderByDescending(Function(p) p.yr).ToList()
    End Function

    Public Shared Function UpdateOperationAdjustVersions(lst As List(Of comm_operation_adjust_ratio)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim svrDate = Factory.ServerDateTime
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Dim pkey = item.pkey
                    Select Case item.record_state
                        Case enuRecordState.Inserted
                            Dim qryOld = db.comm_operation_adjust_ratios.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            item.create_date = svrDate
                            item.create_name = CurrentUser.instance.LoginInfo.emp_name
                            If qryOld IsNot Nothing Then
                                db.comm_operation_adjust_ratios.DeleteOnSubmit(qryOld)
                                db.SubmitChanges()
                            End If
                            db.comm_operation_adjust_ratios.InsertOnSubmit(item)
                            db.SubmitChanges()

                        Case enuRecordState.Modified
                            Dim ver = db.comm_operation_adjust_ratios.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If ver Is Nothing Then
                                ver = New comm_operation_adjust_ratio
                                ver.pkey = pkey
                                ver.yr = item.yr
                                ver.mon = item.mon

                                ver.create_date = svrDate
                                ver.create_name = CurrentUser.instance.LoginInfo.emp_name

                            End If
                            ver.ratioA = item.ratioA
                            ver.ratioB = item.ratioB
                            ver.update_date = svrDate
                            ver.update_name = CurrentUser.instance.LoginInfo.emp_name
                            db.SubmitChanges()
                        Case enuRecordState.Deleted
                            Dim ver = db.comm_operation_adjust_ratios.Where(Function(p) p.pkey = pkey).FirstOrDefault
                            If ver IsNot Nothing Then
                                db.comm_operation_adjust_ratios.DeleteOnSubmit(ver)
                                db.SubmitChanges()
                            End If
                    End Select
                Next

                Dim delList = lst.Where(Function(p) p.record_state = enuRecordState.Deleted).ToList()
                For Each del In delList
                    lst.Remove(del)
                Next
                For Each item In lst
                    item.record_state = enuRecordState.None
                Next
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
            rs.Tag = ex
        End Try
        Return rs
    End Function

    Public Shared Function GetCommGroupNumbers() As List(Of comm_group_number)
        Dim retVal As New List(Of comm_group_number)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_numbers.ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetCommGroupNumberRatios() As List(Of comm_group_number_ratio)
        Dim retVal As New List(Of comm_group_number_ratio)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_number_ratios.ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetCommGroupManagers() As List(Of comm_group_manager)
        Dim retVal As New List(Of comm_group_manager)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_managers.ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetCommGroupSpecialMembers() As List(Of comm_group_special_member)
        Dim retVal As New List(Of comm_group_special_member)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_special_members.ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetCommGroupPractitioners() As List(Of comm_group_practitioner)
        Dim retVal As New List(Of comm_group_practitioner)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_practitioners.ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetCommGroups() As List(Of comm_group)
        Dim retVal As New List(Of comm_group)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_groups.ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function GetCommGroupMembers() As List(Of comm_group_member)
        Dim retVal As New List(Of comm_group_member)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_group_members.ToList()
            For Each item In retVal
                Dim emp_id = item.emp_id
                Dim positions = Emp.GetJoinedPositionsByEmpID(emp_id)
                item.position = String.Join("/", positions.ToArray)
            Next
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateGroupNumber(sender As comm_group_number) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.comm_group_numbers.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim group_num = sender.group_num
                        Dim qryOld = db.comm_group_numbers.Where(Function(p) p.group_num = group_num).FirstOrDefault()
                        If qryOld IsNot Nothing Then
                            db.comm_group_numbers.DeleteOnSubmit(qryOld)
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

    Public Shared Function UpdateGroup(sender As comm_group) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.comm_groups.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim pkey_group = sender.pkey_group
                        Dim qryOld = db.comm_groups.Where(Function(p) p.pkey_group = pkey_group).FirstOrDefault()
                        If qryOld IsNot Nothing Then
                            db.comm_groups.DeleteOnSubmit(qryOld)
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

    Public Shared Function UpdateGroupNumberRatio(sender As comm_group_number_ratio) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.comm_group_number_ratios.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim pkey_ratio = sender.pkey_ratio
                        Dim qryOld = db.comm_group_number_ratios.Where(Function(p) p.pkey_ratio = pkey_ratio).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.comm_group_number_ratios.DeleteOnSubmit(qryOld)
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

    Public Shared Function UpdateGroupPractitioner(sender As comm_group_practitioner) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.comm_group_practitioners.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim pkey_practitioner = sender.pkey_practitioner
                        Dim qryOld = db.comm_group_practitioners.Where(Function(p) p.pkey_practitioner = pkey_practitioner).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.comm_group_practitioners.DeleteOnSubmit(qryOld)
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

    'Public Shared Function UpdateGroupPractitioner(sender As comm_group_practitioner) As ReturnStatus
    '    Dim rs As New ReturnStatus
    '    Try
    '        Using db As New BeautyDCDataContext(ConnStr)
    '            Select Case sender.RecordState
    '                Case BaseBeauty.enuRecordState.Inserted
    '                    db.comm_group_practitioners.InsertOnSubmit(sender)
    '                    db.SubmitChanges()
    '                Case BaseBeauty.enuRecordState.Deleted
    '                    Dim pkey_practitioner = sender.pkey_practitioner
    '                    Dim qryOld = db.comm_group_practitioners.Where(Function(p) p.pkey_practitioner = pkey_practitioner).FirstOrDefault
    '                    If qryOld IsNot Nothing Then
    '                        db.comm_group_practitioners.DeleteOnSubmit(qryOld)
    '                        db.SubmitChanges()
    '                    End If
    '            End Select
    '        End Using
    '        rs.IsSuccess = True
    '    Catch ex As Exception
    '        rs.IsSuccess = False
    '        rs.message = ex.Message
    '    End Try
    '    Return rs
    'End Function

    Public Shared Function UpdateGroupManager(sender As comm_group_manager) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.comm_group_managers.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim pkey_manager = sender.pkey_manager
                        Dim qryOld = db.comm_group_managers.Where(Function(p) p.pkey_manager = pkey_manager).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.comm_group_managers.DeleteOnSubmit(qryOld)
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

    Public Shared Function UpdateGroupMember(sender As comm_group_member) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.comm_group_members.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim pkey_member = sender.pkey_member
                        Dim qryOld = db.comm_group_members.Where(Function(p) p.pkey_member = pkey_member).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.comm_group_members.DeleteOnSubmit(qryOld)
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

    Public Shared Function UpdateGroupSpecialMember(sender As comm_group_special_member) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Select Case sender.RecordState
                    Case BaseBeauty.enuRecordState.Inserted
                        db.comm_group_special_members.InsertOnSubmit(sender)
                        db.SubmitChanges()
                    Case BaseBeauty.enuRecordState.Deleted
                        Dim pkey_special_member = sender.pkey_special_member
                        Dim qryOld = db.comm_group_special_members.Where(Function(p) p.pkey_special_member = pkey_special_member).FirstOrDefault
                        If qryOld IsNot Nothing Then
                            db.comm_group_special_members.DeleteOnSubmit(qryOld)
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

    Shared Function UpdateOperationAdjustAmounts(emp_id As String, yr As Integer, mon As Integer, lst As List(Of comm_operation_adjust_amount)) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim db As New BeautyDCDataContext(ConnStr)
        Try
            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            Dim qryOld = db.comm_operation_adjust_amounts.Where(Function(p) p.emp_id = emp_id _
                                                                       AndAlso p.yr = yr _
                                                                        AndAlso p.mon = mon).ToList()
            If qryOld.Count > 0 Then
                db.comm_operation_adjust_amounts.DeleteAllOnSubmit(qryOld)
                db.SubmitChanges()
            End If

            db.comm_operation_adjust_amounts.InsertAllOnSubmit(lst)
            db.SubmitChanges()

            db.Transaction.Commit()
            rs.IsSuccess = True
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = rs.message
        Finally
            db.Connection.Close()
            db.Connection.Dispose()
            db.Dispose()
        End Try

        Return rs
    End Function

    Public Shared Function UpdateDoctorReferral(lst As List(Of sp_doctor_Record_OrderItem_TempResult)) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim svrDate = Factory.ServerDateTime
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In lst
                    Dim record_id As Integer = item.record_id
                    Dim order_num As String = item.order_num
                    Dim pkey_item As Guid = item.pkey_item
                    Dim heal_item_no As String = item.heal_item_no
                    Dim heal_detail_no As String = item.heal_detail_no
                    Dim full_name As String = item.full_name

                    Dim qry = db.comm_doctor_referrals.Where(Function(p) p.record_id = record_id _
                                                       AndAlso p.order_num = order_num _
                                                       AndAlso p.pkey_item = pkey_item).FirstOrDefault


                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Modified
                            If qry Is Nothing Then
                                qry = New comm_doctor_referral
                                db.comm_doctor_referrals.InsertOnSubmit(qry)
                                qry.record_id = record_id
                                qry.order_num = order_num
                                qry.pkey_item = pkey_item
                                qry.create_date = svrDate
                                qry.create_user = CurrentUser.instance.LoginInfo.emp_name
                            End If
                            qry.referral = item.shared_referral
                            qry.heal_item_no = heal_item_no
                            qry.heal_detail_no = heal_detail_no
                            qry.full_name = full_name

                            qry.update_user = CurrentUser.instance.LoginInfo.emp_name
                            qry.update_date = svrDate
                            db.SubmitChanges()
                        Case BaseBeauty.enuRecordState.Deleted
                            If qry IsNot Nothing Then
                                db.comm_doctor_referrals.DeleteOnSubmit(qry)
                                db.SubmitChanges()
                            End If
                    End Select
                Next
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Public Shared Function GetCommSummarySaleReport(yr As Integer, mon As Integer, byPass As Boolean) As List(Of sp_getComm_SummSale_REPORTResult)
        Dim retVal As New List(Of sp_getComm_SummSale_REPORTResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_getComm_SummSale_REPORT(yr, mon, byPass).ToList()
        End Using
        Return retVal
    End Function

    Shared Function GetAnesthesiaCost(ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_GetCommAnesthesiaCostResult)
        'Dim sql As String = "exec sp_GetCommAnesthesiaCost 2023,6"
        'Dim retVal = SQLtoLinqCollection(Of Integer)(Sql)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 180
            'Dim retval1 = db.ExecuteQuery(Of Integer)(sql).ToList()

            Dim retVal = db.sp_GetCommAnesthesiaCost(yr, mon).ToList()
            Return retVal

            'Return New List(Of sp_GetCommAnesthesiaCostResult) 'retVal
        End Using

    End Function

    Shared Function GetPractitionerServices(ByVal yr As Integer, ByVal mon As Integer) As List(Of sp_Stat_PractitionerServiceResult)
        Using db As New BeautyDCDataContext(ConnStr)
            db.CommandTimeout = 180
            Dim retVal = db.sp_Stat_PractitionerService(yr, mon).ToList()
            Return retVal
        End Using
    End Function

    Public Shared Function UpdateSummaryPerformances(yr As Integer, mon As Integer, lst As List(Of CompanySummaryPerformance)) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.CompanySummaryPerformances.Where(Function(p) p.ReportYear = yr AndAlso
                                                        p.ReportMonth = mon).ToList()

                If qry.Count > 0 Then
                    db.CompanySummaryPerformances.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.CompanySummaryPerformances.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function UpdateSummaryReferrals(yr As Integer, mon As Integer, lst As List(Of CompanySummaryReferral)) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.CompanySummaryReferrals.Where(Function(p) p.ReportYear = yr AndAlso
                                                        p.ReportMonth = mon).ToList()

                If qry.Count > 0 Then
                    db.CompanySummaryReferrals.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.CompanySummaryReferrals.InsertAllOnSubmit(lst)
                db.SubmitChanges()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function UpdateSummaryOperations(yr As Integer, mon As Integer,
                                                   lst As List(Of CompanySummaryOperation),
                                                   detailDoctor As List(Of CompanyDetailOperationDoctor),
                                                   detailNurseAssist As List(Of CompanyDetailOperationNurseAssist),
                                                   detailNurseService As List(Of CompanyDetailOperationNurseService),
                                                   detailPractitionerService As List(Of CompanyDetailOperationPractitionerService)) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.CompanySummaryOperations.Where(Function(p) p.ReportYear = yr AndAlso
                                                        p.ReportMonth = mon).ToList()

                If qry.Count > 0 Then
                    db.CompanySummaryOperations.DeleteAllOnSubmit(qry)
                End If
                Dim qryDoctor = db.CompanyDetailOperationDoctors.Where(Function(p) p.ReportYear = yr AndAlso
                                                        p.ReportMonth = mon).ToList()
                If qryDoctor.Count > 0 Then
                    db.CompanyDetailOperationDoctors.DeleteAllOnSubmit(qryDoctor)
                End If
                Dim qryNurseAssist = db.CompanyDetailOperationNurseAssists.Where(Function(p) p.ReportYear = yr AndAlso
                                                        p.ReportMonth = mon).ToList()
                If qryNurseAssist.Count > 0 Then
                    db.CompanyDetailOperationNurseAssists.DeleteAllOnSubmit(qryNurseAssist)
                End If
                Dim qryNurseService = db.CompanyDetailOperationNurseServices.Where(Function(p) p.ReportYear = yr AndAlso
                                                        p.ReportMonth = mon).ToList()
                If qryNurseService.Count > 0 Then
                    db.CompanyDetailOperationNurseServices.DeleteAllOnSubmit(qryNurseService)
                End If
                Dim qryPractitionerService = db.CompanyDetailOperationPractitionerServices.Where(Function(p) p.ReportYear = yr AndAlso
                                                        p.ReportMonth = mon).ToList()
                If qryPractitionerService.Count > 0 Then
                    db.CompanyDetailOperationPractitionerServices.DeleteAllOnSubmit(qryPractitionerService)
                End If

                db.CompanySummaryOperations.InsertAllOnSubmit(lst)

                db.CompanyDetailOperationDoctors.InsertAllOnSubmit(detailDoctor)
                db.CompanyDetailOperationNurseAssists.InsertAllOnSubmit(detailNurseAssist)
                db.CompanyDetailOperationNurseServices.InsertAllOnSubmit(detailNurseService)
                db.CompanyDetailOperationPractitionerServices.InsertAllOnSubmit(detailPractitionerService)
                db.SubmitChanges()
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function GetNurseBoardList() As List(Of comm_NurseBoard)
        Dim retVal As New List(Of comm_NurseBoard)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT *,DATEDIFF(m, ")
        sb.Append(" CONVERT(varchar, BoardYear) + '/' + CONVERT(varchar, BoardMonth) + '/1',GetDate()) As TotalBoardMonths ")
        sb.Append(" FROM comm_NurseBoard ")
        retVal = SQLtoLinqCollection(Of comm_NurseBoard)(sb.ToString())
        Return retVal
    End Function

    Public Shared Function GetNurseBoardWeighList() As List(Of comm_NurseBoardWeigh)
        Dim retVal As New List(Of comm_NurseBoardWeigh)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.comm_NurseBoardWeighs.ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateNurseBoard(sender As List(Of comm_NurseBoard)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.comm_NurseBoards.ToList()
                If qry.Count > 0 Then
                    db.comm_NurseBoards.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.comm_NurseBoards.InsertAllOnSubmit(sender)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs

    End Function

    Public Shared Function UpdateNurseBoardWeigh(sender As List(Of comm_NurseBoardWeigh)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim qry = db.comm_NurseBoardWeighs.ToList()
                If qry.Count > 0 Then
                    db.comm_NurseBoardWeighs.DeleteAllOnSubmit(qry)
                    db.SubmitChanges()
                End If
                db.comm_NurseBoardWeighs.InsertAllOnSubmit(sender)
                db.SubmitChanges()
            End Using
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs

    End Function

    Public Shared Function GetSummaryReportLock(yr As Integer, mon As Integer, lockReportType As String) As CompanySummaryReportLock
        Dim retVal As CompanySummaryReportLock = Nothing
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.CompanySummaryReportLocks.FirstOrDefault(Function(p) p.ReportYear = yr AndAlso
                                                            p.ReportMonth = mon AndAlso
                                                            p.ReportType = lockReportType)

        End Using
        Return retVal
    End Function

    Public Shared Function LockSummaryReport(sender As CompanySummaryReportLock) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                Dim reportYear = sender.ReportYear
                Dim reportMOnth = sender.ReportMonth
                Dim pkey = sender.pkey
                Dim qry = db.CompanySummaryReportLocks.FirstOrDefault(Function(p) p.ReportYear = reportYear AndAlso p.ReportMonth = reportMOnth)
                If qry Is Nothing Then
                    qry = New CompanySummaryReportLock
                    qry.pkey = sender.pkey
                    qry.ReportYear = sender.ReportYear
                    qry.ReportMonth = sender.ReportMonth
                    sender.CreateTime = sender.CreateTime
                    sender.CerateUser = sender.CerateUser
                    db.CompanySummaryReportLocks.InsertOnSubmit(sender)
                End If
                qry.IsLocked = sender.IsLocked
                qry.ReportLockedUser = sender.ReportLockedUser
                qry.ReportLockedTime = sender.ReportLockedTime
                qry.ReportUnlockedTime = sender.ReportUnlockedTime
                qry.ReportUnlockedUser = sender.ReportUnlockedUser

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
    ''' 取得醫生基本費用設定表
    ''' </summary>
    ''' <returns></returns>
    Public Shared Function GetDoctorBaseCost(Optional CommYear As Integer? = Nothing, Optional commMonth As Integer? = Nothing) As List(Of comm_DoctorBaseCost)
        Dim sb As New StringBuilder()
        Dim retVal As New List(Of comm_DoctorBaseCost)
        Dim db As New BeautyDCDataContext(ConnStr)
        Dim svrDate = Factory.ServerDateTime
        If Not CommYear.HasValue Then
            CommYear = svrDate.Year
            commMonth = svrDate.Month
        End If

        Dim commYearMonth As New Date(CommYear, commMonth, 1)

        sb.Append(" SELECT e.* FROM empp010 e ")
        sb.Append(" JOIN sec_EmpInPosition ep ON ep.emp_id = e.emp_id ")
        sb.Append(" JOIN sec_Position p ON p.position_id = ep.position_id ")
        sb.Append(" WHERE p.position = '醫生' ")
        sb.Append(" AND e.account_disabled = 0 ")
        Dim lstDoctor = Factory.SQLtoLinqCollection(Of empp010)(sb.ToString)
        retVal = db.comm_DoctorBaseCosts.Where(Function(p) p.CommYear = CommYear AndAlso p.CommMonth = commMonth).ToList()

        For Each emp In lstDoctor
            Dim empId = emp.emp_id
            If String.IsNullOrEmpty(emp.emp_name) Then
                emp.emp_name = emp.emp_id
            End If
            Dim empName As String = emp.emp_name

            Dim empBaseCost = retVal.FirstOrDefault(Function(p) p.emp_id = empId)
            If empBaseCost Is Nothing Then
                empBaseCost = New comm_DoctorBaseCost
                empBaseCost.CommYear = CommYear
                empBaseCost.CommMonth = commMonth
                empBaseCost.emp_id = empId
                empBaseCost.emp_name = empName
                empBaseCost.ExpenseShare = 1
                empBaseCost.CreateDate = svrDate
                empBaseCost.CreateUser = CurrentUser.instance.LoginInfo.emp_name

                Dim sb1 As New StringBuilder()
                sb1.Append(" SELECT TOP 1 * FROM comm_DoctorBaseCost ")
                sb1.Append(String.Format(" WHERE emp_id = '{0}' ", empId))
                sb1.Append(String.Format(" AND CONVERT(date,CONVERT(varchar,CommYear) + '/' + CONVERT(varchar,CommMonth) + '/1') < '{0}' ", commYearMonth.ToString("yyyy/MM/dd")))
                sb1.Append(" ORDER BY CONVERT(date,CONVERT(varchar,CommYear) + '/' + CONVERT(varchar,CommMonth) + '/1') DESC ")
                Dim empBaseCostLast = Factory.SQLtoLinqInstance(Of comm_DoctorBaseCost)(sb1.ToString())

                If empBaseCostLast Is Nothing Then
                    sb1.Clear()
                    sb1.Append(" SELECT TOP 1 * FROM comm_DoctorBaseCost ")
                    sb1.Append(String.Format(" WHERE emp_id = '{0}' ", empId))
                    sb1.Append(String.Format(" AND CONVERT(date,CONVERT(varchar,CommYear) + '/' + CONVERT(varchar,CommMonth) + '/1') > '{0}' ", commYearMonth.ToString("yyyy/MM/dd")))
                    sb1.Append(" ORDER BY CONVERT(date,CONVERT(varchar,CommYear) + '/' + CONVERT(varchar,CommMonth) + '/1') ")
                    empBaseCostLast = Factory.SQLtoLinqInstance(Of comm_DoctorBaseCost)(sb1.ToString())
                End If

                If empBaseCostLast IsNot Nothing Then
                    empBaseCost.IsSurgeryDoctor = empBaseCostLast.IsSurgeryDoctor
                    empBaseCost.ClinicCost = empBaseCostLast.ClinicCost
                    empBaseCost.TravelExpense = empBaseCostLast.TravelExpense
                    empBaseCost.OtherExpense = empBaseCostLast.OtherExpense
                    empBaseCost.ExpenseShare = empBaseCostLast.ExpenseShare
                Else
                    empBaseCost.IsSurgeryDoctor = False
                    empBaseCost.ClinicCost = 0
                    empBaseCost.TravelExpense = 0
                    empBaseCost.OtherExpense = 0
                    empBaseCost.ExpenseShare = 1
                End If
                If Not empBaseCost.ExpenseShare.HasValue Then
                    empBaseCost.ExpenseShare = 1
                End If

                db.comm_DoctorBaseCosts.InsertOnSubmit(empBaseCost)
                retVal.Add(empBaseCost)
            End If
        Next
        db.SubmitChanges()

        For Each item In retVal
            If Not item.ExpenseShare.HasValue Then
                item.ExpenseShare = 1
            End If
            item.RecordState = BaseBeauty.enuRecordState.None
        Next
        Return retVal
    End Function

    Public Shared Function UpdateDoctorBaseCost(sender As List(Of comm_DoctorBaseCost)) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim createUser = CurrentUser.instance.LoginInfo.emp_name
            Dim createDate = ServerDateTime()

            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    Dim commYear = item.CommYear
                    Dim commMonth = item.CommMonth
                    Dim emp_id = item.emp_id
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Modified
                            Dim baseCost = db.comm_DoctorBaseCosts.FirstOrDefault(Function(p) p.CommYear = commYear AndAlso
                                                               p.CommMonth = commMonth AndAlso
                                                               p.emp_id = emp_id)
                            If baseCost IsNot Nothing Then
                                With baseCost
                                    .ClinicCost = item.ClinicCost
                                    .TravelExpense = item.TravelExpense
                                    .OtherExpense = item.OtherExpense
                                    .IsSurgeryDoctor = item.IsSurgeryDoctor
                                    .ExpenseShare = item.ExpenseShare

                                    .CreateUser = createUser
                                    .CreateDate = createDate
                                End With
                            Else
                                'baseCost = New comm_DoctorBaseCost
                                db.comm_DoctorBaseCosts.InsertOnSubmit(item)
                                'With baseCost
                                '    .CommYear = commYear
                                '    .CommMonth = commMonth
                                '    .emp_id = emp_id
                                '    .emp_name = item.emp_name
                                '    .IsSurgeryDoctor = item.IsSurgeryDoctor
                                '    .ClinicCost = item.ClinicCost
                                '    .TravelExpense = item.TravelExpense
                                '    .OtherExpense = item.OtherExpense
                                '    .CreateDate = item.CreateDate
                                '    .CreateUser = item.CreateUser
                                'End With
                            End If
                    End Select
                Next
                db.SubmitChanges()

                For Each item In sender
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function GetDoctorActualExpense(CommYear As Integer, commMonth As Integer) As List(Of comm_DoctorActualExpense)
        Dim retVal As New List(Of comm_DoctorActualExpense)

        Dim sb As New StringBuilder()

        Dim db As New BeautyDCDataContext(ConnStr)
        Dim svrDate = Factory.ServerDateTime

        sb.Append(" SELECT e.* FROM empp010 e ")
        sb.Append(" JOIN sec_EmpInPosition ep ON ep.emp_id = e.emp_id ")
        sb.Append(" JOIN sec_Position p ON p.position_id = ep.position_id ")
        sb.Append(" WHERE p.position = '醫生' ")
        sb.Append(" AND e.account_disabled = 0 ")
        Dim lstDoctor = Factory.SQLtoLinqCollection(Of empp010)(sb.ToString)
        retVal = db.comm_DoctorActualExpenses.Where(Function(p) p.CommYear = CommYear AndAlso p.CommMonth = commMonth).ToList()

        For Each emp In lstDoctor
            Dim empId = emp.emp_id
            If String.IsNullOrEmpty(emp.emp_name) Then
                emp.emp_name = emp.emp_id
            End If
            Dim empName As String = emp.emp_name

            Dim empActualCost = retVal.FirstOrDefault(Function(p) p.emp_id = empId)
            If empActualCost Is Nothing Then
                empActualCost = New comm_DoctorActualExpense
                empActualCost.CommYear = CommYear
                empActualCost.CommMonth = commMonth
                empActualCost.emp_id = empId
                empActualCost.emp_name = empName
                empActualCost.ActualExpense = 0
                empActualCost.CreateDate = svrDate
                empActualCost.CreateUser = CurrentUser.instance.LoginInfo.emp_name
                db.comm_DoctorActualExpenses.InsertOnSubmit(empActualCost)
                retVal.Add(empActualCost)
            End If
        Next
        db.SubmitChanges()

        For Each item In retVal
            If Not item.ActualExpense.HasValue Then
                item.ActualExpense = 0
            End If
            item.RecordState = BaseBeauty.enuRecordState.None
        Next
        Return retVal
    End Function

    Public Shared Function UpdateDoctorActualExpense(sender As List(Of comm_DoctorActualExpense)) As ReturnStatus
        Dim rs As New ReturnStatus With {.IsSuccess = True}
        Try
            Dim createUser = CurrentUser.instance.LoginInfo.emp_name
            Dim createDate = ServerDateTime()

            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    Dim commYear = item.CommYear
                    Dim commMonth = item.CommMonth
                    Dim emp_id = item.emp_id
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Modified
                            Dim actualExpense = db.comm_DoctorActualExpenses.FirstOrDefault(Function(p) p.CommYear = commYear AndAlso
                                                               p.CommMonth = commMonth AndAlso
                                                               p.emp_id = emp_id)
                            If actualExpense IsNot Nothing Then
                                With actualExpense
                                    .ActualExpense = item.ActualExpense
                                    .CreateUser = createUser
                                    .CreateDate = createDate
                                End With
                            Else
                                'baseCost = New comm_DoctorBaseCost
                                db.comm_DoctorActualExpenses.InsertOnSubmit(item)
                            End If
                    End Select
                Next
                db.SubmitChanges()

                For Each item In sender
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next
            End Using
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function GetMonthlyDoctorActualExpense(yr As Integer, mon As Integer) As List(Of sp_GetDoctorActualExpenseResult)
        Dim retVal As List(Of sp_GetDoctorActualExpenseResult)
        Using db As New BeautyDCDataContext(ConnStr)
            retVal = db.sp_GetDoctorActualExpense(yr, mon).ToList()
        End Using
        Return retVal
    End Function

    Public Shared Function UpdateEventCompletedRates(sender As List(Of comm_EventCompleted)) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Using db As New BeautyDCDataContext(ConnStr)
                For Each item In sender
                    Dim pkey = item.pkey
                    Select Case item.RecordState
                        Case BaseBeauty.enuRecordState.Inserted
                            Dim qry = db.comm_EventCompleteds.FirstOrDefault(Function(p) p.pkey = pkey)
                            If qry IsNot Nothing Then
                                db.comm_EventCompleteds.DeleteOnSubmit(qry)
                            End If
                            db.comm_EventCompleteds.InsertOnSubmit(item)
                        Case BaseBeauty.enuRecordState.Modified
                            Dim qry = db.comm_EventCompleteds.FirstOrDefault(Function(p) p.pkey = pkey)
                            If qry IsNot Nothing Then
                                qry.CompletedRate = item.CompletedRate
                                qry.UpdateUser = item.UpdateUser
                                qry.UpdateDate = item.UpdateDate
                            End If
                    End Select
                Next
                db.SubmitChanges()
                For Each item In sender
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

    Public Shared Function UpdateCommSharedBonus(sender As List(Of comm_SharedBonus)) As ReturnStatus
        Dim retVal As New ReturnStatus

        Try
            Dim db As New BeautyDCDataContext(ConnStr)
            For Each item In sender
                Dim itemPkey As Guid = item.ItemPkey
                Dim reportYear As Integer = item.ReportYear
                Dim reportMonth As Integer = item.ReportMonth

                Dim inst = db.comm_SharedBonus.FirstOrDefault(Function(p) p.ItemPkey = itemPkey)
                If inst IsNot Nothing Then
                    inst.SharedBonus = item.SharedBonus
                    inst.ItemBonus = item.ItemBonus
                    inst.Bonus = item.Bonus
                    'inst.UnitBonus = item.UnitBonus
                Else
                    db.comm_SharedBonus.InsertOnSubmit(item)
                End If

                'Select Case item.RecordState
                '    Case BaseBeauty.enuRecordState.Inserted
                '        'Dim inst = db.comm_SharedBonus.FirstOrDefault(Function(p) p.ItemPkey = itemPkey)
                '        db.comm_SharedBonus.InsertOnSubmit(item)

                '    Case BaseBeauty.enuRecordState.Modified
                '        Dim inst = db.comm_SharedBonus.FirstOrDefault(Function(p) p.ItemPkey = itemPkey)
                '        If inst IsNot Nothing Then
                '            inst.SharedBonus = item.SharedBonus
                '            inst.ItemBonus = item.ItemBonus
                '            item.Bonus = item.Bonus
                '        Else
                '            db.comm_SharedBonus.InsertOnSubmit(item)
                '        End If

                'End Select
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
