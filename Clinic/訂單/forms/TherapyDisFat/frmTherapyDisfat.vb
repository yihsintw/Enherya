Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win

Public Class frmTherapyDisfat

    Private _ordItem As ord010_item
    Public Property ordItem() As ord010_item
        Get
            Return _ordItem
        End Get
        Set(ByVal value As ord010_item)
            _ordItem = value
        End Set
    End Property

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

    Private _disfatObject As therapy_disfat
    Public Property disfatObject() As therapy_disfat
        Get
            Return _disfatObject
        End Get
        Set(ByVal value As therapy_disfat)
            _disfatObject = value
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

    Private _disfatLogs As List(Of therapy_disfat_log)
    Public Property disfatLogs() As List(Of therapy_disfat_log)
        Get
            Return _disfatLogs
        End Get
        Set(ByVal value As List(Of therapy_disfat_log))
            _disfatLogs = value
        End Set
    End Property

    Private _logMeasure As List(Of therapy_disfat_meaure)
    Public Property logMeasures() As List(Of therapy_disfat_meaure)
        Get
            Return _logMeasure
        End Get
        Set(ByVal value As List(Of therapy_disfat_meaure))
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

    Function ValidateData() As Boolean
        Dim retVal As Boolean = True
        Dim opDate As Object = dtpOperateDate.Value
        Dim opHours As Object = cboOperateHours.Value
        Dim intDoctorsCount As Integer = lvDoctors.Items.Count
        Dim intAssistantsCount As Integer = lvAssistants.Items.Count
        If opDate Is Nothing Then
            Factory.ShowBalloonTip("手術時間必須填寫")
            retVal = False
        ElseIf opHours Is Nothing OrElse opHours = 0 Then
            Factory.ShowBalloonTip("手術時數必須填寫")
            retVal = False
        ElseIf intDoctorsCount = 0 Then
            Factory.ShowBalloonTip("醫生至少指定一位!")
            retVal = False
        ElseIf grdNurse.Rows.Count = 0 Then
            Factory.ShowBalloonTip("跟診人員至少指定一位!")
            retVal = False
        End If
        Dim OperateHour = disfatObject.operate_hours
        Dim grNurses = grdNurse.Rows.Where(Function(p) p.Cells("OperateHour").Value > OperateHour).ToList
        If grNurses.Count > 0 Then
            MessageBox.Show(String.Format("跟診人員的跟診時數[{0}] 不得超過手術操作時數[{1}]", grNurses(0).Cells("OperateHour").Value, OperateHour), "系統提示", MessageBoxButtons.OK)
            grdNurse.PerformAction(UltraGridAction.EnterEditMode)
            grNurses(0).Cells("OperateHour").Activated = True
            retVal = False
        End If

        Return retVal
    End Function

    Sub UpdateData()
        grdNurse.PerformAction(UltraGridAction.ExitEditMode)
        If Not ValidateData() Then
            Exit Sub
        End If

        Dim rs As New ReturnStatus
        Try
            pkey = disfatObject.pkey
            disfatObject.closed_date = lblClosedDate.Tag
            disfatObject.closed_emp_id = lblClosedEmpName.Tag
            disfatObject.is_closed = True

            If disfatObject.is_closed Then
                therapy_status = "TC"
            Else
                therapy_status = "TP"
            End If
            rs = Treatment.instance.UpdateDisfatHeader(disfatObject)
            If rs.IsSuccess Then
                Dim logList As New List(Of therapy_disfat_log)
                For Each item In grdResult.Rows
                    logList.Add(item.Tag)
                Next
                rs = Treatment.instance.RemoveDeletedDisfatLog(pkey, logList)
                If rs.IsSuccess Then
                    For Each item In grdResult.Rows
                        rs = Treatment.instance.UpdateDisfatLog(item.Tag)
                        If rs.IsSuccess Then
                            For Each ChildRow In GetMeasures(item.ChildBands("log_measure"))
                                rs = Treatment.instance.UpdateDisfatLogMeasure(ChildRow)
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

                Dim doctorlst As New List(Of therapy_disfat_doctor)
                For Each lvItem As ListViewItem In lvDoctors.Items
                    doctorlst.Add(New therapy_disfat_doctor With {.pkey = lvItem.Tag, .pkey_disfat = pkey, .emp_name = lvItem.Text, .emp_id = lvItem.ImageKey})
                Next
                rs = Treatment.instance.UpdateDisfatDoctors(pkey, doctorlst)
                If Not rs.IsSuccess Then
                    Throw New Exception(rs.message)
                End If

                '更新隨從人員
                Dim lst As New List(Of therapy_disfat_assistant)
                lst = grdNurse.Rows.Select(Function(p) CType(p.Tag, therapy_disfat_assistant)).ToList
                rs = Treatment.instance.UpdateDisfatAssistants(pkey, lst)
                If Not rs.IsSuccess Then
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
        If disfatObject.app_pkey.HasValue Then
            dtpOperateDate.Enabled = False
        Else
            dtpOperateDate.Enabled = True
        End If
    End Sub

    Sub LoadSubItems()
        Dim doctors = Treatment.instance.GetDisfatDoctors(pkey)
        lvDoctors.Items.Clear()
        For Each item In doctors
            Dim lvItem As ListViewItem = New ListViewItem(item.emp_name, item.emp_id)
            lvItem.Tag = item.pkey
            lvDoctors.Items.Add(lvItem)
        Next

        '取得跟班人員
        Dim assistants = Treatment.instance.GetDisfatAssistants(pkey)
        dsNurses.Rows.SetCount(assistants.Count)
        For i As Integer = 0 To assistants.Count - 1
            Dim gr = grdNurse.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = assistants(i)
            dr.Tag = assistants(i)
            gr.Cells("EmpName").Value = assistants(i).emp_name
            gr.Cells("OperateHour").Value = assistants(i).hours

            gr.Update()
        Next
        

        '取得Logs
        'Dim logs = Treatment.instance.GetDisfatLogs(pkey)
        'dsDisfat.Rows.SetCount(logs.Count)
        'Dim pkey_log As Guid
        'For i As Integer = 0 To logs.Count - 1
        '    pkey_log = logs(i).pkey
        '    Dim dr = grdResult.Rows(i)
        '    With dr
        '        .Tag = logs(i)
        '        .Cells("pkey").Value = logs(i).pkey
        '        .Cells("pkey_disfat").Value = logs(i).pkey_disfat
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

        '    Dim measures = Treatment.instance.GetDisfatLogMeasures(pkey_log)
        '    dsDisfat.Rows(i).GetChildRows("log_measure").SetCount(measures.Count)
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
        ordItem = OrderFactory.GetOrderItemByItemPkey(pkey)
        If Not String.IsNullOrEmpty(log_type) Then
            Select Case log_type
                Case "D"
                    Me.Text = "溶脂記錄表"
                    lblTitle.Text = "溶脂記錄表"
                Case "O"
                    Me.Text = "手術記錄表"
                    lblTitle.Text = "手術記錄表"
            End Select
        End If

        disfatObject = Treatment.instance.GetDisfatHeader(pkey)

        Dim qry = Treatment.instance.getCommentsAfterOperate(disfatObject.pkey)
        btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", qry.Count)

        LoadEmp()

        Dim ordHeader = OrderFactory.GetOrderByOrderNum(order_num)
        btnPhoto.LoadInitData(custInfo, ordHeader, ordItem)
        LoadOperateHours()
    End Sub

    ''' <summary>
    ''' 載入手術小時清單
    ''' </summary>
    ''' <remarks></remarks>
    Sub LoadOperateHours()
        Dim lst As New List(Of LookupString)
        Dim lu As LookupString
        For i As Double = 0.5 To 23.5 Step 0.5
            lu = New LookupString
            lst.Add(lu)
            lu.code = i
            lu.descr = valueParser(i)
        Next
        cboOperateHours.DataSource = lst
        cboOperateHours.DisplayMember = "descr"
        cboOperateHours.ValueMember = "code"
        cboOperateHours.Value = 0.5

        Dim dd As New UltraDropDown
        dd.DataSource = lst
        dd.DisplayMember = "descr"
        dd.ValueMember = "code"
        dd.DisplayLayout.Bands(0).Columns("code").Header.Caption = "數值"
        dd.DisplayLayout.Bands(0).Columns("code").CellAppearance.TextHAlign = HAlign.Center
        dd.DisplayLayout.Bands(0).Columns("descr").Header.Caption = "說明"
        dd.DisplayLayout.Bands(0).Columns("descr").Header.Appearance.TextHAlign = HAlign.Left
        dd.DisplayLayout.Bands(0).Columns("descr").CellAppearance.TextHAlign = HAlign.Left
        grdNurse.DisplayLayout.Bands(0).Columns("OperateHour").ValueList = dd

    End Sub

    Function valueParser(ByVal sender As Double) As String
        Dim i As Integer = 0
        Dim d As Double = 0
        Dim retVal As String = ""
        i = Math.Floor(sender)
        d = sender - Math.Floor(sender)
        If i > 0 Then
            retVal = String.Format("{0}時", i)
        End If
        If d > 0 Then
            If String.IsNullOrEmpty(retVal) Then
                retVal = String.Format("{0}分", d * 60)
            Else
                retVal = retVal & String.Format("{0}分", d * 60)
            End If
        End If
        Return retVal
    End Function

    Sub LoadEmp()
        Dim EmpLst = Emp.GetEmpByCriteria("", "", 0)
        For Each item In EmpLst
            Dim qryPosLst As List(Of sec_Position) = Emp.GetPositionsByEmpID(item.emp_id)
            Dim strEmpPos As String = ""
            For Each pos In qryPosLst
                If strEmpPos = "" Then
                    strEmpPos = pos.position
                Else
                    strEmpPos += "," & pos.position
                End If
            Next
            item.memo = String.Format("{0}[{1}]", item.emp_name, strEmpPos)
        Next
        Dim doctorList = EmpLst.Where(Function(p) p.memo.Contains("醫生")).ToList
        doctorList.Insert(0, New empp010 With {.emp_id = "", .memo = "--- 請選擇 ---"})
        cboDoctors.DataSource = doctorList
        cboDoctors.ValueMember = "emp_id"
        cboDoctors.DisplayMember = "memo"
        cboDoctors.SelectedIndex = 0

        Dim assistantList = EmpLst.ToList
        assistantList.Insert(0, New empp010 With {.emp_id = "", .memo = "--- 請選擇 ---"})
        'cboAssistants.DataSource = assistantList
        'cboAssistants.ValueMember = "emp_id"
        'cboAssistants.DisplayMember = "memo"
        'cboAssistants.SelectedIndex = 0
    End Sub

    Sub BindingControl()
        dtpOperateDate.DataBindings.Add("value", disfatObject, "operate_date", True, DataSourceUpdateMode.OnPropertyChanged)
        txtAnaesthesiaCost.DataBindings.Add("value", disfatObject, "anaesthesia_cost", True, DataSourceUpdateMode.OnPropertyChanged)


        cboOperateHours.DataBindings.Add("value", disfatObject, "operate_hours", True, DataSourceUpdateMode.OnPropertyChanged)
        txtRemarks.DataBindings.Add("value", disfatObject, "remarks", True, DataSourceUpdateMode.OnPropertyChanged)

        If disfatObject.closed_date <> Nothing Then
            lblClosedDate.Text = disfatObject.closed_date
            lblClosedDate.Tag = disfatObject.closed_date
        End If
        cboIsClosed.Value = IIf(disfatObject.is_closed = Nothing, False, disfatObject.is_closed)
        Dim emp_id As String = ordItem.closed_emp_id

        Dim empObj As empp010 = Emp.GetEmpByEmpID(emp_id)
        If empObj IsNot Nothing Then
            lblClosedEmpName.Text = empObj.emp_name
            lblClosedEmpName.Tag = ordItem.closed_emp_id
        End If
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
        If Not AllowEditRecordSheet(therapy_status) Then
            Exit Sub
        End If

        Dim frmLog As New frmTherapyDisfatDetail(pkey, heal_detail_no)
        If frmLog.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Dim log = frmLog.disfatLog
            Dim measures = frmLog.logMeasure
            If log IsNot Nothing Then
                Dim dr = grdResult.Rows.Band.AddNew
                dr.Tag = log
                dr.Cells("pkey").Value = log.pkey
                dr.Cells("pkey_disfat").Value = log.pkey_disfat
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
                    dsDisfat.Rows(dr.Index).GetChildRows("log_measure").SetCount(measures.Count)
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


    Function GetMeasures(ByVal dr As UltraGridChildBand) As List(Of therapy_disfat_meaure)
        logMeasures = New List(Of therapy_disfat_meaure)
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
            Dim frmLog As New frmTherapyDisfatDetail(pkey, heal_detail_no)
            frmLog.formMode = frmTherapyDisfatDetail.enuFormMode.modify
            frmLog.disfatLog = rw
            frmLog.logMeasure = GetMeasures(e.Row.ChildBands("log_measure"))

            If frmLog.ShowDialog() = Windows.Forms.DialogResult.OK Then
                Dim log = frmLog.disfatLog
                Dim measures = frmLog.logMeasure
                If log IsNot Nothing Then
                    Dim dr = e.Row
                    dr.Tag = log
                    dr.Cells("operate_status").Value = log.operate_status
                    dr.Cells("measure_date").Value = log.measure_date
                    dr.Cells("weight").Value = log.weight
                    dr.Cells("body_fat").Value = log.body_fat
                    dr.Cells("blood_pressure").Value = log.blood_pressure
                    dr.Cells("pulse").Value = log.pulse
                    dr.Cells("healthy_status").Value = log.healthy_status
                    dr.Update()
                    If measures IsNot Nothing Then
                        dsDisfat.Rows(e.Row.Index).GetChildRows("log_measure").SetCount(measures.Count)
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
        frm.heal_detail_no = disfatObject.heal_detail_no
        frm.pkey_item = disfatObject.pkey
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            btnCommentAfterOperate.Text = String.Format("術後追蹤 ({0})", frm.GetCommentCount)
        End If
    End Sub

    Private Sub cboDoctors_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDoctors.SelectionChangeCommitted
        Dim emp_id As String = cboDoctors.Value
        If Not String.IsNullOrEmpty(emp_id) Then
            Dim emp As empp010 = cboDoctors.SelectedItem.ListObject
            For Each item As ListViewItem In lvDoctors.Items
                If item.ImageKey = emp.emp_id Then
                    Factory.ShowBalloonTip(String.Format("醫生[{0}]已經存在", emp.emp_name))
                    Exit Sub
                End If
            Next
            Dim itm As New ListViewItem With {.Text = emp.emp_name, .ImageKey = emp.emp_id}
            itm.Tag = Guid.NewGuid
            lvDoctors.Items.Add(itm)
            cboDoctors.SelectedIndex = 0
        End If
    End Sub

    Private Sub lvDoctors_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles lvDoctors.KeyDown
        If e.KeyCode = Keys.Delete Then
            If lvDoctors.SelectedIndices.Count > 0 Then
                lvDoctors.SelectedItems(0).Remove()
            End If
        End If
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

    Private Sub lvAssistants_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles lvAssistants.KeyDown
        If e.KeyCode = Keys.Delete Then
            If lvAssistants.SelectedIndices.Count > 0 Then
                lvAssistants.SelectedItems(0).Remove()
            End If
        End If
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

    Private Sub btnExpenseLog_Click(sender As Object, e As EventArgs) Handles btnExpenseLog.Click
        Dim frm As New frmOperateCostLog(disfatObject.pkey)
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnaddNurse_Click(sender As Object, e As EventArgs) Handles btnaddNurse.Click
        If Not disfatObject.operate_hours.HasValue Then
            MessageBox.Show("必須先指定操作(手術)時數", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim poslst() As String = {"護士"}
        Dim frm As New Selectors.frmSelectEmp(poslst.ToList)
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim obj As New therapy_disfat_assistant
            obj.pkey = Guid.NewGuid
            obj.pkey_disfat = disfatObject.pkey
            obj.emp_id = frm.returnEMP.emp_id
            obj.emp_name = frm.returnEMP.emp_name
            obj.hours = disfatObject.operate_hours

            If grdNurse.Rows.Where(Function(p) CType(p.Tag, therapy_disfat_assistant).emp_id = obj.emp_id).Any Then
                Factory.ShowBalloonTip("跟診人員已經存在")
                Exit Sub
            End If

            Dim gr = grdNurse.Rows.Band.AddNew
            gr.Tag = obj
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = obj
            gr.Cells("EmpName").Value = obj.emp_name
            gr.Cells("OperateHour").Value = obj.hours
            gr.Update()
            grdNurse.PerformAction(UltraGridAction.EnterEditMode)
            gr.Cells("OperateHour").Activated = True
        End If
    End Sub

    Private Sub grdNurse_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdNurse.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "OperateHour"
                CType(e.Cell.Row.Tag, therapy_disfat_assistant).hours = e.Cell.Value
        End Select
    End Sub

    Private Sub grdNurse_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdNurse.BeforeCellUpdate
        Select Case e.Cell.Column.Key
            'Case "OperateHour"
            '    Dim OperateHour = disfatObject.operate_hours
            '    Dim NurseHour = e.Cell.Value
            '    If NurseHour > OperateHour Then
            '        MessageBox.Show(String.Format("跟診人員的跟診時數[{0}] 不得超過手術操作時數[{1}]", NurseHour, OperateHour), "系統提示", MessageBoxButtons.OK)
            '        grdNurse.PerformAction(UltraGridAction.EnterEditMode)
            '        e.Cell.Activated = True
            '        e.Cancel = True
            '    End If
        End Select
    End Sub
End Class