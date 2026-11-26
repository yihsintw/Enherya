Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class uc美容師服務統計
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad
    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Public status As String = ""
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入美容師服務統計...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month

            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "美容師服務統計"
            lblTitle.Text = String.Format("{0}年{1}月 {2}", Yr, Mon, strTitle)
        End If
    End Sub
    Dim PractitionerServices As List(Of practitioner_service)
    Dim RecordService As List(Of sp_Stat_PractitionerServiceResult)
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        Dim is_review As Boolean? = Nothing
        Select Case status
            Case "R"
                is_review = True
            Case "U"
                is_review = False
        End Select

        RecordService = OrderFactory.GetState_PractitionerService(yr, mon, is_review)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        PractitionerServices.Clear()
                        For Each item In RecordService.Select(Function(p) p.service_name).Distinct()
                            PractitionerServices.Add(New practitioner_service With {.service_name = item})
                        Next

                        'PractitionerServices = RecordService.Select(Function(p) p.service_name).Distinct()
                        InitGrid()

                        LoadGrid()
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim dt = BeautyBase.ReportTables.dt美容師服務統計
        dt.Clear()


        Dim practitioner_ids = RecordService.Select(Function(p) p.practitioner_id).Distinct()
        dsPractitioner.Rows.Clear()
        dsPractitioner.Rows.SetCount(practitioner_ids.Count)
        For i As Integer = 0 To practitioner_ids.Count - 1
            Dim practitioner_id As String = practitioner_ids(i)
            Dim detail = RecordService.Where(Function(p) p.practitioner_id = practitioner_id).ToList()
            Dim practitioner_name As String = detail.FirstOrDefault.practitioner_name
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Cells("emp_name").Value = practitioner_name

            Dim total_bonus As Integer = 0
            For Each item In PractitionerServices
                Dim serviceName As String = item.service_name
                Dim bonus = detail.Where(Function(p) p.service_name = serviceName).Sum(Function(p) p.bonus)
                gr.Cells(serviceName).Value = bonus
                total_bonus += bonus
            Next
            gr.Cells("工獎").Value = total_bonus

            If Not detail.Where(Function(p) Not p.is_reviewed).Any Then
                gr.Cells("is_reviewed").Value = True
            Else
                If detail.Where(Function(p) p.is_reviewed).Any Then
                    gr.Cells("is_reviewed").Value = Nothing
                Else
                    gr.Cells("is_reviewed").Value = False
                End If

            End If

            Dim detailList = (From d In detail Select d.execute_date, d.cust_name).Distinct()
            dr.GetChildRows("detail").Clear()
            dr.GetChildRows("detail").SetCount(detailList.Count)
            For j As Integer = 0 To detailList.Count - 1
                Dim service_date = detailList(j).execute_date
                Dim cust_name = detailList(j).cust_name
                Dim grr = gr.ChildBands("detail").Rows(j)
                Dim drr As UltraDataRow = grr.ListObject

                drr.SetCellValue("service_date", service_date.Value.ToString("yyyy年MM月dd日"))

                drr.SetCellValue("cust_name", cust_name)
                total_bonus = 0
                For Each item In PractitionerServices
                    Dim serviceName As String = item.service_name
                    Dim bonus = detail.Where(Function(p) p.service_name = serviceName AndAlso p.execute_date = service_date AndAlso p.cust_name = cust_name).Sum(Function(p) p.bonus)
                    grr.Cells(serviceName).Value = bonus
                    total_bonus += bonus

                    dt.Adddt美容師服務統計Row(practitioner_name, serviceName, bonus, service_date, cust_name)
                Next
                grr.Cells("工獎").Value = total_bonus

                If Not detail.Where(Function(p) p.execute_date = service_date _
                                AndAlso p.cust_name = cust_name _
                                AndAlso Not p.is_reviewed).Any Then
                    grr.Cells("is_reviewed").Value = True
                Else
                    If detail.Where(Function(p) p.execute_date = service_date _
                                AndAlso p.cust_name = cust_name _
                                AndAlso p.is_reviewed).Any Then
                        grr.Cells("is_reviewed").Value = Nothing
                    Else
                        grr.Cells("is_reviewed").Value = False
                    End If

                End If

                Dim detail1 = (From d In detail Where d.cust_name = cust_name And d.execute_date = service_date).ToList()
                drr.GetChildRows("detail1").Clear()
                drr.GetChildRows("detail1").SetCount(detail1.Count)
                For ii As Integer = 0 To detail1.Count - 1
                    Dim grd = grr.ChildBands("detail1").Rows(ii)
                    Dim drd As UltraDataRow = grd.ListObject
                    Dim dc = detail1(ii)
                    drd.SetCellValue("order_num", dc.order_num)
                    drd.SetCellValue("service_name", dc.service_name)
                    drd.SetCellValue("unit", dc.unit)
                    drd.SetCellValue("unit_price", dc.unit_price)
                    drd.SetCellValue("qty", dc.qty)
                    drd.SetCellValue("bonus", dc.bonus)
                    grd.Update()
                Next
            Next
            gr.Update()
        Next
        grdResult.DisplayLayout.Bands(0).Columns("emp_name").SortIndicator = SortIndicator.Ascending
        grdResult.Update()
    End Sub

    Sub InitLoad()
        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        If PractitionerServices Is Nothing Then
            PractitionerServices = Treatment.instance.GetPractitionerServices
        End If
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        InitGrid()
                    End Sub)
    End Sub
    Sub ClearColumns()
        Dim delCols As New List(Of UltraGridColumn)
        For Each col In grdResult.DisplayLayout.Bands(0).Columns
            Select Case col.Key
                Case "emp_name", "detail", "detail1"
                Case Else
                    delCols.Add(col)
            End Select
        Next
        For Each col In delCols
            grdResult.DisplayLayout.Bands(0).Columns.Remove(col)
        Next

        delCols.Clear()
        For Each col In grdResult.DisplayLayout.Bands("detail").Columns
            Select Case col.Key
                Case "cust_name", "service_date", "detail1"
                Case Else
                    delCols.Add(col)
            End Select
        Next
        For Each col In delCols
            grdResult.DisplayLayout.Bands("detail").Columns.Remove(col)
        Next

    End Sub
    Sub InitGrid()
        ClearColumns()

        For Each item In PractitionerServices.OrderBy(Function(p) p.service_name).ToList()
            Dim col As UltraGridColumn = grdResult.DisplayLayout.Bands(0).Columns.Add()
            col.Key = item.service_name
            col.Header.Caption = item.service_name
            col.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
            col.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
            col.DataType = GetType(Integer)
            col.Format = "#,##0"
            col.CellActivation = Activation.NoEdit

            col = grdResult.DisplayLayout.Bands("detail").Columns.Add()
            col.Key = item.service_name
            col.Header.Caption = item.service_name
            col.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
            col.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
            col.DataType = GetType(Integer)
            col.Format = "#,##0"
            col.CellActivation = Activation.NoEdit
        Next

        Dim col1 As UltraGridColumn = grdResult.DisplayLayout.Bands(0).Columns.Add()
        col1.Key = "工獎"
        col1.Header.Caption = "工獎"
        col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
        col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
        col1.DataType = GetType(Integer)
        col1.Format = "#,##0"
        col1.CellActivation = Activation.NoEdit

        col1 = grdResult.DisplayLayout.Bands(0).Columns.Add()
        col1.Key = "is_reviewed"
        col1.Header.Caption = "己審核"
        col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
        col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
        col1.DataType = GetType(Boolean?)
        col1.CellActivation = Activation.NoEdit

        col1 = grdResult.DisplayLayout.Bands("detail").Columns.Add()
        col1.Key = "工獎"
        col1.Header.Caption = "工獎"
        col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
        col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Right
        col1.DataType = GetType(Integer)
        col1.Format = "#,##0"
        col1.CellActivation = Activation.NoEdit

        col1 = grdResult.DisplayLayout.Bands("detail").Columns.Add()
        col1.Key = "is_reviewed"
        col1.Header.Caption = "己審核"
        col1.CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
        col1.Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
        col1.DataType = GetType(Boolean)
        col1.CellActivation = Activation.NoEdit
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
