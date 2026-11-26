Imports BeautyBase
Imports BeautyDAL

Public Class frmCustProfile

    Private _cust_id As String

    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            _cust_id = value
        End Set
    End Property

    Private _returnCustomer As customer
    Public Property returnCustomer() As customer
        Get
            Return _returnCustomer
        End Get
        Set(ByVal value As customer)
            _returnCustomer = value
        End Set
    End Property

    Private Sub frmCustProfile_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If pnlContent.Controls.Find("ucCust", False).Count > 0 Then
            Dim uc As ucCustomer = pnlContent.Controls.Find("ucCust", False)(0)
            returnCustomer = uc.custObj
            DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub

    Private Sub frmCustProfile_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not String.IsNullOrEmpty(cust_id) Then
            UltraToolbarsManager1.Toolbars(0).Visible = False
            LoadCustInfo()
        Else
            UltraToolbarsManager1.Tools("mnuInsert").SharedProps.Caption = "新增客戶"
            NewCustomer()
        End If

    End Sub

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Sub New(ByVal strCustID As String)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        cust_id = strCustID
    End Sub

    Sub LoadCustInfo()
        Dim strCustID As String = cust_id
        Dim ctrls = pnlContent.Controls.Find("ucCustomer", False)
        Dim ctrlCustomer As ucCustomer
        If ctrls.Count > 0 Then
            ctrlCustomer = ctrls(0)
            'RemoveHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
        Else
            ctrlCustomer = New ucCustomer(strCustID)
            pnlContent.Controls.Add(ctrlCustomer)
        End If
        'AddHandler ctrlCustomer.onExecuteCompleted, AddressOf onExecuteCompleted
        ctrlCustomer.CurrentFormMode = Factory.enuFormMode.Edit
        pnlContent.ScrollControlIntoView(ctrlCustomer.Controls.Find("ToolCustomer", False)(0))
        ctrlCustomer.LoadCustomer(strCustID)
        AddHandler ctrlCustomer.onExecuteCompleted, AddressOf CustomerUpdateCompleted
        returnCustomer = ctrlCustomer.custObj
    End Sub

    Sub NewCustomer()
        Dim ucCust As New ucCustomer
        ucCust.Name = "ucCust"
        AddHandler ucCust.onSendMessage, AddressOf My.Forms.main.onSendMessage
        RemoveHandler ucCust.onExecuteCompleted, AddressOf onExecuteCompleted
        AddHandler ucCust.onExecuteCompleted, AddressOf onExecuteCompleted
        Me.WindowState = FormWindowState.Maximized
        ucCust.CurrentFormMode = BeautyBase.Factory.enuFormMode.Insert
        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ucCust)
    End Sub

    Sub onExecuteCompleted(ByVal sender As customer, ByVal frmMode As BeautyBase.Factory.enuFormMode, ByVal rs As BeautyBase.ReturnStatus)
        Select Case frmMode
            Case BeautyBase.Factory.enuFormMode.Insert

            Case BeautyBase.Factory.enuFormMode.Edit
        End Select
        If rs.IsSuccess Then
            returnCustomer = sender
            UltraToolbarsManager1.Toolbars(0).Visible = False
        End If
    End Sub

    Sub CustomerUpdateCompleted(ByVal sender As customer, ByVal mode As BeautyBase.Factory.enuFormMode, ByVal rs As ReturnStatus)
        Dim cust As customer = rs.tag
        RaiseEvent OnUpdateCompleted(cust, rs)
    End Sub

    Delegate Sub deleUpdateCompleted(ByVal sender As Object, ByVal rs As BeautyBase.ReturnStatus)
    Event OnUpdateCompleted As deleUpdateCompleted

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuInsert"
                If pnlContent.Controls.Find("ucCust", True).Count > 0 Then
                    Dim uc As ucCustomer = pnlContent.Controls.Find("ucCust", True)(0)
                    uc.ExecuteAction()
                End If
        End Select
    End Sub
End Class