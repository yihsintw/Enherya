Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class uc檢驗費用統計表
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Dim status As String = ""
    Dim ExamFeeList As List(Of sp_Stat_ExamFeeResult)
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入檢驗費用統計表...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month
            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "檢驗費用統計表"
            lblTitle.Text = String.Format("{0}年{1}月 {2}", Yr, Mon, strTitle)
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim lst = ExamFeeList.ToList()
        BeautyBase.ReportTables.dt檢驗費用統計表 = lst

        dsExamFee.Rows.Clear()
        dsExamFee.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As sp_Stat_ExamFeeResult = lst(i)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = dc
            gr.Tag = dc

            With dr
                If dc.execute_date.HasValue Then
                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                .SetCellValue("cust_name", dc.cust_name)
                .SetCellValue("order_num", dc.order_num)
                .SetCellValue("record_item_id", dc.record_item_id)
                If Not dc.is_reviewed.HasValue Then
                    dc.is_reviewed = False
                End If
                .SetCellValue("is_reviewed", dc.is_reviewed)

                Dim arr_detail = dc.detail_name.Split(",")
                If arr_detail.Count > 1 Then
                    .SetCellValue("detail_name", String.Format("{0} [{1}]", arr_detail(0), arr_detail.Count))
                Else
                    .SetCellValue("detail_name", arr_detail(0))
                End If
                If dc.exam_fee.HasValue Then
                    .SetCellValue("exam_fee", dc.exam_fee.Value)
                End If

            End With
            gr.Update()
        Next
        grdResult.DisplayLayout.Bands(0).Columns("execute_date").SortIndicator = SortIndicator.Ascending
        grdResult.Update()
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If Not e.Row.HasParent Then
            e.Row.Expanded = Not e.Row.Expanded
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

        ExamFeeList = OrderFactory.GetState_ExamFee(Yr, Mon)
        If is_review.HasValue Then
            ExamFeeList = ExamFeeList.Where(Function(p) p.is_reviewed = is_review.Value).ToList()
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
