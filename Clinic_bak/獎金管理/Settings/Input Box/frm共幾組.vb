Public Class frm共幾組
    Public group_numbers As List(Of comm_group_number)
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frm共幾組_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim max_num = group_numbers.Max(Function(p) p.group_num)
        txtNumber.Value = max_num + 1
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim retVal As Integer = txtNumber.Value
        If group_numbers.Where(Function(p) p.group_num = retVal).Any Then
            MessageBox.Show("組別已經存在", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim newGroup As New comm_group_number
        newGroup.group_num = retVal
        newGroup.create_user = CurrentUser.instance.LoginInfo.emp_name
        newGroup.create_date = DateTime.Now
        newGroup.RecordState = BaseBeauty.enuRecordState.Inserted
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("新增組別中...")
            bwUpdate.RunWorkerAsync(newGroup)
        End If


    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim newGroup = e.Argument
        Dim rs = CommFactory.UpdateGroupNumber(newGroup)
        rs.Tag = newGroup
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            group_numbers.Add(rs.Tag)
                            For Each item In group_numbers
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