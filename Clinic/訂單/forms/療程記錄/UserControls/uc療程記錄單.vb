Imports System.ComponentModel
Imports System.Text.RegularExpressions
Imports Clinic13.Selectors
Imports Infragistics.UltraChart.Core.Layers
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinToolTip

Public Class uc療程記錄單
#Region "Properties"
    Private _RecItems As List(Of record_item)
    Public Property OrderItems As List(Of ord010_item)

    Public Property RecItems() As List(Of record_item)
        Get
            Return _RecItems
        End Get
        Set(ByVal value As List(Of record_item))
            _RecItems = value
        End Set
    End Property

    Private _record_id As Integer
    Public Property record_id() As Integer
        Get
            Return _record_id
        End Get
        Set(ByVal value As Integer)
            _record_id = value
        End Set
    End Property

    Private _IsDataDirty As Boolean
    Public Property IsDataDirty() As Boolean
        Get
            Return _IsDataDirty
        End Get
        Set(ByVal value As Boolean)
            _IsDataDirty = value
            UpdateButtonStatus()
        End Set
    End Property

    Private _record_item_id As Integer?
    Public Property record_item_id() As Integer?
        Get
            Return _record_item_id
        End Get
        Set(ByVal value As Integer?)
            _record_item_id = value
        End Set
    End Property

    Private _rec_item As record_item
    Public Property rec_item() As record_item
        Get
            Return _rec_item
        End Get
        Set(ByVal value As record_item)
            _rec_item = value
        End Set
    End Property

    Private _doctorList As List(Of record_item_doctor)
    Public Property doctorList() As List(Of record_item_doctor)
        Get
            Return _doctorList
        End Get
        Set(ByVal value As List(Of record_item_doctor))
            _doctorList = value
        End Set
    End Property
    Private _nurseList As List(Of record_item_nurse)
    Public Property nurseList() As List(Of record_item_nurse)
        Get
            Return _nurseList
        End Get
        Set(ByVal value As List(Of record_item_nurse))
            _nurseList = value
        End Set
    End Property
    Private _practitionerList As List(Of record_item_practitioner)
    Public Property practitionerList() As List(Of record_item_practitioner)
        Get
            Return _practitionerList
        End Get
        Set(ByVal value As List(Of record_item_practitioner))
            _practitionerList = value
        End Set
    End Property
    Private _anesthetistList As List(Of record_item_anesthetist)
    Public Property anesthetistList() As List(Of record_item_anesthetist)
        Get
            Return _anesthetistList
        End Get
        Set(ByVal value As List(Of record_item_anesthetist))
            _anesthetistList = value
        End Set
    End Property
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Dim rec As record = Nothing

    Public Property CommAnesthCostList As List(Of comm_AnesthCost)
#End Region

#Region "Constructors"
    Sub New(recInst As record, recordItemId As Integer?, anesthCostList As List(Of comm_AnesthCost))
        InitializeComponent()
        rec = recInst
        record_id = rec.record_id
        record_item_id = recordItemId

        CommAnesthCostList = anesthCostList
    End Sub
