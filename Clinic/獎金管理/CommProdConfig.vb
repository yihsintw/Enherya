Imports BeautyDAL

Partial Public Class frmCommConfig
    Inherits Form
#Region "Properties"
    Private _salePercFromConsultant_p As comm_config
    Public Property salePercFromConsultant_P() As comm_config
        Get
            Return _salePercFromConsultant_p
        End Get
        Set(ByVal value As comm_config)
            _salePercFromConsultant_p = value
        End Set
    End Property

    Private _salePercFromBeauty_p As comm_config
    Public Property salePercFromBeauty_P() As comm_config
        Get
            Return _salePercFromBeauty_p
        End Get
        Set(ByVal value As comm_config)
            _salePercFromBeauty_p = value
        End Set
    End Property

    Private _saleProdConfigs As List(Of comm_sale_config)
    Public Property saleProdConfigs() As List(Of comm_sale_config)
        Get
            Return _saleProdConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_config))
            _saleProdConfigs = value
        End Set
    End Property

    Private _saleProdBonusConfigs As List(Of comm_sale_bonus_config)
    Public Property saleProdBonusConfigs() As List(Of comm_sale_bonus_config)
        Get
            Return _saleProdBonusConfigs
        End Get
        Set(ByVal value As List(Of comm_sale_bonus_config))
            _saleProdBonusConfigs = value
        End Set
    End Property

    Private _cashProdConfig As comm_config
    Public Property cashProdConfig() As comm_config
        Get
            Return _cashProdConfig
        End Get
        Set(ByVal value As comm_config)
            _cashProdConfig = value
        End Set
    End Property

    Private _prodCreditCostConfig As comm_config
    Public Property prodCreditCostConfig() As comm_config
        Get
            Return _prodCreditCostConfig
        End Get
        Set(ByVal value As comm_config)
            _prodCreditCostConfig = value
        End Set
    End Property

    Private _saleProdPercFromConsultant As comm_config
    Public Property saleProdPercFromConsultant() As comm_config
        Get
            Return _saleProdPercFromConsultant
        End Get
        Set(ByVal value As comm_config)
            _saleProdPercFromConsultant = value
        End Set
    End Property

    Private _saleProdPercFromBeauty As comm_config
    Public Property saleProdPercFromBeauty() As comm_config
        Get
            Return _saleProdPercFromBeauty
        End Get
        Set(ByVal value As comm_config)
            _saleProdPercFromBeauty = value
        End Set
    End Property

    Private _operateProdConfigs As List(Of comm_operate_config)
    Public Property operateProdConfigs() As List(Of comm_operate_config)
        Get
            Return _operateProdConfigs
        End Get
        Set(ByVal value As List(Of comm_operate_config))
            _operateProdConfigs = value
        End Set
    End Property

    Private _transferProdConfig As comm_config
    Public Property transferProdConfig() As comm_config
        Get
            Return _transferProdConfig
        End Get
        Set(ByVal value As comm_config)
            _transferProdConfig = value
        End Set
    End Property

    Private _saleProdConfig As comm_config
    Public Property saleProdConfig() As comm_config
        Get
            Return _saleProdConfig
        End Get
        Set(ByVal value As comm_config)
            _saleProdConfig = value
        End Set
    End Property

    Private _comm_prod_calc As List(Of BeautyDAL.comm_calc)
    Public Property calcProdLst() As List(Of BeautyDAL.comm_calc)
        Get
            Return _comm_prod_calc
        End Get
        Set(ByVal value As List(Of BeautyDAL.comm_calc))
            _comm_prod_calc = value
        End Set
    End Property

    Private _ProdRootList As List(Of item_root)
    Public Property ProdRootList() As List(Of item_root)
        Get
            Return _ProdRootList
        End Get
        Set(ByVal value As List(Of item_root))
            _ProdRootList = value
        End Set
    End Property


    Private _ProdSubCat As List(Of prod_sub_category)
    Public Property ProdSubCat() As List(Of prod_sub_category)
        Get
            Return _ProdSubCat
        End Get
        Set(ByVal value As List(Of prod_sub_category))
            _ProdSubCat = value
        End Set
    End Property
