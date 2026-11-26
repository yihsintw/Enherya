Imports BeautyBase
Imports BeautyDAL
Namespace Selectors


    Public Class frmSelectEmp

        Private _returnCustomer As empp010 = Nothing
        Public Property returnEMP() As empp010
            Get
                Return _returnCustomer
            End Get
            Set(ByVal value As empp010)
                _returnCustomer = value
            End Set
        End Property


        Private _specifiedPos As Integer = 0
        Public Property specifiedPosition() As Integer
            Get
                Return _specifiedPos
            End Get
            Set(ByVal value As Integer)
                _specifiedPos = value
            End Set
        End Property

        Private Sub frmSelectCustomer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            InitControls()
            If posList.Count > 0 Then
                btnSearch.PerformClick()
            End If
        End Sub


        Private _posList As List(Of String)
        Public Property posList() As List(Of String)
            Get
                Return _posList
            End Get
            Set(ByVal value As List(Of String))
                _posList = value
            End Set
        End Property

        Sub InitControls()
            Dim posLst = BeautyBase.Emp.GetAllPositions
            If posList.Count > 0 Then
                posLst = posLst.Where(Function(p) posList.Contains(p.position)).ToList()
            End If
            Dim posObj As New sec_Position With {.position = "全部", .position_id = 0}
            posLst.Insert(0, posObj)
            cbxPos.DisplayMember = "position"
            cbxPos.ValueMember = "position_id"
            cbxPos.DataSource = posLst
            cbxPos.SelectedIndex = 0
            LoadAutoCompletion()
            If specifiedPosition > 0 Then
                'cbxPos.Value = specifiedPosition
                'cbxPos.Enabled = False
                Me.Text = String.Format("選取{0}", cbxPos.Text)
                btnSearch.PerformClick()
            End If
            txtEmpID.Focus()
        End Sub

        Sub LoadAutoCompletion()
            Dim empLst = Emp.GetExistingAccounts().ToList
            Dim acsEmpID As New AutoCompleteStringCollection
            acsEmpID.AddRange((From cst In empLst Select cst.emp_id).ToArray)
            txtEmpID.AutoCompleteCustomSource = acsEmpID

            Dim acsEmpName As New AutoCompleteStringCollection
            acsEmpName.AddRange((From cst In empLst Where (cst.emp_name & "") <> "" Select cst.emp_name).ToArray)
            txtEmpName.AutoCompleteCustomSource = acsEmpName
        End Sub


        Private _EmpLst As List(Of empp010)
        Public Property EmpLst() As List(Of empp010)
            Get
                Return _EmpLst
            End Get
            Set(ByVal value As List(Of empp010))
                _EmpLst = value
            End Set
        End Property

        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
            Dim strEmpID As String, strEmpName As String, strPOS As String
            strEmpID = txtEmpID.Text
            strEmpName = txtEmpName.Text
            strPOS = cbxPos.Value
            EmpLst = Emp.GetEmpByCriteria(strEmpID, strEmpName, strPOS, posList)
            dsEmp.Rows.SetCount(EmpLst.Count)
            For i As Integer = 0 To EmpLst.Count - 1
                Dim gr = grdEmp.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = EmpLst(i)
                dr.Tag = EmpLst(i)
                gr.Cells("emp_id").Value = EmpLst(i).emp_id
                gr.Cells("emp_name").Value = EmpLst(i).emp_name
                gr.Cells("position").Value = EmpLst(i).positionList

                gr.Update()
            Next
            If EmpLst.Count > 0 Then
                grdEmp.Rows(isSpecified).Selected = True
            End If
        End Sub

        Private Sub txtCustID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpID.TextChanged, txtEmpName.TextChanged
            If String.IsNullOrEmpty(txtEmpID.Text) AndAlso String.IsNullOrEmpty(txtEmpName.Text) Then
                btnSearch.Text = "列出全部"
            Else
                btnSearch.Text = "尋找員工"
            End If
        End Sub

        Private Sub lvCustomers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            'If lvCustomers.SelectedIndices.Count > 0 Then
            '    btnSelect.Enabled = True
            '    returnEMP = EmpLst(lvCustomers.SelectedIndices(0))
            '    If specifiedPosition > 0 Then
            '        Me.Text = String.Format("選取{0} - {1}", cbxPos.Text, returnEMP.emp_name)
            '    Else
            '        Me.Text = String.Format("選取員工 - {0}", returnEMP.emp_name)
            '    End If
            'Else
            '    btnSelect.Enabled = False
            'End If
        End Sub

        Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
            If grdEmp.ActiveRow IsNot Nothing Then
                returnEMP = grdEmp.ActiveRow.Tag
                DialogResult = Windows.Forms.DialogResult.OK
            End If
        End Sub


        Private Sub txtCustID_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmpID.KeyDown, txtEmpName.KeyDown
            If e.KeyCode = Keys.Enter Then
                btnSearch.PerformClick()
            End If
        End Sub

        Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub lvCustomers_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
            If e.KeyCode = Keys.Enter Then
                If grdEmp.ActiveRow IsNot Nothing Then
                    btnSelect.PerformClick()
                End If
            End If
        End Sub

        Public Sub New()

            ' This call is required by the Windows Form Designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            posList = New List(Of String)
        End Sub

        Public Sub New(ByVal lst As List(Of String))
            Me.New()
            posList = lst
        End Sub

        Private _specified As Boolean = False
        Public Property isSpecified() As Boolean
            Get
                Return _specified
            End Get
            Set(ByVal value As Boolean)
                _specified = value
            End Set
        End Property

        Private Sub grdEmp_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdEmp.AfterSelectChange
            If grdEmp.ActiveRow IsNot Nothing Then
                btnSelect.Enabled = True
                returnEMP = grdEmp.ActiveRow.Tag
                If specifiedPosition > 0 Then
                    Me.Text = String.Format("選取{0} - {1}", cbxPos.Text, returnEMP.emp_name)
                Else
                    Me.Text = String.Format("選取員工 - {0}", returnEMP.emp_name)
                End If
            Else
                btnSelect.Enabled = False
            End If
        End Sub

        Private Sub grdEmp_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdEmp.DoubleClickRow
            If grdEmp.ActiveRow IsNot Nothing Then
                btnSelect.PerformClick()
            End If
        End Sub
    End Class
End Namespace