Imports BeautyBase
Imports BeautyDAL
Namespace Selectors

    Public Class frmSelectOrders
        Enum enuFormMode
            SelectMode
            ModifyMode
        End Enum

        Private _FormMode As enuFormMode = enuFormMode.SelectMode
        Public Property FormMode() As enuFormMode
            Get
                Return _FormMode
            End Get
            Set(ByVal value As enuFormMode)
                _FormMode = value
            End Set
        End Property

        Private _doubleClickOrderDisable As Boolean = False
        Public Property doubleClickOrderDisable() As Boolean
            Get
                Return _doubleClickOrderDisable
            End Get
            Set(ByVal value As Boolean)
                _doubleClickOrderDisable = value
            End Set
        End Property

        Private _returnOrder As ord010
        Public Property returnOrder() As ord010
            Get
                Return _returnOrder
            End Get
            Set(ByVal value As ord010)
                _returnOrder = value
            End Set
        End Property

        Private _returnOrderItem As ord010_item
        Public Property returnOrderItem() As ord010_item
            Get
                Return _returnOrderItem
            End Get
            Set(ByVal value As ord010_item)
                _returnOrderItem = value
            End Set
        End Property

        Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key
                Case "mnuClose"
                    DialogResult = Windows.Forms.DialogResult.Cancel
            End Select
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Private Sub frmSelectOrders_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
            bwLoad = Nothing
            pb.Hide()
            pb = Nothing
        End Sub

        Private Sub frmSelectOrders_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            InitLoad()
        End Sub

        Sub InitLoad()
            dtpStartDate.Value = Nothing
            dtpEndDate.Value = Nothing
            cbxOrdStatus.Value = "U"
            cbxConfirmStatus.Value = "U"
        End Sub

        Dim order_num As String = "", cust_name As String = "", cust_id As String = ""
        Dim start_date As String, end_date As String
        Dim ordStatus As String
        Dim confirmStatus As String
        Dim pb As frmLoadingData = My.Forms.frmLoadingData
        Public Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

            order_num = txtOrderNum.Text & ""
            cust_name = txtCustName.Text & ""
            cust_id = txtCustID.Text & ""

            If dtpStartDate.Value Is Nothing Then
                start_date = String.Empty
            Else
                start_date = dtpStartDate.Value
            End If
            If dtpEndDate.Value Is Nothing Then
                end_date = String.Empty
            Else
                end_date = dtpEndDate.Value
            End If

            ordStatus = cbxOrdStatus.Value
            confirmStatus = cbxConfirmStatus.Value

            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar(LangTo("載入中"))
                bwLoad.RunWorkerAsync()
            End If
        End Sub

        Private Sub btnClearAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearAll.Click
            txtOrderNum.Text = String.Empty
            txtCustID.Text = String.Empty
            txtCustName.Text = String.Empty
            dtpStartDate.Value = Nothing
            dtpEndDate.Value = Nothing
            cbxConfirmStatus.Value = "U"
            cbxOrdStatus.Value = "U"
        End Sub

        Private Sub grdResult_BeforeRowExpanded(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles grdResult.BeforeRowExpanded
            Dim pkey_ord As Guid = CType(e.Row.Tag, ord010).pkey
            Dim qry = OrderFactory.GetOrderItemsByOrderPkey(pkey_ord)
            Dim lst = qry.Where(Function(p) Not p.parent_ckey.HasValue).ToList()
            dsOrder.Rows(e.Row.Index).GetChildRows("order_item").SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim dr = e.Row.ChildBands("order_item").Rows(i)
                dr.Tag = lst(i)
                dr.Cells("sale_method").Value = lst(i).sale_method
                dr.Cells("pkey").Value = lst(i).pkey
                dr.Cells("heal_detail_no").Value = lst(i).heal_detail_no
                dr.Cells("full_name").Value = lst(i).detail_full_name
                dr.Update()
                If lst(i).ckey.HasValue Then
                    dr.Appearance.BackColor = GetCombinedTherapyColor()
                Else
                    dr.Appearance.BackColor = Color.Transparent
                End If
            Next
        End Sub

        Private Sub grdResult_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
            Select Case FormMode
                Case enuFormMode.ModifyMode
                    Select Case e.Row.Band.Key
                        Case "Band 0"
                            returnOrder = e.Row.Tag
                            If returnOrder.is_closed Then
                                Factory.ShowBalloonTip("訂單已經結案" & vbCrLf & "不可修改")
                                Exit Sub
                            ElseIf returnOrder.is_approved Then
                                Factory.ShowBalloonTip("訂單已經審核" & vbCrLf & "不可修改")
                                Exit Sub
                            Else
                                DialogResult = Windows.Forms.DialogResult.OK
                            End If
                        Case "order_item"
                    End Select
                Case enuFormMode.SelectMode
                    Select Case e.Row.Band.Key
                        Case "Band 0"
                            returnOrder = e.Row.Tag
                            If doubleClickOrderDisable Then
                                Factory.ShowBalloonTip("必須選擇療程項目")
                                Exit Sub
                            Else
                                DialogResult = Windows.Forms.DialogResult.OK
                            End If
                        Case "order_item"
                            returnOrder = e.Row.ParentRow.Tag
                            returnOrderItem = e.Row.Tag
                            DialogResult = Windows.Forms.DialogResult.OK
                    End Select
            End Select
        End Sub

        Public Function ShowOrderByCustomer(ByVal cust_id As String) As DialogResult
            txtCustID.Text = cust_id
            txtCustID.ReadOnly = True
            txtCustName.ReadOnly = True
            doubleClickOrderDisable = True
            btnFind.PerformClick()
            Return Me.ShowDialog()
        End Function

        Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
            e.Result = OrderFactory.GetOrders(order_num, cust_id, cust_name, start_date, end_date, ordStatus, confirmStatus)
            
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            Dim lst As List(Of ord010) = e.Result
                            lblCount.Text = String.Format(" (共 {0} 筆訂單)", lst.Count)
                            pb.Hide()
                            If lst.Count = 0 Then
                                Factory.ShowBalloonTip("依所輸入條件值,查無任何訂單")
                                dsOrder.Rows.Clear()
                                Exit Sub
                            End If

                            If lst.Count = 1 Then
                                returnOrder = lst(0)
                                DialogResult = Windows.Forms.DialogResult.OK
                                Exit Sub
                            End If

                            dsOrder.Rows.Clear()
                            dsOrder.Rows.SetCount(lst.Count)
                            For i As Integer = 0 To lst.Count - 1
                                Dim dr = grdResult.Rows(i)
                                dr.Tag = lst(i)
                                dr.Cells("pkey").Value = lst(i).pkey
                                dr.Cells("order_num").Value = lst(i).order_num
                                dr.Cells("cust_id").Value = lst(i).cust_id
                                dr.Cells("cust_name").Value = lst(i).cust_name
                                dr.Cells("create_date").Value = lst(i).create_date.ToString("yyyy年MM月dd日")
                                dr.Cells("is_approved").Value = lst(i).is_approved
                                If lst(i).is_closed.HasValue Then
                                    dr.Cells("is_closed").Value = lst(i).is_closed
                                End If
                                dr.Update()
                            Next
                        End Sub)
        End Sub
    End Class
End Namespace