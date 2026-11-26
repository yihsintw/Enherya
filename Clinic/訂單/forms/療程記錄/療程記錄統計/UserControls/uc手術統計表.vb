Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class uc手術統計表
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Dim status As String = ""
    Dim operationList As List(Of sp_Stat_OperationResult)
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入手術統計表...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month

            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "手術統計表"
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

        operationList = OrderFactory.GetState_Operation(yr, mon, is_review)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim lst = operationList
        Dim dt = ReportTables.dt手術使統計表
        dt.Rows.Clear()
        dsOperation.Rows.Clear()
        dsOperation.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As sp_Stat_OperationResult = lst(i)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            With dr
                If dc.execute_date.HasValue Then
                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                .SetCellValue("cust_name", dc.cust_name)

                If dc.cust_birthday.HasValue Then
                    .SetCellValue("cust_birthday", dc.cust_birthday.Value.ToString("yyyy年MM月dd日"))
                End If
                If Not dc.is_reviewed.HasValue Then
                    dc.is_reviewed = False
                End If


                .SetCellValue("order_num", dc.order_num)
                .SetCellValue("doctor_time_period", dc.doctor_time_period)
                .SetCellValue("nurse_time_period", dc.nurse_time_period)
                .SetCellValue("is_reviewed", dc.is_reviewed)
                If dc.perc_completed.HasValue Then
                    .SetCellValue("perc_completed", dc.perc_completed)
                    If dc.perc_completed.Value <> 100 Then
                        gr.Cells("perc_completed").Appearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                    End If
                End If
                Dim arr_detail = dc.detail_name.Split(",")
                Dim arr_doctor = dc.doctor_name.Split(",")
                Dim arr_nurse = dc.nurse_name.Split(",")
                Dim cntColl As Integer() = {arr_detail.Count, arr_doctor.Count, arr_nurse.Count}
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
                If arr_nurse.Count > 1 Then
                    .SetCellValue("nurse_name", String.Format("{0} [{1}]", arr_nurse(0), arr_nurse.Count))
                Else
                    .SetCellValue("nurse_name", arr_nurse(0))
                End If

                If arr_detail.Count > 1 OrElse arr_doctor.Count > 1 OrElse arr_nurse.Count > 1 Then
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
                    If arr_nurse.Count > 1 Then
                        For j As Integer = 1 To arr_nurse.Count - 1
                            Dim grr = gr.ChildBands("detail").Rows(j - 1)
                            grr.Cells("nurse_name").Value = arr_nurse(j)
                            grr.Update()
                        Next
                    End If
                Else
                    gr.Expanded = True
                End If
            End With

            dt.Adddt手術統計表Row(dc.execute_date _
                                 , dc.cust_name _
                                 , dc.order_num _
                                 , IIf(dc.cust_birthday.HasValue, dc.cust_birthday, Nothing) _
                                 , Trim(dc.detail_name).Replace(",", vbCrLf) _
                                 , Trim(dc.doctor_name).Replace(",", vbCrLf) _
                                 , dc.doctor_time_period _
                                 , Trim(dc.nurse_name).Replace(",", vbCrLf) _
                                 , dc.nurse_time_period)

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
