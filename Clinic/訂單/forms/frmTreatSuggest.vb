Imports BeautyDAL
Imports BeautyBase

Public Class frmTreatSuggest


    Dim mainFormName As String = "訂單建立"
    Enum enuTreatMode
        Agreement
        Confirm
    End Enum

    Private Sub frmTreatSuggest_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        orderHeader = Nothing
        orderItems = Nothing
        orderPayments = Nothing
        prodItems = Nothing
        CurrentCustomer.instance.ClearCustomerInfo()
    End Sub

    Private Sub frmTreatAgreement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' LoadInit()
    End Sub

    Private _currentTreatStatus As enuTreatMode
    Public Property currentTreatMode() As enuTreatMode
        Get
            Return _currentTreatStatus
        End Get
        Set(ByVal value As enuTreatMode)
            _currentTreatStatus = value
        End Set
    End Property

    Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        orderHeader = Nothing
        orderItems = Nothing
        orderPayments = Nothing
        prodItems = Nothing
    End Sub

    Public Sub ShowUserControl(ByVal mode As enuTreatMode)
        Select Case mode
            Case enuTreatMode.Agreement
                If orderHeader IsNot Nothing AndAlso Not String.IsNullOrEmpty(orderHeader.order_num) Then
                    UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Caption = "檢視訂單"
                Else
                    UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Caption = "確認訂單"
                End If

                UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = True
                UltraToolbarsManager1.Tools("mnuPrevious").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
                Dim uc As New ucTreatmentSuggest
                Me.Text = String.Format("{0} - {1}", mainFormName, uc.Tag)
                pnlContent.Controls.Clear()
                'uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                If lblTitle IsNot Nothing Then
                    pnlContent.ScrollControlIntoView(uc)
                End If
            Case enuTreatMode.Confirm
                UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Caption = "預約療程"
                If String.IsNullOrEmpty(orderHeader.order_num) Then
                    UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = False
                Else
                    UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = True
                End If
                UltraToolbarsManager1.Tools("mnuPrevious").SharedProps.Visible = True
                If Not String.IsNullOrEmpty(orderHeader.order_num) Then
                    UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = True
                End If
                Dim uc As New ucTreatAgreement
                AddHandler uc.OnConfirm, AddressOf OnConfirmCompleted
                AddHandler uc.OnUpdateOrderCompleted, AddressOf OnUpdateOrderCompleted

                Me.Text = String.Format("{0} - {1}", mainFormName, uc.Tag)
                pnlContent.Controls.Clear()
                'uc.Dock = DockStyle.Fill
                uc.Name = "ucAgreement"
                pnlContent.Controls.Add(uc)
                Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                If lblTitle IsNot Nothing Then
                    pnlContent.ScrollControlIntoView(uc)
                End If
        End Select
        'If Not BeautyBase.CurrentCustomer.instance.HasCustomerInfo Then
        '    BeautyBase.Factory.ShowBalloonTip("尚未載入目前顧客資訊")
        '    Exit Sub
        'End If
    End Sub

    Sub OnConfirmCompleted(ByVal ordno As String)
        orderHeader.order_num = ordno
        UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = True
        UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = True
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuPrevious"
                ShowUserControl(enuTreatMode.Agreement)
            Case "mnuConfirm"
                If UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Caption = "預約療程" Then
                    '預約療程
                    Dim cust = orderHeader.customer
                    Dim custID = cust.cust_id
                    If CurrentCustomer.instance.CustInfo Is Nothing Then
                        CurrentCustomer.instance.LoadCustomerInfo(custID)
                    End If

                    Dim frm As New frmAppointment()
                    frm.SetCurrentCustomer(cust)
                    frm.Show(My.Forms.main)
                    Me.Close()
                Else

                    If pnlContent.Controls.Count > 0 AndAlso
                        TypeOf (pnlContent.Controls(0)) Is ucTreatmentSuggest Then
                        Dim uc As ucTreatmentSuggest = pnlContent.Controls(0)
                        Dim rs = uc.ValidateInputBeforeConfirmSheet()
                        If Not rs.IsSuccess Then
                            MessageBox.Show(rs.message, "系統提示", MessageBoxButtons.OK)
                            Exit Sub
                        End If
                    End If

                    ShowUserControl(enuTreatMode.Confirm)
                End If
            Case "mnuUpdate"
                Try
                    Dim ctrls = pnlContent.Controls.Find("ucAgreement", True)
                    If ctrls.Count > 0 Then
                        Dim uc As ucTreatAgreement = ctrls(0)
                        AddHandler uc.OnUpdateOrderCompleted, AddressOf OnUpdateOrderCompleted
                        uc.UpdateOrder()
                        Factory.ShowBalloonTip(String.Format("訂單 [{0}] 已更新", orderHeader.order_num))
                    End If
                Catch ex As Exception
                    Factory.ShowBalloonTip(ex.Message, "儲存失敗")
                End Try
        End Select
    End Sub

    Sub OnUpdateOrderCompleted(rs As ReturnStatus, action As String)
        Select Case action
            Case "NEW"
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip(rs.message)
                Else
                    MessageBox.Show(rs.message, "新增訂單失敗", MessageBoxButtons.OK)
                End If
            Case "UPDATE"
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip(rs.message)
                Else
                    MessageBox.Show(rs.message, "修改訂單失敗", MessageBoxButtons.OK)
                End If
        End Select
    End Sub
End Class