Public Class frm醫美師設定比例

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
    Private _group_practitioner As List(Of comm_group_practitioner)
    Public Property group_practitioners() As List(Of comm_group_practitioner)
        Get
            Return _group_practitioner
        End Get
        Set(ByVal value As List(Of comm_group_practitioner))
            _group_practitioner = value
        End Set
    End Property


    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frm共幾組_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboOperator.SelectedIndex = 0
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(txtAmountLevel.Text) Then
            MessageBox.Show("認列金額必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf String.IsNullOrEmpty(txtRatio.Text) Then
            MessageBox.Show("認列比例必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim amountLevel As Integer
        If Not Integer.TryParse(txtAmountLevel.Text, amountLevel) Then
            MessageBox.Show("認列金額必須為整數", "系統提示", MessageBoxButtons.OK)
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
        If group_practitioners.Where(Function(p) p.amount_level = amountLevel _
                                         AndAlso p.operator = stroperator).Any Then
            MessageBox.Show(stroperator & "金額已經存在", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim newRatio As New comm_group_practitioner
        newRatio.pkey_practitioner = Guid.NewGuid
        newRatio.amount_level = amountLevel
        newRatio.ratio = levelRatio
        newRatio.operator = stroperator
        newRatio.RecordState = BaseBeauty.enuRecordState.Inserted
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("新增比例中...")
            bwUpdate.RunWorkerAsync(newRatio)
        End If


    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim newRatio As comm_group_practitioner = e.Argument
        Dim rs = CommFactory.UpdateGroupPractitioner(newRatio)
        rs.Tag = newRatio
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            group_practitioners.Add(rs.Tag)
                            For Each item In group_practitioners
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