Imports System.ComponentModel

Public Class frm客戶清單

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "選取"
                SelectCust()
            Case "取消"
                Me.DialogResult = DialogResult.Cancel
        End Select
    End Sub
    Dim IsLoaded As Boolean = False
    Private Sub frm未索引客戶清單_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        chkDisplayActiveOnly.Checked = True
        UltraToolbarsManager1.Tools("選取").SharedProps.Enabled = False
        If Not bwLoad.IsBusy Then
            IsLoaded = False
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub frm已索引客戶清單_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        bwLoad = Nothing
    End Sub

    Private _custList As List(Of customer)
    Public Property CustList() As List(Of customer)
        Get
            Return _custList
        End Get
        Set(ByVal value As List(Of customer))
            _custList = value
        End Set
    End Property
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        CustList = CustFactory.instance.GetCustomerList(False)
        e.Result = CustList
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadData()
                        txtCustID.Focus()
                        IsLoaded = True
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

    Private _ReturnItem As customer
    Public Property ReturnItem() As customer
        Get
            Return _ReturnItem
        End Get
        Set(ByVal value As customer)
            _ReturnItem = value
        End Set
    End Property
    Sub SelectCust()
        If grdCust.Selected.Rows.Count > 0 Then
            ReturnItem = grdCust.Selected.Rows(0).Tag
            Me.DialogResult = DialogResult.OK
        End If
    End Sub

    Private Sub txtCustID_Leave(sender As Object, e As EventArgs) Handles txtCustID.Leave, txtCustName.Leave
        'LoadData()
    End Sub

    Private _cust_view As List(Of customer)
    Public Property cust_view() As List(Of customer)
        Get
            Return _cust_view
        End Get
        Set(ByVal value As List(Of customer))
            _cust_view = value
        End Set
    End Property
    Sub LoadData()
        Dim cust_id As String = (txtCustID.Text & "").Trim().ToUpper()
        Dim cust_name As String = (txtCustName.Text & "").Trim()
        Dim strPhone As String = (txtPhone.Text & "").Trim()
        Dim intMonth As Integer? = Nothing
        Dim intVal As Integer
        Dim intDay As Integer? = Nothing

        If Not String.IsNullOrEmpty(txtMonth.Text) Then
            If Not Integer.TryParse(txtMonth.Text, intVal) Then
                MessageBox.Show("生日月份必須為數字", "提醒", MessageBoxButtons.OK)
                Exit Sub
            End If
            intMonth = intVal
        End If

        If Not String.IsNullOrEmpty(txtDay.Text) Then
            If Not Integer.TryParse(txtDay.Text, intVal) Then
                MessageBox.Show("生日天必須為數字", "提醒", MessageBoxButtons.OK)
                Exit Sub
            End If
            intDay = intVal
        End If

        cust_view = CustList

        If cust_view IsNot Nothing AndAlso Not String.IsNullOrEmpty(cust_id) Then
            cust_view = cust_view.Where(Function(p) (p.cust_id & "").Trim().ToUpper().Contains(cust_id)).ToList()
        End If
        If cust_view IsNot Nothing AndAlso Not String.IsNullOrEmpty(cust_name) Then
            cust_view = cust_view.Where(Function(p) (p.cust_name & "").Trim().Contains(Trim(cust_name))).ToList()
        End If
        If intMonth.HasValue Then
            cust_view = cust_view.Where(Function(p) p.birthday.HasValue AndAlso p.birthday.Value.Month = intMonth.Value).ToList()
        End If
        If intDay.HasValue Then
            cust_view = cust_view.Where(Function(p) p.birthday.HasValue AndAlso p.birthday.Value.Day = intDay.Value).ToList()
        End If
        If chkDisplayActiveOnly.CheckAlign Then
            cust_view = cust_view.Where(Function(p) p.account_disabled = False).ToList()
        End If
        If Not String.IsNullOrEmpty(strPhone) Then
            cust_view = cust_view.Where(Function(p) (p.phone_mobile & "").Contains(strPhone) _
                                            OrElse (p.phone_work & "").Contains(strPhone) _
                                             OrElse (p.phone_home & "").Contains(strPhone)).ToList()
        End If

        dsCust.Rows.Clear()
        dsCust.Rows.SetCount(cust_view.Count)
        For i As Integer = 0 To cust_view.Count - 1
            Dim gr = grdCust.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = cust_view(i)
            dr.Tag = cust_view(i)
            With cust_view(i)
                dr.SetCellValue("cust_id", .cust_id)
                dr.SetCellValue("cust_name", .cust_name)
                If .birthday.HasValue Then
                    dr.SetCellValue("birthday", .birthday.Value.ToString("yyyy年MM月dd日"))
                End If
                If .account_disabled Then
                    dr.SetCellValue("status", "停用")
                End If
                dr.SetCellValue("phone_m", .phone_mobile)
                dr.SetCellValue("phone_w", .phone_work)
                dr.SetCellValue("phone_h", .phone_home)
            End With
            gr.Update()
        Next
        lblCount.Text = String.Format("筆數: {0}", cust_view.Count)
    End Sub

    Private Sub dtpBirthday_ValueChanged(sender As Object, e As EventArgs)
        'LoadData()
    End Sub

    Private Sub txtMonth_Leave(sender As Object, e As EventArgs) Handles txtMonth.Leave, txtDay.Leave
        'LoadData()
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        If IsLoaded Then
            LoadData()
        End If
    End Sub

    Private Sub frm未索引客戶清單_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case Keys.Enter
                btnFind.PerformClick()
        End Select
    End Sub
End Class