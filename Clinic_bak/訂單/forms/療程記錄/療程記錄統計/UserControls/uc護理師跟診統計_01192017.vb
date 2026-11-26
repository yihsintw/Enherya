Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class uc護理師跟診統計_01192017
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Public status As String = ""
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入護理師跟診時數中...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month

            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "護理師跟診統計"
            lblTitle.Text = String.Format("{0}年{1}月 {2}", Yr, Mon, strTitle)
        End If
    End Sub

    Private _nurse_hours As List(Of sp_Stat_NurseHourResult)
    Public Property nurse_hours() As List(Of sp_Stat_NurseHourResult)
        Get
            Return _nurse_hours
        End Get
        Set(ByVal value As List(Of sp_Stat_NurseHourResult))
            _nurse_hours = value
        End Set
    End Property
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        Dim is_review As Boolean? = Nothing
        Select Case status
            Case "R"
                is_review = True
            Case "U"
                is_review = False
        End Select
        nurse_hours = OrderFactory.GetStat_NurseHour(Yr, Mon, is_review)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim dt = ReportTables.dt護理師跟診統計
                        dt.Rows.Clear()

                        Dim nurses = nurse_hours.Select(Function(p) p.nurse_id).Distinct
                        dsNurse.Rows.Clear()
                        dsNurse.Rows.SetCount(nurses.Count)
                        For i As Integer = 0 To nurses.Count - 1
                            Dim nurse_id = nurses(i)
                            Dim detail = nurse_hours.Where(Function(p) p.nurse_id = nurse_id).OrderBy(Function(p) p.execute_date).ToList
                            Dim nurse_name As String = detail.FirstOrDefault.nurse_name
                            Dim total_hours = nurse_hours.Where(Function(p) p.nurse_id = nurse_id).Sum(Function(p) p.service_hours)
                            Dim gr = grdResult.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = nurse_id
                            dr.Tag = nurse_id
                            dr.SetCellValue("emp_name", nurse_name)
                            dr.SetCellValue("service_hour", total_hours)

                            If Not detail.Where(Function(p) Not (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                                dr.SetCellValue("is_reviewed", True)
                            Else
                                If detail.Where(Function(p) (p.is_reviewed.HasValue AndAlso p.is_reviewed.Value)).Any Then
                                    dr.SetCellValue("is_reviewed", Nothing)
                                Else
                                    dr.SetCellValue("is_reviewed", False)
                                End If

                            End If
                            dr.GetChildRows("detail").Clear()
                            dr.GetChildRows("detail").SetCount(detail.Count)
                            For j As Integer = 0 To detail.Count - 1
                                Dim dc As sp_Stat_NurseHourResult = detail(j)
                                Dim grr = gr.ChildBands("detail").Rows(j)
                                Dim drr As UltraDataRow = grr.ListObject

                                With drr
                                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                                    .SetCellValue("cust_name", dc.cust_name)
                                    .SetCellValue("doctor_name", dc.doctor_name)
                                    .SetCellValue("order_num", dc.order_num)
                                    Dim arr = dc.detail_name.Split("+")
                                    If arr.Count > 1 Then
                                        .SetCellValue("detail_name", String.Format("{0} [{1}]", arr(0), arr.Count))
                                        drr.GetChildRows("list").Clear()
                                        drr.GetChildRows("list").SetCount(arr.Count - 1)
                                        For z As Integer = 1 To arr.Count - 1
                                            Dim detail_name = arr(z)
                                            Dim gr_dname = grr.ChildBands("list").Rows(z - 1)
                                            gr_dname.Cells("space").Value = ">"
                                            gr_dname.Cells("detail_name").Value = detail_name
                                            gr_dname.Update()
                                        Next
                                    Else
                                        .SetCellValue("detail_name", arr(0))
                                    End If
                                    grr.Expanded = True
                                    .SetCellValue("service_period", dc.execute_period)
                                    .SetCellValue("service_hour", dc.service_hours)
                                    If Not dc.is_reviewed.HasValue Then
                                        dc.is_reviewed = False
                                    End If
                                    .SetCellValue("is_reviewed", dc.is_reviewed)
                                End With

                                grr.Update()

                                dt.Adddt護理師跟診統計Row(nurse_name _
                                                   , dc.service_hours _
                                                   , dc.execute_date.Value.ToString("yyyy年MM月dd日") _
                                                   , dc.cust_name _
                                                   , dc.doctor_name _
                                                   , dc.order_num _
                                                   , dc.detail_name _
                                                   , dc.execute_period)
                            Next
                            gr.Update()
                        Next
                        pb.Hide()
                    End Sub)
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
