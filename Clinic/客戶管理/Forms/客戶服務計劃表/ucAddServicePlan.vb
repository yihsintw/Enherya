Imports System.ComponentModel
Imports System.Text
Imports Infragistics.Win

Public Class ucAddServicePlan
    Public Property HealMasters As List(Of heal_master)
    Public Property HealItems As List(Of heal_item)

    Public Property EmpObj As empp010

    Public Property MinCustomerCount As Integer = 8
    Public Property WksAfterToday As Integer = 1
    Public Property MonsBeforeToday As Integer = 1

    Public Property ServicePlanList As New List(Of CustomerServicePlan)

    Private Sub ucAddServicePlan_Load(sender As Object, e As EventArgs) Handles Me.Load

        InitialLoad()
        ResetSteps()
    End Sub

    Sub InitialLoad()
        Dim timeList As New List(Of LookupString)
        For i As Integer = 0 To 23
            Dim hh As String = i.ToString("00")
            For j As Integer = 0 To 3
                Dim mmIndex As Integer = j * 15
                Dim mm As String = mmIndex.ToString("00")
                Dim hhmm As String = String.Format("{0}:{1}", hh, mm)
                timeList.Add(New LookupString With {.descr = hhmm, .code = hhmm})
            Next
        Next
        'cboServiceTime.DataSource = timeList
        'cboServiceTime.DisplayMember = "descr"
        'cboServiceTime.ValueMember = "code"

        cboHealMaster.DisplayMember = "full_name"
        cboHealMaster.ValueMember = "heal_no"
        cboHealMaster.DataSource = HealMasters

        cboHealItem.SelectedIndex = 0
    End Sub

    'Private Sub btnCustSelect_Click(sender As Object, e As EventArgs)
    '    Dim frm As New frm客戶清單
    '    Dim cust_id As String = ""
    '    Dim cust_name As String = ""
    '    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
    '        If frm.ReturnItem IsNot Nothing Then
    '            Dim cust = frm.ReturnItem
    '            cust_id = cust.cust_id
    '            cust_name = cust.cust_name

    '            txtCustName.Text = cust_name
    '            lblStep2Tail.Text = cust_id
    '            txtCustName.Tag = cust

    '            pnlStep3.Visible = True
    '            cboServiceTime.Focus()
    '            cboServiceTime.Show()
    '        Else
    '            txtCustName.Text = String.Empty
    '            lblStep2Tail.Text = String.Empty
    '            txtCustName.Tag = Nothing
    '        End If
    '    Else
    '        txtCustName.Text = String.Empty
    '        lblStep2Tail.Text = String.Empty
    '        txtCustName.Tag = Nothing
    '    End If
    '    frm.Dispose()
    'End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetSteps()
    End Sub

    Sub ResetSteps(Optional stp As Integer? = Nothing)
        If Not stp.HasValue OrElse stp.Value <= 5 Then
            txtDoctorName.Text = String.Empty
            txtDoctorName.Tag = Nothing
            lblStep5Tail.Text = String.Empty
            pnlStep5.Visible = False
            pnlStep5.Enabled = True
        End If

        If Not stp.HasValue OrElse stp.Value <= 4 Then
            cboServicePurpose.SelectedIndex = -1
            cboHealItem.SelectedIndex = -1
            cboHealMaster.SelectedIndex = -1
            pnlStep4.Visible = False
            pnlStep4.Enabled = True
        End If

        If Not stp.HasValue OrElse stp.Value <= 3 Then
            'cboServiceTime.SelectedIndex = -1
            pnlStep3.Visible = False
            txtHour.Text = String.Empty
            txtMinute.Text = String.Empty
            cboPeriod.SelectedIndex = -1
        End If

        If Not stp.HasValue OrElse stp.Value <= 2 Then
            txtCustName.Text = String.Empty
            txtCustName.Tag = Nothing
            lblStep2Tail.Text = String.Empty
            pnlStep2.Visible = False
            'pnlStep2.Enabled = True
        End If

        If Not stp.HasValue OrElse stp.Value <= 1 Then
            txtServiceDate.Text = String.Empty
            txtServiceDate.Tag = Nothing

            pnlStep1.Enabled = True
        End If

    End Sub

    Private Sub cboServicePurpose_SelectionChanged(sender As Object, e As EventArgs) Handles cboServicePurpose.SelectionChanged
        If cboServicePurpose.SelectedIndex >= 0 Then
            If cboServicePurpose.Value = "消耗療程" Then
                cboHealMaster.SelectedIndex = -1
                cboHealItem.SelectedIndex = -1
                'pnlTreatment.Visible = True
            Else
                'pnlTreatment.Visible = False
            End If
            'pnlStep3.Enabled = False
            pnlStep5.BringToFront()
            pnlStep5.Visible = True
        Else
            pnlStep5.Visible = False
            'pnlStep3.Enabled = True
        End If

        'ResetSteps(5)
    End Sub

    Public Property ServiceDate As Date?

    Public Property CustID As String
    Public Property CustName As String

    Private Sub btnCustSelect_Click(sender As Object, e As EventArgs) Handles btnCustSelect.Click
        Dim frm As New frm客戶清單

        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                CustID = cust.cust_id
                CustName = cust.cust_name

                txtCustName.Text = CustName
                lblStep2Tail.Text = CustID
                txtCustName.Tag = cust
                ResetSteps(4)
                pnlStep1.Enabled = False

                pnlStep4.BringToFront()
                pnlStep5.BringToFront()

                pnlStep3.Visible = True
            End If
        Else
            txtCustName.Text = String.Empty
            lblStep2Tail.Text = String.Empty
            txtCustName.Tag = Nothing
            CustID = Nothing
            CustName = Nothing
            ResetSteps(3)

            pnlStep1.Enabled = True
        End If
        frm.Dispose()
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnDoctor.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        frm.positionList = New String() {"醫生"}.ToList()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim lst = frm.returnRows
            Dim em = lst(0)
            txtDoctorName.Text = em.emp_name
            txtDoctorName.Tag = em

            'pnlStep4.Enabled = False
        End If

    End Sub

    Private Sub cboHealMaster_SelectionChanged(sender As Object, e As EventArgs) Handles cboHealMaster.SelectionChanged
        If Not String.IsNullOrEmpty(cboHealMaster.Value) Then
            Dim healNo = cboHealMaster.Value
            Dim lst = HealItems.Where(Function(p) p.heal_no = healNo).ToList()

            lst.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboHealItem.DisplayMember = "full_name"
            cboHealItem.ValueMember = "heal_item_no"
            cboHealItem.DataSource = lst
        Else
            Dim lst As List(Of heal_item) = cboHealItem.DataSource
            lst.Clear()
            lst.Add(New heal_item With {.heal_item_no = "", .item_name = "全部"})
        End If
        cboHealItem.SelectedIndex = 0
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If cboServicePurpose.Value = "消耗療程" AndAlso String.IsNullOrEmpty(cboHealMaster.Value) Then
            MessageBox.Show("消耗療程必須指定", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim intHour As Integer = txtHour.Text
        If intHour < 12 AndAlso (cboPeriod.Value = "PM" OrElse cboPeriod.Value = "下午") Then
            intHour += 12
        End If
        Dim serviceTime As String = String.Format("{0}:{1}", intHour.ToString("00"), txtMinute.Text)
        Dim serviceDateTime As DateTime = New DateTime(ServiceDate.Value.Year, ServiceDate.Value.Month, ServiceDate.Value.Day, serviceTime.Split(":")(0), serviceTime.Split(":")(1), 0)
        Dim servicePurpose As String = cboServicePurpose.Value
        Dim healNo As String = cboHealMaster.Value
        Dim healItemNo As String = cboHealItem.Value
        Dim itemName As String = ""
        Dim masterName As String = ""
        If Not String.IsNullOrEmpty(healItemNo) Then
            itemName = cboHealItem.Text
        End If
        If Not String.IsNullOrEmpty(healNo) Then
            masterName = cboHealMaster.Text
        End If
        Dim itemFullName As String = ""
        If Not String.IsNullOrEmpty(masterName) Then
            itemFullName = masterName
        End If
        If Not String.IsNullOrEmpty(itemName) Then
            itemFullName &= "/" & itemName
        End If

        Dim newInst As New CustomerServicePlan
        ServicePlanList.Add(newInst)
        With newInst
            .pkey = Guid.NewGuid
            .EmpID = EmpObj.emp_id
            .EmpName = EmpObj.emp_name
            .ServiceDateTime = serviceDateTime
            .ServiceDate = serviceDate
            .ServiceTime = serviceTime
            .CustID = CustID
            .CustName = CustName
            .ServicePurpose = servicePurpose
            If Not String.IsNullOrEmpty(healItemNo) Then
                .ItemNo = healItemNo
            ElseIf Not String.IsNullOrEmpty(healNo) Then
                .ItemNo = healNo
            End If
            .ItemName = itemFullName
            If txtDoctorName.Tag IsNot Nothing Then
                Dim empDoc As empp010 = txtDoctorName.Tag
                .DoctorID = empDoc.emp_id
                .DoctorName = empDoc.emp_name
            End If

            .CreateUser = CurrentUser.instance.LoginInfo.emp_name
            .CreateDate = DateTime.Now
        End With

        If Not bwUpdateServicePlan.IsBusy Then
            pb.ShowLoadingBar("更新中...")
            bwUpdateServicePlan.RunWorkerAsync(newInst)
        End If
    End Sub

    Private Sub bwLoadServicePlan_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadServicePlan.DoWork
        ServicePlanList = CustFactory.instance.GetCustomerServicePlans(EmpObj.emp_id, Nothing, Nothing)
    End Sub

    Private Sub bwLoadServicePlan_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadServicePlan.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadServicePlanGrid()
                    End Sub)
    End Sub

    Sub LoadServicePlanGrid()
        Dim lst As List(Of CustomerServicePlan)
        If ServiceDate.HasValue Then
            lst = ServicePlanList.Where(Function(p) p.ServiceDate = ServiceDate.Value).ToList
        Else
            lst = ServicePlanList
        End If
        dsPlan.Rows.Clear()
        dsPlan.Rows.SetCount(lst.Count)
        lst = lst.OrderBy(Function(p) p.ServiceDateTime).ToList()
        Dim customerCount = lst.Select(Function(p) p.CustID).Distinct().Count
        For i As Integer = 0 To lst.Count - 1
            Dim lineNum As Integer = i + 1
            Dim gr As UltraGridRow = grdServicePlan.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim dc As CustomerServicePlan = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("LineNum", lineNum)
            With dc
                If .ServiceDate.HasValue Then
                    dr.SetCellValue("ServiceDate", .ServiceDate.Value.ToString("yyy年MM月dd日"))
                End If
                dr.SetCellValue("ServiceTime", .ServiceTime)
                dr.SetCellValue("CustName", .CustName)
                dr.SetCellValue("ServicePurpose", .ServicePurpose)
                dr.SetCellValue("ItemName", .ItemName)
                dr.SetCellValue("DoctorName", .DoctorName)
            End With
            'If customerCount < MinCustomerCount Then
            '    gr.Appearance.BackColor = Drawing.Color.Yellow
            'Else
            '    gr.Appearance.BackColor = Drawing.Color.Transparent
            'End If
            gr.Update()
        Next


    End Sub

    Private Sub bwUpdateServicePlan_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateServicePlan.DoWork
        Dim dc As CustomerServicePlan = e.Argument
        Dim rs = CustFactory.instance.UpdateCustomerServicePlans(dc)
        If rs.IsSuccess Then
            ServicePlanList = CustFactory.instance.GetCustomerServicePlans(EmpObj.emp_id, Nothing, Nothing)
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdateServicePlan_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateServicePlan.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            LoadServicePlanGrid()

                            If MessageBox.Show(String.Format("服務日期: {0}", ServiceDate.Value.ToString("yyyy年MM月dd日")) & vbCrLf & vbCrLf & "服務計劃已加入" & vbCrLf & "繼續加入另一位客戶?", "系統提示", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                JumpToStep(2)
                            Else
                                'ResetSteps(1)
                                JumpToStep(1)
                            End If
                        Else
                            MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                        End If


                    End Sub)
    End Sub

    Sub JumpToStep(stp As Integer)

        Select Case stp
            Case 1
                ResetSteps(2)
                pnlStep1.Enabled = True
            Case 2
                ResetSteps(3)
                pnlStep2.Enabled = True
                txtCustName.Text = String.Empty
                txtCustName.Tag = Nothing
                lblStep2Tail.Text = String.Empty
                btnCustSelect_Click(btnCustSelect, Nothing)

        End Select
    End Sub


    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub grdServicePlan_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdServicePlan.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnDelete"
                Dim dc As CustomerServicePlan = e.Cell.Row.Tag
                Dim msg As New List(Of String)
                msg.Add("確定刪除此服務計劃?")
                msg.Add("")
                msg.Add(String.Format("列: [{0}]", e.Cell.Row.Cells("LineNum").Value))
                msg.Add(String.Format("服務時間: {0}", dc.ServiceDateTime.ToString("yyyy年MM月dd日 HH:mm")))
                msg.Add(String.Format("客戶: {0}", dc.CustName))
                msg.Add(String.Format("預約項目: {0}", dc.ServicePurpose))


                If MessageBox.Show(String.Join(vbCrLf, msg.ToArray), "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If

                Dim pkey = dc.pkey
                Dim item = ServicePlanList.FirstOrDefault(Function(p) p.pkey = pkey)
                If item IsNot Nothing Then
                    pb.ShowLoadingBar("刪除中...")
                    ServicePlanList.Remove(item)

                    If Not bwDeleteServicePlan.IsBusy Then
                        bwDeleteServicePlan.RunWorkerAsync(e.Cell.Row)
                    End If
                Else
                    MessageBox.Show("找不到記錄", "系統警告", MessageBoxButtons.OK)
                End If


        End Select
    End Sub

    Private Sub bwDeleteServicePlan_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDeleteServicePlan.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As CustomerServicePlan = gr.Tag
        Dim pkey = dc.pkey
        Dim rs = CustFactory.instance.DeleteCustomerServicePlan(pkey)
        rs.Tag = gr
        e.Result = rs
    End Sub

    Private Sub bwDeleteServicePlan_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDeleteServicePlan.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Dim gr As UltraGridRow = rs.Tag
                            gr.Delete(False)
                            Dim lineNum As Integer = 0
                            Dim customerCount As Integer = ServicePlanList.Select(Function(p) p.CustID).Distinct().Count
                            For Each gr In grdServicePlan.Rows
                                lineNum += 1
                                gr.Cells("LineNum").Value = lineNum

                                If customerCount < MinCustomerCount Then
                                    gr.Appearance.BackColor = Drawing.Color.Yellow
                                Else
                                    gr.Appearance.BackColor = Drawing.Color.Transparent
                                End If
                                gr.Update()
                            Next
                            Factory.ShowBalloonTip("服務計劃刪除成功")
                        Else
                            MessageBox.Show(rs.message, "系統提示", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub txtHour_KeyDown(sender As Object, e As KeyEventArgs) Handles txtHour.KeyDown

    End Sub

    Private Sub txtHour_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtHour.KeyPress, txtMinute.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub



    Private Sub txtHour_LostFocus(sender As Object, e As EventArgs) Handles txtHour.LostFocus
        'If Not String.IsNullOrEmpty(txtHour.Value) Then
        '    Dim intHour As Integer = txtHour.Text
        '    If intHour < 0 OrElse intHour > 12 Then
        '        txtHour.Text = "00"
        '        MessageBox.Show("小時必須介於 0 - 12", "系統提示", MessageBoxButtons.OK)
        '        txtHour.Focus()
        '        Exit Sub
        '    End If
        '    If intHour = 0 Then
        '        cboPeriod.Value = "AM"
        '    ElseIf intHour = 12 Then
        '        cboPeriod.Value = "PM"
        '    End If
        '    txtHour.Value = (txtHour.Value & "").ToString().PadLeft(2, "0")
        'End If
        'ShowStep4()
    End Sub

    Sub ShowStep4()
        If Not String.IsNullOrEmpty(txtHour.Text) AndAlso Not String.IsNullOrEmpty(txtMinute.Text) AndAlso cboPeriod.SelectedIndex >= 0 Then
            pnlStep4.BringToFront()
            pnlStep5.BringToFront()
            pnlStep4.Visible = True
        Else
            pnlStep4.Visible = False
        End If
    End Sub

    Private Sub pnlStep3_EnabledChanged(sender As Object, e As EventArgs) Handles pnlStep3.EnabledChanged
        If pnlStep3.Enabled Then
            txtHour.Focus()
            txtHour.SelectAll()
        End If
    End Sub

    Private Sub pnlStep3_VisibleChanged(sender As Object, e As EventArgs) Handles pnlStep3.VisibleChanged
        If pnlStep3.Visible = False Then
            txtHour.Focus()
            txtHour.SelectAll()
        End If
    End Sub

    Private Sub txtHour_KeyUp(sender As Object, e As KeyEventArgs) Handles txtHour.KeyUp
        If (txtHour.Value & "").ToString().Length >= 2 OrElse e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter Then
            txtMinute.Focus()
            txtMinute.SelectAll()
        End If
    End Sub

    Private Sub pnlStep5_VisibleChanged(sender As Object, e As EventArgs) Handles pnlStep5.VisibleChanged
        pnlStep5.BringToFront()
    End Sub


    Private Sub txtMinute_KeyUp(sender As Object, e As KeyEventArgs) Handles txtMinute.KeyUp
        If (txtMinute.Value & "").ToString().Length >= 2 OrElse e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
            cboPeriod.Focus()
        End If
    End Sub

    Private Sub txtHour_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles txtHour.BeforeExitEditMode
        If Not String.IsNullOrEmpty(txtHour.Value) Then
            Dim intHour As Integer = txtHour.Text
            If intHour < 0 OrElse intHour > 12 Then
                MessageBox.Show("小時必須介於 0 - 12", "系統提示", MessageBoxButtons.OK)
                txtHour.Focus()
                txtHour.SelectAll()
                e.Cancel = True
                Exit Sub
            End If
            If intHour = 0 Then
                cboPeriod.Value = "上午"
            ElseIf intHour = 12 Then
                cboPeriod.Value = "下午"
            End If
            txtHour.Value = (txtHour.Value & "").ToString().PadLeft(2, "0")
        End If
        ShowStep4()
    End Sub

    Private Sub txtMinute_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles txtMinute.BeforeExitEditMode
        If Not String.IsNullOrEmpty(txtMinute.Value) Then
            Dim intMinute As Integer = txtMinute.Text
            If intMinute < 0 OrElse intMinute > 59 Then
                MessageBox.Show("小時必須介於 0 - 59", "系統提示", MessageBoxButtons.OK)
                txtMinute.Focus()
                txtMinute.SelectAll()
                e.Cancel = True
                Exit Sub
            End If
            txtMinute.Value = (txtMinute.Value & "").ToString().PadLeft(2, "0")
        End If
        ShowStep4()
    End Sub

    Sub UpdateCalendarStatus()
        'dtpServiceDate.
    End Sub

    Private Sub UltraButton1_Click_1(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim frm As New frmServicePlanCalendar
        frm.ServicePlanList = ServicePlanList
        frm.MinCustomerCount = MinCustomerCount
        frm.MonsBeforeToday = MonsBeforeToday
        frm.WksAfterToday = WksAfterToday

        frm.empObj = EmpObj
        If frm.ShowDialog(Me) = DialogResult.OK Then
            If frm.SelectedDate.HasValue Then
                ServiceDate = frm.SelectedDate.Value
                txtServiceDate.Tag = frm.SelectedDate.Value
                txtServiceDate.Text = frm.SelectedDate.Value.ToString("yyyy年MM月dd日")

                pnlStep2.Visible = True
                ResetSteps(3)

                If Not bwLoadServicePlan.IsBusy Then
                    If EmpObj IsNot Nothing AndAlso ServiceDate.HasValue Then
                        bwLoadServicePlan.RunWorkerAsync()
                    End If
                End If
            Else
                txtServiceDate.Text = String.Empty
                txtServiceDate.Tag = Nothing

                ResetSteps(2)
            End If
        Else
            txtServiceDate.Text = String.Empty
            txtServiceDate.Tag = Nothing

            ResetSteps(2)
        End If
        frm.Dispose()
        frm = Nothing
    End Sub

    Private Sub cboPeriod_SelectionChanged(sender As Object, e As EventArgs) Handles cboPeriod.SelectionChanged
        ShowStep4()
    End Sub
End Class
