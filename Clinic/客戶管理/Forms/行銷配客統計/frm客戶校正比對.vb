Imports System.ComponentModel

Public Enum EnuSearchState
    Standard
    Pending
    Review
End Enum

Public Class frm客戶校正比對
#Region "Properties"

    Public Property SearchStartDate As Date?
    Public Property SearchEndDate As Date?

    Public Property SearchState As EnuSearchState = EnuSearchState.Standard

    Dim pb As frmLoadingData = My.Forms.frmLoadingData()

    Public Property custDist As CustomerDistribution
    Public Property Hours As New List(Of BeautyDAL.LookupString)
    'Public Property SelectedInquery As CustomerDailyInquery
    'Public Property SelectedArea As CustomerDailyInqueryArea
    Public Property ReturnDist As CustomerDistribution = Nothing
    Public Property EditorName As String
    Public Property CompanyID As Integer? = Nothing
    Public Property ScheduleDate As Date? = Nothing
    Public Property ScheduleHour As Integer? = Nothing
    Public Property CustName As String
#End Region

    Sub New(searchState As enuRecordState)

        ' This call is required by the designer.
        InitializeComponent()
        Me.SearchState = searchState
        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Private Sub frm配客單_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub frm配客單_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub

    Sub InitialLoad()
        Dim svrDate = Factory.ServerDateTime
        If SearchEndDate.HasValue Then
            dtpCreateDateEnd.Value = SearchEndDate.Value
        Else
            dtpCreateDateEnd.Value = svrDate
        End If
        If SearchStartDate.HasValue Then
            dtpCreateDateStart.Value = SearchStartDate.Value
        Else
            Dim endDate As Date = dtpCreateDateEnd.Value
            dtpCreateDateStart.Value = endDate.AddMonths(-1)
        End If

        lblInqueryCustName.Text = custDist.CustName
        Me.Text = String.Format("客戶({0}) 校正比對", custDist.ItemName)
        If custDist.InqueryDate.HasValue Then
            lblInqueryDate.Text = custDist.InqueryDate.Value.ToString("yyyy年MM月dd日")
        End If

        lblScheduleDate.Text = custDist.ScheduleDate.ToString("yyyy年MM月dd日")
        lblItemName.Text = custDist.ItemName
        lblEditorName.Text = custDist.EditorName

        btnAssign.Visible = False

        Select Case SearchState
            Case EnuSearchState.Pending
                txtCustName.Text = CustName
                SearchCustomers()
            Case EnuSearchState.Review
                SearchCustomers()
            Case Else

        End Select
    End Sub

    Public Property branchList As List(Of company_branch)
    Private Sub bwInitialLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitialLoad.DoWork
        branchList = CustInqFactory.Instance.GetCompanyBranches()
    End Sub

    Private Sub bwInitialLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitialLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                    End Sub)
    End Sub

    Dim CustList As List(Of customer)
    Private Sub BtnCustSearch_Click(sender As Object, e As EventArgs) Handles btnCustSearch.Click
        SearchCustomers()

    End Sub



    Private Sub TxtCustName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustName.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                SearchCustomers()
        End Select
    End Sub

    Sub SearchCustomers()
        Dim strCustName As String = Trim(txtCustName.Text & "")
        Dim startDate As Date? = dtpCreateDateStart.Value
        Dim endDate As Date? = dtpCreateDateEnd.Value

        If Not startDate.HasValue OrElse Not endDate.HasValue Then
            MessageBox.Show("客戶資料建立日期必須提供", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If


        If Not bwLoadCustomer.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadCustomer.RunWorkerAsync(New Object() {strCustName, startDate, endDate})
        End If
    End Sub

    Dim CustomerList As New List(Of customer)
    Dim searchCustName As String = ""
    Private Sub bwLoadCustomer_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadCustomer.DoWork
        Dim arr As Object() = e.Argument
        Dim strCustName As String = arr(0)
        searchCustName = strCustName
        Dim startDate As Date? = arr(1)
        Dim endDate As Date? = arr(2)
        If Not String.IsNullOrEmpty(strCustName) Then
            startDate = Nothing
            endDate = Nothing
        End If
        CustomerList = CustFactory.instance.GetCustomersByEditorConditions(strCustName, startDate, endDate)
    End Sub

    Private Sub bwLoadCustomer_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadCustomer.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        btnAssign.Visible = True

                        dsCustomer.Rows.Clear()
                        dsCustomer.Rows.SetCount(CustomerList.Count)
                        For i As Integer = 0 To CustomerList.Count - 1
                            Dim dc As customer = CustomerList(i)
                            Dim gr = grdCustomer.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = dc
                            dr.Tag = dc
                            dr.SetCellValue("CustID", dc.cust_id)
                            dr.SetCellValue("CustName", dc.cust_name)
                            dr.SetCellValue("CreateDate", dc.create_date.ToString("yyyy年MM月dd日"))
                            dr.SetCellValue("EditorName", dc.FromEditorName)
                            If dc.birthday.HasValue Then
                                dr.SetCellValue("Birthday", dc.birthday.Value.ToString("yyyy年MM月dd日"))
                            End If
                            If dc.NewCustomerInqueryDate.HasValue Then
                                dr.SetCellValue("NewCustomerInqueryDate", dc.NewCustomerInqueryDate.Value.ToString("yyyy年MM月dd日"))
                            End If

                            gr.Update()
                        Next
                        grdCustomer.Update()

                        If CustomerList.Count > 0 Then
                            If Not String.IsNullOrEmpty(searchCustName) Then
                                Dim srhCust = CustomerList.FirstOrDefault(Function(c) c.cust_name = searchCustName)
                                If srhCust IsNot Nothing Then
                                    Dim selCust = grdCustomer.Rows.FirstOrDefault(Function(r) r.Tag Is srhCust)
                                    If selCust IsNot Nothing Then
                                        selCust.Selected = True
                                    End If

                                End If
                            End If
                            If grdCustomer.Selected.Rows.Count = 0 Then
                                grdCustomer.Rows(0).Selected = True
                            End If
                        End If
                    End Sub)
    End Sub

    Public Property SelectedCustomer As customer
    Private Sub GrdCustomer_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdCustomer.AfterSelectChange
        If grdCustomer.Selected.Rows.Count > 0 Then
            Dim dc As customer = grdCustomer.Selected.Rows(0).Tag
            SelectedCustomer = dc

            lblCustID.Text = dc.cust_id
            lblCustName.Text = dc.cust_name
            lblCreateDate.Text = dc.create_date.ToString("yyyy年MM月dd日")
            If dc.birthday.HasValue Then
                lblBirthday.Text = dc.birthday.Value.ToString("yyyy年MM月dd日")
            End If
            If Not String.IsNullOrEmpty(dc.phone_mobile) Then
                lblPhone.Text = dc.phone_mobile
            ElseIf Not String.IsNullOrEmpty(dc.phone_home) Then
                lblPhone.Text = dc.phone_home
            ElseIf Not String.IsNullOrEmpty(dc.phone_work) Then
                lblPhone.Text = dc.phone_work
            Else


            End If
            If dc.NewCustomerInqueryDate.HasValue Then
                lblNewCustInqueryDate.Text = dc.NewCustomerInqueryDate.Value.ToString("yyyy年MM月dd日")
            End If

            If dc.FromEditor.HasValue AndAlso dc.FromEditor.Value Then
                lblFromEditor.Text = "是"
            Else
                lblFromEditor.Text = "否"
            End If

            lblFromEditorName.Text = Trim(dc.FromEditorName & "")

            btnAssign.Enabled = True
            Dim EditorName As String = custDist.EditorName
            If dc.cust_name = custDist.CustName Then
                '同一個客戶
                If Not String.IsNullOrEmpty(dc.FromEditorName) Then
                    '來自小編
                    If dc.FromEditorName <> custDist.EditorName Then
                        btnAssign.Text = String.Format("客戶[來自小編]由{0}變更為[{1}]?", dc.FromEditorName, EditorName)
                        btnAssign.Tag = "諮詢客戶修正"
                    Else
                        btnAssign.Text = "來自小編己設定"
                        btnAssign.Tag = ""
                        btnAssign.Enabled = False
                    End If
                Else
                    btnAssign.Text = String.Format("設定客戶-{0} [來自小編]為 {1}?", dc.cust_name, EditorName)
                    btnAssign.Tag = "諮詢客戶修正"
                End If
            Else
                '不同客戶名稱
                Dim custName As String = dc.cust_name
                btnAssign.Text = String.Format("諮詢客戶-{0}修正為[{1}]?", custDist.CustName, custName)
                btnAssign.Tag = "諮詢客戶修正"
            End If


        Else
            lblCustID.Text = ""
            lblCustName.Text = ""
            lblCreateDate.Text = ""
            lblBirthday.Text = ""
            lblPhone.Text = ""
            lblNewCustInqueryDate.Text = ""
            lblFromEditor.Text = ""
            lblFromEditorName.Text = ""

            btnAssign.Visible = False
        End If
    End Sub

    Sub 諮詢客戶修正()
        Dim custName As String = SelectedCustomer.cust_name
        Dim inqueryName As String = custDist.CustName
        Dim fromEditorName As String = SelectedCustomer.FromEditorName

        Dim editorName As String = custDist.EditorName

        If Not String.IsNullOrEmpty(fromEditorName) Then
            If fromEditorName <> editorName Then
                Dim msg As String = ""
                msg = String.Format("客戶-{0}" & vbCrLf &
                                        "己有設定[來自小編]-{1}" & vbCrLf &
                                        "且不同於線上小線-{2}" & vbCrLf &
                                        "確定繼續續更?", custName, fromEditorName, editorName)
                If MessageBox.Show(msg, "警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If
            End If
        End If

        If Not bwUpdateInqueryCustName.IsBusy Then
            pb.ShowLoadingBar()
            bwUpdateInqueryCustName.RunWorkerAsync()
        End If






    End Sub
    Private Sub LblInqueryCustName_MouseHover(sender As Object, e As EventArgs) Handles lblInqueryCustName.MouseHover
        lblInqueryCustName.Cursor = Cursors.Hand
    End Sub

    Private Sub lblInqueryCustName_Click(sender As Object, e As EventArgs) Handles lblInqueryCustName.Click
        Dim custName As String = lblInqueryCustName.Text
        txtCustName.Text = custName
        SearchCustomers()
    End Sub

    Private Sub BtnAssign_Click(sender As Object, e As EventArgs) Handles btnAssign.Click
        Dim updateType As String = btnAssign.Tag
        Select Case updateType
            Case "諮詢客戶修正"
                諮詢客戶修正()
        End Select
    End Sub

    Private Sub bwUpdateInqueryCustName_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateInqueryCustName.DoWork
        Dim custName As String = SelectedCustomer.cust_name
        Dim inqueryName As String = custDist.CustName
        Dim editorName As String = custDist.EditorName
        Dim fromEditorName As String = SelectedCustomer.FromEditorName
        Dim rs As New ReturnStatus
        If CustName <> inqueryName Then
            '修正諮詢客戶
            Dim distKey = custDist.DistKey
            rs = CustInqFactory.Instance.UpdateInqueryCustName(distKey, custName)
        End If

        If rs.IsSuccess Then
            Dim custID As String = SelectedCustomer.cust_id
            '更新小編
            rs = CustFactory.instance.UpdateFromEditor(custID, editorName)
            e.Result = rs
        Else
            e.Result = rs
        End If
    End Sub

    Private Sub bwUpdateInqueryCustName_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateInqueryCustName.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        pb.Hide()
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("變更成功")
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class