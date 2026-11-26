Imports System.ComponentModel

Public Class frm員工清單

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "選取"
                SelectCust()
            Case "取消"
                Me.DialogResult = DialogResult.Cancel
        End Select
    End Sub

    Private Sub frm未索引客戶清單_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UltraToolbarsManager1.Tools("選取").SharedProps.Enabled = False
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub frm已索引客戶清單_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        bwLoad = Nothing
    End Sub

    Private _EmpList As List(Of empp010)
    Public Property EmpList() As List(Of empp010)
        Get
            Return _EmpList
        End Get
        Set(ByVal value As List(Of empp010))
            _EmpList = value
        End Set
    End Property
    Private _Position As String
    Public Property position() As String
        Get
            Return _Position
        End Get
        Set(ByVal value As String)
            _Position = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        EmpList = Emp.GetEmpList(False)
        e.Result = EmpList
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadData()
                    End Sub)
    End Sub

    Private Sub grdCust_Paint(sender As Object, e As PaintEventArgs) Handles grdCust.Paint
        If grdCust.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("選取").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("選取").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdCust_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdCust.DoubleClickRow
        SelectCust()
    End Sub

    Private _ReturnItem As empp010
    Public Property ReturnItem() As empp010
        Get
            Return _ReturnItem
        End Get
        Set(ByVal value As empp010)
            _ReturnItem = value
        End Set
    End Property
    Sub SelectCust()
        If grdCust.Selected.Rows.Count > 0 Then
            ReturnItem = grdCust.Selected.Rows(0).Tag
            Me.DialogResult = DialogResult.OK
        End If
    End Sub

    Private Sub txtCustID_Leave(sender As Object, e As EventArgs) Handles txtEmpID.Leave, txtEmpName.Leave
        'LoadData()
    End Sub

    Private _cust_view As List(Of empp010)
    Public Property emp_view() As List(Of empp010)
        Get
            Return _cust_view
        End Get
        Set(ByVal value As List(Of empp010))
            _cust_view = value
        End Set
    End Property

    Sub LoadData()
        Dim cust_id As String = (txtEmpID.Text & "").Trim()
        Dim cust_name As String = (txtEmpName.Text & "").Trim()
        Dim intMonth As Integer? = Nothing
        Dim intDay As Integer? = Nothing

        emp_view = EmpList
        If Not String.IsNullOrEmpty(position) Then
            emp_view = emp_view.Where(Function(p) p.positionList.Contains(position)).ToList()
        End If

        If Not String.IsNullOrEmpty(cust_id) Then
            emp_view = emp_view.Where(Function(p) p.emp_id.Contains(cust_id)).ToList()
        End If
        If Not String.IsNullOrEmpty(cust_name) Then
            emp_view = emp_view.Where(Function(p) p.emp_name.Contains(cust_name)).ToList()
        End If
        If intMonth.HasValue Then
            emp_view = emp_view.Where(Function(p) p.birthday.HasValue AndAlso p.birthday.Value.Month = intMonth.Value).ToList()
        End If
        If intDay.HasValue Then
            emp_view = emp_view.Where(Function(p) p.birthday.HasValue AndAlso p.birthday.Value.Day = intDay.Value).ToList()
        End If

        dsCust.Rows.Clear()
        dsCust.Rows.SetCount(emp_view.Count)
        For i As Integer = 0 To emp_view.Count - 1
            Dim gr = grdCust.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = emp_view(i)
            dr.Tag = emp_view(i)
            With emp_view(i)
                dr.SetCellValue("emp_id", .emp_id)
                dr.SetCellValue("emp_name", .emp_name)
                dr.SetCellValue("position", .positionList)
                If .account_disabled Then
                    dr.SetCellValue("status", "停用")
                End If
            End With
            gr.Update()
        Next
        lblCount.Text = String.Format("筆數: {0}", emp_view.Count)
    End Sub

    Private Sub dtpBirthday_ValueChanged(sender As Object, e As EventArgs)
        'LoadData()
    End Sub

    Private Sub txtMonth_Leave(sender As Object, e As EventArgs)
        LoadData()
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

    Private Sub frm未索引客戶清單_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
        End Select
    End Sub
End Class