Public Class frm修改療程組合

    Enum enuFormMode
        ViewMode
        EditMode
    End Enum

    Public FormMode As enuFormMode = enuFormMode.EditMode

    Private _record_count As Integer
    Public Property record_count() As Integer
        Get
            Return _record_count
        End Get
        Set(ByVal value As Integer)
            _record_count = value
        End Set
    End Property

    Private _record_id As Integer
    Public Property record_id() As Integer
        Get
            Return _record_id
        End Get
        Set(ByVal value As Integer)
            _record_id = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData()
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "儲存變更"
                grdItems.PerformAction(UltraGridAction.ExitEditMode)
                Dim lst As New List(Of ord010_item)
                For Each item In grdItems.Rows
                    Dim bolVal As Boolean = False
                    If item.Cells("is_checked").Value Is DBNull.Value Then
                        Continue For
                    End If
                    If Boolean.TryParse(item.Cells("is_checked").Value, bolVal) Then
                        If bolVal Then
                            lst.Add(item.Tag)
                        End If
                    End If
                Next
                Dim msg As String = ""
                If lst.Count > 1 Then
                    Dim masterNames = lst.Select(Function(p) p.master_name).Distinct().ToList()
                    If masterNames.Count > 1 Then
                        msg = LangTo("所有要組合的療程項目" & vbCrLf & "必須屬於同一類型療程分類" & vbCrLf)
                        For Each item In masterNames
                            msg &= vbCrLf & item
                        Next
                        MessageBox.Show(msg, LangTo("系統提示"), MessageBoxButtons.OK)
                        Exit Sub
                    End If
                End If
                Dim unit_count = lst.Select(Function(p) p.use_unit).ToList().Distinct().Count
                Dim qty_count = lst.Select(Function(p) p.available_use_qty).ToList().Distinct().Count
                If unit_count > 1 OrElse qty_count > 1 Then
                    msg = LangTo("所有要組合的療程項目" & vbCrLf & "消耗單位和可消耗數量必須相互一致")
                    MessageBox.Show(msg, LangTo("系統提示"), MessageBoxButtons.OK)
                    Exit Sub
                End If
                If Not grdItems.Rows.Where(Function(p) p.Cells("is_checked").Hidden = False AndAlso p.Cells("is_checked").Value).Any Then
                    If record_count > 0 Then
                        msg = "目前己有療程記錄" & vbCrLf & "不允許取消所有勾選的療程項目" & vbCrLf & "(至少勾選一項)"
                        MessageBox.Show(msg, LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    Else
                        msg = "目前沒有勾選任何療程項目" & vbCrLf & String.Format("療程記錄表(ID:{0})將被移除", record_id) & vbCrLf & vbCrLf & "確定繼續?"
                        If MessageBox.Show(msg, LangTo("系統警告"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                            Exit Sub
                        End If
                    End If
                End If
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar(LangTo("儲存變更中"))
                    bwUpdate.RunWorkerAsync(lst)
                End If
        End Select
    End Sub

    Private Sub frm新增療程組合_Load(sender As Object, e As EventArgs) Handles Me.Load
        Select Case FormMode
            Case enuFormMode.ViewMode
                Me.Text = "療程組合明細"
                lblTitle.Text = Me.Text
                UltraToolbarsManager1.Tools("儲存變更").SharedProps.Visible = False
                'grdItems.Rows.Band.Columns("is_checked").Hidden = True
        End Select
        LoadItems()
    End Sub

    Sub LoadItems()
        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(orderItems.Count)
        For i As Integer = 0 To orderItems.Count - 1
            Dim gr = grdItems.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As ord010_item = orderItems(i)
            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("heal_detail_no", .heal_detail_no)
                dr.SetCellValue("detail_name", .detail_full_name)
                dr.SetCellValue("unit", .unit)
                dr.SetCellValue("record_item_id", .record_id)
                If .line_item.HasValue Then
                    dr.SetCellValue("line_item", .line_item)
                End If
                If .parent_line_item.HasValue Then
                    dr.SetCellValue("parent_line_item", .parent_line_item)
                    gr.Cells("parent_line_item").Appearance.BackColor = Color.FromArgb(255, 255, 224, 224)
                End If

                If .sale_type_name = "活動套組" _
                AndAlso Not .parent_pkey.HasValue Then
                    gr.Cells("is_checked").Hidden = True
                    gr.Appearance.BackColor = Color.FromArgb(255, 224, 255, 224)
                Else
                    dr.SetCellValue("qty", .qty)
                    If .parent_pkey.HasValue Then
                        Dim parent_pkey = .parent_pkey.Value
                        Dim parent_item = orderItems.Where(Function(p) p.pkey = parent_pkey).FirstOrDefault
                        If parent_item IsNot Nothing Then
                            Dim sale_price = parent_item.sale_price
                            Dim shared_payment = parent_item.shared_payment
                            If sale_price <> shared_payment Then
                                'gr.Cells("is_checked").Activation = Activation.NoEdit
                                gr.Cells("is_checked").Appearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                                gr.Cells("is_checked").ToolTipText = "收款分配尚未收足額(應收金額<>收款分配)"
                            End If
                        End If
                    End If
                    If .record_id.HasValue Then
                        If .record_id.Value = record_id Then
                            gr.Cells("is_checked").Hidden = False
                            gr.Cells("is_checked").Value = True
                        Else
                            gr.Cells("is_checked").Hidden = True
                            gr.Cells("is_checked").Value = False
                        End If
                    Else
                        If .available_use_qty = 0 Then
                            gr.Cells("is_checked").Hidden = False
                            gr.Cells("is_checked").Value = False
                            gr.Cells("is_checked").Activation = Activation.Disabled
                            gr.Cells("is_checked").ToolTipText = "收款分配尚未收足額(應收金額<>收款分配)"
                        Else
                            gr.Cells("is_checked").Hidden = False
                            gr.Cells("is_checked").Value = False
                        End If
                    End If

                    If FormMode = enuFormMode.ViewMode Then
                        gr.Cells("is_checked").Activation = Activation.NoEdit
                    End If

                    If Not .use_qty.HasValue Then
                        .use_qty = 1
                    End If
                    Dim total_use_qty = .qty * .use_qty
                    Dim available_qty = .available_use_qty
                    Dim balance = .therapy_balance
                    dr.SetCellValue("use_qty", available_qty)
                    dr.SetCellValue("balance", balance)
                    dr.SetCellValue("use_unit", .use_unit)
                End If
            End With
        Next
    End Sub

    Private Sub grdItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "is_checked"
                Dim dc As ord010_item = e.Cell.Row.Tag
                UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
        End Select
    End Sub

    Private Sub grdItems_CellChange(sender As Object, e As CellEventArgs) Handles grdItems.CellChange
        Select Case e.Cell.Column.Key
            Case "is_checked"
                grdItems.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim lst As List(Of ord010_item) = e.Argument
        Dim rs = OrderFactory.療程記錄_修改組合(record_id, lst)
        If rs.IsSuccess Then
            Dim record_id = rs.Tag
            For Each item In lst
                item.record_id = record_id
            Next
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()

                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("儲存失敗"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub frm修改療程組合_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = Windows.Forms.DialogResult.OK
                Me.Close()
        End Select
    End Sub
End Class