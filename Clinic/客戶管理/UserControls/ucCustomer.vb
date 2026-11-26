Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel
Imports Infragistics.Win

Public Class ucCustomer
    Enum enuOpenedFrom
        客戶資料建立
        其它
    End Enum

    Public OpenedFrom As enuOpenedFrom = enuOpenedFrom.其它

    Delegate Sub deleMessage(ByVal message As String, ByVal title As String)
    Event onSendMessage As deleMessage
    Sub SendMessage(ByVal msg As String, ByVal title As String)
        RaiseEvent onSendMessage(msg, title)
    End Sub

    Delegate Sub deleExecuteCompleted(ByVal sender As customer, ByVal formMode As Factory.enuFormMode, ByVal rs As ReturnStatus)
    Event onExecuteCompleted As deleExecuteCompleted

    Enum enuFormName
        Register
        ReserveTreatment
        HistoryTreatment
        AddTreatment
    End Enum

    Delegate Sub deleGotoForm(ByVal frmName As enuFormName)
    Event OnGoToForm As deleGotoForm

    Sub GoToForm(ByVal frmName As enuFormName)
        RaiseEvent OnGoToForm(frmName)
    End Sub

    Private _currentFormMode As BeautyBase.Factory.enuFormMode = Factory.enuFormMode.Create
    Public Property CurrentFormMode() As BeautyBase.Factory.enuFormMode
        Get
            Return _currentFormMode
        End Get
        Set(ByVal value As BeautyBase.Factory.enuFormMode)
            _currentFormMode = value
            Select Case value
                Case Factory.enuFormMode.Display
                    toolCustomer.Visible = True
                    Me.ScrollControlIntoView(toolCustomer)
                Case Factory.enuFormMode.Edit
                    toolCustomer.Visible = True
                    Me.ScrollControlIntoView(toolCustomer)

                Case Else
                    toolCustomer.Visible = False
            End Select
        End Set
    End Property

    Private _cust_obj As BeautyDAL.customer
    Public Property custObj() As BeautyDAL.customer
        Get
            Return _cust_obj
        End Get
        Set(ByVal value As BeautyDAL.customer)
            _cust_obj = value
        End Set
    End Property

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As System.ComponentModel.PropertyChangedEventArgs)
        mnuUpdate.Enabled = True
    End Sub
    WithEvents ucBirthday As New ucChineseDate
    Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        custObj = New customer
        bsCustomer.DataSource = custObj
        custObj.create_id = CurrentUser.instance.LoginInfo.emp_id
        custObj.create_date = DateTime.Now
        custObj.cat_code = "CUS"
        CurrentFormMode = Factory.enuFormMode.Create
        ucBirthday.Dock = DockStyle.Fill
        pnlBirthday.Controls.Add(ucBirthday)
    End Sub

    Sub New(ByVal cust_id As String)
        InitializeComponent()

        'custObj = CustFactory.instance.GetCustomer(cust_id)
        If custObj Is Nothing Then
            custObj = New customer
        End If
        bsCustomer.DataSource = custObj
        CurrentFormMode = Factory.enuFormMode.Edit
        ucBirthday.Dock = DockStyle.Fill
        pnlBirthday.Controls.Add(ucBirthday)
    End Sub

    Private Sub ucCustomer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitControls()
        BindingControls()
    End Sub

    Dim WithEvents imgViewer As New ucProfileViewer

    Sub OnImageChanged(ByVal img_id As String) Handles imgViewer.OnImageChanged
        custObj.img_id = img_id
    End Sub

    Sub InitControls()
        If Me.ParentForm IsNot Nothing AndAlso Me.ParentForm.GetType() Is GetType(frmCustProfile) Then
            mnuClose.Visible = True
        Else
            mnuClose.Visible = False
        End If
        pnlPhoto.Controls.Clear()
        imgViewer.Width = pnlPhoto.Width
        imgViewer.Dock = DockStyle.Fill
        pnlPhoto.Controls.Add(imgViewer)

        Dim dicObj As Dictionary(Of String, Object) = CustFactory.instance.GetCustomerControlsLookup
        If dicObj.ContainsKey("bloodtype") Then
            cbxBloodType.DisplayMember = "blood_type"
            cbxBloodType.ValueMember = "blood_type"
            cbxBloodType.DataSource = dicObj("bloodtype")
        End If

        If dicObj.ContainsKey("category") Then
            cbxCategory.DisplayMember = "cust_cat_name"
            cbxCategory.ValueMember = "cat_code"
            cbxCategory.DataSource = dicObj("category")
            For Each item In cbxCategory.Items
                For i As Integer = 0 To CType(dicObj("category"), List(Of customer_category)).Count - 1
                    If item.DataValue = CType(dicObj("category"), List(Of customer_category))(i).cat_code Then
                        item.Tag = CType(dicObj("category"), List(Of customer_category))(i).is_num_gen
                    End If
                Next
            Next
        End If

        If dicObj.ContainsKey("marital") Then
            cbxMarital.DisplayMember = "marital_status"
            cbxMarital.ValueMember = "marital_status"
            cbxMarital.DataSource = dicObj("marital")
        End If

        If dicObj.ContainsKey("gender") Then
            cbxSex.DisplayMember = "description"
            cbxSex.ValueMember = "sex"
            cbxSex.DataSource = dicObj("gender")
        End If

        If dicObj.ContainsKey("insurancemethod") Then
            cbxInsuranceMathod.DisplayMember = "insurance_name"
            cbxInsuranceMathod.ValueMember = "insurance_type"
            cbxInsuranceMathod.DataSource = dicObj("insurancemethod")
        End If

        If dicObj.ContainsKey("sources") Then
            cbxSourceFrom.DisplayMember = "source"
            cbxSourceFrom.ValueMember = "source"
            cbxSourceFrom.DataSource = dicObj("sources")
        End If
        If dicObj.ContainsKey("reasons") Then
            cbxCustomerReason.DisplayMember = "reason"
            cbxCustomerReason.ValueMember = "reason"
            cbxCustomerReason.DataSource = dicObj("reasons")
        End If
        'cbxCategory.Focus()

        Dim sourceList = CustFactory.instance.GetCustomerSources
        cboSourceFrom.DataSource = sourceList
        cboSourceFrom.DisplayMember = "source"
        cboSourceFrom.ValueMember = "source"

        Select Case CurrentFormMode
            Case Factory.enuFormMode.Insert
            Case Else
                cbxCategory.ReadOnly = True
        End Select
    End Sub

    Sub ClearDataBindings(ctrl As Control)
        ctrl.DataBindings.Clear()
        For Each item As Control In ctrl.Controls
            ClearDataBindings(item)
        Next
    End Sub
    Sub BindingControls()
        txtCustID.DataBindings.Add(New Binding("text", bsCustomer, "cust_id"))
        txtPID.DataBindings.Add(New Binding("text", bsCustomer, "national_id"))
        txtCustName.DataBindings.Add(New Binding("text", bsCustomer, "cust_name"))
        txtZipCode.DataBindings.Add(New Binding("text", bsCustomer, "zip_code"))
        txtAddress.DataBindings.Add(New Binding("text", bsCustomer, "address"))
        txtPhoneHome.DataBindings.Add(New Binding("text", bsCustomer, "phone_home"))
        txtPhoneMobile.DataBindings.Add(New Binding("text", bsCustomer, "phone_mobile"))
        txtPhoneWork.DataBindings.Add(New Binding("text", bsCustomer, "phone_work"))
        txtAllergicMed.DataBindings.Add(New Binding("text", bsCustomer, "allergic_medicines"))
        txtRemark.DataBindings.Add(New Binding("text", bsCustomer, "remark"))
        txtEmail.DataBindings.Add(New Binding("text", bsCustomer, "email"))

        chkDisability.DataBindings.Add(New Binding("Checked", bsCustomer, "pp_disability", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkFuInsurance.DataBindings.Add(New Binding("Checked", bsCustomer, "pp_fu_insurance", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkMedAllergic.DataBindings.Add(New Binding("Checked", bsCustomer, "med_allergic", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkServeAnxious.DataBindings.Add(New Binding("Checked", bsCustomer, "serve_anxious_med", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkVeteran.DataBindings.Add(New Binding("Checked", bsCustomer, "pp_veteran", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkAccountDisabled.DataBindings.Add(New Binding("Checked", bsCustomer, "account_disabled", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkIsReferral.DataBindings.Add(New Binding("Checked", bsCustomer, "IsReferral", True, DataSourceUpdateMode.OnPropertyChanged, False))
        'custObj.IsReferral

        chkPortraitContract.DataBindings.Add(New Binding("Checked", bsCustomer, "PortraitContract", True, DataSourceUpdateMode.OnPropertyChanged, False))
        txtPortraitContractDescription.DataBindings.Add(New Binding("text", bsCustomer, "PortraitContractDescription", True, DataSourceUpdateMode.OnPropertyChanged))
        txtPortraitOperationName.DataBindings.Add(New Binding("text", bsCustomer, "PortraitOperationName", True, DataSourceUpdateMode.OnPropertyChanged))

        txtHeight.DataBindings.Add(New Binding("text", bsCustomer, "height", True, DataSourceUpdateMode.OnPropertyChanged))
        txtWeight.DataBindings.Add(New Binding("text", bsCustomer, "weight", True, DataSourceUpdateMode.OnPropertyChanged))

        ucBirthday.DataBindings.Add(New Binding("value", bsCustomer, "birthday", True, DataSourceUpdateMode.OnPropertyChanged, Nothing))
        dtpDisabilityExpire.DataBindings.Add(New Binding("value", bsCustomer, "pp_disability_expire", True, DataSourceUpdateMode.OnPropertyChanged))
        dtpInitDate.DataBindings.Add(New Binding("value", bsCustomer, "init_treatment_date", True, DataSourceUpdateMode.OnPropertyChanged, DBNull.Value))
        dtpCreateDate.DataBindings.Add(New Binding("value", bsCustomer, "create_date", True, DataSourceUpdateMode.OnPropertyChanged, DBNull.Value))
        dtpFrequenterDate.DataBindings.Add(New Binding("value", bsCustomer, "frequenter_date", True, DataSourceUpdateMode.OnPropertyChanged, DBNull.Value))

        cbxCustomerReason.DataBindings.Add(New Binding("value", bsCustomer, "reason_absent"))
        cbxCategory.DataBindings.Add(New Binding("value", bsCustomer, "cat_code"))

        cbxBloodType.DataBindings.Add(New Binding("Value", bsCustomer, "blood_type"))
        cbxInsuranceMathod.DataBindings.Add(New Binding("Value", bsCustomer, "insurance_type"))
        cbxMarital.DataBindings.Add(New Binding("Value", bsCustomer, "marital_status"))
        cbxSex.DataBindings.Add(New Binding("Value", bsCustomer, "sex"))

        imgViewer.DataBindings.Add(New Binding("cust_id", bsCustomer, "cust_id"))

        'txtSourceOther.DataBindings.Add("text", bsCustomer, "source_from_other", True, DataSourceUpdateMode.OnPropertyChanged, Nothing)
        dtpLastMC.DataBindings.Add("Value", bsCustomer, "mc_last_date", True, DataSourceUpdateMode.OnPropertyChanged, Nothing)
        txtSleepHour.DataBindings.Add("Value", bsCustomer, "sleep_hour", True, DataSourceUpdateMode.OnPropertyChanged, Nothing)
        txtMCdays.DataBindings.Add("Value", bsCustomer, "mc_days", True, DataSourceUpdateMode.OnPropertyChanged, Nothing)

        chkSkinDisease1.DataBindings.Add(New Binding("Checked", bsCustomer, "skin_disease1", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkSkinDisease2.DataBindings.Add(New Binding("Checked", bsCustomer, "skin_disease2", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkSkinDisease3.DataBindings.Add(New Binding("Checked", bsCustomer, "skin_disease3", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkSkinDisease4.DataBindings.Add(New Binding("Checked", bsCustomer, "skin_disease4", True, DataSourceUpdateMode.OnPropertyChanged, False))
        chkSkinDisease5.DataBindings.Add(New Binding("Checked", bsCustomer, "skin_disease5", True, DataSourceUpdateMode.OnPropertyChanged, False))

        chkHealthDisease1.DataBindings.Add("Checked", bsCustomer, "health_disease1", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkHealthDisease2.DataBindings.Add("Checked", bsCustomer, "health_disease2", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkHealthDisease3.DataBindings.Add("Checked", bsCustomer, "health_disease3", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkHealthDisease4.DataBindings.Add("Checked", bsCustomer, "health_disease4", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkHealthDisease5.DataBindings.Add("Checked", bsCustomer, "health_disease5", True, DataSourceUpdateMode.OnPropertyChanged, False)
        txtHealthDisease6.DataBindings.Add("Value", bsCustomer, "health_status_other", True, DataSourceUpdateMode.OnPropertyChanged, "")

        chkImproveDehydrate.DataBindings.Add("Checked", bsCustomer, "improve_dehydrate", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImproveWrinkle.DataBindings.Add("Checked", bsCustomer, "improve_wrinkle", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImproveAllergy.DataBindings.Add("Checked", bsCustomer, "improve_allergy", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImproveAcne.DataBindings.Add("Checked", bsCustomer, "improve_acne", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImprovePore.DataBindings.Add("Checked", bsCustomer, "improve_pore", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImprovePock.DataBindings.Add("Checked", bsCustomer, "improve_pock", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImproveNevus.DataBindings.Add("Checked", bsCustomer, "improve_nevus", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImproveSpot.DataBindings.Add("Checked", bsCustomer, "improve_spot", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkImproveDarkSkin.DataBindings.Add("Checked", bsCustomer, "improve_darkskin", True, DataSourceUpdateMode.OnPropertyChanged, False)
        txtImproveOthers.DataBindings.Add("Value", bsCustomer, "improve_others", True, DataSourceUpdateMode.OnPropertyChanged, "")

        custObj = bsCustomer.Current
        cboSourceFrom.DataBindings.Add("Value", bsCustomer, "source_from", True, DataSourceUpdateMode.OnPropertyChanged)
        chkSpecialGuest.DataBindings.Add("Checked", bsCustomer, "special_guest", True, DataSourceUpdateMode.OnPropertyChanged, False)

        txtSpecialSaleRate.DataBindings.Add("Text", bsCustomer, "special_sale_rate", True, DataSourceUpdateMode.OnPropertyChanged)

        txtReferCustomerName.DataBindings.Add("Text", bsCustomer, "ReferCustomerName", True, DataSourceUpdateMode.OnPropertyChanged)
        txtReferCustomerID.DataBindings.Add("Text", bsCustomer, "ReferCustomerID", True, DataSourceUpdateMode.OnPropertyChanged)

        chkFromEditor.DataBindings.Add(New Binding("Checked", bsCustomer, "FromEditor", True, DataSourceUpdateMode.OnPropertyChanged, False))
        txtFromEditorName.DataBindings.Add(New Binding("text", bsCustomer, "FromEditorName", True, DataSourceUpdateMode.OnPropertyChanged))


        chkDocDisposed.DataBindings.Add("Checked", bsCustomer, "doc_disposed", True, DataSourceUpdateMode.OnPropertyChanged, False)
        chkDocRetained.DataBindings.Add("Checked", bsCustomer, "doc_retained", True, DataSourceUpdateMode.OnPropertyChanged, False)
        txtDocRetainedReason.DataBindings.Add(New Binding("text", bsCustomer, "doc_retained_reason", True, DataSourceUpdateMode.OnPropertyChanged))
        txtRetainedUser.DataBindings.Add(New Binding("text", bsCustomer, "doc_retained_user", True, DataSourceUpdateMode.OnPropertyChanged))
        txtRetainedDate.DataBindings.Add(New Binding("text", bsCustomer, "doc_retained_date", True, DataSourceUpdateMode.OnPropertyChanged))
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Public Sub ExecuteAction()
        Dim rs As New ReturnStatus
        Try
            custObj.toc_id = imgViewer.toc_id
            custObj.cust_name = txtCustName.Value
            custObj.national_id = txtPID.Value
            custObj.zip_code = txtZipCode.Value
            custObj.address = txtAddress.Value
            custObj.phone_home = txtPhoneHome.Text
            custObj.phone_mobile = txtPhoneMobile.Text
            custObj.phone_work = txtPhoneWork.Text
            custObj.cust_cat_name = cbxCategory.Text
            If Not IsNothing(txtHeight.Value) Then
                custObj.height = Convert.ToDecimal(txtHeight.Value)
            End If
            If Not IsNothing(txtWeight.Value) Then
                custObj.weight = Convert.ToDecimal(txtWeight.Value)
            End If
            custObj.allergic_medicines = txtAllergicMed.Value
            custObj.remark = txtRemark.Value
            custObj.email = txtEmail.Value
            custObj.reason_absent = cbxCustomerReason.Value

            SaveUnbindControls()
            If cbxCategory.SelectedIndex < 0 Then
                Factory.ShowBalloonTip("客戶必須指定一個類別")
                rs.message = "客戶必須指定一個類別"
                rs.IsSuccess = False
                Exit Sub
            End If
            If String.IsNullOrEmpty(Trim(txtCustName.Text & "")) Then
                Factory.ShowBalloonTip("客戶姓名必須填寫")
                rs.message = "客戶姓名必須填寫"
                rs.IsSuccess = False
                ErrorProvider1.SetError(txtCustName, "客戶姓名必須填寫")
                Exit Sub
            Else
                ErrorProvider1.SetError(txtCustName, Nothing)
            End If

            Dim strPID As String = txtPID.Value
            If Not String.IsNullOrEmpty(strPID) Then
                Dim strCustID As String = txtCustID.Text
                If CustFactory.instance.CheckExistingPID(strCustID, strPID) Then
                    ErrorProvider1.SetError(txtPID, "身份證號碼已存在")
                    Factory.ShowBalloonTip(String.Format("身份證號碼 [{0}] 已經存在!!", strPID), "身份證號碼重覆")
                    rs.IsSuccess = False
                    rs.message = String.Format("身份證號碼 [{0}] 已經存在!!", strPID)
                    Exit Sub
                Else
                    ErrorProvider1.SetError(txtPID, Nothing)
                End If
            End If

            If Not custObj.IsReferral.HasValue Then
                custObj.IsReferral = False
            End If

            If custObj.IsReferral.HasValue AndAlso custObj.IsReferral.Value Then
                If String.IsNullOrEmpty(custObj.ReferCustomerID) Then
                    MessageBox.Show("客戶介紹己勾選, 必須指定介紹的客戶帳號", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
            End If

            If custObj.FromEditor.HasValue AndAlso custObj.FromEditor.Value Then
                If String.IsNullOrEmpty(custObj.FromEditorName) Then
                    MessageBox.Show("[來自小編]己勾選, 必須指定一位小編", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
            End If

            Select Case CurrentFormMode
                Case Factory.enuFormMode.Insert
                    Try

                        Dim svrDate = Factory.ServerDateTime


                        'If custObj.IsReferral Then
                        '    If Not custObj.frequenter_date.HasValue Then
                        '        custObj.is_frequenter = True
                        '        custObj.frequenter_date = custObj.create_date
                        '    Else
                        '        If custObj.frequenter_date.Value > svrDate Then
                        '            custObj.frequenter_date = svrDate
                        '        End If
                        '    End If
                        'Else
                        '    Select Case CurrentFormMode
                        '        Case Factory.enuFormMode.Insert
                        '            custObj.is_frequenter = False
                        '            custObj.frequenter_date = Nothing
                        '    End Select
                        'End If

                        custObj.is_frequenter = False
                        custObj.frequenter_date = Nothing

                        '判斷客戶資料是否已存在(以客戶姓名/
                        Dim strCustName As String = custObj.cust_name
                        Dim dob As Object = Nothing
                        If custObj.birthday.HasValue Then
                            dob = custObj.birthday
                        End If
                        If CustFactory.instance.CheckExistCust(Nothing, strCustName) Then
                            ErrorProvider1.SetError(txtCustName, "此客戶相同姓名已經存在" & vbCrLf & "建議在姓名後面加上編號")
                            Factory.ShowBalloonTip("客戶姓名已經存在!!", "客戶資料已存在")
                            rs.IsSuccess = False
                            rs.message = "客戶姓名已經存在!!"
                            Exit Sub
                        Else
                            ErrorProvider1.SetError(txtCustName, Nothing)
                        End If

                        '肖像權有勾選的話, 手術項目必須填寫
                        If custObj.PortraitContract.HasValue AndAlso custObj.PortraitContract.Value _
                            AndAlso String.IsNullOrEmpty(custObj.PortraitOperationName) Then
                            ErrorProvider1.SetError(txtPortraitOperationName, "必須填寫肖像權使用的手術項目")
                            Factory.ShowBalloonTip("必須填寫肖像權使用的手術項目", "系統提示")
                            rs.IsSuccess = False
                            rs.message = "必須填寫肖像權使用的手術項目"
                            Exit Sub
                        Else
                            ErrorProvider1.SetError(txtPortraitOperationName, Nothing)
                        End If

                        '取得客戶編號
                        If cbxCategory.SelectedItem.Tag <> True Then
                            custObj.cust_id = Factory.GetNextNum("CUS")
                        Else
                            custObj.cust_id = Factory.GetNextNum(cbxCategory.Value)
                        End If

                        If Not bwUpdate.IsBusy Then
                            pb.ShowLoadingBar("新增客戶資料中...")
                            bwUpdate.RunWorkerAsync()
                        End If

                    Catch ex As Exception
                        rs.IsSuccess = False
                        rs.message = ex.Message
                        SendMessage(ex.Message, "客戶新增失敗")
                    End Try
                Case Factory.enuFormMode.Edit
                    Try

                        custObj.update_id = CurrentUser.instance.LoginInfo.emp_id
                        custObj.update_date = DateTime.Now
                        If CustFactory.instance.CheckExistCust(custObj.cust_id, custObj.cust_name) Then
                            ErrorProvider1.SetError(txtCustName, "此客戶相同姓名已經存在" & vbCrLf & "建議在姓名後面加上編號")
                            Factory.ShowBalloonTip("客戶姓名已經存在!!", "客戶資料已存在")
                            rs.IsSuccess = False
                            rs.message = "客戶姓名已經存在!!"
                            txtCustName.SelectAll()
                            Exit Sub
                        Else
                            ErrorProvider1.SetError(txtCustName, Nothing)
                        End If

                        '肖像權有勾選的話, 手術項目必須填寫
                        If custObj.PortraitContract.HasValue AndAlso custObj.PortraitContract.Value _
                            AndAlso String.IsNullOrEmpty(custObj.PortraitOperationName) Then
                            ErrorProvider1.SetError(txtPortraitOperationName, "必須填寫肖像權使用的手術項目")
                            Factory.ShowBalloonTip("必須填寫肖像權使用的手術項目", "系統提示")
                            rs.IsSuccess = False
                            rs.message = "必須填寫肖像權使用的手術項目"
                            Exit Sub
                        Else
                            ErrorProvider1.SetError(txtPortraitOperationName, Nothing)
                        End If

                        If Not bwUpdate.IsBusy Then
                            pb.ShowLoadingBar("儲存變更中...")
                            bwUpdate.RunWorkerAsync()
                        End If
                    Catch ex As Exception
                        rs.IsSuccess = False
                        rs.message = ex.Message
                        SendMessage(ex.Message, "客戶更新失敗")

                    End Try
            End Select

            cbxCategory.ReadOnly = True
        Catch ex As Exception
        End Try

    End Sub

    Private Sub txtHeight_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            CType(sender, TextBox).CausesValidation = False
            custObj.height = Nothing
            ErrorProvider1.SetError(sender, Nothing)
        Else
            CType(sender, TextBox).CausesValidation = True
            If Decimal.TryParse(CType(sender, TextBox).Text, Nothing) Then
                ErrorProvider1.SetError(sender, Nothing)
            Else
                ErrorProvider1.SetError(sender, "請輸入數字")
            End If
        End If

    End Sub

    Private Sub txtWeight_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If String.IsNullOrEmpty(CType(sender, TextBox).Text) Then
            CType(sender, TextBox).CausesValidation = False
            custObj.weight = Nothing
            ErrorProvider1.SetError(sender, Nothing)
        Else
            CType(sender, TextBox).CausesValidation = True
            If Decimal.TryParse(CType(sender, TextBox).Text, Nothing) Then
                ErrorProvider1.SetError(sender, Nothing)
            Else
                ErrorProvider1.SetError(sender, "請輸入數字")
            End If
        End If


    End Sub

    Public Sub LoadCustomer()
        '    custObj = CustFactory.instance.GetCustomer(cust_id)
        pb.ShowLoadingBar(LangTo("載入客戶資料中"))
        Try
            If custObj Is Nothing Then
                custObj = New customer
                cbxCategory.ReadOnly = False
            End If
            ClearDataBindings(Me)
            bsCustomer.DataSource = custObj

            If custObj.birthday Is Nothing Then
                ucBirthday.value = Nothing
            End If

            BindingControls()

            Factory.SetControlsModeByAction(Factory.enuControlAction.write, Me, txtCustID)
            AddHandler CType(custObj, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
            mnuUpdate.Enabled = False
            LoadInit()
            'txtCustName.Focus()
            LoadUnbindControls()
        Catch ex As Exception
        Finally
            pb.Hide()
        End Try

    End Sub
    Public Property CustID As String
    Public Sub LoadCustomer(ByVal cust_id As String)
        '    custObj = CustFactory.instance.GetCustomer(cust_id)
        CustID = cust_id
        pb.ShowLoadingBar(LangTo("載入客戶資料中"))
        bwLoadCustomerInfo.RunWorkerAsync()


    End Sub

    Public Sub LoadCustomer(ByVal cust_Obj As customer)
        custObj = cust_Obj
        CurrentCustomer.instance.LoadCustomerInfo(custObj.cust_id)
        cbxCategory.ReadOnly = True

        bsCustomer.DataSource = cust_Obj
        Factory.SetControlsModeByAction(Factory.enuControlAction.write, Me, txtCustID)
        LoadInit()
        txtCustID.Focus()

        LoadUnbindControls()
    End Sub

    Sub LoadUnbindControls()
        Dim cust As customer = bsCustomer.DataSource

        chkSpecialGuest.DataBindings.Clear()
        txtSpecialSaleRate.DataBindings.Clear()

        chkSpecialGuest.DataBindings.Add("Checked", custObj, "special_guest", True, DataSourceUpdateMode.OnPropertyChanged, False)
        txtSpecialSaleRate.DataBindings.Add("Text", custObj, "special_sale_rate", True, DataSourceUpdateMode.OnPropertyChanged)

        '消息來源
        cboSourceFrom.DataBindings.Clear()
        cboSourceFrom.DataBindings.Add("Value", custObj, "source_from", True, DataSourceUpdateMode.OnPropertyChanged)
        'For Each item In pnlSourceFrom.Controls
        '    If item.GetType() Is GetType(RadioButton) Then
        '        If CType(item, RadioButton).Text = cust.source_from Then
        '            CType(item, RadioButton).Checked = True
        '            Exit For
        '        Else
        '            CType(item, RadioButton).Checked = False
        '        End If
        '    End If
        'Next

        '睡眠狀態
        For Each item In pnlSleep.Controls
            If item.GetType() Is GetType(RadioButton) Then
                If CType(item, RadioButton).Text = cust.sleep_status Then
                    CType(item, RadioButton).Checked = True
                    Exit For
                Else
                    CType(item, RadioButton).Checked = False
                End If
            End If
        Next

        If Not cust.sleep_hour.HasValue Then
            txtSleepHour.Value = 8
        End If
        If Not cust.mc_days.HasValue Then
            txtMCdays.Value = 28
        End If

        '消化排便
        For Each item In pnlDiet.Controls
            If item.GetType() Is GetType(RadioButton) Then
                If CType(item, RadioButton).Text = cust.bowel_movement Then
                    CType(item, RadioButton).Checked = True
                    Exit For
                Else
                    CType(item, RadioButton).Checked = False
                End If
            End If
        Next

        '排尿狀態
        For Each item In pnlUrinate.Controls
            If item.GetType() Is GetType(RadioButton) Then
                If CType(item, RadioButton).Text = cust.urinate Then
                    CType(item, RadioButton).Checked = True
                    Exit For
                Else
                    CType(item, RadioButton).Checked = False
                End If
            End If
        Next

        'With CType(bsCustomer.DataSource, customer)
        '    chkSkinDisease1.Checked = .skin_disease1
        '    chkSkinDisease2.Checked = .skin_disease2
        '    chkSkinDisease3.Checked = .skin_disease3
        '    chkSkinDisease4.Checked = .skin_disease4
        '    chkSkinDisease5.Checked = .skin_disease5
        'End With

        'chkHealthDisease1.DataBindings.Add("Checked", bsCustomer, "health_disease1", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkHealthDisease2.DataBindings.Add("Checked", bsCustomer, "health_disease2", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkHealthDisease3.DataBindings.Add("Checked", bsCustomer, "health_disease3", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkHealthDisease4.DataBindings.Add("Checked", bsCustomer, "health_disease4", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkHealthDisease5.DataBindings.Add("Checked", bsCustomer, "health_disease5", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtHealthDisease6.DataBindings.Add("Value", bsCustomer, "health_status_other", True, DataSourceUpdateMode.OnPropertyChanged)

        'chkImproveDehydrate.DataBindings.Add("Checked", bsCustomer, "improve_dehydrate", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImproveWrinkle.DataBindings.Add("Checked", bsCustomer, "improve_wrinkle", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImproveAllergy.DataBindings.Add("Checked", bsCustomer, "improve_allergy", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImproveAcne.DataBindings.Add("Checked", bsCustomer, "improve_acne", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImprovePore.DataBindings.Add("Checked", bsCustomer, "improve_pore", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImprovePock.DataBindings.Add("Checked", bsCustomer, "improve_pock", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImproveNevus.DataBindings.Add("Checked", bsCustomer, "improve_nevus", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImproveSpot.DataBindings.Add("Checked", bsCustomer, "improve_spot", True, DataSourceUpdateMode.OnPropertyChanged)
        'chkImproveDarkSkin.DataBindings.Add("Checked", bsCustomer, "improve_darkskin", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtImproveOthers.DataBindings.Add("Value", bsCustomer, "improve_others", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Sub SaveUnbindControls()
        Dim cust As customer = bsCustomer.DataSource
        Dim retVal As String = Nothing
        ''消息來源
        'For Each item In pnlSourceFrom.Controls
        '    If item.GetType() Is GetType(RadioButton) Then
        '        If CType(item, RadioButton).Checked Then
        '            retVal = CType(item, RadioButton).Text
        '            Exit For
        '        End If
        '    End If
        'Next
        'cust.source_from = retVal

        '睡眠狀態
        retVal = Nothing
        For Each item In pnlSleep.Controls
            If item.GetType() Is GetType(RadioButton) Then
                If CType(item, RadioButton).Checked Then
                    retVal = CType(item, RadioButton).Text
                    Exit For
                End If
            End If
        Next
        cust.sleep_status = retVal

        '消化排便
        retVal = Nothing
        For Each item In pnlDiet.Controls
            If item.GetType() Is GetType(RadioButton) Then
                If CType(item, RadioButton).Checked Then
                    retVal = CType(item, RadioButton).Text
                    Exit For
                End If
            End If
        Next
        cust.bowel_movement = retVal

        '排尿狀態
        retVal = Nothing
        For Each item In pnlUrinate.Controls
            If item.GetType() Is GetType(RadioButton) Then
                If CType(item, RadioButton).Checked Then
                    retVal = CType(item, RadioButton).Text
                    Exit For
                End If
            End If
        Next
        cust.urinate = retVal

        With CType(bsCustomer.DataSource, customer)
            .skin_disease1 = chkSkinDisease1.Checked
            .skin_disease2 = chkSkinDisease2.Checked
            .skin_disease3 = chkSkinDisease3.Checked
            .skin_disease4 = chkSkinDisease4.Checked
            .skin_disease5 = chkSkinDisease5.Checked
        End With
    End Sub

    Sub LoadInit()
        Dim strPID As String = txtPID.Value
        Dim strCustID As String = txtCustID.Text
        If Not String.IsNullOrEmpty(strPID) Then
            If CustFactory.instance.CheckExistingPID(strCustID, strPID) Then
                ErrorProvider1.SetError(txtPID, "身份證號碼已存在")
            Else
                ErrorProvider1.SetError(txtPID, Nothing)
            End If
        End If

        '允許修改
        'If custObj IsNot Nothing Then
        '    If custObj.ord010s IsNot Nothing Then
        '        If custObj.ord010s.Count = 0 Then
        '            chkIsReferral.Enabled = True
        '            btnCustomerList.Enabled = True
        '        Else
        '            chkIsReferral.Enabled = False
        '            btnCustomerList.Enabled = False
        '        End If
        '    End If
        'End If
    End Sub

    Private Sub ToolStripButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton4.Click
        If Not Emp.Permission("CureHist", Emp.enuPermissionType.enable_insert) Then
            Factory.InsertDeny()
            Exit Sub
        End If

        'GoToForm(enuFormName.AddTreatment)
        orderHeader = Nothing
        orderItems = Nothing
        prodItems = Nothing
        orderPayments = Nothing

        Dim frm As New frmTreatSuggest
        CurrentCustomer.instance.LoadCustomerInfo(custObj.cust_id)
        OrderFactory.CurrentFormMode = Factory.enuFormMode.Create

        frm.ShowUserControl(frmTreatSuggest.enuTreatMode.Agreement)
        frm.Show(My.Forms.main)
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTreatmentHistory.Click
        If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_access) Then
            Factory.AccessDeny()
            Exit Sub
        End If

        Dim frm As New FrmTreatSearch
        frm.ShowTherapyHistory(custObj.cust_id)
    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAppointment.Click
        If Not Emp.Permission("App", Emp.enuPermissionType.enable_access) Then
            Factory.AccessDeny()
            Exit Sub
        End If

        My.Forms.frmAppointment.SetCurrentCustomer(custObj)
        My.Forms.frmAppointment.Show(My.Forms.main)
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        GoToForm(enuFormName.Register)
    End Sub

    Private Sub bsCustomer_CurrentItemChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bsCustomer.CurrentItemChanged

    End Sub

    Private Sub mnuUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuUpdate.Click
        If Not Emp.Permission("cust", Emp.enuPermissionType.enable_modify) Then
            Factory.ModifyDeny()
            Exit Sub
        End If
        ExecuteAction()
    End Sub

    Private Sub mnuOrderList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuOrderList.Click
        If Not Emp.Permission("CustTran", Emp.enuPermissionType.enable_access) Then
            Factory.AccessDeny()
            Exit Sub
        End If
        Dim frm As New FrmOrderSearch

        frm.SearchOrders(custObj.cust_id)
        frm.Show(My.Forms.main)
    End Sub

    Private Sub txtCustName_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustName.ValueChanged
        Dim cust_name As String = txtCustName.Value
        Dim cust_id As String = custObj.cust_id
        custObj.cust_name = cust_name
        If Not String.IsNullOrEmpty(cust_name) Then
            If CustFactory.instance.CheckExistCust(cust_id, cust_name) Then
                ErrorProvider1.SetError(txtCustName, "此客戶相同姓名已經存在" & vbCrLf & "建議在姓名後面加上編號")
                txtCustName.SelectAll()
            Else
                ErrorProvider1.SetError(txtCustName, Nothing)
            End If
        Else
            ErrorProvider1.SetError(txtCustName, Nothing)
        End If
    End Sub

    Private Sub txtPID_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        custObj.national_id = txtPID.Value
        '    Dim strPID As String = txtPID.Value
        '    Dim strCustID As String = txtCustID.Text
        '    If Not String.IsNullOrEmpty(strPID) Then
        '        If CustFactory.instance.CheckExistingPID(strCustID, strPID) Then
        '            ErrorProvider1.SetError(txtPID, "身份證號碼已存在")
        '        Else
        '            ErrorProvider1.SetError(txtPID, Nothing)
        '        End If
        '    End If
    End Sub

    Private Sub txtZipCode_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtZipCode.ValueChanged
        If custObj IsNot Nothing Then
            custObj.zip_code = txtZipCode.Text
        End If

    End Sub

    Private Sub txtAddress_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAddress.ValueChanged
        If custObj IsNot Nothing Then
            custObj.address = txtAddress.Text
        End If

    End Sub

    Private Sub txtPhoneHome_MaskChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinMaskedEdit.MaskChangedEventArgs) Handles txtPhoneHome.MaskChanged
        If custObj IsNot Nothing Then
            custObj.phone_home = txtPhoneHome.Text
        End If
    End Sub

    Private Sub txtPhoneWork_MaskChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinMaskedEdit.MaskChangedEventArgs) Handles txtPhoneWork.MaskChanged
        If custObj IsNot Nothing Then
            custObj.phone_work = txtPhoneWork.Text
        End If

    End Sub

    Private Sub txtPhoneMobile_MaskChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinMaskedEdit.MaskChangedEventArgs) Handles txtPhoneMobile.MaskChanged
        If custObj IsNot Nothing Then
            custObj.phone_mobile = txtPhoneMobile.Text
        End If
    End Sub

    Private Sub txtEmail_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmail.ValueChanged, txtPortraitOperationName.ValueChanged
        If custObj IsNot Nothing Then
            custObj.email = txtEmail.Value
        End If
    End Sub

    Private Sub btnAddrGen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddrGen.Click
        Dim frm As New frmAddrGen
        If frm.ShowDialog(Me) = DialogResult.OK Then
            txtZipCode.Text = frm.zip_code
            txtAddress.Text = frm.full_address
        End If
        frm.Dispose()
    End Sub

    Private Sub cbxCategory_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCategory.ValueChanged
        'custObj.cust_cat_name = cbxCategory.Text
        custObj.cat_code = cbxCategory.Value
    End Sub

    Private Sub cbxSex_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxSex.ValueChanged
        custObj.sex = cbxSex.Value
    End Sub

    Private Sub cbxInsuranceMathod_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxInsuranceMathod.ValueChanged
        custObj.insurance_type = cbxInsuranceMathod.Value
    End Sub

    Private Sub cbxMarital_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxMarital.ValueChanged
        custObj.marital_status = cbxMarital.Value
    End Sub

    Private Sub cbxBloodType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxBloodType.ValueChanged
        custObj.blood_type = cbxBloodType.Value
    End Sub

    Private Sub btnCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnPurchaseOrderList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchaseOrderList.Click
        If Not Emp.Permission("CustOrder", Emp.enuPermissionType.enable_access) Then
            Factory.AccessDeny()
            Exit Sub
        End If

        Dim frm As New frmProdOrderDetail
        frm.custObj = custObj
        frm.FormMode = frmProdOrderDetail.enuFormMode.create
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim frmViewer As New ReportViewer(frm.orderObj.orderP_num, ReportViewer.enuFormName.ProdOrder)
            frmViewer.Show(Me)
        End If
    End Sub

    Private Sub txtRemark_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRemark.ValueChanged
        If custObj IsNot Nothing Then
            custObj.remark = txtRemark.Value
        End If
    End Sub

    Private Sub mnuConsult_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuConsult.Click
        If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access) Then
            Factory.AccessDeny()
            Exit Sub
        End If
        Dim frm As New FrmCustomerConsult
        frm.cust_id = custObj.cust_id
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnSource_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSource.Click
        Dim frm As New frmCustomerSource
        If frm.ShowDialog(Me) = DialogResult.OK Then
            cbxSourceFrom.DataSource = frm.sourceObj.Where(Function(p) Not p.deleted).ToList()
            cbxSourceFrom.DisplayMember = "source"
            cbxSourceFrom.ValueMember = "source"
        End If
        frm.Dispose()
    End Sub

    Private Sub cbxSourceFrom_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxSourceFrom.ValueChanged
        'custObj.source_from = cbxSourceFrom.Value
    End Sub

    Private Sub cbxCustomerReason_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        custObj.reason_absent = cbxCustomerReason.Value
    End Sub

    Private Sub btnReason_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New frmCustomerReason
        If frm.ShowDialog(Me) = DialogResult.OK Then
            cbxCustomerReason.DataSource = frm.reasonObj.Where(Function(p) p.deleted <> True).ToList
            cbxCustomerReason.DisplayMember = "reason"
            cbxCustomerReason.ValueMember = "reason"
        End If
        frm.Dispose()
    End Sub

    Private Sub rbnSourceFriend_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbnSleepShadow.CheckedChanged, rbnSleepDeep.CheckedChanged, rbnSleepInsomnia.CheckedChanged _
    , rbnDietNormal.CheckedChanged, rbnDietDiarrhoea.CheckedChanged, rbnDietConstipation.CheckedChanged _
    , rbnUrinateNormal.CheckedChanged, rbnUrinateSuppress.CheckedChanged, rbnUrinateFrequent.CheckedChanged, rbnUrinateCalculus.CheckedChanged

        'SaveUnbindControls()
        OnPropertyChanged(Nothing, Nothing)
        'If sender.GetType() Is GetType(RadioButton) AndAlso CType(sender, RadioButton).Name = "rbnSourceOther" Then
        '    If CType(sender, RadioButton).Checked Then
        '        txtSourceOther.Visible = True
        '    Else
        '        txtSourceOther.Visible = False
        '    End If
        'End If
    End Sub

    Private Sub mnuClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuClose.Click
        Me.ParentForm.Close()
    End Sub

    Private Sub btnSourceFrom_Click(sender As Object, e As EventArgs) Handles btnSourceFrom.Click
        Dim frm As New frmCustomerSource
        If frm.ShowDialog(Me) = DialogResult.OK Then
            cboSourceFrom.DataSource = frm.sourceObj.OrderBy(Function(p) p.item_no).ToList
            cboSourceFrom.DisplayMember = "source"
            cboSourceFrom.ValueMember = "source"
        End If
    End Sub


    Private Sub btnTransfer_Click(sender As Object, e As EventArgs) Handles btnTransfer.Click
        If Not Emp.Permission("CustCatTsf", Emp.enuPermissionType.enable_access, True) Then
            Exit Sub
        End If

        If CurrentCustomer.instance.CustInfo IsNot Nothing AndAlso CurrentCustomer.instance.CustInfo IsNot Nothing Then
            Dim strCustID = CurrentCustomer.instance.CustInfo.instance.cust_id
            Try
                Dim custObj = CurrentCustomer.instance.CustInfo.instance
                If custObj IsNot Nothing Then
                    Dim frm As New frmCustCatTransfer
                    frm.custObj = custObj
                    If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        Dim parentForm As Form = Factory.GetParentForm(Me.Parent)
                        If parentForm IsNot Nothing Then
                            If parentForm.GetType() Is GetType(F11_ExistingCustomer) Then
                                Dim frmCust As F11_ExistingCustomer = parentForm
                                frmCust.txtCustID.Text = frm.new_cust_id
                                frmCust.btnSearch.PerformClick()
                                'If frmCust.lvCustomers.Items.Count > 0 Then
                                '    frmCust.lvCustomers.Items(0).Selected = True
                                'End If
                            ElseIf parentForm.GetType() Is GetType(frmCustProfile) Then
                                Dim frmProfile As frmCustProfile = parentForm
                                Dim new_cust_id As String = frm.new_cust_id
                                frmProfile.cust_id = new_cust_id
                                frmProfile.LoadCustInfo()
                                frmProfile.CustomerUpdateCompleted(custObj, Factory.enuFormMode.Update, New ReturnStatus With {.IsSuccess = True})
                            Else
                                parentForm.Close()
                            End If
                        End If
                    End If
                End If
            Catch ex As Exception
                My.Forms.main.onSendMessage(ex.Message, "客戶類型資料移轉失敗")
            End Try
        End If
    End Sub


    Private Sub ucBirthday_OnValueChanged(sender As ucChineseDate) Handles ucBirthday.OnValueChanged
        txtAge.Text = sender.AgeMonth
        custObj.birthday = ucBirthday.value
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Select Case CurrentFormMode
            Case Factory.enuFormMode.Insert
                e.Result = CustFactory.instance.InsertCustomer(custObj)
            Case Else
                e.Result = CustFactory.instance.UpdateCustomer(custObj)
        End Select
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           Try
                               If rs.IsSuccess Then
                                   Select Case CurrentFormMode
                                       Case Factory.enuFormMode.Insert
                                           SendMessage("客戶新增完成", "")
                                           rs = CurrentCustomer.instance.LoadCustomerInfo(custObj.cust_id)
                                           If rs.IsSuccess Then
                                               CurrentFormMode = Factory.enuFormMode.Edit
                                               AddHandler CType(custObj, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
                                           Else
                                               SendMessage(rs.message, "客戶新增讀取失敗")
                                           End If
                                       Case Else
                                           SendMessage("客戶更新完成", "")
                                           mnuUpdate.Enabled = False
                                           CurrentCustomer.instance.LoadCustomerInfo(custObj.cust_id)
                                   End Select
                               Else
                                   Select Case CurrentFormMode
                                       Case Factory.enuFormMode.Insert
                                           SendMessage(rs.message, "客戶新增失敗")
                                       Case Else
                                           SendMessage(rs.message, "客戶更新失敗")
                                   End Select
                               End If
                           Catch ex As Exception
                               rs.message = ex.Message
                               rs.IsSuccess = False
                           Finally
                               RaiseEvent onExecuteCompleted(custObj, CurrentFormMode, rs)
                           End Try

                       End Sub)
    End Sub

    Private Sub chkAccountDisabled_CheckedChanged(sender As Object, e As EventArgs) Handles chkAccountDisabled.CheckedChanged, chkPortraitContract.CheckedChanged
        Dim cust As customer = bsCustomer.Current
        cust.account_disabled = chkAccountDisabled.Checked
    End Sub

    Private Sub BtnCustomerList_Click(sender As Object, e As EventArgs) Handles btnCustomerList.Click
        Dim frm As New frm客戶清單
        Dim custID As String = ""
        Dim custName As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                custID = cust.cust_id
                custName = cust.cust_name
                '指定給同一個客戶
                If custID = custObj.cust_id Then
                    MessageBox.Show("不可指定給客戶本身(相同客戶)", "系統警告", MessageBoxButtons.OK)
                    Exit Sub
                End If
                Select Case CurrentFormMode
                    Case Factory.enuFormMode.Edit
                        '
                        If cust.create_date >= custObj.create_date Then
                            MessageBox.Show("指定的介紹客戶, 其建立時間必須早於目前客戶", "系統警告", MessageBoxButtons.OK)
                            Exit Sub
                        End If
                End Select
                custObj.ReferCustomerID = custID
                custObj.ReferCustomerName = custName
                txtReferCustomerID.Tag = cust
                txtReferCustomerName.Tag = cust
                'txtReferCustomerName.Text = String.Format("{0}({1})", custID, custName)


            End If
        Else
            custObj.ReferCustomerID = Nothing
            custObj.ReferCustomerName = Nothing

            txtReferCustomerName.Tag = Nothing
            txtReferCustomerID.Tag = Nothing

            'txtReferCustomerName.Text = String.Empty
            'txtReferCustomerID.Text = String.Empty

        End If
        frm.Dispose()
    End Sub

    Function CheckIfCustomerHasOrder() As Boolean
        Dim hasOrder As Boolean = False
        Select Case CurrentFormMode
            Case Factory.enuFormMode.Insert
                hasOrder = False
            Case Factory.enuFormMode.Edit
                Dim custID = custObj.cust_id
                Dim orderList = CustFactory.instance.GetCustomerOrders(custID)
                If orderList.Count > 0 Then
                    hasOrder = True
                End If
        End Select

        Return hasOrder
    End Function
    Private Sub ChkIsReferral_CheckedChanged(sender As Object, e As EventArgs) Handles chkIsReferral.CheckedChanged
        pnlCustomerList.Visible = chkIsReferral.Checked
        If Not chkIsReferral.Checked Then
            Select Case CurrentFormMode
                Case Factory.enuFormMode.Edit
                    'Dim hasOrders As Boolean = CheckIfCustomerHasOrder()
                    'If hasOrders Then
                    '    MessageBox.Show("己有訂單存在,不得取消", "系統警告", MessageBoxButtons.OK)
                    '    chkIsReferral.Checked = True
                    '    Exit Sub
                    'Else
                    '    '尚沒訂單, 還原舊客日期
                    '    custObj.is_frequenter = False
                    '    custObj.frequenter_date = Nothing
                    'End If
            End Select

            custObj.ReferCustomerID = Nothing
            custObj.ReferCustomerName = Nothing
            txtReferCustomerName.Tag = Nothing
            txtReferCustomerID.Tag = Nothing
        End If
    End Sub

    Private Sub bwLoadCustomerInfo_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadCustomerInfo.DoWork
        CurrentCustomer.instance.LoadCustomerInfo(CustID)

    End Sub

    Private Sub bwLoadCustomerInfo_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadCustomerInfo.RunWorkerCompleted
        BeginInvoke(Sub()
                        Try
                            If CurrentCustomer.instance.HasCustomerInfo Then
                                custObj = CurrentCustomer.instance.CustInfo.instance
                                cbxCategory.ReadOnly = True
                            Else
                                custObj = New customer
                                cbxCategory.ReadOnly = False
                            End If

                            ClearDataBindings(Me)
                            bsCustomer.DataSource = custObj

                            If custObj.birthday Is Nothing Then
                                ucBirthday.value = Nothing
                            End If

                            BindingControls()

                            Factory.SetControlsModeByAction(Factory.enuControlAction.write, Me, txtCustID)
                            AddHandler CType(custObj, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
                            mnuUpdate.Enabled = False
                            LoadInit()
                            'txtCustName.Focus()
                            LoadUnbindControls()
                        Catch ex As Exception
                        Finally
                            pb.Hide()
                        End Try
                    End Sub)
    End Sub

    Private Sub ChkFromEditor_CheckedChanged(sender As Object, e As EventArgs) Handles chkFromEditor.CheckedChanged
        If chkFromEditor.Checked Then
            pnlFromEditor.Visible = True
        Else
            txtFromEditorName.Text = Nothing
            pnlFromEditor.Visible = False
            pnlFromEditor.Update()
        End If
    End Sub

    Private Sub BtnFromEditor_Click(sender As Object, e As EventArgs) Handles btnFromEditor.Click
        Dim sel As New Selectors.frmSelectOnlineEditorName()
        If sel.ShowDialog = DialogResult.OK Then
            Dim returnItem As AppointmentOnlineEditor = sel.ReturnRow
            Dim editorName = returnItem.EditorName
            custObj.FromEditorName = editorName

        End If
    End Sub


End Class
