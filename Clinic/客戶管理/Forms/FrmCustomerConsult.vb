Imports Infragistics.Win.UltraWinToolbars
Imports Infragistics.Win
Imports BeautyDAL

Public Class FrmCustomerConsult

    Private _cust_id As String
    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            _cust_id = value
        End Set
    End Property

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
                Dim frmSheet As New frmCustConsultSheet(custObj)
                If frmSheet.ShowDialog = Windows.Forms.DialogResult.OK Then
                    Dim dr = grdResult.Rows.Band.AddNew
                    dr.Tag = frmSheet.sheet
                    dr.Cells("pkey").Value = frmSheet.sheet.pkey
                    dr.Cells("subject").Value = frmSheet.sheet.subject
                    dr.Cells("comment").Value = frmSheet.sheet.comment
                    dr.Cells("create_date").Value = frmSheet.sheet.create_date
                    dr.Cells("cust_id").Value = frmSheet.sheet.cust_id
                    'SearchSheets()
                    dr.Update()
                End If
            Case "mnuView"
                If grdResult.ActiveRow IsNot Nothing Then
                    Dim pkey As Guid = grdResult.ActiveRow.GetCellValue("pkey")
                    Dim frm As New frmCustConsultSheet(custObj)
                    If frm.ShowExistingSheet(grdResult.ActiveRow.Tag) = Windows.Forms.DialogResult.OK Then
                        grdResult.ActiveRow.Tag = frm.sheet
                        With grdResult.ActiveRow
                            .Cells("subject").Value = frm.sheet.subject
                            .Cells("comment").Value = frm.sheet.comment
                            .Cells("create_date").Value = frm.sheet.create_date
                        End With
                        'SearchSheets()
                        'ReloadSheet(e.Row.ParentRow.Index)
                    End If
                End If
            Case "mnuDelete"
                If grdResult.ActiveRow IsNot Nothing Then
                    Dim pkey As Guid = grdResult.ActiveRow.Cells("pkey").Value
                    Dim subject As String = grdResult.ActiveRow.Cells("subject").Value
                    If MessageBox.Show("你確定移除此記錄?" & vbCrLf & String.Format("[{0}]", subject), "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                        Exit Sub
                    End If
                    Dim rs = BeautyBase.CustFactory.instance.DeleteCustomerConsult(pkey)
                    If rs.IsSuccess Then
                        grdResult.ActiveRow.Delete()
                        BeautyBase.Factory.ShowBalloonTip("懇談記錄已經移除")
                    Else
                        BeautyBase.Factory.ShowBalloonTip(rs.message, "懇談記錄移除失敗")
                    End If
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
        Dim dd As Date = dteDate.Value
        Dim dir As Integer = cbxOperate.Value
        Dim qry = BeautyBase.CustFactory.GetConsultSummary(cust_id, dd, dir)
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim item = qry(i)
            Dim dr = grdResult.Rows(i)
            dr.Tag = item
            With item
                dr.Cells("pkey").Value = .pkey
                dr.Cells("cust_id").Value = .cust_id
                dr.Cells("subject").Value = .subject
                dr.Cells("comment").Value = .comment
                dr.Cells("create_date").Value = .create_date
            End With
            dr.Update()
            ReloadSheet(i)
        Next
        grdResult.EndUpdate()

        If qry.Count = 0 Then
            UltraToolbarsManager1.Tools("mnuView").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If
    End Sub

    Public Sub ShowConsultList(ByVal ord_no As String)
        order_num = ord_no
        InitValues()
        Me.Show(My.Forms.main)
    End Sub

    Sub InitValues()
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
            UltraToolbarsManager1.Tools("mnuView").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuView").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If
    End Sub


    Private _custObj As customer
    Public Property custObj() As customer
        Get
            Return _custObj
        End Get
        Set(ByVal value As customer)
            _custObj = value
        End Set
    End Property

    Public popout As Boolean = False
    Sub InitData()
        If popout Then
            custObj = BeautyBase.CustFactory.instance.GetCustomer(cust_id)
            txtCustNo.Text = cust_id
            txtCustName.Text = custObj.cust_name
        Else
            cbxOperate.Value = -1
            custObj = BeautyBase.CustFactory.instance.GetCustomer(cust_id)
            txtCustNo.Text = cust_id
            txtCustName.Text = custObj.cust_name
        End If
    End Sub
    Private Sub FrmOrderConsult_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitData()
        SearchSheets()
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Dim pkey As Guid = e.Row.GetCellValue("pkey")
        Dim frm As New frmCustConsultSheet(custObj)
        If frm.ShowExistingSheet(e.Row.Tag) = Windows.Forms.DialogResult.OK Then
            grdResult.ActiveRow.Tag = frm.sheet
            With grdResult.ActiveRow
                .Cells("subject").Value = frm.sheet.subject
                .Cells("comment").Value = frm.sheet.comment
                .Cells("create_date").Value = frm.sheet.create_date
            End With
            'SearchSheets()
            'ReloadSheet(e.Row.ParentRow.Index)
        End If

    End Sub

    Sub ReloadSheet(ByVal idx As Integer)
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

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        SearchSheets()
    End Sub

    Private Sub grdResult_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles grdResult.Paint
      
    End Sub

    Private Sub FrmCustomerConsult_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class