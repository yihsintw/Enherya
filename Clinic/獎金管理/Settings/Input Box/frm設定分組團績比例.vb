Public Class frm設定分組團績比例

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
    Public group_num As Integer
    Private _group_number_ratios As List(Of comm_group_number_ratio)
    Public Property group_number_ratios() As List(Of comm_group_number_ratio)
        Get
            Return _group_number_ratios
        End Get
        Set(ByVal value As List(Of comm_group_number_ratio))
            _group_number_ratios = value
        End Set
    End Property


    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frm共幾組_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboOperator.SelectedIndex = 0
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(txtAmountLevel.Text) Then
            MessageBox.Show("未達認列金額必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(txtRatio.Text) Then
            MessageBox.Show("認列比例必須填寫", "系統提示", MessageBoxButtons.OK)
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

        Dim stroperator = cboOperator.Value
        If group_number_ratios.Where(Function(p) p.group_num = group_num _
                                         AndAlso p.amount_level = amountLevel _
                                         AndAlso p.operator = stroperator).Any Then
            MessageBox.Show("未達金額已經存在", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim newRatio As New comm_group_number_ratio
        newRatio.pkey_ratio = Guid.NewGuid
        newRatio.group_num = group_num
        newRatio.amount_level = amountLevel
        newRatio.ratio = levelRatio
        newRatio.operator = stroperator
        newRatio.RecordState = BaseBeauty.enuRecordState.Inserted
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("新增組別中...")
            bwUpdate.RunWorkerAsync(newRatio)
        End If


    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim newRatio As comm_group_number_ratio = e.Argument
        Dim rs = CommFactory.UpdateGroupNumberRatio(newRatio)
        rs.Tag = newRatio
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            group_number_ratios.Add(rs.Tag)
                            For Each item In group_number_ratios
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