#End Region

    Private Sub grdItemRoot_T_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdItemRoot_T.AfterSelectChange
        If grdItemRoot_T.ActiveRow IsNot Nothing Then
            If ProdSubCat Is Nothing Then
                Exit Sub
            End If

            Dim pkey As Guid = grdItemRoot_T.ActiveRow.Cells("pkey_root").Value
            Dim lst = ProdSubCat.Where(Function(p) p.pkey_root.HasValue AndAlso p.pkey_root = pkey).ToList()
            dsProdSubCat.Rows.SetCount(lst.Count)
            If grdTsfProdSubCat.DataSource Is Nothing Then
                Exit Sub
            End If

            For i As Integer = 0 To lst.Count - 1
                With grdTsfProdSubCat.Rows(i)
                    .Tag = lst(i)
                    .Cells("pkey_sub_cat").Value = lst(i).pkey_sub_cat
                    .Cells("prod_sub_cat").Value = lst(i).prod_sub_cat
                    If Not lst(i).comm_tsf_first.HasValue Then
                        lst(i).comm_tsf_first = 0
                    End If
                    If Not lst(i).comm_tsf_next.HasValue Then
                        lst(i).comm_tsf_next = 0
                    End If

                    .Cells("comm_tsf_first").Value = lst(i).comm_tsf_first
                    .Cells("comm_tsf_next").Value = lst(i).comm_tsf_next
                    .Update()
                End With
            Next

            grdSubCat_S.ActiveRow = Nothing
            If grdSubCat_S.Selected.Rows.Count > 0 Then
                grdSubCat_S.Selected.Rows(0).Selected = False
            End If

        End If
    End Sub

    Private Sub grdTsfProdSubCat_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdTsfProdSubCat.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "comm_tsf_first"
                CType(e.Cell.Row.Tag, prod_sub_category).comm_tsf_first = e.Cell.Text
            Case "comm_tsf_next"
                CType(e.Cell.Row.Tag, prod_sub_category).comm_tsf_next = e.Cell.Text
        End Select
    End Sub

    Sub SetSaleBonusConfigs_P(ByVal position_id As Integer)
        Dim lst = saleBonusConfigs.Where(Function(p) p.position_id.HasValue AndAlso p.position_id = position_id And p.btype = "P").ToList
        dsSaleBonusConfig_P.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dr = grdSaleBonusConfig_P.Rows(i)
            dr.Tag = lst(i)
            dr.Cells("pkey").Value = lst(i).pkey
            dr.Cells("position_id").Value = lst(i).position_id
            dr.Cells("floor_amount").Value = lst(i).floor_amount
            dr.Cells("ceil_amount").Value = lst(i).ceil_amount
            dr.Cells("perc").Value = lst(i).perc
            dr.Update()
        Next
    End Sub

    Private Sub grdSalePosition_P_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdSalePosition_P.AfterSelectChange
        If grdSalePosition_P.ActiveRow IsNot Nothing Then
            Dim pos_id As Integer = grdSalePosition_P.ActiveRow.Cells("position_id").Value
            Dim pos_name As String = grdSalePosition_P.ActiveRow.Cells("position").Value
            Select Case pos_name
                Case "經理"
                    'SetSaleManagerPercConfigs(pos_id)
                    pnlItemList_S.Visible = False
                    grdItemRoot_S.Visible = False
                    grdSubCat_S.Visible = False
                    pnlItemConfigs_P.Visible = False
                    pnlItemBonusConfigs_P.Visible = False
                    pnlSaleManagerPerc_P.Visible = True
                Case Else
                    SetSaleBonusConfigs_P(pos_id)
                    pnlItemList_S.Visible = True
                    pnlItemBonusConfigs_P.Visible = True
                    grdItemRoot_S.ActiveRow = Nothing
                    If grdItemRoot_S.Selected.Rows.Count > 0 Then
                        grdItemRoot_S.Selected.Rows(0).Selected = False
                    End If
                    grdItemRoot_S.Visible = True
                    ''dsCommItems.Rows.Clear()
                    grdSubCat_S.Visible = False
                    grdItemConfigs_S.Visible = False

                    pnlSaleManagerPerc_P.Visible = False
            End Select
            btnSaleBonusAdd_P.Enabled = True
            btnSaleBonusRemove_P.Enabled = False
        Else
            btnSaleBonusAdd_P.Enabled = False
            btnSaleBonusRemove_P.Enabled = False
        End If
    End Sub

    Private Sub grdSaleBonusConfig_P_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdSaleBonusConfig_P.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "floor_amount"
                CType(e.Cell.Row.Tag, comm_sale_bonus_config).floor_amount = e.Cell.Value
            Case "ceil_amount"
                CType(e.Cell.Row.Tag, comm_sale_bonus_config).ceil_amount = e.Cell.Value
            Case "perc"
                CType(e.Cell.Row.Tag, comm_sale_bonus_config).perc = e.Cell.Value
        End Select
    End Sub
End Class
