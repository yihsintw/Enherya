Imports BeautyDAL

Public Class uc當月轉介待發放

    Public Property ReferralBonusList As List(Of sp_GetReferralBonusListResult)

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
        Dim orderNums As New List(Of String) '= ReferralBonusList.Select(Function(p) p.OrderNum).Distinct().ToList()
        orderNums = ReferralBonusList.Select(Function(p) p.OrderNum).Distinct().ToList()

        If rbnOrder.Checked Then
            orderNums = orderNums.Where(Function(ordNum) _
                                            Not ReferralBonusList.Where(Function(f) f.OrderNum = ordNum AndAlso
                                                (
                                                    (f.IsNotPaidOff.HasValue AndAlso f.IsNotPaidOff.Value) OrElse
                                                    (f.IsNotMedDoc.HasValue AndAlso f.IsNotMedDoc.Value) OrElse
                                                    (f.IsNotUsedOff.HasValue AndAlso f.IsNotUsedOff.Value)
                                                )
                                                ).Any
                                            ).ToList
        ElseIf rbnItem.Checked Then
            orderNums = orderNums.Where(Function(ordNum) _
                                            ReferralBonusList.Where(Function(f) f.OrderNum = ordNum AndAlso
                                            Not (f.IsNotPaidOff.HasValue AndAlso f.IsNotPaidOff.Value) AndAlso
                                            Not (f.IsNotMedDoc.HasValue AndAlso f.IsNotMedDoc.Value) AndAlso
                                            Not (f.IsNotUsedOff.HasValue AndAlso f.IsNotUsedOff.Value)).Any
                                            ).ToList
        ElseIf rbnCompleteUnpaidOff.Checked Then
            orderNums = orderNums.Where(Function(ordNum) _
                                             Not ReferralBonusList.Where(Function(f) f.OrderNum = ordNum AndAlso
                                                Not (
                                                    (f.IsNotPaidOff.HasValue AndAlso f.IsNotPaidOff.Value) AndAlso (
                                                    Not (f.IsNotMedDoc.HasValue AndAlso f.IsNotMedDoc.Value) AndAlso
                                                    Not (f.IsNotUsedOff.HasValue AndAlso f.IsNotUsedOff.Value))
                                                )
                                                ).Any
                                            ).ToList
        End If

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
                    Dim referralUser = Trim(.ReferralUserName)
                    If String.IsNullOrEmpty(.ReferralUserID) Then
                        referralUser = String.Format("{0} (外部)", referralUser)
                        gr.Cells("ReferralUserName").Appearance.BackColor = Color.FromArgb(255, 255, 205, 205)
                    End If

                    newDC.ReferralUserName = referralUser
                    newDC.CustName = .CustName
                    newDC.CustID = .CustID
                    newDC.OrderNum = .OrderNum
                    newDC.SalePrice = .SalePrice
                    newDC.ReferralRate = totalReferralRate
                    newDC.ReferralAmount = totalReferralAmcount
                    newDC.OrderDate = .OrderDate
                    newDC.InitReferral = .InitReferral
                    dr.SetCellValue("ReferralUserName", referralUser)
                    dr.SetCellValue("CustName", .CustName)
                    dr.SetCellValue("OrderNum", .OrderNum)
                    dr.SetCellValue("InitReferral", .InitReferral)
                    dr.SetCellValue("SalePrice", .SalePrice)
                    dr.SetCellValue("ReferralRate", totalReferralRate)
                    dr.SetCellValue("ReferralAmount", totalReferralAmcount)
                    If .OrderDate.HasValue Then
                        dr.SetCellValue("OrderDate", .OrderDate.Value.ToString("yyyy年MM月dd日"))
                    End If

                    Dim isNotPaidOff As Boolean = ReferralBonusList.Where(Function(p) p.OrderNum = orderNum AndAlso p.IsNotPaidOff.HasValue AndAlso p.IsNotPaidOff.Value).Any
                    Dim isNotMedDoc As Boolean = ReferralBonusList.Where(Function(p) p.OrderNum = orderNum AndAlso p.IsNotMedDoc.HasValue AndAlso p.IsNotMedDoc.Value).Any
                    Dim isNotUsedOff As Boolean = ReferralBonusList.Where(Function(p) p.OrderNum = orderNum AndAlso p.IsNotUsedOff.HasValue AndAlso p.IsNotUsedOff.Value).Any

                    dr.SetCellValue("IsNotPaidOff", isNotPaidOff)
                    dr.SetCellValue("IsNotMedDoc", isNotMedDoc)
                    dr.SetCellValue("IsNotUsedOff", isNotUsedOff)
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
                    drr.SetCellValue("IsNotPaidOff", dcc.IsNotPaidOff)
                    drr.SetCellValue("IsNotMedDoc", dcc.IsNotMedDoc)
                    drr.SetCellValue("IsNotUsedOff", dcc.IsNotUsedOff)

                    If Not (dcc.IsNotPaidOff.HasValue AndAlso dcc.IsNotPaidOff.Value) AndAlso
                        Not (dcc.IsNotMedDoc.HasValue AndAlso dcc.IsNotMedDoc.Value) AndAlso
                        Not (dcc.IsNotUsedOff.HasValue AndAlso dcc.IsNotUsedOff.Value) Then
                        grr.Cells("IsNotPaidOff").Appearance.BackColor = Color.FromArgb(255, 224, 224, 255)
                        grr.Cells("IsNotMedDoc").Appearance.BackColor = Color.FromArgb(255, 224, 224, 255)
                        grr.Cells("IsNotUsedOff").Appearance.BackColor = Color.FromArgb(255, 224, 224, 255)
                    End If

                    grr.Update()
                Next

                gr.Update()
            Catch ex As Exception

            End Try
        Next
        grdResult.DisplayLayout.Bands(0).Columns("OrderDate").SortIndicator = SortIndicator.Ascending
        grdResult.Update()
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


    Private Sub rbnAll_CheckedChanged(sender As Object, e As EventArgs) Handles rbnAll.CheckedChanged,
             rbnOrder.CheckedChanged,
              rbnItem.CheckedChanged,
              rbnCompleteUnpaidOff.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            If ReferralBonusList IsNot Nothing Then
                LoadData()
            End If
        End If
    End Sub


End Class
