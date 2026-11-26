Public Class frm新增所屬公司

    Sub New(companyList As List(Of EntCompany))

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        EnterpriseCompanyList = companyList
    End Sub
    Public Property EnterpriseCompanyList As List(Of EntCompany)

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "取消"
                Me.DialogResult = DialogResult.Cancel
        End Select
    End Sub

    Private Sub frm新增所屬公司_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtSortBy.Text = 11
        txtCompanyName.Focus()
    End Sub

    Private Sub frm新增所屬公司_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
        End Select
    End Sub
    Public Property CompanyName As String = ""
    Public Property CompanyShortName As String = ""
    Public Property InvoiceNum As String = ""
    Public Property SortBy As Integer = 11
    Private Sub btnAddCompany_Click(sender As Object, e As EventArgs) Handles btnAddCompany.Click
        CompanyName = Trim(txtCompanyName.Text & "").ToUpper()
        If String.IsNullOrEmpty(CompanyName) Then
            MessageBox.Show("所屬公司名稱必須輸入", "系統警告", MessageBoxButtons.OK)
            txtCompanyName.Focus()
            Exit Sub
        End If
        CompanyShortName = Trim(txtCompanyShortName.Text & "").ToUpper()
        If String.IsNullOrEmpty(CompanyShortName) Then
            CompanyShortName = CompanyName
        End If
        InvoiceNum = Trim(txtInvoiceNum.Text & "").ToUpper()

        If Not String.IsNullOrEmpty(txtSortBy.Text) AndAlso
            Integer.TryParse(txtSortBy.Text, SortBy) Then
        Else
            SortBy = 11
        End If

        If EnterpriseCompanyList Is Nothing Then
            EnterpriseCompanyList = New List(Of EntCompany)
        End If

        If EnterpriseCompanyList.Any(Function(p) p.record_state <> enuRecordState.Deleted AndAlso p.CompanyName = CompanyName) Then
            MessageBox.Show("該公司己經存在", "系統警告", MessageBoxButtons.OK)
            txtCompanyName.Focus()
            txtCompanyName.SelectAll()
            Exit Sub
        End If

        Dim newComp As New EntCompany
        With newComp
            .CompanyPkey = Guid.NewGuid
            .CompanyName = CompanyName
            .CompanyShortName = CompanyShortName
            .InvoiceNum = InvoiceNum
            .SortBy = SortBy
            .CreateDate = DateTime.Now
            .CreateUser = CurrentUser.instance.LoginInfo.emp_name
            .record_state = enuRecordState.Inserted
        End With
        EnterpriseCompanyList.Add(newComp)

        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub frm新增所屬公司_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnAddCompany.PerformClick()
        End Select
    End Sub
End Class