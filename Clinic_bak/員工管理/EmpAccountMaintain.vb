Imports BeautyBase.Factory
Imports BeautyDAL
Imports System.IO
Imports System.ComponentModel
Imports BeautyBase
Imports Infragistics.Win.UltraWinEditors

Public Class EmpAccountMaintain
    Dim availPositions As List(Of BeautyDAL.sec_Position)
    Dim usrLoginInfo As BeautyBase.UserLoginInfo
    Dim ExistingAccounts As List(Of BeautyDAL.empp010)
    Private _currentFormMode As BeautyBase.Factory.enuFormMode = BeautyBase.Factory.enuFormMode.Display
    Public Property currentFormMode() As BeautyBase.Factory.enuFormMode
        Get
            Return _currentFormMode
        End Get
        Set(ByVal value As BeautyBase.Factory.enuFormMode)
            _currentFormMode = value
        End Set
    End Property


    Delegate Sub deleMessage(ByVal msg As String, ByVal title As String)
    Event onSendMessage As deleMessage

    Private _isDataDirty As Boolean = False
    Public Property IsDataDirty() As Boolean
        Get
            Return _isDataDirty
        End Get
        Set(ByVal value As Boolean)
            _isDataDirty = value
        End Set
    End Property

    Private Sub EmpAccountMaintain_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.WindowState = FormWindowState.Normal
    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Sub InitLoad()
        My.Forms.frmLoadingData.ShowLoadingBar()
        bwInitLoad.RunWorkerAsync()

        
    End Sub

    Sub SetControlsMode(ByVal ctrlObj As Control)
        Select Case currentFormMode
            Case BeautyBase.Factory.enuFormMode.Display
                pnlEmpAccounts.Enabled = True
                BindingNav.Enabled = True

                For Each ctrl As Control In ctrlObj.Controls
                    If Not ctrl.GetType Is GetType(Label) Then
                        If ctrl.GetType Is GetType(TextBox) Then
                            CType(ctrl, TextBox).ReadOnly = True
                        ElseIf ctrl.GetType Is GetType(UltraTextEditor) Then
                            CType(ctrl, UltraTextEditor).ReadOnly = True
                        ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                            CType(ctrl, MaskedTextBox).ReadOnly = True
                        ElseIf ctrl.GetType Is GetType(ComboBox) Then
                            CType(ctrl, ComboBox).Enabled = False
                        ElseIf ctrl.GetType() Is GetType(UltraComboEditor) Then
                            CType(ctrl, UltraComboEditor).Enabled = False
                        ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                            CType(ctrl, DateTimePicker).Enabled = False
                        ElseIf ctrl.GetType Is GetType(Button) Then
                            CType(ctrl, Button).Enabled = False
                        ElseIf ctrl.GetType Is GetType(PictureBox) Then
                            CType(ctrl, PictureBox).Enabled = False
                        ElseIf ctrl.Controls.Count > 0 Then
                            SetControlsMode(ctrl)
                        ElseIf ctrl.GetType() Is GetType(UltraCheckEditor) Then
                            CType(ctrl, UltraCheckEditor).Enabled = False
                        End If
                    End If
                Next
            Case BeautyBase.Factory.enuFormMode.Edit
                pnlEmpAccounts.Enabled = False
                BindingNav.Enabled = False

                For Each ctrl As Control In ctrlObj.Controls
                    If Not ctrl.GetType Is GetType(Label) Then
                        If ctrl.GetType Is GetType(TextBox) Then
                            If CType(ctrl, TextBox).Name = "txtEmpID" Then
                                CType(ctrl, TextBox).ReadOnly = True
                            Else
                                CType(ctrl, TextBox).ReadOnly = False
                            End If

                        ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                            CType(ctrl, MaskedTextBox).ReadOnly = False
                        ElseIf ctrl.GetType() Is GetType(UltraCheckEditor) Then
                            CType(ctrl, UltraCheckEditor).Enabled = True
                        ElseIf ctrl.GetType Is GetType(ComboBox) Then
                            CType(ctrl, ComboBox).Enabled = True
                        ElseIf ctrl.GetType() Is GetType(UltraComboEditor) Then
                            CType(ctrl, UltraComboEditor).Enabled = True
                        ElseIf ctrl.GetType() Is GetType(UltraTextEditor) Then
                            CType(ctrl, UltraTextEditor).ReadOnly = False
                        ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                            CType(ctrl, DateTimePicker).Enabled = True
                        ElseIf ctrl.GetType Is GetType(Button) Then
                            CType(ctrl, Button).Enabled = True
                        ElseIf ctrl.GetType Is GetType(PictureBox) Then
                            CType(ctrl, PictureBox).Enabled = True
                        ElseIf ctrl.Controls.Count > 0 Then
                            SetControlsMode(ctrl)
                        End If
                    End If
                Next
            Case BeautyBase.Factory.enuFormMode.Insert
                pnlEmpAccounts.Enabled = False
                BindingNav.Enabled = False

                For Each ctrl As Control In ctrlObj.Controls
                    If Not ctrl.GetType Is GetType(Label) Then
                        If ctrl.GetType Is GetType(TextBox) Then
                            CType(ctrl, TextBox).ReadOnly = False
                        ElseIf ctrl.GetType Is GetType(MaskedTextBox) Then
                            CType(ctrl, MaskedTextBox).ReadOnly = False
                        ElseIf ctrl.GetType() Is GetType(UltraCheckEditor) Then
                            CType(ctrl, UltraCheckEditor).Enabled = True
                        ElseIf ctrl.GetType Is GetType(ComboBox) Then
                            CType(ctrl, ComboBox).Enabled = True
                        ElseIf ctrl.GetType() Is GetType(UltraComboEditor) Then
                            CType(ctrl, UltraComboEditor).Enabled = True
                        ElseIf ctrl.GetType() Is GetType(UltraTextEditor) Then
                            CType(ctrl, UltraTextEditor).ReadOnly = False
                        ElseIf ctrl.GetType Is GetType(DateTimePicker) Then
                            CType(ctrl, DateTimePicker).Enabled = True
                        ElseIf ctrl.GetType Is GetType(Button) Then
                            CType(ctrl, Button).Enabled = True
                        ElseIf ctrl.GetType Is GetType(PictureBox) Then
                            CType(ctrl, PictureBox).Enabled = True
                        ElseIf ctrl.Controls.Count > 0 Then
                            SetControlsMode(ctrl)
                        End If
                    End If
                Next
        End Select
        txtPriority_ID.ReadOnly = True
    End Sub
    Sub BindingControls()
        txtEmpID.DataBindings.Add(New Binding("text", bsEmps, "emp_id"))
        txtEmpCode.DataBindings.Add(New Binding("text", bsEmps, "emp_code"))
        txtEmpName.DataBindings.Add(New Binding("text", bsEmps, "emp_name"))
        dtpBirthday.DataBindings.Add(New Binding("value", bsEmps, "birthday", True, DataSourceUpdateMode.OnPropertyChanged, Nothing))
        txtPass.DataBindings.Add(New Binding("text", bsEmps, "password"))
        txtPass1.DataBindings.Add(New Binding("text", bsEmps, "retype_pass"))
        'cbxPriority.DataBindings.Add(New Binding("SelectedValue", bsEmps, "priority_id"))
        txtPriority_ID.DataBindings.Add(New Binding("text", bsEmps, "priority_id"))

        pbxProfile.DataBindings.Add(New Binding("Image", bsEmps, "image_content"))
        txtAddress_C.DataBindings.Add(New Binding("text", bsEmps, "address_current"))
        txtAddress_P.DataBindings.Add(New Binding("text", bsEmps, "address_permanent"))
        txtZipCode_C.DataBindings.Add(New Binding("text", bsEmps, "zip_code_current"))
        txtZipCode_P.DataBindings.Add(New Binding("text", bsEmps, "zip_code_permanent"))
        txtAreaCodeHome.DataBindings.Add(New Binding("text", bsEmps, "areacode_home"))
        txtPhoneHome.DataBindings.Add(New Binding("text", bsEmps, "phone_home"))
        txtAreaCodeMobile.DataBindings.Add(New Binding("text", bsEmps, "areacode_mobile"))
        txtPhoneMobile.DataBindings.Add(New Binding("text", bsEmps, "phone_mobile"))
        txtEmail.DataBindings.Add(New Binding("text", bsEmps, "email"))
        txtContact_Emergent.DataBindings.Add(New Binding("text", bsEmps, "contact_emergent"))
        txtAreaCodeContact.DataBindings.Add(New Binding("text", bsEmps, "areacode_contact"))
        txtPhoneContact.DataBindings.Add(New Binding("text", bsEmps, "phone_contact_emergent"))
        txtMemo.DataBindings.Add(New Binding("text", bsEmps, "memo"))

        cbxBoss.DataBindings.Add("value", bsEmps, "boss_id", True, DataSourceUpdateMode.OnPropertyChanged)
        txtSalary.DataBindings.Add("value", bsEmps, "salary", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        
        chkDisabled.DataBindings.Add("Checked", bsEmps, "account_disabled", True, DataSourceUpdateMode.OnPropertyChanged)
        chkExcludeGroupPerformance.DataBindings.Add("Checked", bsEmps, "exclude_group_performance", True, DataSourceUpdateMode.OnPropertyChanged)
        chkTemoraryUse.DataBindings.Add("Checked", bsEmps, "TemporaryUse", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Sub LoadAllPositions()
        '載入可用職位清單
        availPositions = BeautyBase.Emp.GetAllPositions
    End Sub

    Private Priorities As New List(Of sec_PriorityLevel)
    Sub LoadAllPriorities()
        '載入權限清單
        cbxPriority.DataSource = Priorities
        cbxPriority.DisplayMember = "priority_name"
        cbxPriority.ValueMember = "priority_id"
    End Sub

    Sub LoadExistingAccounts()
        Dim lst As List(Of empp010) = ExistingAccounts
        

        For Each item In lst
            item.AccountFullName = String.Format("{0} [{1}]", item.emp_id, Trim(item.emp_name & ""))
            If item.account_disabled
                item.AccountFullName &= "-停用"
            End If
            Try
                If item.emp_id = "liny" then
                    Dim pp = item.password
                End If
                item.password = BeautyBase.Factory.Decode(item.password)
            Catch ex As Exception
                item.password = Nothing
            End Try

            item.retype_pass = item.password
            If Not String.IsNullOrEmpty(item.img_id) Then
                Dim img_rep As image_repository = ImageFactory.GetImageByID(item.img_id)
                If img_rep Is Nothing Then
                    item.image_content = ImageLibrary.Images("no_picture")
                    item.img_id = ""
                Else
                    item.image_content = Image.FromStream(New MemoryStream(img_rep.image_content.ToArray))
                End If
            Else
                item.image_content = ImageLibrary.Images("no_picture")
            End If

            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        Next

        LoadEmpList
    End Sub

    Sub LoadEmpList
        Dim lst As new List(Of empp010)
        Dim disabledList = ExistingAccounts.Where(Function(p) p.account_disabled=True).ToList()
        Dim enabledList = ExistingAccounts.Where(Function(p) p.account_disabled=False).ToList()
        lst.AddRange(enabledList)
        lst.AddRange(disabledList)
        If chkDisplayDisabledAccounts.Checked Then
            bsEmps.DataSource = lst 
        Else
            bsEmps.DataSource = enabledList 
        End If
        
        cbxBoss.DataSource = enabledList'ExistingAccounts.ToList()
        cbxBoss.DisplayMember = "emp_name"
        cbxBoss.ValueMember = "emp_id"

        lbxAccounts.DataSource = bsEmps
        lbxAccounts.DisplayMember = "AccountFullName"
        
        'lbxAccounts.ValueMember = "emp_id"
        If bsEmps.Count > 0 Then
            lbxAccounts.SelectedIndex = 0
        End If
        lblAccountCount.Text = String.Format("[{0}]",bsEmps.Count)
    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        IsDataDirty = True
    End Sub
    ''' <summary>
    ''' 驗證使用者
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim strUserID As String = txtEmpID.Text
        Dim strUserPass As String = txtPass.Text
        '登入驗證,並回傳ReturnStatus物件供確認
        Dim rs As BeautyBase.ReturnStatus = BeautyBase.CurrentUser.instance.Login(strUserID, strUserPass)

    End Sub

    ''' <summary>
    ''' 載入可用職位清單
    ''' </summary>
    ''' <param name="existing_items"></param>
    ''' <remarks></remarks>
    Sub LoadAvailPositions(Optional ByVal existing_items As List(Of BeautyDAL.sec_Position) = Nothing)
        Dim emp_id As String = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
        Dim dbSec As New BeautyDAL.BeautyClassesDataContext(ConnStr)

        Dim qry = (From p In availPositions _
                  Where existing_items.Where(Function(pp) pp.position_id = p.position_id).Count = 0 _
                  Select p).ToList

        lbxAvailPositions.DisplayMember = "position"
        lbxAvailPositions.ValueMember = "position_id"
        lbxAvailPositions.DataSource = qry

        dsPosition.Rows.Clear
        dsPosition.Rows.SetCount(availPositions.count)
        For i As Integer = 0 to availPositions.count -1
            Dim gr = grdPosition.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As sec_Position = availPositions(i)
            gr.Tag = dc
            dr.Tag = dc 

            dr.SetCellValue("position_id", dc.position_id)
            dr.SetCellValue("position_name", dc.position)

        Next
        grdPosition.Update()
    End Sub

    ''' <summary>
    ''' 從目前職位清單,移除一個職位
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnRemovePosition_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemovePosition.Click
        If lbxPositions.SelectedIndices.Count > 0 Then
            usrLoginInfo.Positions.RemoveAt(lbxPositions.SelectedIndex)
            lbxPositions.DisplayMember = "position"
            lbxPositions.ValueMember = "position_id"
            lbxPositions.DataSource = (From p In usrLoginInfo.Positions Select p).ToList()
            LoadAvailPositions(usrLoginInfo.Positions)
        End If
    End Sub

    ''' <summary>
    ''' 加入新的職位
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnAddPosition_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddPosition.Click
        If lbxAvailPositions.SelectedIndices.Count > 0 Then
            Dim item As BeautyDAL.sec_Position = CType(lbxAvailPositions.DataSource, List(Of BeautyDAL.sec_Position))(lbxAvailPositions.SelectedIndex)
            usrLoginInfo.Positions.Add(item)
            lbxPositions.DataSource = Nothing
            lbxPositions.DisplayMember = "position"
            lbxPositions.ValueMember = "position_id"
            lbxPositions.DataSource = usrLoginInfo.Positions
            LoadAvailPositions(usrLoginInfo.Positions)
        End If
    End Sub

    Dim pb As New frmLoadingData

    

    Sub SendMessage(ByVal msg As String, ByVal title As String)
        RaiseEvent onSendMessage(msg, title)
    End Sub

    ''' <summary>
    ''' 驗證資料
    ''' </summary>
    ''' <remarks></remarks>
    Sub UpdateValidationCheck()
        Select Case currentFormMode
            Case BeautyBase.Factory.enuFormMode.Insert
                If String.IsNullOrEmpty(TrimToString(txtEmpID.Text)) Then
                    ErrorProvider1.SetError(txtEmpID, "帳號不可空白")
                    Throw New Exception(ErrorProvider1.GetError(txtEmpID))
                ElseIf existingEmpIDs.Contains(TrimToString(txtEmpID.Text).ToLower()) Then
                    Throw New Exception("帳號已經存在")
                End If
            Case BeautyBase.Factory.enuFormMode.Edit
        End Select

        If String.IsNullOrEmpty(Trim(txtPass.Text & "")) Then
            ErrorProvider1.SetError(txtPass, "密碼不可空白")
            Throw New Exception(ErrorProvider1.GetError(txtPass))
        ElseIf txtPass.Text.Equals(txtPass1.Text) <> True Then
            Throw New Exception("輸入的密碼與確定密碼不一致")
        ElseIf usrLoginInfo.Positions.Count = 0 Then
            Throw New Exception("至少加入一項職位")
        ElseIf String.IsNullOrEmpty(txtEmpCode.Text & "") Then
            Throw New Exception("員工代碼不可空白")
        End If
        Dim retVal = Emp.GetDuplicateEmpCodes(Trim(txtEmpID.Text & ""), Trim(txtEmpCode.Text & ""))
        If retVal.Count > 0 Then
            Throw New Exception(String.Format("員工代碼 與 帳號[{0}] 重覆", retVal(0).emp_id))
        End If
        Select Case currentFormMode
            Case BeautyBase.Factory.enuFormMode.Insert
            Case BeautyBase.Factory.enuFormMode.Edit
        End Select

    End Sub

    ''' <summary>
    ''' 選取權限後,變更權限ID
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cbxPriority_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPriority.SelectedIndexChanged
        If bsEmps.Current IsNot Nothing Then
            CType(bsEmps.Current, empp010).priority_id = cbxPriority.SelectedValue
        End If
    End Sub

    Private Sub lbxAccounts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbxAccounts.SelectedIndexChanged
        If lbxAccounts.SelectedIndices.Count > 0 Then
            Dim strEmpID As String = Trim(CType(bsEmps.Current, empp010).emp_id & "").ToLower()
            If Trim(BeautyBase.CurrentUser.instance.LoginInfo.emp_id & "").ToLower() = strEmpID Then
                btnDelete.Enabled = False
            ElseIf strEmpID.ToLower() = "admin" Then
                btnDelete.Enabled = False
            Else
                btnDelete.Enabled = True
            End If
            btnModify.Enabled = True
            If lbxAccounts.SelectedValue.GetType() Is GetType(BeautyDAL.empp010) Then
                If currentFormMode = enuFormMode.Display Then
                    Dim usr As BeautyDAL.empp010 = lbxAccounts.SelectedValue
                    usrLoginInfo = New BeautyBase.UserLoginInfo(usr)
                    lbxPositions.DisplayMember = "position"
                    lbxPositions.ValueMember = "position_id"
                    lbxPositions.DataSource = usrLoginInfo.Positions
                    LoadAvailPositions(usrLoginInfo.Positions)

                    cbxPriority.SelectedValue = usr.priority_id
                End If
            End If

        End If
    End Sub

    Private Sub bsEmps_AddingNew(ByVal sender As System.Object, ByVal e As System.ComponentModel.AddingNewEventArgs) Handles bsEmps.AddingNew

    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        cbxBoss.DataSource = CType(bsEmps.DataSource, List(Of empp010)).ToList()
        cbxBoss.DisplayMember = "emp_name"
        cbxBoss.ValueMember = "emp_id"

        If currentFormMode = BeautyBase.Factory.enuFormMode.Insert Then
            If MessageBox.Show("你確定要放棄目前新增的資料?", "取消確認", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            Else
                bsEmps.RemoveCurrent()
            End If
        ElseIf currentFormMode = BeautyBase.Factory.enuFormMode.Edit Then
            If MessageBox.Show("你確定要放棄目前修改的資料?", "取消確認", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            Dim editedEmp As empp010 = CType(bsEmps.Current, empp010)
            RestoreData(OrigValueEmp, editedEmp)
            usrLoginInfo.Positions = OrigPositions
            lbxPositions.DataSource = usrLoginInfo.Positions
            LoadAvailPositions(usrLoginInfo.Positions)
            cbxPriority.SelectedValue = OrigValueEmp.priority_id
        End If
        currentFormMode = BeautyBase.Factory.enuFormMode.Display
        SetControlsMode(pnlContent)
    End Sub

    Sub RestoreData(ByVal origObj As Object, ByRef targetObj As Object)
        Dim strSQL As String = String.Format("SELECT * FROM {0} WHERE 1=0 ", targetObj.GetType.Name)
        Dim da As New SqlClient.SqlDataAdapter(strSQL, ConnStr)
        Dim dt As New DataTable
        da.Fill(dt)
        For Each col As DataColumn In dt.Columns
            Dim colName As String = col.ColumnName
            Try
                Dim targetPI As Reflection.PropertyInfo = targetObj.GetType.GetProperty(colName)
                Dim pi As Reflection.PropertyInfo = origObj.GetType().GetProperty(colName)
                If Not IsNothing(targetPI) Then
                    targetPI.SetValue(targetObj, pi.GetValue(origObj, Nothing), Nothing)
                End If
            Catch ex As Exception

            End Try
        Next
    End Sub

    Private Sub btnCopyAddress_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCopyAddress.Click
        txtAddress_P.Text = txtAddress_C.Text
        txtZipCode_P.Text = txtZipCode_C.Text
    End Sub

    Private Sub bsEmps_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bsEmps.PositionChanged
        currentFormMode = BeautyBase.Factory.enuFormMode.Display
        SetControlsMode(pnlContent)
        If bsEmps.Current IsNot Nothing Then
            If CType(bsEmps.Current, empp010).priority_id.HasValue Then

            End If
        End If
    End Sub

    Dim OrigValueEmp As empp010
    Dim OrigPositions As List(Of sec_Position)
    Private Sub btnModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnModify.Click
        If Not Emp.Permission("Emp", Emp.enuPermissionType.enable_modify) Then
            Factory.ModifyDeny()
            Exit Sub
        End If
        Dim dt = Factory.GetDataColumns(ConnStr, "empp010")
        Dim dcs = Factory.GetDataColumns(ConnStr, "empp010")
        OrigValueEmp = BeautyBase.Factory.CloneProperties(Of empp010)(dcs, CType(bsEmps.Current, empp010))
        Dim emp_id As String = OrigValueEmp.emp_id
        OrigPositions = New List(Of sec_Position)
        dcs = Factory.GetDataColumns(ConnStr, "sec_Position")
        For Each item In usrLoginInfo.Positions
            Dim obj = BeautyBase.Factory.CloneProperties(Of sec_Position)(dcs, item)
            If obj IsNot Nothing Then
                OrigPositions.Add(obj)
            End If
        Next

        currentFormMode = BeautyBase.Factory.enuFormMode.Edit

        cbxBoss.DataSource = CType(bsEmps.DataSource, List(Of empp010)).Where(Function(p) p.emp_id <> emp_id).ToList()
        cbxBoss.DisplayMember = "emp_name"
        cbxBoss.ValueMember = "emp_id"

        SetControlsMode(pnlContent)
    End Sub

    Dim existingEmpIDs As New List(Of String)
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If Not Emp.Permission("Emp", Emp.enuPermissionType.enable_insert) Then
            Factory.InsertDeny()
            Exit Sub
        End If
        Dim svrDate = ServerDateTime()
        cbxBoss.DataSource = CType(bsEmps.DataSource, List(Of empp010)).ToList()
        cbxBoss.DisplayMember = "emp_name"
        cbxBoss.ValueMember = "emp_id"

        Dim empObj As New BeautyDAL.empp010
        empObj.birthday = svrDate
        empObj.priority_id = 3
        empObj.img_id = ""
        'ImageLibrary.ImageSize = New Size(140, 140)
        empObj.image_content = ImageLibrary.Images("no_picture") ' New  ' Image.FromStream(New MemoryStream(ImageRepository.ImageFactory.GetImageByID("P00000100").image_content.ToArray()))
        existingEmpIDs.Clear()
        For Each item In ExistingAccounts
            existingEmpIDs.Add(Trim(item.emp_id & "").ToLower())
        Next
        bsEmps.Add(empObj)
        bsEmps.MoveLast()
        currentFormMode = BeautyBase.Factory.enuFormMode.Insert
        SetControlsMode(pnlContent)
    End Sub


    Private Sub bsEmps_CurrentChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub BindingNavigatorAddNewItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorAddNewItem.Click
        btnAdd.PerformClick()
    End Sub

    Private Sub txtEmpID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpID.TextChanged
        CType(bsEmps.Current, empp010).AccountFullName = String.Format("{0}{1}", txtEmpID.Text, IIf(String.IsNullOrEmpty(txtEmpName.Text), "", "[" & txtEmpName.Text & "]"))
        Dim strEmpID As String = Trim(txtEmpID.Text & "").ToLower
        If currentFormMode = BeautyBase.Factory.enuFormMode.Insert _
        AndAlso Trim(txtEmpID.Text & "").Length > 0 _
        AndAlso existingEmpIDs.Contains(strEmpID) Then

            ErrorProvider1.SetError(txtEmpID, "帳號已經存在")
        Else
            ErrorProvider1.SetError(txtEmpID, Nothing)
        End If

    End Sub

    Private Sub txtEmpName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpName.TextChanged
        CType(bsEmps.Current, empp010).AccountFullName = String.Format("{0}{1}", txtEmpID.Text, IIf(String.IsNullOrEmpty(txtEmpName.Text), "", "[" & txtEmpName.Text & "]"))
    End Sub

    Private Sub txtPass_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPass.TextChanged
        ErrorProvider1.SetError(txtPass, Nothing)
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If Not Emp.Permission("Emp", Emp.enuPermissionType.enable_delete) Then
            Factory.DeleteDeny()
            Exit Sub
        End If

        If lbxAccounts.SelectedIndices.Count > 0 Then
            Try
                Dim emp As empp010 = bsEmps.Current
                Dim strEmpID As String = emp.emp_id
                If strEmpID.ToLower() = "admin" Then
                    MessageBox.Show("管理員帳號不可被刪除", "系統警告")
                    Exit Sub
                ElseIf Trim(strEmpID.ToLower() & "") = Trim(CurrentUser.instance.LoginInfo.emp_id.ToLower() & "") Then
                    MessageBox.Show("不可刪除正在使用中的帳號", "系統警告")
                    Exit Sub
                End If
                If MessageBox.Show("你確定要永久刪除此帳號[" & strEmpID & "]?", "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If
                BeautyBase.Emp.DeleteEmpByEmpID(emp.emp_id)
                bsEmps.RemoveCurrent()
                SendMessage("刪除帳號 [" & strEmpID & "]完成", "")
            Catch ex As Exception
                SendMessage(ex.Message, "刪除失敗")
            End Try

        End If
    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorDeleteItem.Click
        btnDelete.PerformClick()
    End Sub

    Private Sub mnuDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDelete.Click
        btnDelete.PerformClick()
    End Sub

    Private Sub ExistingAccountsContextMenu_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles ExistingAccountsContextMenu.Opening
        If lbxAccounts.SelectedIndices.Count > 0 Then
            mnuDelete.Enabled = True
            Dim strEmpID As String = Trim(CType(bsEmps.Current, empp010).emp_id & "").ToLower()
            If strEmpID = BeautyBase.CurrentUser.instance.LoginInfo.emp_id Then
                mnuDelete.Enabled = False
            Else
                mnuDelete.Enabled = True
            End If
        Else
            mnuDelete.Enabled = False
        End If

    End Sub

    Private Sub btnUploadImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUploadImage.Click
        Dim addImg As New AddImage
        Dim imgObj As image_repository = ImageFactory.ImportImageWidthDialog
        If imgObj IsNot Nothing Then
            addImg.ImageObj = imgObj
            If addImg.ShowDialog = Windows.Forms.DialogResult.OK Then
                CType(bsEmps.Current, empp010).img_id = addImg.ImageObj.img_id
                pbxProfile.Image = Image.FromStream(New MemoryStream(addImg.ImageObj.image_content.ToArray()))
            End If
        End If

    End Sub

    Private Sub pbxProfile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbxProfile.Click
        If currentFormMode = enuFormMode.Edit OrElse currentFormMode = enuFormMode.Insert Then
            If Not String.IsNullOrEmpty(CType(bsEmps.Current, empp010).img_id) Then
                Dim frmAddImg As New AddImage
                frmAddImg.ImageObj = ImageFactory.GetImageByID(CType(bsEmps.Current, empp010).img_id)
                If frmAddImg.ShowDialog = Windows.Forms.DialogResult.OK Then
                    CType(bsEmps.Current, empp010).img_id = frmAddImg.ImageObj.img_id
                    pbxProfile.Image = Image.FromStream(New MemoryStream(frmAddImg.ImageObj.image_content.ToArray()))
                End If
            End If
        End If
    End Sub


    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub txtEmpCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpCode.TextChanged
        If bsEmps.Current IsNot Nothing Then
            CType(bsEmps.Current, empp010).emp_code = txtEmpCode.Text
        End If
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        availPositions = BeautyBase.Emp.GetAllPositions
        ExistingAccounts = BeautyBase.Emp.GetExistingAccounts
        Priorities = BeautyBase.Emp.GetAllPriorities
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          LoadAllPriorities()
                                          LoadExistingAccounts()
                                          BindingControls()
                                          currentFormMode = BeautyBase.Factory.enuFormMode.Display
                                          SetControlsMode(pnlContent)
                                          My.Forms.frmLoadingData.Hide()
                                      End Sub))
    End Sub

    'Dim strConn As String = RbdmsConfig.Config.GetItems("clinicConnectionString")
    ''' <summary>
    ''' 更新資料
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCAM.Click, btnSave.Click
        Try

            UpdateValidationCheck()

            If Not bwUpdate.IsBusy Then
                pb.ShowLoadingBar("更新員工資料中...")

                bwUpdate.RunWorkerAsync(CType(bsEmps.Current, empp010))
            End If

            
        Catch ex As Exception
            pb.Hide()
            If currentFormMode = enuFormMode.Insert Then
                SendMessage(ex.Message, "新增失敗")
            Else
                SendMessage(ex.Message, "更新失敗")
            End If

        End Try

    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim empInst As empp010 = e.Argument
        Dim rs As New ReturnStatus
        Try
            Dim dcs = Factory.GetDataColumns(ConnStr, "empp010")
            Dim EmpObj = Factory.CloneProperties(Of empp010)(dcs, empInst)
            Dim svrDate = Factory.ServerDateTime

            Select Case currentFormMode
                Case BeautyBase.Factory.enuFormMode.Insert

                    'Dim EmpObj As New BeautyDAL.empp010
                    'With empInst
                    '    EmpObj.emp_id = .emp_id
                    '    EmpObj.emp_code = .emp_code
                    '    EmpObj.emp_name = .emp_name
                    '    EmpObj.priority_id = .priority_id
                    '    EmpObj.birthday = .birthday
                    EmpObj.password = Factory.Encrypt(EmpObj.password)
                    '    EmpObj.img_id = .img_id
                    '    EmpObj.areacode_home = .areacode_home
                    '    EmpObj.phone_home = .phone_home
                    '    EmpObj.areacode_mobile = .areacode_mobile
                    '    EmpObj.phone_mobile = .phone_mobile
                    '    EmpObj.email = .email
                    '    EmpObj.address_current = .address_current
                    '    EmpObj.address_permanent = .address_permanent
                    '    EmpObj.zip_code_current = .zip_code_current
                    '    EmpObj.zip_code_permanent = .zip_code_permanent
                    '    EmpObj.contact_emergent = .contact_emergent
                    '    EmpObj.areacode_contact = .areacode_contact
                    '    EmpObj.phone_contact_emergent = .phone_contact_emergent
                    '    EmpObj.memo = .memo
                    EmpObj.create_date = svrDate
                    EmpObj.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                    '    EmpObj.boss_id = .boss_id
                    '    EmpObj.salary = .salary
                    '    EmpObj.account_disabled = .account_disabled
                    '    EmpObj.exclude_group_performance = .exclude_group_performance

                    'End With
                    rs = Emp.AddEmp(EmpObj)
                    If rs.IsSuccess Then
                        Dim ep As BeautyDAL.sec_EmpInPosition
                        Dim EmpInPosList As New List(Of sec_EmpInPosition)
                        For Each item In usrLoginInfo.Positions
                            ep = New BeautyDAL.sec_EmpInPosition
                            ep.emp_id = EmpObj.emp_id
                            ep.position_id = item.position_id
                            EmpInPosList.Add(ep)
                        Next
                        Dim emp_id As String = EmpObj.emp_id
                        rs = Emp.UpdateEmpInPositions(emp_id, EmpInPosList)
                    Else
                        Throw New Exception(rs.message)
                    End If

                Case BeautyBase.Factory.enuFormMode.Edit
                    Dim emp_id As String = CType(bsEmps.Current, empp010).emp_id
                    EmpObj.password = Factory.Encrypt(EmpObj.password)
                    rs = Emp.UpdateEmpInstance(EmpObj)
                    If rs.IsSuccess Then
                        Dim ep As BeautyDAL.sec_EmpInPosition
                        Dim EmpInPosList As New List(Of sec_EmpInPosition)
                        For Each item In usrLoginInfo.Positions
                            ep = New BeautyDAL.sec_EmpInPosition
                            ep.emp_id = usrLoginInfo.emp_id
                            ep.position_id = item.position_id
                            EmpInPosList.Add(ep)
                        Next
                        rs = Emp.UpdateEmpInPositions(emp_id, EmpInPosList)
                    Else
                        Throw New Exception(rs.message)
                    End If
            End Select
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        Try
            BeginInvoke(New MethodInvoker(Sub()

                                              pb.Hide()
                                              Dim rs As ReturnStatus = e.Result
                                              If rs.IsSuccess Then
                                                  Select Case currentFormMode
                                                      Case enuFormMode.Insert
                                                          SendMessage("新增完成", "")
                                                      Case Else
                                                          SendMessage("更新完成", "")
                                                  End Select

                                                  currentFormMode = BeautyBase.Factory.enuFormMode.Display
                                                  SetControlsMode(pnlContent)
                                                  IsDataDirty = False

                                                  cbxBoss.DataSource = CType(bsEmps.DataSource, List(Of empp010)).ToList()
                                                  cbxBoss.DisplayMember = "emp_name"
                                                  cbxBoss.ValueMember = "emp_id"
                                              Else
                                                  MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                                              End If
                                          End Sub))
        Catch ex As Exception
            If currentFormMode = enuFormMode.Insert Then
                SendMessage(ex.Message, "新增失敗")
            Else
                SendMessage(ex.Message, "更新失敗")
            End If
        End Try
        
    End Sub

    Private Function db() As Object
        Throw New NotImplementedException
    End Function

    Private Sub chkDisplayDisabledAccounts_CheckStateChanged(sender As Object, e As EventArgs) Handles chkDisplayDisabledAccounts.CheckStateChanged
        LoadEmpList()
    End Sub
End Class
