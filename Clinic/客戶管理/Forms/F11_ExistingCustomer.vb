Imports BeautyBase
Imports Infragistics.Win.UltraWinToolbars

Public Class F11_ExistingCustomer
    Enum enuFormType
        CreateCustomer
        TreatmentCenter
    End Enum


    Private _currentFormType As enuFormType = enuFormType.TreatmentCenter
    Public Property currentFormType() As enuFormType
        Get
            Return _currentFormType
        End Get
        Set(ByVal value As enuFormType)
            _currentFormType = value
        End Set
    End Property

    Sub New()
        InitializeComponent()

        'Dim ucCust As New ucCustomer
        'ucCust.OpenedFrom = ucCustomer.enuOpenedFrom.客戶資料建立
        'AddHandler ucCust.onSendMessage, AddressOf My.Forms.main.onSendMessage
        'RemoveHandler ucCust.onExecuteCompleted, AddressOf onExecuteCompleted
        'AddHandler ucCust.onExecuteCompleted, AddressOf onExecuteCompleted
        ''ucCust.Dock = DockStyle.Fill
        'pnlContent.Controls.Add(ucCust)
       

        LoadAutoCompletion()
        InitControls()
    End Sub

    Private Sub F11_ExistingCustomer_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        'Me.WindowState = FormWindowState.Normal
    End Sub
    Private Sub F21_NewCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'InitControls()
        Select Case currentFormMode
            Case Factory.enuFormMode.Create
                Factory.SetControlsModeByAction(Factory.enuControlAction.read, pnlContent)
            Case Else
                Factory.SetControlsModeByAction(Factory.enuControlAction.write, pnlContent)
        End Select

        txtCustID.Focus()
        Me.Refresh() 'btnSearch.PerformClick()
    End Sub

    Sub InitControls()
        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Sub LoadMonths()
        Dim lst As New List(Of BeautyDAL.LookupString)
        Dim obj As BeautyDAL.LookupString
        For i As Integer = 1 To 12
            obj = New BeautyDAL.LookupString With {.code = i, .descr = String.Format("{0} 月", i)}
            lst.Add(obj)
        Next
        obj = New BeautyDAL.LookupString With {.code = 0, .descr = "不限"}
        lst.Insert(0, obj)
        cbxCreateDate.DataSource = lst
        cbxCreateDate.DisplayMember = "descr"
        cbxCreateDate.ValueMember = "code"
        cbxCreateDate.SelectedIndex = 0
        txtCreateYear.Text = DateTime.Today.Year.ToString()
    End Sub

    Dim CustList As List(Of customer)
    Sub LoadAutoCompletion()
        If Not bwLoadAutoComplete.IsBusy Then
            bwLoadAutoComplete.RunWorkerAsync()
        End If
        
    End Sub

    Private Sub btnPrevious_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        NavigateToForm(My.Forms.MainMenu)
    End Sub

    Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If pnlContent.Controls.Find("ucCustomer", False).Count > 0 Then
            Dim custObj As ucCustomer = pnlContent.Controls.Find("ucCustomer", False)(0)
            custObj.ExecuteAction()
        End If

    End Sub

    Private Sub btnConsulting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        NavigateToForm(My.Forms.F22_TreatConsult)
    End Sub

    Private Sub btnCollapse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        SetQueryPane(False)
    End Sub

    Private Sub btnQuery_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        SetQueryPane(True)
    End Sub

    Sub SetQueryPane(ByVal isOpen As Boolean)
        pnlQuery.Visible = isOpen
    End Sub

    Private Sub cbxPhoneType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPhoneType.SelectedIndexChanged
        If cbxPhoneType.SelectedValue.GetType() Is GetType(Char) Then
            Select Case cbxPhoneType.SelectedValue
                Case "M"
                    txtPhone.InputMask = "(9999)999-999"
                Case "H", "O"
                    txtPhone.InputMask = "(99)9999-9999"
            End Select
        End If
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim strCustID As String, strCustName As String, strPID As String, strPhone As String, strPhoneType As String
        Dim strYear As String, strMonth As String, strDay As String
        strYear = txtYear.Text
        strMonth = txtMonth.Text
        strDay = txtDay.Text

        strCustID = txtCustID.Text
        strCustName = txtCustName.Text
        strPID = txtPID.Text
        strPhone = txtPhone.Text
        strPhoneType = cbxPhoneType.SelectedValue
        Dim lst = CustFactory.instance.GetCustomerByCriteria(strCustID, strCustName, strPID, strPhone, strPhoneType, strYear, strMonth, strDay)
        Dim lstItem As ListViewItem
        lvCustomers.Items.Clear()
        For Each item In lst
            lstItem = New ListViewItem
            lstItem.Text = item.cust_id
            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.cust_name))
            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.national_id))
            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_mobile))
            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_home))
            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_work))
            lvCustomers.Items.Add(lstItem)
        Next
    End Sub

    Private Sub txtCustID_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustID.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub txtCustName_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCustName.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub txtPID_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPID.KeyDown, txtCreateYear.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub txtPhone_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPhone.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub txtCustID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustID.TextChanged, txtCustName.TextChanged, txtPID.TextChanged, txtPhone.TextChanged, txtCreateYear.TextChanged
        If String.IsNullOrEmpty(txtCustID.Text) AndAlso String.IsNullOrEmpty(txtCustName.Text) AndAlso String.IsNullOrEmpty(txtPID.Text) AndAlso String.IsNullOrEmpty(txtPhone.Text) Then
            btnSearch.Text = "列出全部"
        Else
            btnSearch.Text = "尋找客戶"
        End If
    End Sub

    Private Sub lvCustomers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvCustomers.Click

    End Sub

    Private Sub lvCustomers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvCustomers.SelectedIndexChanged
        If lvCustomers.SelectedIndices.Count > 0 Then
            Dim strCustID As String = lvCustomers.SelectedItems(0).Text
            Dim ctrls = pnlContent.Controls.Find("ucCustomer", False)
            Dim ctrlCustomer As ucCustomer
            If ctrls.Count > 0 Then
                ctrlCustomer = ctrls(0)
                'RemoveHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
            Else
                ctrlCustomer = New ucCustomer(strCustID)
                AddHandler ctrlCustomer.onSendMessage, AddressOf My.Forms.main.onSendMessage
                ctrlCustomer.OpenedFrom = ucCustomer.enuOpenedFrom.客戶資料建立
                pnlContent.Controls.Add(ctrlCustomer)
            End If
            ctrlCustomer.Dock = DockStyle.Top

            'AddHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
            ctrlCustomer.CurrentFormMode = Factory.enuFormMode.Edit
            pnlContent.ScrollControlIntoView(ctrlCustomer.Controls.Find("ToolCustomer", False)(0))
            ctrlCustomer.LoadCustomer(strCustID)
            'ctrlCustomer.LoadCustomer()

            btnDelete.Enabled = True
            UltraToolbarsManager1.Tools("mnuDelCust").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuTransfer").SharedProps.Enabled = True
        End If
    End Sub

    Private Sub btnNewCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewCustomer.Click
        AddNewCustomer()
    End Sub

    Sub AddNewCustomer()
        'NavigateToForm(My.Forms.F21_NewCustomer)
        Select Case currentFormType
            Case enuFormType.CreateCustomer
                If pnlContent.Controls.Find("ucCustomer", False).Count > 0 Then
                    Dim custObj As ucCustomer = pnlContent.Controls.Find("ucCustomer", False)(0)
                    custObj.ExecuteAction()
                End If
            Case enuFormType.TreatmentCenter
                CustSplitter.Collapsed = True
                currentFormType = enuFormType.CreateCustomer
                Me.Text = "新增客戶"
                SetNavegatorStatus(currentFormType)
                LoadNewCustomer()
        End Select
    End Sub

    Sub LoadNewCustomer()
        Dim ucCust As New ucCustomer
        ucCust.OpenedFrom = ucCustomer.enuOpenedFrom.客戶資料建立
        AddHandler ucCust.onSendMessage, AddressOf My.Forms.main.onSendMessage
        RemoveHandler ucCust.onExecuteCompleted, AddressOf onExecuteCompleted
        AddHandler ucCust.onExecuteCompleted, AddressOf onExecuteCompleted
        Me.WindowState = FormWindowState.Maximized
        ucCust.CurrentFormMode = BeautyBase.Factory.enuFormMode.Insert
        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ucCust)
    End Sub

    Sub onExecuteCompleted(ByVal sender As BeautyDAL.customer, ByVal frmMode As BeautyBase.Factory.enuFormMode, ByVal rs As BeautyBase.ReturnStatus)
        Select Case frmMode
            Case BeautyBase.Factory.enuFormMode.Insert
                LoadAutoCompletion()
            Case BeautyBase.Factory.enuFormMode.Edit
                If rs.IsSuccess Then
                    LoadAutoCompletion()
                    If currentFormType <> enuFormType.TreatmentCenter Then
                        btnNewCustomer.Text = "新增客戶"
                        UltraToolbarsManager1.Tools("mnuAddCust").SharedProps.Caption = "新增客戶"
                        UltraToolbarsManager1.Tools("mnuAppointmentSearch").SharedProps.Caption = "預約查詢"
                        Me.Text = "診療中心"
                        currentFormType = enuFormType.TreatmentCenter
                        SetNavegatorStatus(currentFormType)
                        CustSplitter.Collapsed = False
                    Else
                        If lvCustomers.SelectedIndices.Count > 0 Then
                            lvCustomers.SelectedItems(0).SubItems(1).Text = CurrentCustomer.instance.CustInfo.instance.cust_name
                            lvCustomers.SelectedItems(0).SubItems(2).Text = CurrentCustomer.instance.CustInfo.instance.national_id
                            lvCustomers.SelectedItems(0).SubItems(3).Text = CurrentCustomer.instance.CustInfo.instance.phone_mobile
                            lvCustomers.SelectedItems(0).SubItems(4).Text = CurrentCustomer.instance.CustInfo.instance.phone_home
                            lvCustomers.SelectedItems(0).SubItems(5).Text = CurrentCustomer.instance.CustInfo.instance.phone_work
                        End If
                    End If

                Else

                End If
        End Select
        currentFormMode = frmMode
    End Sub

    Sub SetNavegatorStatus(ByVal frmType As enuFormType)
        currentFormType = frmType
        Select Case frmType
            Case enuFormType.CreateCustomer
                btnReserveList.Visible = False
                btnNewCustomer.Text = "確定新增"
                UltraToolbarsManager1.Tools("mnuAddCust").SharedProps.Caption = "確定新增"
                UltraToolbarsManager1.Tools("mnuAppointmentSearch").SharedProps.Caption = "取消新增"

                CType(UltraToolbarsManager1.Tools("mnuAppointmentSearch"), ButtonTool).SharedProps.AppearancesSmall.Appearance.Image = My.Resources.sil_male

                CType(UltraToolbarsManager1.Tools("mnuAddCust"), ButtonTool).SharedProps.AppearancesSmall.Appearance.BackColor = Color.LightYellow
                UltraToolbarsManager1.Tools("mnuAppointmentSearch").SharedProps.AppearancesSmall.Appearance.BackColor = Color.LightGreen
                btnDelete.Visible = False
                UltraToolbarsManager1.Tools("mnuDelCust").SharedProps.Enabled = False
                UltraToolbarsManager1.Tools("mnuTransfer").SharedProps.Enabled = False
            Case enuFormType.TreatmentCenter
                btnNewCustomer.Text = "新增客戶"
                UltraToolbarsManager1.Tools("mnuAddCust").SharedProps.Caption = "新增客戶"
                CType(UltraToolbarsManager1.Tools("mnuAddCust"), ButtonTool).SharedProps.AppearancesSmall.Appearance.BackColor = Color.Transparent
                UltraToolbarsManager1.Tools("mnuAppointmentSearch").SharedProps.AppearancesSmall.Appearance.BackColor = Color.Transparent
                btnReserveList.Visible = True
                btnDelete.Visible = True
                UltraToolbarsManager1.Tools("mnuDelCust").SharedProps.Enabled = True
                UltraToolbarsManager1.Tools("mnuTransfer").SharedProps.Enabled = True
        End Select
    End Sub

    Public Sub LoadCustomer(ByVal obj As BeautyDAL.customer)
        SetQueryPane(False)
        Dim ctrls = pnlContent.Controls.Find("ucCustomer", False)
        Dim ctrlCustomer As ucCustomer
        Dim strCustID As String = obj.cust_id
        If ctrls.Count > 0 Then
            ctrlCustomer = ctrls(0)
        Else
            ctrlCustomer = New ucCustomer(strCustID)
            ctrlCustomer.OpenedFrom = ucCustomer.enuOpenedFrom.客戶資料建立
            pnlContent.Controls.Add(ctrlCustomer)
        End If
        pnlContent.ScrollControlIntoView(ctrlCustomer.Controls.Find("ToolCustomer", False)(0))
        ctrlCustomer.CurrentFormMode = Factory.enuFormMode.Edit
        ctrlCustomer.LoadCustomer(obj)

    End Sub


    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        DeleteCurrentCustomer()
    End Sub

    Sub DeleteCurrentCustomer()
        If lvCustomers.SelectedIndices.Count > 0 Then
            Dim strCustID = lvCustomers.SelectedItems(0).Text
            If OrderFactory.GetExistOrdersByCustId(strCustID).Count > 0 Then
                MessageBox.Show("此客戶已有存在的訂單" & vbCrLf & "無法刪除此客戶", "系統警告", MessageBoxButtons.OK)
                Exit Sub
            End If
            If MessageBox.Show(String.Format("你確定移除病歷編號[{0}]?", strCustID), "移除確認", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            Try
                CustFactory.instance.DeleteCustomer(strCustID)
                lvCustomers.Items.Remove(lvCustomers.SelectedItems(0))
                My.Forms.main.onSendMessage("移除成功", "")
            Catch ex As Exception
                My.Forms.main.onSendMessage(ex.Message, "移除失敗")
            End Try
        End If
    End Sub

    Private Sub lvCustomerContextMenu_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles lvCustomerContextMenu.Opening
        mnuRemoveCustomer.Enabled = lvCustomers.SelectedIndices.Count > 0
    End Sub

    Private Sub mnuRemoveCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRemoveCustomer.Click
        If btnDelete.Enabled Then
            btnDelete.PerformClick()
        End If
        If UltraToolbarsManager1.Tools("mnuDelCust").SharedProps.Enabled Then
            DeleteCurrentCustomer()
        End If
    End Sub

    Private Sub btnReserveList_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReserveList.Click
        Dim frm As New FrmSignInList
        frm.ShowDialog()
    End Sub

    Private Sub btnHome_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Me.Close()
        'Dim frm As New MainMenu
        'NavigateToForm(frm)
    End Sub

    Dim pb As New frmLoadingData
    Private Sub btnSearch_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            pbar.ShowProgressBar()
            Dim strCustID As String, strCustName As String, strPID As String, strPhone As String, strPhoneType As String
            Dim strYear As String, strMonth As String, strDay As String
            Dim strCreateDate As String = ""
            If cbxCreateDate.Value > 0 Then
                Dim strCreateYear As String = IIf(String.IsNullOrEmpty(txtCreateYear.Text), DateTime.Today.Year.ToString(), txtCreateYear.Text)
                Dim strCreateMonth As String = cbxCreateDate.Value
                strCreateDate = String.Format("{0}/{1}", strCreateYear, strCreateMonth)
            End If
            strYear = txtYear.Text
            strMonth = txtMonth.Text
            strDay = txtDay.Text
            strCustID = txtCustID.Text
            strCustName = txtCustName.Text
            strPID = txtPID.Text
            strPhone = txtPhone.Text
            strPhoneType = cbxPhoneType.SelectedValue

            Dim dic As New Dictionary(Of String, Object)
            dic.Add("Year", strYear)
            dic.Add("Month", strMonth)
            dic.Add("Day", strDay)
            dic.Add("CustID", strCustID)
            dic.Add("CustName", strCustName)
            dic.Add("PID", strPID)
            dic.Add("Phone", strPhone)
            dic.Add("PhoneType", strPhoneType)
            dic.Add("CreateDate", strCreateDate)
            If Not bwSearchCust.IsBusy Then
                pb.ShowLoadingBar("讀取客戶資料中")
                bwSearchCust.RunWorkerAsync(dic)
            Else
                Factory.ShowBalloonTip("正在讀取資料中請稍候")
            End If

        Catch ex As Exception
            Factory.ShowBalloonTip(ex.Message, "系統錯誤")
            pbar.HideProgressBar()
        End Try

    End Sub

    Delegate Sub deleBackToMainThread_Search(ByVal lst As List(Of BeautyDAL.customer))
    Sub BackToMainThread_Search(ByVal lst As List(Of BeautyDAL.customer))
        Try
            'dsCustList.Rows.Clear() '.SetCount(lst.Count)
            'For i As Integer = 0 To lst.Count - 1
            '    Dim dr = grdEmpList.Rows.Band.AddNew '(i)
            '    dr.Tag = lst(i)
            '    dr.Cells("cust_id").Value = lst(i).cust_id
            '    dr.Cells("cust_name").Value = lst(i).cust_name
            '    dr.Cells("pid").Value = lst(i).national_id
            '    dr.Cells("phone_mobile").Value = lst(i).phone_mobile
            '    dr.Cells("phone_home").Value = lst(i).phone_home
            '    dr.Cells("phone_work").Value = lst(i).phone_work
            '    dr.Cells("birthday").Value = lst(i).birthday
            '    dr.Cells("create_date").Value = lst(i).create_date

            '    dr.Update()
            'Next
            pb.Hide()
            Dim lstItem As ListViewItem
            lvCustomers.Items.Clear()
            For Each item In lst
                Try
                    lstItem = New ListViewItem
                    lstItem.Text = item.cust_id
                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.cust_name))
                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.national_id))
                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_mobile))
                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_home))
                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_work))

                    If item.birthday IsNot Nothing Then
                        If Convert.ToDateTime(item.birthday).Year > 1911 Then
                            Dim intYear As Integer = Convert.ToDateTime(item.birthday).AddYears(-1911).Year
                            If intYear > 0 Then
                                lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).AddYears(-1911).ToString("yy/MM/dd")))
                            ElseIf intYear = 0 Then
                                lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).ToString("00/MM/dd")))
                            End If
                        Else
                            lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).ToString("元旦/MM/dd")))
                        End If
                    End If
                    lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.create_date.ToString("yyyy/MM/dd")))

                    lvCustomers.Items.Add(lstItem)
                Catch ex As Exception
                    Dim msg As String = ex.Message
                End Try

            Next

            If lvCustomers.Items.Count > 0 Then
                lvCustomers.Items(0).Selected = True
            End If
        Catch ex As Exception
        Finally
            pbar.HideProgressBar()
        End Try
    End Sub


    Private Sub bwSearchCust_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwSearchCust.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument
        Dim strCustID As String = dic("CustID")
        Dim strCustName As String = dic("CustName")
        Dim strPID As String = dic("PID")
        Dim strPhone As String = dic("Phone")
        Dim strPhoneType As String = dic("PhoneType")
        Dim strYear As String = dic("Year")
        Dim strMonth As String = dic("Month")
        Dim strDay As String = dic("Day")
        Dim strCreateDate As String = dic("CreateDate")

        e.Result = CustFactory.instance.GetCustomerByCriteria(strCustID, strCustName, strPID, strPhone, strPhoneType, strYear, strMonth, strDay, strCreateDate)
    End Sub

    Private Sub bwSearchCust_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwSearchCust.RunWorkerCompleted
        Try
            Me.BeginInvoke(Sub()
                               Try
                                   Dim lst As List(Of customer) = e.Result
                                   Dim lstItem As ListViewItem
                                   lvCustomers.Items.Clear()
                                   For Each item In lst
                                       Try
                                           lstItem = New ListViewItem
                                           lstItem.Text = item.cust_id
                                           lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.cust_name))
                                           lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.national_id))
                                           lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_mobile))
                                           lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_home))
                                           lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.phone_work))

                                           If item.birthday IsNot Nothing Then
                                               If Convert.ToDateTime(item.birthday).Year > 1911 Then
                                                   Dim intYear As Integer = Convert.ToDateTime(item.birthday).AddYears(-1911).Year
                                                   If intYear > 0 Then
                                                       lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).AddYears(-1911).ToString("yy/MM/dd")))
                                                   ElseIf intYear = 0 Then
                                                       lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).ToString("00/MM/dd")))
                                                   End If
                                               Else
                                                   lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, Convert.ToDateTime(item.birthday).ToString("元旦/MM/dd")))
                                               End If
                                           Else
                                               lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, ""))
                                           End If
                                           lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.create_date.ToString("yyyy/MM/dd")))
                                           If item.account_disabled Then
                                               lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, "X"))
                                           Else
                                               lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, ""))
                                           End If
                                           lstItem.SubItems.Add(New ListViewItem.ListViewSubItem(lstItem, item.OrderCount))

                                           lvCustomers.Items.Add(lstItem)
                                           'lvCustomers.Update()
                                       Catch ex As Exception
                                           Dim msg As String = ex.Message
                                       End Try

                                   Next

                                   If lvCustomers.Items.Count > 0 Then
                                       lvCustomers.Items(0).Selected = True
                                   End If
                               Catch ex As Exception
                               Finally
                                   pb.Hide()
                                   pbar.HideProgressBar()
                               End Try
                           End Sub)
        Catch ex As Exception

        End Try

    End Sub

    Private _goNextForm As String
    Public Property GoToNextForm() As String
        Get
            Return _goNextForm
        End Get
        Set(ByVal value As String)
            _goNextForm = value
        End Set
    End Property

    Sub OnSubFormClosed(ByVal sender As Object, ByVal e As EventArgs)
        If GoToNextForm IsNot Nothing Then
            Select Case GoToNextForm
                Case "frmAppointmentSearch"
                    GoToNextForm = Nothing
                    Dim frm As New FrmSignInList
                    AddHandler frm.FormClosed, AddressOf OnSubFormClosed
                    frm.Show(Me)
                Case "frmAppointment"
                    GoToNextForm = Nothing
                    Dim frm As New frmAppointment
                    AddHandler frm.FormClosed, AddressOf OnSubFormClosed
                    frm.Show(Me)
            End Select
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuTransfer"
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
                                txtCustID.Text = frm.new_cust_id
                                btnSearch.PerformClick()
                                If lvCustomers.Items.Count > 0 Then
                                    lvCustomers.Items(0).Selected = True
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        My.Forms.main.onSendMessage(ex.Message, "客戶類型資料移轉失敗")
                    End Try
                End If

            Case "mnuDelCust"
                If Not Emp.Permission("cust", Emp.enuPermissionType.enable_delete) Then
                    Factory.DeleteDeny()
                    Exit Sub
                End If
                DeleteCurrentCustomer()
            Case "mnuAddCust"
                If Not Emp.Permission("cust", Emp.enuPermissionType.enable_insert) Then
                    Factory.InsertDeny()
                    Exit Sub
                End If
                AddNewCustomer()
            Case "mnuAppointmentSearch"
                Select Case currentFormType
                    Case enuFormType.CreateCustomer
                        btnNewCustomer.Text = "新增客戶"
                        UltraToolbarsManager1.Tools("mnuAddCust").SharedProps.Caption = "新增客戶"
                        UltraToolbarsManager1.Tools("mnuAppointmentSearch").SharedProps.Caption = "預約查詢"
                        CType(UltraToolbarsManager1.Tools("mnuAppointmentSearch"), ButtonTool).SharedProps.AppearancesSmall.Appearance.Image = My.Resources.TaskDialog
                        Me.Text = "診療中心"
                        currentFormType = enuFormType.TreatmentCenter
                        SetNavegatorStatus(currentFormType)
                        CustSplitter.Collapsed = False
                    Case Else
                        Dim frm As New FrmAppointmentSearch
                        frm.Show(My.Forms.main)
                End Select

            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub txtDay_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDay.Click
        txtDay.SelectAll()
    End Sub

    Private Sub txtMonth_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMonth.Click
        txtMonth.SelectAll()
    End Sub

    Private Sub txtYear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYear.Click
        txtYear.SelectAll()
    End Sub

    Private Sub cbxCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCreateDate.ValueChanged
        If cbxCreateDate.Value = 0 Then
            txtCreateYear.Visible = False
            lblCreateYear.Visible = False
        Else
            txtCreateYear.Visible = True
            lblCreateYear.Visible = True
        End If
    End Sub

    Private Sub txtCreateYear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCreateYear.Click
        txtCreateYear.SelectAll()
    End Sub

    Private Sub grdEmpList_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdEmpList.AfterSelectChange
        If grdEmpList.ActiveRow IsNot Nothing Then
            Dim cust As BeautyDAL.customer = grdEmpList.ActiveRow.Tag
            Dim strCustID As String = cust.cust_id

            Dim ctrls = pnlContent.Controls.Find("ucCustomer", False)
            Dim ctrlCustomer As ucCustomer
            If ctrls.Count > 0 Then
                ctrlCustomer = ctrls(0)
                'RemoveHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
            Else
                ctrlCustomer = New ucCustomer(strCustID)
                ctrlCustomer.OpenedFrom = ucCustomer.enuOpenedFrom.客戶資料建立
                pnlContent.Controls.Add(ctrlCustomer)
            End If
            'AddHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
            ctrlCustomer.CurrentFormMode = Factory.enuFormMode.Edit
            pnlContent.ScrollControlIntoView(ctrlCustomer.Controls.Find("ToolCustomer", False)(0))
            ctrlCustomer.LoadCustomer(strCustID)
            btnDelete.Enabled = True
            UltraToolbarsManager1.Tools("mnuDelCust").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuTransfer").SharedProps.Enabled = True

        End If
    End Sub

    Dim PhoneTypes As List(Of sys_phone_type)
    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        phoneTypes = LookupFactory.GetPhoneTypes
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           cbxPhoneType.DataSource = PhoneTypes
                           cbxPhoneType.DisplayMember = "description"
                           cbxPhoneType.ValueMember = "phone_type"
                           cbxPhoneType.SelectedIndex = 0

                           LoadMonths()
                       End Sub)
    End Sub

    Private Sub bwLoadAutoComplete_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadAutoComplete.DoWork
        CustList = CustFactory.instance.GetCustomers().ToList
    End Sub

    Private Sub bwLoadAutoComplete_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadAutoComplete.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           Dim acscustID As New AutoCompleteStringCollection
                           acscustID.AddRange((From cst In CustList Select cst.cust_id).ToArray)
                           txtCustID.AutoCompleteCustomSource = acscustID

                           Dim acsCustName As New AutoCompleteStringCollection
                           acsCustName.AddRange((From cst In CustList Where (cst.cust_name & "") <> "" Select cst.cust_name).ToArray)
                           txtCustName.AutoCompleteCustomSource = acsCustName

                           Dim acsPID As New AutoCompleteStringCollection
                           acsPID.AddRange((From cst In CustList Where (cst.national_id & "") <> "" Select cst.national_id).ToArray)
                           txtPID.AutoCompleteCustomSource = acsPID
                       End Sub)
    End Sub

    Private Sub pnlContent_Paint(sender As Object, e As PaintEventArgs) Handles pnlContent.Paint

    End Sub
End Class