Imports BeautyBase
Imports BeautyDAL
Namespace Selectors
    Public Class EmployeeSelectWithPosition
        Public DisplayClearValueButton As Boolean = False
        Public existItems As List(Of String) = Nothing
        Public Event OnClearValue(sender As Object)
        Public Property IncludeDisabledUsers As Boolean = False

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

        Sub New(SelMode As enuSelectMode, includeDisabledUsers As Boolean)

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
            Me.IncludeDisabledUsers = includeDisabledUsers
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

        Private _returnRows As New List(Of empp010)
        Public Property returnRows() As List(Of empp010)
            Get
                Return _returnRows
            End Get
            Set(ByVal value As List(Of empp010))
                _returnRows = value
            End Set
        End Property


        Private Sub EmployeeSelectWithPosition_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            InitLoad()
        End Sub
        Dim pb As frmLoadingData = My.Forms.frmLoadingData
        Sub InitLoad()
            If DisplayClearValueButton Then
                btnClearValue.Visible = True
            Else
                btnClearValue.Visible = False
            End If
            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If

        End Sub

        Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
            DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Private Sub grdEmpList_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdEmpList.DoubleClickRow
            If grdEmpList.Selected.Rows.Count > 0 Then
                returnRows.Clear()
                For Each selRow In grdEmpList.Selected.Rows
                    returnRows.Add(selRow.Tag)
                Next
                DialogResult = Windows.Forms.DialogResult.OK
            End If
        End Sub

        Dim empList As List(Of empp010)
        Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
            If positionList Is Nothing OrElse positionList.Count = 0 Then
                positionList = Factory.GetPositions.Select(Function(p) p.position).ToList
            End If
            'positionList = positionList.OrderBy(Function(p) p.)
            empList = Emp.GetEmpsByPosIDs(positionList, IncludeDisabledUsers)
            If ExcludeList IsNot Nothing AndAlso ExcludeList.Count > 0 Then
                For Each item In ExcludeList
                    empList = empList.Where(Function(p) Not Trim(CType(p.Tag, sec_Position).position).ToUpper().Contains(Trim(item).ToUpper())).ToList()
                Next
            End If
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            If positionList IsNot Nothing AndAlso positionList.Count > 0 Then
                                Dim strPosition As String = ""
                                strPosition = String.Join(" / ", positionList.ToArray())
                                lblPositionList.Text = strPosition
                                Dim lstPos As New List(Of LookupString)
                                lstPos.Add(New LookupString() With {.descr = "全部", .code = ""})
                                For Each item In positionList
                                    Dim posName As String = item
                                    If posName = "系統管理員" Then
                                        Continue For
                                    ElseIf posName = "醫美師" Then
                                        posName = "美容師"
                                    End If
                                    If Not lstPos.Where(Function(p) p.code = posName).Any Then
                                        lstPos.Add(New LookupString() With {.descr = posName, .code = posName})
                                    End If
                                Next
                                cboPositionList.DataSource = lstPos
                                cboPositionList.DisplayMember = "descr"
                                cboPositionList.ValueMember = "code"
                                cboPositionList.SelectedIndex = 0
                            End If

                            LoadEmpGrid()

                        End Sub)
        End Sub

        Sub LoadEmpGrid()
            Dim showPosition = cboPositionList.Value
            If empList IsNot Nothing Then
                Dim lst = empList.Where(Function(p) CType(p.Tag, sec_Position).position <> "系統管理員").ToList()

                If chkActiveAccounts.Checked Then
                    lst = lst.Where(Function(f) f.account_disabled = False).ToList()
                End If

                If Not String.IsNullOrEmpty(showPosition) Then
                    Dim arrPos As New List(Of String)
                    arrPos.Add(showPosition)
                    If showPosition = "美容師" Then
                        arrPos.Add("醫美師")
                    End If
                    lst = lst.Where(Function(p) arrPos.Contains(CType(p.Tag, sec_Position).position)).ToList()
                End If
                If existItems IsNot Nothing Then
                    lst = lst.Where(Function(p) Not existItems.Contains(p.emp_id)).ToList()
                End If
                dsEmpList.Rows.SetCount(lst.Count)
                For i As Integer = 0 To lst.Count - 1
                    Dim gr = grdEmpList.Rows(i)
                    Dim dr As UltraDataRow = gr.ListObject
                    Dim em = lst(i)
                    gr.Tag = em
                    dr.Tag = em

                    gr.Cells("emp_name").Value = em.emp_name
                    gr.Cells("emp_id").Value = em.emp_id
                    gr.Cells("position_id").Value = CType(em.Tag, sec_Position).position_id
                    Dim position As String = CType(em.Tag, sec_Position).position
                    Select Case position
                        Case "護士"
                            position = "護理師"
                        Case "醫美師"
                            position = "美容師"
                        'Case "麻醉師"
                        '    position = "麻醉醫師"
                        Case Else

                    End Select
                    gr.Cells("position").Value = position
                    gr.Cells("email").Value = em.email
                    gr.Cells("account_disabled").Value = em.account_disabled

                    gr.Update()
                Next
                grdEmpList.DisplayLayout.Bands(0).Columns("emp_name").SortIndicator = SortIndicator.Ascending
                If lst.Count = 0 Then
                    MessageBox.Show(LangTo("搜尋不到可用資訊"), LangTo("系統提示"), MessageBoxButtons.OK)
                    Me.Close()
                End If
            End If

        End Sub

        Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
            If grdEmpList.Selected.Rows.Count > 0 Then
                returnRows.Clear()
                For Each selRow In grdEmpList.Selected.Rows
                    returnRows.Add(selRow.Tag)
                Next
                DialogResult = Windows.Forms.DialogResult.OK
            End If
        End Sub

        Private Sub grdEmpList_Paint(sender As Object, e As PaintEventArgs) Handles grdEmpList.Paint
            If grdEmpList.Selected.Rows.Count > 0 Then
                btnConfirm.Enabled = True
            Else
                btnConfirm.Enabled = False
            End If
        End Sub

        Private Sub cboPositionList_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboPositionList.SelectionChangeCommitted
            LoadEmpGrid()
        End Sub

        Private Sub btnClearValue_Click(sender As Object, e As EventArgs) Handles btnClearValue.Click
            RaiseEvent OnClearValue(Me)
            DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub

        Private Sub EmployeeSelectWithPosition_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
            If bwLoad IsNot Nothing Then
                bwLoad.Dispose()
                bwLoad = Nothing
            End If

            If pb IsNot Nothing Then
                pb.Hide()
                pb = Nothing
            End If
        End Sub

        Private Sub chkActiveAccounts_CheckedChanged(sender As Object, e As EventArgs) Handles chkActiveAccounts.CheckedChanged
            LoadEmpGrid()
        End Sub
    End Class


End Namespace
