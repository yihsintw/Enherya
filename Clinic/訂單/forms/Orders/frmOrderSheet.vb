Imports BeautyDAL
Imports BeautyBase

Public Class frmOrderSheet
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
        bwLoad = Nothing
        bwDelete = Nothing

        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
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

    Public Property OrderNum As String
    Sub New(orderNum As String, formMode As Factory.enuFormMode)
        Me.New()
        OrderFactory.CurrentFormMode = formMode
        Me.OrderNum = orderNum
        ShowOrderInfo(Me.OrderNum)
    End Sub


    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Public Function ShowOrderInfo(ByVal order_num As String) As DialogResult
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync(order_num)
    End Function

    Sub OnConfirmCompleted(ByVal ordno As String)
        'Factory.ShowBalloonTip(String.Format("訂單 [{0}] 已更新", ordno))
        RaiseEvent OnUpdateCompleted(Me, ordno)
    End Sub

    'Delegate Sub deleUpdateCompledted(ByVal sender As Object, ByVal order_num As String)
    Public Event OnUpdateCompleted(ByVal sender As Object, ByVal order_num As String)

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
                        If pnlContent.Controls.Count > 0 AndAlso
                        TypeOf (pnlContent.Controls(0)) Is ucTreatmentSuggest Then
                            Dim uc As ucTreatmentSuggest = pnlContent.Controls(0)
                            Dim rs = uc.ValidateInputBeforeConfirmSheet()
                            If Not rs.IsSuccess Then
                                MessageBox.Show(rs.message, "系統提示", MessageBoxButtons.OK)
                                Exit Sub
                            End If
                        End If

                        Me.Text = String.Format("訂單 [{0}] - {1}", orderHeader.order_num, "檢視訂單")
                        currentTreatMode = enuTreatMode.Confirm

                        ShowUserControl(enuTreatMode.Confirm)
                End Select
            Case "mnuUpdate"
                Try
                    If Not bwUpdate.IsBusy Then
                        Dim ctrls = pnlContent.Controls.Find("ucAgreement", True)
                        If ctrls.Count > 0 Then
                            childControl = ctrls(0)
                            childControl.UpdateOrder()
                            'pb.ShowLoadingBar("儲存訂單中...")
                            'bwUpdate.RunWorkerAsync()
                        End If
                    End If
                    
                Catch ex As Exception
                    Factory.ShowBalloonTip(ex.Message, "儲存失敗")
                End Try
                
            Case "mnuDelete"
                If orderPayments.Where(Function(p) Not p.payment_type.Contains("AGENCY") AndAlso p.record_state <> enuRecordState.Deleted).ToList.Count > 0 Then
                    MessageBox.Show("此訂單已有付款資訊,不可刪除!!", "刪除失敗")
                    Exit Sub
                ElseIf InvFactory.Check是否已領貨(OrderHeader.order_num) Then
                    MessageBox.Show("此訂單已有領貨記錄,不可刪除!!", "刪除失敗")
                    Exit Sub
                ElseIf OrderHeader IsNot Nothing AndAlso
                        OrderHeader.is_transferred.Value AndAlso
                        Not String.IsNullOrEmpty(OrderHeader.TransferFromOrderNum) Then
                    MessageBox.Show("此訂單由委託單建立,不可由此刪除!!", "刪除失敗")
                    Exit Sub
                End If
                If MessageBox.Show(String.Format("你確定移除該筆訂單?" & vbCrLf & "訂單號碼 [{0}]" & vbCrLf & "客戶姓名: {1}", orderHeader.order_num, orderHeader.cust_name), "訂單移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                    orderHeader.is_active = False
                    If Not bwDelete.IsBusy Then
                        pb.ShowLoadingBar("刪除訂單中...")
                        bwDelete.RunWorkerAsync()
                    End If
                End If
        End Select
    End Sub

    Dim childControl As ucTreatAgreement = Nothing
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
                AddHandler uc.OnUpdateOrderCompleted, AddressOf OnUpdateOrderCompleted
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

    Sub OnUpdateOrderCompleted(rs As ReturnStatus, action As String)
        Select Case action
            Case "NEW"
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip(LangTo(rs.message))
                Else
                    Factory.ShowBalloonTip(rs.message, "新增訂單失敗")
                End If
            Case "UPDATE"
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip(LangTo(rs.message))
                Else
                    Factory.ShowBalloonTip(rs.message, "修改訂單失敗")
                End If
        End Select
    End Sub
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim order_num As String = e.Argument

        orderHeader = OrderFactory.GetOrderByOrderNum(order_num)
        OrderItems = OrderFactory.GetOrderItemsByOrderPkey(OrderHeader.pkey)

        Dim ordItemInfo = OrderFactory.GetOrd010_ItemsByOrderNum(order_num)
        For Each item In OrderItems
            With item
                Dim pkey = .pkey
                Dim info = ordItemInfo.FirstOrDefault(Function(p) p.pkey = pkey)
                If info IsNot Nothing Then
                    .shared_payment = info.shared_payment
                    .available_use_qty = info.available_use_qty
                    .therapy_used_qty = info.therapy_used_qty
                    .therapy_balance = info.therapy_balance
                    .therapy_volume = info.therapy_volume
                    .total_use_qty = info.total_use_qty
                    .use_qty = info.use_qty
                    .use_unit = info.use_unit
                    .use_unit_decimal = info.use_unit_decimal
                End If
            End With
        Next

        orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(order_num)
        prodItems = OrderFactory.GetProdOrderItems(order_num)
        If orderHeader IsNot Nothing Then
            Dim cust_id As String = orderHeader.cust_id
            CurrentCustomer.instance.LoadCustomerInfo(cust_id)
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Try
            BeginInvoke(Sub()

                            If orderHeader Is Nothing Then
                                Factory.ShowBalloonTip("載入訂單資料失敗", "載入訂單資料失敗")
                                Exit Sub
                            End If

                            If orderHeader.is_closed OrElse orderHeader.is_approved Then
                                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = False
                                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
                            Else
                                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = True
                                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = True
                                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = True
                            End If

                            Me.Text = String.Format("訂單 [{0}] - {1}", orderHeader.order_num, "檢視訂單")



                            currentTreatMode = enuTreatMode.Confirm
                            'Return Me.ShowDialog(My.Forms.main)

                            Dim uc As New ucTreatAgreement
                            uc.Name = "ucAgreement"
                            AddHandler uc.OnConfirm, AddressOf OnConfirmCompleted
                            AddHandler uc.OnUpdateOrderCompleted, AddressOf OnUpdateOrderCompleted

                            pnlContent.Controls.Clear()
                            pnlContent.Controls.Add(uc)
                            pnlContent.ScrollControlIntoView(uc)

                            Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                            If lblTitle IsNot Nothing Then
                                lblTitle.Text = String.Format("訂單編號 [{0}]", orderHeader.order_num)
                            End If

                            If OrderHeader IsNot Nothing AndAlso
                            OrderHeader.is_transferred.HasValue AndAlso OrderHeader.is_transferred.Value AndAlso
                            Not String.IsNullOrEmpty(OrderHeader.TransferFromOrderNum) Then
                                'If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                                '    UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = False
                                '    UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                                '    UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
                                'End If

                                'UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                                'UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
                                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = False
                            End If
                            pb.Hide()
                        End Sub)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDelete.DoWork
        e.Result = OrderFactory.UpdateOrder(orderHeader)
    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            orderHeader = Nothing
                            orderPayments = Nothing
                            orderItems = Nothing
                            prodItems = Nothing
                            If orderHeader IsNot Nothing Then
                                Factory.ShowBalloonTip(String.Format("訂單[{0}]已刪除", orderHeader.order_num))
                            Else
                                Factory.ShowBalloonTip("訂單已刪除")
                            End If

                            DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            Factory.ShowBalloonTip(rs.message, "失敗")
                        End If
                    End Sub)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs As New ReturnStatus
        Try
            childControl.UpdateOrder()
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(String.Format("訂單 [{0}] 已更新", orderHeader.order_num))
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)

    End Sub
End Class