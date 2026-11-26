Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL

Public Class FrmOrderConsult
    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property

    Private _ord010 As ord010
    Public Property ordObj() As ord010
        Get
            Return _ord010
        End Get
        Set(ByVal value As ord010)
            _ord010 = value
        End Set
    End Property
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()
            Case "mnuNewConsult"
                Dim frmSheet As New frmConsultSheet(ordObj)
                If frmSheet.ShowDialog = Windows.Forms.DialogResult.OK Then
                    SearchSheets()
                End If
        End Select
    End Sub


    Private _goToNextForm As String = Nothing
    Public Property GoToNextForm() As String
        Get
            Return _goToNextForm
        End Get
        Set(ByVal value As String)
            _goToNextForm = value
        End Set
    End Property

    Public Sub SearchSheets()
        Dim qry = BeautyBase.OrderFactory.GetConsultSummary(order_num)
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim item = qry(i)
            Dim dr = UltraDataSource1.Rows(i)
            With item
                dr.SetCellValue("order_num", .order_num)
                dr.SetCellValue("heal_detail_no", .heal_detail_no)
                dr.SetCellValue("count_consult", .count_consult)
                dr.SetCellValue("master_name", .master_name)
                dr.SetCellValue("item_name", .item_name)
                dr.SetCellValue("detail_name", .detail_name)
            End With
            ReloadSheet(i)
        Next
    End Sub

    Public Sub ShowConsultList(ByVal ord_no As String)
        order_num = ord_no
        InitValues()
        Me.Show(My.Forms.main)
    End Sub

    Sub InitValues()
        txtOrdNo.Value = order_num
        ordObj = BeautyBase.OrderFactory.GetOrderByOrderNum(order_num)
        If ordObj Is Nothing Then
            BeautyBase.Factory.ShowBalloonTip("此訂單編號不存在 [{0}]", order_num)
            Me.Close()
        End If
        txtCustNo.Value = ordObj.cust_id
        txtCustName.Value = ordObj.cust_name
        Me.Text = String.Format("懇談紀錄表查詢 - {0}", ordObj.order_num)
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
        Dim ordno As String = e.Row.Cells("order_num").Value
        Dim detail_no As String = e.Row.Cells("heal_detail_no").Value
        Dim crows = BeautyBase.OrderFactory.GetConsultDetails(ordno, detail_no)
        UltraDataSource1.Rows(e.Row.Index).GetChildRows("ord010_consult").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            e.Row.ChildBands(0).Rows(i).Cells("pkey").Value = crows(i).pkey
            e.Row.ChildBands(0).Rows(i).Cells("heal_detail_no").Value = crows(i).heal_detail_no
            e.Row.ChildBands(0).Rows(i).Cells("create_id").Value = crows(i).create_id
            e.Row.ChildBands(0).Rows(i).Cells("create_name").Value = crows(i).create_name
            e.Row.ChildBands(0).Rows(i).Cells("create_date").Value = crows(i).create_date
            e.Row.ChildBands(0).Rows(i).Cells("consult_content").Value = crows(i).consult_content
        Next

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdResult.AfterRowActivate
        If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuConsult").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub FrmOrderConsult_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SearchSheets()
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.Key = "ord010_consult" Then
            Dim pkey As Guid = e.Row.Cells("pkey").Value

            Dim frm As New frmConsultSheet(ordObj)
            If frm.ShowExistingSheet(pkey) = Windows.Forms.DialogResult.OK Then
                'SearchSheets()
                ReloadSheet(e.Row.ParentRow.Index)
            End If
        End If
    End Sub

    Sub ReloadSheet(ByVal idx As Integer)
        Dim Row = grdResult.Rows(idx)
        Dim ordno As String = Row.Cells("order_num").Value
        Dim detailno As String = Row.Cells("heal_detail_no").Value
        Dim crows = BeautyBase.OrderFactory.GetConsultDetails(ordno, detailno)
        UltraDataSource1.Rows(Row.Index).GetChildRows("ord010_consult").SetCount(crows.Count)
        For i As Integer = 0 To crows.Count - 1
            Row.ChildBands(0).Rows(i).Cells("pkey").Value = crows(i).pkey
            Row.ChildBands(0).Rows(i).Cells("heal_detail_no").Value = crows(i).heal_detail_no
            Row.ChildBands(0).Rows(i).Cells("create_id").Value = crows(i).create_id
            Row.ChildBands(0).Rows(i).Cells("create_name").Value = crows(i).create_name
            Row.ChildBands(0).Rows(i).Cells("create_date").Value = crows(i).create_date
            Row.ChildBands(0).Rows(i).Cells("consult_content").Value = crows(i).consult_content
        Next
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        If e.Rows(0).Band.Key = "ord010_consult" Then
            If MessageBox.Show("你確定要刪除此筆懇談紀錄?", "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                Dim pkey As Guid = e.Rows(0).Cells("pkey").Value
                Dim rs As BeautyBase.ReturnStatus = BeautyBase.OrderFactory.DeleteConsultSheet(pkey)
                If rs.IsSuccess Then
                    SearchSheets()
                    BeautyBase.Factory.ShowBalloonTip("刪除懇談紀錄成功")
                Else
                    BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除懇談紀錄失敗")
                End If
            End If
        End If
        e.Cancel = True
    End Sub
End Class