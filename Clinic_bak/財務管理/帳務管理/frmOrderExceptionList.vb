Public Class frmOrderExceptionList
    Private _FilterName As OrderFilter_Name
    Public Property FilterName() As OrderFilter_Name
        Get
            Return _FilterName
        End Get
        Set(ByVal value As OrderFilter_Name)
            _FilterName = value
        End Set
    End Property

    'Sub New(fn As OrderFilter_Name)
    '    InitializeComponent()
    '    FilterName = fn
    'End Sub

    Sub New(fn As OrderFilter_Name, lst As List(Of sp_OrderFilter_DisplayResult))
        InitializeComponent()
        FilterName = fn
        If lst IsNot Nothing Then
            DisplayList = lst
            pnlDisplay.Visible = True
            Me.Width = 1240
        Else
            pnlDisplay.Visible = False
            Me.Width = 1230 - 560
        End If

    End Sub

    Private _ExceptionList As List(Of OrderFilter_Exception) = New List(Of OrderFilter_Exception)
    Public Property ExceptionList() As List(Of OrderFilter_Exception)
        Get
            Return _ExceptionList
        End Get
        Set(ByVal value As List(Of OrderFilter_Exception))
            _ExceptionList = value
        End Set
    End Property


    Private _DisplayList As List(Of sp_OrderFilter_DisplayResult)
    Public Property DisplayList() As List(Of sp_OrderFilter_DisplayResult)
        Get
            Return _DisplayList
        End Get
        Set(ByVal value As List(Of sp_OrderFilter_DisplayResult))
            _DisplayList = value
        End Set
    End Property

    Private Sub frmOrderExceptionList_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If IsDataDirty = True Then
            If MessageBox.Show(LangTo("碓定放業已變更的設定?"), LangTo("系統警告"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        pb.Hide()
        bwLoad = Nothing
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmOrderExceptionList_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DisplayList IsNot Nothing Then
            LoadDisplayResult()
        End If
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar(LangTo("載入中..."))
            bwLoad.RunWorkerAsync()
        End If
        UltraToolbarsManager1.Tools("Save").SharedProps.Enabled = False
    End Sub
    Dim IsDataDirty As Boolean = False

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim FilterNameID = FilterName.FilterNameID
        ExceptionList = OrderFilterFactory.instance.getExceptionList(FilterNameID)
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "Close"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "Save"
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar(LangTo("儲存設定中..."))
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadExceptionList()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadExceptionList()
        Dim lst = ExceptionList.OrderBy(Function(p) p.order_num)

        dsException.Rows.Clear()
        dsException.Rows.SetCount(lst.Count)
        For i As Integer = 0 To ExceptionList.Count - 1
            Dim gr = grdExceptionList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As OrderFilter_Exception = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("order_num", dc.order_num)
            dr.SetCellValue("cust_name", dc.cust_name)
            dr.SetCellValue("sale_price", dc.sale_price)
            dr.SetCellValue("payment", dc.payment)
            'dr.SetCellValue("create_user", dc.create_user)
            dr.SetCellValue("order_date", dc.order_date.ToString("yyyy年MM月dd日"))

            gr.Update()
        Next
        grdExceptionList.ActiveRow = Nothing
    End Sub

    Sub LoadDisplayResult()
        If DisplayList IsNot Nothing Then
            Dim lst As List(Of sp_OrderFilter_DisplayResult) = DisplayList
            
            dsDisplay.Rows.Clear()
            dsDisplay.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim gr = grdDisplay.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                Dim dc As sp_OrderFilter_DisplayResult = lst(i)
                gr.Tag = dc
                dr.Tag = dc
                With dr
                    .SetCellValue("order_date", dc.order_date.Value.ToString("yyyy年MM月dd日"))
                    .SetCellValue("order_num", dc.order_num)
                    .SetCellValue("IsChecked", dc.IsChecked)
                    .SetCellValue("cust_name", dc.cust_name)
                    .SetCellValue("sale_price", dc.sale_price)
                    .SetCellValue("payment", dc.payment)
                    .SetCellValue("comment", dc.comment)

                    .SetCellValue("cash", dc.cash)
                    .SetCellValue("checks", dc.checks)
                    .SetCellValue("credit", dc.credit)
                    .SetCellValue("remit", dc.remit)
                    .SetCellValue("refund", dc.refund)
                    .SetCellValue("handsheet", dc.handsheet)
                    .SetCellValue("third", dc.third)
                End With
                gr.Update()
            Next
        End If
    End Sub

    Private Sub grdDisplay_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdDisplay.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                Dim dc As sp_OrderFilter_DisplayResult = e.Cell.Row.Tag
                dc.IsChecked = e.Cell.Value
        End Select
    End Sub

    Private Sub grdDisplay_CellChange(sender As Object, e As CellEventArgs) Handles grdDisplay.CellChange
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                grdDisplay.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub btnAddSelectedToException_Click(sender As Object, e As EventArgs) Handles btnAddSelectedToException.Click
        Dim lst = DisplayList.Where(Function(p) p.IsChecked).ToList()
        If lst.Count = 0 Then
            MessageBox.Show(LangTo("必須至少先選取一筆訂單"), LangTo("系統提示"), MessageBoxButtons.OK)
            Exit Sub
        End If

        For Each item In lst
            Dim order_num As String = item.order_num
            If ExceptionList.Where(Function(p) p.order_num = order_num).Any Then
                Continue For
            End If

            Dim newItem As New OrderFilter_Exception
            newItem.ExceptionID = Guid.NewGuid
            newItem.FilterNameID = FilterName.FilterNameID
            newItem.order_num = order_num
            newItem.order_date = item.order_date
            newItem.cust_name = item.cust_name
            newItem.sale_price = item.sale_price
            newItem.payment = item.payment
            ExceptionList.Add(newItem)
        Next
        UltraToolbarsManager1.Tools("Save").SharedProps.Enabled = True
        IsDataDirty = True

        LoadExceptionList()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim frm As New Selectors.frmSelectOrders()
        frm.FormMode = Selectors.frmSelectOrders.enuFormMode.SelectMode
        If ExceptionList Is Nothing Then
            ExceptionList = New List(Of OrderFilter_Exception)
        End If
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim ord = frm.returnOrder
            Dim order_num = ord.order_num
            If ExceptionList.Where(Function(p) p.order_num = order_num).Any Then
                MessageBox.Show(LangTo("訂單編號已經存在"), LangTo("系統警告"), MessageBoxButtons.OK)
                Exit Sub
            End If
            Dim newItem As New OrderFilter_Exception
            newItem.ExceptionID = Guid.NewGuid
            newItem.FilterNameID = FilterName.FilterNameID
            newItem.order_num = ord.order_num
            newItem.cust_name = ord.cust_name
            newItem.sale_price = ord.payable_amount
            newItem.payment = ord.payment
            newItem.create_user = ord.create_name
            newItem.order_date = ord.create_date
            ExceptionList.Add(newItem)

            UltraToolbarsManager1.Tools("Save").SharedProps.Enabled = True
            IsDataDirty = True
            LoadExceptionList()
        End If
    End Sub

    Private Sub grdExceptionList_Paint(sender As Object, e As PaintEventArgs) Handles grdExceptionList.Paint
        If grdExceptionList.Selected.Rows.Count > 0 Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If grdExceptionList.Selected.Rows.Count > 0 Then
            Dim lst = grdExceptionList.Selected.Rows
            For i As Integer = lst.Count - 1 To 0 Step -1
                Dim dc As OrderFilter_Exception = lst(i).Tag
                ExceptionList.Remove(dc)
                lst(i).Delete(False)
            Next
            IsDataDirty = True
            UltraToolbarsManager1.Tools("Save").SharedProps.Enabled = True
        End If
    End Sub

    Private Sub grdDisplay_Paint(sender As Object, e As PaintEventArgs) Handles grdDisplay.Paint
        If DisplayList.Where(Function(p) p.IsChecked).Any Then
            btnAddSelectedToException.Enabled = True
        Else
            btnAddSelectedToException.Enabled = False
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = OrderFilterFactory.instance.UpdateOrderFilterException(FilterName.FilterNameID, ExceptionList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("儲存訂單例外清單設定成功"))
                            IsDataDirty = False
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("儲存夫敗"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class