#End Region




    Private Sub uc療程記錄單_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        pb.Hide()
        bwInitLoad = Nothing
        bwUpdate = Nothing
    End Sub
    Private Sub uc療程記錄單_Load(sender As Object, e As EventArgs) Handles Me.Load
        dtpExecDate.Value = Nothing ' DateTime.Now
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar(LangTo("記錄單初始化中..."))
            bwInitLoad.RunWorkerAsync()
        End If

    End Sub
    Dim IsNewRecord As Boolean = False
    Dim HealUnits As List(Of heal_unit)
    Dim originQty As Double = 0
    Private Sub bwNewItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        HealUnits = OrderFactory.GetHealUnit()
        If Not record_item_id.HasValue Then
            IsNewRecord = True
        End If
        rec_item = OrderFactory.Get療程記記單(record_id, record_item_id)
        If Not record_item_id.HasValue Then
            If rec_item.record_state <> enuRecordState.Inserted Then
                record_item_id = rec_item.record_item_id
            End If
        End If
        If record_item_id.HasValue Then
            doctorList = OrderFactory.GetRecordItemDoctors(record_item_id)
            nurseList = OrderFactory.GetRecordItemNurses(record_item_id)
            practitionerList = OrderFactory.GetRecordItemPractitioners(record_item_id)
            anesthetistList = OrderFactory.GetRecordItemAnesthetists(record_item_id)
            ProdList = OrderFactory.GetRecordItemProdList(record_item_id)
            PractitionerServices = OrderFactory.GetRecordItemPractitionerServices(record_item_id)
        Else
            doctorList = New List(Of record_item_doctor)
            nurseList = New List(Of record_item_nurse)
            practitionerList = New List(Of record_item_practitioner)
            anesthetistList = New List(Of record_item_anesthetist)
            ProdList = New List(Of record_item_prod)
            PractitionerServices = New List(Of record_item_practitioner_service)
        End If

        If Not rec_item.anesthesia_cost.HasValue Then
            rec_item.anesthesia_cost = 0
        End If

        If frm療程記錄表.VolumeUnits Is Nothing Then
            frm療程記錄表.VolumeUnits = OrderFactory.GetVolumeUnit
        End If

        AddHandler rec_item.PropertyChanged, AddressOf OnPropertyChanged

        originQty = rec_item.qty
    End Sub

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        Select Case e.PropertyName

        End Select
        If rec_item.record_state <> enuRecordState.Inserted Then
            rec_item.record_state = enuRecordState.Modified
        End If
        IsDataDirty = True
        'UpdateButtonStatus()
    End Sub

    Sub UpdateButtonStatus()
        If rec_item.is_reviewed OrElse
            (OrderHeader IsNot Nothing AndAlso OrderHeader.is_closed.Value) = True Then
            pnlUpdate1.Visible = False
        Else
            If IsDataDirty Then
                btnUpdate.Enabled = True
                pnlUpdate.Visible = True
                btnUpdate1.Enabled = True
                pnlUpdate1.Visible = True

                If rec_item.record_state = enuRecordState.Inserted Then
                    btnUpdate.Text = "新增記錄"
                Else
                    btnUpdate.Text = "儲存變更"
                End If
            Else
                btnUpdate.Enabled = False
                pnlUpdate.Visible = False
                btnUpdate1.Enabled = False
                pnlUpdate1.Visible = False
            End If
        End If
    End Sub

    Sub LoadHealUnits()
        cbxDoctorUnit.DataSource = HealUnits
        cbxDoctorUnit.DisplayMember = "unit"
        cbxDoctorUnit.ValueMember = "unit"
        cbxDoctorUnit.Update()
    End Sub

    Public Event OnAddNewItem_Completed(sender As record_item)
    Public Event OnModifyItem_Completed(sender As record_item)

    Private Sub bwInitLoad_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwInitLoad.ProgressChanged

    End Sub
    Private Sub bwNewItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadHealUnits()
                        LoadDoctorGrid()
                        LoadNurseGrid()
                        LoadPractitionerGrid()
                        LoadAnesthetistGrid()
                        LoadProdGrid()
                        LoadPractitionerServiceGrid()

                        cbxDoctorActualUnit.DataSource = frm療程記錄表.VolumeUnits
                        cbxDoctorActualUnit.DisplayMember = "unit"
                        cbxDoctorActualUnit.ValueMember = "unit"

                        If IsNewRecord Then
                            'RaiseEvent OnAddNewItem_Completed(rec_item)
                            IsDataDirty = True
                        End If
                        BindControls()

                        order_item = Nothing
                        If OrderItems IsNot Nothing Then
                            order_item = OrderItems(0)

                            lblUseUnit.Text = order_item.use_unit
                            If Not order_item.total_use_qty.HasValue Then
                                order_item.total_use_qty = 0
                            End If
                        End If

                        If rec_item IsNot Nothing Then
                            If rec_item.is_reviewed = True OrElse
                            (OrderHeader IsNot Nothing AndAlso OrderHeader.is_closed.Value) = True Then
                                RecordMode(False)
                            Else
                                RecordMode(True)
                            End If

                            UpdateTimeSpan("E", rec_item.execute_time, rec_item.execute_time_end)

                            UpdateTimeSpan("D", rec_item.doctor_execute_time_from, rec_item.doctor_execute_time_end)

                            UpdateTimeSpan("A", rec_item.anesth_execute_time_from, rec_item.anesth_execute_time_end)


                        End If

                        If rec IsNot Nothing Then
                            lblUseQtyUnit.Text = String.Format("({0})", rec.use_unit)
                        End If
                        pb.Hide()

                        If Not record_item_id.HasValue Then
                            btnUpdate1.PerformClick()
                        End If
                    End Sub)
    End Sub

    Sub RecordMode(isEnabled As Boolean)
        pnlExecuteTime.Enabled = isEnabled
        pnlExecuteTime1.Enabled = isEnabled
        pnlExecuteTime2.Enabled = isEnabled

        pnlExecuteStaff.Enabled = isEnabled

        txtUseQty.ReadOnly = Not isEnabled

        'pnl使用耗材Header.Enabled = isEnabled
        btnAddProd.Enabled = isEnabled
        grdProd.Enabled = isEnabled

        btnAddPractitionerService.Enabled = isEnabled
        grdPractitionerService.Enabled = isEnabled

        'pnlDoctorBonus.Enabled = isEnabled
        pnlDoctorPerc.Enabled = isEnabled
        pnlDoctorUnit.Enabled = isEnabled
        pnlDoctorPart.Enabled = isEnabled
        pnlDoctorSingle.Enabled = isEnabled

        'txtAnesthesiaCost.ReadOnly = Not isEnabled
        txtExamFee.ReadOnly = Not isEnabled
        txtComment.ReadOnly = Not isEnabled

        cbxDoctorActualUnit.Enabled = isEnabled
        txtDoctorActualQty.Enabled = isEnabled
    End Sub

    Dim order_item As ord010_item = Nothing

    Sub BindControls()
        dtpExecDate.DataBindings.Clear()
        txtExecuteTime.DataBindings.Clear()
        txtExecuteTimeEnd.DataBindings.Clear()

        txtExecuteTime_doctor.DataBindings.Clear()
        txtExecuteTimeEnd_doctor.DataBindings.Clear()

        txtExecuteTime_anesth.DataBindings.Clear()
        txtExecuteTimeEnd_anesth.DataBindings.Clear()


        txtUseQty.DataBindings.Clear()
        txtComment.DataBindings.Clear()
        txtAnesthesiaCost.DataBindings.Clear()
        txtExamFee.DataBindings.Clear()

        cbxDoctorActualUnit.DataBindings.Clear()
        txtDoctorActualQty.DataBindings.Clear()

        cbxDoctorActualUnit.DataBindings.Add("value", rec_item, "doctor_actual_unit", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDoctorActualQty.DataBindings.Add("text", rec_item, "doctor_actual_qty", True, DataSourceUpdateMode.OnPropertyChanged)

        dtpExecDate.DataBindings.Add("value", rec_item, "execute_date", True, DataSourceUpdateMode.OnPropertyChanged)
        'cbxTimePeriod.DataBindings.Add("value", rec_item, "time_period", True, DataSourceUpdateMode.OnPropertyChanged)
        txtExecuteTime.DataBindings.Add("text", rec_item, "execute_time", True, DataSourceUpdateMode.OnPropertyChanged)
        'cbxTimePeriodEnd.DataBindings.Add("value", rec_item, "time_period_end", True, DataSourceUpdateMode.OnPropertyChanged)
        txtExecuteTimeEnd.DataBindings.Add("text", rec_item, "execute_time_end", True, DataSourceUpdateMode.OnPropertyChanged)

        txtExecuteTime_doctor.DataBindings.Add("text", rec_item, "doctor_execute_time_from", True, DataSourceUpdateMode.OnPropertyChanged)
        txtExecuteTimeEnd_doctor.DataBindings.Add("text", rec_item, "doctor_execute_time_end", True, DataSourceUpdateMode.OnPropertyChanged)

        txtExecuteTime_anesth.DataBindings.Add("text", rec_item, "anesth_execute_time_from", True, DataSourceUpdateMode.OnPropertyChanged)
        txtExecuteTimeEnd_anesth.DataBindings.Add("text", rec_item, "anesth_execute_time_end", True, DataSourceUpdateMode.OnPropertyChanged)


        txtUseQty.DataBindings.Add("text", rec_item, "qty", True, DataSourceUpdateMode.OnPropertyChanged)
        txtComment.DataBindings.Add("text", rec_item, "comment", True, DataSourceUpdateMode.OnPropertyChanged)
        txtAnesthesiaCost.DataBindings.Add("text", rec_item, "anesthesia_cost", True, DataSourceUpdateMode.OnPropertyChanged, 0)
        txtExamFee.DataBindings.Add("text", rec_item, "exam_fee", True, DataSourceUpdateMode.OnPropertyChanged, 0)

        rbtnPart.DataBindings.Clear()
        rbtnPerc.DataBindings.Clear()
        rbtnUnit.DataBindings.Clear()
        rbtnSingle.DataBindings.Clear()

        rbtnPerc.DataBindings.Add("Checked", rec_item, "doctor_bonus_perc", True, DataSourceUpdateMode.OnPropertyChanged, False)
        rbtnUnit.DataBindings.Add("Checked", rec_item, "doctor_bonus_unit", True, DataSourceUpdateMode.OnPropertyChanged, False)
        rbtnPart.DataBindings.Add("Checked", rec_item, "doctor_bonus_part", True, DataSourceUpdateMode.OnPropertyChanged, False)
        rbtnSingle.DataBindings.Add("Checked", rec_item, "doctor_bonus_single", True, DataSourceUpdateMode.OnPropertyChanged, False)

        txtDoctorPerc.DataBindings.Clear()
        txtDoctorPerc.DataBindings.Add("text", rec_item, "doctor_perc", True, DataSourceUpdateMode.OnPropertyChanged)

        cbxDoctorUnit.DataBindings.Clear()
        cbxDoctorUnit.DataBindings.Add("Value", rec_item, "doctor_unit", True, DataSourceUpdateMode.OnPropertyChanged)

        txtDoctorUnitVolume.DataBindings.Clear()
        txtDoctorUnitVolume.DataBindings.Add("text", rec_item, "doctor_unit_volume", True, DataSourceUpdateMode.OnPropertyChanged)

        txtDoctorPartCount.DataBindings.Clear()
        txtDoctorPartCount.DataBindings.Add("text", rec_item, "doctor_count_part", True, DataSourceUpdateMode.OnPropertyChanged)

        txtDoctorSingleCount.DataBindings.Clear()
        txtDoctorSingleCount.DataBindings.Add("text", rec_item, "doctor_count_single", True, DataSourceUpdateMode.OnPropertyChanged)

        Dim total_hours As Integer? = rec_item.total_hours
        Dim total_minutes As Integer? = rec_item.total_minutes
        If Not total_hours.HasValue Then
            total_hours = 0
        End If
        If Not total_minutes.HasValue Then
            total_minutes = 0
        End If

        Dim ts As New TimeSpan(total_hours, total_minutes, 0)
        spnTotalHours.Value = ts
        spnTotalHours.Format = Infragistics.Win.TimeSpanFormat.Hours

        Dim total_hours_doctor As Integer? = rec_item.doctor_total_hours
        Dim total_minutes_doctor As Integer? = rec_item.doctor_total_minutes
        If Not total_hours_doctor.HasValue Then
            total_hours_doctor = 0
        End If
        If Not total_minutes_doctor.HasValue Then
            total_minutes_doctor = 0
        End If

        Dim ts_doctor As New TimeSpan(total_hours_doctor, total_minutes_doctor, 0)
        spnTotalHours_doctor.Value = ts_doctor
        spnTotalHours_doctor.Format = Infragistics.Win.TimeSpanFormat.Hours


        Dim total_hours_anesth As Integer? = rec_item.anesth_total_hours
        Dim total_minutes_anesth As Integer? = rec_item.anesth_total_minutes
        If Not total_hours_anesth.HasValue Then
            total_hours_anesth = 0
        End If
        If Not total_minutes_anesth.HasValue Then
            total_minutes_anesth = 0
        End If

        Dim ts_anesth As New TimeSpan(total_hours_anesth, total_minutes_anesth, 0)
        spnTotalHours_anesth.Value = ts_anesth
        spnTotalHours_anesth.Format = Infragistics.Win.TimeSpanFormat.Hours
    End Sub

    Private Sub executeTime_Paint(sender As Object, e As PaintEventArgs) Handles spnTotalHours.Paint
        If spnTotalHours.Value IsNot Nothing Then
            Dim ts As TimeSpan
            If spnTotalHours.Value.GetType() Is GetType(System.TimeSpan) Then
                ts = CType(spnTotalHours.Value, TimeSpan)
            ElseIf spnTotalHours.Value.GetType() Is GetType(Infragistics.Win.FormattedTimeSpan) Then
                ts = CType(spnTotalHours.Value, Infragistics.Win.FormattedTimeSpan).TimeSpan
            End If
            Dim total_hours As Integer = ts.Hours
            Dim total_minutes As Integer = ts.Minutes
            If rec_item IsNot Nothing Then
                rec_item.total_hours = total_hours
                rec_item.total_minutes = total_minutes
            End If
            'lblExecuteTimeTail.Text = String.Format(" (共 {0}小時 {1}分鐘)", total_hours, total_minutes)
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click, btnUpdate1.Click
        grdAnesthetist.PerformAction(UltraGridAction.ExitEditMode)
        If Not ValidateFields() Then
            Exit Sub
        End If
        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar(LangTo("儲存變更中..."))
            If Not rec_item.doctor_count_part.HasValue Then
                rec_item.doctor_count_part = 1
            End If
            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Function ConvertExecuteDateTime(executeDate As Date, executeTime As String) As DateTime
        Dim retVal As DateTime

        Dim reg As New Regex("^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$")
        If Not reg.IsMatch(executeTime) Then
            Throw New Exception(String.Format("執行時間[{0}] 格式不對" & vbCrLf & "正確格式為 [00-23]:[00-59]", executeTime))
        End If

        Dim arr = executeTime.Split(":")
        Dim hr As Integer = arr(0)
        Dim mn As Integer = arr(1)
        If hr = 24 Then
            hr = 0
        End If

        retVal = New DateTime(executeDate.Year, executeDate.Month, executeDate.Day, hr, mn, 0)
        Return retVal
    End Function
    Function ValidateFields() As Boolean
        Dim retVal As Boolean = True
        Dim qty = rec_item.qty
        Dim record_item_id = rec_item.record_item_id
        Dim used_qty = RecItems.Where(Function(p) p.record_item_id <> record_item_id).ToList().Sum(Function(p) p.qty)
        Dim total_use_qty = rec.total_use_qty
        Dim execute_date As Date = dtpExecDate.Value
        Dim svrDate = Factory.ServerDateTime
        Try
            If execute_date > svrDate Then
                MessageBox.Show(String.Format("執行日期[{0}]不允許大於今天]", execute_date.ToString("yyyy年MM月dd日")), "系統警告", MessageBoxButtons.OK)
                dtpExecDate.Focus()
                dtpExecDate.SelectAll()
                retVal = False
                Return retVal
            End If
            If Not qty.HasValue OrElse (qty.HasValue AndAlso qty.Value = 0) Then
                MessageBox.Show(String.Format("訂單消耗數量必須大於 0", execute_date.ToString("yyyy年MM月dd日")), "系統警告", MessageBoxButtons.OK)
                txtUseQty.Focus()
                txtUseQty.SelectAll()
                retVal = False
                Return retVal
            End If
            Dim record_id = rec_item.record_id
            Dim lst = OrderItems.Where(Function(p) p.record_id.HasValue AndAlso p.record_id.Value = record_id.Value).ToList()
            Dim qty_avails As New List(Of Decimal)
            Dim msg As String = ""

            Dim saleTypes As String() = {"B", "F", "P", "R", "D", "S1"}
            For Each item In lst
                Dim sharedPayment = item.shared_payment
                Dim saleType As String = item.sale_type
                Dim salePrice As Integer
                If item.parent_pkey.HasValue Then
                    salePrice = item.event_sale_price
                Else
                    salePrice = item.sale_price
                End If

                Dim qty1 = item.qty
                Dim qty_avail As Decimal
                If salePrice > 0 Then
                    qty_avail = (CType(total_use_qty, Decimal) * CType(sharedPayment, Decimal)) / salePrice
                    qty_avail = Math.Round(qty_avail, 1)
                Else
                    If saleTypes.Contains(saleType) Then
                        qty_avail = CType(total_use_qty, Decimal)
                    Else
                        qty_avail = 0
                    End If
                End If

                qty_avails.Add(qty_avail)
            Next
            If qty_avails.Count > 0 Then
                total_use_qty = qty_avails.Min(Function(p) p)
            End If

            'Dim balance = rec.available_use_qty - (rec.used_qty - originQty)
            Dim balance As Double = 0
            If IsNewRecord Then
                balance = rec.available_use_qty - rec.used_qty
            Else
                balance = rec.available_use_qty - (rec.used_qty - originQty)
            End If


            If qty <= 0 Then
                msg = String.Format("消耗數量 必須大於 0", qty, balance, rec.use_unit)
                Throw New Exception(msg)
            ElseIf qty > balance Then
                msg = String.Format("消耗數量 {0}{2} 己超過收款分配可使用的數量 {1}{2}", qty, balance, rec.use_unit)
                Throw New Exception(msg)
            End If

            Dim executeDate As Date = dtpExecDate.Value
            Dim executeTimeFrom As String = txtExecuteTime.Text
            Dim executeTimeEnd As String = txtExecuteTimeEnd.Text
            'Dim periodFrom As String = cbxTimePeriod.Value
            'Dim periodEnd As String = cbxTimePeriodEnd.Value

            Dim executeDateTme_From As Date
            Dim executeDateTme_End As Date

            If Not String.IsNullOrEmpty(executeTimeFrom) _
                AndAlso Not String.IsNullOrEmpty(executeTimeEnd) Then

                executeDateTme_From = ConvertExecuteDateTime(executeDate, executeTimeFrom)
                executeDateTme_End = ConvertExecuteDateTime(executeDate, executeTimeEnd)
                If executeDateTme_From > executeDateTme_End Then
                    msg = String.Format("執行開始時間[{0}]不得晚於結束時間[{1}]", executeDateTme_From.ToString("HH:mm"), executeDateTme_End.ToString("HH:mm"))
                    txtExecuteTime.Focus()
                    txtExecuteTime.SelectAll()
                    Throw New Exception(msg)
                    Exit Function
                End If
            ElseIf Not String.IsNullOrEmpty(executeTimeFrom) _
                AndAlso String.IsNullOrEmpty(executeTimeEnd) Then
                msg = String.Format("護理師有執行 開始時間[{0}], 但無 結束時間", executeTimeFrom)
                txtExecuteTimeEnd.Focus()
                Throw New Exception(msg)
                Exit Function
            ElseIf String.IsNullOrEmpty(executeTimeFrom) _
            AndAlso Not String.IsNullOrEmpty(executeTimeEnd) Then
                msg = String.Format("護理師有執行 結束時間[{0}], 但無 開始時間", executeTimeEnd)
                txtExecuteTime.Focus()
                Throw New Exception(msg)
                Exit Function
            End If


            executeTimeFrom = txtExecuteTime_doctor.Text
            executeTimeEnd = txtExecuteTimeEnd_doctor.Text

            If Not String.IsNullOrEmpty(executeTimeFrom) _
                AndAlso Not String.IsNullOrEmpty(executeTimeEnd) Then
                'periodFrom = cbxTimePeriod_doctor.Value
                'periodEnd = cbxTimePeriodEnd_doctor.Value
                executeDateTme_From = ConvertExecuteDateTime(executeDate, executeTimeFrom) ', periodFrom)
                executeDateTme_End = ConvertExecuteDateTime(executeDate, executeTimeEnd) ', periodEnd)
                If executeDateTme_From > executeDateTme_End Then
                    msg = String.Format("醫師執行開始時間[{0}]不得晚於結束時間[{1}]", executeDateTme_From.ToString("HH:mm"), executeDateTme_End.ToString("HH:mm"))
                    txtExecuteTime_doctor.Focus()
                    txtExecuteTime_doctor.SelectAll()
                    Throw New Exception(msg)
                    Exit Function
                End If

            ElseIf Not String.IsNullOrEmpty(executeTimeFrom) _
            AndAlso String.IsNullOrEmpty(executeTimeEnd) Then
                msg = String.Format("醫師有執行 開始時間[{0}], 但無 結束時間", executeTimeFrom)
                txtExecuteTimeEnd_doctor.Focus()
                Throw New Exception(msg)
                Exit Function
            ElseIf String.IsNullOrEmpty(executeTimeFrom) _
            AndAlso Not String.IsNullOrEmpty(executeTimeEnd) Then
                msg = String.Format("醫師有執行 結束時間[{0}], 但無 開始時間", executeTimeEnd)
                txtExecuteTime_doctor.Focus()
                Throw New Exception(msg)
                Exit Function
            End If


            executeTimeFrom = txtExecuteTime_anesth.Text
            executeTimeEnd = txtExecuteTimeEnd_anesth.Text

            If Not String.IsNullOrEmpty(executeTimeFrom) _
                AndAlso Not String.IsNullOrEmpty(executeTimeEnd) Then
                executeDateTme_From = ConvertExecuteDateTime(executeDate, executeTimeFrom) ', periodFrom)
                executeDateTme_End = ConvertExecuteDateTime(executeDate, executeTimeEnd) ', periodEnd)
                If executeDateTme_From > executeDateTme_End Then
                    msg = String.Format("麻醉師執行開始時間[{0}]不得晚於結束時間[{1}]", executeDateTme_From.ToString("HH:mm"), executeDateTme_End.ToString("HH:mm"))
                    txtExecuteTime_anesth.Focus()
                    txtExecuteTime_anesth.SelectAll()
                    Throw New Exception(msg)
                    Exit Function
                End If

            ElseIf Not String.IsNullOrEmpty(executeTimeFrom) _
            AndAlso String.IsNullOrEmpty(executeTimeEnd) Then
                msg = String.Format("麻醉師有執行 開始時間[{0}], 但無 結束時間", executeTimeFrom)
                txtExecuteTimeEnd_anesth.Focus()
                Throw New Exception(msg)
                Exit Function
            ElseIf String.IsNullOrEmpty(executeTimeFrom) _
            AndAlso Not String.IsNullOrEmpty(executeTimeEnd) Then
                msg = String.Format("麻醉師有執行 結束時間[{0}], 但無 開始時間", executeTimeEnd)
                txtExecuteTime_anesth.Focus()
                Throw New Exception(msg)
                Exit Function
            End If

            If anesthetistList.Count > 0 Then
                If String.IsNullOrEmpty(executeTimeFrom) OrElse
                        String.IsNullOrEmpty(executeTimeEnd) Then
                    msg = "有設定麻醉師但未完成操作時間設定"
                    If String.IsNullOrEmpty(executeTimeFrom) Then
                        txtExecuteTime_anesth.Focus()
                    ElseIf String.IsNullOrEmpty(executeTimeend) Then
                        txtExecuteTimeEnd_anesth.Focus()
                    End If

                    Throw New Exception(msg)
                    Exit Function
                End If
            End If


            If cbxDoctorActualUnit.SelectedIndex >= 0 _
                AndAlso Not (rec_item.doctor_actual_qty.HasValue AndAlso rec_item.doctor_actual_qty.Value > 0) Then
                txtDoctorActualQty.Focus()
                msg = LangTo("療程實際使用單位已選取" & vbCrLf & "療程實際使用數量必須填寫")
                Throw New Exception(msg)
            ElseIf Not String.IsNullOrEmpty(txtDoctorActualQty.Text) Then
                Dim decVal As Decimal
                If Not Decimal.TryParse(txtDoctorActualQty.Text, decVal) Then
                    txtDoctorActualQty.Focus()
                    msg = LangTo("療程實際使用數量必須為數字")
                    Throw New Exception(msg)
                End If
            End If
        Catch ex As Exception
            retVal = False
            Dim msg As String = ex.Message
            MessageBox.Show(LangTo(msg), LangTo("系統提示"))
        End Try
        Return retVal
    End Function

    Private _PractitionerServices As List(Of record_item_practitioner_service)
    Public Property PractitionerServices() As List(Of record_item_practitioner_service)
        Get
            Return _PractitionerServices
        End Get
        Set(ByVal value As List(Of record_item_practitioner_service))
            _PractitionerServices = value
        End Set
    End Property

    Private _ProdList As List(Of record_item_prod)
    Public Property ProdList() As List(Of record_item_prod)
        Get
            Return _ProdList
        End Get
        Set(ByVal value As List(Of record_item_prod))
            _ProdList = value
        End Set
    End Property

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = OrderFactory.UpdateRecordItem(rec_item, doctorList, nurseList, practitionerList, anesthetistList, PractitionerServices, ProdList)
        If rs.IsSuccess Then
            originQty = rec_item.qty
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           If rs.IsSuccess Then
                               pnlUpdate.Visible = False
                               pnlUpdate1.Visible = False
                               IsDataDirty = False
                               Select Case rec_item.record_state
                                   Case enuRecordState.Inserted
                                       Factory.ShowBalloonTip(LangTo("新增記錄完成"))
                                       RaiseEvent OnAddNewItem_Completed(rs.Tag)
                                       'rec_item = rs.Tag
                                       'AddHandler rec_item.PropertyChanged, AddressOf OnPropertyChanged
                                       'BindControls()
                                   Case Else
                                       Factory.ShowBalloonTip(LangTo("儲存變更完成"))
                                       RaiseEvent OnModifyItem_Completed(rec_item)
                               End Select
                               rec_item.record_state = enuRecordState.None
                           Else
                               MessageBox.Show(rs.message, LangTo("儲存失敗"), MessageBoxButtons.OK)
                           End If
                       End Sub)
    End Sub

    Private Sub grdDoctor_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdDoctor.AfterRowsDeleted
        IsDataDirty = True
        UpdateButtonStatus()
    End Sub

    Private Sub grdDoctor_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdDoctor.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim msg As String = ""
            msg = String.Format("確定移除 {0} 筆貟料", e.Rows.Count)
            If MessageBox.Show(msg, "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If
            For Each r In e.Rows
                Dim dc As record_item_doctor = r.Tag
                Dim doctor_item_id = dc.doctor_item_id
                Dim lst = doctorList.Where(Function(p) p.doctor_item_id = doctor_item_id).ToList()
                For Each d In lst
                    d.RecordState = BaseBeauty.enuRecordState.Deleted
                Next
            Next
        End If
    End Sub

    Private Sub grdDoctor_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdDoctor.InitializeLayout

    End Sub

    Private Sub btnAddDoctor_Click(sender As Object, e As EventArgs) Handles btnAddDoctor.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList As New List(Of String)
        posList.Add("醫生")
        frm.positionList = posList
        frm.existItems = doctorList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Select(Function(p) p.doctor_id).ToList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            Dim emp_id = emp.emp_id
            Dim emp_name = emp.emp_name
            If doctorList.Where(Function(p) p.doctor_id = emp_id AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).Any Then
                MessageBox.Show(LangTo(String.Format("[{0}]已經存在", emp_name)), LangTo("重覆提示"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newInst As New record_item_doctor
            newInst = New record_item_doctor
            newInst.doctor_item_id = Guid.NewGuid
            If record_item_id.HasValue Then
                newInst.record_item_id = record_item_id
            End If
            newInst.doctor_id = emp_id
            newInst.doctor_name = emp.emp_name
            newInst.create_time = DateTime.Now
            newInst.create_user = CurrentUser.instance.LoginInfo.emp_name
            newInst.RecordState = BaseBeauty.enuRecordState.Inserted
            doctorList.Add(newInst)

            LoadDoctorGrid()

            IsDataDirty = True
            UpdateButtonStatus()
        End If


    End Sub

    Sub LoadDoctorGrid()
        dsDoctor.Rows.Clear()
        Dim lst = doctorList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsDoctor.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdDoctor.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("doctor_name", lst(i).doctor_name)
            gr.Update()
        Next
    End Sub

    Sub LoadNurseGrid()
        dsNurse.Rows.Clear()
        Dim lst = nurseList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsNurse.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdNurse.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("emp_name", lst(i).nurse_name)
            gr.Update()
        Next
    End Sub

    Sub LoadPractitionerGrid()
        dsPractitioner.Rows.Clear()
        Dim lst = practitionerList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsPractitioner.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdPractitioner.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("emp_name", lst(i).practitioner_name)
            gr.Update()
        Next
    End Sub

    Sub LoadAnesthetistGrid()
        dsAnesthetist.Rows.Clear()
        Dim lst = anesthetistList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsAnesthetist.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdAnesthetist.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("emp_name", lst(i).anesthetist_name)
            dr.SetCellValue("cost", lst(i).cost)
            gr.Update()
        Next

        If lst.Count > 0 Then
            Dim gr = grdAnesthetist.Rows(lst.Count - 1)
            Dim dc As record_item_anesthetist = gr.Tag
            If dc.RecordState = BaseBeauty.enuRecordState.Inserted Then
                grdAnesthetist.Update()
                gr.Cells("cost").Activated = True
                grdAnesthetist.PerformAction(UltraGridAction.EnterEditMode)
            End If
        End If

    End Sub

    Sub LoadProdGrid()
        Dim lst = ProdList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsProd.Rows.Clear()
        dsProd.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdProd.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As record_item_prod = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("prod_no", dc.prod_no)
            dr.SetCellValue("prod_name", dc.prod_name)
            dr.SetCellValue("prod_spec", dc.prod_spec)
            dr.SetCellValue("prod_unit", dc.prod_unit)
            If Not dc.qty.HasValue Then
                dc.qty = 0
            End If
            dr.SetCellValue("qty", dc.qty)
            dr.SetCellValue("linked_item_count", dc.linked_item_count)

            gr.Update()
        Next
    End Sub

    Sub LoadPractitionerServiceGrid()

        Dim lst = PractitionerServices.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsPractitionerSevice.Rows.Clear()
        dsPractitionerSevice.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdPractitionerService.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As record_item_practitioner_service = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("service_name", dc.service_name)
            dr.SetCellValue("unit", dc.unit)
            If Not dc.qty.HasValue Then
                dc.qty = 0
            End If
            dr.SetCellValue("qty", dc.qty)
            Dim position As String = dc.position
            Select Case position
                Case "護士"
                    position = "護理師"
                Case "醫美師"
                    position = "美容師"
            End Select
            dr.SetCellValue("position", position)
            gr.Update()
        Next
    End Sub

    Private Sub btnRemoveDoctor_Click(sender As Object, e As EventArgs) Handles btnRemoveDoctor.Click
        If grdDoctor.Selected.Rows.Count > 0 Then
            grdDoctor.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub grdDoctor_Paint(sender As Object, e As PaintEventArgs) Handles grdDoctor.Paint
        If grdDoctor.Selected.Rows.Count > 0 Then
            btnRemoveDoctor.Enabled = True
        Else
            btnRemoveDoctor.Enabled = False
        End If
    End Sub

    Private Sub btnAddNurse_Click(sender As Object, e As EventArgs) Handles btnAddNurse.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.MultipleSelect)
        Dim posList As New List(Of String)
        posList.Add("護士")
        frm.positionList = posList
        frm.existItems = nurseList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Select(Function(p) p.nurser_id).ToList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emps = frm.returnRows
            For Each emp In emps
                Dim emp_id = emp.emp_id
                Dim emp_name = emp.emp_name
                If nurseList.Where(Function(p) p.nurser_id = emp_id AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).Any Then
                    Continue For
                End If
                Dim newInst As New record_item_nurse
                newInst.nurse_item_id = Guid.NewGuid
                If record_item_id.HasValue Then
                    newInst.record_item_id = record_item_id
                End If
                newInst.nurser_id = emp_id
                newInst.nurse_name = emp.emp_name
                newInst.create_time = DateTime.Now
                newInst.create_user = CurrentUser.instance.LoginInfo.emp_name
                newInst.RecordState = BaseBeauty.enuRecordState.Inserted
                nurseList.Add(newInst)
            Next

            LoadNurseGrid()
            IsDataDirty = True
            UpdateButtonStatus()
        End If
    End Sub

    Private Sub btnAddPractitioner_Click(sender As Object, e As EventArgs) Handles btnAddPractitioner.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        Dim posList = New String() {"醫美師", "護士", "諮詢師"}.ToList()
        Dim excList = New String() {"系統管理員"}.ToList()
        frm.positionList = posList
        frm.ExcludeList = excList
        frm.existItems = practitionerList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Select(Function(p) p.practitioner_id).ToList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            Dim emp_id = emp.emp_id
            Dim emp_name = emp.emp_name

            If practitionerList.Where(Function(p) p.practitioner_id = emp_id AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).Any Then
                MessageBox.Show(LangTo(String.Format("[{0}]已經存在", emp_name)), LangTo("重覆提示"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newInst As New record_item_practitioner
            newInst.practitioner_item_id = Guid.NewGuid
            If record_item_id.HasValue Then
                newInst.record_item_id = record_item_id
            End If
            newInst.practitioner_id = emp_id
            newInst.practitioner_name = emp.emp_name
            newInst.create_time = DateTime.Now
            newInst.create_user = CurrentUser.instance.LoginInfo.emp_name
            newInst.RecordState = BaseBeauty.enuRecordState.Inserted
            practitionerList.Add(newInst)

            LoadPractitionerGrid()

            IsDataDirty = True
            UpdateButtonStatus()
        End If
    End Sub

    Private Sub btnAddAnesthetist_Click(sender As Object, e As EventArgs) Handles btnAddAnesthetist.Click
        If String.IsNullOrEmpty(txtExecuteTime_anesth.Text) OrElse
            String.IsNullOrEmpty(txtExecuteTimeEnd_anesth.Text) Then
            MessageBox.Show("麻醉師操作時間必須需完成填寫", "系統提示", MessageBoxButtons.OK)
            If String.IsNullOrEmpty(txtExecuteTime_anesth.Text) Then
                txtExecuteTime_anesth.Focus()
            ElseIf String.IsNullOrEmpty(txtExecuteTimeEnd_anesth.Text) Then
                txtExecuteTimeEnd_anesth.Focus()
            End If
            Exit Sub
        End If
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        frm.positionList = {"麻醉師", "麻醉醫師", "麻醉護理師"}.ToList()

        frm.existItems = anesthetistList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Select(Function(p) p.anesthetist_id).ToList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            Dim emp_id = emp.emp_id
            Dim emp_name = emp.emp_name
            Dim pos As sec_Position = emp.Tag

            If anesthetistList.Where(Function(p) p.anesthetist_id = emp_id AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).Any Then
                MessageBox.Show(LangTo(String.Format("[{0}]已經存在", emp_name)), LangTo("重覆提示"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newInst As New record_item_anesthetist
            newInst.anesthetist_item_id = Guid.NewGuid
            If record_item_id.HasValue Then
                newInst.record_item_id = record_item_id
            End If
            newInst.anesthetist_id = emp_id
            newInst.anesthetist_name = emp.emp_name
            newInst.cost = 0
            newInst.position_cost = 0
            newInst.create_time = DateTime.Now
            newInst.create_user = CurrentUser.instance.LoginInfo.emp_name
            newInst.RecordState = BaseBeauty.enuRecordState.Inserted
            If pos IsNot Nothing Then
                newInst.position_id = pos.position_id
                newInst.position_name = pos.position
                Dim totalHours As Double = 0
                If rec_item IsNot Nothing Then
                    If Not rec_item.anesth_total_hours.HasValue Then
                        rec_item.anesth_total_hours = 0
                    End If
                    If Not rec_item.anesth_total_minutes.HasValue Then
                        rec_item.anesth_total_minutes = 0
                    End If
                End If
                totalHours = rec_item.anesth_total_hours + Convert.ToDouble(rec_item.anesth_total_minutes) / 60
                Dim qry = CommAnesthCostList.Where(Function(f) f.Hour >= totalHours).OrderBy(Function(f) f.Hour).FirstOrDefault
                If qry IsNot Nothing Then
                    Select Case pos.position
                        Case "麻醉師", "麻醉醫師"
                            newInst.position_cost = qry.DoctorCost
                        Case "麻醉護理師"
                            newInst.position_cost = qry.NurseCost
                    End Select
                    newInst.cost = newInst.position_cost
                End If


            End If
            anesthetistList.Add(newInst)

            LoadAnesthetistGrid()

            IsDataDirty = True
            UpdateButtonStatus()

            UpdateAnesthesiaCost()
        End If
    End Sub

    Private Sub grdNurse_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdNurse.AfterRowsDeleted
        IsDataDirty = True
        UpdateButtonStatus()
    End Sub

    Private Sub grdNurse_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdNurse.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim msg As String = ""
            msg = LangTo(String.Format("確定移除 {0} 筆貟料", e.Rows.Count))
            If MessageBox.Show(msg, LangTo("刪除警告"), MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If
            For Each r In e.Rows
                Dim dc As record_item_nurse = r.Tag
                Dim item_id = dc.nurse_item_id
                Dim lst = nurseList.Where(Function(p) p.nurse_item_id = item_id).ToList()
                For Each d In lst
                    d.RecordState = BaseBeauty.enuRecordState.Deleted
                Next
            Next
        End If
    End Sub

    Private Sub grdNurse_Paint(sender As Object, e As PaintEventArgs) Handles grdNurse.Paint
        If grdNurse.Selected.Rows.Count > 0 Then
            btnRemoveNurse.Enabled = True
        Else
            btnRemoveNurse.Enabled = False
        End If
    End Sub

    Private Sub grdPractitioner_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdPractitioner.AfterRowsDeleted
        IsDataDirty = True
        UpdateButtonStatus()
    End Sub

    Private Sub grdPractitioner_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdPractitioner.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim msg As String = ""
            msg = LangTo(String.Format("確定移除 {0} 筆貟料", e.Rows.Count))
            If MessageBox.Show(msg, LangTo("刪除警告"), MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If
            For Each r In e.Rows
                Dim dc As record_item_practitioner = r.Tag
                Dim item_id = dc.practitioner_item_id
                Dim lst = practitionerList.Where(Function(p) p.practitioner_item_id = item_id).ToList()
                For Each d In lst
                    d.RecordState = BaseBeauty.enuRecordState.Deleted
                Next
            Next
        End If
    End Sub

    Private Sub grdPractitioner_Paint(sender As Object, e As PaintEventArgs) Handles grdPractitioner.Paint
        If grdPractitioner.Selected.Rows.Count > 0 Then
            btnRemovePractitioner.Enabled = True
        Else
            btnRemovePractitioner.Enabled = False
        End If
    End Sub

    Private Sub grdAnesthetist_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdAnesthetist.AfterRowsDeleted
        IsDataDirty = True
        UpdateButtonStatus()

        UpdateAnesthesiaCost()
    End Sub

    Private Sub grdAnesthetist_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdAnesthetist.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim msg As String = ""
            msg = LangTo(String.Format("確定移除 {0} 筆貟料", e.Rows.Count))
            If MessageBox.Show(msg, LangTo("刪除警告"), MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If
            For Each r In e.Rows
                Dim dc As record_item_anesthetist = r.Tag
                Dim item_id = dc.anesthetist_item_id
                Dim lst = anesthetistList.Where(Function(p) p.anesthetist_item_id = item_id).ToList()
                For Each d In lst
                    d.RecordState = BaseBeauty.enuRecordState.Deleted
                Next
            Next
        End If
    End Sub

    Private Sub grdAnesthetist_Paint(sender As Object, e As PaintEventArgs) Handles grdAnesthetist.Paint
        If grdAnesthetist.Selected.Rows.Count > 0 Then
            btnRemoveAnesthetist.Enabled = True
        Else
            btnRemoveAnesthetist.Enabled = False
        End If
    End Sub

    Private Sub grdAnesthetist_ParentChanged(sender As Object, e As EventArgs) Handles grdAnesthetist.ParentChanged
        If grdAnesthetist.Selected.Rows.Count > 0 Then
            btnRemoveAnesthetist.Enabled = True
        Else
            btnRemoveAnesthetist.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveNurse_Click(sender As Object, e As EventArgs) Handles btnRemoveNurse.Click
        Dim grd As UltraGrid = grdNurse
        If grd.Selected.Rows.Count > 0 Then
            grd.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub btnRemovePractitioner_Click(sender As Object, e As EventArgs) Handles btnRemovePractitioner.Click
        Dim grd As UltraGrid = grdPractitioner
        If grd.Selected.Rows.Count > 0 Then
            grd.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub btnRemoveAnesthetist_Click(sender As Object, e As EventArgs) Handles btnRemoveAnesthetist.Click
        Dim grd As UltraGrid = grdAnesthetist
        If grd.Selected.Rows.Count > 0 Then
            grd.DeleteSelectedRows(False)
        End If
    End Sub


    Private Sub btnUnit_Click(sender As Object, e As EventArgs)
        Dim frm As New frmHealUnit
        If frm.ShowDialog = DialogResult.OK Then
            HealUnits = frm.UnitObj.Where(Function(p) p.deleted = False).OrderBy(Function(p) p.unit).ToList()
            LoadHealUnits()
        End If
    End Sub

    Private Sub UltraLabel17_Click(sender As Object, e As EventArgs) Handles UltraLabel17.Click

    End Sub

    Private Sub UltraTextEditor1_ValueChanged(sender As Object, e As EventArgs) Handles txtDoctorPerc.ValueChanged

    End Sub

    Private Sub rbtnPerc_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnPerc.CheckedChanged
        'Dim rbtn As RadioButton = sender
        'If rbtn.Checked Then
        '    rbtnUnit.Checked = False
        '    rbtnPart.Checked = False
        '    rbtnSingle.Checked = False
        'End If
    End Sub

    Private Sub rbtnUnit_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnUnit.CheckedChanged
        'Dim rbtn As RadioButton = sender
        'If rbtn.Checked Then
        '    rbtnPerc.Checked = False
        '    rbtnPart.Checked = False
        '    rbtnSingle.Checked = False
        'End If
    End Sub

    Private Sub rbtnPart_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnPart.CheckedChanged
        'Dim rbtn As RadioButton = sender
        'If rbtn.Checked Then
        '    rbtnPerc.Checked = False
        '    rbtnUnit.Checked = False
        '    rbtnSingle.Checked = False
        'End If
    End Sub

    Private Sub rbtnSingle_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnSingle.CheckedChanged
        'Dim rbtn As RadioButton = sender
        'If rbtn.Checked Then
        '    rbtnPerc.Checked = False
        '    rbtnUnit.Checked = False
        '    rbtnPart.Checked = False
        'End If
    End Sub

    Private Sub rbtnPerc_Click(sender As Object, e As EventArgs) Handles rbtnPerc.Click
        Dim rbtn As RadioButton = sender
        If rbtn.Checked Then
            rbtnUnit.Checked = False
            rbtnPart.Checked = False
            rbtnSingle.Checked = False

            UpdateDoctorValues(enuDoctorType.Perc)
        End If
    End Sub

    Private Sub rbtnUnit_Click(sender As Object, e As EventArgs) Handles rbtnUnit.Click
        Dim rbtn As RadioButton = sender
        If rbtn.Checked Then
            rbtnPerc.Checked = False
            rbtnPart.Checked = False
            rbtnSingle.Checked = False

            UpdateDoctorValues(enuDoctorType.Unit)
        End If
    End Sub

    Private Sub rbtnPart_Click(sender As Object, e As EventArgs) Handles rbtnPart.Click
        Dim rbtn As RadioButton = sender
        If rbtn.Checked Then
            rbtnPerc.Checked = False
            rbtnUnit.Checked = False
            rbtnSingle.Checked = False

            UpdateDoctorValues(enuDoctorType.Part)
        End If
    End Sub

    Private Sub rbtnSingle_Click(sender As Object, e As EventArgs) Handles rbtnSingle.Click
        Dim rbtn As RadioButton = sender
        If rbtn.Checked Then
            rbtnPerc.Checked = False
            rbtnUnit.Checked = False
            rbtnPart.Checked = False

            UpdateDoctorValues(enuDoctorType.SingleCount)
        End If
    End Sub

    Enum enuDoctorType
        Perc
        Unit
        Part
        SingleCount
    End Enum
    Sub UpdateDoctorValues(doctorType As enuDoctorType)
        Select Case doctorType
            Case enuDoctorType.Perc
                cbxDoctorUnit.SelectedIndex = -1
                txtDoctorUnitVolume.Text = Nothing
                txtDoctorPartCount.Text = Nothing
                txtDoctorSingleCount.Text = Nothing

                With rec_item
                    .doctor_unit = Nothing
                    .doctor_unit_volume = Nothing
                    .doctor_count_part = Nothing
                    .doctor_count_single = Nothing
                End With


                txtDoctorPerc.Enabled = True
                cbxDoctorUnit.Enabled = False
                txtDoctorUnitVolume.Enabled = False
                txtDoctorPartCount.Enabled = False
                txtDoctorSingleCount.Enabled = False
            Case enuDoctorType.Unit
                txtDoctorPerc.Text = Nothing
                txtDoctorPartCount.Text = Nothing
                txtDoctorSingleCount.Text = Nothing

                With rec_item
                    .doctor_perc = Nothing
                    .doctor_count_part = Nothing
                    .doctor_count_single = Nothing
                End With

                txtDoctorPerc.Enabled = False
                cbxDoctorUnit.Enabled = True
                txtDoctorUnitVolume.Enabled = True
                txtDoctorPartCount.Enabled = False
                txtDoctorSingleCount.Enabled = False
            Case enuDoctorType.Part
                txtDoctorPerc.Text = Nothing
                cbxDoctorUnit.SelectedIndex = -1
                txtDoctorUnitVolume.Text = Nothing
                txtDoctorSingleCount.Text = Nothing

                With rec_item
                    .doctor_perc = Nothing
                    .doctor_unit = Nothing
                    .doctor_unit_volume = Nothing
                    .doctor_count_single = Nothing
                End With

                txtDoctorPerc.Enabled = False
                cbxDoctorUnit.Enabled = False
                txtDoctorUnitVolume.Enabled = False
                txtDoctorPartCount.Enabled = True
                txtDoctorPartCount.Text = 1
                txtDoctorSingleCount.Enabled = False
            Case enuDoctorType.SingleCount
                txtDoctorPerc.Text = Nothing
                cbxDoctorUnit.SelectedIndex = -1
                txtDoctorUnitVolume.Text = Nothing
                txtDoctorPartCount.Text = Nothing

                With rec_item
                    .doctor_perc = Nothing
                    .doctor_unit = Nothing
                    .doctor_unit_volume = Nothing
                    .doctor_count_part = Nothing
                End With

                txtDoctorPerc.Enabled = False
                cbxDoctorUnit.Enabled = False
                txtDoctorUnitVolume.Enabled = False
                txtDoctorPartCount.Enabled = False
                txtDoctorSingleCount.Enabled = True
                txtDoctorSingleCount.Text = 1
        End Select

    End Sub

    Private Sub grdProd_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdProd.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty"
                Dim dc As record_item_prod = e.Cell.Row.Tag
                dc.qty = e.Cell.Value
                If dc.RecordState <> BaseBeauty.enuRecordState.Inserted Then
                    dc.RecordState = BaseBeauty.enuRecordState.Modified
                End If

                IsDataDirty = True
        End Select
    End Sub

    Private Sub grdProd_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdProd.AfterEnterEditMode
        If grdProd.ActiveCell IsNot Nothing Then
            Dim ac = grdProd.ActiveCell
            Select Case ac.Column.Key
                Case "qty"
                    ac.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                    ac.SelectAll()
            End Select
        End If
    End Sub

    Private Sub grdProd_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdProd.AfterRowsDeleted
        IsDataDirty = True
        UpdateButtonStatus()
    End Sub

    Private Sub grdProd_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles grdProd.BeforeExitEditMode
        If grdProd.ActiveCell IsNot Nothing Then
            Dim ac = grdProd.ActiveCell
            Select Case ac.Column.Key
                Case "qty"
                    ac.Appearance.BackColor = Drawing.Color.White
            End Select
        End If
    End Sub

    Private Sub grdProd_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdProd.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim dc As record_item_prod = e.Rows(0).Tag
            Dim msg As String = ""
            msg = String.Format("確定移除 {0} 貟料", dc.prod_name)
            If MessageBox.Show(msg, "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If

            Dim pkey = dc.pkey
            Dim qry = ProdList.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry IsNot Nothing Then
                qry.RecordState = BaseBeauty.enuRecordState.Deleted
            End If
        End If
    End Sub

    Private Sub grdProd_KeyDown(sender As Object, e As KeyEventArgs) Handles grdProd.KeyDown
        Dim grd As UltraGrid = sender
        Select Case e.KeyCode
            Case Keys.Enter
                If grd.ActiveCell IsNot Nothing Then
                    Dim ac = grd.ActiveCell
                    Select Case ac.Column.Key
                        Case "qty"
                            grd.PerformAction(UltraGridAction.ExitEditMode)
                    End Select
                End If
            Case Keys.Tab
                If grd.ActiveCell IsNot Nothing Then
                    Dim ac = grd.ActiveCell
                    Select Case ac.Column.Key
                        Case "qty"
                            If ac.Row.Index = grd.Rows.Count - 1 Then
                                grd.PerformAction(UltraGridAction.ExitEditMode)
                            End If
                    End Select
                End If
        End Select
    End Sub


    Private Sub grdProd_Paint(sender As Object, e As PaintEventArgs) Handles grdProd.Paint
        Dim grd As UltraGrid = sender
        'If grd.ActiveRow IsNot Nothing Then
        '    btnRemoveProd.Enabled = True
        'Else
        '    btnRemoveProd.Enabled = False
        'End If

        Dim cnt = grd.Rows.Count
        lblProdCount.Text = String.Format("共 {0} 筆", cnt)
    End Sub

    Private Sub grdPractitionerService_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdPractitionerService.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty"
                Dim dc As record_item_practitioner_service = e.Cell.Row.Tag
                dc.qty = e.Cell.Value
                IsDataDirty = True
                If dc.RecordState <> BaseBeauty.enuRecordState.Inserted Then
                    dc.RecordState = BaseBeauty.enuRecordState.Modified
                End If
        End Select
    End Sub

    Private Sub grdPractitionerService_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdPractitionerService.AfterEnterEditMode
        If grdPractitionerService.ActiveCell IsNot Nothing Then
            Dim ac = grdPractitionerService.ActiveCell
            Select Case ac.Column.Key
                Case "qty"
                    ac.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
                    ac.SelectAll()
            End Select
        End If
    End Sub

    Private Sub grdPractitionerService_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdPractitionerService.AfterRowsDeleted
        IsDataDirty = True
        UpdateButtonStatus()
    End Sub

    Private Sub grdPractitionerService_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles grdPractitionerService.BeforeExitEditMode
        If grdPractitionerService.ActiveCell IsNot Nothing Then
            Dim ac = grdPractitionerService.ActiveCell
            Select Case ac.Column.Key
                Case "qty"
                    ac.Appearance.BackColor = Drawing.Color.White
            End Select
        End If
    End Sub

    Private Sub grdPractitionerService_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdPractitionerService.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim dc As record_item_practitioner_service = e.Rows(0).Tag
            Dim msg As String = ""
            msg = String.Format("確定移除 {0} 貟料", dc.service_name)
            If MessageBox.Show(msg, "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If

            Dim pkey = dc.pkey
            Dim qry = PractitionerServices.Where(Function(p) p.pkey = pkey).FirstOrDefault
            If qry IsNot Nothing Then
                qry.RecordState = BaseBeauty.enuRecordState.Deleted
            End If
        End If
    End Sub

    Private Sub grdPractitionerService_KeyDown(sender As Object, e As KeyEventArgs) Handles grdPractitionerService.KeyDown
        Dim grd As UltraGrid = sender
        Select Case e.KeyCode
            Case Keys.Enter
                If grd.ActiveCell IsNot Nothing Then
                    Dim ac = grd.ActiveCell
                    Select Case ac.Column.Key
                        Case "qty"
                            grd.PerformAction(UltraGridAction.ExitEditMode)
                    End Select
                End If
            Case Keys.Tab
                If grd.ActiveCell IsNot Nothing Then
                    Dim ac = grd.ActiveCell
                    Select Case ac.Column.Key
                        Case "qty"
                            If ac.Row.Index = grd.Rows.Count - 1 Then
                                grd.PerformAction(UltraGridAction.ExitEditMode)
                            End If
                    End Select
                End If
        End Select
    End Sub

    Private Sub grdPractitionerService_Paint(sender As Object, e As PaintEventArgs) Handles grdPractitionerService.Paint
        Dim grd As UltraGrid = sender
        'If grd.ActiveRow IsNot Nothing Then
        '    btnRemovePractitionerService.Enabled = True
        'Else
        '    btnRemovePractitionerService.Enabled = False
        'End If

        Dim cnt = grd.Rows.Count
        lblPractitionerServiceCount.Text = String.Format("共 {0} 筆", cnt)
    End Sub

    Private Sub btnRemoveProd_Click(sender As Object, e As EventArgs)
        If grdProd.ActiveRow IsNot Nothing Then
            grdProd.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub btnRemovePractitionerService_Click(sender As Object, e As EventArgs)
        If grdPractitionerService.ActiveRow IsNot Nothing Then
            grdPractitionerService.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub btnAddProd_Click(sender As Object, e As EventArgs) Handles btnAddProd.Click
        Dim frm As New Selectors.frm手術使用耗材清單(rec_item.record_item_id)

        frm.ReceiveItems = ProdList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selectedItems = frm.returnRows
            For Each item In ProdList
                item.RecordState = BaseBeauty.enuRecordState.Deleted
            Next
            For Each item In selectedItems
                Dim pkey_prod_record As Guid = item.pkey
                Dim existItem As record_item_prod = Nothing
                If record_item_id.HasValue Then
                    existItem = ProdList.FirstOrDefault(Function(p) p.record_item_id = record_item_id.Value AndAlso
                                                            p.pkey_prod_record = pkey_prod_record)
                Else
                    existItem = ProdList.FirstOrDefault(Function(p) p.pkey_prod_record = pkey_prod_record)
                End If

                If existItem IsNot Nothing Then
                    existItem.RecordState = BaseBeauty.enuRecordState.Modified
                    existItem.qty = item.qty
                    existItem.unit_price = item.unit_price
                Else
                    Dim newItem As New record_item_prod
                    newItem.pkey = Guid.NewGuid
                    If record_item_id.HasValue Then
                        newItem.record_item_id = record_item_id
                    End If
                    newItem.prod_name = item.prod_name
                    newItem.prod_unit = item.prod_unit
                    newItem.prod_no = item.prod_no
                    newItem.prod_spec = item.prod_spec
                    newItem.qty = item.qty
                    newItem.pkey_prod_record = pkey_prod_record

                    newItem.RecordState = BaseBeauty.enuRecordState.Inserted
                    ProdList.Add(newItem)
                End If
            Next
            LoadProdGrid()
            If Not bwUpdateProd.IsBusy Then
                bwUpdateProd.RunWorkerAsync()
            End If
            'IsDataDirty = True
        End If
    End Sub

    Private Sub btnAddPractitionerService_Click(sender As Object, e As EventArgs) Handles btnAddPractitionerService.Click
        Dim frm As New Selectors.frm醫美師服務項目清單(rec_item.record_item_id)
        'Dim existItems = PractitionerServices.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).Select(Function(p) p.service_name).ToList()
        'frm.existItems = existItems
        frm.ReceiveItems = PractitionerServices.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selectedItems = frm.returnRows
            For Each item In PractitionerServices
                item.RecordState = BaseBeauty.enuRecordState.Deleted
            Next
            For Each item In selectedItems
                Dim newItem As New record_item_practitioner_service
                newItem.pkey = Guid.NewGuid
                If record_item_id.HasValue Then
                    newItem.record_item_id = record_item_id
                End If
                newItem.service_name = item.service_name
                newItem.unit = item.unit
                newItem.qty = item.qty
                newItem.pkey_practitioner_service = item.pkey
                newItem.position = item.position
                newItem.position_id = item.position_id
                newItem.RecordState = BaseBeauty.enuRecordState.Inserted
                PractitionerServices.Add(newItem)
            Next
            LoadPractitionerServiceGrid()
            IsDataDirty = True
        End If
    End Sub

    Sub UpdateTimeSpan(ExecuteType As String _
                            , StartTime As String _
                            , EndTime As String)
        Dim retVal As String = ""
        Dim ExecuteDate As Date = dtpExecDate.Value

        Dim StartHour As Integer
        Dim StartMinute As Integer
        Dim EndHour As Integer
        Dim EndMinute As Integer

        If Not String.IsNullOrEmpty(StartTime) AndAlso Not String.IsNullOrEmpty(EndTime) Then
            Dim arrStartTime = StartTime.Split(":")
            Dim arrEndTime = EndTime.Split(":")
            If arrStartTime.Count = 2 AndAlso arrEndTime.Count = 2 Then
                If Not Integer.TryParse(arrStartTime(0), StartHour) Then
                    retVal = "E"
                ElseIf Not Integer.TryParse(arrStartTime(1), StartMinute) Then
                    retVal = "E"
                ElseIf Not Integer.TryParse(arrEndTime(0), EndHour) Then
                    retVal = "E"
                ElseIf Not Integer.TryParse(arrEndTime(1), EndMinute) Then
                    retVal = "E"
                End If

                If String.IsNullOrEmpty(retVal) Then
                    If StartHour = 24 Then
                        StartHour = 0
                    End If
                    If EndHour = 24 Then
                        EndHour = 0
                    End If
                    Dim StartDateTime As DateTime = New DateTime(ExecuteDate.Year, ExecuteDate.Month, ExecuteDate.Day, StartHour, StartMinute, 0)
                    Dim EndDateTime As DateTime = New DateTime(ExecuteDate.Year, ExecuteDate.Month, ExecuteDate.Day, EndHour, EndMinute, 0)

                    Dim total_hours = EndDateTime.Subtract(StartDateTime).Hours
                    Dim total_minutes = EndDateTime.Subtract(StartDateTime).Minutes
                    If StartDateTime > EndDateTime Then
                        total_hours = 0
                        total_minutes = 0
                    End If

                    If total_minutes < 15 Then
                        total_minutes = 0
                    ElseIf total_minutes >= 15 AndAlso total_minutes < 45 Then
                        total_minutes = 30
                    ElseIf total_minutes >= 45 Then
                        total_hours += 1
                        total_minutes = 0
                    End If

                    If rec_item IsNot Nothing Then
                        Select Case ExecuteType
                            Case "D"
                                rec_item.doctor_total_hours = total_hours
                                rec_item.doctor_total_minutes = total_minutes
                            Case "A"
                                rec_item.anesth_total_hours = total_hours
                                rec_item.anesth_total_minutes = total_minutes
                            Case Else
                                rec_item.total_hours = total_hours
                                rec_item.total_minutes = total_minutes
                        End Select
                    End If

                    retVal = String.Format(" (共 {0}小時 {1}分鐘)", total_hours, total_minutes)
                Else
                    retVal = ""
                End If
            Else
                retVal = ""
            End If
        Else
            retVal = ""
        End If

        Select Case ExecuteType
            Case "D"
                lblExecuteTimeTail_doctor.Text = retVal
            Case "A"
                lblExecuteTimeTail_anesth.Text = retVal
            Case Else
                lblExecuteTimeTail.Text = retVal
        End Select
    End Sub

    Private Sub cbxTimePeriodEnd_SelectionChangeCommitted(sender As Object, e As EventArgs)
        Try
            UpdateTimeSpan("N", txtExecuteTime.Text _
                       , txtExecuteTimeEnd.Text)
        Catch ex As Exception

        End Try
    End Sub

    Sub UpdateDoctorTimeSpan(ExecuteType As String)
        Dim StartTime As String = txtExecuteTime_doctor.Text
        Dim EndTime As String = txtExecuteTimeEnd_doctor.Text
        Dim ExecuteDate As Date = dtpExecDate.Value
        If Not String.IsNullOrEmpty(StartTime) AndAlso Not String.IsNullOrEmpty(EndTime) Then
            Dim arrStartTime = StartTime.Split(":")
            Dim arrEndTime = EndTime.Split(":")

            If arrStartTime.Count = 2 AndAlso arrEndTime.Count = 2 Then
                Dim StartHour As Integer
                Dim StartMinute As Integer
                Dim EndHour As Integer
                Dim EndMinute As Integer
                'Dim StartPeiod = cbxTimePeriod_doctor.Value
                'Dim EndPeriod = cbxTimePeriodEnd_doctor.Value

                If Not Integer.TryParse(arrStartTime(0), StartHour) Then
                    lblExecuteTimeTail_doctor.Text = ""
                    Exit Sub
                ElseIf Not Integer.TryParse(arrStartTime(1), StartMinute) Then
                    lblExecuteTimeTail_doctor.Text = ""
                    Exit Sub
                End If
                If Not Integer.TryParse(arrEndTime(0), EndHour) Then
                    lblExecuteTimeTail_doctor.Text = ""
                    Exit Sub
                ElseIf Not Integer.TryParse(arrEndTime(1), EndMinute) Then
                    lblExecuteTimeTail_doctor.Text = ""
                    Exit Sub
                End If

                'If String.IsNullOrEmpty(StartPeiod) OrElse String.IsNullOrEmpty(EndPeriod) Then
                '    lblExecuteTimeTail_doctor.Text = ""
                '    Exit Sub
                'End If

                'If StartPeiod = "PM" Then
                '    If StartHour < 12 Then
                '        StartHour = StartHour + 12
                '    End If
                'Else
                '    If StartHour = 12 Then
                '        StartHour = 0
                '    End If
                'End If
                If StartHour = 24 Then
                    StartHour = 0
                End If

                If EndHour = 24 Then
                    EndHour = 0
                End If

                'If EndPeriod = "PM" Then
                '    If EndHour < 12 Then
                '        EndHour = EndHour + 12
                '    End If
                'Else
                '    If EndHour = 12 Then
                '        EndHour = 0
                '    End If
                'End If

                Dim StartDateTime As DateTime = New DateTime(ExecuteDate.Year, ExecuteDate.Month, ExecuteDate.Day, StartHour, StartMinute, 0)
                Dim EndDateTime As DateTime = New DateTime(ExecuteDate.Year, ExecuteDate.Month, ExecuteDate.Day, EndHour, EndMinute, 0)

                Dim total_hours = EndDateTime.Subtract(StartDateTime).Hours
                Dim total_minutes = EndDateTime.Subtract(StartDateTime).Minutes
                If StartDateTime > EndDateTime Then
                    total_hours = 0
                    total_minutes = 0
                End If

                If total_minutes < 15 Then
                    total_minutes = 0
                ElseIf total_minutes >= 15 AndAlso total_minutes < 45 Then
                    total_minutes = 30
                ElseIf total_minutes >= 45 Then
                    total_hours += 1
                    total_minutes = 0
                End If

                If rec_item IsNot Nothing Then
                    rec_item.doctor_total_hours = total_hours
                    rec_item.doctor_total_minutes = total_minutes
                End If
                'Dim ts As New TimeSpan(total_hours, total_minutes, 0)
                'spnTotalHours.Value = ts
                lblExecuteTimeTail_doctor.Text = String.Format(" (共 {0}小時 {1}分鐘)", total_hours, total_minutes)
            Else
                lblExecuteTimeTail_doctor.Text = ""
            End If
        Else
            lblExecuteTimeTail_doctor.Text = ""
        End If

    End Sub

    Private Sub cbxTimePeriodEnd_doctor_SelectionChangeCommitted(sender As Object, e As EventArgs)
        Try
            UpdateTimeSpan("D", txtExecuteTime_doctor.Text _
                           , txtExecuteTimeEnd_doctor.Text)
        Catch ex As Exception

        End Try
    End Sub



    Private Sub txtExecuteTimeEnd_doctor_ValueChanged(sender As Object, e As EventArgs) Handles txtExecuteTime_doctor.ValueChanged, txtExecuteTimeEnd_doctor.ValueChanged

    End Sub

    Private Sub txtExecuteTime_AfterEnterEditMode(sender As Object, e As EventArgs) Handles txtExecuteTime.AfterEnterEditMode
        txtExecuteTime.SelectAll()
    End Sub

    Private Sub txtExecuteTime_doctor_AfterEnterEditMode(sender As Object, e As EventArgs) Handles txtExecuteTime_doctor.AfterEnterEditMode
        txtExecuteTime_doctor.SelectAll()
    End Sub

    Private Sub txtExecuteTime_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtExecuteTime.KeyPress, txtExecuteTimeEnd.KeyPress _
        , txtExecuteTime_doctor.KeyPress, txtExecuteTimeEnd_doctor.KeyPress _
        , txtExecuteTime_anesth.KeyPress, txtExecuteTimeEnd_anesth.KeyPress
        Dim keyValue As Integer = Asc(e.KeyChar)
        Dim excList As Integer() = {8}
        '8:back delete
        '48<v<57:0-9
        ' 58: :
        If (keyValue >= 48 AndAlso keyValue <= 58) _
            OrElse excList.Contains(keyValue) Then
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txtExecuteTime_KeyUp(sender As Object, e As KeyEventArgs) Handles txtExecuteTime.KeyUp _
        , txtExecuteTimeEnd.KeyUp, txtExecuteTime_doctor.KeyUp, txtExecuteTimeEnd_doctor.KeyUp _
        , txtExecuteTime_anesth.KeyUp, txtExecuteTimeEnd_anesth.KeyUp
        Dim txt As UltraTextEditor = sender
        Dim val As String = Trim(txt.Value)
        If val.Length = 2 Then
            If Not val.Contains(":") Then
                txt.Value = val & ":"
                txt.SelectionStart = txt.TextLength
            End If
        End If
    End Sub

    Private Sub txtExecuteTime_LostFocus(sender As Object, e As EventArgs) Handles txtExecuteTime.LostFocus _
        , txtExecuteTimeEnd.LostFocus

        Try
            Dim txt As UltraTextEditor = sender
            Dim val As String = txt.Value
            If Not String.IsNullOrEmpty(val) Then
                If val.Contains(":") Then
                    Dim arr = val.Split(":")
                    val = String.Format("{0}:{1}", arr(0).PadLeft(2, "0"), arr(1).PadLeft(2, "0"))
                    txt.Value = val
                Else
                    txt.Value = String.Empty
                End If

            End If

            UpdateTimeSpan("N", txtExecuteTime.Text _
                       , txtExecuteTimeEnd.Text)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub txtExecuteTime_doctor_LostFocus(sender As Object, e As EventArgs) Handles txtExecuteTime_doctor.LostFocus _
        , txtExecuteTimeEnd_doctor.LostFocus
        Try
            Dim txt As UltraTextEditor = sender
            Dim val As String = txt.Value
            If Not String.IsNullOrEmpty(val) Then
                If val.Contains(":") Then
                    Dim arr = val.Split(":")
                    val = String.Format("{0}:{1}", arr(0).PadLeft(2, "0"), arr(1).PadLeft(2, "0"))
                    txt.Value = val
                Else
                    txt.Value = String.Empty
                End If

            End If

            UpdateTimeSpan("D", txtExecuteTime_doctor.Text _
                           , txtExecuteTimeEnd_doctor.Text)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub txtExecuteTime_anesth_LostFocus(sender As Object, e As EventArgs) Handles txtExecuteTime_anesth.LostFocus,
        txtExecuteTimeEnd_anesth.LostFocus
        Try
            Dim txt As UltraTextEditor = sender
            Dim val As String = txt.Value
            If Not String.IsNullOrEmpty(val) Then
                If val.Contains(":") Then
                    Dim arr = val.Split(":")
                    val = String.Format("{0}:{1}", arr(0).PadLeft(2, "0"), arr(1).PadLeft(2, "0"))
                    txt.Value = val
                Else
                    txt.Value = String.Empty
                End If

            End If

            UpdateTimeSpan("A", txtExecuteTime_anesth.Text _
                           , txtExecuteTimeEnd_anesth.Text)
        Catch ex As Exception

        End Try

    End Sub


    Private Sub cbxDoctorActualUnit_Paint(sender As Object, e As PaintEventArgs) Handles cbxDoctorActualUnit.Paint
        If cbxDoctorActualUnit.SelectedIndex >= 0 Then
            txtDoctorActualQty.ReadOnly = False
        Else
            txtDoctorActualQty.ReadOnly = True
        End If

    End Sub

    Private Sub cbxDoctorActualUnit_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxDoctorActualUnit.SelectionChangeCommitted
        If cbxDoctorActualUnit.SelectedIndex > -1 Then
            txtDoctorActualQty.Focus()
            txtDoctorActualQty.SelectAll()
        End If
    End Sub

    Private Sub txtDoctorActualQty_ValueChanged(sender As Object, e As EventArgs) Handles txtDoctorActualQty.ValueChanged
        If String.IsNullOrEmpty(txtDoctorActualQty.Text) Then
            rec_item.doctor_actual_qty = Nothing
        End If
    End Sub

    Private Sub txtUseQty_ValueChanged(sender As Object, e As EventArgs) Handles txtUseQty.ValueChanged
        If String.IsNullOrEmpty(txtUseQty.Text) Then
            rec_item.qty = Nothing
        End If
    End Sub

    Private Sub txtDoctorActualQty_MouseHover(sender As Object, e As EventArgs) Handles txtDoctorActualQty.MouseHover

    End Sub

    Private Sub txtDoctorActualQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDoctorActualQty.KeyDown
        If cbxDoctorActualUnit.SelectedItem Is Nothing Then
            MessageBox.Show("輸入使用數量前, 需先指定[療程實際使用單位]", "系統提示", MessageBoxButtons.OK)
            cbxDoctorActualUnit.Focus()
        End If
    End Sub

    Private Sub txtDoctorActualQty_Enter(sender As Object, e As EventArgs) Handles txtDoctorActualQty.Enter

    End Sub

    Private Sub txtUseQty_AfterEnterEditMode(sender As Object, e As EventArgs) Handles txtUseQty.AfterEnterEditMode _
        , txtDoctorActualQty.AfterEnterEditMode

        If sender Is txtDoctorActualQty Then
            If cbxDoctorActualUnit.SelectedItem Is Nothing Then
                Dim info As New UltraToolTipInfo("輸入使用數量前, 需先指定[療程實際使用單位]", Infragistics.Win.ToolTipImage.Info, "系統提示", True)
                UltraToolTipManager1.SetUltraToolTip(txtDoctorActualQty, info)
            End If
        End If

        CType(sender, UltraTextEditor).SelectAll()
    End Sub

    Private Sub grdAnesthetist_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdAnesthetist.AfterCellUpdate
        Dim dc As record_item_anesthetist = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "cost"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.cost = e.Cell.Value
                Else
                    dc.cost = 0
                End If
                If dc.RecordState <> BaseBeauty.enuRecordState.Inserted Then
                    dc.RecordState = BaseBeauty.enuRecordState.Modified
                End If
                IsDataDirty = True
                UpdateAnesthesiaCost()
        End Select
    End Sub

    Sub UpdateAnesthesiaCost()
        Dim lst = anesthetistList.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        Dim totalCost As Integer = lst.Sum(Function(p) p.cost)
        rec_item.anesthesia_cost = totalCost
    End Sub

    Private Sub grdAnesthetist_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdAnesthetist.AfterEnterEditMode
        grdAnesthetist.ActiveCell.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
    End Sub

    Private Sub grdAnesthetist_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles grdAnesthetist.BeforeExitEditMode
        grdAnesthetist.ActiveCell.Appearance.BackColor = Drawing.Color.Transparent
    End Sub

    Private Sub grdAnesthetist_KeyDown(sender As Object, e As KeyEventArgs) Handles grdAnesthetist.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                grdAnesthetist.PerformAction(UltraGridAction.ExitEditMode)
            Case Keys.Tab
                If grdAnesthetist.ActiveRow Is grdAnesthetist.Rows.Last() Then
                    grdAnesthetist.PerformAction(UltraGridAction.ExitEditMode)
                End If
        End Select
    End Sub

    Private Sub grdProd_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdProd.ClickCellButton
        Dim keyName As String = e.Cell.Column.Key

        Select Case keyName
            Case "linked_item_count"
                Dim dc As record_item_prod = e.Cell.Row.Tag
                Dim comboItems = OrderItems.Where(Function(p) p.record_id.HasValue AndAlso p.record_id.Value = record_id).ToList()

                'MessageBox.Show(comboItems.Count)
                '消耗項目
                Dim pkey_record_item_prod = dc.pkey
                '消耗項目設定成本
                Dim pkey_prod_record = dc.pkey_prod_record

                Dim frm As New frm連結療程項目_耗材(comboItems,
                                            pkey_record_item_prod,
                                            pkey_prod_record)




                AddHandler frm.onConfirmItem, Sub(ret As Form, linkedProdOrderItems As List(Of record_item_prod_ord_item))
                                                  e.Cell.Value = linkedProdOrderItems.Count
                                              End Sub

                frm.Show(Me)




        End Select


    End Sub

    Private Sub bwUpdateProd_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateProd.DoWork
        e.Result = OrderFactory.UpdateRecordItemProd(rec_item, ProdList)
    End Sub

    Private Sub bwUpdateProd_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateProd.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If Not rs.IsSuccess Then
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                        'Factory.ShowBalloonTip("更新成功")
                    End Sub)
    End Sub
End Class
