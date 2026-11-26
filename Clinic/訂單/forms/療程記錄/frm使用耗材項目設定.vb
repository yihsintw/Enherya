Public Class frm使用耗材項目設定

    Enum enuFormMode
        ViewMode
        EditMode
    End Enum

    Public FormMode As enuFormMode = enuFormMode.EditMode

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
            Case "新增服務項目"
                Dim newItem As New prod_record
                Prod_Records.Add(newItem)
                newItem.pkey = Guid.NewGuid
                newItem.RecordState = BaseBeauty.enuRecordState.Inserted

                Dim gr = grdItems.Rows.Band.AddNew
                gr.Tag = newItem
                Dim dr As UltraDataRow = gr.ListObject
                dr.Tag = newItem
                gr.Activated = True
                gr.Cells(0).Activated = True
                grdItems.PerformAction(UltraGridAction.EnterEditMode)

            Case "移除服務項目"
                If grdItems.ActiveRow IsNot Nothing Then
                    grdItems.ActiveRow.Delete(False)
                End If
            Case "關閉"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "儲存變更"
                grdItems.PerformAction(UltraGridAction.ExitEditMode)
                Dim msg As String = ""
                For Each gr In grdItems.Rows
                    Dim dc As prod_record = gr.Tag
                    If String.IsNullOrEmpty(dc.prod_name) Then
                        msg = LangTo("耗材項目名稱不可空白")
                        MessageBox.Show(msg, LangTo("系統警告"), MessageBoxButtons.OK)
                        gr.Activated = True
                        gr.Cells("prod_name").Activated = True
                        grdItems.PerformAction(UltraGridAction.EnterEditMode)
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(dc.prod_unit) Then
                        msg = LangTo("耗材單位必須填寫")
                        MessageBox.Show(msg, LangTo("系統警告"), MessageBoxButtons.OK)
                        gr.Activated = True
                        gr.Cells("prod_unit").Activated = True
                        grdItems.PerformAction(UltraGridAction.EnterEditMode)
                        Exit Sub
                    ElseIf Not (dc.unit_price.HasValue AndAlso dc.unit_price.Value > 0) Then
                        msg = LangTo("耗材單位工獎必須填寫" & vbCrLf & "且不得為 0")
                        MessageBox.Show(msg, LangTo("系統警告"), MessageBoxButtons.OK)
                        gr.Activated = True
                        gr.Cells("unit_price").Activated = True
                        grdItems.PerformAction(UltraGridAction.EnterEditMode)
                        Exit Sub
                    End If
                Next

                For Each item In Prod_Records
                    Dim prod_name = Trim(item.prod_name & "").ToUpper()
                    Dim prod_unit = Trim(item.prod_unit & "").ToUpper()
                    Dim prod_spec = Trim(item.prod_spec & "").ToUpper()
                    If Prod_Records.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted _
                                           AndAlso Trim(p.prod_name & "").ToUpper() = prod_name _
                                           AndAlso Trim(p.prod_spec & "").ToUpper() = prod_spec _
                                           AndAlso Trim(p.prod_unit & "").ToUpper() = prod_unit).Count > 1 Then

                        msg = LangTo(String.Format("耗材項目名稱({0}), 型號({1}), 和單位({2})的組合" & vbCrLf & "不得重覆", prod_name, prod_spec, prod_unit))
                        MessageBox.Show(msg, LangTo("系統警告"), MessageBoxButtons.OK)
                        Exit Sub
                    End If
                Next
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar(LangTo("儲存變更中"))
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub frm新增療程組合_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Private _prod_Record As List(Of prod_record)
    Public Property Prod_Records() As List(Of prod_record)
        Get
            Return _prod_Record
        End Get
        Set(ByVal value As List(Of prod_record))
            _prod_Record = value
        End Set
    End Property

    Sub InitLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub



    Private Sub grdItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdItems.AfterCellUpdate
        Dim dc As prod_record = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "prod_name"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.prod_name = e.Cell.Value & ""
                Else
                    dc.prod_name = Nothing
                End If

            Case "prod_unit"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.prod_unit = e.Cell.Value
                Else
                    dc.prod_unit = Nothing
                End If

            Case "prod_spec"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.prod_spec = e.Cell.Value
                Else
                    dc.prod_spec = Nothing
                End If
            Case "prod_no"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.prod_no = e.Cell.Value
                Else
                    dc.prod_no = Nothing
                End If

            Case "unit_price"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.unit_price = e.Cell.Value
                Else
                    dc.unit_price = Nothing
                End If

        End Select
        If dc.RecordState <> BaseBeauty.enuRecordState.Inserted Then
            dc.RecordState = BaseBeauty.enuRecordState.Modified
        End If
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub grdItems_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdItems.AfterEnterEditMode
        If grdItems.ActiveCell IsNot Nothing Then
            Select Case grdItems.ActiveCell.Column.Key
                Case "prod_name", "prod_unit", "unit_price"
                    grdItems.ActiveCell.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                Case Else
                    grdItems.ActiveCell.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
            End Select
            
        End If

    End Sub

    Private Sub grdItems_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdItems.AfterRowsDeleted
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub grdItems_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles grdItems.BeforeExitEditMode
        grdItems.ActiveCell.Appearance.BackColor = Drawing.Color.White
    End Sub

    Private Sub grdItems_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdItems.BeforeRowsDeleted
        Dim dc As prod_record = e.Rows(0).Tag
        Dim msg As String = String.Format("確定移除此手術耗材項目[{0}]?", dc.prod_name)
        If MessageBox.Show(LangTo(msg), LangTo("移除警告"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
            Exit Sub
        End If
        Dim pkey = dc.pkey
        Dim qry = Prod_Records.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If qry IsNot Nothing Then
            qry.is_deleted = True
            qry.RecordState = BaseBeauty.enuRecordState.Deleted
        End If
    End Sub

    Private Sub grdItems_CellChange(sender As Object, e As CellEventArgs) Handles grdItems.CellChange
        Select Case e.Cell.Column.Key
            Case "is_checked"
                grdItems.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = Treatment.instance.UpdateProdRecords(Prod_Records)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("儲存成功"))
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

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Prod_Records = Treatment.instance.GetProdRecords
        Prod_Records = (From p In Prod_Records
                        Order By p.prod_unit, p.prod_spec, p.prod_name
                        Select p).ToList()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadItems()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadItems()
        Dim lst = Prod_Records.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdItems.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As prod_record = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("prod_name", .prod_name)
                dr.SetCellValue("prod_no", .prod_no)
                dr.SetCellValue("prod_spec", .prod_spec)
                dr.SetCellValue("prod_unit", .prod_unit)
                If Not .unit_price.HasValue Then
                    .unit_price = 0
                End If
                dr.SetCellValue("unit_price", .unit_price)
            End With
            gr.Update()
        Next
        grdItems.DisplayLayout.Bands(0).Columns("prod_name").SortIndicator = SortIndicator.Ascending
    End Sub

    Private Sub grdItems_KeyDown(sender As Object, e As KeyEventArgs) Handles grdItems.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdItems.ActiveCell IsNot Nothing Then
                    grdItems.PerformAction(UltraGridAction.ExitEditMode)
                End If
            Case Keys.Tab
                If grdItems.ActiveCell IsNot Nothing Then
                    Select Case grdItems.ActiveCell.Column.Key
                        Case "unit_price"
                            If grdItems.ActiveRow.Index = grdItems.Rows.Count - 1 Then
                                grdItems.PerformAction(UltraGridAction.ExitEditMode)
                            End If
                    End Select
                End If
        End Select
    End Sub

    Private Sub grdItems_Paint(sender As Object, e As PaintEventArgs) Handles grdItems.Paint
        If grdItems.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("移除服務項目").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("移除服務項目").SharedProps.Enabled = False
        End If
    End Sub
End Class