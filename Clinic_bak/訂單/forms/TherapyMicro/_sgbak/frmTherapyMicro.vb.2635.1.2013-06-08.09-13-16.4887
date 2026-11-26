Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmTherapyMicro
    Private _therapy_status As String
    Public Property therapy_status() As String
        Get
            Return _therapy_status
        End Get
        Set(ByVal value As String)
            _therapy_status = value
        End Set
    End Property

    Private _log_type As String
    Public Property log_type() As String
        Get
            Return _log_type
        End Get
        Set(ByVal value As String)
            _log_type = value
        End Set
    End Property

    Private _micrObject As therapy_micro
    Public Property microObject() As therapy_micro
        Get
            Return _micrObject
        End Get
        Set(ByVal value As therapy_micro)
            _micrObject = value
        End Set
    End Property

    Private _pkey As Guid
    Public Property pkey() As Guid
        Get
            Return _pkey
        End Get
        Set(ByVal value As Guid)
            _pkey = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property

    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _microLogs As List(Of therapy_micro_log)
    Public Property microLogs() As List(Of therapy_micro_log)
        Get
            Return _microLogs
        End Get
        Set(ByVal value As List(Of therapy_micro_log))
            _microLogs = value
        End Set
    End Property

    Private _logMeasure As List(Of therapy_micro_meaure)
    Public Property logMeasures() As List(Of therapy_micro_meaure)
        Get
            Return _logMeasure
        End Get
        Set(ByVal value As List(Of therapy_micro_meaure))
            _logMeasure = value
        End Set
    End Property

