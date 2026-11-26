Imports System.ComponentModel

Public Class frm白單收據維護
    Dim IsDataDirty As Boolean = False

    Enum enuFormType
        SHEET
        RECEIPT
    End Enum
    Private _form_type As enuFormType
    Public Property FormType() As enuFormType
        Get
            Return _form_type
        End Get
        Set(ByVal value As enuFormType)
            _form_type = value
        End Set
    End Property

    Private _ReceiptList As List(Of ord_receipt_log)
    Public Property ReceiptList() As List(Of ord_receipt_log)
        Get
            Return _ReceiptList
        End Get
        Set(ByVal value As List(Of ord_receipt_log))
            _ReceiptList = value
        End Set
    End Property

    Sub New(form_type As enuFormType)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FormType = form_type
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData()

    Private Sub frm白單收據維護_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If IsDataDirty Then
            If MessageBox.Show("目前有資料更動" & vbCrLf & "放棄已變更的資料並離開此畫面?", "系統警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub
    Private Sub frm白單收據維護_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = String.Format("領取{0} 記錄清單", FormType.ToString())
        lblTitle.Text = String.Format("領取{0} 記錄清單", FormType.ToString())
        Select Case FormType
            Case enuFormType.SHEET

            Case enuFormType.RECEIPT

        End Select

        If Not bwLoading.IsBusy Then
            pb.ShowLoadingBar()
            bwLoading.RunWorkerAsync()
        End If
        UltraToolbarsManager1.Tools("SaveAndClose").SharedProps.Enabled = False
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "SaveAndClose"
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存變更 ...")
                    bwUpdate.RunWorkerAsync()
                End If
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub bwLoading_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoading.DoWork
        ReceiptList = OrderFactory.GetOrderReceiptLogs(FormType.ToString())
        For Each item In ReceiptList
            AddHandler item.PropertyChanged, AddressOf OnPropertyChanged
        Next
    End Sub

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        If CType(sender, ord_receipt_log).record_state = enuRecordState.None Then
            CType(sender, ord_receipt_log).record_state = enuRecordState.Modified
        End If
        UltraToolbarsManager1.Tools("SaveAndClose").SharedProps.Enabled = True
        isdataDirty = True
    End Sub
    Private Sub bwLoading_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoading.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           LoadGrid()
                           txtOrderNum.Focus()
                       End Sub)
    End Sub

    Private Sub btnAddOrderNum_Click(sender As Object, e As EventArgs) Handles btnAddOrderNum.Click
        Dim order_num As String = txtOrderNum.Text
        If String.IsNullOrEmpty(order_num) Then
            MessageBox.Show("訂單編號不可空白", "系統提示", MessageBoxButtons.OK)
            txtOrderNum.Focus()
            Exit Sub
        End If

        Dim lst = OrderFactory.GetOrdersByOrderNum(order_num)
        If lst.Count = 0 Then
            MessageBox.Show("訂單編號不存在", "系統提示", MessageBoxButtons.OK)
            txtOrderNum.SelectAll()
            Exit Sub
        End If

        Dim ord As ord010 = Nothing
        If lst.Count = 1 Then
            ord = lst(0)
        Else
            Dim frm = New Selectors.frmSelectOrders()
            frm.txtOrderNum.Text = order_num
            frm.btnFind_Click(frm.btnFind, Nothing)
            frm.FormMode = Selectors.frmSelectOrders.enuFormMode.SelectMode
            If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
                ord = frm.returnOrder
            Else
                Exit Sub
            End If
        End If

        order_num = ord.order_num
        If ReceiptList.Where(Function(p) p.order_num = order_num AndAlso p.record_state <> enuRecordState.Deleted).Any Then
            MessageBox.Show("訂單編號已經存在", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim newReceipt As New ord_receipt_log
        ReceiptList.Add(newReceipt)
        newReceipt.pkey = Guid.NewGuid
        newReceipt.order_num = ord.order_num
        newReceipt.order_date = ord.create_date
        newReceipt.cust_name = ord.cust_name
        newReceipt.create_date = DateTime.Now
        newReceipt.create_user = CurrentUser.instance.LoginInfo.emp_name
        newReceipt.log_type = FormType.ToString()
        newReceipt.record_state = enuRecordState.Inserted
        AddHandler newReceipt.PropertyChanged, AddressOf OnPropertyChanged

        UltraToolbarsManager1.Tools("SaveAndClose").SharedProps.Enabled = True
        IsDataDirty = True

        LoadGrid()
        txtOrderNum.Text = String.Empty
        txtOrderNum.Focus()
    End Sub

    Sub LoadGrid()
        dsOrders.Rows.Clear()
        Dim lst = ReceiptList.Where(Function(p) p.record_state <> enuRecordState.Deleted).OrderBy(Function(p) p.order_num).ToList()
        dsOrders.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdReceipts.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)
            Dim dc As ord_receipt_log = lst(i)
            With dc
                dr.SetCellValue("order_num", .order_num)
                dr.SetCellValue("cust_name", .cust_name)
                dr.SetCellValue("order_date", .order_date.ToString("yyyy年MM月dd日"))
                dr.SetCellValue("create_date", .create_date.ToString("yyyy年MM月dd日"))
            End With
            gr.Update()
        Next
        If lst.Count > 0 Then
            grdReceipts.Rows(0).Selected = True
        End If
    End Sub

    Private Sub frm白單收據維護_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter

        End Select
    End Sub

    Private Sub txtOrderNum_KeyDown(sender As Object, e As KeyEventArgs) Handles txtOrderNum.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnAddOrderNum_Click(btnAddOrderNum, Nothing)
        End Select
    End Sub

    Private Sub frm白單收據維護_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        
    End Sub

    Private Sub grdReceipts_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdReceipts.AfterRowsDeleted
        LoadGrid()
    End Sub

    Private Sub grdReceipts_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdReceipts.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show("確定移除選定的訂單編號?", "刪除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
            Exit Sub
        End If
        For Each item As UltraGridRow In e.Rows
            CType(item.Tag, ord_receipt_log).record_state = enuRecordState.Deleted
        Next
        IsDataDirty = True
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If grdReceipts.Selected.Rows.Count > 0 Then
            grdReceipts.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = OrderFactory.UpdateOrderReceiptLogs(ReceiptList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            IsDataDirty = False
                            Factory.ShowBalloonTip("儲存成功")
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdReceipts_Paint(sender As Object, e As PaintEventArgs) Handles grdReceipts.Paint
        If grdReceipts.Selected.Rows.Count > 0 Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If

        If IsDataDirty Then
            UltraToolbarsManager1.Tools("SaveAndClose").SharedProps.Enabled = True
        End If
    End Sub
End Class