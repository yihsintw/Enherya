Public Class frm新增配客項目
    Public Property FormTitle As String = ""
    Public Property ItemName As String = ""
    Public Enum enuItemTypes
        InquerySource
        InqueryItem
        InqueryCountry
        InqueryCity
    End Enum
    Public Property ItemType As enuItemTypes

    Private Sub frm新增配客項目_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()


    End Sub

    Sub InitialLoad()
        Select Case ItemType
            Case enuItemTypes.InquerySource
                FormTitle = "新增諮詢來源"
            Case enuItemTypes.InqueryItem
                FormTitle = "新增諮詢項目"
            Case enuItemTypes.InqueryCountry
                FormTitle = "新增諮詢國家"
            Case enuItemTypes.InqueryCity
                FormTitle = "新增諮詢地區"
        End Select

        Me.Text = FormTitle
        lblFormTitle.Text = FormTitle
    End Sub

    Sub New(itmType As enuItemTypes)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ItemType = itmType
    End Sub

    Private Sub frm新增配客項目_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnAdd.PerformClick()
            Case Keys.Escape
                btnCancel.PerformClick()
        End Select
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ItemName = Trim(txtItemName.Text & "")
        If String.IsNullOrEmpty(ItemName) Then
            txtItemName.Focus()
            MessageBox.Show("項目名稱必須填寫", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class