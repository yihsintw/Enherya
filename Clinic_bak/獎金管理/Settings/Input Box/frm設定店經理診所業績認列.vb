Public Class frm設定店經理診所業績認列

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
    Private _group_managers As List(Of comm_group_manager)
    Public Property group_managers() As List(Of comm_group_manager)
        Get
            Return _group_managers
        End Get
        Set(ByVal value As List(Of comm_group_manager))
            _group_managers = value
        End Set
    End Property


    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frm共幾組_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboOperator.SelectedIndex = 0
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(txtAmountLevel.Text) Then
            MessageBox.Show("診所業績未達金額必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(txtRatio.Text) Then
            MessageBox.Show("獎金比例必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim amountLevel As Integer
        If Not Integer.TryParse(txtAmountLevel.Text, amountLevel) Then
            MessageBox.Show("未達認列金額必須為整數", "系統提示", MessageBoxButtons.OK)
            Exit Sub
            Exit Sub
        End If
        Dim levelRatio As Double
        If Not Double.TryParse(txtRatio.Text, levelRatio) Then
            MessageBox.Show("認列比率需為數值", "系統提示", MessageBoxButtons.OK)
            Exit Sub
            Exit Sub
        End If
        Dim preset_amount As Double
        If Not Double.TryParse(txtPresetAmount.Text, preset_amount) Then
            MessageBox.Show("前置獎金金額必須為數值", "系統提示", MessageBoxButtons.OK)
            Exit Sub
            Exit Sub
        End If
        Dim stroperator = cboOperator.Value
        If group_managers.Where(Function(p) p.amount_level = amountLevel AndAlso p.operator = stroperator).Any Then
            MessageBox.Show("診所業績未達金額已經存在", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim newRatio As New comm_group_manager
        newRatio.pkey_manager = Guid.NewGuid
        newRatio.amount_level = amountLevel
        newRatio.operator = cboOperator.Value
        newRatio.ratio = levelRatio
        newRatio.preset_amount = preset_amount
        newRatio.RecordState = BaseBeauty.enuRecordState.Inserted
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("新增診所業績認列比例中...")
            bwUpdate.RunWorkerAsync(newRatio)
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim newRatio As comm_group_manager = e.Argument
        Dim rs = CommFactory.UpdateGroupManager(newRatio)
        rs.Tag = newRatio
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            group_managers.Add(rs.Tag)
                            For Each item In group_managers
                                item.RecordState = BaseBeauty.enuRecordState.None
                            Next
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "新增失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class