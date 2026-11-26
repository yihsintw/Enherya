Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class uc岩盤浴統計表
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Dim status As String = ""
    Dim RockBathList As List(Of sp_Stat_RockBathResult)
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入岩盤浴統計表...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month

            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "岩盤浴統計表"
            lblTitle.Text = String.Format("{0}年{1}月 {2}", Yr, Mon, strTitle)
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        Dim is_review As Boolean? = Nothing
        Select Case status
            Case "R"
                is_review = True
            Case "U"
                is_review = False
        End Select

        RockBathList = OrderFactory.GetState_RockBath(Yr, Mon, is_review)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim lst = RockBathList
        Dim dt = BeautyBase.ReportTables.dt岩盤浴統計表
        dt.Rows.Clear()
        dsRockBath.Rows.Clear()
        dsRockBath.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As sp_Stat_RockBathResult = lst(i)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            With dr
                If dc.execute_date.HasValue Then
                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                .SetCellValue("cust_name", dc.cust_name)
                .SetCellValue("order_num", dc.order_num)

                Dim arr_detail = dc.detail_name.Split(",")
                Dim arr_doctor = dc.doctor_name.Split(",")
                Dim arr_practitioner = dc.practitioner_name.Split(",")
                Dim cntColl As Integer() = {arr_detail.Count, arr_doctor.Count, arr_practitioner.Count}
                Dim max_count = cntColl.Max
                If arr_detail.Count > 1 Then
                    .SetCellValue("detail_name", String.Format("{0} [{1}]", arr_detail(0), arr_detail.Count))
                Else
                    .SetCellValue("detail_name", arr_detail(0))
                End If
                If arr_doctor.Count > 1 Then
                    .SetCellValue("doctor_name", String.Format("{0} [{1}]", arr_doctor(0), arr_doctor.Count))
                Else
                    .SetCellValue("doctor_name", arr_doctor(0))
                End If
                If arr_practitioner.Count > 1 Then
                    .SetCellValue("practitioner_name", String.Format("{0} [{1}]", arr_practitioner(0), arr_practitioner.Count))
                Else
                    .SetCellValue("practitioner_name", arr_practitioner(0))
                End If
                .SetCellValue("sale_price", dc.sale_price.Value)
                .SetCellValue("shared_payment", dc.shared_payment.Value)

                If dc.total_qty.HasValue Then
                    .SetCellValue("total_qty", dc.total_qty.Value)
                End If
                If dc.avail_qty.HasValue Then
                    .SetCellValue("avail_qty", dc.avail_qty.Value)
                    Dim tipAvailQty As String = ""
                    If dc.sale_price > 0 Then
                        tipAvailQty = String.Format("可消耗數量({3}) = 購買消耗數量({0}) * 收款分配({1})/銷售金額({2})", dc.total_qty, dc.shared_payment, dc.sale_price, dc.avail_qty)
                    Else
                        tipAvailQty = String.Format("可消耗數量({1}) = 購買消耗數量({0})", dc.total_qty, dc.avail_qty)
                    End If

                    gr.Cells("avail_qty").ToolTipText = tipAvailQty
                End If
                If dc.bom_balance.HasValue Then
                    .SetCellValue("bom_balance", dc.bom_balance.Value)
                    Dim tip_balance As String = ""
                    tip_balance = String.Format("剩餘數量({0}) = 可消耗數量({1}) - 消耗數量({2})", dc.bom_balance, dc.avail_qty, dc.qty)
                    gr.Cells("bom_balance").ToolTipText = tip_balance
                End If
                If dc.qty.HasValue Then
                    .SetCellValue("qty", dc.qty.Value)
                End If

                .SetCellValue("avg_sale_price", dc.avg_sale_price)
                Dim tip_avg As String = ""
                If dc.avail_qty > 0 Then
                    tip_avg = String.Format("平均售價({0}) = 收款分配({1}) / 可消耗數量({2})", dc.avg_sale_price, dc.shared_payment, dc.avail_qty)
                End If
                gr.Cells("avg_sale_price").ToolTipText = tip_avg
                If Not dc.is_reviewed.HasValue Then
                    dc.is_reviewed = False
                End If
                .SetCellValue("is_reviewed", dc.is_reviewed)
                .SetCellValue("heal_detail_no", dc.heal_detail_no)
                If arr_detail.Count > 1 OrElse arr_doctor.Count > 1 OrElse arr_practitioner.Count > 1 Then
                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(max_count - 1)
                    If arr_detail.Count > 1 Then
                        For j As Integer = 1 To arr_detail.Count - 1
                            Dim grr = gr.ChildBands("detail").Rows(j - 1)
                            grr.Cells("detail_name").Value = arr_detail(j)
                            grr.Update()
                        Next
                    End If
                    If arr_doctor.Count > 1 Then
                        For j As Integer = 1 To arr_doctor.Count - 1
                            Dim grr = gr.ChildBands("detail").Rows(j - 1)
                            grr.Cells("doctor_name").Value = arr_doctor(j)
                            grr.Update()
                        Next
                    End If
                    If arr_practitioner.Count > 1 Then
                        For j As Integer = 1 To arr_practitioner.Count - 1
                            Dim grr = gr.ChildBands("detail").Rows(j - 1)
                            grr.Cells("practitioner_name").Value = arr_practitioner(j)
                            grr.Update()
                        Next
                    End If
                Else
                    gr.Update()
                    gr.Expanded = True
                End If
            End With
            dt.Adddt岩盤浴統計表Row(dc.execute_date _
                             , dc.cust_name _
                             , dc.order_num _
                             , dc.detail_name _
                             , dc.doctor_name _
                             , dc.practitioner_name _
                             , dc.total_qty _
                             , dc.bom_balance _
                             , dc.qty _
                             , dc.shared_payment _
                             , dc.avg_sale_price _
                             , dc.sale_price _
                             , dc.avail_qty)
            gr.Update()
        Next
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        If CType(sender, UltraGrid).Rows.Count > 0 Then
            btnPrint.SharedProps.Enabled = True
        Else
            btnPrint.SharedProps.Enabled = False
        End If
    End Sub
End Class
