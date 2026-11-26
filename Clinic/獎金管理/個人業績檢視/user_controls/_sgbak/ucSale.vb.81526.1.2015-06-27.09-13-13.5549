Public Class ucSale
    Private _SaleBonusConfigs As List(Of comm_sale_bonus_config)
    Public Property SaleBonusConfigs() As List(Of comm_sale_bonus_config)
        Get
            Return _SaleBonusConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_bonus_config))
            _SaleBonusConfigs = value
        End Set
    End Property

    Private _saleList As List(Of BeautyDAL.sp_getComm_SaleBonusResult)
    Public Property saleList() As List(Of BeautyDAL.sp_getComm_SaleBonusResult)
        Get
            Return _saleList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_SaleBonusResult))
            _saleList = value
        End Set
    End Property

    Private _emp_id As String
    Public Property emp_id() As String
        Get
            Return _emp_id
        End Get
        Set(ByVal value As String)
            _emp_id = value
        End Set
    End Property

    Public Sub LoadData()
        Dim poslst = BeautyBase.Emp.GetPositionsByEmpID(emp_id)
        Dim intPosition_ID As Integer
        Dim positions() As String = {"諮詢師", "醫美師"}
        grdConsultant.Visible = False
        grdBeauty.Visible = False
        pnlManager.Visible = False
        Dim strPosition As String = ""
        Dim PositionList As List(Of sec_Position) = Factory.GetPositions
        Dim 醫美師ID As Integer = PositionList.Where(Function(p) p.position = "醫美師").FirstOrDefault.position_id
        Dim 諮詢師ID As Integer = PositionList.Where(Function(p) p.position = "諮詢師").FirstOrDefault.position_id

        Dim consultantBonus As Integer = 0
        Dim beautyBonus As Integer = 0
        For Each item In poslst
            Try
                strPosition = item.position
                intPosition_ID = item.position_id
                If positions.Contains(strPosition) OrElse strPosition.Contains("經理") Then
                    Dim lst = saleList.Where(Function(p) p.position_id.HasValue AndAlso p.position_id = intPosition_ID).ToList
                    Dim intTotalCount As Integer = lst.Count

                    If item.position = "諮詢師" Then
                        grdConsultant.Rows.Band.Header.Caption = "諮詢師"
                        Dim strBType As String = ""
                        Dim lstSumm = (From l In lst Select l.payment_date, l.order_num, l.cust_name, l.ord_real_receiving, l.real_receiving, l.btype, l.order_perc, l.is_audit).ToList().Distinct()
                        dsConsultant.Rows.Clear()
                        dsConsultant.Rows.SetCount(lstSumm.Count)

                        If dsConsultant.Rows.Count = 0 Then
                            grdConsultant.Height = 50
                        ElseIf dsConsultant.Rows.Count < 10 Then
                            grdConsultant.Height = 300
                        Else
                            grdConsultant.Height = 400
                        End If
                        Dim idx As Integer
                        For i As Integer = 0 To lstSumm.Count - 1
                            idx = i
                            strBType = lstSumm(i).btype
                            Dim dr = grdConsultant.Rows(i)
                            dr.Tag = lstSumm(i)
                            dr.Cells("payment_date").Value = lstSumm(i).payment_date
                            dr.Cells("cust_name").Value = lstSumm(i).cust_name
                            dr.Cells("order_num").Value = lstSumm(i).order_num
                            dr.Cells("ord_real_receiving").Value = lstSumm(i).ord_real_receiving
                            'dr.Cells("divided_count").Value = 1 'lstSumm(i).divided_count
                            'Dim BTypeName As String = ""
                            'Select Case strBType
                            '    Case "H"
                            '        BTypeName = "療程(H)"
                            '    Case "P"
                            '        BTypeName = "保耗(P)"
                            'End Select
                            'dr.Cells("BTypeName").Value = BTypeName

                            'Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
                            Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
                            'real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
                            'total_bonus = dtlList.Select(Function(p) p.bonus).ToList().Sum()
                            If lstSumm(i).real_receiving.HasValue Then
                                dr.Cells("real_receiving").Value = lstSumm(i).real_receiving
                            End If
                            Dim perc As Double = 0
                            'If lstSumm(i).ord_real_receiving > 0 Then
                            '    perc = Math.Round(Convert.ToDouble(lstSumm(i).real_receiving / lstSumm(i).ord_real_receiving), 2)
                            'End If

                            If lstSumm(i).order_perc.HasValue Then
                                dr.Cells("perc").Value = lstSumm(i).order_perc
                            Else
                                dr.Cells("perc").Value = 0
                            End If

                            If lstSumm(i).is_audit.HasValue Then
                                dr.Cells("is_audit").Value = lstSumm(i).is_audit
                            Else
                                dr.Cells("is_audit").Value = False
                            End If

                            Dim qryOrd = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date _
                                                       AndAlso p.order_num = lstSumm(idx).order_num _
                                                       AndAlso p.cust_name = lstSumm(idx).cust_name _
                                                       AndAlso p.ord_real_receiving = lstSumm(idx).ord_real_receiving _
                                                       AndAlso p.real_receiving = lstSumm(idx).real_receiving _
                                                       AndAlso p.btype = lstSumm(idx).btype _
                                                       AndAlso p.order_perc = lstSumm(idx).order_perc _
                                                       AndAlso p.is_audit = lstSumm(idx).is_audit).ToList

                            Dim shared_payment = qryOrd.Select(Function(p) p.shared_payment).ToList.Sum()
                            dr.Cells("shared_payment").Value = shared_payment

                            Dim bonus = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).Select(Function(p) p.calc_real_receiving).ToList.Sum()
                            dr.Cells("bonus").Value = bonus
                            Select Case lstSumm(i).btype
                                Case "H"
                                    dr.Cells("btype").Value = "療程"
                                Case "P"
                                    dr.Cells("btype").Value = "保養品"
                            End Select
                            dr.Update()

                            'Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
                            'Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
                            'real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
                            ''total_bonus = dtlList.Select(Function(p) p..bonus).ToList().Sum()

                            'dr.Cells("real_receiving").Value = 0 'real_receivin
                            'dr.Cells("total_bonus").Value = total_bonus
                            'perc = BeautyBase.CommFactory.GetSaleBonusPerc(intPosition_ID, strBType, total_bonus)
                            'dr.Cells("perc").Value = perc
                            'bonus = Math.Round(total_bonus * perc, 0)
                            'dr.Cells("bonus").Value = bonus

                            'dr.Update()

                            dsConsultant.Rows(dr.Index).GetChildRows("detail").SetCount(dtlList.Count)
                            For j As Integer = 0 To dtlList.Count - 1
                                Try
                                    Dim drr = dr.ChildBands("detail").Rows(j)
                                    drr.Cells("prod_no").Value = dtlList(j).prod_no
                                    drr.Cells("prod_name").Value = dtlList(j).prod_name
                                    If dtlList(j).item_real_receiving.HasValue Then
                                        drr.Cells("real_receiving").Value = dtlList(j).item_real_receiving
                                    End If
                                    If dtlList(j).perc.HasValue Then
                                        drr.Cells("perc").Value = dtlList(j).perc
                                    End If
                                    If dtlList(j).calc_real_receiving.HasValue Then
                                        drr.Cells("bonus").Value = dtlList(j).calc_real_receiving
                                    End If

                                    drr.Update()
                                Catch ex As Exception
                                    Dim msg As String = ex.Message
                                End Try
                            Next

                        Next
                        grdConsultant.Dock = DockStyle.Top
                        grdConsultant.Visible = True

                        Exit For
                    ElseIf item.position = "醫美師" Then
                        grdConsultant.Rows.Band.Header.Caption = "醫美師"
                        Dim strBType As String = ""
                        Dim lstSumm = (From l In lst Select l.payment_date, l.order_num, l.cust_name, l.ord_real_receiving, l.real_receiving, l.btype).ToList().Distinct()
                        dsConsultant.Rows.Clear()
                        dsConsultant.Rows.SetCount(lstSumm.Count)

                        If dsConsultant.Rows.Count = 0 Then
                            grdConsultant.Height = 50
                        ElseIf dsConsultant.Rows.Count < 10 Then
                            grdConsultant.Height = 300
                        Else
                            grdConsultant.Height = 400
                        End If
                        Dim idx As Integer
                        For i As Integer = 0 To lstSumm.Count - 1
                            idx = i
                            strBType = lstSumm(i).btype
                            Dim dr = grdConsultant.Rows(i)
                            dr.Tag = lstSumm(i)
                            dr.Cells("payment_date").Value = lstSumm(i).payment_date
                            dr.Cells("cust_name").Value = lstSumm(i).cust_name
                            dr.Cells("order_num").Value = lstSumm(i).order_num
                            dr.Cells("order_num").Value = lstSumm(i).order_num
                            dr.Cells("ord_real_receiving").Value = lstSumm(i).ord_real_receiving
                            'dr.Cells("divided_count").Value = 1 'lstSumm(i).divided_count
                            Dim BTypeName As String = ""
                            Select Case strBType
                                Case "H"
                                    BTypeName = "療程(H)"
                                Case "P"
                                    BTypeName = "保耗(P)"
                            End Select

                            dr.Cells("BTypeName").Value = BTypeName

                            'Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
                            Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
                            'real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
                            'total_bonus = dtlList.Select(Function(p) p.bonus).ToList().Sum()
                            If lstSumm(i).real_receiving.HasValue Then
                                dr.Cells("real_receiving").Value = lstSumm(i).real_receiving
                            End If

                            Dim perc As Double = 0
                            If lstSumm(i).ord_real_receiving > 0 Then
                                perc = Math.Round(Convert.ToDouble(lstSumm(i).real_receiving / lstSumm(i).ord_real_receiving), 2)
                            End If
                            dr.Cells("perc").Value = perc ' lstSumm(i).order_perc  ' perc

                            'dr.Cells("total_bonus").Value = total_bonus
                            'perc = BeautyBase.CommFactory.GetSaleBonusPerc(intPosition_ID, strBType, total_bonus)

                            Dim bonus = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).Select(Function(p) p.calc_real_receiving).ToList.Sum()
                            dr.Cells("bonus").Value = bonus
                            Select Case lstSumm(i).btype
                                Case "H"
                                    dr.Cells("btype").Value = "療程"
                                Case "P"
                                    dr.Cells("btype").Value = "保養品"
                            End Select

                            dr.Update()

                            dsConsultant.Rows(dr.Index).GetChildRows("detail").SetCount(dtlList.Count)
                            For j As Integer = 0 To dtlList.Count - 1
                                Dim drr = dr.ChildBands("detail").Rows(j)
                                drr.Cells("prod_no").Value = dtlList(j).prod_no
                                drr.Cells("prod_name").Value = dtlList(j).prod_name
                                If Not dtlList(j).item_real_receiving.HasValue Then
                                    dtlList(j).item_real_receiving = 0
                                End If
                                drr.Cells("real_receiving").Value = dtlList(j).item_real_receiving
                                If Not dtlList(j).perc.HasValue Then
                                    dtlList(j).perc = 0
                                End If
                                drr.Cells("perc").Value = dtlList(j).perc
                                If Not dtlList(j).calc_real_receiving.HasValue Then
                                    dtlList(j).calc_real_receiving = 0
                                End If
                                drr.Cells("bonus").Value = dtlList(j).calc_real_receiving
                                drr.Update()
                            Next

                        Next
                        If grdConsultant.Rows.Count < 10 Then
                            grdConsultant.Height = 300
                        Else
                            grdConsultant.Height = 400
                        End If
                        grdConsultant.Dock = DockStyle.Top
                        grdConsultant.Visible = True

                        Exit For

                        'Temporarily Hide 經理Panel 1/5/2004
                        'ElseIf item.position.Contains("經理") Then
                        '    consultantBonus = 0
                        '    beautyBonus = 0

                        '    For Each item1 In saleList
                        '        If Not item1.ord_real_receiving.HasValue Then
                        '            item1.ord_real_receiving = 0
                        '        End If
                        '        If Not item1.real_receiving.HasValue Then
                        '            item1.real_receiving = 0
                        '        End If
                        '    Next
                        '    lst = saleList.ToList
                        '    Dim strBType As String = ""
                        '    Dim lstSumm = (From l In saleList Select l.position_id, l.position, l.emp_id, l.emp_name).Distinct.ToList
                        '    dsManager.Rows.Clear()
                        '    dsManager.Rows.SetCount(lstSumm.Count)
                        '    For i As Integer = 0 To lstSumm.Count - 1
                        '        Try


                        '            Dim position_id = lstSumm(i).position_id
                        '            Dim emp_id = lstSumm(i).emp_id
                        '            Dim ItemList = saleList.Where(Function(p) p.position_id = position_id AndAlso p.emp_id = emp_id).ToList
                        '            Dim item_amount = ItemList.Select(Function(p) p.item_real_receiving).ToList.Sum

                        '            Dim bonus_h As Integer = ItemList.Where(Function(p) p.btype = "H").Select(Function(p) p.calc_real_receiving).ToList.Sum()
                        '            Dim bonus_p As Integer = ItemList.Where(Function(p) p.btype = "P").Select(Function(p) p.calc_real_receiving).ToList.Sum()
                        '            Dim bonus As Integer = bonus_h + bonus_p

                        '            Dim gr = grdManager.Rows(i)
                        '            Dim dr As UltraDataRow = gr.ListObject
                        '            gr.Tag = lstSumm
                        '            dr.Tag = lstSumm
                        '            gr.Cells("position").Value = lstSumm(i).position
                        '            gr.Cells("emp_name").Value = lstSumm(i).emp_name

                        '            gr.Cells("total_bonus").Value = bonus

                        '            Dim amt_h = 計算分配實收後的獎金("H", lstSumm(i).position_id, bonus_h)
                        '            Dim amt_p = 計算分配實收後的獎金("P", lstSumm(i).position_id, bonus_p)
                        '            Dim amt = amt_h + amt_p
                        '            gr.Cells("bonus").Value = amt
                        '            Select Case lstSumm(i).position_id
                        '                Case 諮詢師ID
                        '                    consultantBonus += amt
                        '                Case 醫美師ID
                        '                    beautyBonus += amt
                        '            End Select


                        '            gr.Update()
                        '            Dim dtlList = saleList.Where(Function(l) l.position_id = lstSumm(i).position_id AndAlso l.position = lstSumm(i).position AndAlso l.emp_id = lstSumm(i).emp_id AndAlso l.emp_name = lstSumm(i).emp_name).ToList
                        '            dr.GetChildRows("detail").SetCount(dtlList.Count)

                        '            For j As Integer = 0 To dtlList.Count - 1

                        '                Dim grr = gr.ChildBands("detail").Rows(j)
                        '                Dim drr As UltraDataRow = grr.ListObject
                        '                grr.Tag = dtlList(j)
                        '                drr.Tag = dtlList(j)
                        '                grr.Cells("payment_date").Value = dtlList(j).payment_date
                        '                grr.Cells("order_num").Value = dtlList(j).order_num
                        '                grr.Cells("cust_name").Value = dtlList(j).cust_name
                        '                grr.Cells("sale_price").Value = dtlList(j).sale_price
                        '                If Not dtlList(j).ord_real_receiving.HasValue Then
                        '                    dtlList(j).ord_real_receiving = 0
                        '                End If
                        '                grr.Cells("ord_real_receiving").Value = dtlList(j).ord_real_receiving
                        '                'grr.Cells("real_receiving").Value = dtlList(j).real_receiving
                        '                If Not dtlList(j).item_real_receiving.HasValue Then
                        '                    dtlList(j).item_real_receiving = 0
                        '                End If
                        '                grr.Cells("item_real_receiving").Value = dtlList(j).item_real_receiving
                        '                If Not dtlList(j).calc_real_receiving.HasValue Then
                        '                    dtlList(j).calc_real_receiving = 0
                        '                End If
                        '                grr.Cells("calc_real_receiving").Value = dtlList(j).calc_real_receiving
                        '                If Not dtlList(j).perc.HasValue Then
                        '                    dtlList(j).perc = 0
                        '                End If
                        '                grr.Cells("perc").Value = dtlList(j).perc
                        '                grr.Update()
                        '            Next
                        '        Catch ex As Exception

                        '        End Try
                        '    Next
                        '    grdManager.DisplayLayout.Bands(0).SortedColumns.Add("position", False, True)
                        '    grdManager.Rows.ExpandAll(False)

                    End If
                End If

            Catch ex As Exception

            End Try
        Next

        'Hide經理 Panel on 1/5/2004
        pnlManager.Visible = False
        beautyBonus = grdBeauty.Rows.Select(Function(p) Convert.ToInt32(p.Cells("bonus").Value)).ToList().Sum()
        consultantBonus = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("bonus").Value)).ToList().Sum()
        Dim finalBonus As Integer = beautyBonus + consultantBonus
        RaiseEvent GetBonus_OnLoaded(finalBonus)

        'If poslst.Select(Function(p) p.position).ToList().Contains("經理") Then
        '    pnlManager.Visible = True
        '    pnlManager.Dock = DockStyle.Fill
        '    grdConsultant.Visible = False
        '    grdBeauty.Visible = False

        '    txtConsultantBonus.Text = consultantBonus
        '    txtBeautyBonus.Text = beautyBonus

        '    Dim hc_perc As Double = 0, hb_perc As Double = 0, pc_perc As Double = 0, pb_perc As Double = 0
        '    Dim lst = BeautyBase.CommFactory.GetCommConfigs()

        '    Dim qry = lst.Where(Function(p) p.comm_type = "SC").FirstOrDefault
        '    Dim intSC As Integer = 0, intSB As Integer = 0
        '    If qry IsNot Nothing Then
        '        hc_perc = qry.perc1 / 100
        '        txtSC_Perc.Text = hc_perc
        '        intSC = Math.Ceiling(consultantBonus * hc_perc)
        '        txtSC.Text = intSC
        '    End If
        '    qry = lst.Where(Function(p) p.comm_type = "SB").FirstOrDefault
        '    If qry IsNot Nothing Then
        '        hb_perc = qry.perc1 / 100
        '        txtSB_Perc.Text = hb_perc
        '        intSB = Math.Ceiling(beautyBonus * hb_perc)
        '        txtSB.Text = intSB
        '    End If

        '    Dim finalBonus As Integer = intSC + intSB

        '    txtManagerBonus.Text = finalBonus
        '    RaiseEvent GetBonus_OnLoaded(finalBonus)
        'Else
        '    pnlManager.Visible = False
        '    beautyBonus = grdBeauty.Rows.Select(Function(p) Convert.ToInt32(p.Cells("bonus").Value)).ToList().Sum()
        '    consultantBonus = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("bonus").Value)).ToList().Sum()
        '    Dim finalBonus As Integer = beautyBonus + consultantBonus
        '    RaiseEvent GetBonus_OnLoaded(finalBonus)
        'End If

    End Sub


    Function 計算分配實收後的獎金(btype As String, position_id As Integer, amt As Integer) As Integer
        Dim qry = SaleBonusConfigs.Where(Function(p) p.btype = btype AndAlso p.position_id = position_id).OrderBy(Function(p) p.floor_amount).ToList
        Dim total_bonus As Integer = 0
        For Each item In qry
            If amt > item.ceil_amount AndAlso item.ceil_amount <> 0 Then
                total_bonus += Math.Round(Convert.ToDouble((item.ceil_amount - item.floor_amount) * item.perc / 100), 0)
                Continue For
            ElseIf amt < item.floor_amount Then
                Exit For
            Else
                total_bonus += Math.Round(Convert.ToDouble((amt - item.floor_amount) * item.perc / 100), 0)
            End If
        Next

        Return total_bonus
    End Function

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'LoadData()
    End Sub

    Delegate Sub deleLoaded(ByVal bonus As Integer)
    Event GetBonus_OnLoaded As deleLoaded

    Private Sub UltraLabel4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraLabel4.Click

    End Sub

    Private Sub UltraTextEditor1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBeautyBonus.ValueChanged

    End Sub

    Private Sub grdManager_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)

    End Sub
End Class
