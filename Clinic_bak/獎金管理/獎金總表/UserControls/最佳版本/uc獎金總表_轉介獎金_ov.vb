Imports BeautyDAL

Public Class uc獎金總表_轉介獎金_ov

    Public Property GroupReferrals As List(Of CompanyGroupReferral_ov)
    Private _Yr As Integer
    Public Property Yr() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property Mon() As Integer
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer)
            _Mon = value
        End Set
    End Property


    Private _SummSaleList As List(Of BeautyDAL.sp_getComm_SummSaleResult)
    Public Property SummTranserList() As List(Of BeautyDAL.sp_getComm_SummSaleResult)
        Get
            Return _SummSaleList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_SummSaleResult))
            _SummSaleList = value
        End Set
    End Property

    Private _SummTransferOrderList As List(Of comm_transfer_order)
    Public Property SummTransferOrderList() As List(Of comm_transfer_order)
        Get
            Return _SummTransferOrderList
        End Get
        Set(ByVal value As List(Of comm_transfer_order))
            _SummTransferOrderList = value
        End Set
    End Property

    Public Sub LoadData()

        'Dim dt As New DataTable
        'dt.Columns.Add(New DataColumn("payment_date", GetType(Date)))
        'dt.Columns.Add(New DataColumn("cust_name", GetType(String)))
        'dt.Columns.Add(New DataColumn("order_num", GetType(String)))
        'dt.Columns.Add(New DataColumn("reviewed", GetType(Boolean)))
        'dt.Columns.Add(New DataColumn("booked", GetType(Boolean)))
        'dt.Columns.Add(New DataColumn("ord_sale", GetType(Integer)))
        'dt.Columns.Add(New DataColumn("payment", GetType(Integer)))
        'dt.Columns.Add(New DataColumn("perc_ord", GetType(Double)))
        'dt.Columns.Add(New DataColumn("emp_id", GetType(String)))
        'dt.Columns.Add(New DataColumn("shared_payment", GetType(Integer)))
        'dt.Columns.Add(New DataColumn("amt_aft_ord", GetType(Integer)))
        'dt.Columns.Add(New DataColumn("referral_name", GetType(String)))
        'dt.Columns.Add(New DataColumn("amt_aft_tsf", GetType(Integer)))
        'dt.Columns.Add(New DataColumn("referral_amount_update", GetType(Integer)))
        'dt.Columns.Add(New DataColumn("paidoff", GetType(Boolean)))
        'ReportFactory.業績獎金總表.dt轉介修正 = dt
        dsResult.Rows.Clear()
        dsResult.Rows.SetCount(3)
        For idx As Integer = 1 To 3
            Dim companyID As Integer = idx
            Dim gr = grdResult.Rows(idx - 1)
            Dim dr As UltraDataRow = gr.ListObject
            Dim areaName As String = ""

            Select Case idx
                Case 1
                    areaName = "台北"
                Case 2
                    areaName = "高雄"
                Case 3
                    areaName = "台南"
            End Select

            '允許檢視所有診所獎金總表
            'AppCode=ViewAllCSB
            If Not Emp.Permission("ViewAllCSB", Emp.enuPermissionType.enable_access, False, Nothing, True) Then
                Dim storeID As Integer = SysInfo.CompanyInfo.store_id
                Select Case storeID
                    Case 1, 2, 3
                        If (storeID = 1 AndAlso areaName <> "台北") = True Then
                            gr.Hidden = True
                            Continue For
                        ElseIf (storeID = 2 AndAlso areaName <> "高雄") = True Then
                            gr.Hidden = True
                            Continue For
                        ElseIf (storeID = 3 AndAlso areaName <> "台南") = True Then
                            gr.Hidden = True
                            Continue For
                        End If
                    Case Else
                        gr.Hidden = True
                        Continue For
                End Select
            End If

            dr.SetCellValue("CompanyName", areaName)
            gr.Appearance.BackColor = Color.Black
            gr.Appearance.ForeColor = Color.White

            Dim compPerf = GroupReferrals.FirstOrDefault(Function(p) p.CompanyID = companyID)
            If compPerf IsNot Nothing Then
                Dim updateUser = compPerf.CreateUser
                Dim updateDate = compPerf.CreateDate.ToString("yyyy年MM月dd日 HH:mm")
                dr.SetCellValue("UpdateUser", updateUser)
                dr.SetCellValue("UpdateDate", updateDate)
            End If

            positionID = 1
            Dim referrals = GroupReferrals.Where(Function(p) p.CompanyID = companyID).OrderBy(Function(p) p.IssueDate).ToList()

            dr.GetChildRows("Referral").Clear()
            dr.GetChildRows("Referral").SetCount(referrals.Count)
            For i As Integer = 0 To referrals.Count - 1
                Dim dc As CompanyGroupReferral_ov = referrals(i)
                Dim orderNum = dc.OrderNum
                Dim grr = gr.ChildBands("Referral").Rows(i)
                Dim drr As UltraDataRow = grr.ListObject
                grr.Tag = dc
                drr.Tag = dc
                With dc
                    If .IssueDate.HasValue Then
                        drr.SetCellValue("IssueDate", .IssueDate.Value.ToString("yyyy年MM月dd日"))
                    End If

                    Dim referralUser = Trim(.ReferralName)
                    If String.IsNullOrEmpty(.ReferralID) Then
                        referralUser = String.Format("{0} (外部)", referralUser)
                    End If
                    drr.SetCellValue("ReferralUserName", referralUser)

                    drr.SetCellValue("CustName", .CustName)
                    drr.SetCellValue("OrderNum", .OrderNum)
                    drr.SetCellValue("InitReferral", .InitOrder)
                    drr.SetCellValue("SalePrice", .SalePrice)
                    drr.SetCellValue("ReferralRate", .ReferralRate)
                    drr.SetCellValue("ReferralAmount", .TotalAmount)
                    drr.SetCellValue("ReferralCondition", .MatchCondition)

                End With
                grr.Update()
            Next
            gr.ExpandAll()
        Next


    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs)
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "referral_amount_update"
                Dim dc As sp_getComm_SummSaleResult = e.Cell.Row.Tag
                If e.Cell.Value Is DBNull.Value Then
                    dc.referral_amount_update = dc.amt_aft_tsf
                Else
                    dc.referral_amount_update = e.Cell.Value
                End If

                'Case "paidoff"
                '    Dim dc As sp_getComm_SummSaleResult = e.Cell.Row.Tag
                '    dc.PaidOff = e.Cell.Value
        End Select
    End Sub

    Private Sub grdResult_DoubleClickRow1(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub grdResult_KeyDown(sender As Object, e As KeyEventArgs) Handles grdResult.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdResult.ActiveCell IsNot Nothing Then
                    Select Case grdResult.ActiveCell.Column.Key
                        Case "referral_amount_update", "paidoff"
                            grdResult.PerformAction(UltraGridAction.ExitEditMode)
                    End Select
                End If
        End Select
    End Sub

    'Private Sub uc轉介電腦修正_Load(sender As Object, e As EventArgs) Handles Me.Load
    '    If Not Emp.Permission("SummTsfUpd", Emp.enuPermissionType.enable_access, False) Then
    '        grdResult.Rows.Band.Columns("referral_amount_update").CellActivation = Activation.NoEdit
    '        grdResult.Rows.Band.Columns("referral_amount_update").CellAppearance.BackColor = Color.Transparent
    '    End If

    'End Sub

    Public Function GetTotalReferralAmount() As Integer
        Dim retVal As Integer = 0
        grdResult.PerformAction(UltraGridAction.ExitEditMode)
        For Each item In grdResult.Rows
            Dim dc As sp_getComm_SummSaleResult = item.Tag
            retVal += dc.referral_amount_update
        Next
        Return retVal
    End Function

    Private Sub grdResult_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdResult.DoubleClickCell
        Select Case e.Cell.Column.Key
            Case "CustName"
                'Dim dc As sp_GetReferralBonusListResult = e.Cell.Row.Tag
                'Dim custID = dc.CustID
                'Dim custName = dc.CustName

                'FrmOrderSearch.ShowOrdersByCustID(custID)
        End Select
    End Sub
End Class
