Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinListView

Public Class frm到店客戶統計進階查詢

    Public Property DateFrom As Date? = Nothing
    Public Property DateEnd As Date? = Nothing
    Public Property CreateUser As String = ""
    Public Property CreateUserID As String = ""
    Public Property CreateUserName As String = ""
    Public Property OrderStatus As String = ""
    Public Property InqueryNames As List(Of String)
    Public Property InqueryNameList As List(Of String)
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉", "取消"
                ialogResult = DialogResult.Cancel
            Case "查詢"
                DateFrom = New Date(ucDateFrom.Year, ucDateFrom.Month, 1)
                DateEnd = New Date(ucDateEnd.Year, ucDateEnd.Month, 1).AddMonths(1).AddDays(-1)

                CreateUserID = ""
                CreateUserName = ""
                If txtCreateUser.Tag IsNot Nothing Then
                    Dim emp As empp010 = txtCreateUser.Tag
                    CreateUserID = emp.emp_id
                    CreateUserName = emp.emp_name
                End If
                OrderStatus = cboOrderStatus.Value
                InqueryNames = New List(Of String)
                For Each item In grdPanel.CheckedItems
                    InqueryNames.Add(item.Value)
                Next
                If grdPanel.CheckedItems.Count = 0 Then
                    InqueryNames = Nothing
                End If
                DialogResult = DialogResult.OK
        End Select
    End Sub

    Private Sub frm到店客戶統計進階查詢_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                DialogResult = DialogResult.Cancel
        End Select
    End Sub

    Private Sub frm到店客戶統計進階查詢_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub

    Private Sub InitialLoad()

        For Each item In InqueryNameList.OrderBy(Function(p) p)

            'grdPanel.Controls.Add(chk)
            Dim lvItem As New UltraListViewItem
            lvItem.Tag = item
            lvItem.Value = item
            lvItem.Appearance.FontData.SizeInPoints = 11

            grdPanel.Items.Add(lvItem)

        Next
    End Sub

    Private Sub btnAddrGen_Click(sender As Object, e As EventArgs) Handles btnAddrGen.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim ems = frm.returnRows()
            If ems.Count > 0 Then
                Dim em = ems(0)
                Dim empID = em.emp_id
                Dim empName = em.emp_name
                txtCreateUser.Text = empName
                txtCreateUser.Tag = em
            End If

        End If
    End Sub

    Private Sub btnDeleteOrderCreateUser_Click(sender As Object, e As EventArgs) Handles btnDeleteOrderCreateUser.Click
        txtCreateUser.Text = String.Empty
        txtCreateUser.Tag = Nothing
    End Sub

    Private Sub grdPanel_ItemDoubleClick(sender As Object, e As ItemDoubleClickEventArgs) Handles grdPanel.ItemDoubleClick
        If e.Item.CheckState = CheckState.Checked Then
            e.Item.CheckState = CheckState.Unchecked
        Else
            e.Item.CheckState = CheckState.Checked
        End If
    End Sub

    Private Sub grdPanel_ItemCheckStateChanged(sender As Object, e As ItemCheckStateChangedEventArgs) Handles grdPanel.ItemCheckStateChanged
        Dim items As New List(Of String)
        For Each item In grdPanel.CheckedItems.OrderBy(Function(p) p.Value)
            items.Add(item.Value)
        Next
        If items.Count > 0 Then
            lblSelectedItems.Text = String.Format("{0}", String.Join("/", items.ToArray()))
        Else
            lblSelectedItems.Text = String.Empty
        End If
    End Sub
End Class