#Region "Comm Functions"
    Public Function GetAge(ByVal Birthdate As System.DateTime, _
   Optional ByVal AsOf As System.DateTime = #1/1/1700#) _
   As String

        'Don't set second parameter if you want Age as of today

        'Demo 1: get age of person born 2/11/1954
        'Dim objDate As New System.DateTime(1954, 2, 11)
        'Debug.WriteLine(GetAge(objDate))

        'Demo 1: get same person's age 10 years from now
        'Dim objDate As New System.DateTime(1954, 2, 11)
        'Dim objdate2 As System.DateTime
        'objdate2 = Now.AddYears(10)
        'Debug.WriteLine(GetAge(objDate, objdate2))

        Dim iMonths As Integer
        Dim iYears As Integer
        Dim dYears As Decimal
        Dim lDayOfBirth As Long
        Dim lAsOf As Long
        Dim iBirthMonth As Integer
        Dim iAsOFMonth As Integer

        If AsOf = "#1/1/1700#" Then
            AsOf = DateTime.Now
        End If
        lDayOfBirth = DatePart(DateInterval.Day, Birthdate)
        lAsOf = DatePart(DateInterval.Day, AsOf)

        iBirthMonth = DatePart(DateInterval.Month, Birthdate)
        iAsOFMonth = DatePart(DateInterval.Month, AsOf)

        iMonths = DateDiff(DateInterval.Month, Birthdate, AsOf)

        dYears = iMonths / 12

        iYears = Math.Floor(dYears)

        If iBirthMonth = iAsOFMonth Then
            If lAsOf < lDayOfBirth Then
                iYears = iYears - 1
            End If
        End If

        Return iYears
    End Function
#End Region
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "mnuModify"
                UpdateData()
        End Select
    End Sub

    Sub UpdateData()
        Dim rs As New ReturnStatus
        Try
            pkey = microObject.pkey

            microObject.is_closed = cboIsClosed.Value
            microObject.closed_date = lblClosedDate.Tag
            microObject.closed_emp_id = lblClosedEmpName.Tag
            microObject.closed_emp_name = lblClosedEmpName.Text

            rs = Treatment.instance.UpdateMicroHeader(microObject)
            If rs.IsSuccess Then
                Dim logList As New List(Of therapy_micro_log)
                For Each item In grdResult.Rows
                    logList.Add(item.Tag)
                Next
                rs = Treatment.instance.RemoveDeletedMicroLog(pkey, logList)
                If rs.IsSuccess Then
                    For Each item In grdResult.Rows
                        rs = Treatment.instance.UpdateMicroLog(item.Tag)
                        If rs.IsSuccess Then
                            For Each ChildRow In GetMeasures(item.ChildBands("log_measure"))
                                rs = Treatment.instance.UpdateLogMeasure(ChildRow)
                                If Not rs.IsSuccess Then
                                    Throw New Exception(rs.message)
                                End If
                            Next
                        Else
                            Throw New Exception(rs.message)
                        End If
                    Next
                Else
                    Throw New Exception(rs.message)
                End If


            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
            BeautyBase.Factory.ShowBalloonTip(rs.message, "更析錯誤")
        End Try
        If rs.IsSuccess Then
            BeautyBase.Factory.ShowBalloonTip("更新成功")
            DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub
    Private Sub frmLaserTreatRecords_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'dtpOperateDate.Value = DateTime.Today
        InitValue()
        BindingControl()
        LoadSubItems()
    End Sub

    Sub LoadSubItems()
        'Dim doctors = Treatment.instance.GetMicroDoctors(pkey)
        'lvDoctors.Items.Clear()
        'For Each item In doctors
        '    Dim lvItem As ListViewItem = New ListViewItem(item.emp_name, item.emp_id)
        '    lvItem.Tag = item.pkey
        '    lvDoctors.Items.Add(lvItem)
        'Next

        ''取得跟班人員
        'Dim assistants = Treatment.instance.GetMicroAssistants(pkey)
        'lvAssistants.Items.Clear()
        'For Each item In assistants
        '    Dim lvItem As ListViewItem = New ListViewItem(item.emp_name, item.emp_id)
        '    lvItem.Tag = item.pkey
        '    lvAssistants.Items.Add(lvItem)
        'Next

        ''取得Logs
        'Dim logs = Treatment.instance.GetMicroLogs(pkey)
        'dsMicro.Rows.SetCount(logs.Count)
        'Dim pkey_log As Guid
        'For i As Integer = 0 To logs.Count - 1
        '    pkey_log = logs(i).pkey
        '    Dim dr = grdResult.Rows(i)
        '    With dr
        '        .Tag = logs(i)
        '        .Cells("pkey").Value = logs(i).pkey
        '        .Cells("pkey_micro").Value = logs(i).pkey_micro
        '        .Cells("operate_status").Value = logs(i).operate_status
        '        .Cells("measure_date").Value = logs(i).measure_date
        '        .Cells("weight").Value = logs(i).weight
        '        .Cells("body_fat").Value = logs(i).body_fat
        '        If logs(i).blood_pressure.HasValue Then
        '            .Cells("blood_pressure").Value = logs(i).blood_pressure
        '        End If
        '        If logs(i).pulse.HasValue Then
        '            .Cells("pulse").Value = logs(i).pulse
        '        End If
        '        .Cells("healthy_status").Value = logs(i).healthy_status
        '        .Update()
        '    End With

        '    Dim measures = Treatment.instance.GetMicroLogMeasures(pkey_log)
        '    dsMicro.Rows(i).GetChildRows("log_measure").SetCount(measures.Count)
        '    For j As Integer = 0 To measures.Count - 1
        '        Dim drM = dr.ChildBands("log_measure").Rows(j)
        '        With drM
        '            .Tag = measures(j)
        '            .Cells("pkey").Value = measures(j).pkey
        '            .Cells("pkey_log").Value = measures(j).pkey_log
        '            .Cells("part").Value = measures(j).part
        '            .Cells("measure_loc").Value = measures(j).measure_loc
        '            .Cells("left_status").Value = measures(j).left_status
        '            .Cells("right_status").Value = measures(j).right_status
        '            .Update()
        '        End With
        '    Next

        'Next
    End Sub

    Sub InitValue()
        If Not String.IsNullOrEmpty(log_type) Then
            Dim strTitle As String = ""
            Select Case log_type
                Case "D"
                    strTitle = String.Format("溶脂記錄表")
                Case "O"
                    strTitle = String.Format("手術記錄表")
            End Select

            lblTitle.Text = strTitle
            Me.Text = strTitle
        End If
        
        microObject = Treatment.instance.GetMicroHeader(pkey)

        Dim qry = Treatment.instance.getCommentsAfterOperate(microObject.pkey)
        btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", qry.Count)

        LoadEmp()


        Dim ordItem = OrderFactory.GetOrderItemByItemPkey(pkey)
        Dim ordHeader = OrderFactory.GetOrderByOrderNum(order_num)
        btnPhoto.LoadInitData(custInfo, ordHeader, ordItem)
    End Sub

    Sub LoadEmp()
        'Dim EmpLst = Emp.GetEmpByCriteria("", "", 0)
        'For Each item In EmpLst
        '    Dim qryPosLst As List(Of sec_Position) = Emp.GetPositionsByEmpID(item.emp_id)
        '    Dim strEmpPos As String = ""
        '    For Each pos In qryPosLst
        '        If strEmpPos = "" Then
        '            strEmpPos = pos.position
        '        Else
        '            strEmpPos += "," & pos.position
        '        End If
        '    Next
        '    item.memo = String.Format("{0}[{1}]", item.emp_name, strEmpPos)
        'Next
        'Dim doctorList = EmpLst.Where(Function(p) p.memo.Contains("醫生")).ToList
        'doctorList.Insert(0, New empp010 With {.emp_id = "", .memo = "--- 請選擇 ---"})
        'cboDoctors.DataSource = doctorList
        'cboDoctors.ValueMember = "emp_id"
        'cboDoctors.DisplayMember = "memo"
        'cboDoctors.SelectedIndex = 0

        'Dim assistantList = EmpLst.ToList
        'assistantList.Insert(0, New empp010 With {.emp_id = "", .memo = "--- 請選擇 ---"})
        'cboAssistants.DataSource = assistantList
        'cboAssistants.ValueMember = "emp_id"
        'cboAssistants.DisplayMember = "memo"
        'cboAssistants.SelectedIndex = 0
    End Sub

    Sub BindingControl()
        'dtpOperateDate.DataBindings.Add("value", microObject, "operate_date", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtFlowCC.DataBindings.Add("value", microObject, "flow_cc", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtTotalAnesthesia.DataBindings.Add("value", microObject, "total_anesthesia", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtTotalJoule.DataBindings.Add("value", microObject, "total_joule", True, DataSourceUpdateMode.OnPropertyChanged)

        'cboOperateHours.DataBindings.Add("value", microObject, "operate_hours", True, DataSourceUpdateMode.OnPropertyChanged)
        'txtRemarks.DataBindings.Add("value", microObject, "remarks", True, DataSourceUpdateMode.OnPropertyChanged)

        'lblClosedEmpName.Text = microObject.closed_emp_name
        'lblClosedEmpName.Tag = microObject.closed_emp_id
        'If microObject.closed_date <> Nothing Then
        '    lblClosedDate.Text = microObject.closed_date
        '    lblClosedDate.Tag = microObject.closed_date
        'End If

        'cboIsClosed.Value = IIf(microObject.is_closed = Nothing, False, microObject.is_closed)
    End Sub

    Private _custInfo As customer
    Public Property custInfo() As customer
        Get
            Return _custInfo
        End Get
        Set(ByVal value As customer)
            _custInfo = value
        End Set
    End Property

    Sub New(ByVal gPkey As Guid, ByVal cust_id As String)
        Me.New()
        pkey = gPkey

        CurrentCustomer.instance.LoadCustomerInfo(cust_id)
        custInfo = CurrentCustomer.instance.CustInfo.instance
        txtName.Text = custInfo.cust_name
        Select Case Trim(custInfo.sex & "")
            Case "F"
                txtGender.Text = "女"
            Case "M"
                txtGender.Text = "男"
        End Select

        If custInfo.height IsNot Nothing Then
            txtHeight.Text = custInfo.height
        End If
        If custInfo.birthday IsNot Nothing Then
            txtBirthday.Text = String.Format("{0} 年 {1} 月 {2} 日", Convert.ToDateTime(custInfo.birthday).Year - 1911, Convert.ToDateTime(custInfo.birthday).Month, Convert.ToDateTime(custInfo.birthday).Day)
            txtAge.Text = GetAge(custInfo.birthday)
        End If
    End Sub

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    'Private Sub btnAddAssistant_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim frm As New frmSelectEmp
    '    If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
    '        Dim emp = frm.returnEMP
    '        For Each item As ListViewItem In lvAssistant.Items
    '            If item.ImageKey = emp.emp_id Then
    '                Exit Sub
    '            End If
    '        Next
    '        Dim itm As New ListViewItem With {.Text = emp.emp_name, .ImageKey = emp.emp_id}
    '        lvAssistant.Items.Add(itm)
    '    End If
    'End Sub

    'Private Sub lvAssistant_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If lvAssistant.SelectedItems.Count > 0 Then
    '        btnRemoveAssistant.Enabled = True
    '    Else
    '        btnRemoveAssistant.Enabled = False
    '    End If
    'End Sub

    'Private Sub btnRemoveAssistant_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If lvAssistant.SelectedIndices.Count > 0 Then
    '        lvAssistant.SelectedItems(0).Remove()
    '    End If
    'End Sub

    Private Sub btnAddLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddLog.Click
        Dim frmLog As New frmTherapyMicroDetail(pkey, heal_detail_no)
        If frmLog.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim log = frmLog.microLog
            Dim measures = frmLog.logMeasure
            If log IsNot Nothing Then
                Dim dr = grdResult.Rows.Band.AddNew
                dr.Tag = log
                dr.Cells("pkey").Value = log.pkey
                dr.Cells("pkey_micro").Value = log.pkey_micro
                dr.Cells("operate_status").Value = log.operate_status
                dr.Cells("measure_date").Value = log.measure_date
                dr.Cells("weight").Value = log.weight
                dr.Cells("body_fat").Value = log.body_fat
                If log.blood_pressure.HasValue Then
                    dr.Cells("blood_pressure").Value = log.blood_pressure
                End If
                If log.pulse.HasValue Then
                    dr.Cells("pulse").Value = log.pulse
                End If
                dr.Cells("healthy_status").Value = log.healthy_status
                dr.Update()
                If measures IsNot Nothing Then
                    dsMicro.Rows(dr.Index).GetChildRows("log_measure").SetCount(measures.Count)
                    For i As Integer = 0 To measures.Count - 1
                        Dim drM = dr.ChildBands("log_measure").Rows(i)
                        drM.Tag = measures(i)
                        drM.Cells("pkey").Value = measures(i).pkey
                        drM.Cells("pkey_log").Value = measures(i).pkey_log
                        drM.Cells("part").Value = measures(i).part
                        drM.Cells("measure_loc").Value = measures(i).measure_loc
                        drM.Cells("left_status").Value = measures(i).left_status
                        drM.Cells("right_status").Value = measures(i).right_status
                        drM.Update()
                    Next
                End If
            End If
        End If
    End Sub


    Function GetMeasures(ByVal dr As UltraGridChildBand) As List(Of therapy_micro_meaure)
        logMeasures = New List(Of therapy_micro_meaure)
        For Each item In dr.Rows
            logMeasures.Add(item.Tag)
        Next
        Return logMeasures
    End Function

    Private Sub grdResult_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdResult.AfterSelectChange
        If grdResult.ActiveRow IsNot Nothing Then
            btnRemoveLog.Enabled = True
        Else
            btnRemoveLog.Enabled = False
        End If
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        If MessageBox.Show("確定移除此記錄?", "記錄移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub grdResult_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            Dim rw = e.Row.Tag
            Dim frmLog As New frmTherapyMicroDetail(pkey, heal_detail_no)
            frmLog.formMode = frmTherapyMicroDetail.enuFormMode.modify
            frmLog.microLog = rw
            frmLog.logMeasure = GetMeasures(e.Row.ChildBands("log_measure"))

            If frmLog.ShowDialog() = Windows.Forms.DialogResult.OK Then
                Dim log = frmLog.microLog
                Dim measures = frmLog.logMeasure
                If log IsNot Nothing Then
                    Dim dr = e.Row
                    dr.Tag = log
                    'dr.Cells("pkey").Value = log.pkey
                    'dr.Cells("pkey_micro").Value = log.pkey_micro
                    dr.Cells("operate_status").Value = log.operate_status
                    dr.Cells("measure_date").Value = log.measure_date
                    dr.Cells("weight").Value = log.weight
                    dr.Cells("body_fat").Value = log.body_fat
                    dr.Cells("blood_pressure").Value = log.blood_pressure
                    dr.Cells("pulse").Value = log.pulse
                    dr.Cells("healthy_status").Value = log.healthy_status
                    dr.Update()
                    If measures IsNot Nothing Then
                        dsMicro.Rows(e.Row.Index).GetChildRows("log_measure").SetCount(measures.Count)
                        For i As Integer = 0 To measures.Count - 1
                            Dim drM = dr.ChildBands("log_measure").Rows(i)
                            drM.Tag = measures(i)
                            drM.Cells("pkey").Value = measures(i).pkey
                            drM.Cells("pkey_log").Value = measures(i).pkey_log
                            drM.Cells("part").Value = measures(i).part
                            drM.Cells("measure_loc").Value = measures(i).measure_loc
                            drM.Cells("left_status").Value = measures(i).left_status
                            drM.Cells("right_status").Value = measures(i).right_status
                            drM.Update()
                        Next
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub btnRemoveLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveLog.Click
        If grdResult.ActiveRow IsNot Nothing Then
            grdResult.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub btnCommentAfterOperate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCommentAfterOperate.Click
        Dim frm As New frmCommentAfterOperate
        frm.heal_detail_no = microObject.heal_detail_no
        frm.pkey_item = microObject.pkey
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", frm.GetCommentCount)
        End If
    End Sub

    Private Sub cboDoctors_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim emp_id As String = cboDoctors.Value
        'If Not String.IsNullOrEmpty(emp_id) Then
        '    Dim emp As empp010 = cboDoctors.SelectedItem.ListObject
        '    For Each item As ListViewItem In lvDoctors.Items
        '        If item.ImageKey = emp.emp_id Then
        '            Factory.ShowBalloonTip(String.Format("醫生[{0}]已經存在", emp.emp_name))
        '            Exit Sub
        '        End If
        '    Next
        '    Dim itm As New ListViewItem With {.Text = emp.emp_name, .ImageKey = emp.emp_id}
        '    itm.Tag = Guid.NewGuid
        '    lvDoctors.Items.Add(itm)
        '    cboDoctors.SelectedIndex = 0
        'End If
    End Sub

    Private Sub lvDoctors_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        'If e.KeyCode = Keys.Delete Then
        '    If lvDoctors.SelectedIndices.Count > 0 Then
        '        lvDoctors.SelectedItems(0).Remove()
        '    End If
        'End If
    End Sub

    Private Sub cboAssistants_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim emp_id As String = cboAssistants.Value
        'If Not String.IsNullOrEmpty(emp_id) Then
        '    Dim emp As empp010 = cboAssistants.SelectedItem.ListObject
        '    For Each item As ListViewItem In lvAssistants.Items
        '        If item.ImageKey = emp.emp_id Then
        '            Factory.ShowBalloonTip(String.Format("跟診人員[{0}]已經存在", emp.emp_name))
        '            Exit Sub
        '        End If
        '    Next
        '    Dim itm As New ListViewItem With {.Text = emp.emp_name, .ImageKey = emp.emp_id}
        '    itm.Tag = Guid.NewGuid
        '    lvAssistants.Items.Add(itm)
        '    cboAssistants.SelectedIndex = 0
        'End If
    End Sub

    Private Sub lvAssistants_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        'If e.KeyCode = Keys.Delete Then
        '    If lvAssistants.SelectedIndices.Count > 0 Then
        '        lvAssistants.SelectedItems(0).Remove()
        '    End If
        'End If
    End Sub

    Private Sub cboIsClosed_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboIsClosed.SelectionChangeCommitted
        If cboIsClosed.Value Then
            lblClosedDate.Text = Date.Today
            lblClosedDate.Tag = Date.Today
            lblClosedEmpName.Tag = CurrentUser.instance.LoginInfo.emp_id
            lblClosedEmpName.Text = CurrentUser.instance.LoginInfo.emp_name
        Else
            lblClosedDate.Text = String.Empty
            lblClosedDate.Tag = Nothing
            lblClosedEmpName.Tag = CurrentUser.instance.LoginInfo.emp_id
            lblClosedEmpName.Text = CurrentUser.instance.LoginInfo.emp_name
        End If
    End Sub
End Class