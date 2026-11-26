Imports BeautyBase
Imports BeautyDAL
Namespace Selectors
    Public Class frmSimpleCustomerList
        Public existItems As List(Of String) = Nothing
        Private _positionList As List(Of String)
        Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            SelectMode = enuSelectMode.SingleSelect

            Select Case SelectMode
                Case enuSelectMode.MultipleSelect
                    grdEmpList.DisplayLayout.Override.SelectTypeRow = SelectType.ExtendedAutoDrag
                Case Else
                    grdEmpList.DisplayLayout.Override.SelectTypeRow = SelectType.Single
            End Select
        End Sub
        Sub New(SelMode As enuSelectMode)

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            SelectMode = SelMode

            Select Case SelectMode
                Case enuSelectMode.MultipleSelect
                    grdEmpList.DisplayLayout.Override.SelectTypeRow = SelectType.ExtendedAutoDrag
                Case Else
                    grdEmpList.DisplayLayout.Override.SelectTypeRow = SelectType.Single
            End Select
        End Sub
        Enum enuSelectMode
            SingleSelect
            MultipleSelect
        End Enum
        Public SelectMode As enuSelectMode = enuSelectMode.SingleSelect
        Public Property positionList() As List(Of String)
            Get
                Return _positionList
            End Get
            Set(ByVal value As List(Of String))
                _positionList = value
            End Set
        End Property
        Private _ExcludeList As List(Of String)
        Public Property ExcludeList() As List(Of String)
            Get
                Return _ExcludeList
            End Get
            Set(ByVal value As List(Of String))
                _ExcludeList = value
            End Set
        End Property

        Private _returnRow As New customer
        Public Property ReturnRow() As customer
            Get
                Return _returnRow
            End Get
            Set(ByVal value As customer)
                _returnRow = value
            End Set
        End Property

        Private Sub EmployeeSelectWithPosition_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            InitLoad()
        End Sub
        Dim pb As frmLoadingData = My.Forms.frmLoadingData
        Sub InitLoad()
            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If

            
        End Sub

        Dim _custId As String , _custName As String 
        Dim _phone As String
        Dim _dobMon As Integer?
        Dim _dobDay As Integer?
        Sub LoadCustomers
            If _custList Is Nothing 
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
                Exit Sub 
            End If
            Dim intVal As Integer 
            _custId = txtCustId.Text 
            _custName = txtCustName.Text 
            _phone = txtPhone.Text
            If Not String.IsNullOrEmpty(txtMon.Text ) Then
                If  Integer.TryParse(txtMon.Text, intval) Then
                    _dobMon = intVal 
                else
                    MessageBox.Show("生日月份必須為數字","系統提示", MessageBoxButtons.OK )
                    Exit Sub 

                End If
            End If
            If Not String.IsNullOrEmpty(txtDay.Text ) Then
                If Integer.TryParse(txtDay.Text, intVal) Then
                    _dobDay = intVal
                Else
                    MessageBox.Show("生日(日)必須為數字", "系統提示", MessageBoxButtons.OK)
                    Exit Sub 
                End If
            End If

            Dim lst = _custList
            If Not String.IsNullOrEmpty(_custId) Then
                lst = lst.Where(Function(p) p.cust_id.ToUpper().Contains(_custId.ToUpper())).ToList()
            End If
            If Not String.IsNullOrEmpty(_custName) Then
                lst = lst.Where(Function(p) p.cust_name.Contains(_custName)).ToList()
            End If
            If Not String.IsNullOrEmpty(_phone) Then
                lst = lst.Where(Function(p) Trim(p.phone_mobile).Contains(_phone) _
                                    OrElse Trim(p.phone_work).Contains(_phone) _
                                    OrElse Trim(p.phone_home).Contains(_phone)).ToList()
            End If
            If _dobMon.HasValue Then
                lst = lst.Where(Function(p) p.birthday.HasValue AndAlso p.birthday.Value.Month = _dobMon ).ToList()
            End If
            If _dobDay.HasValue Then
                lst = lst.Where(Function(p) p.birthday.HasValue AndAlso p.birthday.Value.Day = _dobDay  ).ToList()
            End If

            dsEmpList.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim gr = grdEmpList.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                Dim em = lst(i)
                gr.Tag = em
                dr.Tag = em

                gr.Cells("cust_id").Value = em.cust_id
                gr.Cells("cust_name").Value = em.cust_name

                gr.Cells("phone_c").Value = em.phone_mobile
                gr.Cells("phone_w").Value = em.phone_work
                gr.Cells("phone_h").Value = em.phone_home
                If em.birthday.HasValue  Then
                    gr.Cells("birthday").Value = em.birthday.Value.ToString("yyyy年MM月dd日")
                End If
                gr.Cells("email").Value = em.email

                gr.Update()
            Next
            If lst.Count = 0 Then
                MessageBox.Show(LangTo("搜尋不到可用資訊"), LangTo("系統提示"), MessageBoxButtons.OK)
                'Me.Close()
            End If
        End Sub

        Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
            DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Private Sub grdEmpList_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdEmpList.DoubleClickRow
            If grdEmpList.Selected.Rows.Count > 0 Then
                ReturnRow = grdEmpList.Selected.Rows(0).Tag 
                DialogResult = Windows.Forms.DialogResult.OK
            End If
        End Sub

        Dim _custList As List(Of customer)
        Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
            _custList = CustFactory.instance.GetCustomers().Where(Function(p) Not  p.account_disabled).ToList()
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            LoadCustomers
                        End Sub)
        End Sub

        Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
            LoadCustomers()
        End Sub

        Private Sub frmSimpleCustomerList_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
            Select Case e.KeyCode
                Case Keys.Enter
                    LoadCustomers()
                Case Keys.Escape
                    Me.DialogResult = DialogResult.Cancel
                    Me.Close()
            End Select
        End Sub

        Private Sub txtDay_Enter(sender As Object, e As EventArgs) Handles txtDay.Enter
            txtDay.SelectAll()
        End Sub

        Private Sub grdEmpList_Paint(sender As Object, e As PaintEventArgs) Handles grdEmpList.Paint
            'If grdEmpList.Selected.Rows.Count > 0 Then
            '    btnConfirm.Enabled = True
            'Else
            '    btnConfirm.Enabled = False
            'End If
        End Sub

        Private Sub txtMon_Enter(sender As Object, e As EventArgs) Handles txtMon.Enter
            txtMon.SelectAll()
        End Sub

        Private Sub txtPhone_Enter(sender As Object, e As EventArgs) Handles txtPhone.Enter
            txtPhone.SelectAll()
        End Sub

        Private Sub txtCustName_Enter(sender As Object, e As EventArgs) Handles txtCustName.Enter
            txtCustName.SelectAll()
        End Sub

        Private Sub txtCustId_Enter(sender As Object, e As EventArgs) Handles txtCustId.Enter
            txtCustId.SelectAll()
        End Sub
    End Class


End Namespace
