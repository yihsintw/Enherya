Imports BeautyDAL
Imports BeautyBase

Public Class frmOrderViewer
    Dim mainFormName As String = "修改訂單"
    Enum enuTreatMode
        ModifyOrder
        Confirm
    End Enum

    Public Property CurrentTreatMode As enuTreatMode = enuTreatMode.Confirm

    Private Sub frmTreatSuggest_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        bwDelete.Dispose()
        bwDelete = Nothing
        bwLoad.Dispose()
        bwLoad = Nothing
        orderHeader = Nothing
        orderItems = Nothing
        orderPayments = Nothing
        prodItems = Nothing
        pb.Hide()
    End Sub

    Private Sub frmTreatAgreement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        UpdateToolbarMenuItemsDisplay()
    End Sub

    'Sub New()
    '    ' This call is required by the Windows Form Designer.
    '    InitializeComponent()

    '    ' Add any initialization after the InitializeComponent() call.
    'End Sub
    Sub New(mode As Factory.enuFormMode)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        OrderFactory.CurrentFormMode = mode
        UpdateToolbarMenuItemsDisplay()
    End Sub


    Sub UpdateToolbarMenuItemsDisplay()
        Select Case CurrentFormMode
            Case Factory.enuFormMode.Display
                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuClose").SharedProps.Visible = True
            Case Else
                Select Case CurrentTreatMode
                    Case enuTreatMode.ModifyOrder
                        UltraToolbarsManager1.Tools("mnuModify").SharedProps.Caption = "回檢視內容"
                        UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                        UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False
                        UltraToolbarsManager1.Tools("mnuClose").SharedProps.Visible = False
                    Case enuTreatMode.Confirm
                        UltraToolbarsManager1.Tools("mnuModify").SharedProps.Caption = "修改明細"
                        UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = True
                        UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = True
                        UltraToolbarsManager1.Tools("mnuClose").SharedProps.Visible = True
                End Select
        End Select
    End Sub

    Public Sub ShowOrderInfo(ByVal order_num As String)
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(order_num)
        End If
    End Sub

    Sub OnConfirmCompleted(ByVal ordno As String)
        'Factory.ShowBalloonTip(String.Format("訂單 [{0}] 已更新", ordno))
        RaiseEvent OnUpdateCompleted(Me, ordno)
    End Sub

    Delegate Sub deleUpdateCompledted(ByVal sender As Object, ByVal order_num As String)
    Event OnUpdateCompleted As deleUpdateCompledted

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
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
                    If Not bwDelete.IsBusy Then
                        pb.ShowLoadingBar("刪除訂單中...")
                        bwDelete.RunWorkerAsync()
                    End If
                End If
            Case "mnuPrint"
                If Not String.IsNullOrEmpty(orderHeader.order_num) Then
                    Dim ord_no As String = orderHeader.order_num
                    Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                    frm.ShowDialog(My.Forms.main)
                End If
        End Select
    End Sub

    Delegate Sub UpdateCompleted()


    Public Sub ShowUserControl(ByVal mode As enuTreatMode)
        UpdateToolbarMenuItemsDisplay()

        Select Case mode
            Case enuTreatMode.ModifyOrder
                Dim uc As New ucTreatmentSuggest
                uc.Name = "ucSuggest"
                pnlContent.Controls.Clear()
                'uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                If lblTitle IsNot Nothing Then
                    lblTitle.Text = String.Format("訂單編號 [{0}]", OrderHeader.order_num)
                    pnlContent.ScrollControlIntoView(uc)
                End If
            Case enuTreatMode.Confirm
                Dim uc As New ucTreatAgreement
                uc.Name = "ucAgreement"
                AddHandler uc.OnConfirm, AddressOf OnConfirmCompleted
                'Me.Text = String.Format("{0} - {1}", mainFormName, uc.Tag)
                pnlContent.Controls.Clear()
                'uc.Dock = DockStyle.Fill
                pnlContent.Controls.Add(uc)
                Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                If lblTitle IsNot Nothing Then
                    lblTitle.Text = String.Format("訂單編號 [{0}]", OrderHeader.order_num)
                    pnlContent.ScrollControlIntoView(uc)
                End If
        End Select
        If Not BeautyBase.CurrentCustomer.instance.HasCustomerInfo Then
            BeautyBase.Factory.ShowBalloonTip("尚未載入目前顧客資訊")
            Exit Sub
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim order_num As String = e.Argument
        orderHeader = OrderFactory.GetOrderByOrderNum(order_num)
        orderItems = OrderFactory.GetOrderItemsByOrderPkey(orderHeader.pkey)
        orderPayments = OrderFactory.GetOrderPaymentsByOrderNum(order_num)
        prodItems = OrderFactory.GetProdOrderItems(order_num)
        If orderHeader IsNot Nothing Then
            Dim cust_id As String = orderHeader.cust_id
            CurrentCustomer.instance.LoadCustomerInfo(cust_id)
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                        If orderHeader Is Nothing Then
                            Factory.ShowBalloonTip("載入訂單資料失敗", "載入訂單資料失敗")
                            Exit Sub
                        End If

                        UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = False
                        UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                        UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Visible = False

                        Dim uc As New ucTreatAgreement ' ucOrderViewer
                        uc.Name = "ucTreatAgreement"
                        Me.Text = String.Format("訂單 [{0}] - {1}", orderHeader.order_num, "檢視訂單")
                        pnlContent.Controls.Clear()
                        'uc.Dock = DockStyle.Fill
                        pnlContent.Controls.Add(uc)
                        Dim lblTitle As Infragistics.Win.Misc.UltraLabel = uc.Controls.Find("lblTitle", True)(0)
                        If lblTitle IsNot Nothing Then
                            lblTitle.Text = String.Format("訂單編號 [{0}]", orderHeader.order_num)
                            pnlContent.ScrollControlIntoView(uc)
                        End If
                        'Return Me.ShowDialog(My.Forms.main)
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDelete.DoWork
        e.Result = OrderFactory.UpdateOrder(orderHeader)
    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "訂單刪除失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub FrmOrderViewer_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class