Public Class ucSale_v1
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private _SaleBonusConfigs As List(Of comm_sale_bonus_config)
    Public Property SaleBonusConfigs() As List(Of comm_sale_bonus_config)
        Get
            Return _SaleBonusConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_bonus_config))
            _SaleBonusConfigs = value
        End Set
    End Property

    Private _saleList As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result)
    Public Property saleList() As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result)
        Get
            Return _saleList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_SaleBonus_v1Result))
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
        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("payment_date", GetType(Date)))
        dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        dt.Columns.Add(New DataColumn("reviewed", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("booked", GetType(Boolean)))
        dt.Columns.Add(New DataColumn("ord_sale", GetType(Integer)))
        dt.Columns.Add(New DataColumn("payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("perc_ord", GetType(Double)))
        dt.Columns.Add(New DataColumn("shared_payment", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_ord", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_item", GetType(Integer)))
        dt.Columns.Add(New DataColumn("referral_name", GetType(String)))
        dt.Columns.Add(New DataColumn("amt_aft_tsf", GetType(Integer)))
        dt.Columns.Add(New DataColumn("amt_aft_adj", GetType(Integer)))
        dt.Columns.Add(New DataColumn("op_adj", GetType(Integer)))
        ReportFactory.業績獎金個表.dt績效 = dt

        Dim poslst = BeautyBase.Emp.GetPositionsByEmpID(emp_id)
        'Dim intPosition_ID As Integer
        Dim positions() As String = {"諮詢師", "醫美師"}
        grdConsultant.Visible = True

        pnlManager.Visible = False
        Dim strPosition As String = ""
        Dim PositionList As List(Of sec_Position) = Factory.GetPositions
        Dim 醫美師ID As Integer = PositionList.Where(Function(p) p.position = "醫美師").FirstOrDefault.position_id
        Dim 諮詢師ID As Integer = PositionList.Where(Function(p) p.position = "諮詢師").FirstOrDefault.position_id

        Dim consultantBonus As Integer = 0
        Dim beautyBonus As Integer = 0
        'Dim lst = saleList.ToList
        Dim intTotalCount As Integer = saleList.Count

        Dim strBType As String = ""
        Dim lstSumm = (From l In saleList Select l.payment_date, l.order_num, l.cust_name, l.ord_sale, l.payment, l.perc_ord, l.referral_name).ToList().Distinct()
        dsConsultant.Rows.Clear()
        dsConsultant.Rows.SetCount(lstSumm.Count)

        Dim idx As Integer
        For i As Integer = 0 To lstSumm.Count - 1
            idx = i
            Dim gr = grdConsultant.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lstSumm(i)
            dr.Tag = lstSumm(i)
            Dim dtr As DataRow = dt.Rows.Add

            With lstSumm(i)
                Dim referral_name As String = .referral_name & ""
                dr.SetCellValue("payment_date", .payment_date)
                dr.SetCellValue("cust_name", .cust_name)
                dr.SetCellValue("order_num", .order_num)
                'dr.SetCellValue("reviewed", .is_reviewed)

                dtr("payment_date") = .payment_date
                dtr("cust_name") = .cust_name
                dtr("order_num") = .order_num
                '審核
                If Not saleList.Where(Function(p) p.order_num = .order_num AndAlso Not (p.is_reviewed.HasValue AndAlso p.is_reviewed = True)).Any Then
                    gr.Cells("reviewed").Value = True
                    dtr("reviewed") = True
                    gr.Cells("reviewed").Appearance.BackColor = Color.Transparent
                Else
                    gr.Cells("reviewed").Value = False
                    dtr("reviewed") = False
                    gr.Cells("reviewed").Appearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                End If

                '入帳
                If Not saleList.Where(Function(p) p.order_num = .order_num AndAlso p.booked = False).Any Then
                    gr.Cells("booked").Value = True
                    dtr("booked") = True
                    gr.Cells("booked").Appearance.BackColor = Color.Transparent
                Else
                    gr.Cells("booked").Value = False
                    dtr("booked") = False
                    gr.Cells("booked").Appearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                End If
                dr.SetCellValue("ord_sale", .ord_sale)
                dr.SetCellValue("payment", .payment)
                dr.SetCellValue("perc_ord", .perc_ord)

                dtr("ord_sale") = .ord_sale
                dtr("payment") = .payment
                dtr("perc_ord") = .perc_ord

                Dim shared_payment = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.shared_payment.HasValue).Select(Function(p) p.shared_payment).ToList.Sum
                dr.SetCellValue("shared_payment", shared_payment)
                dtr("shared_payment") = shared_payment

                Dim amt_aft_ord = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_ord.HasValue).Select(Function(p) p.amt_aft_ord).ToList.Sum
                dr.SetCellValue("amt_aft_ord", amt_aft_ord)
                dtr("amt_aft_ord") = amt_aft_ord

                Dim amt_aft_item = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_item.HasValue).Select(Function(p) p.amt_aft_item).ToList.Sum
                dr.SetCellValue("amt_aft_item", amt_aft_item)
                dr.SetCellValue("referral_name", referral_name)
                dtr("amt_aft_item") = amt_aft_item
                dtr("referral_name") = referral_name


                Dim amt_aft_tsf = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_tsf.HasValue).Select(Function(p) p.amt_aft_tsf).ToList.Sum
                dr.SetCellValue("amt_aft_tsf", amt_aft_tsf)
                dtr("amt_aft_tsf") = amt_aft_tsf

                Dim amt_aft_adj = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.amt_aft_adj).ToList.Sum
                dr.SetCellValue("amt_aft_adj", amt_aft_adj)
                dtr("amt_aft_adj") = amt_aft_adj

                Dim op_adj = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_adj.HasValue).Select(Function(p) p.op_adj).ToList.Sum
                dr.SetCellValue("op_adj", op_adj)
                dtr("op_adj") = op_adj
                Dim op_adj_inst = saleList.Where(Function(p) p.order_num = .order_num AndAlso p.amt_aft_adj.HasValue).FirstOrDefault
                Dim is_op_adj_a = op_adj_inst.op_adj_a
                Dim perc_op_adj = op_adj_inst.perc_op_adj
                If is_op_adj_a.HasValue AndAlso is_op_adj_a.Value Then
                    If perc_op_adj.HasValue Then
                        gr.Cells("op_adj").ToolTipText = String.Format("手術調整 A: {0}%", (perc_op_adj.Value * 100))
                    Else
                        gr.Cells("op_adj").ToolTipText = "手術調整 A"
                    End If
                Else
                    If perc_op_adj.HasValue Then
                        gr.Cells("op_adj").ToolTipText = String.Format("手術調整 B: {0}%", (perc_op_adj.Value * 100))
                    Else
                        gr.Cells("op_adj").ToolTipText = "手術調整 B"
                    End If
                End If

                Dim itemList = saleList.Where(Function(p) p.order_num = .order_num).ToList
                dr.GetChildRows("detail").SetCount(itemList.Count)
                For j As Integer = 0 To itemList.Count - 1
                    Dim grr = gr.ChildBands("detail").Rows(j)
                    Dim drr As UltraDataRow = grr.ListObject
                    grr.Tag = itemList(j)
                    drr.Tag = itemList(j)
                    drr.SetCellValue("prod_no", itemList(j).heal_detail_no)
                    drr.SetCellValue("prod_name", itemList(j).full_name)
                    drr.SetCellValue("shared_payment", itemList(j).shared_payment)
                    drr.SetCellValue("perc_ord", itemList(j).perc_ord)
                    drr.SetCellValue("amt_aft_ord", itemList(j).amt_aft_ord)
                    drr.SetCellValue("perc_item", itemList(j).perc_item)
                    drr.SetCellValue("amt_aft_item", itemList(j).amt_aft_item)

                    If Not itemList(j).has_tsf.HasValue Then
                        itemList(j).has_tsf = False
                    End If
                    drr.SetCellValue("has_tsf", itemList(j).has_tsf)
                    If Not itemList(j).perc_tsf.HasValue Then
                        itemList(j).perc_tsf = 0
                    End If
                    drr.SetCellValue("perc_tsf", itemList(j).perc_tsf)
                    If Not itemList(j).amt_aft_tsf.HasValue Then

                        itemList(j).amt_aft_tsf = 0
                    End If
                    drr.SetCellValue("amt_aft_tsf", itemList(j).amt_aft_tsf)

                    If Not itemList(j).perc_adj.HasValue Then
                        itemList(j).perc_adj = 0
                    End If
                    drr.SetCellValue("perc_adj", itemList(j).perc_adj)
                    If Not itemList(j).amt_aft_adj.HasValue Then
                        itemList(j).amt_aft_adj = 0
                    End If
                    drr.SetCellValue("amt_aft_adj", itemList(j).amt_aft_adj)

                    If Not itemList(j).perc_op_adj.HasValue Then
                        itemList(j).perc_op_adj = 0
                    End If
                    If Not itemList(j).op_adj.HasValue Then
                        itemList(j).op_adj = 0
                    End If
                    drr.SetCellValue("perc_op_adj", itemList(j).perc_op_adj)
                    drr.SetCellValue("op_adj", itemList(j).op_adj)

                    If itemList(j).op_adj_a.HasValue AndAlso itemList(j).op_adj_a.Value Then
                        If itemList(j).perc_op_adj.HasValue Then
                            grr.Cells("op_adj").ToolTipText = String.Format("手術調整 A: {0} x {1}", itemList(j).amt_aft_item, itemList(j).perc_op_adj.Value)
                        Else
                            grr.Cells("op_adj").ToolTipText = "手術調整 A"
                        End If
                    Else
                        If itemList(j).perc_op_adj.HasValue Then
                            grr.Cells("op_adj").ToolTipText = String.Format("手術調整 B: {0} x {1}", itemList(j).amt_aft_item, itemList(j).perc_op_adj.Value)
                        Else
                            grr.Cells("op_adj").ToolTipText = "手術調整 B"
                        End If
                    End If

                    grr.Update()
                Next

            End With
            gr.Update()

            ''Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
            'Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
            ''real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
            ''total_bonus = dtlList.Select(Function(p) p.bonus).ToList().Sum()
            'If lstSumm(i).real_receiving.HasValue Then
            '    gr.Cells("real_receiving").Value = lstSumm(i).real_receiving
            'End If
            'Dim perc As Double = 0
            ''If lstSumm(i).ord_real_receiving > 0 Then
            ''    perc = Math.Round(Convert.ToDouble(lstSumm(i).real_receiving / lstSumm(i).ord_real_receiving), 2)
            ''End If

            'If lstSumm(i).order_perc.HasValue Then
            '    gr.Cells("perc").Value = lstSumm(i).order_perc
            'Else
            '    gr.Cells("perc").Value = 0
            'End If

            'If lstSumm(i).is_audit.HasValue Then
            '    gr.Cells("is_audit").Value = lstSumm(i).is_audit
            'Else
            '    gr.Cells("is_audit").Value = False
            'End If

            'Dim qryOrd = lst.Where(Function(p) p.payment_date = lstSumm(i).payment_date _
            '                           AndAlso p.order_num = lstSumm(i).order_num _
            '                           AndAlso p.cust_name = lstSumm(i).cust_name _
            '                           AndAlso p.ord_real_receiving = lstSumm(i).ord_real_receiving _
            '                           AndAlso p.real_receiving = lstSumm(i).real_receiving _
            '                           AndAlso p.btype = lstSumm(i).btype _
            '                           AndAlso p.order_perc = lstSumm(i).order_perc _
            '                           AndAlso p.is_audit = lstSumm(i).is_audit).ToList

            'Dim shared_payment = qryOrd.Select(Function(p) p.shared_payment).ToList.Sum()
            'gr.Cells("shared_payment").Value = shared_payment

            'Dim bonus = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).Select(Function(p) p.calc_real_receiving).ToList.Sum()
            'gr.Cells("bonus").Value = bonus
            'Select Case lstSumm(i).btype
            '    Case "H"
            '        gr.Cells("btype").Value = "療程"
            '    Case "P"
            '        gr.Cells("btype").Value = "保養品"
            'End Select
            'gr.Update()

            ''Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
            ''Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
            ''real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
            ' ''total_bonus = dtlList.Select(Function(p) p..bonus).ToList().Sum()

            ''dr.Cells("real_receiving").Value = 0 'real_receivin
            ''dr.Cells("total_bonus").Value = total_bonus
            ''perc = BeautyBase.CommFactory.GetSaleBonusPerc(intPosition_ID, strBType, total_bonus)
            ''dr.Cells("perc").Value = perc
            ''bonus = Math.Round(total_bonus * perc, 0)
            ''dr.Cells("bonus").Value = bonus

            ''dr.Update()

            'dsConsultant.Rows(dr.Index).GetChildRows("detail").SetCount(dtlList.Count)
            'For j As Integer = 0 To dtlList.Count - 1
            '    Try
            '        Dim drr = gr.ChildBands("detail").Rows(j)
            '        drr.Cells("prod_no").Value = dtlList(j).prod_no
            '        drr.Cells("prod_name").Value = dtlList(j).prod_name
            '        If dtlList(j).item_real_receiving.HasValue Then
            '            drr.Cells("real_receiving").Value = dtlList(j).item_real_receiving
            '        End If
            '        If dtlList(j).perc.HasValue Then
            '            drr.Cells("perc").Value = dtlList(j).perc
            '        End If
            '        If dtlList(j).calc_real_receiving.HasValue Then
            '            drr.Cells("bonus").Value = dtlList(j).calc_real_receiving
            '        End If

            '        drr.Update()
            '    Catch ex As Exception
            '        Dim msg As String = ex.Message
            '    End Try
            'Next

        Next
        grdConsultant.DisplayLayout.SortedBands(0).Columns(0).SortIndicator = SortIndicator.Ascending
        grdConsultant.Visible = True
        'ReportFactory.業績獎金個表.dt績效.AsDataView.Sort = "payment_date"

        'For Each item In poslst
        '    Try
        '        strPosition = item.position
        '        intPosition_ID = item.position_id
        '        If positions.Contains(strPosition) Then


        '            If item.position = "諮詢師" Then
        '                grdConsultant.Rows.Band.Header.Caption = item.position
        '                grdConsultant.Text = item.position
        '                Dim strBType As String = ""
        '                Dim lstSumm = (From l In lst Select l.payment_date, l.order_num, l.cust_name, l.ord_real_receiving, l.real_receiving, l.btype, l.order_perc, l.is_audit).ToList().Distinct()
        '                dsConsultant.Rows.Clear()
        '                dsConsultant.Rows.SetCount(lstSumm.Count)

        '                If dsConsultant.Rows.Count = 0 Then
        '                    grdConsultant.Height = 50
        '                ElseIf dsConsultant.Rows.Count < 10 Then
        '                    grdConsultant.Height = 300
        '                Else
        '                    grdConsultant.Height = 400
        '                End If
        '                Dim idx As Integer
        '                For i As Integer = 0 To lstSumm.Count - 1
        '                    idx = i
        '                    strBType = lstSumm(i).btype
        '                    Dim dr = grdConsultant.Rows(i)
        '                    dr.Tag = lstSumm(i)
        '                    dr.Cells("payment_date").Value = lstSumm(i).payment_date
        '                    dr.Cells("cust_name").Value = lstSumm(i).cust_name
        '                    dr.Cells("order_num").Value = lstSumm(i).order_num
        '                    dr.Cells("ord_real_receiving").Value = lstSumm(i).ord_real_receiving
        '                    'dr.Cells("divided_count").Value = 1 'lstSumm(i).divided_count
        '                    'Dim BTypeName As String = ""
        '                    'Select Case strBType
        '                    '    Case "H"
        '                    '        BTypeName = "療程(H)"
        '                    '    Case "P"
        '                    '        BTypeName = "保耗(P)"
        '                    'End Select
        '                    'dr.Cells("BTypeName").Value = BTypeName

        '                    'Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
        '                    Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
        '                    'real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
        '                    'total_bonus = dtlList.Select(Function(p) p.bonus).ToList().Sum()
        '                    If lstSumm(i).real_receiving.HasValue Then
        '                        dr.Cells("real_receiving").Value = lstSumm(i).real_receiving
        '                    End If
        '                    Dim perc As Double = 0
        '                    'If lstSumm(i).ord_real_receiving > 0 Then
        '                    '    perc = Math.Round(Convert.ToDouble(lstSumm(i).real_receiving / lstSumm(i).ord_real_receiving), 2)
        '                    'End If

        '                    If lstSumm(i).order_perc.HasValue Then
        '                        dr.Cells("perc").Value = lstSumm(i).order_perc
        '                    Else
        '                        dr.Cells("perc").Value = 0
        '                    End If

        '                    If lstSumm(i).is_audit.HasValue Then
        '                        dr.Cells("is_audit").Value = lstSumm(i).is_audit
        '                    Else
        '                        dr.Cells("is_audit").Value = False
        '                    End If

        '                    Dim qryOrd = lst.Where(Function(p) p.payment_date = lstSumm(i).payment_date _
        '                                               AndAlso p.order_num = lstSumm(i).order_num _
        '                                               AndAlso p.cust_name = lstSumm(i).cust_name _
        '                                               AndAlso p.ord_real_receiving = lstSumm(i).ord_real_receiving _
        '                                               AndAlso p.real_receiving = lstSumm(i).real_receiving _
        '                                               AndAlso p.btype = lstSumm(i).btype _
        '                                               AndAlso p.order_perc = lstSumm(i).order_perc _
        '                                               AndAlso p.is_audit = lstSumm(i).is_audit).ToList

        '                    Dim shared_payment = qryOrd.Select(Function(p) p.shared_payment).ToList.Sum()
        '                    dr.Cells("shared_payment").Value = shared_payment

        '                    Dim bonus = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).Select(Function(p) p.calc_real_receiving).ToList.Sum()
        '                    dr.Cells("bonus").Value = bonus
        '                    Select Case lstSumm(i).btype
        '                        Case "H"
        '                            dr.Cells("btype").Value = "療程"
        '                        Case "P"
        '                            dr.Cells("btype").Value = "保養品"
        '                    End Select
        '                    dr.Update()

        '                    'Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
        '                    'Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
        '                    'real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
        '                    ''total_bonus = dtlList.Select(Function(p) p..bonus).ToList().Sum()

        '                    'dr.Cells("real_receiving").Value = 0 'real_receivin
        '                    'dr.Cells("total_bonus").Value = total_bonus
        '                    'perc = BeautyBase.CommFactory.GetSaleBonusPerc(intPosition_ID, strBType, total_bonus)
        '                    'dr.Cells("perc").Value = perc
        '                    'bonus = Math.Round(total_bonus * perc, 0)
        '                    'dr.Cells("bonus").Value = bonus

        '                    'dr.Update()

        '                    dsConsultant.Rows(dr.Index).GetChildRows("detail").SetCount(dtlList.Count)
        '                    For j As Integer = 0 To dtlList.Count - 1
        '                        Try
        '                            Dim drr = dr.ChildBands("detail").Rows(j)
        '                            drr.Cells("prod_no").Value = dtlList(j).prod_no
        '                            drr.Cells("prod_name").Value = dtlList(j).prod_name
        '                            If dtlList(j).item_real_receiving.HasValue Then
        '                                drr.Cells("real_receiving").Value = dtlList(j).item_real_receiving
        '                            End If
        '                            If dtlList(j).perc.HasValue Then
        '                                drr.Cells("perc").Value = dtlList(j).perc
        '                            End If
        '                            If dtlList(j).calc_real_receiving.HasValue Then
        '                                drr.Cells("bonus").Value = dtlList(j).calc_real_receiving
        '                            End If

        '                            drr.Update()
        '                        Catch ex As Exception
        '                            Dim msg As String = ex.Message
        '                        End Try
        '                    Next

        '                Next
        '                grdConsultant.Dock = DockStyle.Top
        '                grdConsultant.Visible = True

        '                Exit For
        '            ElseIf item.position = "醫美師" Then
        '                grdConsultant.Rows.Band.Header.Caption = item.position
        '                grdConsultant.Text = item.position
        '                Dim strBType As String = ""
        '                Dim lstSumm = (From l In lst Select l.payment_date, l.order_num, l.cust_name, l.ord_real_receiving, l.real_receiving, l.btype).ToList().Distinct()
        '                dsConsultant.Rows.Clear()
        '                dsConsultant.Rows.SetCount(lstSumm.Count)

        '                If dsConsultant.Rows.Count = 0 Then
        '                    grdConsultant.Height = 50
        '                ElseIf dsConsultant.Rows.Count < 10 Then
        '                    grdConsultant.Height = 300
        '                Else
        '                    grdConsultant.Height = 400
        '                End If
        '                Dim idx As Integer
        '                For i As Integer = 0 To lstSumm.Count - 1
        '                    idx = i
        '                    strBType = lstSumm(i).btype
        '                    Dim dr = grdConsultant.Rows(i)
        '                    dr.Tag = lstSumm(i)
        '                    dr.Cells("payment_date").Value = lstSumm(i).payment_date
        '                    dr.Cells("cust_name").Value = lstSumm(i).cust_name
        '                    dr.Cells("order_num").Value = lstSumm(i).order_num
        '                    dr.Cells("order_num").Value = lstSumm(i).order_num
        '                    dr.Cells("ord_real_receiving").Value = lstSumm(i).ord_real_receiving
        '                    'dr.Cells("divided_count").Value = 1 'lstSumm(i).divided_count
        '                    Dim BTypeName As String = ""
        '                    Select Case strBType
        '                        Case "H"
        '                            BTypeName = "療程(H)"
        '                        Case "P"
        '                            BTypeName = "保耗(P)"
        '                    End Select

        '                    dr.Cells("BTypeName").Value = BTypeName

        '                    'Dim real_receiving As Integer, perc As Double, bonus As Integer, total_bonus As Integer
        '                    Dim dtlList = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).ToList()
        '                    'real_receiving = dtlList.Select(Function(p) p.real_receiving).ToList().Sum()
        '                    'total_bonus = dtlList.Select(Function(p) p.bonus).ToList().Sum()
        '                    If lstSumm(i).real_receiving.HasValue Then
        '                        dr.Cells("real_receiving").Value = lstSumm(i).real_receiving
        '                    End If

        '                    Dim perc As Double = 0
        '                    If lstSumm(i).ord_real_receiving > 0 Then
        '                        perc = Math.Round(Convert.ToDouble(lstSumm(i).real_receiving / lstSumm(i).ord_real_receiving), 2)
        '                    End If
        '                    dr.Cells("perc").Value = perc ' lstSumm(i).order_perc  ' perc

        '                    'dr.Cells("total_bonus").Value = total_bonus
        '                    'perc = BeautyBase.CommFactory.GetSaleBonusPerc(intPosition_ID, strBType, total_bonus)

        '                    Dim bonus = lst.Where(Function(p) p.payment_date = lstSumm(idx).payment_date AndAlso p.order_num = lstSumm(idx).order_num AndAlso p.btype = lstSumm(idx).btype).Select(Function(p) p.calc_real_receiving).ToList.Sum()
        '                    dr.Cells("bonus").Value = bonus
        '                    Select Case lstSumm(i).btype
        '                        Case "H"
        '                            dr.Cells("btype").Value = "療程"
        '                        Case "P"
        '                            dr.Cells("btype").Value = "保養品"
        '                    End Select

        '                    dr.Update()

        '                    dsConsultant.Rows(dr.Index).GetChildRows("detail").SetCount(dtlList.Count)
        '                    For j As Integer = 0 To dtlList.Count - 1
        '                        Dim drr = dr.ChildBands("detail").Rows(j)
        '                        drr.Cells("prod_no").Value = dtlList(j).prod_no
        '                        drr.Cells("prod_name").Value = dtlList(j).prod_name
        '                        If Not dtlList(j).item_real_receiving.HasValue Then
        '                            dtlList(j).item_real_receiving = 0
        '                        End If
        '                        drr.Cells("real_receiving").Value = dtlList(j).item_real_receiving
        '                        If Not dtlList(j).perc.HasValue Then
        '                            dtlList(j).perc = 0
        '                        End If
        '                        drr.Cells("perc").Value = dtlList(j).perc
        '                        If Not dtlList(j).calc_real_receiving.HasValue Then
        '                            dtlList(j).calc_real_receiving = 0
        '                        End If
        '                        drr.Cells("bonus").Value = dtlList(j).calc_real_receiving
        '                        drr.Update()
        '                    Next

        '                Next
        '                If grdConsultant.Rows.Count < 10 Then
        '                    grdConsultant.Height = 300
        '                Else
        '                    grdConsultant.Height = 400
        '                End If
        '                grdConsultant.Dock = DockStyle.Top
        '                grdConsultant.Visible = True

        '                Exit For

        '            End If
        '        End If

        '    Catch ex As Exception

        '    End Try
        'Next

        'Hide經理 Panel on 1/5/2004
        pnlManager.Visible = False
        'beautyBonus = grdBeauty.Rows.Select(Function(p) Convert.ToInt32(p.Cells("bonus").Value)).ToList().Sum()
        consultantBonus = grdConsultant.Rows.Select(Function(p) Convert.ToInt32(p.Cells("amt_aft_item").Value)).ToList().Sum()
        Dim finalBonus As Integer = consultantBonus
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

    Private Sub grdConsultant_AfterSortChange(sender As Object, e As BandEventArgs) Handles grdConsultant.AfterSortChange
        For Each col In e.Band.SortedColumns
            Dim dv = ReportFactory.業績獎金個表.dt績效.AsDataView
            Select Case e.Band.SortedColumns(0).SortIndicator
                Case SortIndicator.Descending
                    dv.Sort = col.ToString() & " DESC"
                Case Else
                    dv.Sort = col.ToString()
            End Select
            ReportFactory.業績獎金個表.dt績效 = DV.ToTable()
        Next
    End Sub

    Private Sub grdConsultant_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdConsultant.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "transferList"
                Dim order_num As String = e.Row.Cells("order_num").Value
                Dim payment_date As Date = e.Row.Cells("payment_date").Value
                Dim yr = payment_date.Year
                Dim mon = payment_date.Month
                If Not bwLoadItem.IsBusy Then
                    pb.ShowLoadingBar()
                    bwLoadItem.RunWorkerAsync(New Object() {order_num, yr, mon, e.Row})
                End If
        End Select
        


    End Sub

    Private Sub bwLoadItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItem.DoWork
        Dim arr() As Object = e.Argument
        Dim order_num = arr(0)
        Dim yr As Integer = arr(1)
        Dim mon As Integer = arr(2)
        Dim gr As UltraGridRow = arr(3)
        Dim lst = OrderFactory.GetPaymentByMonth(order_num, yr, mon)
        e.Result = New Object() {lst, gr}
    End Sub

    Private Sub bwLoadItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItem.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadItemBackToMain(e.Result(0), e.Result(1))
                        End Sub)
        Else
            LoadItemBackToMain(e.Result(0), e.Result(1))
        End If
    End Sub

    Sub LoadItemBackToMain(lst As List(Of ord010_payment), gr As UltraGridRow)
        pb.Hide()
        Dim dr As UltraDataRow = gr.ListObject
        dr.GetChildRows("payments").Clear()
        dr.GetChildRows("payments").SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim grr = gr.ChildBands("payments").Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            grr.Tag = lst(i)
            drr.Tag = lst(i)
            With lst(i)
                drr.SetCellValue("payment_type", .payment_descr)
                drr.SetCellValue("create_date", .create_date.Value.ToString("yyyy年MM月dd日"))
                drr.SetCellValue("payment", .amount)
                drr.SetCellValue("create_name", .create_name)
                If .accounting_date.HasValue Then
                    drr.SetCellValue("booked_date", .accounting_date.Value.ToString("yyyy年MM月dd日"))
                End If
                drr.SetCellValue("is_shared_payment", .pkey_SharedPayment.HasValue)
                drr.SetCellValue("is_reviewed", .is_reviewed)
            End With
            grr.Update()
        Next
    End Sub

    Private Sub grdConsultant_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdConsultant.DoubleClickRow
        Select Case e.Row.Band.Key
            Case "transferList"
                e.Row.Expanded = Not e.Row.Expanded
        End Select

    End Sub
End Class
