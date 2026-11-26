Imports BeautyBase
Imports BeautyDAL
Imports System.IO
Imports System.ComponentModel

Public Class ucHealPart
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

    Private _HealPartObject As heal_part
    Public Property HealPartObject() As heal_part
        Get
            Return _HealPartObject
        End Get
        Set(ByVal value As heal_part)
            _HealPartObject = value
        End Set
    End Property

    Sub InitLoad()

    End Sub

    Private _HealItemObject As heal_item
    Public Property HealItemObject() As heal_item
        Get
            Return _HealItemObject
        End Get
        Set(ByVal value As heal_item)
            _HealItemObject = value
        End Set
    End Property
    Private Sub ucHealItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        If CurrentFormMode = BeautyBase.Factory.enuFormMode.Edit Then
            txtHealPartNo.ReadOnly = True
            txtHealPartNo.BackColor = Drawing.SystemColors.Window
            txtHealPartNo.TabStop = False
            btnUpdate.Text = "更新目前資料"

            txtHealPartName.Focus()
        ElseIf CurrentFormMode = Factory.enuFormMode.Insert Then
            txtHealPartNo.ReadOnly = False
            txtHealPartNo.BackColor = Color.FromArgb(255, 214, 255, 214)
            txtHealPartNo.TabStop = True
            If HealPartObject Is Nothing Then
                HealPartObject = New heal_part
            End If
            btnUpdate.Text = "新增目前資料"
            txtHealPartNo.Focus()
        End If

        BindingControls()
        AddHandler CType(HealPartObject, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
    End Sub

    Sub BindingControls()
        txtHealPartNo.DataBindings.Add(New Binding("text", HealPartObject, "heal_part_no", True, DataSourceUpdateMode.OnPropertyChanged))
        txtHealPartName.DataBindings.Add(New Binding("text", HealPartObject, "item_name", True, DataSourceUpdateMode.OnPropertyChanged))
        chkDelete.DataBindings.Add("Checked", HealPartObject, "is_deleted")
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

        If String.IsNullOrEmpty(txtHealPartNo.Text) Then
            MessageBox.Show("療程部位代碼必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf Not Integer.TryParse(txtHealPartNo.Text, Nothing)
            MessageBox.Show("療程部位代碼必須為數字", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        ElseIf (txtHealPartNo.Text & "").Trim().Length <> 2 Then
            MessageBox.Show("療程部位代碼格式必須為兩碼", "系統提示", MessageBoxButtons.OK)
            Exit Sub
            'ElseIf String.IsNullOrEmpty(txtHealPartName.Text)
            '    MessageBox.Show("療程部位名稱必須填寫", "系統提示", MessageBoxButtons.OK)
            '    Exit Sub
        End If

        'HealPartObject.item_name = txtHealPartName.Text
        'HealPartObject.is_deleted = chkDelete.Checked
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("更新資料中...")
            bwUpdate.RunWorkerAsync()
        End If

    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Dim pbxItem As New ucImageViewer With {.Name = "pbxItem"}
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        AddHandler pbxItem.OnImageChanged, AddressOf OnImageChanged
        pbxItem.Dock = DockStyle.Fill
    End Sub

    Sub OnImageChanged(ByVal img_id As String)

    End Sub

    Private Sub cbxTherapyClass_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub chkDelete_Click(sender As Object, e As EventArgs) Handles chkDelete.Click
    End Sub

    Private Sub chkDelete_CheckStateChanged(sender As Object, e As EventArgs) Handles chkDelete.CheckStateChanged
        HealPartObject.is_deleted = chkDelete.Checked
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = Treatment.instance.UpdateHealPart(HealPartObject)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            btnUpdate.Enabled = False
                            Select Case CurrentFormMode
                                Case Factory.enuFormMode.Insert
                                    SendMessage("新增完成", "")
                                    HealPartObject.RecordState = BaseBeauty.enuRecordState.None
                                    RaiseEvent OnExecuteCompleted(HealPartObject, "part", "insert")
                                Case Else
                                    SendMessage("更新完成", "")
                                    HealPartObject.RecordState = BaseBeauty.enuRecordState.None
                                    RaiseEvent OnExecuteCompleted(HealPartObject, "part", "Update")
                            End Select
                        Else
                            Select Case CurrentFormMode
                                Case Factory.enuFormMode.Insert
                                    MessageBox.Show(rs.message, "新增失敗", MessageBoxButtons.OK)
                                Case Else
                                    MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                            End Select
                        End If
                    End Sub)
    End Sub
End Class
