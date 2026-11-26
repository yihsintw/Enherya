Imports System.ComponentModel

Public Class frm配客單
    Public Property SelectedInquery As CustomerDailyInquery
    Public Property SelectedArea As CustomerDailyInqueryArea


    Private Sub frm配客單_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                btnAdd.PerformClick()
            Case Keys.Escape
                DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub
    Public Property ReturnDist As CustomerDistribution = Nothing
    Public Property EditorName As String
    Private Sub frm配客單_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData()
    Public Property Hours As New List(Of BeautyDAL.LookupString)
    Sub InitialLoad()
        Dim svrDate = Factory.ServerDateTime
        lblSourceName.Text = SelectedInquery.SourceName
        lblItemName.Text = SelectedInquery.ItemName
        lblCountryName.Text = SelectedArea.CountryName
        lblCityName.Text = SelectedArea.CityName

        pb.ShowLoadingBar()
        bwInitialLoad.RunWorkerAsync()

        For i As Integer = 9 To 21
            Hours.Add(New LookupString() With {
            .descr = String.Format("{0}時", i.ToString().PadLeft(2, "0")),
            .code = i
            })
        Next
        cboHour.DataSource = Hours
        cboHour.DisplayMember = "descr"
        cboHour.ValueMember = "code"
        cboHour.Value = 9


        dtpScheduleDate.Value = svrDate
    End Sub

    Public Property branchList As List(Of company_branch)
    Private Sub bwInitialLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitialLoad.DoWork
        branchList = CustInqFactory.Instance.GetCompanyBranches()
    End Sub

    Private Sub bwInitialLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitialLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        cboCompanyID.DataSource = branchList
                        cboCompanyID.DisplayMember = "company_name"
                        cboCompanyID.ValueMember = "company_id"
                        cboCompanyID.SelectedIndex = 0
                    End Sub)
    End Sub

    Public Property CustName As String
    Public Property CompanyID As Integer? = Nothing
    Public Property ScheduleDate As Date? = Nothing
    Public Property ScheduleHour As Integer? = Nothing


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim svrDate = Factory.ServerDateTime
        Dim empID = CurrentUser.instance.LoginInfo.emp_id
        CustName = Trim(txtCustName.Text & "")
        CompanyID = cboCompanyID.Value
        ScheduleHour = cboHour.Value
        If dtpScheduleDate.Value IsNot Nothing Then
            ScheduleDate = dtpScheduleDate.Value
        End If

        If String.IsNullOrEmpty(custName) Then
            MessageBox.Show("客戶姓名不可空白", "警告", MessageBoxButtons.OK)
            Exit Sub
        End If
        If Not scheduleDate.HasValue Then
            MessageBox.Show("預約日期不可空白", "警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        ReturnDist = New CustomerDistribution() With {
        .DistKey = Guid.NewGuid,
        .InqueryKey = SelectedInquery.InqueryKey,
        .CustName = CustName,
        .CompanyID = CompanyID,
        .ScheduleDate = ScheduleDate.Value,
        .ScheduleHour = ScheduleHour,
        .EmpID = empID,
        .EditorName = EditorName,
        .UpdateDate = svrDate,
        .RecordState = BaseBeauty.enuRecordState.Inserted,
        .CountryName = SelectedArea.CountryName,
        .CityName = SelectedArea.CityName
        }
        If ScheduleDate.HasValue AndAlso ScheduleHour.HasValue Then
            ReturnDist.Scheduletime = New DateTime(ScheduleDate.Value.Year, ScheduleDate.Value.Month, ScheduleDate.Value.Day, ScheduleHour.Value, 0, 0)
        End If

        Me.DialogResult = DialogResult.OK
    End Sub
End Class