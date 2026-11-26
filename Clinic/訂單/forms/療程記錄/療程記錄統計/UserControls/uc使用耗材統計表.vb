Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Public Class uc使用耗材統計表
    Public uYearMonth As ucYearMonth
    Public cboStatus As UltraComboEditor
    Public btnPrint As Infragistics.Win.UltraWinToolbars.ToolBase

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub uc護理師跟診統計_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Yr As Integer
    Public Mon As Integer
    Dim status As String = ""
    Dim ProdList As List(Of sp_Stat_ProdResult)
    Public Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("載入使用耗材統計表...")
            Yr = uYearMonth.Year
            Mon = uYearMonth.Month

            status = cboStatus.Value
            bwLoad.RunWorkerAsync()

            Dim strTitle As String = "使用耗材統計表"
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

        ProdList = OrderFactory.GetState_Prod(yr, mon, is_review)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim dt = BeautyBase.ReportTables.dt使用耗材統計表
        dt.Rows.Clear()

        Dim lst = ProdList

        Dim summ = (From p In lst Select p.prod_name, p.prod_unit).Distinct
        dsProd.Rows.Clear()
        dsProd.Rows.SetCount(summ.Count)
        For i As Integer = 0 To summ.Count - 1
            Dim prod_name As String = summ(i).prod_name
            Dim prod_unit As String = summ(i).prod_unit
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim detail = lst.Where(Function(p) p.prod_name = prod_name AndAlso p.prod_unit = prod_unit).ToList
            Dim total_qty = detail.Sum(Function(p) p.qty)
            Dim total_cost = detail.Sum(Function(p) p.cost)

            dr.SetCellValue("prod_name", prod_name)
            dr.SetCellValue("prod_unit", prod_unit)
            dr.SetCellValue("qty", total_qty)
            dr.SetCellValue("cost", total_cost)

            If Not detail.Where(Function(p) Not p.is_reviewed).Any Then
                dr.SetCellValue("is_reviewed", True)
            Else
                If Not detail.Where(Function(p) p.is_reviewed).Any Then
                    dr.SetCellValue("is_reviewed", False)
                End If
            End If
            dr.GetChildRows("detail").Clear()
            dr.GetChildRows("detail").SetCount(detail.Count)
            For j As Integer = 0 To detail.Count - 1
                Dim dc As sp_Stat_ProdResult = detail(j)
                Dim grr = gr.ChildBands("detail").Rows(j)
                Dim drr As UltraDataRow = grr.ListObject
                drr.SetCellValue("execute_date", dc.execute_date.Value.ToString("yyyy年MM月dd日"))
                drr.SetCellValue("cust_name", dc.cust_name)
                drr.SetCellValue("order_num", dc.order_num)
                drr.SetCellValue("qty", dc.qty)
                drr.SetCellValue("cost", dc.cost)
                drr.SetCellValue("is_reviewed", dc.is_reviewed)
                grr.Update()
            Next
            gr.Update()

            dt.Adddt使用耗材統計表Row(prod_name, prod_unit, total_qty, total_cost)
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
