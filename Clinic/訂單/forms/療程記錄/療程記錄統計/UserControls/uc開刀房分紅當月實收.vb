Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class uc開刀房分紅當月實收
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase
    Public Property AnesthesiaList As List(Of sp_Stat_AnesthsiaResult)


    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Yr As Integer
    Public Mon As Integer
    Dim status As String = ""
    Dim BonusList As List(Of sp_Stat_BonusSharedPaymentResult)
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入開刀房分紅當月實收...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month
            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "開刀房分紅當月實收"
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

        BonusList = OrderFactory.GetStat_BonusSharedPayment(Yr, Mon)
        AnesthesiaList = OrderFactory.GetState_AnesthesiaCost(Yr, Mon)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim dt = BeautyBase.ReportTables.dt開刀房分紅當月實收
        dt.Rows.Clear()

        Dim lst = BonusList
        dsBonus.Rows.Clear()
        dsBonus.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As sp_Stat_BonusSharedPaymentResult = lst(i)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            With dr
                If dc.execute_date.HasValue Then
                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                .SetCellValue("cust_name", dc.cust_name)
                .SetCellValue("order_num", dc.order_num)

                Dim arr_detail = dc.detail_name.Split(",")
                If arr_detail.Count > 1 Then
                    .SetCellValue("detail_name", String.Format("{0} [{1}]", arr_detail(0), arr_detail.Count))
                Else
                    .SetCellValue("detail_name", arr_detail(0))
                End If
                If dc.shared_payment.HasValue Then
                    .SetCellValue("shared_payment", dc.shared_payment.Value)
                End If
                If arr_detail.Count > 1 Then
                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(arr_detail.Count - 1)
                    For j As Integer = 1 To arr_detail.Count - 1
                        Dim grr = gr.ChildBands("detail").Rows(j - 1)
                        grr.Cells("detail_name").Value = arr_detail(j)
                        grr.Update()
                    Next
                Else
                    gr.Update()
                    gr.Expanded = True
                End If
            End With
            gr.Update()

            dt.Adddt開刀房分紅當月實收Row(dc.execute_date _
                                  , dc.cust_name _
                                  , dc.order_num _
                                  , RTrim(dc.detail_name).Replace(",", vbCrLf) _
                                  , dc.shared_payment)
        Next

        Dim totalSharedPayment = lst.Sum(Function(p) p.shared_payment)
        Dim anesthesiaCost = AnesthesiaList.Sum(Function(p) p.anesthesia_cost)
        Dim netSharedPayment = totalSharedPayment - anesthesiaCost

        lblTotaSharedPayment.Text = totalSharedPayment.Value.ToString("#,##0")
        lblTotaSharedPayment.Tag = totalSharedPayment

        lblAnesthesia.Text = anesthesiaCost.Value.ToString("#,##0")
        lblAnesthesia.Tag = anesthesiaCost

        lblNetSharedPayment.Text = netSharedPayment.Value.ToString("#,##0")
        lblNetSharedPayment.Tag = netSharedPayment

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
