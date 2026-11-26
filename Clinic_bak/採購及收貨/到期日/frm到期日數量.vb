Imports Infragistics.Win.UltraWinEditors

Public Class frm到期日數量

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private _QtyBalance As Integer
    Public Property QtyBalance() As Integer
        Get
            Return _QtyBalance
        End Get
        Set(ByVal value As Integer)
            _QtyBalance = value
        End Set
    End Property

    Private _rec_item_expired As rec010_item_expired
    Public Property RecItemExpired() As rec010_item_expired
        Get
            Return _rec_item_expired
        End Get
        Set(ByVal value As rec010_item_expired)
            _rec_item_expired = value
        End Set
    End Property

    Private _expired_list As List(Of rec010_item_expired)
    Public Property ExpiredList() As List(Of rec010_item_expired)
        Get
            Return _expired_list
        End Get
        Set(ByVal value As List(Of rec010_item_expired))
            _expired_list = value
        End Set
    End Property

    Sub AddItem()
        Dim svrDate = Factory.ServerDateTime

        Dim intYear As Integer
        Dim intMonth As Integer
        Dim intQty As Integer
        If (txtYear.Text & "").Length <> 4 Then
            MessageBox.Show("有效期(年)必須為4位數(西元年)", "提示", MessageBoxButtons.OK)
            txtYear.Focus()
            txtYear.SelectAll()
            Exit Sub
        ElseIf Not Integer.TryParse(txtYear.Text, intYear) Then
            MessageBox.Show("有效期(年)必須為數值", "提示", MessageBoxButtons.OK)
            txtYear.Focus()
            txtYear.SelectAll()
            Exit Sub
        End If

        If intYear < svrDate.Year Then
            MessageBox.Show(String.Format("有效期(年)必須 >= {0}", intYear), "提示", MessageBoxButtons.OK)
            txtYear.Focus()
            txtYear.SelectAll()
            Exit Sub
        End If
        If Not Integer.TryParse(txtMonth.Text, intMonth) Then
            MessageBox.Show("有效期(月)必須為數值", "提示", MessageBoxButtons.OK)
            txtMonth.Focus()
            txtMonth.SelectAll()
            Exit Sub
        ElseIf intMonth < 0 OrElse intMonth > 12 Then
            MessageBox.Show("有效期(月)必須介於 1- 12 月 之間", "提示", MessageBoxButtons.OK)
            txtMonth.Focus()
            txtMonth.SelectAll()
            Exit Sub
        End If

        If intYear = svrDate.Year AndAlso intMonth < svrDate.Month Then
            MessageBox.Show(String.Format("有效期(月)必須 >= {0}", svrDate.Month), "提示", MessageBoxButtons.OK)
            txtMonth.Focus()
            txtMonth.SelectAll()
            Exit Sub
        End If

        If ExpiredList.Where(Function(p) p.yr = intYear AndAlso p.mon = intMonth).Any Then
            MessageBox.Show(String.Format("相同有效期[{0}/{1}] 的有效期已經存在", intYear, intMonth) & vbCrLf & vbCrLf & "不可重覆!!", "警告", MessageBoxButtons.OK)
            txtMonth.Focus()
            txtMonth.SelectAll()
            Exit Sub
        End If

        If Not Integer.TryParse(txtQty.Text, intQty) Then
            MessageBox.Show("分配的數量必須為數值", "提示", MessageBoxButtons.OK)
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If
        If intQty <= 0 Then
            MessageBox.Show("分配的數量必須至少大於 0", "提示", MessageBoxButtons.OK)
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        ElseIf intQty > QtyBalance Then
            MessageBox.Show("分配的數量已超過收貨的數量", "提示", MessageBoxButtons.OK)
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If

        RecItemExpired = New rec010_item_expired
        RecItemExpired.yr = intYear
        RecItemExpired.mon = intMonth
        RecItemExpired.qty = intQty
        RecItemExpired.pkey = Guid.NewGuid
        RecItemExpired.RecordState = BaseBeauty.enuRecordState.Inserted

        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "新增"
                AddItem()
            Case "取消"
                Me.DialogResult = CanEnableIme
        End Select
    End Sub

    Private Sub frm到期日數量_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim svrDate = Factory.ServerDateTime
        txtYear.Text = svrDate.Year
        txtMonth.Text = svrDate.Month
        txtQty.Text = 1
    End Sub

    Private Sub txtYear_GotFocus(sender As Object, e As EventArgs) Handles txtYear.GotFocus, txtMonth.GotFocus, txtQty.GotFocus
        CType(sender, UltraTextEditor).SelectAll()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        AddItem()
    End Sub

    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown, txtYear.KeyDown, txtMonth.KeyDown
        If e.KeyCode = Keys.Enter Then
            AddItem()
        End If
    End Sub
End Class