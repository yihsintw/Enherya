Imports BeautyDAL

Public Class ucOperate

    Private _PositionList As List(Of sec_Position)
    Public Property PositionList() As List(Of sec_Position)
        Get
            Return _PositionList
        End Get
        Set(ByVal value As List(Of sec_Position))
            _PositionList = value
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

    Private _operateFactory As OperateBonusFactory
    Public Property operateFactory() As OperateBonusFactory
        Get
            Return _operateFactory
        End Get
        Set(ByVal value As OperateBonusFactory)
            _operateFactory = value
        End Set
    End Property

    Private Sub ucOperate_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Dim drList = operateList.Where(Function(p) p.position = "醫生").ToList()
        'dsDoctor.Rows.SetCount(drList.Count)
        'For i As Integer = 0 To drList.Count - 1
        '    Dim dr = grdDoctor.Rows(i)
        '    dr.Tag = drList(i)
        '    dr.Cells("order_num").Value = drList(i).order_num
        '    dr.Cells("cust_name").Value = drList(i).cust_name
        '    dr.Cells("operate_content").Value = drList(i).operate_content
        '    dr.Cells("operate_date").Value = drList(i).operate_date
        '    dr.Cells("total_receiving").Value = drList(i).total_receiving
        '    dr.Cells("comm_cost").Value = drList(i).comm_cost
        '    dr.Cells("sharedRec").Value = drList(i).sharedRec
        '    dr.Cells("perc").Value = drList(i).perc
        '    dr.Cells("bonus").Value = drList(i).bonus
        '    dr.Cells("position").Value = drList(i).position
        '    dr.Cells("heal_detail_no").Value = drList(i).heal_detail_no
        '    dr.Update()
        'Next

        'If drList.Count = 0 Then
        '    grdDoctor.Visible = False
        'End If

        'Dim assistList = operateList.Where(Function(p) p.position = "醫美師").ToList()
        'dsAssistant.Rows.SetCount(assistList.Count)
        'For i As Integer = 0 To assistList.Count - 1
        '    Dim dr = grdAssistant.Rows(i)
        '    dr.Tag = assistList(i)
        '    dr.Cells("position").Value = assistList(i).position
        '    dr.Cells("operate_date").Value = assistList(i).operate_date
        '    dr.Cells("order_num").Value = assistList(i).order_num
        '    dr.Cells("cust_name").Value = assistList(i).cust_name
        '    dr.Cells("heal_detail_no").Value = assistList(i).heal_detail_no
        '    dr.Cells("operate_content").Value = assistList(i).operate_content
        '    dr.Cells("bonus").Value = assistList(i).bonus
        '    dr.Update()
        'Next

        'If assistList.Count = 0 Then
        '    grdAssistant.Visible = False
        'End If

        'Dim nursingList = operateList.Where(Function(p) p.position = "護士").ToList()
        'dsNursing.Rows.SetCount(nursingList.Count)
        'For i As Integer = 0 To nursingList.Count - 1
        '    Dim dr = grdNursing.Rows(i)
        '    dr.Tag = nursingList(i)
        '    dr.Cells("position").Value = nursingList(i).position
        '    dr.Cells("operate_date").Value = nursingList(i).operate_date
        '    dr.Cells("order_num").Value = nursingList(i).order_num
        '    dr.Cells("cust_name").Value = nursingList(i).cust_name
        '    dr.Cells("heal_detail_no").Value = nursingList(i).heal_detail_no
        '    dr.Cells("operate_hours").Value = nursingList(i).perc
        '    dr.Cells("bonus").Value = nursingList(i).bonus
        '    dr.Update()
        'Next

        'If nursingList.Count = 0 Then
        '    grdNursing.Visible = False
        'End If

    End Sub

    Public Sub LoadData()
        grdDoctor.Visible = False
        grdAssistant.Visible = False
        grdNursing.Visible = False

        If PositionList.Where(Function(p) p.position = "醫生").Any Then
            grdDoctor.Dock = DockStyle.Fill
            grdDoctor.Visible = True
        End If
        If PositionList.Where(Function(p) p.position = "醫美師").Any Then
            grdAssistant.Dock = DockStyle.Fill
            grdAssistant.Visible = True
        End If
        If PositionList.Where(Function(p) p.position = "護士").Any Then
            grdNursing.Dock = DockStyle.Fill
            grdNursing.Visible = True
        End If

        dsDoctor.Rows.Clear()
        dsDoctor.Rows.SetCount(operateFactory.doctorBonusList.Count)


        dsNursing.Rows.Clear()
        dsNursing.Rows.SetCount(operateFactory.nurseBonusList.Count)
        For i As Integer = 0 To operateFactory.nurseBonusList.Count - 1
            Try

                Dim dr = grdNursing.Rows(i)
                dr.Tag = operateFactory.nurseBonusList(i)
                With operateFactory.nurseBonusList(i)
                    dr.Cells("operate_date").Value = .operate_date.Value.ToString("yyyy/MM/dd")
                    dr.Cells("order_num").Value = .order_num
                    dr.Cells("cust_name").Value = .cust_name
                    dr.Cells("item_name").Value = .item_name
                    dr.Cells("operate_hours").Value = .operate_hours
                    dr.Cells("hour_bonus").Value = .hour_bonus
                    dr.Cells("heal_detail_no").Value = .heal_detail_no
                    dr.Cells("bonus").Value = .bonus
                    dr.Cells("otype").Value = .otype
                    dr.Update()
                End With
            Catch ex As Exception

            End Try
        Next

        Dim DrBonusList = operateFactory.doctorBonusList
        dsDoctor.Rows.Clear()
        dsDoctor.Rows.SetCount(DrBonusList.Count)
        For i As Integer = 0 To DrBonusList.Count - 1
            Try
                Dim gr = grdDoctor.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = DrBonusList(i)
            dr.Tag = DrBonusList(i)

            With DrBonusList(i)
                gr.Cells("order_num").Value = .order_num
                gr.Cells("heal_detail_no").Value = .heal_detail_no
                gr.Cells("operate_content").Value = .item_name
                gr.Cells("item_price").Value = .item_amount
                gr.Cells("total_receiving").Value = .calc_amount
                Dim 操作成本 As Integer = .cost_credit + .cost_transfer + .cost_consume + .cost_anaesth + .cost_standard
                gr.Cells("operate_cost").Value = 操作成本
                Dim 可分配金額 As Integer = .calc_amount - 操作成本
                gr.Cells("SharedRec").Value = 可分配金額
                If .perc.HasValue Then
                    gr.Cells("perc").Value = .perc
                End If
                If .unit_bonus.HasValue Then
                    gr.Cells("unit_bonus").Value = .unit_bonus
                End If
                If .parts_bonus.HasValue Then
                    gr.Cells("parts_bonus").Value = .parts_bonus
                End If
                If .single_bonus.HasValue Then
                    gr.Cells("single_bonus").Value = .single_bonus
                End If
                gr.Cells("calc_type").Value = .bonus_type
                If .bonus.HasValue Then
                    gr.Cells("bonus").Value = .bonus
                End If
                Dim sale_type As String = ""
                sale_type = LookupFactory.GetSaleType(sale_type)
                gr.Cells("sale_type").Value = sale_type

                dr.GetChildRows("detail").SetCount(1)
                Dim grr = gr.ChildBands("detail").Rows(0)
                Dim drr As UltraDataRow = grr.ListObject
                grr.Tag = DrBonusList(i)
                drr.Tag = DrBonusList(i)
                grr.Cells("sale_amount").Value = .sale_amount
                grr.Cells("item_amount").Value = .item_amount
                grr.Cells("sale_count").Value = .sale_count
                grr.Cells("used_count").Value = .used_count
                grr.Cells("calc_amount").Value = 可分配金額
                grr.Update()

                dr.GetChildRows("cost").SetCount(1)
                grr = gr.ChildBands("cost").Rows(0)
                drr = grr.ListObject
                grr.Tag = DrBonusList(i)
                drr.Tag = DrBonusList(i)
                grr.Cells("cost_credit").Value = .cost_credit
                grr.Cells("cost_transfer").Value = .cost_transfer
                grr.Cells("cost_consume").Value = .cost_consume
                grr.Cells("cost_anaesth").Value = .cost_anaesth
                grr.Cells("cost_standard").Value = .cost_standard
                grr.Update()


                gr.Update()
                End With
            Catch ex As Exception

            End Try
        Next


        Dim BeautyBonusList = operateFactory.beautyBonusList
        dsAssistant.Rows.Clear()
        dsAssistant.Rows.SetCount(BeautyBonusList.Count)
        For i As Integer = 0 To BeautyBonusList.Count - 1
            Try

            
            Dim gr = grdAssistant.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = BeautyBonusList(i)
            dr.Tag = BeautyBonusList(i)

            With BeautyBonusList(i)
                gr.Cells("operate_date").Value = .operate_date.Value.ToString("yyyy/MM/dd")
                gr.Cells("order_num").Value = .order_num
                gr.Cells("heal_detail_no").Value = .heal_detail_no
                gr.Cells("prod_name").Value = .prod_name

                gr.Cells("bs_count").Value = .bs_count
                gr.Cells("n_count").Value = .n_count
                gr.Cells("l_count").Value = .l_count
                gr.Cells("i_count").Value = .i_count
                gr.Cells("hr_count").Value = .hr_count

                gr.Cells("bs_bonus").Value = .bs_bonus
                gr.Cells("n_bonus").Value = .n_bonus
                gr.Cells("l_bonus").Value = .l_bonus
                gr.Cells("i_bonus").Value = .i_bonus
                gr.Cells("hr_bonus").Value = .hr_bonus

                gr.Cells("ttype").Value = .ttype

                gr.Cells("cust_name").Value = .cust_name
                gr.Cells("bonus").Value = .bonus
                gr.Update()

                End With
            Catch ex As Exception

            End Try
        Next


        Dim intNurseBonus As Integer = operateFactory.nurseBonusList.Select(Function(p) p.bonus).ToList().Sum()
        Dim intBeautyBonus As Integer = operateFactory.beautyBonusList.Select(Function(p) p.bonus).ToList().Sum()
        Dim intDoctorBonus As Integer = operateFactory.doctorBonusList.Select(Function(p) p.bonus).ToList().Sum()
        Dim intTotalBonus As Integer = intNurseBonus + intBeautyBonus + intDoctorBonus

        RaiseEvent OperateBonus_OnLoaded(intTotalBonus)
    End Sub

    Delegate Sub deleOperateBonus(ByVal bonus As Integer)
    Event OperateBonus_OnLoaded As deleOperateBonus
End Class
