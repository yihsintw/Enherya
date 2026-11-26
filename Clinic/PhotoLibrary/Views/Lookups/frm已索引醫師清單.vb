Imports System.ComponentModel

Public Class frm已索引醫師清單
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "選取"
                SelectCust()
            Case "取消"
                Me.DialogResult = DialogResult.Cancel
        End Select
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frm已索引客戶清單_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UltraToolbarsManager1.Tools("選取").SharedProps.Enabled = False
        If EmpList IsNot Nothing Then
            LoadData()
        Else
            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If
        End If
        
    End Sub

    Private Sub frm已索引客戶清單_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        bwLoad = Nothing
    End Sub

    Private _empList As List(Of IndexedEmp)
    Public Property EmpList() As List(Of IndexedEmp)
        Get
            Return _empList
        End Get
        Set(ByVal value As List(Of IndexedEmp))
            _empList = value
        End Set
    End Property
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        EmpList = ImageController.instance.GetIndexedEmpList()
        e.Result = EmpList
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        dsCust.Rows.Clear()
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

    Private _ReturnItem As IndexedEmp
    Public Property ReturnItem() As IndexedEmp
        Get
            Return _ReturnItem
        End Get
        Set(ByVal value As IndexedEmp)
            _ReturnItem = value
        End Set
    End Property
    Sub SelectCust()
        If grdCust.Selected.Rows.Count > 0 Then
            ReturnItem = grdCust.Selected.Rows(0).Tag
            Me.DialogResult = DialogResult.OK
        End If
    End Sub

    Private Sub txtCustID_Leave(sender As Object, e As EventArgs) Handles txtDoctorID.Leave, txtDoctorName.Leave

    End Sub

    Private _emp_view As List(Of IndexedEmp)
    Public Property emp_view() As List(Of IndexedEmp)
        Get
            Return _emp_view
        End Get
        Set(ByVal value As List(Of IndexedEmp))
            _emp_view = value
        End Set
    End Property
    Sub LoadData()
        Dim emp_id As String = (txtDoctorID.Text & "").Trim()
        Dim emp_name As String = (txtDoctorName.Text & "").Trim()
        emp_view = EmpList

        If Not String.IsNullOrEmpty(emp_id) OrElse Not String.IsNullOrEmpty(emp_name) Then
            If Not String.IsNullOrEmpty(emp_id) Then
                emp_view = emp_view.Where(Function(p) p.emp_id.Contains(emp_id)).ToList()
            End If
            If Not String.IsNullOrEmpty(emp_name) Then
                emp_view = emp_view.Where(Function(p) p.emp_name.Contains(emp_name)).ToList()
            End If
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
                dr.SetCellValue("file_count", .file_count)
            End With
            gr.Update()
        Next
    End Sub


    Private Sub dtpBirthday_ValueChanged(sender As Object, e As EventArgs)
        'LoadData()
    End Sub

    Private Sub txtMonth_Leave(sender As Object, e As EventArgs)

    End Sub

    Private Sub frm已索引客戶清單_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case Keys.Enter
                btnFind.PerformClick()
        End Select
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        LoadData()
    End Sub
End Class