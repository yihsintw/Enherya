Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors

''' <summary>
''' uc麻醉費用調整(特殊情形)
''' </summary>
Public Class uc麻醉統計表
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Dim status As String = ""
    Dim AnesthesiaList As List(Of sp_Stat_AnesthsiaResult)
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入麻醉統計表...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month
            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "麻醉統計表"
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

        Dim anesthetistIDs = AnesthesiaList.Select(Function(p) p.anesthetist_id).ToList().Distinct
        dsAnesthetists.Rows.Clear()
        dsAnesthetists.Rows.SetCount(anesthetistIDs.Count)
        For i As Integer = 0 To anesthetistIDs.Count - 1
            Dim anesthetistID = anesthetistIDs(i)
            Dim anes = AnesthesiaList.FirstOrDefault(Function(p) p.anesthetist_id = anesthetistID)
            Dim anesthetistName = anes.anesthetist
            Dim gr = grdAnesthetist.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = anesthetistID
            gr.Tag = anesthetistID

            Dim cost = AnesthesiaList.Where(Function(p) p.anesthetist_id = anesthetistID).Sum(Function(p) p.anesthesia_cost)

            dr.SetCellValue("anesthetist", anesthetistName)
            dr.SetCellValue("cost", cost)
            gr.Update()
        Next
        grdAnesthetist.Update()


        Dim anesthetistLookup As New List(Of LookupString)
        For Each anesthetistID In anesthetistIDs
            Dim anesthetistName = AnesthesiaList.FirstOrDefault(Function(p) p.anesthetist_id = anesthetistID).anesthetist
            anesthetistLookup.Add(New LookupString() With {.descr = anesthetistName, .code = anesthetistID})
        Next
        anesthetistLookup.Insert(0, New LookupString() With {.code = "", .descr = "全部"})
        cboAnesthetist.DataSource = anesthetistLookup
        cboAnesthetist.DisplayMember = "descr"
        cboAnesthetist.ValueMember = "code"
        cboAnesthetist.SelectedIndex = 0

        LoadContentGrid()
    End Sub

    Sub LoadContentGrid()
        Dim dt = BeautyBase.ReportTables.dt麻醉統計表
        dt.Rows.Clear()
        Dim selectedAnesthetist As String = cboAnesthetist.Value

        Dim recordItemIDs As List(Of Integer) '= AnesthesiaList.Where(Function(p) p.record_item_id.HasValue).Select(Function(p) p.record_item_id.Value).Distinct()
        If Not String.IsNullOrEmpty(selectedAnesthetist) Then
            recordItemIDs = AnesthesiaList.Where(Function(p) p.anesthetist_id = selectedAnesthetist AndAlso p.record_item_id.HasValue).Select(Function(p) p.record_item_id.Value).Distinct().ToList()
        Else
            recordItemIDs = AnesthesiaList.Where(Function(p) p.record_item_id.HasValue).Select(Function(p) p.record_item_id.Value).Distinct().ToList()
        End If

        dsAnesthesia.Rows.Clear()
        dsAnesthesia.Rows.SetCount(recordItemIDs.Count)
        For i As Integer = 0 To recordItemIDs.Count - 1

            Dim recordItemID = recordItemIDs(i)
            Dim recordID As Integer
            Dim detailList = AnesthesiaList.Where(Function(p) p.record_item_id = recordItemID).ToList()
            If Not String.IsNullOrEmpty(selectedAnesthetist) Then
                detailList = detailList.Where(Function(p) p.anesthetist_id = selectedAnesthetist).ToList()
            End If

            Dim anesthesiaCost = detailList.Sum(Function(p) p.anesthesia_cost)
            recordID = detailList(0).record_id

            Dim dc As sp_Stat_AnesthsiaResult = detailList.FirstOrDefault(Function(p) p.record_item_id = recordItemID)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            With dr
                .SetCellValue("execute_time_from", dc.execute_time_from)
                .SetCellValue("execute_time_end", dc.execute_time_end)
                .SetCellValue("execute_totals", dc.execute_totals)

                If dc.execute_date.HasValue Then
                    .SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                End If
                .SetCellValue("cust_name", dc.cust_name)
                .SetCellValue("order_num", dc.order_num)
                .SetCellValue("record_item_id", String.Format("{0}-{1}", dc.record_id, dc.record_item_id))

                Dim arr_detail = dc.detail_name.Split(",")
                If arr_detail.Count > 1 Then
                    .SetCellValue("detail_name", String.Format("{0} [{1}]", arr_detail(0), arr_detail.Count))
                Else
                    .SetCellValue("detail_name", arr_detail(0))
                End If
                .SetCellValue("cost", anesthesiaCost)

                If detailList.Count = 1 Then
                    .SetCellValue("anesthetist", detailList(0).anesthetist)
                Else
                    Dim anesthetistNames = detailList.Select(Function(p) p.anesthetist).ToList()
                    .SetCellValue("anesthetist", String.Join(",", anesthetistNames.ToArray()))
                End If


                If arr_detail.Count > 1 Then
                    dr.GetChildRows("detail").Clear()
                    dr.GetChildRows("detail").SetCount(arr_detail.Count - 1)
                    For j As Integer = 1 To arr_detail.Count - 1
                        Dim grr = gr.ChildBands("detail").Rows(j - 1)
                        grr.Cells("detail_name").Value = arr_detail(j)
                        grr.Update()
                    Next
                End If

                dr.GetChildRows("anesthesia").Clear()
                dr.GetChildRows("anesthesia").SetCount(detailList.Count)
                For j As Integer = 0 To detailList.Count - 1
                    Dim grr = gr.ChildBands("anesthesia").Rows(j)
                    grr.Cells("anesthetist").Value = detailList(j).anesthetist
                    grr.Cells("cost").Value = detailList(j).anesthesia_cost
                    grr.Update()
                Next

            End With
            gr.Update()

            dt.Adddt麻醉統計表Row(dc.execute_date _
                                  , dc.cust_name _
                                  , dc.order_num _
                                  , RTrim(dc.detail_name).Replace(",", vbCrLf) _
                                  , anesthesiaCost)
        Next

        grdResult.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Ascending

        For Each gr In grdAnesthetist.Rows
            Dim anesthetistID = gr.Tag
            gr.Appearance.BackColor = Drawing.Color.Transparent
            If Not String.IsNullOrEmpty(selectedAnesthetist) Then
                If anesthetistID = selectedAnesthetist Then
                    gr.Appearance.BackColor = Drawing.Color.FromArgb(255, 128, 255, 128)
                End If
            End If
        Next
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

        AnesthesiaList = OrderFactory.GetState_AnesthesiaCost(yr, mon)
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        If CType(sender, UltraGrid).Rows.Count > 0 Then
            btnPrint.SharedProps.Enabled = True
        Else
            btnPrint.SharedProps.Enabled = False
        End If
    End Sub

    Private Sub cboAnesthetist_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboAnesthetist.SelectionChangeCommitted
        LoadContentGrid()
    End Sub
End Class
