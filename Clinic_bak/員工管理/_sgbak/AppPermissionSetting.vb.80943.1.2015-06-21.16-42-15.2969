Imports BeautyBase
Imports System.ComponentModel
Imports BeautyDAL
Public Class AppPermissionSetting

    Private Sub AppPermissionSetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        bsPermision.DataSource = AppPermissions.instance.permissions
        For Each item As sys_app_permission In bsPermision
            item.RecordState = BaseBeauty.enuRecordState.None
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        Next
        cbxApps.DataSource = bsPermision
        cbxApps.DisplayMember = "app_name"
        cbxApps.ValueMember = "app_id"

        cbxPriority.DataSource = Emp.GetAllPriorities
        cbxPriority.DisplayMember = "priority_name"
        cbxPriority.ValueMember = "priority_id"
        BindingControls()
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        Dim propert_names() As String = {"priority_id", "is_enabled"}
        If propert_names.Contains(e.PropertyName) Then
            CType(sender, sys_app_permission).RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Sub BindingControls()
        'cbxApps.DataBindings.Add(New Binding("SelectedValue", bsPermision, "app_id"))
        cbxPriority.DataBindings.Add(New Binding("SelectedValue", bsPermision, "priority_id"))
        chkEnable.DataBindings.Add(New Binding("Checked", bsPermision, "is_enabled"))
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            AppPermissions.instance.SaveCurrentStats()
            SendMessage("更新成功", "")
        Catch ex As Exception
            SendMessage(ex.Message, "更新失敗")
        End Try

    End Sub

    Delegate Sub deleMessage(ByVal message As String, ByVal title As String)
    Event onSendMessage As deleMessage
    Sub SendMessage(ByVal msg As String, ByVal title As String)
        RaiseEvent onSendMessage(msg, title)
    End Sub

    Private Sub cbxApps_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxApps.SelectedIndexChanged
        'Dim app As sys_app_permission
        'If cbxApps.Items.Count > 0 Then
        '    app = cbxApps.SelectedItem
        '    cbxPriority.SelectedValue = app.priority_id
        '    chkEnable.Checked = app.is_enabled
        'End If
    End Sub

    Private Sub cbxPriority_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPriority.SelectedIndexChanged
        
    End Sub

    Private Sub chkEnable_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkEnable.CheckedChanged
        'CType(bsPermision.Current, sys_app_permission).is_enabled = chkEnable.Checked
    End Sub
End Class