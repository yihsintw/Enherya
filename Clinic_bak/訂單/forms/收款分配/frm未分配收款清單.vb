Public Class frm未分配收款清單
    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private _UnShared As List(Of ord010_payment)
    Public Property UnShared() As List(Of ord010_payment)
        Get
            Return _UnShared
        End Get
        Set(ByVal value As List(Of ord010_payment))
            _UnShared = value
        End Set
    End Property

    Private _Yr As Integer?
    Public Property Yr() As Integer?
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer?)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer?
    Public Property Mon() As Integer?
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer?)
            _Mon = value
        End Set
    End Property

    Private Sub frm未分配收款_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnFind.PerformClick()
    End Sub

    Private _CheckCurrentUser As Boolean = True
    Public Property CheckCurrentUser() As Boolean
        Get
            Return _CheckCurrentUser
        End Get
        Set(ByVal value As Boolean)
            _CheckCurrentUser = value
        End Set
    End Property

    Sub InitLoad()
        CheckCurrentUser = chkCurrentUser.Checked
        If Not bwLoad.IsBusy Then
            If rbnCurrent.Checked Then
                Dim SvrDate = Factory.ServerDateTime
                Yr = SvrDate.Year
                Mon = SvrDate.Month
            Else
                Yr = Nothing
                Mon = Nothing
            End If
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        If Not CheckCurrentUser Then
            emp_id = Nothing
        End If
        UnShared = OrderFactory.Get未分配收款(Yr, Mon, emp_id)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            BackToMain()
                        End Sub)
        Else
            BackToMain()
        End If
    End Sub

    Sub BackToMain()
        pb.Hide()
        dsResult.Rows.Clear()
        dsResult.Rows.SetCount(UnShared.Count)
        For Each gr In grdResult.Rows
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = UnShared(gr.Index)
            dr.Tag = UnShared(gr.Index)
            With UnShared(gr.Index)
                dr.SetCellValue("create_date", .create_date.Value.ToString("yyyy年MM月dd日"))
                dr.SetCellValue("order_num", .order_num)
                dr.SetCellValue("cust_name", .cust_name)
                dr.SetCellValue("payment_type", .payment_descr)
                dr.SetCellValue("amount", .amount)
            End With


            gr.Update()
        Next
        grdResult.DisplayLayout.SortedBands(0).Columns("create_date").SortIndicator = SortIndicator.Descending

        Dim recCount As Integer = UnShared.Where(Function(p) p.amount > 0).ToList.Count
        Dim returnCount As Integer = UnShared.Where(Function(p) p.amount < 0).ToList.Count
        lblRecCount.Text = String.Format("={0}", recCount)
        lblReturnCount.Text = String.Format("={0}", returnCount)
    End Sub

    Private Sub btnRec_Click(sender As Object, e As EventArgs)
        Dim lst = UnShared.Where(Function(p) p.amount > 0).ToList
        If lst.Count = 0 Then
            MessageBox.Show("無未分配收款", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        For Each item In lst
            Dim order_num = item.order_num
            Dim rs = OrderFactory.補足未分配收款(order_num)
            If rs.IsSuccess = False Then
                MessageBox.Show(rs.message, "更新錯誤", MessageBoxButtons.OK)
                Exit Sub
            End If
        Next
        Factory.ShowBalloonTip("更新成功")
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs)
        Dim lst = UnShared.Where(Function(p) p.amount < 0).ToList
        If lst.Count = 0 Then
            MessageBox.Show("無未分配退款", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        For Each item In lst
            Dim order_num = item.order_num
            Dim rs = OrderFactory.補足未分配收款(order_num)
            If rs.IsSuccess = False Then
                MessageBox.Show(rs.message, "更新錯誤", MessageBoxButtons.OK)
                Exit Sub
            End If
        Next
        Factory.ShowBalloonTip("更新成功")
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        InitLoad()
    End Sub

    Private Sub grdResult_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        Dim dc As ord010_payment = e.Row.Tag
        order_num = dc.order_num
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub rbnPrevious_CheckedChanged(sender As Object, e As EventArgs) Handles rbnPrevious.CheckedChanged
        'If rbnPrevious.Checked Then
        '    btnFind.PerformClick()
        'End If
    End Sub

    Private Sub rbnCurrent_CheckedChanged(sender As Object, e As EventArgs) Handles rbnCurrent.CheckedChanged
        'If rbnCurrent.Checked Then
        '    btnFind.PerformClick()
        'End If
    End Sub
End Class