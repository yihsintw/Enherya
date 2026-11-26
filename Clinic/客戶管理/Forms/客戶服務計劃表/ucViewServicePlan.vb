Imports System.ComponentModel

Public Class ucViewServicePlan
    Public Property HealMasters As List(Of heal_master)
    Public Property HealItems As List(Of heal_item)

    Public Property MinCustomerCount As Integer = 8
    Public Property WksAfterToday As Integer = 1
    Public Property MonsBeforeToday As Integer = 1


    Public Property EmpObj As empp010
    Enum enuSearchDateBy
        ByDay
        ByWeek
        ByMonth
    End Enum

    Public Property SearchDateFrom As Date
    Public Property SearchDateEnd As Date

    Dim SearchDateBy As enuSearchDateBy

    Private Sub UltraDateTimeEditor1_ValueChanged(sender As Object, e As EventArgs)
        UpdateDateRange()
    End Sub

    Sub UpdateDateRange()
        Dim dtpSelect As Date? = Nothing
        If btnDate.Tag IsNot Nothing Then
            dtpSelect = btnDate.Tag
        End If
        If Not dtpSelect.HasValue Then
            dtpSelect = DateTime.Today
        End If

        Dim selectedDate As Date? = dtpSelect.Value
        If selectedDate.HasValue Then
            Select Case GetSearchBy()
                Case enuSearchDateBy.ByDay
                    SearchDateFrom = selectedDate
                    SearchDateEnd = selectedDate
                Case enuSearchDateBy.ByWeek
                    Dim indexOfDay = CType(selectedDate.Value.DayOfWeek, Integer)
                    SearchDateFrom = selectedDate.Value.AddDays(-(indexOfDay - 1))
                    SearchDateEnd = selectedDate.Value.AddDays((7 - indexOfDay - 1))
                Case enuSearchDateBy.ByMonth
                    SearchDateFrom = New Date(selectedDate.Value.Year, selectedDate.Value.Month, 1)
                    SearchDateEnd = SearchDateFrom.AddMonths(1).AddDays(-1)
            End Select
            lblDateFrom.Text = SearchDateFrom.ToString("yyyy年MM月dd日")
            lblDateEnd.Text = SearchDateEnd.ToString("yyyy年MM月dd日")
        Else
            lblDateFrom.Text = String.Empty
            lblDateEnd.Text = String.Empty
        End If
    End Sub


    Function GetSearchBy() As enuSearchDateBy
        If rbnDay.Checked Then
            SearchDateBy = enuSearchDateBy.ByDay
        ElseIf rbnWeek.Checked Then
            SearchDateBy = enuSearchDateBy.ByWeek
        ElseIf rbnMonth.Checked Then
            SearchDateBy = enuSearchDateBy.ByMonth
        End If
        Return SearchDateBy
    End Function

    Private Sub ucViewServicePlan_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Dim islFile As String = "Styles\IG.isl"
        'Infragistics.Win.AppStyling.StyleManager.Load(islFile, True)

        Dim d As Date? = DateTime.Today
        btnDate.Tag = d
        UpdateDateRange()
        btnSearch.PerformClick()
    End Sub

    Private Sub rbn_CheckedChanged(sender As Object, e As EventArgs) Handles rbnDay.CheckedChanged, rbnWeek.CheckedChanged, rbnMonth.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            UpdateDateRange()
        End If
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If Not bwLoadServicePlan.IsBusy Then
            pb.ShowLoadingBar("載入中...")
            bwLoadServicePlan.RunWorkerAsync()
        End If
    End Sub

    Public Property ServicePlanList As New List(Of CustomerServicePlan)
    Private Sub bwLoadServicePlan_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadServicePlan.DoWork
        ServicePlanList = CustFactory.instance.GetCustomerServicePlans(EmpObj.emp_id, Nothing, Nothing)

    End Sub

    Private Sub bwLoadServicePlan_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadServicePlan.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadServicePlanGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadServicePlanGrid()
        Dim lst As New List(Of CustomerServicePlan)
        lst = ServicePlanList.Where(Function(p) p.ServiceDate >= SearchDateFrom AndAlso p.ServiceDate <= SearchDateEnd).OrderBy(Function(p) p.ServiceDateTime).ToList()
        dsPlan.Rows.Clear()
        dsPlan.Rows.SetCount(lst.Count)

        For i As Integer = 0 To lst.Count - 1
            Dim lineNum As Integer = i + 1
            Dim gr As UltraGridRow = grdServicePlan.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim dc As CustomerServicePlan = lst(i)
            Dim serviceDate As Date = dc.ServiceDate.Value
            'Dim customerCount = ServicePlanList.Where(Function(p) p.ServiceDate = serviceDate).Select(Function(p) p.CustID).Distinct().Count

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
                dr.SetCellValue("CheckIn", .CheckIn)
                dr.SetCellValue("Comment", .Comment)
            End With
            'If customerCount < MinCustomerCount Then
            '    gr.Appearance.BackColor = Drawing.Color.Yellow
            'Else
            '    gr.Appearance.BackColor = Drawing.Color.Transparent
            'End If
            gr.Update()
        Next


    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnDate.Click
        Dim frm As New frmServicePlanCalendar
        frm.ServicePlanList = ServicePlanList
        frm.MinCustomerCount = MinCustomerCount
        frm.WksAfterToday = WksAfterToday
        frm.MonsBeforeToday = MonsBeforeToday
        frm.EmpObj = EmpObj

        If frm.ShowDialog(Me) = DialogResult.OK Then
            If frm.SelectedDate.HasValue Then
                btnDate.Tag = frm.SelectedDate
            Else
                btnDate.Tag = Nothing
            End If
        Else
            btnDate.Tag = Nothing
        End If

        frm.Dispose()
        frm = Nothing

        UpdateDateRange()
        btnSearch.PerformClick()
    End Sub
End Class
