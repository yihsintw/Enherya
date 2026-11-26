Imports BeautyBase
Imports BeautyDAL
Imports System.IO
Imports System.ComponentModel

Public Class ucHealItem_ins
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

    Private Sub ucHealItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        BindingControls()
        AddHandler CType(HealItemObject, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        txtHealItemNo.Focus()
    End Sub

    Sub InitLoad()
        Dim qry = LookupFactory.GetTherapyClass()
        cbxTherapyClass.DataSource = qry
        cbxTherapyClass.DisplayMember = "descr"
        cbxTherapyClass.ValueMember = "code"
    End Sub

    Sub BindingControls()
        lblHealNo.DataBindings.Add("text", HealMasterObject, "full_name", True, DataSourceUpdateMode.OnPropertyChanged)
        txtHealItemNo.DataBindings.Add(New Binding("text", HealItemObject, "item_no"))
        txtItemName.DataBindings.Add(New Binding("text", HealItemObject, "item_name", True, DataSourceUpdateMode.OnPropertyChanged))
        txtDescription.DataBindings.Add(New Binding("text", HealItemObject, "description", True, DataSourceUpdateMode.OnPropertyChanged))
        txtInstruction.DataBindings.Add(New Binding("text", HealItemObject, "instruction", True, DataSourceUpdateMode.OnPropertyChanged))
        pbxItem.DataBindings.Add(New Binding("img_id", HealItemObject, "img_id"))
        cbxTherapyClass.DataBindings.Add(New Binding("value", HealItemObject, "therapy_class", True, DataSourceUpdateMode.OnPropertyChanged))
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

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                Exit Sub
            End If

            'If String.IsNullOrEmpty(HealItemObject.therapy_class) Then
            '    SendMessage("項目歸類不可空白", "新增提示")
            '    Exit Sub
            'End If

            If String.IsNullOrEmpty(txtHealItemNo.Text & "") Then
                MessageBox.Show("療程項目代碼不可空白", "新增提示", MessageBoxButtons.OK)
                Exit Sub
            ElseIf Not Integer.TryParse(txtHealItemNo.Text, Nothing)
                MessageBox.Show("療程項目代碼必須為數字", "新增提示", MessageBoxButtons.OK)
                Exit Sub
            ElseIf (txtHealItemNo.Text & "").Trim().Length <> 2
                MessageBox.Show("療程項目代碼格式必須為兩碼", "新增提示", MessageBoxButtons.OK)
                Exit Sub
                'ElseIf String.IsNullOrEmpty((txtItemName.Text & ""))
                '    MessageBox.Show("療程項目名稱不可空白", "新增提示", MessageBoxButtons.OK)
                '    Exit Sub
            End If

            HealItemObject.item_no = txtHealItemNo.Text
            HealItemObject.heal_item_no = String.Format("{0}-{1}", HealItemObject.heal_no, HealItemObject.item_no)
            HealItemObject.therapy_class = cbxTherapyClass.Value

            If Not bwUpdate.IsBusy Then
                pb.ShowLoadingBar("新增療程項目中...")
                bwUpdate.RunWorkerAsync()
            End If
        Catch ex As Exception
            SendMessage(ex.Message, "新增失敗")
        End Try

    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub txtHealNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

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

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = Treatment.instance.InsertHealItem(HealItemObject)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            btnUpdate.Enabled = False
                            SendMessage("新增完成", "")
                            HealItemObject.RecordState = BaseBeauty.enuRecordState.None
                            RaiseEvent OnExecuteCompleted(HealItemObject, "item", "insert")
                        Else
                            MessageBox.Show(rs.message, "新增失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class
