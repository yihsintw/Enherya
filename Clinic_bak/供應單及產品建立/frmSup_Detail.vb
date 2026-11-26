Public Class frmSup_Detail
    Enum enuFormMode
        create
        modfiy
    End Enum


    Private _formMode As enuFormMode = enuFormMode.create
    Public Property formMode() As enuFormMode
        Get
            Return _formMode
        End Get
        Set(ByVal value As enuFormMode)
            _formMode = value
        End Set
    End Property

 

    Private Sub frmSup_Detail_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Dim svrDate = Factory.ServerDateTime
        Dim qry = BeautyBase.LookupFactory.GetCompanyType
        cbxType.DataSource = qry
        cbxType.DisplayMember = "descr"
        cbxType.ValueMember = "code"

        Select Case formMode
            Case enuFormMode.create
                Me.Text = "新增廠商資訊"
                supObj = New BeautyDAL.sup010
                supObj.create_date = svrDate
                supObj.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "新增及關閉"
            Case enuFormMode.modfiy
                Me.Text = "修改廠商資訊"
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "修改及關閉"
        End Select

        BindData()
    End Sub

    Sub BindData()
        txtSupNo.DataBindings.Add("value", supObj, "sup_no", True, DataSourceUpdateMode.OnPropertyChanged)
        txtSupName.DataBindings.Add("value", supObj, "company_name", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxType.DataBindings.Add("value", supObj, "pkey_company_type", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPhone1.DataBindings.Add("value", supObj, "phone1", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPhone2.DataBindings.Add("value", supObj, "phone2", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPhone1Ext.DataBindings.Add("value", supObj, "phone1_ext", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPhone2Ext.DataBindings.Add("value", supObj, "phone2_ext", True, DataSourceUpdateMode.OnPropertyChanged)

        txtFax.DataBindings.Add("value", supObj, "phone_fax", True, DataSourceUpdateMode.OnPropertyChanged)
        txtZipCode.DataBindings.Add("value", supObj, "zip_code", True, DataSourceUpdateMode.OnPropertyChanged)
        txtAddress.DataBindings.Add("value", supObj, "address", True, DataSourceUpdateMode.OnPropertyChanged)
        txtContact.DataBindings.Add("value", supObj, "contact", True, DataSourceUpdateMode.OnPropertyChanged)
        txtEmail.DataBindings.Add("value", supObj, "contact_email", True, DataSourceUpdateMode.OnPropertyChanged)
        txtContactPhoneWork.DataBindings.Add("value", supObj, "contact_phone_work", True, DataSourceUpdateMode.OnPropertyChanged)
        txtContactPhoneWorkExt.DataBindings.Add("value", supObj, "contact_phone_work_ext", True, DataSourceUpdateMode.OnPropertyChanged)
        txtContactPhoneMobile.DataBindings.Add("value", supObj, "contact_phone_mobile", True, DataSourceUpdateMode.OnPropertyChanged)
        txtComment.DataBindings.Add("value", supObj, "comment", True, DataSourceUpdateMode.OnPropertyChanged)

    End Sub
    Private _supObj As BeautyDAL.sup010
    Public Property supObj() As BeautyDAL.sup010
        Get
            Return _supObj
        End Get
        Set(ByVal value As BeautyDAL.sup010)
            _supObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                Try
                    Dim rs As New BeautyBase.ReturnStatus
                    If String.IsNullOrEmpty(supObj.sup_no) Then
                        supObj.sup_no = BeautyBase.Factory.GetNextNum("SUP")
                    End If
                    supObj.company_type = cbxType.Text
                    rs = BeautyBase.SupFactory.UpdateSupplier(supObj)
                    If rs.IsSuccess Then
                        Select Case formMode
                            Case enuFormMode.create
                                BeautyBase.Factory.ShowBalloonTip("新增完成")
                            Case enuFormMode.modfiy
                                BeautyBase.Factory.ShowBalloonTip("更新完成")
                        End Select
                        DialogResult = Windows.Forms.DialogResult.OK
                        Me.Close()
                    Else
                        Select Case formMode
                            Case enuFormMode.create
                                BeautyBase.Factory.ShowBalloonTip(rs.message, "新增失敗")
                            Case enuFormMode.modfiy
                                BeautyBase.Factory.ShowBalloonTip(rs.message, "更新失敗")
                        End Select
                    End If

                Catch ex As Exception
                    Select Case formMode
                        Case enuFormMode.create
                            BeautyBase.Factory.ShowBalloonTip(ex.Message, "新增失敗")
                        Case enuFormMode.modfiy
                            BeautyBase.Factory.ShowBalloonTip(ex.Message, "修改失敗")
                    End Select
                End Try
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub UltraMaskedEdit2_MaskChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinMaskedEdit.MaskChangedEventArgs) Handles txtFax.MaskChanged
        
    End Sub

    Private Sub cbxType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxType.ValueChanged
        If supObj IsNot Nothing Then
            supObj.pkey_company_type = cbxType.Value
            supObj.company_type = cbxType.Text
        End If
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        If supObj IsNot Nothing Then
            supObj.comment = txtComment.Text
        End If
    End Sub

    Private Sub txtZipCode_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtZipCode.ValueChanged
        If supObj IsNot Nothing Then
            supObj.zip_code = txtZipCode.Text
        End If
    End Sub

    Private Sub txtAddress_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAddress.ValueChanged
        If supObj IsNot Nothing Then
            supObj.address = txtAddress.Text
        End If
    End Sub

    Private Sub txtContact_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtContact.ValueChanged
        If supObj IsNot Nothing Then
            supObj.contact = txtContact.Text
        End If
    End Sub

    Private Sub txtEmail_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmail.ValueChanged
        If supObj IsNot Nothing Then
            supObj.contact_email = txtEmail.Text
        End If
    End Sub

    Private Sub txtSupName_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupName.ValueChanged
        If supObj IsNot Nothing Then
            supObj.company_name = txtSupName.Text
        End If
    End Sub

    Private Sub txtPhone1_MaskChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinMaskedEdit.MaskChangedEventArgs) Handles txtPhone1.MaskChanged
       
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(ByVal obj As BeautyDAL.sup010)
        InitializeComponent()

        supObj = obj
    End Sub

    Private Sub txtContactPhoneWorkExt_MaskChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinMaskedEdit.MaskChangedEventArgs) Handles txtContactPhoneWorkExt.MaskChanged
        If supObj IsNot Nothing Then
            supObj.contact_phone_work_ext = txtContactPhoneWorkExt.Text
        End If
    End Sub


    Private Sub txtPhone1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhone1.TextChanged
        If supObj IsNot Nothing Then
            supObj.phone1 = txtPhone1.Text
        End If
    End Sub

    Private Sub txtPhone2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhone2.TextChanged
        If supObj IsNot Nothing Then
            supObj.phone2 = txtPhone2.Text
        End If
    End Sub

    Private Sub txtPhone1Ext_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhone1Ext.TextChanged
        If supObj IsNot Nothing Then
            supObj.phone1_ext = txtPhone1Ext.Text
        End If
    End Sub

    Private Sub txtPhone2Ext_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhone2Ext.TextChanged
        If supObj IsNot Nothing Then
            supObj.phone2_ext = txtPhone2Ext.Text
        End If
    End Sub

    Private Sub txtFax_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFax.TextChanged
        If supObj IsNot Nothing Then
            supObj.phone_fax = txtFax.Text
        End If
    End Sub

    Private Sub txtContactPhoneWork_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtContactPhoneWork.TextChanged
        If supObj IsNot Nothing Then
            supObj.contact_phone_work = txtContactPhoneWork.Text
        End If
    End Sub

    Private Sub txtContactPhoneMobile_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtContactPhoneMobile.TextChanged
        If supObj IsNot Nothing Then
            supObj.contact_phone_mobile = txtContactPhoneMobile.Text
        End If
    End Sub

    Private Sub btnAddrGen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddrGen.Click
        Dim frm As New frmAddrGen
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            txtZipCode.Text = frm.zip_code
            txtAddress.Text = frm.full_address
        End If
        frm.Dispose()
    End Sub

    Private Sub btnSupCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupCategory.Click
        Dim frm As New frmSupCategory
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            cbxType.DataSource = frm.CatObj.Where(Function(p) p.is_deleted = False).ToList
            cbxType.DisplayMember = "company_type"
            cbxType.ValueMember = "pkey_company_type"
        End If
    End Sub
End Class