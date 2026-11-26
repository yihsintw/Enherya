Imports BeautyDAL
Imports BeautyBase

Public Class frmOrderUpdate
    Dim mainFormName As String = "修改訂單"
    Enum enuTreatMode
        ModifyOrder
        Confirm
    End Enum

    Private Sub frmTreatSuggest_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        orderHeader = Nothing
        orderItems = Nothing
        orderPayments = Nothing
        prodItems = Nothing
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
    End Sub

    Public Function ShowOrderInfo(ByVal order_num As String) As DialogResult
        orderHeader = OrderFactory.GetOrderByOrderNum(order_num)
        If orderHeader Is Nothing Then
            Factory.ShowBalloonTip("載入訂單資料失敗", "載入訂單資料失敗")
            Exit Function
        End If

        If orderHeader.is_closed Then
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = False
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
            UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
        Else
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = True
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = True
            UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = True
        End If
        orderItems = OrderFactory.GetOrderItemsByOrderPkey(orderHeader.pkey)
        orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(order_num)
        prodItems = OrderFactory.GetProdOrderItems(order_num)

        Dim cust_id As String = orderHeader.cust_id
        Dim rs As ReturnStatus = CurrentCustomer.instance.LoadCustomerInfo(cust_id)
        'If Not rs.IsSuccess Then
        '    Factory.ShowBalloonTip(rs.message, "載入客戶資訊失敗")
        '    Exit Function
        'End If

        Dim uc As New ucTreatAgreement
        uc.Name = "ucAgreement"
        AddHandler uc.OnConfirm, AddressOf OnConfirmCompleted
        Me.Text = String.Format("訂單 [{0}] - {1}", orderHeader.order_num, "檢視訂單")
        pnlContent.Controls.Clear()
        'uc.Dock = DockStyle.Fill
        pnlContent.Controls.Add(uc)
        Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
        If lblTitle IsNot Nothing Then
            lblTitle.Text = String.Format("訂單編號 [{0}]", orderHeader.order_num)
            pnlContent.ScrollControlIntoView(uc)
        End If
        Return Me.ShowDialog(My.Forms.main)
    End Function

    Sub OnConfirmCompleted(ByVal ordno As String)
        'Factory.ShowBalloonTip(String.Format("訂單 [{0}] 已更新", ordno))
        RaiseEvent OnUpdateCompleted(Me, ordno)
    End Sub

    Delegate Sub deleUpdateCompledted(ByVal sender As Object, ByVal order_num As String)
    Event OnUpdateCompleted As deleUpdateCompledted

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                RaiseEvent OnUpdateCompleted(Me, orderHeader.order_num)
                Me.DialogResult = Windows.Forms.DialogResult.OK
                Me.Close()
            Case "mnuModify"
                Select Case currentTreatMode
                    Case enuTreatMode.Confirm
                        Me.Text = String.Format("訂單 [{0}] - {1}", orderHeader.order_num, "修改明細")
                        currentTreatMode = enuTreatMode.ModifyOrder
                        ShowUserControl(enuTreatMode.ModifyOrder)
                    Case enuTreatMode.ModifyOrder
                        Me.Text = String.Format("訂單 [{0}] - {1}", orderHeader.order_num, "檢視訂單")
                        currentTreatMode = enuTreatMode.Confirm

                        ShowUserControl(enuTreatMode.Confirm)
                End Select
            Case "mnuUpdate"
                Try
                    Dim ctrls = pnlContent.Controls.Find("ucAgreement", True)
                    If ctrls.Count > 0 Then
                        Dim uc As ucTreatAgreement = ctrls(0)
                        uc.UpdateOrder()
                        Factory.ShowBalloonTip(String.Format("訂單 [{0}] 已更新", orderHeader.order_num))
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    End If
                Catch ex As Exception
                    Factory.ShowBalloonTip(ex.Message, "儲存失敗")
                End Try

            Case "mnuDelete"
                If orderPayments.Count > 0 Then
                    MessageBox.Show("此訂單已有付款資訊,不可刪除!!", "刪除失敗")
                    Exit Sub
                End If
                If MessageBox.Show(String.Format("你確定移除該筆訂單?" & vbCrLf & "訂單號碼 [{0}]" & vbCrLf & "客戶姓名: {1}", orderHeader.order_num, orderHeader.cust_name), "訂單移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    orderHeader.is_active = False
                    OrderFactory.UpdateOrder(orderHeader)
                    DialogResult = Windows.Forms.DialogResult.OK
                End If
        End Select
    End Sub

    Delegate Sub UpdateCompleted()


    Public Sub ShowUserControl(ByVal mode As enuTreatMode)
        Select Case mode
            Case enuTreatMode.ModifyOrder
                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Caption = "回檢視內容"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuClose").SharedProps.Visible = False

                Dim uc As New ucTreatmentSuggest
                uc.Name = "ucSuggest"
                pnlContent.Controls.Clear()
                'uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                If lblTitle IsNot Nothing Then
                    lblTitle.Text = String.Format("訂單編號 [{0}]", orderHeader.order_num)
                    pnlContent.ScrollControlIntoView(uc)
                End If
            Case enuTreatMode.Confirm
                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Caption = "修改明細"
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = True
                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = True
                UltraToolbarsManager1.Tools("mnuClose").SharedProps.Visible = True
                'If String.IsNullOrEmpty(orderHeader.order_num) Then
                '    UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = False
                'Else
                '    UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = True
                'End If

                'UltraToolbarsManager1.Tools("mnuPrevious").SharedProps.Visible = True
                Dim uc As New ucTreatAgreement
                uc.Name = "ucAgreement"
                AddHandler uc.OnConfirm, AddressOf OnConfirmCompleted
                'Me.Text = String.Format("{0} - {1}", mainFormName, uc.Tag)
                pnlContent.Controls.Clear()
                'uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                If lblTitle IsNot Nothing Then
                    lblTitle.Text = String.Format("訂單編號 [{0}]", orderHeader.order_num)
                    pnlContent.ScrollControlIntoView(uc)
                End If
        End Select
        If Not BeautyBase.CurrentCustomer.instance.HasCustomerInfo Then
            BeautyBase.Factory.ShowBalloonTip("尚未載入目前顧客資訊")
            Exit Sub
        End If
    End Sub
End Class