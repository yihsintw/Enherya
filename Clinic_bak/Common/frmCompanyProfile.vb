Imports BeautyBase
Imports BeautyDAL
Public Class frmCompanyProfile
    Const app_code As String = "CompSet"

    Private _compObj As company
    Public Property compObj() As company
        Get
            Return _compObj
        End Get
        Set(ByVal value As company)
            _compObj = value
        End Set
    End Property

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If
        If Not compObj.store_id.HasValue Then
            MessageBox.Show("尚未建立診所代碼" & vbCrLf & "請連絡系統管理人員建位診所代碼", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim rs = Factory.UpdateCompanyProfile(compObj)
        If rs.IsSuccess Then
            SysInfo.CompanyInfo = rs.Tag
            Factory.ShowBalloonTip("[公司基本資料]更新成功")
            DialogResult = Windows.Forms.DialogResult.OK
        Else
            Factory.ShowBalloonTip(rs.message, "更新錯誤")
        End If
    End Sub

    Private Sub frmCompanyProfile_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        compObj = Factory.GetCompanyProfile()
        If compObj IsNot Nothing Then
            txtName.DataBindings.Add("text", compObj, "company_name", False, DataSourceUpdateMode.OnPropertyChanged)
            txtAddress.DataBindings.Add("text", compObj, "address", False, DataSourceUpdateMode.OnPropertyChanged)
            txtPhone.DataBindings.Add("text", compObj, "phone_work")
            txtFax.DataBindings.Add("text", compObj, "phone_fax")
            txtStoreID.DataBindings.Add("text", compObj, "store_id")
            txtBranchName.DataBindings.Add("text", compObj, "branch_name", False, DataSourceUpdateMode.OnPropertyChanged)
            txtShortName.DataBindings.Add("text", compObj, "store_name", False, DataSourceUpdateMode.OnPropertyChanged)
        End If
    End Sub

    Private Sub txtName_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtName.ValueChanged, txtStoreID.ValueChanged, txtShortName.ValueChanged, txtBranchName.ValueChanged
        'If compObj IsNot Nothing Then
        '    compObj.company_name = txtName.Text
        'End If
    End Sub

    Private Sub txtAddress_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAddress.ValueChanged
        'If compObj IsNot Nothing Then
        '    compObj.address = txtAddress.Text
        'End If
    End Sub

    Private Sub txtPhone_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhone.ValueChanged
        If compObj IsNot Nothing Then
            If txtPhone.Value Is DBNull.Value Then
                compObj.phone_work = Nothing
            Else
                compObj.phone_work = txtPhone.Value
            End If

        End If
    End Sub

   
    Private Sub txtFax_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFax.ValueChanged
        If compObj IsNot Nothing Then
            If txtFax.Value Is DBNull.Value Then
                compObj.phone_fax = Nothing
            Else
                compObj.phone_fax = txtFax.Value
            End If

        End If
    End Sub
End Class