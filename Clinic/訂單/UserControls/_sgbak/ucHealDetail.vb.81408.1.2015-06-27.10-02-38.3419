Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel

Public Class ucHealDetail
    Delegate Sub deleSendMessage(ByVal msg As String, ByVal title As String)
    Event OnSendMessage As deleSendMessage
    Const app_code As String = "CurePrice"

    Sub SendMessage(ByVal msg As String, ByVal title As String)
        RaiseEvent OnSendMessage(msg, title)
    End Sub

    Private _CurrentFormMode As BeautyBase.Factory.enuFormMode
    Public Property CurrentFormMode() As BeautyBase.Factory.enuFormMode
        Get
            Return _CurrentFormMode
        End Get
        Set(ByVal value As BeautyBase.Factory.enuFormMode)
            _CurrentFormMode = value
        End Set
    End Property

    Dim _HealDetailObject As heal_detail
    Public Property HealDetailObject() As BeautyDAL.heal_detail
        Get
            Return _HealDetailObject
        End Get
        Set(ByVal value As BeautyDAL.heal_detail)
            _HealDetailObject = value
        End Set
    End Property

    Private Sub ucHealItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If CurrentFormMode = Factory.enuFormMode.Edit Then
            txtHealItemNo.Enabled = False
            txtHealDetailNo.Enabled = False

            BindingControls()
        ElseIf CurrentFormMode = Factory.enuFormMode.Insert Then
            txtHealItemNo.Enabled = False
            txtHealDetailNo.Enabled = True
        End If
        AddHandler CType(HealDetailObject, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
    End Sub

    Sub BindingControls()
        txtHealItemNo.DataBindings.Add(New Binding("text", HealDetailObject, "heal_item_no"))
        txtHealDetailNo.DataBindings.Add(New Binding("text", HealDetailObject, "heal_detail_no"))
        txtItemName.DataBindings.Add(New Binding("text", HealDetailObject, "detail_name"))
        txtQty.DataBindings.Add(New Binding("text", HealDetailObject, "qty_str"))
        txtFee.DataBindings.Add(New Binding("text", HealDetailObject, "fee_str"))
        txtBonus.DataBindings.Add(New Binding("text", HealDetailObject, "bonus_str"))
        txtDescription.DataBindings.Add(New Binding("text", HealDetailObject, "description"))
        txtInstruction.DataBindings.Add(New Binding("text", HealDetailObject, "instruction"))
        txtPackPrice.DataBindings.Add("text", HealDetailObject, "pack_price", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        txtPackQty.DataBindings.Add("text", HealDetailObject, "pack_qty", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        txtUnitPrice.DataBindings.Add("text", HealDetailObject, "unit_price", True, DataSourceUpdateMode.OnPropertyChanged, 0)
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        btnUpdate.Enabled = True
        HealDetailObject.RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Private Sub txtQty_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQty.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.qty = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.qty = retVal
            End If
        End If

    End Sub

    Private Sub txtFee_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFee.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.qty = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.qty = retVal
            End If
        End If
    End Sub

    Private Sub txtBonus_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBonus.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.qty = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.qty = retVal
            End If
        End If
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        Try
            If HealDetailObject.volume.HasValue Then
                If HealDetailObject.volume = 0 Then
                    HealDetailObject = Nothing
                End If
            End If
            Treatment.instance.UpdateHealDetail(HealDetailObject)
            btnUpdate.Enabled = False
            SendMessage("更新完成", "")
            HealDetailObject.RecordState = BaseBeauty.enuRecordState.None
        Catch ex As Exception
            SendMessage(ex.Message, "更新失敗")
        End Try
    End Sub

    Private Sub txtUnitPrice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUnitPrice.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.unit_price = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.unit_price = retVal
            End If
        End If
    End Sub

    Private Sub txtPackPrice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPackPrice.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.pack_price = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.pack_price = retVal
            End If
        End If
    End Sub

    Private Sub txtPackQty_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPackQty.TextChanged
        Dim retVal As Integer
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            HealDetailObject.pack_qty = Nothing
        Else
            If Integer.TryParse(CType(sender, TextBox).Text, retVal) Then
                HealDetailObject.pack_qty = retVal
            End If
        End If
    End Sub

    Private Sub txtDescription_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.TextChanged
        If HealDetailObject IsNot Nothing Then
            HealDetailObject.description = txtDescription.Text
        End If
    End Sub

    Private Sub txtInstruction_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInstruction.TextChanged
        If HealDetailObject IsNot Nothing Then
            HealDetailObject.instruction = txtInstruction.Text
        End If
    End Sub
End Class
