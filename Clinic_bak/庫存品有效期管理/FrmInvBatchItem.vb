Imports System.ComponentModel

Public Class FrmInvBatchItem
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim strProdNo As String = txtProdNo.Text
        If String.IsNullOrEmpty(strProdNo) Then
            MessageBox.Show("必須先選取產品編號", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        ProdNo = strProdNo
        LoadBatchItemsByProdNo()
    End Sub

    Public Property ProdNo As String
    Private Sub btnProdList_Click(sender As Object, e As EventArgs) Handles btnProdList.Click
        Dim frm As New Selectors.frmSelectProdItems()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Prod = frm.prodItem
            txtProdNo.Text = prod.prod_no
            lblProdName.Text = prod.prod_name
            txtProdNo.Tag = Prod
            btnSearch.PerformClick()
        End If
    End Sub

    Public Property Prod As prod010

    Private Sub FrmInvBatchItem_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub

    Private Sub FrmInvBatchItem_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb = Nothing
        bwSearch = Nothing
    End Sub

    Sub InitialLoad()
        If Not bwSearch.IsBusy Then
            pb.ShowLoadingBar()
            bwSearch.RunWorkerAsync()
        End If
    End Sub

    Public Property BatchItems As List(Of InvBatchItem)
    Private Sub bwSearch_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwSearch.DoWork
        BatchItems = InvFactory.instance.GetInvBatchItem()

    End Sub

    Private Sub bwSearch_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSearch.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadBatchItems()
                        If Not String.IsNullOrEmpty(ProdNo) Then
                            LoadBatchItemsByProdNo()
                        End If
                    End Sub)
    End Sub

    Sub LoadBatchItems()
        dsAllBatchItems.Rows.Clear()
        dsAllBatchItems.Rows.SetCount(BatchItems.Count)
        Dim lst = BatchItems.OrderBy(Function(p) p.BatchNo).OrderBy(Function(p) p.ProdNo).ToList
        For i As Integer = 0 To BatchItems.Count - 1
            Dim dc As InvBatchItem = lst(i)
            Dim gr = grdAllBatchItem.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("ProdNo", dc.ProdNo)
            dr.SetCellValue("ProdName", dc.ProdName)
            dr.SetCellValue("BatchNo", dc.BatchNo)
            dr.SetCellValue("ExpirationDate", dc.ExpirationDate.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("Qty", dc.Qty)
            gr.Update()
        Next

    End Sub


    Sub LoadBatchItemsByProdNo()
        If BatchItems Is Nothing Then
            BatchItems = New List(Of InvBatchItem)
        End If
        Dim lst = BatchItems.Where(Function(p) p.ProdNo = ProdNo).OrderBy(Function(p) p.BatchNo).ToList()
        lblTotalBatches.Text = String.Format("{0}區", lst.Count)
        Dim totalQty = lst.Sum(Function(p) p.Qty)
        lblTotalQty.Text = String.Format("庫存量({0})", totalQty)
        dsBatchItems.Rows.Clear()
        dsBatchItems.Rows.SetCount(lst.Count)

        For i As Integer = 0 To lst.Count - 1
            Dim dc As InvBatchItem = lst(i)
            Dim gr = grdBatchItem.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("BatchNo", dc.BatchNo)
            dr.SetCellValue("ExpirationDate", dc.ExpirationDate.ToString("yyyy年MM月dd日"))
            dr.SetCellValue("Qty", dc.Qty)
            gr.Cells("EditQty").Value = dc.Qty
            gr.Cells("ChangeExpDate").Value = dc.ExpirationDate.ToString("yyyy/MM/dd")
            gr.Cells("MoveSlot").Value = dc.BatchNo
            gr.Update()
        Next
        btnNewBatchNo.Enabled = True
    End Sub

    Private Sub btnNewBatchNo_Click(sender As Object, e As EventArgs) Handles btnNewBatchNo.Click
        If BatchItems Is Nothing Then
            BatchItems = New List(Of InvBatchItem)
        End If

        Dim newBatchNo As String
        Dim dc As prod010 = txtProdNo.Tag
        Dim strProdNo As String = dc.prod_no
        Dim strProdName As String = dc.prod_name

        Dim lastBatch = BatchItems.Where(Function(p) p.ProdNo = strProdNo).OrderByDescending(Function(p) p.BatchNo).FirstOrDefault
        If lastBatch IsNot Nothing Then
            Dim batchNo = lastBatch.BatchNo
            Dim keyCode = Asc(batchNo)
            newBatchNo = Chr(keyCode + 1)
        Else
            newBatchNo = "A"
        End If


        Dim newBatch As New InvBatchItem
        Dim svrDate = Factory.ServerDateTime
        newBatch.BatchNo = newBatchNo
        newBatch.ProdName = strProdName
        newBatch.ProdNo = strProdNo
        newBatch.CreateUser = CurrentUser.instance.LoginInfo.emp_name
        newBatch.CreateDate = svrDate

        Dim frm As New FrmInvBatch
        frm.NewBatch = newBatch
        frm.BatchItems = BatchItems
        If frm.ShowDialog(Me) = DialogResult.OK Then
            BatchItems.Add(newBatch)
            LoadBatchItemsByProdNo()
            LoadBatchItems()
        End If
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub lblTotalBatches_Click(sender As Object, e As EventArgs) Handles lblTotalBatches.Click

    End Sub

    Private Sub grdBatchItem_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdBatchItem.ClickCellButton
        Dim dc As InvBatchItem = e.Cell.Row.Tag
        Dim prodNo As String = dc.ProdNo
        Dim batchNo As String = dc.BatchNo
        Select Case e.Cell.Column.Key
            Case "EditQty"
                'e.Cell.
                Dim frm As New FrmInvBatchItemEditQty()
                frm.BatchItem = e.Cell.Row.Tag
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    dc.Qty = frm.NewQty
                    e.Cell.Value = frm.NewQty
                    e.Cell.Row.Cells("Qty").Value = frm.NewQty

                    LoadBatchItems()
                End If
            Case "ChangeExpDate"
                Dim frm As New FrmInvBatchItemChangeExpDate()
                frm.BatchItem = e.Cell.Row.Tag
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    dc.ExpirationDate = frm.NewExpDate
                    e.Cell.Value = frm.NewExpDate.Value.ToString("yyyy/MM/dd")
                    e.Cell.Row.Cells("ExpirationDate").Value = frm.NewExpDate.Value.ToString("yyyy年MM月dd日")
                    LoadBatchItems()
                End If
            Case "MoveSlot"
                Dim frm As New FrmInvBatchItemMoveSlot()
                frm.BatchItem = e.Cell.Row.Tag
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    InitialLoad()
                End If
        End Select
    End Sub

    Private Sub grdBatchItem_Paint(sender As Object, e As PaintEventArgs) Handles grdBatchItem.Paint
        If BatchItems IsNot Nothing Then
            Dim lst = BatchItems.Where(Function(p) p.ProdNo = ProdNo).OrderBy(Function(p) p.BatchNo).ToList()
            lblTotalBatches.Text = String.Format("{0}區", lst.Count)
            Dim totalQty = lst.Sum(Function(p) p.Qty)
            lblTotalQty.Text = String.Format("庫存量({0})", totalQty)
        End If

    End Sub

    Private Sub grdAllBatchItem_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdAllBatchItem.DoubleClickRow
        Dim dc As InvBatchItem = e.Row.Tag
        Dim prodNo = dc.ProdNo
        Dim prodName = dc.ProdName
        txtProdNo.Text = prodNo
        Prod = New prod010 With {.prod_no = prodNo, .prod_name = prodName}
        txtProdNo.Tag = Prod
        lblProdName.Text = prodName
        btnSearch.PerformClick()
    End Sub


End Class