Imports BeautyBase
Imports System.ComponentModel
Imports BeautyDAL
Public Class NumGenSys
    Const app_code As String = "NumGen"

    Private _num_type As String
    Public Property num_type() As String
        Get
            Return _num_type
        End Get
        Set(ByVal value As String)
            _num_type = value
        End Set
    End Property

    Private Sub AppPermissionSetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        bsNumGen.DataSource = num_gen.GetNumGenList
        For Each item As num_gen In bsNumGen
            item.RecordState = BaseBeauty.enuRecordState.None
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        Next
        cbxNumType.DataSource = bsNumGen
        cbxNumType.DisplayMember = "Description"
        cbxNumType.ValueMember = "num_type"

        BindingControls()

        If Not String.IsNullOrEmpty(num_type) Then
            cbxNumType.SelectedValue = num_type
        End If
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        'Dim propert_names() As String = {"priority_id", "is_enabled"}
        'If propert_names.Contains(e.PropertyName) Then

        'End If
        CType(sender, num_gen).RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Sub BindingControls()
        txtPrefix.DataBindings.Add(New Binding("text", bsNumGen, "prefix"))
        txtNextNum.DataBindings.Add(New Binding("text", bsNumGen, "next_num"))
        txtLength.DataBindings.Add(New Binding("text", bsNumGen, "num_length"))
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                Exit Sub
            End If

            For Each item As num_gen In bsNumGen.DataSource
                If item.RecordState = BaseBeauty.enuRecordState.Modified Then
                    item.prefix = Factory.TrimToString(item.prefix)
                    item.num_format = item.prefix & "".PadLeft(item.num_length - item.prefix.Length, "0")
                End If
            Next
            num_gen.UpdateNumGenList(bsNumGen.DataSource)
            Factory.ShowBalloonTip("更新成功")
        Catch ex As Exception
            Factory.ShowBalloonTip(ex.Message, "更新失敗")
        End Try

    End Sub

    Delegate Sub deleMessage(ByVal message As String, ByVal title As String)
    Event onSendMessage As deleMessage
    Sub SendMessage(ByVal msg As String, ByVal title As String)
        RaiseEvent onSendMessage(msg, title)
    End Sub

    Private Sub txtPrefix_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPrefix.TextChanged
        CType(bsNumGen.Current, num_gen).RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Private Sub txtLength_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLength.TextChanged
        CType(bsNumGen.Current, num_gen).RecordState = BaseBeauty.enuRecordState.Modified
    End Sub
End Class