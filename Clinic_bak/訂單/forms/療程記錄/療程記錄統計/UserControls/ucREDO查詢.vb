Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class ucREDO查詢
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Dim status As String = ""
    Dim RedoList As List(Of sp_RedoStatResult)
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入REDO查詢...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month

            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "REDO 查詢"
            lblTitle.Text = String.Format("{0}年{1}月 {2}", Yr, Mon, strTitle)
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        RedoList = OrderFactory.GetRedoStat(Yr, Mon, Nothing)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim dt = BeautyBase.ReportTables.dtREDO
        dt.Clear()

        Dim lst = RedoList
        dsRedo.Rows.Clear()
        dsRedo.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As sp_RedoStatResult = lst(i)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc
            With dr
                .SetCellValue("order_num", dc.order_num)
                If dc.ord_date.HasValue Then
                    .SetCellValue("ord_date", dc.ord_date.Value.ToString("yyyy年MM月dd日"))
                End If
                If dc.execute_date.HasValue Then
                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                If Not dc.payment.HasValue Then
                    dc.payment = 0
                End If
                .SetCellValue("payment", dc.payment)
                .SetCellValue("cust_name", dc.cust_name)


                Dim arr_doctor = Trim(dc.doctor_name & "").Split(",")
                Dim max_count = arr_doctor.Count
                .SetCellValue("full_name", dc.full_name)
                If arr_doctor.Count > 1 Then
                    .SetCellValue("doctor_name", String.Format("{0} [{1}]", arr_doctor(0), arr_doctor.Count))
                Else
                    .SetCellValue("doctor_name", arr_doctor(0))
                End If

                If arr_doctor.Count > 1 Then
                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(max_count - 1)
                    If arr_doctor.Count > 1 Then
                        For j As Integer = 1 To arr_doctor.Count - 1
                            Dim grr = gr.ChildBands("detail").Rows(j - 1)
                            grr.Cells("doctor_name").Value = arr_doctor(j)
                            grr.Update()
                        Next
                    End If
                Else
                    gr.Expanded = True
                End If

                If dc.record_item_id.HasValue Then
                    gr.Cells("btnView").Hidden = False
                Else
                    gr.Cells("btnView").Hidden = True
                End If

                If dc.execute_date.HasValue Then
                    dt.AdddtREDORow(dc.ord_date.Value.ToString("yyyy年MM月dd日") _
                               , dc.order_num _
                               , dc.cust_name _
                               , dc.full_name _
                               , dc.payment _
                               , dc.execute_date.Value.ToString("yyyy年MM月dd日") _
                               , Trim(dc.doctor_name & "").Replace(",", vbCrLf))
                Else
                    dt.AdddtREDORow(dc.ord_date.Value.ToString("yyyy年MM月dd日") _
                               , dc.order_num _
                               , dc.cust_name _
                               , dc.full_name _
                               , dc.payment _
                               , "" _
                               , Trim(dc.doctor_name & "").Replace(",", vbCrLf))
                End If

            End With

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

    Private Sub grdResult_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdResult.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnView"
                Dim dc As sp_RedoStatResult = e.Cell.Row.Tag
                Dim record_id As Integer? = dc.record_id
                If record_id.HasValue Then
                    Dim frm As frm療程記錄表 = Nothing
                    frm = New frm療程記錄表(record_id.Value)
                    frm.ShowDialog(Me)
                End If
        End Select
    End Sub
End Class
