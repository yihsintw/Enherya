Imports BeautyDAL
Imports BeautyBase
Imports System.IO
Imports System.ComponentModel

Public Class ucHealMaster_v1
    Delegate Sub deleSendMessage(ByVal msg As String, ByVal title As String)
    Event OnSendMessage As deleSendMessage
    Delegate Sub deleCompleted(ByVal sender As Object, ByVal healType As String, ByVal executeType As String)
    Event OnExecuteCompleted As deleCompleted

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

    Private _is_data_dirty As Boolean
    Public Property isDataDirty() As Boolean
        Get
            Return _is_data_dirty
        End Get
        Set(ByVal value As Boolean)
            _is_data_dirty = value
        End Set
    End Property

    Private _heal_master As BeautyDAL.heal_master
    Public Property HealMasterObject() As BeautyDAL.heal_master
        Get
            Return _heal_master
        End Get
        Set(ByVal value As BeautyDAL.heal_master)
            _heal_master = value
        End Set
    End Property

    Sub InitLoad()
        'Dim qry = Treatment.instance.getTherapyRoot
        'cbxTreatLogType.DataSource = qry
        'cbxTreatLogType.DisplayMember = "root_name"
        'cbxTreatLogType.ValueMember = "root_name"
        'Todo:test

        Dim qryLvl = Treatment.instance.GetItemRootByType("H")
        cbxItemLvl.DataSource = qryLvl
        cbxItemLvl.DisplayMember = "item_name"
        cbxItemLvl.ValueMember = "pkey_root"
    End Sub
    Private Sub ucHealItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()

        If CurrentFormMode = Factory.enuFormMode.Edit Then
            txtHealMasterID.Enabled = False
            btnUpdate.Text = "更新目前資料"
            BindingControls()
            chkDelete.Visible = True
        ElseIf CurrentFormMode = Factory.enuFormMode.Insert Then
            txtHealMasterID.Enabled = True
            btnUpdate.Text = "新增目前資料"
            btnUpdate.Enabled = True
            chkDelete.Visible = False
        End If
        AddHandler CType(HealMasterObject, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        txtHealMasterID.Focus()
    End Sub

    Sub BindingControls()
        txtHealMasterID.DataBindings.Add(New Binding("text", HealMasterObject, "heal_no"))
        txtHealMasterName.DataBindings.Add(New Binding("text", HealMasterObject, "item_name"))
        txtDescription.DataBindings.Add(New Binding("text", HealMasterObject, "description"))
        txtInstruction.DataBindings.Add(New Binding("text", HealMasterObject, "instruction"))
        pbxItem.DataBindings.Add("img_id", HealMasterObject, "img_id")
        cbxTreatLogType.DataBindings.Add("value", HealMasterObject, "log_type")
        cbxItemLvl.DataBindings.Add("value", HealMasterObject, "pkey_root")
        chkEventCombo.DataBindings.Add("Checked", HealMasterObject, "event_combo")
        chkBusinessBonus.DataBindings.Add("Checked", HealMasterObject, "BusinessBonus")
        chkDelete.DataBindings.Add("Checked", HealMasterObject, "is_deleted", True, DataSourceUpdateMode.OnPropertyChanged, False)
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        btnUpdate.Enabled = True
    End Sub


    'Private Sub pbxItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If Not String.IsNullOrEmpty(HealMasterObject.img_id) Then
    '        Dim frmAddImg As New ImageRepository.AddImage
    '        frmAddImg.ImageObj = ImageRepository.ImageFactory.GetImageByID(HealMasterObject.img_id)
    '        If frmAddImg.ShowDialog = Windows.Forms.DialogResult.OK Then
    '            HealMasterObject.img_id = frmAddImg.ImageObj.img_id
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
    '            HealMasterObject.img_id = addImg.ImageObj.img_id
    '            pbxItem.Image = Image.FromStream(New MemoryStream(addImg.ImageObj.image_content.ToArray()))
    '        End If
    '    End If
    'End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If CurrentFormMode = Factory.enuFormMode.Edit Then
            Try
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If
                If String.IsNullOrEmpty(HealMasterObject.heal_no) Then
                    SendMessage("療程類別代碼不可空白", "更新提示")
                    Exit Sub
                ElseIf (HealMasterObject.heal_no & "").Trim().Length <> 2 Then
                    SendMessage("療程類別代碼必須為兩碼", "更新提示")
                    Exit Sub
                ElseIf Not Integer.TryParse(HealMasterObject.heal_no & "", Nothing) Then
                    SendMessage("療程類別代碼必須為數字", "更新提示")
                    Exit Sub
                    'ElseIf String.IsNullOrEmpty(HealMasterObject.item_name) Then
                    '    SendMessage("療程類別名稱不可空白", "更新提示")
                    '    Exit Sub
                End If

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("更新療程類別")
                    bwUpdate.RunWorkerAsync()
                End If
            Catch ex As Exception
                SendMessage(ex.Message, "更新失敗")
            End Try
        ElseIf CurrentFormMode = Factory.enuFormMode.Insert Then
            Try
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                    Exit Sub
                End If

                If String.IsNullOrEmpty(txtHealMasterID.Text) Then
                    SendMessage("療程類別代碼不可空白", "新增提示")
                    Exit Sub
                ElseIf Not Integer.TryParse(txtHealMasterID.Text & "", Nothing) Then
                    SendMessage("療程類別代碼必須為數字", "更新提示")
                    Exit Sub
                ElseIf (txtHealMasterID.Text & "").Trim().Length <> 2 Then
                    SendMessage("療程類別代碼必須為兩碼", "更新提示")
                    Exit Sub
                ElseIf String.IsNullOrEmpty(txtHealMasterName.Text) Then
                    SendMessage("療程類別名稱不可空白", "新增提示")
                    Exit Sub
                End If

                HealMasterObject.heal_no = Factory.TrimToString(txtHealMasterID.Text)
                HealMasterObject.item_name = Factory.TrimToString(txtHealMasterName.Text)
                HealMasterObject.description = txtDescription.Text
                HealMasterObject.instruction = txtInstruction.Text
                'HealMasterObject.full_name = String.Format("{0}[{1}]", HealMasterObject.item_name, HealMasterObject.heal_no)
                'HealMasterObject.image_content = pbxItem.Image

                If Me.Parent.Parent.GetType() Is GetType(HealItemSetting) Then
                    If CType(Me.Parent.Parent, HealItemSetting).healMasters.Where(Function(p) p.heal_no = Factory.TrimToString(txtHealMasterID.Text)).Count > 0 Then
                        ErrorProvider1.SetError(txtHealMasterID, "重覆項目編號")
                        SendMessage("療類別代碼不可重覆", "新增錯誤")
                        Exit Sub
                    End If
                End If

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("新增療程類別")
                    bwUpdate.RunWorkerAsync()
                End If

            Catch ex As Exception
                SendMessage(ex.Message, "新增失敗")
            End Try
        End If
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub txtHealMasterID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtHealMasterID.TextChanged
        If CurrentFormMode = Factory.enuFormMode.Insert Then
            If Me.Parent.Parent.GetType() Is GetType(HealItemSetting) Then
                If CType(Me.Parent.Parent, HealItemSetting).healMasters.Where(Function(p) p.heal_no = Factory.TrimToString(txtHealMasterID.Text)).Count > 0 Then
                    ErrorProvider1.SetError(txtHealMasterID, "重覆項目編號")
                Else
                    ErrorProvider1.SetError(txtHealMasterID, Nothing)
                End If
            End If
        End If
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
        HealMasterObject.img_id = img_id
    End Sub

    Private Sub txtDescription_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescription.TextChanged
        If HealMasterObject IsNot Nothing Then
            HealMasterObject.description = txtDescription.Text
        End If
    End Sub

    Private Sub txtInstruction_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInstruction.TextChanged
        If HealMasterObject IsNot Nothing Then
            HealMasterObject.instruction = txtInstruction.Text
        End If
    End Sub

    'Private Sub cbxTherapyClass_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxTreatLogType.ValueChanged
    '    If HealMasterObject IsNot Nothing Then
    '        HealMasterObject.root_name = cbxTreatLogType.Value
    '    End If
    'End Sub

    Delegate Sub deleChangeLevel(ByVal sender As heal_master)
    Event OnChangeLevel As deleChangeLevel

    Private Sub cbxItemLvl_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbxItemLvl.SelectionChangeCommitted
        If HealMasterObject IsNot Nothing Then
            HealMasterObject.pkey_root = cbxItemLvl.Value
            RaiseEvent OnChangeLevel(HealMasterObject)
        End If
    End Sub
    Private Sub cbxItemLvl_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxItemLvl.ValueChanged
        If HealMasterObject IsNot Nothing Then

        End If
    End Sub

    Private Sub cbxTreatLogType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxTreatLogType.SelectionChangeCommitted
        If HealMasterObject IsNot Nothing Then
            HealMasterObject.log_type = cbxTreatLogType.Value
        End If
    End Sub

    Private Sub chkEventCombo_CheckedChanged(sender As Object, e As EventArgs) Handles chkEventCombo.CheckedChanged, chkBusinessBonus.CheckedChanged
        HealMasterObject.event_combo = chkEventCombo.Checked
    End Sub

    Private Sub chkBusinessBonus_CheckedChanged(sender As Object, e As EventArgs) Handles chkBusinessBonus.CheckedChanged, chkBusinessBonus.CheckedChanged
        HealMasterObject.BusinessBonus = chkBusinessBonus.Checked
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs As New ReturnStatus
        Select Case CurrentFormMode
            Case Factory.enuFormMode.Insert
                rs = Treatment.instance.InsertHealMaster(HealMasterObject)
                rs.tag = "I"
            Case Else
                rs = Treatment.instance.UpdateHealMaster(HealMasterObject)
                rs.tag = "U"
        End Select
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Select Case rs.tag
                                Case "I"
                                    SendMessage("新增完成", "")
                                    btnUpdate.Enabled = False
                                    HealMasterObject.RecordState = BaseBeauty.enuRecordState.None
                                    RaiseEvent OnExecuteCompleted(HealMasterObject, "master", "insert")
                                Case Else
                                    SendMessage("更新完成", "")
                                    btnUpdate.Enabled = False
                                    HealMasterObject.RecordState = BaseBeauty.enuRecordState.None
                                    RaiseEvent OnExecuteCompleted(HealMasterObject, "master", "update")
                            End Select
                        Else
                            Select Case rs.tag
                                Case "I"
                                    MessageBox.Show(rs.message, "新增失敗", MessageBoxButtons.OK)
                                Case Else
                                    MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                            End Select
                        End If

                    End Sub)
    End Sub
End Class
