Imports System.ComponentModel
Imports BeautyDAL

Public Class uc當月轉介發放

    Public Property ReferralBonusList As List(Of sp_GetReferralBonusListResult)
    Private _Yr As Integer
    Public Property CommYear() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property CommMonth() As Integer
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

        Dim collReferral As New List(Of CompanySummaryReferral)
        Dim orderNums = ReferralBonusList.Select(Function(p) p.OrderNum).Distinct().ToList()
        dsResult.Rows.Clear()
        dsResult.Rows.SetCount(orderNums.Count)
        For i As Integer = 0 To orderNums.Count - 1
            Try
                Dim orderNum = orderNums(i)
                Dim details = ReferralBonusList.Where(Function(p) p.OrderNum = orderNum).ToList
                Dim order = details.FirstOrDefault()
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                Dim dc As sp_GetReferralBonusListResult = order

                Dim newDC As New sp_GetReferralBonusListResult

                gr.Tag = newDC
                dr.Tag = newDC

                Dim totalReferralAmcount = details.Sum(Function(p) p.ReferralAmount)
                Dim salePrice = order.SalePrice
                Dim totalReferralRate As Double = 0
                If salePrice > 0 Then
                    totalReferralRate = Convert.ToDouble(totalReferralAmcount) / salePrice
                    totalReferralRate = Math.Round(totalReferralRate, 3)
                End If
                With dc
                    If .IssueDate.HasValue Then
                        dr.SetCellValue("IssueDate", .IssueDate.Value.ToString("yyyy年MM月dd日"))
                        newDC.IssueDate = .IssueDate
                    End If

                    Dim referralUser = Trim(.ReferralUserName)
                    If String.IsNullOrEmpty(.ReferralUserID) Then
                        referralUser = String.Format("{0} (外部)", referralUser)
                        gr.Cells("ReferralUserName").Appearance.BackColor = Color.FromArgb(255, 255, 205, 205)
                    End If
                    dr.SetCellValue("ReferralUserName", referralUser)
                    newDC.ReferralUserName = referralUser

                    dr.SetCellValue("CustName", .CustName)
                    dr.SetCellValue("OrderNum", .OrderNum)
                    dr.SetCellValue("InitReferral", .InitReferral)
                    dr.SetCellValue("SalePrice", .SalePrice)
                    dr.SetCellValue("ReferralRate", totalReferralRate)
                    dr.SetCellValue("ReferralAmount", totalReferralAmcount)
                    dr.SetCellValue("ReferralCondition", .ReferralCondition)

                    newDC.CustName = .CustName
                    newDC.CustID = .CustID
                    newDC.OrderNum = .OrderNum
                    newDC.SalePrice = .SalePrice
                    newDC.InitReferral = .InitReferral
                    newDC.ReferralRate = totalReferralRate
                    newDC.ReferralAmount = totalReferralAmcount
                    newDC.ReferralCondition = .ReferralCondition

                    Select Case .ReferralCondition
                        Case 1
                            gr.Cells("ReferralCondition").Appearance.BackColor = Color.FromArgb(255, 225, 255, 225)
                            gr.Cells("ReferralCondition").ToolTipText = "收款全部收齊"
                        Case 2
                            gr.Cells("ReferralCondition").Appearance.BackColor = Color.FromArgb(255, 225, 225, 255)
                            gr.Cells("ReferralCondition").ToolTipText = "手術完成(器術/整外項目)"
                        Case 3
                            gr.Cells("ReferralCondition").Appearance.BackColor = Color.FromArgb(255, 225, 225, 255)
                            gr.Cells("ReferralCondition").ToolTipText = "無需療程記錄(器術/整外項目)"
                    End Select


                End With

                dr.GetChildRows("Detail").Clear()
                dr.GetChildRows("Detail").SetCount(details.Count)
                For j As Integer = 0 To details.Count - 1
                    Dim grr = gr.ChildBands("Detail").Rows(j)
                    Dim drr As UltraDataRow = grr.ListObject
                    Dim dcc = details(j)

                    drr.Tag = dcc
                    grr.Tag = dcc

                    drr.SetCellValue("ItemNo", dcc.ItemNo)
                    drr.SetCellValue("ItemName", dcc.ItemName)
                    drr.SetCellValue("ItemPrice", dcc.ItemPrice)
                    drr.SetCellValue("InitReferral", dcc.InitReferral)
                    drr.SetCellValue("ReferralRate", dcc.ReferralRate)
                    drr.SetCellValue("ReferralAmount", dcc.ReferralAmount)

                    grr.Update()
                Next
                gr.Update()


                Dim coll As New CompanySummaryReferral
                With coll
                    .Pkey = Guid.NewGuid
                    .ReportYear = CommYear
                    .ReportMonth = CommMonth
                    .IssueDate = dr.GetCellValue("IssueDate")
                    .ReferralID = dc.ReferralUserID
                    .ReferralName = dr.GetCellValue("ReferralUserName")
                    .CustName = dr.GetCellValue("CustName")
                    .OrderNum = dr.GetCellValue("OrderNum")
                    .SalePrice = dr.GetCellValue("SalePrice")
                    .InitOrder = dr.GetCellValue("InitReferral")
                    .ReferralRate = dr.GetCellValue("ReferralRate")
                    .TotalAmount = dr.GetCellValue("ReferralAmount")
                    .MatchCondition = dc.ReferralCondition
                    .CreateUser = CurrentUser.instance.LoginInfo.emp_name
                    .CreateDate = DateTime.Now
                    .EmpID = dc.OrderCreateuser
                End With
                collReferral.Add(coll)
            Catch ex As Exception

            End Try


        Next
        grdResult.DisplayLayout.Bands(0).Columns("IssueDate").SortIndicator = SortIndicator.Ascending
        grdResult.Update()


        If Not bwUpdateGroupBonus.IsBusy Then
            bwUpdateGroupBonus.RunWorkerAsync(collReferral)
        End If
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
                Dim dc As sp_GetReferralBonusListResult = e.Cell.Row.Tag
                Dim custID = dc.CustID
                Dim custName = dc.CustName

                FrmOrderSearch.ShowOrdersByCustID(custID)
        End Select
    End Sub

    Private Sub bwUpdateGroupBonus_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateGroupBonus.DoWork
        Dim lst As List(Of CompanySummaryReferral) = e.Argument
        Dim rs = CommFactory.UpdateSummaryReferrals(CommYear, CommMonth, lst)
        e.Result = rs
    End Sub

    Private Sub bwUpdateGroupBonus_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateGroupBonus.RunWorkerCompleted
        BeginInvoke(Sub()

                    End Sub)
    End Sub
End Class
