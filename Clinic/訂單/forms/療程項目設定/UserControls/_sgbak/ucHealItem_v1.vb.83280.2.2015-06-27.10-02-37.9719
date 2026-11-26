Imports BeautyBase
Imports BeautyDAL
Imports System.IO
Imports System.ComponentModel

Public Class ucHealItem_v1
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

    Private _HealMasterObject As heal_master
    Public Property HealMasterObject() As heal_master
        Get
            Return _HealMasterObject
        End Get
        Set(ByVal value As heal_master)
            _HealMasterObject = value
        End Set
    End Property

    Private _HealItemObject As BeautyDAL.heal_item
    Public Property HealItemObject() As BeautyDAL.heal_item
        Get
            Return _HealItemObject
        End Get
        Set(ByVal value As BeautyDAL.heal_item)
            _HealItemObject = value
        End Set
    End Property

    Sub InitLoad()
        Dim qry = LookupFactory.GetTherapyClass()
        cbxTherapyClass.DataSource = qry
        cbxTherapyClass.DisplayMember = "descr"
        cbxTherapyClass.ValueMember = "code"
    End Sub

    Private Sub ucHealItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        If CurrentFormMode = BeautyBase.Factory.enuFormMode.Edit Then
            BindingControls()
            btnUpdate.Text = "更新目前資料"
        ElseIf CurrentFormMode = Factory.enuFormMode.Insert Then
            btnUpdate.Text = "新增目前資料"
        End If
        AddHandler CType(HealItemObject, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        txtItemName.Focus()
    End Sub

    Sub BindingControls()
        lblHealMaster.DataBindings.Add(New Binding("text", HealMasterObject, "full_name", True, DataSourceUpdateMode.OnPropertyChanged))
        lblHealItemNo.DataBindings.Add(New Binding("text", HealItemObject, "heal_item_no", True, DataSourceUpdateMode.OnPropertyChanged))
        txtItemName.DataBindings.Add(New Binding("text", HealItemObject, "item_name", True, DataSourceUpdateMode.OnPropertyChanged))
        txtDescription.DataBindings.Add(New Binding("text", HealItemObject, "description", True, DataSourceUpdateMode.OnPropertyChanged))
        txtInstruction.DataBindings.Add(New Binding("text", HealItemObject, "instruction", True, DataSourceUpdateMode.OnPropertyChanged))

        pbxItem.DataBindings.Add("img_id", HealItemObject, "img_id")
        cbxTherapyClass.DataBindings.Add("value", HealItemObject, "therapy_class")
        chkDelete.DataBindings.Add("Checked", HealItemObject, "is_deleted", True, DataSourceUpdateMode.OnPropertyChanged, False)
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        btnUpdate.Enabled = True
    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub

    'Private Sub pbxItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If Not String.IsNullOrEmpty(HealItemObject.img_id) Then
    '        Dim frmAddImg As New ImageRepository.AddImage
    '        frmAddImg.ImageObj = ImageRepository.ImageFactory.GetImageByID(HealItemObject.img_id)
    '        If frmAddImg.ShowDialog = Windows.Forms.DialogResult.OK Then
    '            HealItemObject.img_id = frmAddImg.ImageObj.img_id
    '            pbxItem.Image = Image.FromStream(New MemoryStream(frmAddImg.ImageObj.image_content.ToArray()))

    '        End If
    '    End If
    'End Sub

    'Private Sub btnUploadImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim addImg As New ImageRepository.AddImage
    '    Dim imgObj As image_repository = ImageRepository.ImageFactory.ImportImageWidthDialog
    '    If imgObj IsNot Nothing Then
    '        addImg.ImageObj = imgObj
    '        If addImg.ShowDialog = Windows.Forms.DialogResult.OK Then
    '            HealItemObject.img_id = addImg.ImageObj.img_id
    '            pbxItem.Image = Image.FromStream(New MemoryStream(addImg.ImageObj.image_content.ToArray()))
    '        End If
    '    End If
    'End Sub

    Event OnExecuteCompleted(ByVal sender As Object, ByVal healType As String, ByVal executeType As String)

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        Try
            'If String.IsNullOrEmpty(HealItemObject.therapy_class) Then
            '    SendMessage("項目歸類不可空白", "更新提示")
            '    Exit Sub
            'End If
            Treatment.instance.UpdateHealItem(HealItemObject)
            btnUpdate.Enabled = False
            SendMessage("更新完成", "")
            HealItemObject.RecordState = BaseBeauty.enuRecordState.None
            RaiseEvent OnExecuteCompleted(HealItemObject, "item", "Update")
        Catch ex As Exception
            SendMessage(ex.Message, "更新失敗")
        End Try

    End Sub

    Dim pbxItem As New ucImageViewer With {.Name = "pbxItem"}
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        AddHandler pbxItem.OnImageChanged, AddressOf OnImageChanged
        pbxItem.Dock = DockStyle.Fill
        pnlPhoto.Controls.Add(pbxItem)
    End Sub

    Sub OnImageChanged(ByVal img_id As String)
        HealItemObject.img_id = img_id
    End Sub

    Private Sub cbxTherapyClass_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxTherapyClass.ValueChanged
        HealItemObject.therapy_class = cbxTherapyClass.Value
    End Sub

    Private Sub txtDescription_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.TextChanged
        If HealItemObject IsNot Nothing Then
            HealItemObject.description = txtDescription.Text
        End If
    End Sub

    Private Sub txtInstruction_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInstruction.TextChanged
        If HealItemObject IsNot Nothing Then
            HealItemObject.instruction = txtInstruction.Text
        End If
    End Sub
End Class
